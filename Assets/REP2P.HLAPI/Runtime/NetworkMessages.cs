using UnityEngine;

namespace REP2P.HLAPI
{
    public struct RpcMessage : NetworkMessage
    {
        public int netId;
        public byte rpc;
        public object[] args;
        public void Deserialize(P2PMessage message)
        {
            netId = message.ReadInt();
            rpc = message.ReadByte();
            args = JsonUtility.FromJson<object[]>(message.ReadString());
        }

        public void Serialize(P2PMessage message)
        {
            message.Write(netId);
            message.Write(rpc);
            message.Write(JsonUtility.ToJson(args));
        }
    }
}
