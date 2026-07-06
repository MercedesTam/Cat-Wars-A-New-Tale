using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    private UnitBase targetUnit;

    void Update()
    {
        if (targetUnit == null) return;

        float ratio = (float)targetUnit.currentHealth / targetUnit.maxHealth;
        fillImage.fillAmount = ratio;

        // Change color dynamically (green --> yellow --> red)
        if (ratio > 0.6f)
            fillImage.color = Color.green;
        else if (ratio > 0.3f)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;

        // Keep facing the camera
        transform.LookAt(Camera.main.transform);
    }

    public void SetTarget(UnitBase unit)
    {
        targetUnit = unit;
    }
}
