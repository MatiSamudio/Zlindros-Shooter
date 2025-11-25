using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyDummy : MonoBehaviour, IDamageable
{
    [Header("Vida")]
    public float maxHealth = 50f;
    public GameObject hitVfxPrefab; // opcional
    float _hp;

    [Header("Drop de munición")]
    public GameObject ammoPickupPrefab;
    [Range(0f, 1f)] public float ammoDropChance = 0.4f;
    public int minAmmoDrop = 8;
    public int maxAmmoDrop = 20;

    [Header("Drop de vida")]
    public GameObject healthPickupPrefab;
    [Range(0f, 1f)] public float healthDropChance = 0.2f;
    public float minHealAmount = 15f;
    public float maxHealAmount = 35f;
    EnemyDeathRelay _deathRelay;
  
    void Awake()
    {
        _hp = maxHealth;
        _deathRelay = GetComponent<EnemyDeathRelay>();
        if (_deathRelay == null)
            _deathRelay = GetComponentInParent<EnemyDeathRelay>();
    }



    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        _hp -= amount;

        if (hitVfxPrefab)
        {
            var vfx = Instantiate(hitVfxPrefab, hitPoint, Quaternion.LookRotation(hitNormal));
            Destroy(vfx, 2f);
        }

        if (_hp <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        if (_deathRelay) _deathRelay.NotifyDeath();

        TryDropHealth();
        TryDropAmmo();

        Destroy(transform.root.gameObject);   // en vez de Destroy(gameObject);
    }


    void TryDropAmmo()
    {
        if (ammoPickupPrefab == null) return;
        if (ammoDropChance <= 0f) return;
        if (minAmmoDrop <= 0 && maxAmmoDrop <= 0) return;

        float roll = Random.value;
        if (roll > ammoDropChance) return;

        int min = Mathf.Max(0, minAmmoDrop);
        int max = Mathf.Max(min, maxAmmoDrop);
        int randomAmmo = Random.Range(min, max + 1);
        if (randomAmmo <= 0) return;

        Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
        GameObject pickupGO = Instantiate(ammoPickupPrefab, spawnPos, Quaternion.identity);

        var ammoPickup = pickupGO.GetComponent<AmmoPickup>();
        if (ammoPickup != null)
        {
            ammoPickup.SetAmmoAmount(randomAmmo);
        }
    }

    void TryDropHealth()
    {
        if (healthPickupPrefab == null) return;
        if (healthDropChance <= 0f) return;
        if (minHealAmount <= 0f && maxHealAmount <= 0f) return;

        float roll = Random.value;
        if (roll > healthDropChance) return;

        float min = Mathf.Max(0f, minHealAmount);
        float max = Mathf.Max(min, maxHealAmount);
        float randomHeal = Random.Range(min, max);
        if (randomHeal <= 0f) return;

        Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
        GameObject pickupGO = Instantiate(healthPickupPrefab, spawnPos, Quaternion.identity);

        var healthPickup = pickupGO.GetComponent<HealthPickup>();
        if (healthPickup != null)
        {
            healthPickup.SetHealAmount(randomHeal);
        }
    }
}
