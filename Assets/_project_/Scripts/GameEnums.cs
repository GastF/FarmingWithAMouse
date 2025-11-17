using UnityEngine;

public static class GameEnums
{

    public enum ToolType
    {
        None,
        Hoe,
        WateringCan,
        Axe,
        Pickaxe,
        Scythe,
        Shovel
    }
    public enum CropType
    {
        None,
        Wheat,
        Corn,
        Carrot,
        Potato
    }
    public enum GrowthStage
    {
        Seed,
        Sprout,
        Mature
    }
    public enum FloorType
    {
        None,
        Soil,
        WateredSoil,
        PlantedSoil
    }
}
