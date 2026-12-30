using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerAttack _attack;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private Animator _stencilAnimator;
    [SerializeField] private Animator _originalAnimator;

    private const string PARAM_IS_MOVING = "IsMoving";
    private const string PARAM_ISATTACKING = "IsAttacking";
    private const string PARAM_DEAD = "Dead";

    private int _isMovingId = Animator.StringToHash(PARAM_IS_MOVING);
    private int _isAttackingId = Animator.StringToHash(PARAM_ISATTACKING);
    private int _deadId = Animator.StringToHash(PARAM_DEAD);

    private void OnEnable() => BindAnimationEvents();
    private void OnDisable() => UnbindAnimationEvents();

    private void SetIsMoving(bool isMoving)
    {
        _stencilAnimator.SetBool(_isMovingId, isMoving);
        _originalAnimator.SetBool(_isMovingId, isMoving);
    }

    private void SetIsAttacking(bool isAttacking)
    {
        _stencilAnimator.SetBool(_isAttackingId, isAttacking);
        _originalAnimator.SetBool(_isAttackingId, isAttacking);
    }

    private void TriggerDead()
    {
        _stencilAnimator.SetTrigger(_deadId);
        _originalAnimator.SetTrigger(_deadId);
    }

    private void BindAnimationEvents()
    {
        _movement.OnMove += SetIsMoving;
        _attack.OnAttack += SetIsAttacking;
        _stats.OnDead += TriggerDead;
    }

    private void UnbindAnimationEvents()
    {
        _movement.OnMove -= SetIsMoving;
        _attack.OnAttack -= SetIsAttacking;
        _stats.OnDead -= TriggerDead;
    }
}
