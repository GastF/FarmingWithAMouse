using TMPro;
using UnityEngine;

public class CropsManager : MonoBehaviour
{
    public static CropsManager Instance;
    
    public TextMeshProUGUI CarrotAmountTXT;
    public TextMeshProUGUI PotatoAmountTXT;
    public TextMeshProUGUI WheatAmountTXT;

    public int CarrotAmount = 0;
    public int PotatoAmount = 0;
    public int WheatAmount = 0;

    public void OnHarvested(GameEnums.CropType cropType, int amount)
    {
        switch (cropType)
        {
            case GameEnums.CropType.Wheat:
                WheatAmount += amount;
                UpdateField(WheatAmount, cropType);
                break;
            case GameEnums.CropType.Carrot:
                CarrotAmount += amount;
                UpdateField(CarrotAmount, cropType);
                break;
            case GameEnums.CropType.Potato:
                PotatoAmount += amount;
                UpdateField(PotatoAmount, cropType);
                break;
            default:
                Debug.LogError("Unknown crop type: " + cropType);
                break;
        }
    }
    public void UpdateField(int Amount, GameEnums.CropType cropType)
    {
        switch (cropType)
        {
            case GameEnums.CropType.Wheat:
                WheatAmountTXT.text = Amount.ToString();
                break;
            case GameEnums.CropType.Carrot:
                CarrotAmountTXT.text = Amount.ToString();
                break;
            case GameEnums.CropType.Potato:
                PotatoAmountTXT.text = Amount.ToString();
                break;
            default:
                Debug.LogError("Unknown crop type: " + cropType);
                break;
        }
    }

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
    
}
