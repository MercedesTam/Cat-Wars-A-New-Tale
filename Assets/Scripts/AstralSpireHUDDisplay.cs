using UnityEngine;
using TMPro;

public class AstralSpireHUDDisplay : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;
    public TextMeshProUGUI catnipText;
    public TextMeshProUGUI yarnText;

    private BaseBuilding currentBase;

    public void Show(BaseBuilding baseBuilding)
    {
        currentBase = baseBuilding;
        panel.SetActive(true);
        UpdateDisplay();
    }

    public void Hide()
    {
        panel.SetActive(false);
        currentBase = null;
    }

    void Update()
    {
        if (currentBase != null)
            UpdateDisplay();
    }

    void UpdateDisplay()
    {
        int catnip = currentBase.GetStoredAmount(ResourceManager.Instance.CatnipType);
        int yarn = currentBase.GetStoredAmount(ResourceManager.Instance.YarnType);

        catnipText.text = $" Catnip: {catnip}";
        yarnText.text = $" Yarn: {yarn}";
    }
}
