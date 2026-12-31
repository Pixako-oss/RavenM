-- Lets RavenM read the Conquest board and play its enemy. Runs in the environment of the board's own scripts,
-- which stays alive between battles, so this has to work when it is loaded again.
-- RavenM provides `RavenMHasCommander()` and `RavenMCommanderName()`.

RavenMBoard = RavenMBoard or {}
local Board = RavenMBoard

-- The same as the campaign AI. The enemy does not pay for recruits.
local MAX_RECRUITS = 3
local MAX_UNITS = 3

local links

if not Board.aiStartTurn then
    Board.aiStartTurn = EnemyAIManager.StartTurn
    Board.aiFinishedAttack = EnemyAIManager.FinishedAttack
end

-- A battle leaves the board, so `playing` and `recruits` have to outlive it.
Board.waiting = false
Board.playing = Board.playing or false
Board.recruits = Board.recruits or 0

local function CanPlay(level)
    return level ~= nil and level.controlledBy == Team.Red
end

local function BeginWaiting(text)
    Board.waiting = true
    LobbyCanvas:AddToTurnLog(text .. RavenMCommanderName())
end

function EnemyAIManager:StartTurn()
    Board.waiting = false
    Board.playing = RavenMHasCommander()
    Board.recruits = 0

    if not Board.playing then
        return Board.aiStartTurn(self)
    end

    -- What the enemy unlocks is still up to the campaign.
    EnemyLoadout:TryUnlock(800, 4)
    BeginWaiting("Waiting for ")
end

function EnemyAIManager:FinishedAttack()
    if Board.playing and RavenMHasCommander() then
        BeginWaiting("Turn continues for ")
        return
    end

    Board.waiting = false
    Board.playing = false
    return Board.aiFinishedAttack(self)
end

-- The AI finishes the turn if the player left.
function Board.Update()
    if Board.waiting and not RavenMHasCommander() then
        LobbyCanvas:AddToTurnLog("The enemy player left")
        EnemyAIManager:FinishedAttack()
    end
end

local function MapScript()
    return GameObject:Find("WorldMap").GetComponent(ScriptedBehaviour).self
end

local function IndexOf(levels, gameObject)
    for i, level in ipairs(levels) do
        if level.gameObject == gameObject then
            return i
        end
    end
    return nil
end

local function GetLinks(levels)
    if links then
        return links
    end

    local map = MapScript()
    local result = {}
    for i, level in ipairs(levels) do
        result[i] = {}
        for _, connection in ipairs(map:GetConnectedPaths(level.gameObject)) do
            local index = IndexOf(levels, connection.level.gameObject)
            if index and not table.find(result[i], index) then
                table.insert(result[i], index)
            end
        end
    end
    links = result
    return links
end

local function GetFlights(levels, level)
    local result = {}
    if level.isAnAirport then
        for _, target in ipairs(LobbyManager:GetLevelsInAirportRange(level)) do
            if target ~= level then
                table.insert(result, IndexOf(levels, target.gameObject))
            end
        end
    end
    return result
end

local function IsOver()
    local save = Campaign.saveData
    return save.HasBool("PlayerVictory") and save.GetBool("PlayerVictory")
        or save.HasBool("PlayerDefeated") and save.GetBool("PlayerDefeated")
end

local function TurnTeam()
    if IsOver() or not LobbyManager:HasStartedConquest() then
        return -1
    end
    if Campaign.saveData.GetBool("IsPlayerTurn") then
        return 0
    end
    if Board.waiting and LobbyManager:IsInMapView() then
        return 1
    end
    return -1
end

local function Round(value)
    return math.floor(value * 100 + 0.5)
end

-- Returns nil while the board is still being built.
function Board.Capture()
    local levels = LobbyManager:GetLevels()
    if #levels == 0 then
        return nil
    end

    local allLinks = GetLinks(levels)
    local result = {
        turn = TurnTeam(),
        round = LobbyManager:GetCurrentRound(),
        recruits = MAX_RECRUITS - Board.recruits,
        levels = {}
    }

    for i, level in ipairs(levels) do
        local movable = level:GetAvailableUnits()
        local position = level.transform.position
        result.levels[i] = {
            name = level.mapEntry.displayName,
            x = Round(position.x),
            y = Round(position.z),
            owner = level.controlledBy == Team.Blue and 0 or level.controlledBy == Team.Red and 1 or -1,
            units = #level.currentUnits,
            movable = movable and #movable or 0,
            recruit = LobbyManager:CanRecruitUnit(level, Team.Red),
            victory = level.isAVictoryPoint,
            airport = level.isAnAirport,
            bonus = level.isABonusPoint and not level.hasCollectedReward,
            shop = level.isAShop and not level.hasCollectedReward,
            links = allLinks[i],
            flights = GetFlights(levels, level)
        }
    end
    return result
end

-- Like the host's units: through levels that are not held by the other side.
local function CanWalk(levels, from, to, range)
    local allLinks = GetLinks(levels)
    local visited = {[from] = true}
    local current = {from}

    for _ = 1, range do
        local nextLevels = {}
        for _, index in ipairs(current) do
            for _, link in ipairs(allLinks[index]) do
                if link == to then
                    return true
                end
                if not visited[link] then
                    visited[link] = true
                    if levels[link].controlledBy == Team.Red or #levels[link].currentUnits == 0 then
                        table.insert(nextLevels, link)
                    end
                end
            end
        end
        current = nextLevels
    end
    return false
end

local function Move(levels, to, from)
    local target = levels[to]
    if not target then
        return "This territory does not exist."
    end
    if #from == 0 or #from > MAX_UNITS then
        return "Select one to three troops."
    end

    local infos = {}
    local taken = {}
    for _, index in ipairs(from) do
        local level = levels[index]
        if not CanPlay(level) or index == to then
            return "These troops cannot be moved."
        end

        local range = UnitMoveHandler:GetBaseMovementRange() + level.bonusMovementRange
        if not CanWalk(levels, index, to, range) and not table.find(GetFlights(levels, level), to) then
            return target.mapEntry.displayName .. " is out of range."
        end

        local movable = level:GetAvailableUnits() or {}
        taken[index] = (taken[index] or 0) + 1
        local unit = movable[taken[index]]
        if not unit then
            return "These troops have already moved."
        end
        table.insert(infos, {level = level, unit = unit})
    end

    if target.controlledBy == Team.Blue and #target.currentUnits > 0 then
        Board.waiting = false
        LobbyCanvas:AddToTurnLog("Enemy attacking level " .. target.gameObject.name)
        UnitMoveHandler:EnemyAttackLevel(target, infos)
        return nil
    end

    if #target.currentUnits + #infos > MAX_UNITS then
        return "There is no space for these troops."
    end

    LobbyCanvas:AddToTurnLog("Enemy moved units to level " .. target.gameObject.name)
    UnitMoveHandler:SetupEnemyMoveToLevel(target, infos)
    for _, info in ipairs(infos) do
        info.unit:SetUsable(false)
    end
    LobbyManager:StoreCurrentUnits()
    return nil
end

local function Recruit(levels, to)
    local level = levels[to]
    if not CanPlay(level) or Board.recruits >= MAX_RECRUITS or not LobbyManager:CanRecruitUnit(level, Team.Red) then
        return "You cannot recruit here."
    end

    Board.recruits = Board.recruits + 1
    LobbyCanvas:AddToTurnLog("Enemy recruited 1 reinforcements to level " .. level.gameObject.name)
    level:RecruitUnit()
    -- The game does this at the end of the animation.
    level.currentUnits[#level.currentUnits]:SetUsable(false)
    LobbyManager:StoreCurrentUnits()
    return nil
end

-- Returns why the move is not possible, or nil if it was made.
function Board.TryMove(kind, to, from)
    if TurnTeam() ~= 1 then
        return "It is not your turn."
    end

    local levels = LobbyManager:GetLevels()
    if kind == "move" then
        return Move(levels, to, from)
    elseif kind == "recruit" then
        return Recruit(levels, to)
    elseif kind == "end" then
        Board.waiting = false
        Board.playing = false
        EnemyAIManager:EndTurn()
        return nil
    end
    return "Unknown move."
end
