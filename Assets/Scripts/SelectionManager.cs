using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    [Header("Layer Masks")]
    public LayerMask unitLayer;       // Assign "Unit" layer in Inspector
    public LayerMask groundLayer;     // Assign "Ground" layer in Inspector
    public LayerMask buildingLayer;   // Assign "Building" layer in Inspector

    [Header("UI References")]
    public AstralSpireHUDDisplay AstralSpireHUD;  // Drag your HUD display here

    private Camera cam;
    private UnitController selectedUnit;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        HandleLeftClick();
        HandleRightClick();
    }

    // ==============================
    // LEFT CLICK — Select Unit / Building
    // ==============================
    void HandleLeftClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        // 1?? If clicked on a building
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, buildingLayer))
        {
            BaseBuilding baseBuilding = hit.collider.GetComponent<BaseBuilding>();
            if (baseBuilding != null)
            {
                AstralSpireHUD.Show(baseBuilding);
                return;
            }
        }

        // 2?? Hide HUD if not on a building
        AstralSpireHUD.Hide();

        // 3?? If clicked on a unit
        if (Physics.Raycast(ray, out hit, 1000f, unitLayer))
        {
            var uc = hit.collider.GetComponent<UnitController>();
            if (uc != null)
            {
                SelectUnit(uc);
                return;
            }
        }

        // 4?? Clicked on ground = deselect
        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            DeselectAll();
        }
    }

    // ==============================
    // RIGHT CLICK — Command Unit
    // ==============================
    void HandleRightClick()
    {
        if (!Input.GetMouseButtonDown(1) || selectedUnit == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;

        // 1?? ATTACK if clicked on an enemy
        UnitBase target = hit.collider.GetComponent<UnitBase>();
        CombatUnit attacker = selectedUnit.GetComponent<CombatUnit>();
        if (target != null && attacker != null && target.faction != attacker.faction)
        {
            attacker.AttackTarget(target);
            return;
        }

        // 2?? GATHER if clicked on a resource node
        ResourceNode node = hit.collider.GetComponent<ResourceNode>();
        if (node != null)
        {
            GathererUnit gatherer = selectedUnit.GetComponent<GathererUnit>();
            if (gatherer != null)
            {
                gatherer.Gather(node);
                return; // stop here so it doesn’t fall through to move
            }
        }

        // 3?? Otherwise, MOVE to the clicked point on the ground
        if (((1 << hit.collider.gameObject.layer) & groundLayer) != 0)
        {
            selectedUnit.MoveTo(hit.point);
        }
    }

    // ==============================
    // Selection Helpers
    // ==============================
    public void SelectUnit(UnitController unit)
    {
        if (selectedUnit != null && selectedUnit != unit)
            selectedUnit.SetSelected(false);

        selectedUnit = unit;
        selectedUnit.SetSelected(true);
    }

    public void DeselectAll()
    {
        if (selectedUnit != null)
        {
            selectedUnit.SetSelected(false);
            selectedUnit = null;
        }
    }
}
