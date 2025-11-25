using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthSlider;              // Asignar un Slider UI
    public TextMeshProUGUI healthText;       // (opcional) texto "HP: X/Y"

    [Header("Feedback")]
    public GameObject deathVfx;              // opcional
    public bool destroyOnDeath = false;      // si querés destruir el objeto

    public System.Action OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (healthSlider)
        {
            healthSlider.value = currentHealth / maxHealth;
        }

        if (healthText)
        {
            healthText.text = $"HP: {Mathf.RoundToInt(currentHealth)} / {Mathf.RoundToInt(maxHealth)}";
        }
    }

    void Die()
    {
        OnDeath?.Invoke();

        if (deathVfx)
        {
            Instantiate(deathVfx, transform.position, Quaternion.identity);
        }

        if (destroyOnDeath)
            Destroy(gameObject);
        else
            Debug.Log("Jugador muerto");
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateUI();
    }

    public void AddHealth(float amount)
    {
        if (amount <= 0f) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        // Si tenés HUD de vida, acá actualizás la barra/texto
        UpdateUI();
    }

}
