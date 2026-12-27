using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private MeshRenderer _stencilObjectMeshRenderer;
    [SerializeField] private MeshRenderer _litMeshRenderer;
    [SerializeField] private PlayerUI _playerUI;
    private bool _isShowing;

    public void Init(bool isOwner)
    {
        if (isOwner)
        {
            _stencilObjectMeshRenderer.gameObject.SetActive(false);
            _litMeshRenderer.gameObject.SetActive(true);
        }
        else
        {
            _stencilObjectMeshRenderer.gameObject.SetActive(true);
            _litMeshRenderer.gameObject.SetActive(false);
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
        _stencilObjectMeshRenderer.shadowCastingMode = ShadowCastingMode.On;
    }

    private void HideShadow()
    {
        _stencilObjectMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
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
