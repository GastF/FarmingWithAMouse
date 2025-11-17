using UnityEngine;

public interface IAccion
{
    
    void OnUsed(Vector3Int cellPos, Vector3 cellWorldPos);
}
