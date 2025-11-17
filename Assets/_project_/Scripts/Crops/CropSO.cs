using System;
using UnityEngine;
using static GameEnums;

[CreateAssetMenu(fileName = "Crop", menuName = "Scriptable Objects/Crop")]
public class CropSO : ScriptableObject
{
    [SerializeField] private CropType cropType;
    [SerializeField] private Crop cropPrefab;
    
    [SerializeField] private CropStats[] cropStatsData = new CropStats[3];

    [Serializable]
    public struct CropStats
    {   
        public Sprite cropIcon;
        public Color cropColor;
        public int growthTime;
        public int yieldAmount;
        public int sellPrice;
    }
    public Crop Crop => cropPrefab;
    public CropType CropType => cropType;
    public CropStats[] CropStatsData => cropStatsData;
    
}
