using System;
using UnityEngine;
using static GameEnums;

public class Floor : MonoBehaviour
{
    
    [SerializeField] private FloorSO floorData;
    [SerializeField] private SpriteRenderer floorSpriteRenderer;
    private FloorType FloorType;
    public Vector3Int GridPosition;
    private Crop plantedCrop;
    
    public FloorType GetFloorType()
    {
        return FloorType;
    }

    public void SetPlantedCrop(Crop crop)
    {
        plantedCrop = crop;
    }
    public Crop GetPlantedCrop()
    {
        return plantedCrop;
    }
    public void SetFloorType(FloorType newType)
    {
        FloorType = newType;
        UpdateFloorSprite();
    }

    private void UpdateFloorSprite()
    {
        switch (FloorType)
        {
            
            case FloorType.Soil:
                // Assign soil sprite
                Debug.Log($"Sprite set to {floorData.OnShovelSprite}");
                floorSpriteRenderer.sprite = floorData.OnShovelSprite;

                break;
            case FloorType.WateredSoil:
                // Assign watered soil sprite
                Debug.Log($"Sprite set to {floorData.OnWateredSprite}");
                floorSpriteRenderer.sprite = floorData.OnWateredSprite;
                break;
            case FloorType.PlantedSoil:
                // Assign planted soil sprite

                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
