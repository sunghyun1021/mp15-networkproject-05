using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer _stencilMeshRenderer;
    [SerializeField] private SkinnedMeshRenderer _originalMeshRenderer;
    [SerializeField] private PlayerUI _playerUI;
    private bool _isShowing;

    public void Init(bool isOwner)
    {
        if (isOwner)
        {
            _stencilMeshRenderer.gameObject.SetActive(false);
            _originalMeshRenderer.gameObject.SetActive(true);
        }
        else
        {
            _stencilMeshRenderer.gameObject.SetActive(true);
            _originalMeshRenderer.gameObject.SetActive(false);
            HideUI();
        }
    }

    public void Show()
    {
        if (_isShowing) return;
        _isShowing = true;
        ShowShadow();
        ShowUI();
    }

    public void Hide()
    {
        if (!_isShowing) return;
        _isShowing = false;
        HideShadow();
        HideUI();
    }

    private void ShowShadow()
    {
        _stencilMeshRenderer.shadowCastingMode = ShadowCastingMode.On;
    }

    private void HideShadow()
    {
        _stencilMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    private void ShowUI()
    {
        _playerUI.SetHealth();
        _playerUI.gameObject.SetActive(true);
    }

    private void HideUI()
    {
        _playerUI.gameObject.SetActive(false);
    }
}
