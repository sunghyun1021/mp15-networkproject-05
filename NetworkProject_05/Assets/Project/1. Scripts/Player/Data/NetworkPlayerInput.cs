using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerInput : INetworkSerializable
{
    public int Tick;
    // public Vector2 MoveDirection;
    // public Vector3 MouseWorldPosition;
    public bool IsAttacking;
    public bool PressedReload;

    public NetworkPlayerInput(
        int tick, /*Vector2 moveDirection, Vector3 mouseWorldPosition,*/ 
        bool isAttacking,
        bool pressedReload
        )
    {
        Tick = tick;
        // MoveDirection = moveDirection;
        // MouseWorldPosition = mouseWorldPosition;
        IsAttacking = isAttacking;
        PressedReload = pressedReload;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Tick);
        // serializer.SerializeValue(ref MoveDirection);
        // serializer.SerializeValue(ref MouseWorldPosition);
        serializer.SerializeValue(ref IsAttacking);
        serializer.SerializeValue(ref PressedReload);
    }

    public void Print()
    {
        Debug.Log($"Tick : {Tick}, IsAttacking : {IsAttacking}, PressedReload : {PressedReload}");
    }
}
