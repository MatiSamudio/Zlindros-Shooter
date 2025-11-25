using UnityEngine;

[RequireComponent(typeof(Collider))]
public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount = 25f;
    [SerializeField] private GameObject collectVfxPrefab; // opcional

    public void SetHealAmount(float amount)
    {
        healAmount = Mathf.Max(0f, amount);
    }

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Buscamos el PlayerHealth en el objeto que entra o en sus hijos
        PlayerHealth playerHealth = other.GetComponentInChildren<PlayerHealth>();
        if (playerHealth == null) return;

        if (healAmount > 0f)
        {
            playerHealth.AddHealth(healAmount);
        }

        if (collectVfxPrefab != null)
        {
            Instantiate(collectVfxPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
