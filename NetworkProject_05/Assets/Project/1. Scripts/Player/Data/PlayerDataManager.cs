using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private Dictionary<ulong, PlayerController> _playerDictionary = new();
    private Dictionary<ulong, PlayerHistory> _playerHistoryDictionary = new();

    public event Action OnLocalPlayerRegistered;
    public event Action OnLocalPlayerUnregistered;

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

    public NetworkPlayerInput GetPlayerInput(ulong clientId, int tick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerInput(tick);
    }

    public NetworkPlayerState GetPlayerState(ulong clientId, int tick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerState(tick);
    }

    public void SetPlayerInput(ulong clientId, NetworkPlayerInput playerInput)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerInput(playerInput);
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
            OnLocalPlayerRegistered?.Invoke();
    }

    public void UnregisterPlayer(ulong clientId)
    {
        if (!_playerHistoryDictionary.ContainsKey(clientId)) return;
        _playerDictionary.Remove(clientId);
        _playerHistoryDictionary.Remove(clientId);

        if (clientId == NetworkManager.Singleton.LocalClientId)
            OnLocalPlayerUnregistered?.Invoke();
    }

    public void CleanUpPlayer(Transform targetTransform)
    {
        foreach (PlayerController player in _playerDictionary.Values)
        {
            player.TargetDetection.RemoveTarget(targetTransform);
        }
    }
}
