using UnityEngine;
using System.Collections;

public class ShootAtMouse : MonoBehaviour
{

    [Header("References")]
    public Transform firePoint;
    public Animator animator;

    [Header("Ammo")]
    [SerializeField]
    private int maxAmmo = 7;
    [SerializeField]
    private int currentAmmo;
    public System.Action<int> OnAmmoChanged;
    [Header("Shooting")]
    public float fireRate;
    float nextShotTime;

    [Header("Reloading")]
    [SerializeField]
    private float reloadTime = 1.2f;
    private bool isReloading = false;

    [Header("Raycast")]
    public float rayDistance = 100f;
    public LayerMask hitLayers;
    public GameObject impactEffect;
    [Header("Bullet Trail")]
    public GameObject bulletTrailPrefab; // Assign Trail prefab in Inspector
    public float trailSpeed = 100f;      // How fast the trail moves

    private bool canReload = false;

    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;

    private PlayerStats playerStats;



    private void Awake()
    {
        currentAmmo = maxAmmo;
        playerStats = GetComponentInParent<PlayerStats>();
    }


    void Update()
    {
        if (PauseMenuManager.isPaused)
            return;
        ShootingInput();
        ReloadInput();  

    }


    void ShootingInput()
    {
        if (GameManager.IsGameOver)
            return;

        if (Input.GetButtonDown("Fire1"))
        {

            if (CanShoot())
            {
                UpdateNextShotTime();
                Shoot();
            }
            else if (currentAmmo <= 0 && !isReloading)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.emptyClickSFX);
            }

        }
      

    }

    void ReloadInput()
    {
        if ((Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(1)) 
            && canReload 
            && !isReloading)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    void Shoot()
    {
        
        EnableReload();
        ConsumeAmmo();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.shootSFX);

        playerStats.RecordShot();
        PlayShootAnimation();
        
        Vector3 endPoint = PerformRaycast();
        SpawnBulletTrail(endPoint);
        if (GameSettings.CameraShakeEnabled)
        {
            ApplyCameraShake();
        }
      
    }

    private bool CanShoot()
    {
        return Time.time >= nextShotTime && currentAmmo > 0 && !isReloading;
    }
    
    void UpdateNextShotTime()
    {
        nextShotTime = Time.time + 1f / fireRate;
    }

    private Vector3 PerformRaycast()
    {

        Vector2 shootDirection = GetShootDirection();
            
        RaycastHit2D hit = Physics2D.Raycast(firePoint.position, shootDirection, rayDistance, hitLayers);
        Vector3 endPoint = firePoint.position + (Vector3)shootDirection * rayDistance;

        if (hit.collider != null)
        {
            endPoint = hit.point;

            EnemyHitbox hitbox = hit.collider.GetComponent<EnemyHitbox>();
            if (hitbox != null)
            {
                hitbox.ApplyHit();
                playerStats.RecordHit();
                
            }
            
            SpawnImpactEffect(hit.point);

        }

        return endPoint;

    }

    IEnumerator MoveTrail(GameObject trail, Vector3 endPoint)
    {
        float time = 0;
        Vector3 startPoint = trail.transform.position;

        while (time < 1f)
        {
            time += Time.deltaTime * trailSpeed / Vector3.Distance(startPoint, endPoint);
            trail.transform.position = Vector3.Lerp(startPoint, endPoint, time);
            yield return null;
        }

        Destroy(trail, 0.2f); // let trail fade before destroying
    }

    void ConsumeAmmo()
    {
        currentAmmo--;
        OnAmmoChanged?.Invoke(currentAmmo);
    }

    void RefillAmmo()
    {
        currentAmmo = maxAmmo;
        OnAmmoChanged?.Invoke(currentAmmo);
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.reloadStartSFX);
        //optional: Play Reload Animation
        // animator.set trigger reload

        yield return new WaitForSeconds(reloadTime);
        RefillAmmo();
        AudioManager.Instance.PlaySFX(AudioManager.Instance.reloadCompleteSFX);
        isReloading = false;
        canReload = false;
    }

    private void SpawnBulletTrail(Vector3 endPoint)
    {
        if (bulletTrailPrefab == null)
            return;

        GameObject trail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity);
        StartCoroutine(MoveTrail(trail, endPoint));
      
    }

    private void PlayShootAnimation()
    {

        animator.SetTrigger("Attacking");

    }

    private void ApplyCameraShake()
    {

        CinemachineShake.Instance.ShakeCamera(2f, .1f);

    }

    private void SpawnImpactEffect(Vector3 position)
    {

        if (impactEffect != null)
            Instantiate(impactEffect, position, Quaternion.identity);

    }

    private Vector2 GetShootDirection()
    {

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return (mouseWorldPos - firePoint.position).normalized;

    }
    
    private void EnableReload()
    {
        canReload = true;
    }
}