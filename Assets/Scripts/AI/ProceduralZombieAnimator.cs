using UnityEngine;
using UnityEngine.AI;

public class ProceduralZombieAnimator : MonoBehaviour
{
    [Header("Referencias")]
    public NavMeshAgent agent;
    public Transform target;          // jugador

    [Header("Huesos principales")]
    public Transform spine;           // pecho / columna superior

    public Transform thighL;
    public Transform shinL;
    public Transform thighR;
    public Transform shinR;

    public Transform upperArmL;
    public Transform forearmL;
    public Transform upperArmR;
    public Transform forearmR;

    [Header("Movimiento")]
    public float walkFrequency = 3f;      // frecuencia base de pasos
    public float stepAmplitudeLeg = 25f;  // grados de swing de pierna
    public float stepAmplitudeArm = 15f;  // grados de swing de brazo

    [Header("Ataque")]
    public float attackRange = 1.8f;
    public float attackCooldown = 1.5f;
    public float attackDuration = 0.5f;   // tiempo total del golpe

    float timeCounter;
    float lastAttackTime;
    bool attacking;
    float attackTimer;

    // rotaciones base (pose T original)
    Quaternion thighLBase, thighRBase, shinLBase, shinRBase;
    Quaternion upperArmLBase, upperArmRBase, forearmLBase, forearmRBase;
    Quaternion spineBase;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        // guardar pose inicial
        thighLBase = thighL.localRotation;
        thighRBase = thighR.localRotation;
        shinLBase = shinL.localRotation;
        shinRBase = shinR.localRotation;

        upperArmLBase = upperArmL.localRotation;
        upperArmRBase = upperArmR.localRotation;
        forearmLBase = forearmL.localRotation;
        forearmRBase = forearmR.localRotation;

        spineBase = spine.localRotation;
    }

    void Update()
    {
        float speed = agent != null ? agent.velocity.magnitude : 0f;

        // perseguir jugador
        if (target != null && agent != null)
        {
            agent.SetDestination(target.position);
        }

        float distToTarget = target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

        // lógica de ataque
        if (!attacking && distToTarget <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            attacking = true;
            attackTimer = 0f;
            lastAttackTime = Time.time;
        }

        if (attacking)
        {
            attackTimer += Time.deltaTime;
            DoAttackPose(attackTimer / attackDuration);

            if (attackTimer >= attackDuration)
            {
                attacking = false;
            }
        }
        else
        {
            if (speed > 0.1f)
                DoWalkCycle(speed);
            else
                DoIdlePose();
        }
    }

    void DoWalkCycle(float speed)
    {
        // normalizar velocidad para escalar la animación
        float normSpeed = Mathf.Clamp01(speed / agent.speed);

        timeCounter += Time.deltaTime * walkFrequency * (0.5f + normSpeed);

        float legAngleL = Mathf.Sin(timeCounter) * stepAmplitudeLeg * normSpeed;
        float legAngleR = Mathf.Sin(timeCounter + Mathf.PI) * stepAmplitudeLeg * normSpeed;

        float armAngleL = Mathf.Sin(timeCounter + Mathf.PI) * stepAmplitudeArm * normSpeed;
        float armAngleR = Mathf.Sin(timeCounter) * stepAmplitudeArm * normSpeed;

        // piernas (rotar en eje X local)
        thighL.localRotation = thighLBase * Quaternion.Euler(legAngleL, 0f, 0f);
        thighR.localRotation = thighRBase * Quaternion.Euler(legAngleR, 0f, 0f);

        // rodillas dobladas un poco
        shinL.localRotation = shinLBase * Quaternion.Euler(Mathf.Abs(legAngleL) * 0.5f, 0f, 0f);
        shinR.localRotation = shinRBase * Quaternion.Euler(Mathf.Abs(legAngleR) * 0.5f, 0f, 0f);

        // brazos contrafase
        upperArmL.localRotation = upperArmLBase * Quaternion.Euler(armAngleL, 0f, 0f);
        upperArmR.localRotation = upperArmRBase * Quaternion.Euler(armAngleR, 0f, 0f);

        forearmL.localRotation = forearmLBase;
        forearmR.localRotation = forearmRBase;

        // leve inclinación de cuerpo hacia adelante al moverse
        spine.localRotation = spineBase * Quaternion.Euler(5f * normSpeed, 0f, 0f);
    }

    void DoIdlePose()
    {
        // pequeño “respirar”
        timeCounter += Time.deltaTime * 1.5f;
        float breathe = Mathf.Sin(timeCounter) * 2f;

        thighL.localRotation = thighLBase;
        thighR.localRotation = thighRBase;
        shinL.localRotation = shinLBase;
        shinR.localRotation = shinRBase;

        upperArmL.localRotation = upperArmLBase;
        upperArmR.localRotation = upperArmRBase;
        forearmL.localRotation = forearmLBase;
        forearmR.localRotation = forearmRBase;

        spine.localRotation = spineBase * Quaternion.Euler(breathe, 0f, 0f);
    }

    void DoAttackPose(float t)
    {
        t = Mathf.Clamp01(t);

        // fase de subida de brazos (00.5) y bajada (0.51)
        float phase = t < 0.5f ? (t / 0.5f) : (1f - (t - 0.5f) / 0.5f);
        float raiseAngle = Mathf.Lerp(0f, 80f, phase);

        // reset piernas al base durante ataque
        thighL.localRotation = thighLBase;
        thighR.localRotation = thighRBase;
        shinL.localRotation = shinLBase;
        shinR.localRotation = shinRBase;

        // brazos hacia adelante
        upperArmL.localRotation = upperArmLBase * Quaternion.Euler(raiseAngle, 0f, 0f);
        upperArmR.localRotation = upperArmRBase * Quaternion.Euler(raiseAngle, 0f, 0f);

        forearmL.localRotation = forearmLBase * Quaternion.Euler(raiseAngle * 0.5f, 0f, 0f);
        forearmR.localRotation = forearmRBase * Quaternion.Euler(raiseAngle * 0.5f, 0f, 0f);

        // cuerpo un poco inclinado
        spine.localRotation = spineBase * Quaternion.Euler(10f, 0f, 0f);
    }

    public void SetPlayer(Transform p)
    {
        target = p;
    }
}
