using UnityEngine;
using TMPro; 
using DoorKeySystem;

public class KeyEventController : MonoBehaviour {
    public Transform key; 
    public Vector3 openPosition; 
    public Vector3 closePosition; 
    public float pickUpRange = 2f; 

    public TextMeshProUGUI pickupHintUI; 
    public TextMeshProUGUI successHintUI; 
    public float successHintDuration = 2f; 

    [SerializeField]
    public KeyType keyType = KeyType.None; 

    private bool isKeyPickedUp = false; 
    private bool isPlayerInRange = false; 
    private bool isDrawerOpen = false; 

    private void Start() {
        if (pickupHintUI != null)
            pickupHintUI.gameObject.SetActive(false);
        
        if (successHintUI != null)
            successHintUI.gameObject.SetActive(false);

        if (key != null) {
            key.localPosition = closePosition;
            key.gameObject.SetActive(false);
        }
    }

    private void Update() {
        if (isDrawerOpen && isPlayerInRange && Input.GetKeyDown(KeyCode.Q) && !isKeyPickedUp) {
            PickUpKey();
        }

        UpdatePickupHint();
    }

    private void UpdatePickupHint() {
        if (pickupHintUI == null) return;

        bool shouldShowHint = isDrawerOpen && isPlayerInRange && !isKeyPickedUp;
        pickupHintUI.gameObject.SetActive(shouldShowHint);
    }

    public void SetKeyPosition() {
        isDrawerOpen = true;
        if (!isKeyPickedUp && key != null) {
            key.localPosition = openPosition;
            key.gameObject.SetActive(true);
        } else if (key != null) {
            key.gameObject.SetActive(false);
        }
        UpdatePickupHint();
    }

    public void ResetKeyPosition() {
        isDrawerOpen = false;
        if (key != null) {
            key.localPosition = closePosition;
            key.gameObject.SetActive(false);
        }
        UpdatePickupHint();
    }

    private void PickUpKey() {
        isKeyPickedUp = true;
        if (key != null) {
            key.gameObject.SetActive(false);
        }
        UpdatePickupHint(); 

        if (successHintUI != null) {
            successHintUI.gameObject.SetActive(true);
            Invoke(nameof(HideSuccessHint), successHintDuration);
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) {
            Debug.LogError("No object with 'Player' tag found!");
            return;
        }
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory == null) {
            Debug.LogError("Player is missing the PlayerInventory script!");
            return;
        }
        inventory.AddKey(keyType); 
    }

    private void HideSuccessHint() {
        if (successHintUI != null) {
            successHintUI.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = true;
            UpdatePickupHint();
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = false;
            UpdatePickupHint();
        }
    }
}
