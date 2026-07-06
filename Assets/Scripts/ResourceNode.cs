using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public ResourceType resourceType;
    public int amount = 100;

    public int Harvest(int gatherAmount)
    {
        int taken = Mathf.Min(gatherAmount, amount);
        amount -= taken;
        if (amount <= 0) Destroy(gameObject); // node exhausted
        return taken;
    }
}
