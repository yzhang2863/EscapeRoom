using UnityEngine;
using DoorKeySystem;

public class Key : MonoBehaviour {
    public KeyType keyType;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) { 
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null) {
                inventory.AddKey(keyType); 
                Destroy(gameObject); 
                Debug.Log($"Picked up {keyType} key!");
            } else {
                Debug.LogError("Player is missing the PlayerInventory script!");
            }
        }
    }
}