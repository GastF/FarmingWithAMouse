using UnityEngine;

public class Water : Tool
{
    public override void OnUsed(Vector3Int cellPos, Vector3 cellWorldPos)
    {
        if(GridManager.IsFloorAtPosition(cellPos))
        {
            Floor floor =  GridManager.GetFloorAtPosition(cellPos);
            var type = floor.GetFloorType();
            switch (type)
            {
                case GameEnums.FloorType.Soil:
                    Debug.Log($"Watering soil at {cellPos}");
                    MessageManager.Instance.ShowMessage($"Suelo regado.");

                    floor.SetFloorType(GameEnums.FloorType.WateredSoil);
                    break;
                case GameEnums.FloorType.WateredSoil:
                MessageManager.Instance.ShowMessage($"El suelo ya está regado.");
                    Debug.Log("Soil is already watered.");
                    break;
                case GameEnums.FloorType.PlantedSoil:
                    MessageManager.Instance.ShowMessage($"Regar el suelo plantado no está implementado aún.");
                    Debug.Log("Watering planted soil not implemented yet.");
                    break;
                default:
                    break;
            }
            return;
        }
        Debug.Log("No floor at this position to water.");
    }
}
