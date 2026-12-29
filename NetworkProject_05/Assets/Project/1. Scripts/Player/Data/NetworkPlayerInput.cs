using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerInput : INetworkSerializable
{
    public int LocalTick;
    public int ServerTick;
    public Vector2 MoveDirection;
    public Vector3 MouseWorldPosition;
    public bool IsAttacking;
    public bool PressedReload;
    public bool PressedReloadCancel;

    public NetworkPlayerInput(
        int localTick,
        int serverTick,
        Vector2 moveDirection, 
        Vector3 mouseWorldPosition, 
        bool isAttacking,
        bool pressedReload,
        bool pressedReloadCancel
        )
    {
        LocalTick = localTick;
        ServerTick = serverTick;
        MoveDirection = moveDirection;
        MouseWorldPosition = mouseWorldPosition;
        IsAttacking = isAttacking;
        PressedReload = pressedReload;
        PressedReloadCancel = pressedReloadCancel;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref LocalTick);
        serializer.SerializeValue(ref ServerTick);
        serializer.SerializeValue(ref MoveDirection);
        serializer.SerializeValue(ref MouseWorldPosition);
        serializer.SerializeValue(ref IsAttacking);
        serializer.SerializeValue(ref PressedReload);
        serializer.SerializeValue(ref PressedReloadCancel);
    }

    public void Print()
    {
        Debug.Log($"LocalTick : {LocalTick}, ServerTick : {ServerTick},\n" +
            $"MoveDirection : {MoveDirection}, MouseWorldPosition : {MouseWorldPosition}, IsAttacking : {IsAttacking}, PressedReload : {PressedReload}, PressedReloadCancel : {PressedReloadCancel}");
    }
}
