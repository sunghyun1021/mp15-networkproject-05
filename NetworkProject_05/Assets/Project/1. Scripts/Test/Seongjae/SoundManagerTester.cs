using UnityEngine;
using UnityEngine.InputSystem;

public class SoundManagerTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _testAction;
    [SerializeField] private AudioClip _bgm;
    [SerializeField] private SfxContext _sfxContext;
    [Range(-20.0f, 10.0f)][SerializeField] private float _masterVolume = 0.0f;
    [Range(-20.0f, 10.0f)][SerializeField] private float _bgmVolume = 0.0f;
    [Range(-20.0f, 10.0f)][SerializeField] private float _sfxVolume = 0.0f;

    private bool _isPlaying;

    private void OnEnable()
    {
        ActiveInputActions();
        BindInputActions();
    }

    private void OnDisable()
    {
        DeactiveInputActions();
        UnbindInputActions();
    }

    private void HandleTestAction(InputAction.CallbackContext context)
    {
        PlayBgm(); 
    }

    private void PlaySfx()
    {
        SoundManager.Instance.SetMasterVolume(_masterVolume);
        SoundManager.Instance.SetBgmVolume(_bgmVolume);
        SoundManager.Instance.SetSfxVolume(_sfxVolume);
        SoundManager.Instance.PlaySfx(_sfxContext, transform.position);
    }

    private void PlayBgm()
    {
        SoundManager.Instance.SetMasterVolume(_masterVolume);
        SoundManager.Instance.SetBgmVolume(_bgmVolume);

        if (!_isPlaying) SoundManager.Instance.PlayBgm(_bgm);
        else SoundManager.Instance.PauseBgm();

        _isPlaying = !_isPlaying;
    }

    private void ActiveInputActions()
    {
        _testAction.action.Enable();
    }

    private void DeactiveInputActions()
    {
        _testAction.action.Disable();
    }

    private void BindInputActions()
    {
        _testAction.action.performed += HandleTestAction;
    }

    private void UnbindInputActions()
    {
        _testAction.action.performed -= HandleTestAction;
    }
}
