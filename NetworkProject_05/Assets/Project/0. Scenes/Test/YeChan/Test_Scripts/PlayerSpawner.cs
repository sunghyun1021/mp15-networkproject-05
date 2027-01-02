using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private LobbyProperties _lobbyProperty;
    [SerializeField] private Transform[] _spawnPoints;

    private readonly Dictionary<ulong, string> _requests = new();

    private int _nextSpawnIndex;
    public event Action OnAllPlayerSpawned;

    public override void OnNetworkSpawn() => SpawnPlayers();

    private void SpawnPlayers()
    {
        ISession session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();
        session.CurrentPlayer.Properties.TryGetValue(_lobbyProperty.SkinKey, out PlayerProperty skinName);

        RequestSpawnRpc(NetworkManager.LocalClientId, skinName.Value);
    }

    private void CheckAllSpawned()
    {
        bool allSpawned = true;

        foreach(NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            if(client.PlayerObject == null)
            {
                allSpawned = false;
                break;
            }
        }

        if (allSpawned) AllSpawnedRpc();
    }

    [Rpc(SendTo.Server)]
    private void RequestSpawnRpc(ulong clientId, string skinName)
    {
        _requests[clientId] = skinName;

        if (_requests.Count < NetworkManager.ConnectedClientsIds.Count) return;

        foreach (var request in _requests) SpawnPlayer(request.Key, request.Value);

        CheckAllSpawned();
    }

    private void SpawnPlayer(ulong clientId, string skinName)
    {
        if (!NetworkManager.ConnectedClients.TryGetValue(clientId, out NetworkClient client)) return;
        if (client.PlayerObject != null) return;

        Transform point = _spawnPoints[_nextSpawnIndex++ % _spawnPoints.Length];
        NetworkObject player = Instantiate(
            _lobbyProperty.SearchPrefabByName(skinName), point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId, true);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AllSpawnedRpc()
    {
        Debug.Log("PlayerSpawner : 전원 소환 완료");
        OnAllPlayerSpawned?.Invoke();
    }
}
