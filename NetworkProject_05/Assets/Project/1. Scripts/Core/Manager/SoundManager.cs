using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : SingletonBehaviour<SoundManager>
{
    [Header("오디오 믹서")]
    [SerializeField] private AudioMixer _audioMixer;

    [Header("배경음악")]
    [SerializeField] private AudioSource _bgmSource;

    [Header("효과음")]
    [SerializeField] private SfxSource _sfxSourcePrefab;
    [SerializeField] private int _poolSize;

    private void Awake()
    {
        SetSingleton();
        CreatePool();
    }

    private ObjectPool<SfxSource> _sfxSourcePool;

    private void CreatePool()
    {
        _sfxSourcePool = new(_sfxSourcePrefab, transform, true, _poolSize);
    }

    public void PlayBgm(AudioClip clip)
    {
        _bgmSource.clip = clip;
        _bgmSource.loop = true;
        _bgmSource.timeSamples = 0;
        _bgmSource.Play();
    }

    public void PauseBgm()
    {
        _bgmSource.Pause();
    }

    public void ResumeBgm()
    {
        _bgmSource.UnPause();
    }

    /// <summary>
    /// 위치에 상관 없이 효과음 출력
    /// </summary>
    /// <param name="context">재생할 효과음 정보</param>
    public void PlaySfx(SfxContext context)
    {
        SfxSource sfx = _sfxSourcePool.Take();
        sfx.SetReturnCallback(_sfxSourcePool.Return);
        sfx.Play(context, Vector3.zero, false);
    }

    /// <summary>
    /// 지정한 위치에 효과음 출력
    /// </summary>
    /// <param name="context">재생할 효과음 정보</param>
    /// <param name="position">재생할 위치</param>
    public void PlaySfx(SfxContext context, Vector3 position)
    {
        SfxSource sfx = _sfxSourcePool.Take();
        sfx.SetReturnCallback(_sfxSourcePool.Return);
        sfx.Play(context, position, true);
    }

    public void SetBgmVolume(float volume)
    {
        _audioMixer.SetFloat("Bgm", volume);
    }

    public void SetSfxVolume(float volume)
    {
        _audioMixer.SetFloat("Sfx", volume);
    }

    public void SetMasterVolume(float volume)
    {
        _audioMixer.SetFloat("Master", volume);
    }
}
