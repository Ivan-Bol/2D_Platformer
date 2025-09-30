using UnityEngine;

[RequireComponent(typeof(Animator))]
public class HeroAnimator: MonoBehaviour
{
    private Animator _animator;

    private readonly int Running = Animator.StringToHash(nameof(Running));
    private readonly int Jumping = Animator.StringToHash(nameof(Jumping));

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _animator.SetBool(Running, false);
        _animator.SetBool(Jumping, false);
    }

    public void LaunchRunAnimation()
    {
        _animator.SetBool(Running, true);
    }

    public void LaunchJumpAnimation()
    {
        _animator.SetBool(Jumping, true);
    }
}