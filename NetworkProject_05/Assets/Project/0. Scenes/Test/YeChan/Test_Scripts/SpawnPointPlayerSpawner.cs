using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

public class SpawnPointPlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private int nextSpawnIndex = 0;
    private readonly HashSet<ulong> registeredClients = new HashSet<ulong>();

    private void OnEnable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        }
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted -= HandleServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
        }
    }

    private void HandleServerStarted()
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            return;
        }
        
        TrySpawnForClient(NetworkManager.Singleton.LocalClientId);
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            return;
        }

        TrySpawnForClient(clientId);
    }

    private void TrySpawnForClient(ulong clientId)
    {
        if (registeredClients.Contains(clientId))
        {
            return;
        }

        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            Debug.LogWarning("스폰 포인트가 설정되지 않았습니다.");
            return;
        }

        Transform nextSpawnPoint = _spawnPoints[nextSpawnIndex % _spawnPoints.Length];
        nextSpawnIndex++;

        NetworkObject playerInstance = Instantiate(
            _playerPrefab,
            nextSpawnPoint.position,
            nextSpawnPoint.rotation
        );

        playerInstance.SpawnAsPlayerObject(clientId, destroyWithScene: true);
        registeredClients.Add(clientId);
    }
}
