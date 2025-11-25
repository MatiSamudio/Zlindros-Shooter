using UnityEngine;
using TMPro; // si usas TMP; si no, usa UnityEngine.UI;

public class AmmoHUD : MonoBehaviour
{
    public GunController gun;      // arrastrá tu arma (en el Player)
    public TextMeshProUGUI ammoText;
    public GameObject reloadingHint;  // opcional: un texto “RELOADING...”

    void LateUpdate()
    {
        if (!gun || !ammoText) return;

        ammoText.text = $"{gun.ammoInClip} / {gun.reserveAmmo}";

        if (reloadingHint)
            reloadingHint.SetActive(IsReloading(gun));
    }

    bool IsReloading(GunController g)
    {
        var prop = g.GetType().GetProperty("IsReloading");
        return prop != null && (bool)prop.GetValue(g);
    }
}
