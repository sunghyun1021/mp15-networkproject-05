using UnityEngine;
using UnityEngine.InputSystem;

public class SoundManagerTester : MonoBehaviour
{
    [SerializeField] private AudioClip _bgm;
    [SerializeField] private SfxContext _sfxContext;
    [Range(-20.0f, 10.0f)][SerializeField] private float _masterVolume = 0.0f;
    [Range(-20.0f, 10.0f)][SerializeField] private float _bgmVolume = 0.0f;
    [Range(-20.0f, 10.0f)][SerializeField] private float _sfxVolume = 0.0f;

    private bool _isPlaying;

    public void PlaySfx()
    {
        SoundManager.Instance.SetMasterVolume(_masterVolume);
        SoundManager.Instance.SetBgmVolume(_bgmVolume);
        SoundManager.Instance.SetSfxVolume(_sfxVolume);
        SoundManager.Instance.PlaySfx(_sfxContext, transform.position);
    }

    public void PlayBgm()
    {
        SoundManager.Instance.SetMasterVolume(_masterVolume);
        SoundManager.Instance.SetBgmVolume(_bgmVolume);

        if (!_isPlaying) SoundManager.Instance.PlayBgm(_bgm);
        else SoundManager.Instance.PauseBgm();

        _isPlaying = !_isPlaying;
    }
}
