using UnityEngine;

public class PlayerAttackEffect : MonoBehaviour
{
    [SerializeField] private EffectBase _bulletEffectPrefab;

    public void Play(Vector3 start, Vector3 end)
    {
        EffectManager.Instance.PlayTrail(_bulletEffectPrefab, start, end);
    }
}
