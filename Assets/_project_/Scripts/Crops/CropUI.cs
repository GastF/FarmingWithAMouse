using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public  class CropUI : MonoBehaviour,IAccion
{

    [SerializeField] private CropSO cropData;
    [SerializeField] private  Image cropIconUI;
    private Button button;
    public Sprite CropIcon => cropData.CropStatsData[0].cropIcon;
    private void Awake()
    {
        if (cropData == null)
        {
            gameObject.SetActive(false);
            return;
        }
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        button.onClick.AddListener(OnCropClicked);

    }

    private void Start()
    {
        SetCrop(3);
    }

    private void SetCrop(int level)
    {
        cropIconUI.sprite = cropData.CropStatsData[level - 1].cropIcon;
        cropIconUI.color = cropData.CropStatsData[level - 1].cropColor;
    }
    public  void OnCropClicked()
    {
        Debug.Log("Crop Clicked: " + cropData.CropType);
        ActionManager.Instance.SetCrop(this);
    }

    public  void OnUsed(Vector3Int cellPos, Vector3 cellWorldPos)
    {
        Debug.Log($"CropUI OnUsed at cell: {cellPos}");
        if(GridManager.IsFloorAtPosition(cellPos))
        {   
            var floor = GridManager.GetFloorAtPosition(cellPos);
            var floorType = floor.GetFloorType();
            if(floorType == GameEnums.FloorType.WateredSoil)
            {
                Debug.Log("Plant Wheat at cell: " + cellPos);
                MessageManager.Instance.ShowMessage("Cultivo plantado!");

                var crop = Instantiate(cropData.Crop, cellWorldPos, Quaternion.identity);
                crop.Initialize(cropData, floor);

                floor.SetFloorType(GameEnums.FloorType.PlantedSoil);
                floor.SetPlantedCrop(crop);
            }
            else
            {
                MessageManager.Instance.ShowMessage("No se puede plantar  aquí. La tierra debe estar regada.");
                
            }

            return;
        }
        
    }
}
