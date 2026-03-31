using UnityEngine;
using System.Collections.Generic;

// This tells Unity it is allowed to convert these classes into JSON text
[System.Serializable]
public class ItemSaveData
{
    public int itemLevel;
    public Vector3 position;
    public Quaternion rotation;
}

[System.Serializable]
public class GameSaveData
{
    public int savedScore;
    public List<ItemSaveData> savedItems = new List<ItemSaveData>();
}