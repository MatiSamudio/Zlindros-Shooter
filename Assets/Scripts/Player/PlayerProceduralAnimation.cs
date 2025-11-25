using System.Collections;
using UnityEngine;

public class PlayerProceduralAnimation : MonoBehaviour
{
    public enum PlayerState
    {
        Idle,
        Run,
        GrabGun,
        Shoot,
        Hit,
        GrabMelee,
        MeleeAttack
    }

    [Header("Bones principales")]
    [SerializeField] private Transform spine;
    [SerializeField] private Transform head;
    [SerializeField] private Transform rightUpperArm;
    [SerializeField] private Transform rightForearm;
    [SerializeField] private Transform leftUpperArm;
    [SerializeField] private Transform leftForearm;

    [Header("Parámetros generales")]
    [SerializeField] private float idleBreathAmplitude = 0.02f;
    [SerializeField] private float idleBreathSpeed = 1.5f;

    [SerializeField] private float runBobAmplitude = 0.05f;
    [SerializeField] private float runBobSpeed = 8f;
    [SerializeField] private float armSwingAngle = 25f;

    [Header("Duraciones de acciones")]
    [SerializeField] private float grabGunTime = 0.35f;
    [SerializeField] private float shootRecoilTime = 0.12f;
    [SerializeField] private float hitTime = 0.25f;
    [SerializeField] private float grabMeleeTime = 0.35f;
    [SerializeField] private float meleeAttackTime = 0.25f;

    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

    Vector3 spineDefaultPos;
    Quaternion spineDefaultRot;
    Quaternion headDefaultRot;
    Quaternion rUpperDefaultRot;
    Quaternion rForeDefaultRot;
    Quaternion lUpperDefaultRot;
    Quaternion lForeDefaultRot;

    Coroutine currentAction;

    void Awake()
    {
        // Guarda poses iniciales
        spineDefaultPos = spine.localPosition;
        spineDefaultRot = spine.localRotation;
        headDefaultRot = head.localRotation;
        rUpperDefaultRot = rightUpperArm.localRotation;
        rForeDefaultRot = rightForearm.localRotation;
        lUpperDefaultRot = leftUpperArm.localRotation;
        lForeDefaultRot = leftForearm.localRotation;
    }

    void Update()
    {
        switch (CurrentState)
        {
            case PlayerState.Idle:
                IdleAnim();
                break;
            case PlayerState.Run:
                RunAnim();
                break;
                // Los estados de acción se manejan por coroutines, el Update solo deja de sobreescribirlos
        }
    }

    // ===================== IDLE =====================
    void IdleAnim()
    {
        float t = Time.time * idleBreathSpeed;
        float offset = Mathf.Sin(t) * idleBreathAmplitude;

        spine.localPosition = spineDefaultPos + new Vector3(0, offset, 0);
        spine.localRotation = spineDefaultRot;
        head.localRotation = headDefaultRot;

        rightUpperArm.localRotation = rUpperDefaultRot;
        rightForearm.localRotation = rForeDefaultRot;
        leftUpperArm.localRotation = lUpperDefaultRot;
        leftForearm.localRotation = lForeDefaultRot;
    }

    // ===================== RUN =====================
    void RunAnim()
    {
        float t = Time.time * runBobSpeed;

        float bob = Mathf.Abs(Mathf.Sin(t)) * runBobAmplitude;
        spine.localPosition = spineDefaultPos + new Vector3(0, bob, 0);

        float swing = Mathf.Sin(t) * armSwingAngle;

        rightUpperArm.localRotation =
            rUpperDefaultRot * Quaternion.Euler(swing, 0, 0);
        leftUpperArm.localRotation =
            lUpperDefaultRot * Quaternion.Euler(-swing, 0, 0);

        rightForearm.localRotation = rForeDefaultRot;
        leftForearm.localRotation = lForeDefaultRot;

        spine.localRotation = spineDefaultRot;
        head.localRotation = headDefaultRot;
    }

    // ===================== CAMBIOS DE ESTADO =====================

    public void SetIdle()
    {
        CurrentState = PlayerState.Idle;
        ResetBones();
    }

    public void SetRun()
    {
        CurrentState = PlayerState.Run;
        ResetBones();
    }

    // ===================== ACCIONES =====================

    public void PlayGrabGun()
    {
        StartAction(PlayerState.GrabGun, GrabGunRoutine());
    }

    public void PlayShoot()
    {
        StartAction(PlayerState.Shoot, ShootRoutine());
    }

    public void PlayHit()
    {
        StartAction(PlayerState.Hit, HitRoutine());
    }

    public void PlayGrabMelee()
    {
        StartAction(PlayerState.GrabMelee, GrabMeleeRoutine());
    }

    public void PlayMeleeAttack()
    {
        StartAction(PlayerState.MeleeAttack, MeleeAttackRoutine());
    }

    // ===================== RUTINAS =====================

    void StartAction(PlayerState actionState, IEnumerator routine)
    {
        if (currentAction != null)
            StopCoroutine(currentAction);

        currentAction = StartCoroutine(ActionWrapper(actionState, routine));
    }

    IEnumerator ActionWrapper(PlayerState actionState, IEnumerator routine)
    {
        PlayerState previous = CurrentState;
        CurrentState = actionState;

        yield return routine;

        CurrentState = previous;
        currentAction = null;
        ResetBones();
    }

    IEnumerator GrabGunRoutine()
    {
        ResetBones();
        float elapsed = 0f;

        Quaternion startRot = rUpperDefaultRot;
        Quaternion targetRot = rUpperDefaultRot * Quaternion.Euler(-40f, 20f, 10f);

        while (elapsed < grabGunTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / grabGunTime;

            rightUpperArm.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }

    IEnumerator ShootRoutine()
    {
        float elapsed = 0f;

        Quaternion startRot = rightForearm.localRotation;
        Quaternion recoilRot = startRot * Quaternion.Euler(-30f, 0, 0);

        // ida
        while (elapsed < shootRecoilTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (shootRecoilTime * 0.5f);

            rightForearm.localRotation = Quaternion.Slerp(startRot, recoilRot, t);
            yield return null;
        }

        // vuelta
        elapsed = 0f;
        while (elapsed < shootRecoilTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (shootRecoilTime * 0.5f);

            rightForearm.localRotation = Quaternion.Slerp(recoilRot, startRot, t);
            yield return null;
        }
    }

    IEnumerator HitRoutine()
    {
        float elapsed = 0f;

        Quaternion startSpineRot = spine.localRotation;
        Quaternion backRot = startSpineRot * Quaternion.Euler(-20f, 0, 0);

        // golpe hacia atrás
        while (elapsed < hitTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (hitTime * 0.5f);

            spine.localRotation = Quaternion.Slerp(startSpineRot, backRot, t);
            yield return null;
        }

        // vuelve a la pose normal
        elapsed = 0f;
        while (elapsed < hitTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (hitTime * 0.5f);

            spine.localRotation = Quaternion.Slerp(backRot, startSpineRot, t);
            yield return null;
        }
    }

    IEnumerator GrabMeleeRoutine()
    {
        ResetBones();
        float elapsed = 0f;

        Quaternion startRot = rUpperDefaultRot;
        Quaternion targetRot = rUpperDefaultRot * Quaternion.Euler(-50f, -20f, -15f);

        while (elapsed < grabMeleeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / grabMeleeTime;

            rightUpperArm.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }

    IEnumerator MeleeAttackRoutine()
    {
        ResetBones();
        float elapsed = 0f;

        Quaternion startRot = rUpperDefaultRot * Quaternion.Euler(-40f, -20f, 0);
        Quaternion swingRot = rUpperDefaultRot * Quaternion.Euler(20f, 30f, 0);

        // swing
        while (elapsed < meleeAttackTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (meleeAttackTime * 0.5f);

            rightUpperArm.localRotation = Quaternion.Slerp(startRot, swingRot, t);
            yield return null;
        }

        // vuelve
        elapsed = 0f;
        while (elapsed < meleeAttackTime * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (meleeAttackTime * 0.5f);

            rightUpperArm.localRotation = Quaternion.Slerp(swingRot, rUpperDefaultRot, t);
            yield return null;
        }
    }

    // ===================== RESET =====================

    void ResetBones()
    {
        spine.localPosition = spineDefaultPos;
        spine.localRotation = spineDefaultRot;
        head.localRotation = headDefaultRot;
        rightUpperArm.localRotation = rUpperDefaultRot;
        rightForearm.localRotation = rForeDefaultRot;
        leftUpperArm.localRotation = lUpperDefaultRot;
        leftForearm.localRotation = lForeDefaultRot;
    }
}
