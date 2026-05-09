using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Steamworks;
using Steamworks.Data;
using System;

namespace DOA.Core.Lobby
{
    public class SteamLobby
    {
        public SteamLobby()
        {
        }

        /// <summary>
        /// Are we in a lobby?
        /// </summary>
        public bool IsInLobby => CurrentLobby != null;

        /// <summary>
        /// The current lobby
        /// </summary>
        public Steamworks.Data.Lobby? CurrentLobby { get; private set; }

        /// <summary>
        /// Get a member of the lobby by id.
        /// </summary>
        /// <param name="steamId"></param>
        /// <returns></returns>
        public bool TryGetCurrentLobbyMember(ulong steamId, out Friend friend)
        {
            friend = default;

            if (CurrentLobby == null)
            {
                Debug.LogError("Error finding lobby member: Not in a lobby");
                return false;
            }

            foreach (var member in CurrentLobby.Value.Members)
            {
                if (member.Id == steamId)
                {
                    friend = member;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Set a string value in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetCurrentLobbyDataValue(string key, string value)
        {
            SetCurrentLobbyDataValue<string>(key, value);
        }

        /// <summary>
        /// Set an int value in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetCurrentLobbyDataValue(string key, int value)
        {
            SetCurrentLobbyDataValue<int>(key, value);
        }

        /// <summary>
        /// Set a bool value in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetCurrentLobbyDataValue(string key, bool value)
        {
            SetCurrentLobbyDataValue<bool>(key, value);
        }

        /// <summary>
        /// Set a convertible value in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetCurrentLobbyDataValue<T>(string key, T value) where T : IConvertible
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error setting lobby data value: Not in a lobby");
                return;
            }

            try
            {
                CurrentLobby.Value.SetData(key, value.ToString());
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Set a string value for the local member in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void SetCurrentLobbyMemberDataValue(string key, string value)
        {
            SetCurrentLobbyMemberDataValue<string>(key, value);
        }

        /// <summary>
        /// Set an int value for the local member in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void SetCurrentLobbyMemberDataValue(string key, int value)
        {
            SetCurrentLobbyMemberDataValue<int>(key, value);
        }

        /// <summary>
        /// Set a bool value for the local member in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void SetCurrentLobbyMemberDataValue(string key, bool value)
        {
            SetCurrentLobbyMemberDataValue<bool>(key, value);
        }

        /// <summary>
        /// Set a convertible value for the local member in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetCurrentLobbyMemberDataValue<T>(string key, T value) where T : IConvertible
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error setting member data value: Not in a lobby");
                return;
            }

            try
            {
                CurrentLobby.Value.SetMemberData(key, value.ToString());
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Get a data value in the current lobby.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetCurrentLobbyDataValue(string key)
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error retrieving lobby data value: Not in a lobby");
                return null;
            }

            return CurrentLobby.Value.GetData(key);
        }

        /// <summary>
        /// Get a data value by key in a given lobby.
        /// </summary>
        /// <param name="lobby"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetLobbyDataValue(Steamworks.Data.Lobby lobby, string key)
        {
            return lobby.GetData(key);
        }

        /// <summary>
        /// Get a data value of a member in the current lobby.
        /// </summary>
        /// <param name="member"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetCurrentLobbyMemberDataValue(Friend member, string key)
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error retrieving member data value: Not in a lobby");
                return null;
            }

            return CurrentLobby.Value.GetMemberData(member, key);
        }

        /// <summary>
        /// Get all available public lobbies.
        /// </summary>
        /// <param name="query">Query with parameters.</param>
        /// <returns></returns>
        public async Task<Steamworks.Data.Lobby[]> GetLobbies(LobbyQuery query)
        {
            if (!SteamIntegration.IsValid)
            {
                Debug.LogError("Steam not connected.");
                return Array.Empty<Steamworks.Data.Lobby>();
            }

            try
            {
                var lobbies = await query.RequestAsync();

                return lobbies;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return Array.Empty<Steamworks.Data.Lobby>();
            }
        }

        /// <summary>
        /// Get all members in the current lobby.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Friend> GetCurrentLobbyMembers()
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error retrieving lobby members: Not in a lobby");
                return null;
            }

            return CurrentLobby.Value.Members;
        }

        /// <summary>
        /// Create a lobby as the owner. Returns true if successful
        /// </summary>
        /// <param name="maxMembers"></param>
        /// <param name="setPublic">Set lobby as public when created?</param>
        /// <returns></returns>
        public async Task<bool> CreateLobby(int maxMembers, bool setPublic = true)
        {
            try
            {
                var lobby = await SteamMatchmaking.CreateLobbyAsync(maxMembers);

                if (lobby.HasValue)
                {
                    CurrentLobby = lobby.Value;

                    if (setPublic)
                    {
                        CurrentLobby.Value.SetPublic();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            return false;
        }

        /// <summary>
        /// Join a lobby with the given ID
        /// </summary>
        /// <param name="lobbyId"></param>
        /// <returns></returns>
        public async Task<bool> JoinLobby(ulong lobbyId)
        {
            try
            {
                var lobby = await SteamMatchmaking.JoinLobbyAsync(lobbyId);

                if (lobby.HasValue)
                {
                    CurrentLobby = lobby.Value;

                    SetInitialLocalMemberDataValues();

                    return true;
                }
                else
                {
                    Debug.LogError("Error joining lobby: Join task result was null.");
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            return false;
        }

        /// <summary>
        /// Leave the current lobby
        /// </summary>
        public void LeaveLobby()
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error leaving lobby: Not in a lobby");
                return;
            }

            try
            {
                CurrentLobby.Value.Leave();
                CurrentLobby = null;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void SetInitialLocalMemberDataValues()
        {
            if (CurrentLobby == null)
            {
                Debug.LogError("Error setting initial member data values: Not in a lobby");
                return;
            }

            CurrentLobby.Value.SetMemberData(LobbyDataKeys.MEMBER_ISREADY, false.ToString());
        }
    }
}
