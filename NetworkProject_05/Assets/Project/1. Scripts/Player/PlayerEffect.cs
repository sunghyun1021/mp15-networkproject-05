using System;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    [SerializeField] private PlayerAttack _attack;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private EffectBase _bulletEffectPrefab;
    [SerializeField] private SfxContext _attackContext;
    [SerializeField] private SfxContext _reloadStartContext;
    [SerializeField] private SfxContext _reloadEndContext;
    [SerializeField] private SfxContext _hitContext;
    [SerializeField] private SfxContext _deadContext;

    private void OnEnable() => BindPlayerEvents();
    private void OnDisable() => UnbindPlayerEvents();

    public void PlayAttack(Vector3 start, Vector3 end)
    {
        EffectManager.Instance.PlayTrail(_bulletEffectPrefab, start, end);
        SoundManager.Instance.PlaySfx(_attackContext, transform.position); 
    }

    private void PlayReloadStart()
    {
        SoundManager.Instance.PlaySfx(_reloadStartContext, transform.position);
    }

    private void PlayReloadEnd()
    {
        SoundManager.Instance.PlaySfx(_reloadEndContext, transform.position);
    }

    private void PlayHit()
    {
        SoundManager.Instance.PlaySfx(_hitContext, transform.position);
    }

    private void PlayDead()
    {
        SoundManager.Instance.PlaySfx(_deadContext, transform.position);
    }

    private void BindPlayerEvents()
    {
        _attack.StartReloading += PlayReloadStart;
        _attack.FinishReloading += PlayReloadEnd;
        _stats.OnHit += PlayHit;
        _stats.OnDead += PlayDead;
    }

    private void UnbindPlayerEvents()
    {
        _attack.StartReloading -= PlayReloadStart;
        _attack.FinishReloading -= PlayReloadEnd;
        _stats.OnHit -= PlayHit;
        _stats.OnDead -= PlayDead;
    }
}
