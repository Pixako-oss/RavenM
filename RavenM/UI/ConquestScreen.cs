using System;
using System.Linq;
using RavenM.Conquest;
using SimpleJSON;
using Steamworks;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Shows the classic Conquest in the main menu, for the host and for everyone else in the lobby.
    /// </summary>
    public class ConquestScreen : MonoBehaviour
    {
        public static ConquestScreen instance;

        /// <summary>
        /// Can be toggled in the lobby.
        /// </summary>
        public static bool isVisible = true;

        private readonly ConquestModel model = new ConquestModel();
        private readonly ConquestView view = new ConquestView();

        // Host only, while a new game is being set up.
        private ConquestState setup;

        private CampaignBoardSnapshot shownSnapshot;
        private ConquestState receivedState;
        private string hostError = string.Empty;
        private bool wasOurTurn;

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
                    return ConquestGame.Current != null && ConquestGame.IsOnBoard;
                return CampaignBoardSync.Received != null && ConquestState.IsConquest(CampaignBoardSync.Received.Board)
                    && lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;
            }
        }

        public static bool IsShown => instance != null && isVisible && instance.GetState() != null;

        /// <returns>null if there is nothing to show</returns>
        private ConquestState GetState()
        {
            if (setup != null)
                return setup;
            if (!IsAvailable)
                return null;
            return IsHost ? ConquestGame.Current.State : receivedState;
        }

        private void Awake()
        {
            instance = this;

            model.Hide = GoBack;
            model.Leave = () =>
            {
                ConquestGame.Leave();
                view.Reset();
            };
            model.OpenSetup = () =>
            {
                ConquestGame.Leave();
                OpenSetup();
            };
            model.NewBoard = () => setup = CreateBoard(setup.Settings);
            model.StartGame = () =>
            {
                ConquestGame.StartNew(setup);
                CloseSetup();
            };
            model.Saves.List = () => ConquestGame.Saves.List().Where(x => ConquestGame.Current == null || !SavedGames.IsOf(x, ConquestGame.Current.Id)).ToList();
            model.Saves.CanSave = () => ConquestGame.Current != null && ConquestGame.Current.State.Winner == -1;
            model.Saves.Save = (name, replaced) => ConquestGame.Current != null && ConquestGame.Current.State.Winner == -1 ? ConquestGame.Saves.Save(name, ConquestGame.Current.State.ToJson(), replaced) : "There is no game to save.";
            model.Saves.Load = Load;
            model.Saves.Delete = save =>
            {
                string problem = ConquestGame.Saves.Delete(save);
                model.HasSave = ConquestGame.Saves.List().Any(x => !x.IsBroken);
                return problem;
            };
            model.ContinueGame = () =>
            {
                // The newest one.
                var save = ConquestGame.Saves.List().Find(x => !x.IsBroken);
                string problem = save == null ? "There is no saved game." : Load(save);
                if (problem != null)
                    LobbySystem.instance.NotificationText = problem;
            };
            model.Move = (from, to, count) => Send(ConquestGame.MoveUnits(from, to, count));
            model.Recruit = to => Send(ConquestGame.Recruit(to));
            model.EndTurn = () => Send(ConquestGame.EndTurn());
            model.ChangeMap = () => ConquestGame.Current.ChooseMap();
            model.AutoResolve = () => ConquestGame.Current.AutoResolve();
            model.Fight = () => ConquestGame.Current.StartBattle();
        }

        private static ConquestState CreateBoard(ConquestSettings settings)
        {
            return ConquestGenerator.Create(settings, Guid.NewGuid().GetHashCode());
        }

        /// <summary>
        /// Offer a random board to the host.
        /// </summary>
        public void OpenSetup()
        {
            var lobby = LobbySystem.instance;
            if (!lobby.InLobby || !lobby.LobbyDataReady || !lobby.IsLobbyOwner)
                return;

            isVisible = true;
            hostError = string.Empty;
            view.Reset();
            setup = CreateBoard(setup?.Settings ?? new ConquestSettings { IsEarth = true });
            model.HasSave = ConquestGame.Saves.List().Any(x => !x.IsBroken);
        }

        private string Load(SavedGame save)
        {
            // Everyone else is already loading the battle.
            if (CampaignBattle.HasPendingStart)
                return "A battle is about to start.";
            if (!ConquestGame.Load(save))
                return "This game can't be loaded. Look at the log for the reason.";
            CloseSetup();
            return null;
        }

        private void CloseSetup()
        {
            setup = null;
            hostError = string.Empty;
            view.Reset();
        }

        /// <summary>
        /// Back to the lobby. A running game goes on.
        /// </summary>
        public void GoBack()
        {
            if (view.Saves.IsOpen)
            {
                view.Saves.Close();
                return;
            }
            if (setup != null)
                CloseSetup();
            else
                isVisible = false;
            view.Reset();
        }

        private void Send(JSONNode move)
        {
            if (IsHost)
                hostError = ConquestGame.Current.TryMove(ConquestGame.Current.HostTeam, move) ?? string.Empty;
            else
                CampaignBoardSync.SendMove(move);
        }

        private void Update()
        {
            var lobby = LobbySystem.instance;
            if (setup != null && (!lobby.InLobby || !lobby.IsLobbyOwner || !GameManager.IsInMainMenu()))
                CloseSetup();

            if (!IsAvailable)
            {
                // The next battle or game starts with the board.
                isVisible = true;
                wasOurTurn = false;
                return;
            }

            if (!IsHost && shownSnapshot != CampaignBoardSync.Received)
            {
                shownSnapshot = CampaignBoardSync.Received;
                try
                {
                    receivedState = ConquestState.FromJson(shownSnapshot.Board);
                }
                catch (Exception e)
                {
                    Plugin.logger.LogError($"Cannot show the Conquest board: {e}");
                    receivedState = null;
                }
            }

            var state = GetState();
            if (state == null || setup != null)
                return;

            bool isOurTurn = state.IsWaitingForMove && (IsHost ? state.Turn == ConquestGame.Current.HostTeam : CampaignBoardSync.IsOurTurn);
            if (isOurTurn && !wasOurTurn)
                isVisible = true;
            wasOurTurn = isOurTurn;
        }

        private void OnGUI()
        {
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

        private void UpdateModel()
        {
            model.State = GetState();
            model.IsSetup = setup != null;
            model.IsHost = IsHost;
            model.IsWaiting = !model.IsHost && CampaignBoardSync.IsWaitingForMove;
            model.Error = model.IsSetup ? string.Empty : model.IsHost ? hostError : CampaignBoardSync.MoveError;

            model.Team = model.IsSetup ? -1 : model.IsHost ? 0 : CampaignBoardSync.OwnTeam;
            model.Players[0] = CampaignBoardSync.GetPlayerNames(0, SteamFriends.GetFriendPersonaName(LobbySystem.instance.OwnerID));
            model.Players[1] = CampaignBoardSync.GetPlayerNames(1, "The computer");
        }
    }
}
