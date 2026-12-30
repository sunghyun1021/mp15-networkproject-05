using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private int _nextSpawnIndex;
    private readonly HashSet<ulong> _spawnedClients = new HashSet<ulong>();
    private bool _isSceneLoaded;

    private void OnEnable()
    {
        if(NetworkManager.Singleton == null || NetworkManager.Singleton.SceneManager == null) return;

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton == null)return;
        if (NetworkManager.Singleton.SceneManager != null)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
        }
    }

    

    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if(sceneName != gameObject.scene.name) return;
        _isSceneLoaded = true;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            TrySpawnPlayer(clientId);
        }
    }
    private void HandleClientConnected(ulong clientId)
    {
        if(!NetworkManager.Singleton.IsServer || !_isSceneLoaded)return;
        TrySpawnPlayer(clientId);
    }
    private void HandleClientDisconnected(ulong clientId)
    {
        if(!NetworkManager.Singleton.IsServer) return; 
        _spawnedClients.Remove(clientId);
    }

    private void TrySpawnPlayer(ulong clientId)
    {
        if(_spawnedClients.Contains(clientId)) return;
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client) &&
            client.PlayerObject != null)
        {
            _spawnedClients.Add(clientId);
            return;
        }

        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            Debug.Log($"PlayerSpawner : {name} spawnPoints가 비어 있음");
            return;
        }
        Transform point = _spawnPoints[_nextSpawnIndex % _spawnPoints.Length];
        _nextSpawnIndex++;
        
        NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId, true);
        _spawnedClients.Add(clientId);
    }
    
}
