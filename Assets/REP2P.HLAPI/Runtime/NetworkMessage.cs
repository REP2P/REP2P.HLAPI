namespace REP2P.HLAPI
{
    public interface NetworkMessage
    {
        public void Serialize(P2PMessage message);
        public void Deserialize(P2PMessage message);
    }
}
