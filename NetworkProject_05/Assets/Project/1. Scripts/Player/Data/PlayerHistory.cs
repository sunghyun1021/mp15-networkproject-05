using UnityEngine;

public class PlayerHistory
{
    private const int BUFFER_SIZE = 256;

    private NetworkPlayerInput[] _playerInputsLocalTick = new NetworkPlayerInput[BUFFER_SIZE];
    private NetworkPlayerInput[] _playerInputsServerTick = new NetworkPlayerInput[BUFFER_SIZE];
    private NetworkPlayerInput[] _playerInputsLastReceivedServerTick = new NetworkPlayerInput[BUFFER_SIZE];
    private NetworkPlayerState[] _playerStates = new NetworkPlayerState[BUFFER_SIZE];

    public NetworkPlayerInput GetPlayerInputLocalTick(int localTick)
    {
        return _playerInputsLocalTick[localTick % BUFFER_SIZE];
    }

    public NetworkPlayerInput GetPlayerInputServerTick(int serverTick)
    {
        return _playerInputsServerTick[serverTick % BUFFER_SIZE];
    }

    public NetworkPlayerInput GetPlayerInputLastReceivedServerTick(int lastReceivedServerTick)
    {
        return _playerInputsLastReceivedServerTick[lastReceivedServerTick % BUFFER_SIZE];
    }

    public NetworkPlayerState GetPlayerState(int tick)
    {
        return _playerStates[tick % BUFFER_SIZE];
    }

    public void SetPlayerInputLocalTick(NetworkPlayerInput playerInput)
    {
        _playerInputsLocalTick[playerInput.LocalTick % BUFFER_SIZE] = playerInput;
    }
    

    public void SetPlayerInputServerTick(NetworkPlayerInput playerInput)
    {
        _playerInputsServerTick[playerInput.ServerTick % BUFFER_SIZE] = playerInput;
    }

    public void SetPlayerState(NetworkPlayerState playerState)
    {
        _playerStates[playerState.Tick % BUFFER_SIZE] = playerState;
    }
}
