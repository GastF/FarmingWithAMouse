using UnityEngine;

[CreateAssetMenu(fileName = "FloorSO", menuName = "Scriptable Objects/Floor")]
public class FloorSO : ScriptableObject
{
    [SerializeField] private Sprite onShovelSprite  ;
    [SerializeField] private Sprite onWateredSprite ;

    public Sprite OnShovelSprite => onShovelSprite;
    public Sprite OnWateredSprite =>onWateredSprite;

}
