using System;
using System.Collections.Generic;
using UnityEngine;

namespace REP2P.HLAPI
{
    public class NetworkManager : MonoBehaviour
    {
        public readonly P2PClient client = new P2PClient(null);

        public static NetworkManager Instance { get; internal set; }
        public NetworkPlayer LocalPlayer => localPlayer;
        public NetworkPlayer[] Players => players.ToArray();
        private NetworkPlayer localPlayer;
        private readonly List<NetworkPlayer> players = new();
        private readonly Dictionary<string, NetworkMessageCallback> messageHandlers = new();

        private void Awake()
        {
            if (Instance)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
            Instance = this;
            messageHandlers.Clear();
        }
        private void Update()
        {
            client.Update();
        }

        public bool TryGetMasterClient(out NetworkPlayer player) => Internal_TryGetMasterClient(out player);

        private bool Internal_TryGetMasterClient(out NetworkPlayer player)
        {
            player = null;
            return client.TryGetMasterClient(out var masterClient) && TryGetPlayer(masterClient, out player);
        }

        public bool TryGetPlayer(P2PConnection connection, out NetworkPlayer player) => Internal_TryGetPlayer(connection, out player);

        private bool Internal_TryGetPlayer(P2PConnection connection, out NetworkPlayer player)
        {
            for (int i = 0; i < Players.Length; i++)
            {
                if (Players[i].connection != connection) continue;
                else
                {
                    player = Players[i];
                    return true;
                }
            }
            player = null;
            return false;
        }
        #region rpc
        internal void SendRpc(int netId, byte rpc, NetworkPlayer target, object[] args, bool reliable)
        {
            RpcMessage rpcMessage = new RpcMessage() { netId = netId, rpc = rpc, args = args };
            Send(target, rpcMessage, reliable);
        }
#endregion
#region messageHandling
        public void RegisterHandler<T>(NetworkMessageCallback callback) where T : NetworkMessage => Internal_RegisterHandler<T>(callback);

        private void Internal_RegisterHandler<T>(NetworkMessageCallback callback) where T : NetworkMessage
        {
            if (!messageHandlers.TryAdd(typeof(T).FullName, callback))
            {
                Debug.LogError($"failed to add message handler {typeof(T).FullName} {callback}", this);
            }
        }

        public void SendToAll<T>(T message, bool reliable) where T : NetworkMessage => Internal_SendToAll(message, reliable);

        private void Internal_SendToAll<T>(T message, bool reliable) where T : NetworkMessage
        {
            int playerCount = Players.Length;
            for(int i =0; i < playerCount; i++)
            {
                Internal_Send(Players[playerCount], message, reliable);
            }
        }

        public void Send<T>(NetworkPlayer target, T message, bool reliable) where T : NetworkMessage => Internal_Send(target, message, reliable);

        private void Internal_Send<T>(NetworkPlayer target, T message, bool reliable) where T : NetworkMessage
        {
            var outgoing = new P2PMessage((int)HLAPIMessageIds.CustomNetworkMessage);
            message.Serialize(outgoing);
            client.Send(target.connection, outgoing, reliable ? P2PSendMode.Reliable : P2PSendMode.Unreliable);
        }
#endregion

    }
}
