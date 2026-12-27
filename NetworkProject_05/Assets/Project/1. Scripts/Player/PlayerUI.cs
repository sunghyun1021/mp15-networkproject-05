using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private Image _healthImage;
    [SerializeField] private float _lerpSpeed;
    private Camera _camera;
    private float _maxHealth => _stats.MaxHealth;

    private void Awake() => Init();
    private void Update() => UpdateHealth();

    public void SetHealth()
    {
        _healthImage.transform.localScale = new Vector3(
            _stats.Health.Value / _stats.MaxHealth,
            _healthImage.transform.localScale.y,
            _healthImage.transform.localScale.z
            );
    }

    private void UpdateHealth()
    {
        float healthRate = _stats.Health.Value / _maxHealth;
        if (Mathf.Abs(_healthImage.transform.localScale.x - healthRate) < 0.01f) return;

        Vector3 currentScale = new Vector3(
                healthRate,
                _healthImage.transform.localScale.y,
                _healthImage.transform.localScale.z
                );

        _healthImage.transform.localScale = Vector3.Lerp(
            _healthImage.transform.localScale, currentScale, _lerpSpeed * Time.deltaTime);
    }
    
    private void Init()
    {
        _camera = Camera.main;
        transform.LookAt(_camera.transform);
        transform.Rotate(Vector3.up * 180f);
    }
}
