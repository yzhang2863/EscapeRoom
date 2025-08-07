using UnityEngine;
using System.Collections.Generic;
using DoorKeySystem;

public class PlayerInventory : MonoBehaviour {
    public List<KeyType> collectedKeys = new List<KeyType>();

    public void AddKey(KeyType key) {
        if (!collectedKeys.Contains(key)) {
            collectedKeys.Add(key);
            Debug.Log($"[Inventory] Added: {key}, Current inventory: {string.Join(",", collectedKeys)}");
        }
    }

    public bool HasKey(KeyType key) {
        bool has = collectedKeys.Contains(key);
        Debug.Log($"[Inventory Check] Has {key} : {has}");
        return has;
    }
}
