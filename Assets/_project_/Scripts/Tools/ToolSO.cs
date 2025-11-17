using UnityEngine;
using static GameEnums;

[CreateAssetMenu(fileName = "Tool", menuName = "Scriptable Objects/Tool")]
public class ToolSO : ScriptableObject
{
    [SerializeField] private  string toolName;  
    [SerializeField] private  Sprite toolIcon;
    [SerializeField] private  float toolPower;
    [SerializeField] private ToolType toolType;

    public string ToolName => toolName;
    
    public Sprite ToolIcon => toolIcon;
    public float ToolPower => toolPower;
    
    public ToolType ToolType => toolType;

}
