using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class DiceRollUI : MonoBehaviour
{
    public static DiceRollUI Instance;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI resultText;

    [Header("Roll Feel")]
    [SerializeField] private float rollDuration = 1.2f;
    [SerializeField] private float tickRate = 0.05f;

    private bool isRolling = false;

    void Awake()
    {
        Instance = this;
        Debug.Log("DiceRollUI instance set!", this);
        if (panel != null) panel.SetActive(false);
    }


    public void RollD20(Action<int> onComplete)
    {
        if (isRolling) return;
        StartCoroutine(RollRoutine(onComplete));
    }

    private IEnumerator RollRoutine(Action<int> onComplete)
    {
        isRolling = true;

        panel.SetActive(true);
        titleText.text = "Rolling D20...";
        resultText.text = "";

        float t = 0f;
        int current = 1;

        while (t < rollDuration)
        {
            current = UnityEngine.Random.Range(1, 21);
            resultText.text = current.ToString();
            t += tickRate;
            yield return new WaitForSeconds(tickRate);
        }

        // Final result
        int final = UnityEngine.Random.Range(1, 21);
        titleText.text = "Result";
        resultText.text = final.ToString();

        // Pause so player can read it
        yield return new WaitForSeconds(0.8f);

        panel.SetActive(false);
        isRolling = false;

        onComplete?.Invoke(final);
    }
}
