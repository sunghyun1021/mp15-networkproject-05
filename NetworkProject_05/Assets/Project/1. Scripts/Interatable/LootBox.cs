using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class LootBox : NetworkBehaviour, IInteractable
{
    [SerializeField] private SfxContext _openSfx;
    [SerializeField] private SfxContext _closeSfx;
    public NetworkVariable<bool> IsOpened { get; } = new(false);

    // TODO : 추후 상자에 데이터 정보 연결

    // TODO : 추후 상자 UI 바인딩 전용 액션
    public event Action<LootBox> LocalOpened;
    public event Action<LootBox> LocalClosed;

    private HashSet<ulong> _activeInteractors = new();

    public override void OnNetworkSpawn() => BindVariableEvents();
    public override void OnNetworkDespawn() => UnbindVariableEvents();

    private void HandleOpenStateChanged(bool previous, bool current)
    {
        //SfxContext sfx = current ? _openSfx : _closeSfx;
        //SoundManager.Instance.PlaySfx(sfx, transform.position);
    }

    public void Interact(IInteractor interactor)
    {
        RequestOpenRpc(interactor.ClientId);
        InventoryUIManager.Instance.OpenLootBoxUI();
        OpenBox();
    }

    public void Release(IInteractor interactor)
    {
        RequestCloseRpc(interactor.ClientId);
        InventoryUIManager.Instance.CloseLootBoxUI();
        CloseBox();
    }

    public void OnHoverStarted(IInteractor interactor)
    {
        // TODO : 추후 아웃라인 패키지 도입
        Debug.Log($"{name} : 아웃라인 활성화");
    }

    public void OnHoverFinished(IInteractor interactor)
    {
        // TODO : 추후 아웃라인 패키지 도입
        Debug.Log($"{name} : 아웃라인 비활성화");
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestOpenRpc(ulong requestClientId)
    {
        _activeInteractors.Add(requestClientId);
        IsOpened.Value = _activeInteractors.Count > 0;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestCloseRpc(ulong requestClientId)
    {
        _activeInteractors.Remove(requestClientId);
        IsOpened.Value = _activeInteractors.Count > 0;
    }

    private void OpenBox()
    {
        LocalOpened?.Invoke(this);
    }

    private void CloseBox()
    {
        LocalClosed?.Invoke(this);
    }

    private void BindVariableEvents()
    {
        IsOpened.OnValueChanged += HandleOpenStateChanged;
    }

    private void UnbindVariableEvents()
    {
        IsOpened.OnValueChanged -= HandleOpenStateChanged;
    }
}
