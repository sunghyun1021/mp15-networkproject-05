using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private Dictionary<ulong, PlayerController> _playerDictionary = new();
    private Dictionary<ulong, PlayerHistory> _playerHistoryDictionary = new();
    private Dictionary<ulong, List<ulong>> _playerKillDictionary = new();

    public int PlayerCount => _playerDictionary.Count;

    public event Action PlayerRegistered;
    public event Action PlayerUnregisterd;
    public event Action LocalPlayerRegistered;
    public event Action LocalPlayerUnregistered;
    public event Action<KillData> PlayerDead;

    private void Awake() => SetSingleton();

    public PlayerController GetLocalPlayer()
    {
        if (!_playerDictionary.TryGetValue(NetworkManager.Singleton.LocalClientId, out PlayerController player)) return null;
        return player;
    }

    public PlayerController GetPlayer(ulong clientId)
    {
        if (!_playerDictionary.TryGetValue(clientId, out PlayerController player)) return null;
        return player;
    }

    public NetworkPlayerInput GetPlayerInputLocalTick(ulong clientId, int localTick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerInputLocalTick(localTick);
    }

    public NetworkPlayerInput GetPlayerInputServerTick(ulong clientId, int serverTick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerInputServerTick(serverTick);
    }

    public NetworkPlayerInput GetPlayerInputLastReceivedServerTick(ulong clientId, int serverTick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerInputLastReceivedServerTick(serverTick);
    }

    public NetworkPlayerState GetPlayerState(ulong clientId, int tick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerState(tick);
    }

    public void SetPlayerInputLocalTick(ulong clientId, NetworkPlayerInput playerInput)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerInputLocalTick(playerInput);
    }

    public void SetPlayerInputServerTick(ulong clientId, NetworkPlayerInput playerInput)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerInputServerTick(playerInput);
    }

    public void SetPlayerState(ulong clientId, NetworkPlayerState playerState)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerState(playerState);
    }

    public void RegisterPlayer(ulong clientId, PlayerController controller)
    {
        if (_playerDictionary.ContainsKey(clientId)) return;
        _playerDictionary.Add(clientId, controller);
        _playerHistoryDictionary.Add(clientId, new PlayerHistory());

        if (clientId == NetworkManager.Singleton.LocalClientId)
            LocalPlayerRegistered?.Invoke();
        PlayerRegistered?.Invoke();
    }

    public void UnregisterPlayer(ulong clientId)
    {
        if (!_playerHistoryDictionary.ContainsKey(clientId)) return;
        _playerDictionary.Remove(clientId);
        _playerHistoryDictionary.Remove(clientId);

        if (clientId == NetworkManager.Singleton.LocalClientId)
            LocalPlayerUnregistered?.Invoke();
        PlayerUnregisterd?.Invoke();
    }

    public void OnPlayerDead(ulong killerId, ulong victimId)
    {
        if (!_playerKillDictionary.TryGetValue(killerId, out List<ulong> killList))
        {
            killList = new();
            _playerKillDictionary.Add(killerId, killList);
        }
        killList.Add(victimId);
        PlayerDead?.Invoke(new KillData(killerId, victimId));
    }

    public void CleanUpPlayer(Transform targetTransform)
    {
        foreach (PlayerController player in _playerDictionary.Values)
        {
            player.TargetDetection.RemoveTarget(targetTransform);
        }
    }
}
