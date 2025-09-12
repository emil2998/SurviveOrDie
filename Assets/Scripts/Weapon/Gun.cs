using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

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

    [SerializeField] private GameObject decalPrefab; // prefab must contain a SpriteRenderer (no collider)
    [SerializeField] private float decalOffset = 0.01f; // small offset to avoid z-fighting
    [SerializeField] private float decalLifetime = 15f; // destroy after this (or use pooling)

    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject[] enemyImpactPrefabs;

    [SerializeField] private ShakeCameraEffect shakeCameraEffect;
    private void Start()
    {
        currentMagazine = maxMagazine;
        isReloading = false;
        canFire = true;
        isShooting = false;
        UpdateAmmoUI();
    }

    private void PlayMuzzleFlash()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

    }

    private void SpawnEnemyImpact(RaycastHit hit, int prefabIndex)
    {
        Vector3 spawnPos = hit.point + hit.normal * 0.01f;
        Quaternion spawnRot = Quaternion.LookRotation(hit.normal);
        GameObject effect = Instantiate(enemyImpactPrefabs[prefabIndex], spawnPos, spawnRot);
        Destroy(effect, 5f);
    }


    private void SpawnDecal(RaycastHit hit)
    {
        if (decalPrefab == null) return;
        Vector3 spawnPos = hit.point + hit.normal * decalOffset;
        Quaternion spawnRot = Quaternion.LookRotation(hit.normal);
        spawnRot *= Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        GameObject d = Instantiate(decalPrefab, spawnPos, spawnRot);
        if (hit.collider != null) d.transform.SetParent(hit.collider.transform, true);
        Destroy(d, decalLifetime);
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
        if (context.started && !isReloading && currentMagazine != maxMagazine && maxAmmo > 0)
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
        }
    }

    private void Fire()
    {

        switch (fireMode)
        {
            case FireMode.SingleFire:
                HandleSingleFire();
                animations.SetShootMultiplier(1.2f / singleFireCooldown);

                break;
            case FireMode.RapidFire:
                HandleRapidFire();
                animations.SetShootMultiplier(1.2f / rapidFireCooldown);

                break;
            case FireMode.BurstFire:
                HandleBurstFire();
                animations.SetShootMultiplier(1.2f / burstFireCooldown);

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

            animations.UpdateShooting(true);
            animations.ShootOnceGunAnimation();
            PlayMuzzleFlash();
            shakeCameraEffect.Shake();
            currentMagazine--;
            UpdateAmmoUI();
            Camera cam = Camera.main;
            Vector3 rayOrigin = cam.transform.position;
            Vector3 rayDirection = cam.transform.forward;

            Vector3 targetPoint;

            if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 100f))
            {
                targetPoint = hit.point;
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Hitboxes"))
                {
                    SpawnEnemyImpact(hit, 0);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Metal"))
                {
                    SpawnEnemyImpact(hit, 1);
                    SpawnDecal(hit);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Wood"))
                {
                    SpawnEnemyImpact(hit, 2);
                    SpawnDecal(hit);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Stone"))
                {
                    SpawnEnemyImpact(hit, 3);
                    SpawnDecal(hit);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Level"))
                {
                    SpawnEnemyImpact(hit, 4);
                    SpawnDecal(hit);
                }


            }
            else
            {
                targetPoint = rayOrigin + rayDirection * 100f;
            }

            Vector3 direction = (targetPoint - muzzle.position).normalized;
            Quaternion bulletRotation = Quaternion.LookRotation(direction);

            ObjectPoolController.Instance.GetBulletFromPool(muzzle.position, bulletRotation);
            ObjectPoolController.Instance.GetBulletCaseFromPool(ejection.position, ejection.rotation);
        }
        else if (!isReloading && maxAmmo > 0)
        {

            StartCoroutine(Reload());
        }
        else if (currentMagazine < 0)
        {
            animations.UpdateShooting(false);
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
        animations.UpdateShooting(false);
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

        for (int i = 0; i < burstCount; i++)
        {
            CreateBullet();
            yield return new WaitForSeconds(burstFireCooldown);
            animations.UpdateShooting(false);
        }
        yield return new WaitForSeconds(burstDelay);

        canFire = true;
    }
}
