using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum FireMode
{
    RapidFire,
    BurstFire,
    SingleFire
}
public class Gun : MonoBehaviour
{
    private FireMode fireMode = FireMode.SingleFire;

    [Header("Gun Parameters")]
    [SerializeField] private float singleFireCooldown = 0.5f;
    [SerializeField] private float rapidFireCooldown = 0.1f;
    [SerializeField] private float burstFireCooldown = 0.1f;
    [SerializeField] private float burstDelay = 1f;
    [SerializeField] private int burstCount = 3;

    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform ejection;

    [SerializeField] private int maxAmmo = 90;
    [SerializeField] private int maxMagazine = 30;
    [SerializeField] private int currentMagazine;
    [SerializeField] private float reloadCooldown = 3f;

    private bool isReloading;
    private bool canFire;
    private bool isShooting;

    public bool IsReloading => isReloading;

    [SerializeField] Animations animations;

    [SerializeField] private MouseLook mouseLook;

    [SerializeField] private TMP_Text ammoText;

     [SerializeField] private ReloadCircle circle;

    private void Start()
    {
        currentMagazine = maxMagazine;
        isReloading = false;
        canFire = true;
        isShooting = false;
        UpdateAmmoUI();
    }
    private void UpdateAmmoUI()
    {
        ammoText.text = currentMagazine.ToString() + "/" + maxAmmo.ToString();
        if (isReloading)
        {
            circle.StartReload(reloadCooldown);
        }
        
    }
    public void ChangeFireModeToSingleFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.SingleFire;
        }
    }

    public void ChangeFireModeToBurstFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.BurstFire;
        }
    }

    public void ChangeFireModeToRapidFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.RapidFire;
        }
    }

    public void ReloadWeapon(InputAction.CallbackContext context)
    {
        if (context.started && !isReloading && currentMagazine!=maxMagazine && maxAmmo>0)
        {
            StartCoroutine(Reload());
        }
    }

    public void FireFromWeapon(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isShooting = true;
        }
        else if (context.canceled)
        {
            isShooting = false;
        }
    }

    private void Update()
    {
        if (isShooting && canFire && !isReloading && mouseLook.IsAiming)
        {
            Fire();
            animations.UpdateShooting(true);
        }
        else
        {
            animations.UpdateShooting(false);
        }
   
    }

    private void Fire()
    {
        switch (fireMode)
        {
            case FireMode.SingleFire:
                HandleSingleFire();
                break;
            case FireMode.RapidFire:
                HandleRapidFire();
                break;
            case FireMode.BurstFire:
                HandleBurstFire();
                break;
            default:
                Debug.LogError("Invalid firemode");
                break;
        }
    }

    private void HandleSingleFire()
    {
        CreateBullet();
        StartCooldown(singleFireCooldown);
    }

    private void HandleRapidFire()
    {
        CreateBullet();
        StartCooldown(rapidFireCooldown);
    }
    private void HandleBurstFire()
    {
        StartCoroutine(BurstFire());
    }

    private void CreateBullet()
    {
        if (currentMagazine > 0)
        {
            currentMagazine--;
            UpdateAmmoUI();
            Camera cam = Camera.main;
            Vector3 rayOrigin = cam.transform.position;
            Vector3 rayDirection = cam.transform.forward;

            Vector3 targetPoint;

            if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 100f))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = rayOrigin + rayDirection * 100f;
            }

            // Step 2: Calculate direction from muzzle to target point
            Vector3 direction = (targetPoint - muzzle.position).normalized;
            Quaternion bulletRotation = Quaternion.LookRotation(direction);

            // Step 3: Spawn bullet with adjusted direction
            ObjectPoolController.Instance.GetBulletFromPool(muzzle.position, bulletRotation);

            // Step 4: Eject bullet case as usual
            ObjectPoolController.Instance.GetBulletCaseFromPool(ejection.position, ejection.rotation);

        }
        else if (!isReloading && maxAmmo > 0)
        {
            
            StartCoroutine(Reload());
        }
    }

    private void StartCooldown(float cooldown)
    {
        StartCoroutine(CoolDown(cooldown));
    }

    IEnumerator CoolDown(float cooldown)
    {
        canFire = false;
        yield return new WaitForSeconds(cooldown);
        canFire = true;
    }
    private IEnumerator Reload()
    {
       

        isReloading = true;
        float reloadMultiplier = 3.3f / reloadCooldown;
        animations.SetReloadMultiplier(reloadMultiplier);
        animations.UpdateReloading(true);
        
        UpdateAmmoUI();
        yield return new WaitForSeconds(reloadCooldown);

        int ammoNeeded = maxMagazine - currentMagazine;
        if (maxAmmo > 0)
        {
            if (maxAmmo < ammoNeeded)
            {
                currentMagazine += maxAmmo;
                maxAmmo = 0;
            }
            else
            {
                currentMagazine += ammoNeeded;
                maxAmmo -= ammoNeeded;
            }
        }
        
        isReloading = false;
        animations.UpdateReloading(false);
        UpdateAmmoUI();
    }
    IEnumerator BurstFire()
    {
        canFire = false;
        animations.UpdateShooting(true);
        for (int i = 0; i < burstCount; i++)
        {
            CreateBullet();
            yield return new WaitForSeconds(burstFireCooldown);
        }
        yield return new WaitForSeconds(burstDelay);
        animations.UpdateShooting(false);
        canFire = true;
    }
}
