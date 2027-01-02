using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;
using RavenM.Strategy;
using SimpleJSON;
using Steamworks;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Shows the real-time strategy mode in the main menu, for the host and for everyone else in the lobby, and keeps it running
    /// on the host.
    /// </summary>
    public class StrategyScreen : MonoBehaviour
    {
        private const int MAX_WAITING_MOVES = 12;

        public static StrategyScreen instance;

        /// <summary>
        /// Can be toggled in the lobby.
        /// </summary>
        public static bool isVisible = true;

        private readonly StrategyModel model = new StrategyModel();
        private readonly StrategyView view = new StrategyView();
        private readonly PlaneBoarding planes = new PlaneBoarding();
        private float nextPlaneError;

        // Host only, while a new game is being set up.
        private bool isSetup;

        private CampaignBoardSnapshot shownSnapshot;
        private StrategyState receivedState;

        // The host answers one order at a time.
        private readonly Queue<JSONNode> waitingMoves = new Queue<JSONNode>();

        private string error = string.Empty;
        private float errorTime;
        private string lastMoveError = string.Empty;
        private bool wasStarted;
        private bool hadBattle;
        private bool confirmRetreat;

        private static bool IsHost => LobbySystem.instance.IsLobbyOwner;

        /// <summary>
        /// Is a game running that this player can look at?
        /// </summary>
        public static bool IsAvailable
        {
            get
            {
                var lobby = LobbySystem.instance;
                if (lobby == null || !lobby.InLobby || !lobby.LobbyDataReady
                    || GameManager.instance == null || !GameManager.IsInMainMenu() || GameManager.IsInLoadingScreen())
                    return false;
                if (lobby.IsLobbyOwner)
                    return StrategyGame.Current != null && BoardGame.IsOnBoard;
                return CampaignBoardSync.Received != null && StrategyState.IsStrategy(CampaignBoardSync.Received.Board)
                    && lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;
            }
        }

        public static bool IsShown => instance != null && isVisible && (instance.isSetup || IsAvailable && instance.GetState() != null);

        private StrategyState GetState() => IsHost ? StrategyGame.Current?.State : receivedState;

        private void Awake()
        {
            instance = this;

            model.Hide = GoBack;
            model.Leave = () =>
            {
                BoardGame.Leave();
                view.Reset();
            };
            model.OpenSetup = () =>
            {
                BoardGame.Leave();
                OpenSetup();
            };
            model.StartGame = () =>
            {
                StrategyGame.StartNew();
                StrategyGame.Current.State.UseWorkshopMaps = model.UseWorkshopMaps;
                StrategyGame.Current.State.HasFog = model.UseFog;
                CloseSetup();
            };
            model.Saves.List = () => StrategyGame.Saves.List().Where(x => StrategyGame.Current == null || !SavedGames.IsOf(x, StrategyGame.Current.Id)).ToList();
            model.Saves.CanSave = () => StrategyGame.Current != null && StrategyGame.Current.State.IsStarted && StrategyGame.Current.State.Winner == -1;
            model.Saves.Save = (name, replaced) => StrategyGame.Current != null && StrategyGame.Current.State.IsStarted && StrategyGame.Current.State.Winner == -1 ? StrategyGame.Saves.Save(name, StrategyGame.Current.State.ToJson(false), replaced) : "There is no game to save.";
            model.Saves.Load = Load;
            model.Saves.Delete = save =>
            {
                string problem = StrategyGame.Saves.Delete(save);
                model.HasSave = StrategyGame.Saves.List().Any(x => !x.IsBroken);
                return problem;
            };
            model.ContinueGame = () =>
            {
                // The newest one.
                var save = StrategyGame.Saves.List().Find(x => !x.IsBroken);
                string problem = save == null ? "There is no saved game." : Load(save);
                if (problem != null)
                    LobbySystem.instance.NotificationText = problem;
            };
            model.Pick = city =>
            {
                model.OwnPick = city;
                Send(StrategyGame.Pick(city));
            };
            model.SetSpeed = speed => Send(StrategyGame.SetSpeed(speed));
            model.Build = (city, design) => Send(StrategyGame.Build(city, design));
            model.CancelBuild = city => Send(StrategyGame.CancelBuild(city));
            model.Move = (units, point, target) => Send(StrategyGame.Move(units, point, target));
            model.MoveToLine = (units, line) => Send(StrategyGame.MoveToLine(units, line));
            model.HoldFront = units => Send(StrategyGame.HoldFront(units));
            model.Rename = (unit, name) => Send(StrategyGame.Rename(unit, name));
            model.Conquer = units => Send(StrategyGame.Conquer(units));
            model.GuardConvoys = units => Send(StrategyGame.GuardConvoys(units));
            model.SetAutomatic = (units, value) => Send(StrategyGame.SetAutomatic(units, value));
            model.Stop = units => Send(StrategyGame.Stop(units));
            model.Repair = units => Send(StrategyGame.Repair(units));
            model.Disband = units => Send(StrategyGame.Disband(units));
            model.SetAirSupport = (units, isAllowed) => Send(StrategyGame.SetAirSupport(units, isAllowed));
            model.Surrender = () => Send(StrategyGame.Surrender());
            model.ChangeMap = () => StrategyGame.Current.ChooseMap();
            model.AutoResolve = () => StrategyGame.Current.AutoResolve();
            model.SkipResolving = () => StrategyGame.Current.SkipResolving();
            model.Fight = () => StrategyGame.Current.StartBattle(false);
            model.Spectate = () => StrategyGame.Current.StartBattle(true);
            model.SaveDesign = DesignStore.Save;
            model.DeleteDesign = DesignStore.Delete;
            model.GetWeaponPicture = x => GamePictures.GetWeapon(x.Id);
            model.GetVehiclePicture = x => GamePictures.GetVehicle(x.Id, model.Team);
            model.GetSoldierPicture = () => GamePictures.GetSoldier(model.Team);
            model.RefreshPictures = GamePictures.Refresh;
        }

        /// <summary>
        /// Offer a new game to the host.
        /// </summary>
        public void OpenSetup()
        {
            var lobby = LobbySystem.instance;
            if (!lobby.InLobby || !lobby.LobbyDataReady || !lobby.IsLobbyOwner)
                return;

            isVisible = true;
            error = string.Empty;
            view.Reset();
            UpdateArsenal();
            model.HasSave = StrategyGame.Saves.List().Any(x => !x.IsBroken);
            isSetup = true;
        }

        private string Load(SavedGame save)
        {
            // Everyone else is already loading the battle.
            if (CampaignBattle.HasPendingStart)
                return "A battle is about to start.";
            if (!StrategyGame.Load(save))
                return "This game can't be loaded. Look at the log for the reason.";
            wasStarted = false;
            CloseSetup();
            return null;
        }

        private void CloseSetup()
        {
            isSetup = false;
            error = string.Empty;
            view.Reset();
        }

        /// <summary>
        /// Back to the lobby, or from the designer to the map. A running game goes on.
        /// </summary>
        public void GoBack()
        {
            if (view.Designer.IsOpen)
            {
                view.Designer.Close();
                return;
            }
            if (view.Saves.IsOpen)
            {
                view.Saves.Close();
                return;
            }
            if (isSetup)
                CloseSetup();
            else
                isVisible = false;
            view.Reset();
        }

        private void ShowError(string text)
        {
            error = text ?? string.Empty;
            errorTime = Time.unscaledTime;
        }

        private void Send(JSONNode move)
        {
            if (IsHost)
                ShowError(StrategyGame.Current.TryMove(StrategyGame.Current.HostTeam, move));
            else if (waitingMoves.Count < MAX_WAITING_MOVES)
                waitingMoves.Enqueue(move);
        }

        private void UpdateArsenal()
        {
            var arsenal = GameArsenal.Get();
            if (model.Arsenal == arsenal && model.Designs.Count > 0)
                return;
            model.Arsenal = arsenal;
            model.Designs = DivisionDesign.CreateDefaults(arsenal);
        }

        private void Update()
        {
            try
            {
                planes.Update();
            }
            catch (Exception e)
            {
                if (Time.unscaledTime > nextPlaneError)
                    Plugin.logger.LogError($"Cannot get into a plane: {e}");
                nextPlaneError = Time.unscaledTime + 10f;
            }

            try
            {
                UpdateBoard();
                if (IsShown)
                    GamePictures.Update();
            }
            catch (Exception e)
            {
                // Once in each frame would fill the log.
                Plugin.logger.LogError($"The strategy game failed: {e}");
                if (IsHost && StrategyGame.Current != null)
                {
                    BoardGame.Leave();
                    LobbySystem.instance.NotificationText = "The strategy game had to stop because of an error. You can continue it from the last save.";
                }
            }
        }

        private void UpdateBoard()
        {
            var lobby = LobbySystem.instance;
            if (isSetup && (!lobby.InLobby || !lobby.IsLobbyOwner || !GameManager.IsInMainMenu()))
                CloseSetup();

            if (!IsAvailable)
            {
                // The next battle or game starts with the map.
                isVisible = true;
                waitingMoves.Clear();
                if (!lobby.InLobby)
                {
                    receivedState = null;
                    shownSnapshot = null;
                    wasStarted = false;
                    model.OwnPick = -1;
                }
                return;
            }

            if (IsHost)
            {
                // Everyone may be waiting for the last one to load.
                if (!CampaignBattle.HasPendingStart)
                    StrategyGame.Current.Tick();
            }
            else
                UpdateClient();

            var state = GetState();
            if (state == null)
                return;
            if (!state.IsStarted && model.Team != -1 && !state.HasPicked[model.Team] && waitingMoves.Count == 0 && !CampaignBoardSync.IsWaitingForMove)
                model.OwnPick = -1;
            if (state.IsStarted && !wasStarted && model.Team != -1)
            {
                var start = state.Cities.Find(x => x.Owner == model.Team);
                if (start != null)
                    view.LookAt(start.Position, 4f);
            }
            wasStarted = state.IsStarted;
            // Nobody should miss a battle.
            bool hasBattle = state.Battle != null;
            if (hasBattle && !hadBattle)
            {
                isVisible = true;
                view.Designer.Close();
                view.Saves.Close();
            }
            hadBattle = hasBattle;
        }

        private void UpdateClient()
        {
            if (shownSnapshot != CampaignBoardSync.Received)
            {
                shownSnapshot = CampaignBoardSync.Received;
                try
                {
                    var lastBattle = receivedState?.Battle;
                    receivedState = StrategyState.FromJson(shownSnapshot.Board);
                    // The same battle goes on where it was.
                    if (lastBattle != null && receivedState.Battle != null && receivedState.Battle.Seed == lastBattle.Seed)
                        receivedState.Battle.Simulation = lastBattle.Simulation;
                }
                catch (Exception e)
                {
                    Plugin.logger.LogError($"Cannot show the strategy board: {e}");
                    receivedState = null;
                }
            }
            else
                receivedState?.Advance(Mathf.Min(Time.unscaledDeltaTime, 0.25f) * StrategyState.PACE, false);
            try
            {
                receivedState?.UpdateResolving(Mathf.Min(Time.unscaledDeltaTime, 0.25f), false);
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot show how the battle is resolved: {e}");
                // The host still sends the result.
                receivedState.Battle.Seed = 0;
            }

            if (CampaignBoardSync.MoveError != lastMoveError)
            {
                lastMoveError = CampaignBoardSync.MoveError;
                if (lastMoveError != string.Empty)
                    ShowError(lastMoveError);
            }
            if (waitingMoves.Count > 0 && !CampaignBoardSync.IsWaitingForMove)
            {
                if (CampaignBoardSync.IsOurTurn)
                    CampaignBoardSync.SendMove(waitingMoves.Dequeue());
                else
                    waitingMoves.Clear();
            }
        }

        private void OnGUI()
        {
            if (StrategyGame.CanRetreat && IngameMenuUi.IsOpen())
                DrawRetreat();
            else
                confirmRetreat = false;
            planes.Draw();
            if (!IsShown)
                return;

            // Behind the chat and the lobby messages.
            GUI.depth = 10;
            // Buttons can't be clicked through a message.
            GUI.enabled = !LobbySystem.instance.HasDialog;
            UpdateModel();
            view.Draw(model);
            GUI.enabled = true;
        }

        private void DrawRetreat()
        {
            if (!MenuGui.Button(new Rect(MenuGui.Width - 484f, 40f, 444f, 60f), confirmRetreat ? "REALLY? THE OTHER SIDE WINS" : "RETREAT AND SAVE THE SURVIVORS", 22))
                return;
            if (confirmRetreat)
                StrategyGame.Retreat();
            confirmRetreat = !confirmRetreat;
        }

        private void UpdateModel()
        {
            UpdateArsenal();
            model.State = isSetup ? null : GetState();
            model.IsHost = IsHost;
            model.OwnDesigns = DesignStore.Designs;
            model.Error = Time.unscaledTime < errorTime + 6f ? error : string.Empty;
            model.CanUseKeys = !ChatManager.instance.TypeIntention;

            model.Team = isSetup ? -1 : model.IsHost ? 0 : CampaignBoardSync.OwnTeam;
            model.Players[0] = CampaignBoardSync.GetPlayerNames(0, SteamFriends.GetFriendPersonaName(LobbySystem.instance.OwnerID));
            model.Players[1] = CampaignBoardSync.GetPlayerNames(1, "The computer");
        }
    }
}
