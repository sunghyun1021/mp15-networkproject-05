using UnityEngine;

public class PlayerHistory
{
    private const int BUFFER_SIZE = 256;

    private NetworkPlayerInput[] _playerInputs = new NetworkPlayerInput[BUFFER_SIZE];
    private NetworkPlayerState[] _playerStates = new NetworkPlayerState[BUFFER_SIZE];

    public NetworkPlayerInput GetPlayerInputLocalTick(int localTick)
    {
        return _playerInputs[localTick % BUFFER_SIZE];
    }

    public NetworkPlayerState GetPlayerState(int tick)
    {
        return _playerStates[tick % BUFFER_SIZE];
    }

    public void SetPlayerInputLocalTick(NetworkPlayerInput playerInput)
    {
        _playerInputs[playerInput.LocalTick % BUFFER_SIZE] = playerInput;
    }

    public void SetPlayerState(NetworkPlayerState playerState)
    {
        _playerStates[playerState.ServerTick % BUFFER_SIZE] = playerState;
    }
}
