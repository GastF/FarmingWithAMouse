using System.Collections.Generic;
using UnityEngine;

public static class GridManager
{
    public static Dictionary<Vector3Int, Floor> floorDictionary = new Dictionary<Vector3Int, Floor>();

    public static bool IsFloorAtPosition(Vector3Int position)
    {   
        return floorDictionary.ContainsKey(position);
    }
    public static Floor GetFloorAtPosition(Vector3Int position)
    {
        if (floorDictionary.TryGetValue(position, out Floor floor))
        {   
            Debug.Log($"Found floor at {position}");
            return floor;
        }
        Debug.Log($"No floor found at {position}");
        return null;
    }
    public static void AddFloorAtPosition(Vector3Int position, Floor floor)
    {
        if (!floorDictionary.ContainsKey(position))
        {
            floorDictionary.Add(position, floor);
        }
    }
    public static void RemoveFloorAtPosition(Vector3Int position)
    {
        if (floorDictionary.ContainsKey(position))
        {
            floorDictionary.Remove(position);
            
        }
    }
}
