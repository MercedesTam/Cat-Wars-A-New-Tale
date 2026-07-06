using UnityEngine;

public class ChestDiceTrigger : MonoBehaviour
{
    [Header("Dice Rule")]
    [Range(1, 20)] public int successThreshold = 15;

    [Header("Loot Reward")]
    public ResourceType rewardType;
    public int rewardAmount = 10;

    private bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Chest trigger hit by: " + other.name);

        if (used) return;

        if (!other.CompareTag("Player"))
        {
            Debug.Log("Ignoring non-player: " + other.name + " tag=" + other.tag);
            return;
        }

        used = true;

        if (DiceRollUI.Instance == null)
        {
            Debug.LogError("DiceRollUI.Instance is NULL. Add a DiceRollUI object to the scene and make sure Awake() sets Instance.");
            used = false; // allow retry
            return;
        }

        Debug.Log("Player entered chest trigger — rolling dice now.");

        DiceRollUI.Instance.RollD20(result =>
        {
            Debug.Log("Dice result = " + result);
            Destroy(gameObject);
        });
    }
}
