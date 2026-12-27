using Unity.Netcode;
using UnityEngine;

public class NetworkEffectBridge : NetworkBehaviour
{
    public static NetworkEffectBridge Instance { get; private set; }

    public override void OnNetworkSpawn() => Instance = this;
    public override void OnNetworkDespawn() { if (Instance == this) Instance = null; }

    /// <summary>
    /// 지점에 이펙트 호출 (멀티)
    /// </summary>
    /// <param name="prefab">이펙트 프리팹</param>
    /// <param name="target">소환 지점</param>
    public void RequestPlayEffect(EffectBase prefab, Transform target)
    {
        RequestPlayEffect(prefab, target.position, target.rotation);
    }

    /// <summary>
    /// 지점에 이펙트 호출 (멀티)
    /// </summary>
    /// <param name="prefab">이펙트 프리팹</param>
    /// <param name="position">소환 위치</param>
    /// <param name="rotation">회전값</param>
    public void RequestPlayEffect(EffectBase prefab, Vector3 position, Quaternion rotation)
    {
        EffectManager.Instance.PlayEffect(prefab, position, rotation);
        if (!TryGetIndex(prefab, out int index)) return;
        PlayEffectRpc(index, position, rotation);
    }

    /// <summary>
    /// 움직이는 이펙트 호출 (멀티)
    /// </summary>
    /// <param name="prefab">이펙트 프리팹</param>
    /// <param name="start">시작 지점</param>
    /// <param name="end">종료 지점</param>
    public void RequestPlayTrail(EffectBase prefab, Vector3 start, Vector3 end)
    {
        EffectManager.Instance.PlayTrail(prefab, start, end);
        if (!TryGetIndex(prefab, out int index)) return;
        PlayTrailRpc(index, start, end);
    }

    /// <summary>
    /// 대상을 따라다니는 이펙트 호출 (멀티)
    /// </summary>
    /// <param name="prefab">이펙트 프리팹</param>
    /// <param name="target">추적 대상</param>
    public void ReqeustPlayAura(EffectBase prefab, Transform target)
    {
        EffectManager.Instance.PlayAura(prefab, target);
        if (!TryGetIndex(prefab, out int index) || !TryGetNetworkObject(target, out NetworkObject networkTarget)) return;
        PlayAuraRpc(index, networkTarget);
    }

    /// <summary>
    /// 대상을 따라다니는 이펙트 종료 (멀티)
    /// </summary>
    /// <param name="prefab">이펙트 프리팹</param>
    /// <param name="target">추적 대상</param>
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
