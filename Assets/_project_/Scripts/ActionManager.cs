using UnityEngine;
using UnityEngine.EventSystems;

public class ActionManager : MonoBehaviour
{   
    public static ActionManager Instance;
    [SerializeField] private Grid farmGrid;
    [SerializeField] private SpriteRenderer followCursor;
    public Tool SelectedTool;
    public CropUI SelectedCrop;
    
    //Singleton Pattern
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (SelectedTool == null && SelectedCrop == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            UseAccionAtMouse();
        }
    }
    
    private void UseAccionAtMouse()
    {   
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        // 1. Convertir el mouse a mundo
        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        world.z = 0;

        // 2. Convertir el mundo a celda
        Vector3Int cell = farmGrid.WorldToCell(world);

        // 3. Obtener el centro de la celda
        Vector3 cellCenter = farmGrid.GetCellCenterWorld(cell);

        var accion = IsActionToolOrCrop();
        
        accion.OnUsed(cell, cellCenter);
    }

    private IAccion IsActionToolOrCrop()
    {
        if(SelectedTool != null)
        {
            return SelectedTool;
        }
        else if(SelectedCrop != null)
        {
            return SelectedCrop;
        }
        return null;
    }
    public void SetTool(Tool tool)
    {
        SelectedTool = tool;
        SelectedCrop = null;
        followCursor.sprite = tool.ToolIcon;
        followCursor.color = Color.white;
    }
    public void SetCrop(CropUI crop)
    {
        SelectedCrop = crop;
        SelectedTool = null;
        followCursor.sprite = crop.CropIcon;
        followCursor.color = Color.white;

    }



}
