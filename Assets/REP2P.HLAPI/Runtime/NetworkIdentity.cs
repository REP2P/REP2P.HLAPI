using System.Collections.Generic;
using UnityEngine;

namespace REP2P.HLAPI
{
    public class NetworkIdentity : MonoBehaviour
    {
        public int NetId { get; internal set; } = 0;
        internal readonly Dictionary<byte, RPCCallback> rpcs = new();
        private byte nextRpc = 0;

        void Awake()
        {
            rpcs.Clear();
            nextRpc = 0;
        }

#region rpc
        public bool TryRegisterRpc(RPCCallback rpcCallback, out byte rpc) => Internal_TryRegisterRpc(rpcCallback, out rpc);

        private bool Internal_TryRegisterRpc(RPCCallback rpcCallback, out byte rpc)
        {
            rpc = nextRpc++;
            bool isRegistered = rpcs.TryAdd(rpc, rpcCallback);
            return isRegistered;
        }

        public void SendRpc(byte rpc, RPCMode mode, bool reliable, object[] args) => Internal_SendRpc(rpc, mode, reliable, args);

        private void Internal_SendRpc(byte rpc, RPCMode mode, bool reliable, object[] args)
        {
            void Internal_SendToOthers(byte rpc, bool reliable, object[] args)
            {
                int clients = NetworkManager.Instance.client.ClientCount;
                for (int i = 0; i < clients; i++)
                {
                    Internal_SendRpc(rpc, NetworkManager.Instance.Players[i], reliable, args);
                }
            }

            switch (mode)
            {
                case RPCMode.All:
                    Internal_HandleRpc(NetworkManager.Instance.LocalPlayer, rpc, reliable, args);
                    Internal_SendToOthers(rpc, reliable, args);
                    break;
                case RPCMode.Others:
                    Internal_SendToOthers(rpc, reliable, args);
                    break;
                case RPCMode.MasterClient:
                    if (NetworkManager.Instance.TryGetMasterClient(out var masterClient))
                    {
                        Internal_SendRpc(rpc, masterClient, reliable, args);
                    }
                    break;
            }
        }

        internal void Internal_HandleRpc(NetworkPlayer sender, byte rpc, bool reliable, params object[] args)
        {
            if(!rpcs.TryGetValue(rpc, out var rpcCallback))
            {
                return;
            }
            rpcCallback?.Invoke(sender, args);
        }

        public void SendRpc(byte rpc, NetworkPlayer target, bool reliable, object[] args) => Internal_SendRpc(rpc, target, reliable, args);

        private void Internal_SendRpc(byte rpc, NetworkPlayer target, bool reliable, object[] args)
        {
            NetworkManager.Instance.SendRpc(NetId, rpc, target, args, reliable);
        }
#endregion

        void Update()
        {
            
        }
    }
}
