using UnityEngine;

public class Animations : MonoBehaviour
{
    [SerializeField] private Animator animator;




    public void AnimationsUpdate(Vector2 input)
    {
        animator.SetFloat("Horizontal", input.x, 0.1f, Time.deltaTime);
        animator.SetFloat("Vertical", input.y, 0.1f, Time.deltaTime);
    }

    public void UpdateRunning(bool isRunning)
    {
        animator.SetBool("IsRunning", isRunning);
    }

    public void UpdateJump(bool isJumping)
    {
        animator.SetBool("IsJumping", isJumping);
    }

    public void SetSpeed(float speedRatio)
    {
        animator.speed = speedRatio;
    }

    public void UpdateAim(bool isAiming)
    {
        animator.SetBool("IsAiming", isAiming);  
    }

  
}
