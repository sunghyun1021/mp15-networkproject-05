using Unity.Netcode;
using UnityEngine;

public class DeadBoxSpawner : NetworkBehaviour
{
    [SerializeField] private DeadBox _deadBoxPrefab;

    public override void OnNetworkSpawn() => BindPlayerDeadEvents();
    public override void OnNetworkDespawn() => UnbindPlayerDeadEvents();

    private void SpawnDeadBox(PlayerController player)
    {
        if (!IsServer) return;

        DeadBox deadBox = Instantiate(_deadBoxPrefab, player.transform.position, player.transform.rotation);
        deadBox.Init(player.OwnerClientId);
        deadBox.GetComponent<NetworkObject>().Spawn();
    }

    private void HandlePlayerDeadEvents(KillData killData)
    {
        PlayerController player = PlayerDataManager.Instance.GetPlayer(killData.VictimId);
        if(player == null) return;

        SpawnDeadBox(player);
    }

    private void BindPlayerDeadEvents()
    {
        if (!IsServer) return;
        PlayerDataManager.Instance.PlayerDead += HandlePlayerDeadEvents;
    }

    private void UnbindPlayerDeadEvents()
    {
        if (PlayerDataManager.Instance == null || !IsServer) return;
        PlayerDataManager.Instance.PlayerDead -= HandlePlayerDeadEvents;
    }
}
