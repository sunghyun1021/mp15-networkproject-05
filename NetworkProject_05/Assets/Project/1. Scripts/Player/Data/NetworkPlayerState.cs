using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerState : INetworkSerializable
{
    public int ServerTick;
    public int LastReceivedInputLocalTick;
    public Vector3 Position;
    public Vector3 Forward;

    public NetworkPlayerState(int serverTick, int lastReceivedInputLocalTick, Vector3 position, Vector3 forward)
    {
        ServerTick = serverTick;
        LastReceivedInputLocalTick = lastReceivedInputLocalTick;
        Position = position;
        Forward = forward;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ServerTick);
        serializer.SerializeValue(ref LastReceivedInputLocalTick);
        serializer.SerializeValue(ref Position);
        serializer.SerializeValue(ref Forward);
    }

    public void Print()
    {
        Debug.Log($"ServerTick : {ServerTick}, LastReceivedInputLocalTick : {LastReceivedInputLocalTick}, Position : {Position}, Forward : {Forward}");
    }
}