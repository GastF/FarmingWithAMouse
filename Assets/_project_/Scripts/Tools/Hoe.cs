using UnityEngine;

public class Hoe : Tool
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
                    Debug.Log($"Can´t  haverst soil at {cellPos} there is nothing planted.");
                    MessageManager.Instance.ShowMessage($"No se puede cosechar no hay nada plantado.");

                    break;
                case GameEnums.FloorType.WateredSoil:
                    MessageManager.Instance.ShowMessage($"No se puede cosechar no hay nada plantado.");
                    break;
                case GameEnums.FloorType.PlantedSoil:
                    Debug.Log("Harvesting!");
                    
                    floor.GetPlantedCrop().Harvest();
                    break;
                default:
                    break;
            }
            return;
        }
        Debug.Log("No floor at this position to water.");
    }
}
