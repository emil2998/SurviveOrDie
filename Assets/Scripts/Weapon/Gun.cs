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
    [SerializeField] private float range = 100f;

    [SerializeField][Range(0f, 5f)] private float spreadAngle = 1f; // degrees
    [SerializeField] private float bulletDamage = 25f;

    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform ejection;

    [SerializeField] private int maxAmmo = 90;
    [SerializeField] private int maxMagazine = 30;
    [SerializeField] private int currentMagazine;
    [SerializeField] private float reloadCooldown = 3f;

    [SerializeField] private LayerMask hitMask; // set to Enemy/Level/Metal/Wood/Stone
    private bool isReloading;
    private bool canFire;
    private bool isShooting;

    public bool IsReloading => isReloading;

    [SerializeField] Animations animations;

    [SerializeField] private MouseLook mouseLook;

    [SerializeField] private TMP_Text ammoText;

    [SerializeField] private TMP_Text firemodeText;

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
        UpdateFiremodeUI();
    }

    public void AddAmmoFromPickup(int ammo)
    {
        maxAmmo += ammo;
        UpdateAmmoUI();
    }

    private void PlayMuzzleFlash()
    {
        if (muzzleFlash == null) return;
        if (!muzzleFlash.isPlaying)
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

    private void UpdateFiremodeUI()
    {
        if(fireMode == FireMode.SingleFire)
        {
            firemodeText.text = "MODE: SINGLE";
        }
        else if (fireMode == FireMode.BurstFire)
        {
            firemodeText.text = "MODE: BURST";
        }
        else if (fireMode == FireMode.RapidFire)
        {
            firemodeText.text = "MODE: RAPID";
        }


    }
    public void ChangeFireModeToSingleFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.SingleFire;
            UpdateFiremodeUI();
            spreadAngle = 0.5f;
        }
    }

    public void ChangeFireModeToBurstFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.BurstFire;
            UpdateFiremodeUI();
            spreadAngle = 1f;
        }
    }

    public void ChangeFireModeToRapidFire(InputAction.CallbackContext context)
    {
        if (context.performed && !isShooting)
        {
            fireMode = FireMode.RapidFire;
            UpdateFiremodeUI();
            spreadAngle = 2f;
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
        DoShoot();
        StartCooldown(singleFireCooldown);
    }

    private void HandleRapidFire()
    {
        DoShoot();
        StartCooldown(rapidFireCooldown);
    }
    private void HandleBurstFire()
    {
        StartCoroutine(BurstFire());
    }

    private void DoShoot()
    {
        if (currentMagazine <= 0)
        {
            animations.UpdateShooting(false);
            if (!isReloading && maxAmmo > 0)
            {
                StartCoroutine(Reload());
                
            }
            return;
        }

        //actually consume ammo first
        currentMagazine--;
        UpdateAmmoUI();

        //visuals/effects
        animations.UpdateShooting(true);
        animations.ShootOnceGunAnimation();
        PlayMuzzleFlash();
        AudioManager.Instance.PlayAtPosition("Shooting", muzzle.position);
        shakeCameraEffect.Shake();
        

        Camera cam = Camera.main;
        Vector3 cameraOrigin = cam.transform.position;
        Vector3 cameraForwardDirection = cam.transform.forward;

        bool cameraHitFound = Physics.Raycast(cameraOrigin, cameraForwardDirection, out RaycastHit cameraHit, range, hitMask);

        // determine base direction (toward camera hit point if present, else camera forward)
        Vector3 baseDirection = cameraHitFound ? (cameraHit.point - muzzle.position).normalized : cam.transform.forward;
        //apply spread
       // Debug.Log(spreadAngle);
        Vector3 shotDir = ApplySpread(baseDirection, spreadAngle);

        Debug.DrawRay(muzzle.position, shotDir * 10f, Color.red, 0.5f);
        float angle = Vector3.Angle(baseDirection, shotDir);
        //Debug.Log($"spreadAngle (deg): {spreadAngle:F2} | shotOffsetAngle: {angle:F2}");

        // muzzle raycast (what the bullet actually encounters)
        bool muzzleHitFound = Physics.Raycast(muzzle.position, shotDir, out RaycastHit muzzleHit, range, hitMask);

        // default visual target (far)
        Vector3 visualTarget = muzzle.position + shotDir * range;

        // Strict anti-cheat:
        // If camera hit something, verify muzzle can reach that camera-hit collider.
        // If both hit same collider -> VALID camera+ muzzle hit => apply damage to that collider.
        // Otherwise apply damage to what muzzle actually hit (obstruction).
        /* if (cameraHitFound)
         {
             float distToCameraHit = Vector3.Distance(muzzle.position, cameraHit.point);
             bool verifyFound = Physics.Raycast(muzzle.position, (cameraHit.point - muzzle.position).normalized, out RaycastHit verify, distToCameraHit + 0.01f, hitMask);

                 if (verifyFound && verify.collider == cameraHit.collider)
                 {
                 // camera and muzzle agree on the same collider -> apply damage/effects to that collider
                 HandleHit(verify);
                 visualTarget = verify.point;
             }
             else
             {
                 // blocked: apply whatever muzzle hit (if any)
                 if (muzzleHitFound)
                 {
                     HandleHit(muzzleHit);
                     visualTarget = muzzleHit.point;
                 }
             }
         }
         else
         {
             // camera did not hit anything -> fallback to muzzle result
             if (muzzleHitFound)
             {
                 HandleHit(muzzleHit);
                 visualTarget = muzzleHit.point;
             }
         }*/
        bool shotRayHit = Physics.Raycast(muzzle.position, shotDir, out RaycastHit shotHit, range, hitMask);
        if (cameraHitFound && shotRayHit && shotHit.collider == cameraHit.collider)
        {
            // shot direction hits the same collider as camera aim -> accept shotHit
            HandleHit(shotHit);
            visualTarget = shotHit.point;
        }
        else
        {
            // If the shot ray hit something (obstruction or intended), use that.
            if (shotRayHit)
            {
                HandleHit(shotHit);
                visualTarget = shotHit.point;
            }
            else
            {
                // shot ray didn't hit anything.
                // Optionally, if camera found something but shot missed (due to spread), do NOT apply the camera hit.
                // This preserves spread behavior (i.e., bullets can miss even if camera aimed at target).
                // If you *want* camera-assisted aim (so camera makes shots "snap" to target when close),
                // you can add an angle tolerance check here (see notes below).
                if (cameraHitFound)
                {
                    // OPTIONAL: fallback to camera hit only if muzzle can reach camera target (unspread direction)
                    float distToCameraHit = Vector3.Distance(muzzle.position, cameraHit.point);
                    if (!Physics.Raycast(muzzle.position, (cameraHit.point - muzzle.position).normalized, distToCameraHit + 0.01f, hitMask))
                    {
                        // nothing between muzzle and camera hit -> you may choose to accept camera hit,
                        // but this ignores spread and will look like "laser" — so I'm NOT accepting it here.
                    }
                    // leaving visualTarget as muzzle.position + shotDir * range (no hit)
                }
            }
        }
        // Get bullet from pool and tell it the target, Spawn visual projectile (tracer)
        GameObject bulletObj = ObjectPoolController.Instance.GetBulletFromPool(muzzle.position, Quaternion.LookRotation(shotDir));
        if (bulletObj != null)
        {
            Bullet b = bulletObj.GetComponent<Bullet>();
            if (b != null) b.SetTarget(visualTarget);
        }

        // shell ejection
        ObjectPoolController.Instance.GetBulletCaseFromPool(ejection.position, ejection.rotation);
    }

    private Vector3 ApplySpread(Vector3 forward, float angleDegrees)
    {
        /*
        if (angleDegrees <= 0f) return forward;
        // Convert cone angle to tangent to offset by x/y in camera space
        float angleRad = Mathf.Deg2Rad * angleDegrees;
        float tan = Mathf.Tan(angleRad);

        // build local basis for the forward vector
        Vector3 up = Vector3.up;
        if (Mathf.Abs(Vector3.Dot(forward, up)) > 0.999f) up = Vector3.forward; // avoid degenerate cross
        Vector3 right = Vector3.Normalize(Vector3.Cross(up, forward));
        up = Vector3.Normalize(Vector3.Cross(forward, right));

        // pick random point inside circle scaled by tan(angle)
        Vector2 rnd = Random.insideUnitCircle * tan;
        Vector3 perturbed = (forward + right * rnd.x + up * rnd.y).normalized;
        return perturbed;    */

        if (angleDegrees <= 0f) return forward.normalized;

        // convert max angle to radians
        float maxAngleRad = Mathf.Deg2Rad * angleDegrees;

        // uniform sampling on a cone:
        // choose cos(theta) uniformly between cos(maxAngle) and 1
        float cosTheta = Random.Range(Mathf.Cos(maxAngleRad), 1f);
        float sinTheta = Mathf.Sqrt(1f - cosTheta * cosTheta);
        float phi = Random.Range(0f, Mathf.PI * 2f);

        // direction in local space where forward is (0,0,1)
        Vector3 localDir = new Vector3(Mathf.Cos(phi) * sinTheta, Mathf.Sin(phi) * sinTheta, cosTheta);

        // rotate localDir so that its 'forward' aligns with the provided forward vector
        Quaternion rot = Quaternion.FromToRotation(Vector3.forward, forward.normalized);
        Vector3 worldDir = rot * localDir;

        return worldDir.normalized;
    }


    private void HandleHit(RaycastHit hit)
    {
     

        // decide effects & damage by layer/hitbox
        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Hitboxes"))
        {
            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                float finalDamage = CalculateDamage(hit.collider);
                enemy.Damage(finalDamage);
            }
            SpawnEnemyImpact(hit, 0);
        }
        else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Metal"))
        {
            SpawnEnemyImpact(hit, 1);
            SpawnDecal(hit);
            AudioManager.Instance.PlayAtPosition("ImpactMetal", hit.collider.gameObject.transform.position);
        }
        else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Wood"))
        {
            SpawnEnemyImpact(hit, 2);
            SpawnDecal(hit);
            AudioManager.Instance.PlayAtPosition("ImpactWood", hit.collider.gameObject.transform.position);
        }
        else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Level") || hit.collider.gameObject.layer == LayerMask.NameToLayer("Rocks"))
        {
            SpawnEnemyImpact(hit, 3);
            SpawnDecal(hit);
        }
        else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            SpawnEnemyImpact(hit, 4);
            SpawnDecal(hit);
        }
    }

    private float CalculateDamage(Collider c)
    {
        string name = c.gameObject.name;
        switch (name)
        {
            case "HeadHitbox": return bulletDamage * 2f;
            case "ChestHitbox": return bulletDamage;
            case "SpineHitbox": return bulletDamage;
            default: return bulletDamage * 0.5f;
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
            DoShoot();
            yield return new WaitForSeconds(burstFireCooldown);
            animations.UpdateShooting(false);
        }
        yield return new WaitForSeconds(burstDelay);

        canFire = true;
    }
}
