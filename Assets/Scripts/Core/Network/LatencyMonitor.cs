using System;
using System.Collections;
using System.Collections.Generic;
using DOA.Core;
using Unity.Netcode;
using UnityEngine;

namespace DOA.Core.Network
{
    public class LatencyMonitor : NetworkBehaviour
    {
        public static int LatencyMilliseconds { get; private set; }

        [SerializeField] private float _timeOutSeconds = 5f;

        private float _pingInterval = 1f;
        private float _timeAtLastPing;
        private float _timeAtLastPong;
        private float _timeSincePong;
        private float _pingTimer;

        [SerializeField] private bool _enableLogging;

        [Tooltip("DEBUGGING: If false, the server will not reply to the client's ping.")]
        [SerializeField]
        private bool _reply = true;

        private bool _isPinging;

        private List<int> _lastRTTimes = new();
        private const int numRtts = 10;

        public override void OnNetworkSpawn()
        {
#if !UNITY_EDITOR
            _reply = true;
#endif
            if (!IsServer)
                StartCoroutine(PingCoroutine());
        }

        private IEnumerator PingCoroutine()
        {
            if (_isPinging)
                yield break;

            _isPinging = true;
            _timeSincePong = 0;
            _pingTimer = 0;

            while (true)
            {
                if (NetworkManager.Singleton.IsConnectedClient)
                {
                    if (_timeSincePong > _timeOutSeconds)
                    {
                        OnConnectionLost();
                        _isPinging = false;

                        break;

                    }
                    if (_pingTimer > _pingInterval)
                    {
                        _pingTimer = 0;
                        _timeAtLastPing = Time.time;
                        SendServerPing();
                    }

                    _pingTimer += Time.deltaTime;
                    _timeSincePong += Time.deltaTime;
                }

                yield return new WaitForEndOfFrame();
            }
        }

        private void OnConnectionLost()
        {
            if (_enableLogging)
                Debug.Log("Connection lost!");

            const float popupDuration = 3;

            // PopUpMessage.ShowMessage("Lost connection.", duration: popupDuration, allowOkay: false);

            Invoke(nameof(Disconnect), popupDuration);
        }

        private void Disconnect()
        {
            NetworkSessionController.Disconnect();
            SceneHandler.LoadMenuScene();
        }

        private void SendServerPing()
        {
            if (_enableLogging)
                Debug.Log("Pinging server.");

            ServerPingServerRpc();
        }

        /// <summary>
        /// Invoked when server receives ping from client
        /// </summary>
        private void OnClientPing(ulong clientId)
        {
            if (!_reply)
            {
                Debug.Log($"Ping received from client {clientId}, but replying is disabled. Not replying.");
                return;
            }

            if (_enableLogging)
                Debug.Log($"Ping from client {clientId}");

            ClientRpcParams clientRpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new[] { clientId }
                }
            };

            // Send pong to client
            ClientPongClientRpc(clientRpcParams);
        }

        /// <summary>
        /// Invoked when client receives pong from server
        /// </summary>
        private void OnServerPong()
        {
            _timeAtLastPong = Time.time;
            _timeSincePong = 0;
            int rttMs = Mathf.RoundToInt((_timeAtLastPong - _timeAtLastPing) * 1000);

            if (_lastRTTimes.Count > numRtts)
            {
                _lastRTTimes[^1] = rttMs;
                _lastRTTimes.RemoveAt(0);
            }
            else
            {
                _lastRTTimes.Add(rttMs);
            }

            LatencyMilliseconds = GetAverageRtt() / 2;

            if (_enableLogging)
            {
                Debug.Log($"Pong from server (RTT {rttMs}ms)");
            }
        }

        private int GetAverageRtt()
        {
            int totalRtt = 0;
            foreach (int rtt in _lastRTTimes)
            {
                totalRtt += rtt;
            }

            return _lastRTTimes.Count > 0 ? totalRtt / _lastRTTimes.Count : 0;
        }

        [ServerRpc(RequireOwnership = false, Delivery = RpcDelivery.Reliable)]
        private void ServerPingServerRpc(ServerRpcParams rpcParams = default)
        {
            ulong clientId = rpcParams.Receive.SenderClientId;
            OnClientPing(clientId);
        }

        [ClientRpc(Delivery = RpcDelivery.Reliable)]
        private void ClientPongClientRpc(ClientRpcParams rpcParams)
        {
            OnServerPong();
        }
    }
}
