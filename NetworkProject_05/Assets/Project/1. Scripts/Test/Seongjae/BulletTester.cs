using System;
using UnityEngine;

public class BulletTester : MonoBehaviour
{
    [SerializeField] private EffectBase _bulletEffect;
    [SerializeField] private EffectBase _testParticleEffect;
    [SerializeField] private EffectBase _testAuraEffect;
    [SerializeField] private Transform _target;

    public void PlayLocal()
    {
        EffectManager.Instance.PlayTrail(_bulletEffect, transform.position, _target.position);
        EffectManager.Instance.PlayEffect(_testParticleEffect, transform);
    }

    public void PlayMulti()
    {
        NetworkEffectBridge.Instance.RequestPlayTrail(_bulletEffect, transform.position, _target.position);
        NetworkEffectBridge.Instance.RequestPlayEffect(_testParticleEffect, transform);
    }

    public void PlayMultiAura() => NetworkEffectBridge.Instance.ReqeustPlayAura(_testAuraEffect, _target);

    public void StopMultiAura() => NetworkEffectBridge.Instance.ReqeustStopAura(_testAuraEffect, _target);
}
