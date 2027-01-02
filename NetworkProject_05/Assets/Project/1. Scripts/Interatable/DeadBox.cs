using System;
using UnityEngine;
using Unity.Netcode;

public class DeadBox : NetworkBehaviour, IInteractable
{
    [SerializeField] private SfxContext _openSfx;
    [SerializeField] private SfxContext _closeSfx;

    private ulong _ownerId;

    public override void OnNetworkSpawn()
    {
        
    }

    public override void OnNetworkDespawn()
    {
        
    }

    // TODO : 추후 플레이어 인벤토리 데이터 정보 연동

    // TODO : 추후 사망 상자 UI 바인딩 전용 액션
    public event Action<DeadBox> LocalOpened;
    public event Action<DeadBox> LocalClosed;

    public void Init(ulong ownerId)
    {
        _ownerId = ownerId;
    }

    public void Interact(IInteractor interactor)
    {
        OpenDeadBox();
    }

    public void OnHoverFinished(IInteractor interactor)
    {
        // TODO : 추후 아웃라인 패키지 도입
        Debug.Log($"{name} : 아웃라인 비활성화");
    }

    public void OnHoverStarted(IInteractor interactor)
    {
        // TODO : 추후 아웃라인 패키지 도입
        Debug.Log($"{name} : 아웃라인 활성화");
    }

    public void Release(IInteractor interactor)
    {
        CloseDeadBox();
    }

    private void OpenDeadBox()
    {
        LocalOpened?.Invoke(this);
        //SoundManager.Instance.PlaySfx(_openSfx, transform.position);
    }

    private void CloseDeadBox()
    {
        LocalClosed?.Invoke(this);
        //SoundManager.Instance.PlaySfx(_closeSfx, transform.position);
    }
}
