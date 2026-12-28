using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerInput : INetworkSerializable
{
    public int Tick;
    public Vector2 MoveDirection;
    public Vector3 MouseWorldPosition;
    public bool IsAttacking;
    public bool PressedReload;
    public bool PressedReloadCancel;

    public NetworkPlayerInput(
        int tick,
        Vector2 moveDirection, 
        Vector3 mouseWorldPosition, 
        bool isAttacking,
        bool pressedReload,
        bool pressedReloadCancel
        )
    {
        Tick = tick;
        MoveDirection = moveDirection;
        MouseWorldPosition = mouseWorldPosition;
        IsAttacking = isAttacking;
        PressedReload = pressedReload;
        PressedReloadCancel = pressedReloadCancel;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Tick);
        serializer.SerializeValue(ref MoveDirection);
        serializer.SerializeValue(ref MouseWorldPosition);
        serializer.SerializeValue(ref IsAttacking);
        serializer.SerializeValue(ref PressedReload);
        serializer.SerializeValue(ref PressedReloadCancel);
    }

    public void Print()
    {
        Debug.Log($"Tick : {Tick}, MoveDirection : {MoveDirection}, MouseWorldPosition : {MouseWorldPosition}" +
            $"IsAttacking : {IsAttacking}, PressedReload : {PressedReload}, PressedReloadCancel : {PressedReloadCancel}");
    }
}
