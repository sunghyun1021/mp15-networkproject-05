using Unity.Netcode;
using UnityEngine;

public class NetworkEffectBridge : NetworkBehaviour
{
    public static NetworkEffectBridge Instance { get; private set; }

    public override void OnNetworkSpawn() => Instance = this;
    public override void OnNetworkDespawn() { if (Instance == this) Instance = null; }

    public void RequestPlayEffect(EffectBase prefab, Transform targetTransform) => RequestPlayEffect(prefab, targetTransform.position, targetTransform.rotation);

    public void RequestPlayEffect(EffectBase prefab, Vector3 position, Quaternion rotation)
    {
        EffectManager.Instance.PlayEffect(prefab, position, rotation);
        if (!TryGetIndex(prefab, out int index)) return;
        PlayEffectRpc(index, position, rotation);
    }

    public void RequestPlayTrail(EffectBase prefab, Vector3 start, Vector3 end)
    {
        EffectManager.Instance.PlayTrail(prefab, start, end);
        if (!TryGetIndex(prefab, out int index)) return;
        PlayTrailRpc(index, start, end);
    }

    public void ReqeustPlayAura(EffectBase prefab, Transform target)
    {
        EffectManager.Instance.PlayAura(prefab, target);
        if (!TryGetIndex(prefab, out int index) || !TryGetNetworkObject(target, out NetworkObject networkTarget)) return;
        PlayAuraRpc(index, networkTarget);
    }

    public void ReqeustStopAura(EffectBase prefab, Transform target)
    {
        EffectManager.Instance.StopAura(prefab, target);
        if (!TryGetIndex(prefab, out int index) || !TryGetNetworkObject(target, out NetworkObject networkTarget)) return;
        StopAuraRpc(index, networkTarget);
    }

    private bool TryGetIndex(EffectBase prefab, out int index)
    {
        if (!IsSpawned) index = -1;
        else index = EffectManager.Instance.GetPrefabIndex(prefab);

        return index >= 0;
    }

    private bool TryGetNetworkObject(Transform target, out NetworkObject networkTarget)
    {
        networkTarget = target.GetComponent<NetworkObject>();
        return networkTarget != null;
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlayEffectRpc(int index, Vector3 position, Quaternion rotation)
    {
        EffectManager.Instance.PlayEffect(EffectManager.Instance.GetPrefabByIndex(index), position, rotation);
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlayTrailRpc(int index, Vector3 start, Vector3 end) {
        EffectManager.Instance.PlayTrail(EffectManager.Instance.GetPrefabByIndex(index), start, end);
    } 

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlayAuraRpc(int index, NetworkObjectReference targetReference)
    {
        if (!targetReference.TryGet(out NetworkObject targetNetObj)) return;
        EffectManager.Instance.PlayAura(EffectManager.Instance.GetPrefabByIndex(index), targetNetObj.transform);
    }

    [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Everyone)]
    private void StopAuraRpc(int index, NetworkObjectReference targetReference)
    {
        if (!targetReference.TryGet(out NetworkObject targetNetObj)) return;
        EffectManager.Instance.StopAura(EffectManager.Instance.GetPrefabByIndex(index), targetNetObj.transform);
    }
}
