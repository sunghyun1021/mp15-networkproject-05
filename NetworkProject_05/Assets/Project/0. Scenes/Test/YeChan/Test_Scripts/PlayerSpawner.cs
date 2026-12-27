using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Networking.Transport;

public class PlayerSpawner : NetworkBehaviour
{
    private const string BATTLE_SCENE = "Test_Battle";
    private const int NO_SPAWN_POINT = -1;
    [SerializeField] private Transform[] _playerSpawnPoints;
    [SerializeField] private NetworkObject _playerPrefab;

    private Dictionary<ulong, int> spawnPointByClient = new  Dictionary<ulong, int>();

    public override void OnNetworkSpawn()
    {
        BindNetworkEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkEvents();
    }

    private void BindNetworkEvents()
    {
        if(!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEnvetCompleted;
        NetworkManager.OnConnectionEvent += HandleConnectionEvents;
    }

    private void UnbindNetworkEvents()
    {
        if(!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEnvetCompleted;
        if(NetworkManager == null) return;
        NetworkManager.OnConnectionEvent -= HandleConnectionEvents;
    }

    private void HandleLoadEnvetCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimeOut)
    {
        if (sceneName != BATTLE_SCENE) return;
        foreach (ulong clientId in clientsCompleted)
        {
            SpawnPlayer(clientId);
        }
    }

    private void HandleConnectionEvents(NetworkManager networkManager, ConnectionEventData eventData)
    {
        if(eventData.EventType !=ConnectionEvent.ClientConnected) return;
        SpawnPlayer(eventData.ClientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        int index = FindEmptySpawnPoints();
        if (index == NO_SPAWN_POINT)
        {
            Debug.LogWarning($"BattlePlacer: 빈 스폰 지점 없음, 클라이언트 {clientId}");
            return;
            spawnPointByClient.Add(clientId, index);
            Transform point = _playerSpawnPoints[index];
            NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
            // 전투가 끝나 Battle이 내려가면 플레이어도 함께 거둠
            player.SpawnAsPlayerObject(clientId, true);
            Debug.Log($"BattlePlacer: 클라이언트 {clientId}, 스폰 지점 {index}");
        }
    }
    private int FindEmptySpawnPoints()
    {
        for (int i = 0; i < _playerSpawnPoints.Length; i++)
        {
            if (!spawnPointByClient.ContainsValue(i)) return i;
        }
        return NO_SPAWN_POINT;
    }   
}
