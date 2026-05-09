using System.Linq;
using DOA.Core.Network;
using Steamworks;
using Steamworks.Data;
using TMPro;
using UnityEngine;

namespace DOA.Core.Lobby
{
    public class LobbyInfoDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private MemberList _memberList;

        // Update is called once per frame
        void Update()
        {
            if (!NetworkSessionController.IsConnected)
                return;

            if (SteamIntegration.Lobby.CurrentLobby == null)
                return;

            _nameText.text = SteamIntegration.Lobby.GetCurrentLobbyDataValue(LobbyDataKeys.LOBBY_NAME);

            var members = SteamIntegration.Lobby.GetCurrentLobbyMembers();

            _memberList.RefreshMembers(members.ToArray());
        }
    }
}
