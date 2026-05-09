using System;
using System.Linq;
using System.Threading.Tasks;
using DOA.Core.Lobby;
using Steamworks;
using UnityEngine;
using Image = Steamworks.Data.Image;

public enum SteamAvatarSize
{
    Small,
    Medium,
    Large
}

namespace DOA.Core
{
    public class SteamIntegration : MonoBehaviour
    {
        public const int APP_ID = 480; // Placeholder appid "Spacewar"

        /// <summary>
        /// The local user's Steam ID
        /// </summary>
        public static ulong SteamId => SteamClient.SteamId.Value;

        /// <summary>
        /// Whether Steamworks is initialized and functional
        /// </summary>
        public static bool IsValid => SteamClient.IsValid;

        /// <summary>
        /// The local user's username
        /// </summary>
        public static string Username => SteamClient.Name;

        /// <summary>
        /// Steam Lobby controller
        /// </summary>
        public static SteamLobby Lobby => _instance._lobby;

        private SteamLobby _lobby;

        private static SteamIntegration _instance;

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            _lobby = new();

            DontDestroyOnLoad(this);

            InitializeSteam();
        }

        void OnDestroy()
        {
            if (Lobby.CurrentLobby.HasValue)
                Lobby.LeaveLobby();

            SteamClient.Shutdown();
        }

        /// <summary>
        /// Returns the Steam avatar (profile picture) of a user
        /// </summary>
        /// <returns></returns>
        public static async Task<Texture2D> GetAvatar(ulong steamId, SteamAvatarSize size = SteamAvatarSize.Medium)
        {
            if (!SteamClient.IsValid)
            {
                Debug.LogError("GetAvatar: Steamworks not initialized");
                return null;
            }

            try
            {
                Image? steamImage;
                switch (size)
                {
                    case SteamAvatarSize.Large:
                        steamImage = await SteamFriends.GetLargeAvatarAsync(steamId);
                        break;
                    case SteamAvatarSize.Medium:
                        steamImage = await SteamFriends.GetMediumAvatarAsync(steamId);
                        break;
                    case SteamAvatarSize.Small:
                    default:
                        steamImage = await SteamFriends.GetSmallAvatarAsync(steamId);
                        break;
                }

                if (steamImage == null)
                {
                    Debug.LogError("GetAvatar: Failed to fetch Steam avatar");
                    return null;
                }

                return GetTexture2DFromSteamImage(steamImage.Value);
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to fetch Steam avatar: " + e);
            }

            return null;
        }

        /// <summary>
        /// Get the username of a user by their Steam ID. User and local user
        /// must be in the same lobby.
        /// </summary>
        /// <param name="steamId"></param>
        /// <returns></returns>
        public static string GetUsername(ulong steamId)
        {
            if (!SteamClient.IsValid)
            {
                Debug.LogError("GetUsername: Steamworks not initialized");
                return null;
            }

            if (Lobby.TryGetCurrentLobbyMember(steamId, out var member))
            {
                Debug.LogError("GetUsername: Lobby member not found");
                return null;
            }

            return member.Name;
        }

        private void InitializeSteam()
        {
            try
            {
                SteamClient.Init(APP_ID);
            }
            catch (Exception e)
            {
                Debug.LogError("Steamworks failed to initialize: " + e);
            }
        }

        // https://wiki.facepunch.com/steamworks/GetClientAvatarUnity
        // Converts Steamworks.Data.Image to Unity Texture2D
        private static Texture2D GetTexture2DFromSteamImage(Image image)
        {
            // Create a new Texture2D
            var avatar = new Texture2D((int)image.Width, (int)image.Height, TextureFormat.ARGB32, false);

            // Set filter type, or else its really blurry
            avatar.filterMode = FilterMode.Trilinear;

            // Flip image
            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    var p = image.GetPixel(x, y);
                    avatar.SetPixel(x, (int)image.Height - y, new Color(p.r / 255.0f, p.g / 255.0f, p.b / 255.0f, p.a / 255.0f));
                }
            }

            avatar.Apply();
            return avatar;
        }
    }
}
