using System;
using System.Threading.Tasks;
using DOA.Core.Lobby;
using Steamworks;
using Steamworks.Data;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.Events;

namespace DOA.Core.Network
{
    /// <summary>
    /// Manages creating host instances and joining them as client
    /// </summary>
    public class NetworkSessionController : NetworkBehaviour
    {
        public new static bool IsHost => NetworkManager.Singleton && NetworkManager.Singleton.IsHost;

        public static bool IsConnected => NetworkManager.Singleton && NetworkManager.Singleton.IsConnectedClient;

        public static UnityEvent OnConnectionShutdown = new();

        const string CONNECTION_TYPE = "udp";

        private static NetworkSessionController _instance;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        /// <summary>
        /// Creates lobby and begins hosting with Relay
        /// </summary>
        /// <param name="name"></param>
        /// <param name="maxSessionMembers"></param>
        /// <returns></returns>
        public static async Task<bool> CreateLobbyAndHostAsync(int maxSessionMembers)
        {
            await EnsureAuthenticationAsync();

            var allocation = await RelayService.Instance.CreateAllocationAsync(maxSessionMembers);
            SetRelayServerData(allocation.ToRelayServerData(CONNECTION_TYPE));

            if (!await SteamIntegration.Lobby.CreateLobby(maxSessionMembers))
            {
                Debug.LogError("Failed to create Steam lobby.");
                return false;
            }

            string lobbyName = $"{SteamIntegration.Username}'s lobby";
            var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            SteamIntegration.Lobby.SetCurrentLobbyDataValue(LobbyDataKeys.LOBBY_NAME, lobbyName);
            SteamIntegration.Lobby.SetCurrentLobbyDataValue(LobbyDataKeys.RELAY_CODE, joinCode);
            SteamIntegration.Lobby.SetCurrentLobbyDataValue(LobbyDataKeys.GAME_VERSION, Application.version);

            if (!NetworkManager.Singleton.StartHost())
            {
                Debug.LogError("Failed to begin hosting.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Joins a lobby through <see cref="SteamLobby"/> and connects via Relay to its owner
        /// </summary>
        /// <param name="relayCode"></param>
        /// <returns></returns>
        public static async Task<bool> JoinLobbyWithConnectionAsync(SteamId lobbyId)
        {
            await EnsureAuthenticationAsync();

            if (!await SteamIntegration.Lobby.JoinLobby(lobbyId))
            {
                Debug.LogError("Failed to join lobby.");
                return false;
            }

            string joinCode = SteamIntegration.Lobby.GetCurrentLobbyDataValue(LobbyDataKeys.RELAY_CODE);

            if (string.IsNullOrEmpty(joinCode))
            {
                Debug.LogError("Connected to lobby but relay code was not set in its data");
                return false;
            }

            var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            SetRelayServerData(allocation.ToRelayServerData(CONNECTION_TYPE));

            if (!NetworkManager.Singleton.StartClient())
            {
                Debug.LogError("Failed to start client.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Host game locally (on localhost).
        /// </summary>
        /// <returns></returns>
        public static bool HostLocally()
        {
            if (!NetworkManager.Singleton.StartHost())
            {
                Debug.LogError("Failed to begin hosting locally.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Join locally hosted game (to localhost).
        /// </summary>
        /// <returns></returns>
        public static bool JoinLocally()
        {
            if (!NetworkManager.Singleton.StartClient())
            {
                Debug.LogError("Failed to connect locally.");
                return false;
            }

            return true;
        }

        public static void Disconnect()
        {
            if (!IsConnected && !IsHost)
                return;

            if (IsHost)
            {
                _instance.OnHostDisconnectRpc();
            }

            OnConnectionShutdown.Invoke();
            SteamIntegration.Lobby.LeaveLobby();
            NetworkManager.Singleton.Shutdown();
        }

        private static void SetRelayServerData(RelayServerData data)
        {
            var utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
            utp.SetRelayServerData(data);
        }

        private static async Task EnsureAuthenticationAsync()
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
        }

        [Rpc(SendTo.NotServer, Delivery = RpcDelivery.Reliable)]
        private void OnHostDisconnectRpc()
        {
            Disconnect();
            SceneHandler.LoadMenuScene();
        }
    }
}
