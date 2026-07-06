using UnityEngine;
using System.Collections.Generic;

public class BaseBuilding : MonoBehaviour
{
    public static BaseBuilding PlayerBase;  // global reference to player's HQ

    [Header("Drop-off / Anchors")]
    public Transform dropOffPoint;   // place this outside the building obstacle
    public Transform hudAnchor;      // optional (for future HUD placement)

    // Local resource storage (per building)
    private Dictionary<ResourceType, int> storedResources = new Dictionary<ResourceType, int>();

    void Awake()
    {
        // If you ever have multiple bases later, you may want logic to ensure
        // this only assigns for the player’s faction. For now, Phase 2 = fine.
        PlayerBase = this;
    }

    /// <summary>Where workers should walk to deposit resources.</summary>
    public Vector3 GetDropOffPosition()
    {
        return dropOffPoint != null ? dropOffPoint.position : transform.position;
    }

    /// <summary>Store resources locally and update global ResourceManager for HUD.</summary>
    public void Deposit(ResourceType type, int amount)
    {
        if (type == null || amount <= 0) return;

        if (!storedResources.ContainsKey(type))
            storedResources[type] = 0;

        storedResources[type] += amount;

        // Global totals for main HUD
        if (ResourceManager.Instance != null)
            ResourceManager.Instance.AddResource(type, amount);
    }

    public int GetStoredAmount(ResourceType type)
    {
        return storedResources.ContainsKey(type) ? storedResources[type] : 0;
    }

    public bool CanAfford(ResourceType type, int cost)
    {
        return storedResources.ContainsKey(type) && storedResources[type] >= cost;
    }

    public void Spend(ResourceType type, int cost)
    {
        if (!CanAfford(type, cost)) return;
        storedResources[type] -= cost;
    }
}
