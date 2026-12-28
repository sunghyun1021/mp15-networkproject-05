using UnityEngine;

public class TestSpinner : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed = 120.0f;

    private void FixedUpdate() => Rotate();

    private void Rotate()
    {
        transform.Rotate(Vector3.up * _rotateSpeed * Time.fixedDeltaTime);
    }
}
