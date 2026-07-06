using UnityEngine;
using TMPro;



public class UIManagerSimple : MonoBehaviour
{
    public delegate void CreateUnit();
    public static event CreateUnit OnCreateUnit;

    // Hook this to a Button's OnClick in the Inspector
    public void UnityUICreateUnit()
    {
        OnCreateUnit?.Invoke();
    }

    // optional: Quit button
    public void QuitPlayMode()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static UIManagerSimple Instance;
    [SerializeField] TextMeshProUGUI catnipText;
    [SerializeField] TextMeshProUGUI yarnText;
    [SerializeField] ResourceType catnipType, yarnType;

    void Awake() { Instance = this; }

    public void UpdateResourceUI(ResourceType type, int amount)
    {
        if (type == catnipType) catnipText.text = amount.ToString();
        if (type == yarnType) yarnText.text = amount.ToString();
    }

}
