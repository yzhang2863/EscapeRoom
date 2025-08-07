using UnityEngine;
using TMPro;
using DoorKeySystem;

public class KeyPickupScript : MonoBehaviour {
    [SerializeField] public KeyType keyType = KeyType.None;

    public float pickUpRange = 2f;

    public TextMeshProUGUI pickupHintUI;

    public TextMeshProUGUI successHintUI;

    public float successHintDuration = 2f;

    private bool isPlayerInRange = false;
    private bool isPickedUp = false;

    private void Start() {
        if (pickupHintUI != null)
            pickupHintUI.gameObject.SetActive(false);
        
        if (successHintUI != null)
            successHintUI.gameObject.SetActive(false);

        gameObject.SetActive(true);
    }

    private void Update() {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.Q) && !isPickedUp) {
            PickUpKey();
        }
    }

    private void PickUpKey() {
        isPickedUp = true;
        gameObject.SetActive(false);

        if (successHintUI != null) {
            successHintUI.gameObject.SetActive(true);
            Invoke(nameof(HideSuccessHint), successHintDuration);
        }

        if (pickupHintUI != null)
            pickupHintUI.gameObject.SetActive(false);

        AddKeyToInventory();
    }

    private void AddKeyToInventory() {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) {
            Debug.LogError("Player object with 'Player' tag not found!");
            return;
        }

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory == null) {
            Debug.LogError("PlayerInventory script not attached to player object!");
            return;
        }

        inventory.AddKey(keyType);
        Debug.Log($"Successfully picked up {keyType} key");
    }

    private void HideSuccessHint() {
        if (successHintUI != null)
            successHintUI.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player") && !isPickedUp) {
            isPlayerInRange = true;
            if (pickupHintUI != null)
                pickupHintUI.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = false;
            if (pickupHintUI != null)
                pickupHintUI.gameObject.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickUpRange);
    }
}
