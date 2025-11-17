using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public abstract class Tool : MonoBehaviour, IAccion
{
    [SerializeField] private ToolSO toolData;
    [SerializeField] private Image  toolIconUI;

    public Sprite ToolIcon => toolData.ToolIcon;
    private Button button;

    private void Awake()
    {
        if (toolData == null)
        {
            gameObject.SetActive(false);
            return;
        }
        button = GetComponent<Button>();
    }
    void OnEnable()
    {
        button.onClick.AddListener(OnToolUIPressed);
    }
    private void Start()
    {
        toolIconUI.sprite = toolData.ToolIcon;
    }
    public virtual void OnToolUIPressed()
    {
        Debug.Log("Tool Clicked: " + toolData.ToolType);
        ActionManager.Instance.SetTool(this);        

    }

    public virtual void OnUsed(Vector3Int cellPos, Vector3 cellWorldPos)
    {
        //Debug.Log(toolData.ToolType + " used on " + cellPos);
    }

}

   

