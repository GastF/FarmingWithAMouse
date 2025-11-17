using UnityEngine;

public class Shovel : Tool
{   
    [SerializeField] private Floor holePrefab;
    public override void OnUsed(Vector3Int cellPos, Vector3 cellWorldPos)
    {   
        if(GridManager.IsFloorAtPosition(cellPos))
        {
            Debug.Log("There is already a floor at this position.");
            MessageManager.Instance.ShowMessage($"Ya hay un hueco aquí.");
            return;
        }
        Debug.Log("Dig hole at cell: " + cellPos);
            MessageManager.Instance.ShowMessage($"Hueco cavado.");
        var floor = Instantiate(holePrefab, cellWorldPos, Quaternion.identity);
        GridManager.AddFloorAtPosition(cellPos, floor);
        floor.GridPosition = cellPos;
        floor.SetFloorType(GameEnums.FloorType.Soil);
    }
}
