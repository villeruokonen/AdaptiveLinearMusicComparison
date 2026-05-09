using System.Collections;
using Steamworks;
using Steamworks.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DOA.Core.Lobby
{
    public class LobbyList : MonoBehaviour
    {
        public GameObject lobbyTemplate;

        public TMP_Text noLobbiesText;

        /// <summary>
        /// Invoked with parameter <see cref="SteamId"> when a lobby is selected
        /// </summary>
        public UnityEvent<SteamId> OnSelectLobby = new();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartCoroutine(RefreshLobbies());
        }

        private IEnumerator RefreshLobbies()
        {
            while (true)
            {
                if (!SteamIntegration.IsValid)
                {
                    yield return new WaitForSeconds(1.0f);
                    continue;
                }

                var query = SteamMatchmaking.LobbyList.WithKeyValue(LobbyDataKeys.GAME_VERSION, Application.version);
                var lobbyTask = SteamIntegration.Lobby.GetLobbies(query);

                while (!lobbyTask.IsCompleted)
                    yield return new WaitForEndOfFrame();

                var lobbies = lobbyTask.Result;

                foreach (Transform child in lobbyTemplate.transform.parent)
                {
                    if (child == lobbyTemplate.transform)
                        continue;

                    Destroy(child.gameObject);
                }

                if (lobbies == null || lobbies.Length == 0)
                {
                    noLobbiesText.enabled = true;
                }
                else
                {
                    noLobbiesText.enabled = false;
                    foreach (var lobby in lobbies)
                    {
                        var lobbyInstance = Instantiate(lobbyTemplate, lobbyTemplate.transform.parent);
                        lobbyInstance.SetActive(true);

                        var entry = lobbyInstance.GetComponent<LobbyEntry>();

                        entry.SetName(SteamIntegration.Lobby.GetLobbyDataValue(lobby, LobbyDataKeys.LOBBY_NAME));
                        entry.SetPlayerCount(lobby.MemberCount, lobby.MaxMembers);

                        lobbyInstance.GetComponent<Button>().onClick.AddListener(() =>
                        {
                            OnSelectLobby.Invoke(lobby.Id);
                        });
                    }
                }

                yield return new WaitForSeconds(4.0f);
            }
        }
    }
}
