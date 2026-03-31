using UnityEngine;
using System.Collections.Generic;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    [Header("Item Dictionary")]
    [Tooltip("Put your MergeItem prefabs here IN ORDER (Index 0 = Level 1, Index 1 = Level 2, etc.)")]
    public GameObject[] itemPrefabs;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // --- SAVE LOGIC ---
    public void SaveGame(int currentScore)
    {
        GameSaveData data = new GameSaveData();
        data.savedScore = currentScore;

        // Find every single item in the arena
        GameObject[] activeItems = GameObject.FindGameObjectsWithTag("MergeItem");

        foreach (GameObject item in activeItems)
        {
            Rigidbody rb = item.GetComponent<Rigidbody>();

            // Ignore the item currently loaded in the "gun" (it has isKinematic = true)
            if (rb != null && rb.isKinematic) continue;

            MergeItem mergeScript = item.GetComponent<MergeItem>();
            if (mergeScript != null)
            {
                ItemSaveData itemData = new ItemSaveData();
                itemData.itemLevel = mergeScript.itemLevel;
                itemData.position = item.transform.position;
                itemData.rotation = item.transform.rotation;

                data.savedItems.Add(itemData);
            }
        }

        // Convert all that data into a JSON text string and save it!
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("SaveFile", json);
        PlayerPrefs.Save();

        Debug.Log("Game Saved!");
    }

    // --- LOAD LOGIC ---
    public bool HasSaveFile()
    {
        return PlayerPrefs.HasKey("SaveFile");
    }

    public GameSaveData LoadGame()
    {
        if (HasSaveFile())
        {
            string json = PlayerPrefs.GetString("SaveFile");
            return JsonUtility.FromJson<GameSaveData>(json);
        }
        return null;
    }

    public void DeleteSaveFile()
    {
        PlayerPrefs.DeleteKey("SaveFile");
    }

    // --- BOARD MANAGEMENT ---
    public void ClearBoard()
    {
        GameObject[] activeItems = GameObject.FindGameObjectsWithTag("MergeItem");
        foreach (GameObject item in activeItems)
        {
            Destroy(item);
        }
    }

    public void SpawnSavedItems(GameSaveData data)
    {
        foreach (ItemSaveData itemData in data.savedItems)
        {
            // Level 1 items are at Index 0, Level 2 at Index 1, etc.
            int arrayIndex = itemData.itemLevel - 1;

            if (arrayIndex >= 0 && arrayIndex < itemPrefabs.Length)
            {
                Instantiate(itemPrefabs[arrayIndex], itemData.position, itemData.rotation);
            }
        }
    }
}