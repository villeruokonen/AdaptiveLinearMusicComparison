using DOA.Core.Network;
using UnityEngine;

namespace DOA.Core.Lobby
{
    public class LobbyView : MonoBehaviour
    {
        [SerializeField] private GameObject _startButton;

        private bool _isReady;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            bool isHost = NetworkSessionController.IsHost;
            _startButton.SetActive(isHost);
        }

        public void OnClickLeave()
        {
            NetworkSessionController.Disconnect();
            SceneHandler.LoadMenuScene();
        }

        public void OnClickReady()
        {
            _isReady = !_isReady;

            SteamIntegration.Lobby.SetCurrentLobbyMemberDataValue(LobbyDataKeys.MEMBER_ISREADY, _isReady);
        }

        public void OnClickStart()
        {
            if (!NetworkSessionController.IsHost)
                return;

            // LoadingScreen.ToggleLoadingScreen(true, loadingText: "Entering game...");
            
            /*
            SceneHandler.HostLoadGame(_settings.SelectedGamemode, onFinished: () =>
            {
                LoadingScreen.ToggleLoadingScreen(false);
                GameSession.Current.SetupSession();
            });
            */

            SceneHandler.HostLoadGameScene();
        }
    }
}
