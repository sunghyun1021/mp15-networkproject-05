using System;
using UnityEngine;

public class BulletTester : MonoBehaviour
{
    [SerializeField] private EffectBase _bulletEffect;
    [SerializeField] private EffectBase _testParticleEffect;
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
}
