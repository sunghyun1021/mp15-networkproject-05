using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerInput : INetworkSerializable
{
    public int LocalTick;
    public int LastReceivedStateServerTick;
    public Vector2 MoveDirection;
    public Vector3 MouseWorldPosition;
    public bool IsAttacking;
    public bool PressedReload;
    public bool PressedReloadCancel;

    public NetworkPlayerInput(
        int localTick,
        int lastReceivedStateServerTick,
        Vector2 moveDirection, 
        Vector3 mouseWorldPosition, 
        bool isAttacking,
        bool pressedReload,
        bool pressedReloadCancel
        )
    {
        LocalTick = localTick;
        LastReceivedStateServerTick = lastReceivedStateServerTick;
        MoveDirection = moveDirection;
        MouseWorldPosition = mouseWorldPosition;
        IsAttacking = isAttacking;
        PressedReload = pressedReload;
        PressedReloadCancel = pressedReloadCancel;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref LocalTick);
        serializer.SerializeValue(ref LastReceivedStateServerTick);
        serializer.SerializeValue(ref MoveDirection);
        serializer.SerializeValue(ref MouseWorldPosition);
        serializer.SerializeValue(ref IsAttacking);
        serializer.SerializeValue(ref PressedReload);
        serializer.SerializeValue(ref PressedReloadCancel);
    }

    public void Print()
    {
        Debug.Log($"LocalTick : {LocalTick}, LastReceivedStateServerTick : {LastReceivedStateServerTick}, MoveDirection : {MoveDirection}, MouseWorldPosition : {MouseWorldPosition},\n" +
            $"IsAttacking : {IsAttacking}, PressedReload : {PressedReload}, PressedReloadCancel : {PressedReloadCancel}");
    }
}
