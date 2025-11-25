using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GunController : MonoBehaviour
{
    [Header("Refs")]
    public Camera mainCamera;
    public Transform muzzle;               // punta del cañón
    public ParticleSystem muzzleFlash;
    public GameObject hitVfxPrefab;

    [Header("Projectile Settings")]
    public GameObject bulletPrefab;
    public LayerMask hitMask = ~0;
    public float fireRate = 8f;
    public float damage = 10f;
    public float aimMaxDistance = 500f;
    public LayerMask aimMask = ~0;
    public float spawnForwardOffset = 0.05f;

    [Header("Ammo / Reload")]
    public int clipSize = 12;
    public int ammoInClip = 12;
    public int reserveAmmo = 60;
    public float reloadTime = 1.6f;
    public bool autoReload = true;

    [Header("Weapon State")]
    public GameObject gunModel; //  root del arma (GunRoot)

    public bool IsReloading => _isReloading;

    PlayerInput _playerInput;
    InputAction _fireAction;
    InputAction _reloadAction;

    bool _isFiringHeld;
    float _nextShotTime;
    bool _isReloading;

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>() ?? GetComponentInParent<PlayerInput>();

        if (!mainCamera) mainCamera = Camera.main;
        ammoInClip = Mathf.Clamp(ammoInClip, 0, clipSize);

        if (!gunModel) gunModel = transform.gameObject; // fallback si te olvidás de asignar
    }

    void OnEnable()
    {
        if (_playerInput != null)
        {
            var actions = _playerInput.actions;
            _fireAction = actions["Fire"];
            _reloadAction = actions["Reload"];

            if (_fireAction != null)
            {
                _fireAction.started += OnFireStarted;
                _fireAction.performed += OnFirePerformed;
                _fireAction.canceled += OnFireCanceled;
            }

            if (_reloadAction != null)
            {
                _reloadAction.started += OnReloadStarted;
            }
        }
    }

    void OnDisable()
    {
        if (_fireAction != null)
        {
            _fireAction.started -= OnFireStarted;
            _fireAction.performed -= OnFirePerformed;
            _fireAction.canceled -= OnFireCanceled;
        }

        if (_reloadAction != null)
        {
            _reloadAction.started -= OnReloadStarted;
        }
    }

    void Update()
    {
        if (_isReloading) return;

        if (_isFiringHeld && Time.time >= _nextShotTime)
        {
            TryShoot();
        }
    }

    void OnFireStarted(InputAction.CallbackContext ctx)
    {
        if (_isReloading) return;
        _isFiringHeld = true;
        TryShoot();
    }

    void OnFirePerformed(InputAction.CallbackContext ctx) { }

    void OnFireCanceled(InputAction.CallbackContext ctx)
    {
        _isFiringHeld = false;
    }

    void OnReloadStarted(InputAction.CallbackContext ctx)
    {
        TryReloadManual();
    }

    void TryShoot()
    {
        if (_isReloading) return;

        // Si el arma está apagada (modo cuchillo), no disparar
        if (gunModel && !gunModel.activeInHierarchy)
            return;

        if (!muzzle) return;

        if (ammoInClip <= 0)
        {
            if (autoReload && reserveAmmo > 0)
                StartCoroutine(ReloadRoutine());

            _nextShotTime = Time.time + 1f / fireRate;
            return;
        }

        ShootOne();
        ammoInClip--;
        _nextShotTime = Time.time + 1f / fireRate;

        if (ammoInClip == 0 && autoReload && reserveAmmo > 0)
            StartCoroutine(ReloadRoutine());
    }

    void TryReloadManual()
    {
        if (_isReloading) return;
        if (ammoInClip >= clipSize) return;
        if (reserveAmmo <= 0) return;

        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        _isReloading = true;
        yield return new WaitForSeconds(reloadTime);

        int need = clipSize - ammoInClip;
        int take = Mathf.Min(need, reserveAmmo);
        ammoInClip += take;
        reserveAmmo -= take;

        _isReloading = false;
    }

    void ShootOne()
    {
        if (muzzleFlash) muzzleFlash.Play();

        if (!mainCamera || !muzzle || !bulletPrefab)
        {
            Debug.LogError("GunController: asigna mainCamera, muzzle y bulletPrefab.");
            return;
        }

        Ray camRay = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 aimPoint;
        if (Physics.Raycast(camRay, out RaycastHit camHit, aimMaxDistance, aimMask, QueryTriggerInteraction.Ignore))
            aimPoint = camHit.point;
        else
            aimPoint = camRay.origin + camRay.direction * aimMaxDistance;

        Vector3 dir = (aimPoint - muzzle.position).normalized;

        if (Physics.Raycast(muzzle.position, dir, out RaycastHit muzzleHit, aimMaxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            aimPoint = muzzleHit.point;
            dir = (aimPoint - muzzle.position).normalized;
        }

        Vector3 spawnPos = muzzle.position + dir * spawnForwardOffset;
        var go = Instantiate(bulletPrefab, spawnPos, Quaternion.LookRotation(dir));

        var bulletComp = go.GetComponent<Bullet>() ?? go.GetComponentInChildren<Bullet>();
        if (bulletComp)
        {
            bulletComp.damage = damage;
            bulletComp.hitVfxPrefab = hitVfxPrefab;
            bulletComp.Launch(dir);
        }
    }

    public void AddReserveAmmo(int amount)
    {
        if (amount <= 0) return;
        reserveAmmo += amount;
    }
}



