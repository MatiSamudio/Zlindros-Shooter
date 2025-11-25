using UnityEngine;

public class EnemyDeathRelay : MonoBehaviour
{
    public System.Action OnDied;

    bool _notified;   // evita doble conteo

    public void NotifyDeath()
    {
        if (_notified) return;
        _notified = true;
        OnDied?.Invoke();
    }

    void OnDestroy()
    {
        // Backup: si por lo que sea no llamamos NotifyDeath manualmente,
        // igual notificamos aquí.
        NotifyDeath();
    }

    void OnDisable()
    {
        // Opcional: si alguna vez desactivás el enemigo en vez de destruirlo,
        // esto garantiza que igual se cuente como "muerto".
        // Si no usás pooling, esto está bien.
        if (gameObject.scene.isLoaded)
            NotifyDeath();
    }
}
