using Steamworks;
using Steamworks.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

namespace DOA.Core.Lobby
{
    public class MemberEntry : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private Image _profilePicture;
        [SerializeField] private Toggle _readyToggle;

        private Texture2D _cachedProfilePicture;

        public async void SetData(Friend member)
        {
            // Only load and set profile pic if it wasn't loaded yet
            if (!_cachedProfilePicture)
            {
                var avatarTex = await SteamIntegration.GetAvatar(member.Id);
                _profilePicture.sprite = Sprite.Create(avatarTex,
                        new Rect(0, 0, avatarTex.width, avatarTex.height),
                        new Vector2(0.5f, 0.5f));

                _cachedProfilePicture = avatarTex;
            }

            _nameText.text = member.Name;

            string isReadyData = SteamIntegration.Lobby.GetCurrentLobbyMemberDataValue(member, LobbyDataKeys.MEMBER_ISREADY);
            if (bool.TryParse(isReadyData, out bool isReady))
            {
                _readyToggle.isOn = isReady;
            }
            else _readyToggle.isOn = false;
        }
    }
}
