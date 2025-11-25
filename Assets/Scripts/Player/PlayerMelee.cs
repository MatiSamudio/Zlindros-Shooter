using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMelee : MonoBehaviour
{
    [Header("Refs")]
    public Transform cameraTarget;       // mismo que usa tu ThirdPersonController
    public Transform meleeOrigin;        // punto de origen del golpe (mano/pecho)
    public GameObject gunObject;         // modelo del arma de fuego
    public GameObject knifeObject;       // modelo del cuchillo
    public GunController gunController;  // tu script de disparo actual

    [Header("Melee")]
    public float meleeRange = 2f;        // alcance hacia adelante
    public float meleeRadius = 0.7f;     // ancho del golpe (radio)
    public int meleeDamage = 40;
    public float attackCooldown = 0.6f;
    public LayerMask meleeMask = ~0;     // capas donde puede golpear (Enemies, Hittable)

    [Header("Melee Swing (slash lateral)")]
    public Transform knifeVisual;        // el modelo del cuchillo (hijo en la mano)
    public float swingDuration = 0.18f;  // duración total del swing
    public float swingSideAngle = 70f;   // giro lateral Y (izq-der)
    public float swingTiltAngle = 15f;   // leve inclinación Z
    public float swingForwardOffset = 0.1f; // cuánto se adelanta

    [Header("Debug")]
    public bool drawGizmo = true;

    PlayerInputAction _input;
    bool _knifeEquipped;
    bool _canAttack = true;

    // base transform del cuchillo
    Vector3 _knifeBaseLocalPos;
    Quaternion _knifeBaseLocalRot;
    bool _knifeBaseCached;

    void Awake()
    {
        _input = new PlayerInputAction();
    }

    void OnEnable()
    {
        _input.Enable();
        _input.GamePlay.SwitchWeapon.started += OnSwitchWeapon;
        _input.GamePlay.Fire.started += OnFire;   // mismo botón que disparo

        if (!meleeOrigin) meleeOrigin = transform; // fallback

        SetKnifeEquipped(false); // empezar con arma de fuego

        CacheKnifeBase();
    }

    void OnDisable()
    {
        _input.GamePlay.SwitchWeapon.started -= OnSwitchWeapon;
        _input.GamePlay.Fire.started -= OnFire;
        _input.Disable();
    }

    void CacheKnifeBase()
    {
        if (knifeVisual && !_knifeBaseCached)
        {
            _knifeBaseLocalPos = knifeVisual.localPosition;
            _knifeBaseLocalRot = knifeVisual.localRotation;
            _knifeBaseCached = true;
        }
    }

    void OnSwitchWeapon(InputAction.CallbackContext ctx)
    {
        SetKnifeEquipped(!_knifeEquipped);
    }

    void SetKnifeEquipped(bool value)
    {
        _knifeEquipped = value;

        if (gunObject) gunObject.SetActive(!_knifeEquipped);
        if (knifeObject) knifeObject.SetActive(_knifeEquipped);

        // desactivar el script de disparo cuando hay cuchillo
        if (gunController)
            gunController.enabled = !_knifeEquipped;

        // reset visual del cuchillo
        if (_knifeEquipped && knifeVisual && _knifeBaseCached)
        {
            knifeVisual.localPosition = _knifeBaseLocalPos;
            knifeVisual.localRotation = _knifeBaseLocalRot;
        }
    }

    void OnFire(InputAction.CallbackContext ctx)
    {
        // Si no hay cuchillo equipado, se encarga GunController
        if (!_knifeEquipped) return;
        if (!_canAttack) return;

        StartCoroutine(DoMeleeAttack());
    }

    IEnumerator DoMeleeAttack()
    {
        _canAttack = false;

        // animación de slash lateral
        StartCoroutine(SwingAnimation());

        // pequeño delay antes de aplicar daño
        yield return new WaitForSeconds(0.05f);

        PerformHit();

        yield return new WaitForSeconds(attackCooldown);
        _canAttack = true;
    }

    void PerformHit()
    {
        Transform cam = cameraTarget ? cameraTarget : transform;

        Vector3 origin = meleeOrigin.position;
        Vector3 forward = cam.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 center = origin + forward * (meleeRange * 0.5f);

        Collider[] hits = Physics.OverlapSphere(
            center,
            meleeRadius,
            meleeMask,
            QueryTriggerInteraction.Ignore
        );

        foreach (var col in hits)
        {
            EnemyDummy enemy = col.GetComponentInParent<EnemyDummy>();
            if (enemy != null)
            {
                Vector3 hitPoint = col.ClosestPoint(origin);         // punto del impacto
                Vector3 dir = (col.transform.position - origin);     // dirección del golpe
                dir.y = 0f;
                dir.Normalize();

                enemy.TakeDamage(meleeDamage, hitPoint, dir);        // llamada CORRECTA
            }
        }
    }


    IEnumerator SwingAnimation()
    {
        CacheKnifeBase();
        if (!knifeVisual) yield break;

        float t = 0f;
        while (t < swingDuration)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / swingDuration);

            // cur tipo campana (golpe rápido)
            float swing = Mathf.Sin(n * Mathf.PI);

            // slash lateral: giro fuerte en Y, leve tilt en Z
            Quaternion rotOffset = Quaternion.Euler(
                0f,
                swing * swingSideAngle,       // izquierda  derecha
                swing * swingTiltAngle        // inclina un poco la hoja
            );

            knifeVisual.localRotation = _knifeBaseLocalRot * rotOffset;

            // pequeño avance hacia adelante
            Vector3 fwd = knifeVisual.parent ? knifeVisual.parent.forward : transform.forward;
            Vector3 posOffset = fwd * (swing * swingForwardOffset);
            knifeVisual.localPosition = _knifeBaseLocalPos + posOffset;

            yield return null;
        }

        // volver a la posición/rotación original
        knifeVisual.localPosition = _knifeBaseLocalPos;
        knifeVisual.localRotation = _knifeBaseLocalRot;
    }

    void OnDrawGizmosSelected()
    {
        if (!drawGizmo || !meleeOrigin) return;

        Transform cam = cameraTarget ? cameraTarget : transform;

        Vector3 origin = meleeOrigin.position;
        Vector3 forward = cam.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 center = origin + forward * (meleeRange * 0.5f);

        Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.3f);
        Gizmos.DrawSphere(center, meleeRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + forward * meleeRange);
    }
}
