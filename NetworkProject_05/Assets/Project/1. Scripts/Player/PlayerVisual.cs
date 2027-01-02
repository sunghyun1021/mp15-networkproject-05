using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private GameObject _stencilObject;
    [SerializeField] private GameObject _originalObject;
    [SerializeField] private SkinnedMeshRenderer _stencilMeshRenderer;
    [SerializeField] private SkinnedMeshRenderer _originalMeshRenderer;
    [SerializeField] private PlayerHealthUI _healthUI;
    private bool _isShowing;

    public void Init(bool isOwner)
    {
        if (isOwner)
        {
            _stencilObject.SetActive(false);
            _originalObject.SetActive(true);
        }
        else
        {
            _stencilObject.SetActive(true);
            _originalObject.SetActive(false);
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
        _healthUI.SetHealth();
        _healthUI.gameObject.SetActive(true);
    }

    private void HideUI()
    {
        _healthUI.gameObject.SetActive(false);
    }
}
