using UnityEngine;

public class Animations : MonoBehaviour
{
    [SerializeField] private Animator animatorPlayer;
    [SerializeField] private Animator animatorGun;
    public void AnimationsUpdate(Vector2 input)
    {
        animatorPlayer.SetFloat("Horizontal", input.x, 0.1f, Time.deltaTime);
        animatorPlayer.SetFloat("Vertical", input.y, 0.1f, Time.deltaTime);
    }

    public void UpdateRunning(bool isRunning)
    {
        animatorPlayer.SetBool("IsRunning", isRunning);
    }

    public void UpdateJump(bool isJumping)
    {
        animatorPlayer.SetBool("IsJumping", isJumping);
    }
    public void UpdateAim(bool isAiming)
    {
        animatorPlayer.SetBool("IsAiming", isAiming);
    }
    public void ShootOnceGunAnimation()
    {
        animatorGun.Play("m1a1_boltOpen", 0, 0f);
    }

    public void UpdateShooting(bool isShooting)
    {
        animatorPlayer.SetBool("IsShooting", isShooting);
    }

    public void UpdateReloading(bool isReloading)
    {
        animatorPlayer.SetBool("IsReloading", isReloading);
    }

    public void SetSpeedMultiplier(float speed)
    {
        animatorPlayer.SetFloat("SpeedMultiplier", speed);
    }

    public void SetRunMultiplier(float speed)
    {
        animatorPlayer.SetFloat("RunMultiplier", speed);
    }
    public void SetReloadMultiplier(float speed)
    {
        animatorPlayer.SetFloat("ReloadMultiplier", speed);
    }

    public void SetShootMultiplier(float speed)
    {
        animatorPlayer.SetFloat("ShootMultiplier", speed);
    }

    public void UpdatePlayerDead(bool isDead)
    {
        animatorPlayer.SetBool("IsDead", isDead);
    }



}
