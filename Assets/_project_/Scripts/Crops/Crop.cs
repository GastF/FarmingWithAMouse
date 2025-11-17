using UnityEngine;
using static GameEnums;
public class Crop : MonoBehaviour
{   
    [SerializeField] private SpriteRenderer cropRenderer;
    private CropSO data;
    private Floor floor;
    
    public GrowthStage currentStage = GrowthStage.Seed;
    public float currentGrowthTimer = 0f;
    private int yieldAmount = 0;
    private int sellPrice = 0;
    public void Initialize(CropSO cropData, Floor plantedOn)
    {
        data = cropData;
        floor = plantedOn;
        cropRenderer.sprite = data.CropStatsData[0].cropIcon;
        cropRenderer.color = data.CropStatsData[0].cropColor;
        sellPrice = data.CropStatsData[0].sellPrice;
        yieldAmount = data.CropStatsData[0].yieldAmount;
        currentStage = GrowthStage.Seed;
        currentGrowthTimer = 0f;
    }
    public void Grow()
    {
        // Implement growth logic here
        Debug.Log("Crop is growing...");
        switch (currentStage)
        {
            case GrowthStage.Seed:
                currentStage = GrowthStage.Sprout;
                SetState(currentStage);
                break;
            case GrowthStage.Sprout:
                currentStage = GrowthStage.Mature;
                SetState(currentStage);
                break;
            case GrowthStage.Mature:
                // Already mature, do nothing or reset growth
                break;
            default:
                throw new System.ArgumentOutOfRangeException();
        }
    }
    private void SetState(GrowthStage stage)
    {
        switch (stage)
        {
            case GrowthStage.Seed:
                cropRenderer.sprite = data.CropStatsData[0].cropIcon;
                cropRenderer.color = data.CropStatsData[0].cropColor;
                sellPrice = data.CropStatsData[0].sellPrice;
                yieldAmount = data.CropStatsData[0].yieldAmount;
                break;
            case GrowthStage.Sprout:
                cropRenderer.sprite = data.CropStatsData[1].cropIcon;
                cropRenderer.color = data.CropStatsData[1].cropColor;
                sellPrice = data.CropStatsData[1].sellPrice;
                yieldAmount = data.CropStatsData[1].yieldAmount;
                break;
            case GrowthStage.Mature:
                cropRenderer.sprite = data.CropStatsData[2].cropIcon;
                cropRenderer.color = data.CropStatsData[2].cropColor;
                sellPrice = data.CropStatsData[2].sellPrice;
                yieldAmount = data.CropStatsData[2].yieldAmount;
                break;
            default:
                throw new System.ArgumentOutOfRangeException();
        }
    }

    void Update()
    {
        if (currentStage != GrowthStage.Mature)
        {
            currentGrowthTimer += Time.deltaTime;
            if (currentGrowthTimer >= data.CropStatsData[(int)currentStage].growthTime)
            {
                Grow();
                currentGrowthTimer = 0f;
            }
        }
    }

    public void Harvest()
    {
        // Implement harvesting logic here
        Debug.Log("Crop harvested! Yield: " + yieldAmount);
        MessageManager.Instance.ShowMessage($"Cosechado {data.CropType}! Obtuviste: {yieldAmount}");
        GridManager.RemoveFloorAtPosition(floor.GridPosition);

        CropsManager.Instance.OnHarvested(data.CropType, yieldAmount);

        Destroy(floor.gameObject);
        Destroy(this.gameObject);    
    }
}
