using UnityEngine;

public class UnitManager : MonoBehaviour
{
    public GameObject unitPrefab;
    public Transform spawnPoint;

    private void OnEnable()
    {
        UIManagerSimple.OnCreateUnit += SpawnUnit;
    }

    private void OnDisable()
    {
        UIManagerSimple.OnCreateUnit -= SpawnUnit;
    }

    void SpawnUnit()
    {
        if (unitPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("UnitManager: assign unitPrefab and spawnPoint in inspector.");
            return;
        }

        // instantiate slightly offset so multiple spawns don't overlap exactly
        Vector3 offset = new Vector3(Random.Range(-0.6f, 0.6f), 0f, Random.Range(-0.6f, 0.6f));
        var unitGo = Instantiate(unitPrefab, spawnPoint.position + offset, spawnPoint.rotation);

        // ensure unit has NavMeshAgent and UnitController components (prefab should)
        var uc = unitGo.GetComponent<UnitController>();
        if (uc == null) Debug.LogWarning("Spawned unit missing UnitController component.");
    }
}
