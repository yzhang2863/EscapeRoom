/*
 *   Original Code by Vitaly Okulov (www.facebook.com/notlonely92)
 *   Modified and added KeyType, Trigger, etc
 */ 
using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using DoorKeySystem; 
public class DoorScript : MonoBehaviour {
    private Transform[] Childs;
    private Transform Joint01;
    private Transform Joint02;
    public enum OpenStyle { BUTTON, AUTOMATIC }
 
    [Serializable]
    public class DoorControls {
        public float openingSpeed = 1f;          
        public float closingSpeed = 1.3f;       
        [Range(0, 1)] public float closeStartFrom = 0.6f; 
        public OpenStyle openMethod;            
        public KeyCode openButton = KeyCode.E;  
        public bool autoClose = false;          
    }

    [Serializable]
    public class AnimNames {
        public string OpeningAnim = "Door_open"; 
        public string LockedAnim = "Door_locked";
    }

    [Serializable]
    public class DoorSounds {
        public bool enabled = true;              
        public AudioClip open;                  
        public AudioClip close;                  
        public AudioClip closed;                
        [Range(0, 1.0f)] public float volume = 1.0f; 
        [Range(0, 0.4f)] public float pitchRandom = 0.2f;
    }

    [Serializable]
    public class DoorTexts {
        public bool enabled = false;            
        public string openingText = "Press [BUTTON] to open"; 
        public string closingText = "Press [BUTTON] to close";
        public string lockText = "You need a key!";            
        public string keyObtainedText = "Has key! Press [BUTTON] to open"; 
        public GameObject TextPrefab;        
    }

    [Serializable]
    public class KeySystem {
        public bool enabled = false;             
        [HideInInspector] public bool isUnlock = false; 
        public GameObject LockPrefab;          
        public KeyType requiredKey;        
    }
 
    [Tooltip("Player's head tag (usually 'MainCamera')")]
    public string PlayerHeadTag = "MainCamera";

    [Tooltip("Empty object on the door knob for line-of-sight detection")]
    public Transform knob; 
 
    public DoorControls controls = new DoorControls();
    public AnimNames AnimationNames = new AnimNames();
    public DoorSounds doorSounds = new DoorSounds();
    public DoorTexts doorTexts = new DoorTexts();
    public KeySystem keySystem = new KeySystem();

    private Transform player;               
    private bool Opened = false;            
    private bool inZone = false;            
    private Canvas TextObj;                
    private Text theText;                   
    private AudioSource SoundFX;           
    private Animation doorAnimation;        
    private Animation LockAnim;             
    private PlayerInventory playerInventory;
 
    void Start (){
        Childs = GetComponentsInChildren<Transform>();
        foreach (Transform Child in Childs) {
            if (Child.name == "Joint01") {
                Joint01 = Child.transform;
            } else if (Child.name == "Joint02") {
                Joint02 = Child.transform;
            }
        }

        foreach(Transform Child in Childs) {
            if(Child.name == "Door_bottom01") {
                Child.parent = Joint01;
            } else if(Child.name == "Door_bottom02") {
                Child.parent = Joint02;
            }
        }
        if(controls.openMethod == OpenStyle.AUTOMATIC) {
            controls.autoClose = true;
        }
        if(PlayerHeadTag == "") {
            Debug.LogError("[DoorScript] Player head tag is empty!");
        }

        if (GameObject.FindWithTag(PlayerHeadTag) != null) {
            player = GameObject.FindWithTag(PlayerHeadTag).transform;
            Debug.Log($"[DoorScript] Found player head: {player.name}");
        } else {
            Debug.LogError($"[DoorScript] Player head with tag '{PlayerHeadTag}' not found!");
        }
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) {
            playerInventory = playerObj.GetComponent<PlayerInventory>();
            if (playerInventory != null) {
                Debug.Log($"[DoorScript] Found PlayerInventory component.");
            } else {
                Debug.LogError("[DoorScript] PlayerInventory script not found on player object!");
            }
        } else {
            Debug.LogError("[DoorScript] Player object with tag 'Player' not found!");
        }

        AddText();
        AddLock();
        AddAudioSource();
        DetectDoorKnob();
        doorAnimation = GetComponent<Animation>();
        if (doorAnimation == null) {
            Debug.LogError("[DoorScript] Animation component not found on door object!");
        }
    }

    void AddText() {
        if(doorTexts.enabled) {
            if(doorTexts.TextPrefab == null) {
                Debug.LogWarning("[DoorScript] Text prefab not set, hint text functionality disabled.");
                doorTexts.enabled = false;
                return;
            }

            GameObject go = Instantiate(doorTexts.TextPrefab, Vector3.zero, Quaternion.identity) as GameObject;
            go.name = "DoorHintText";
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            TextObj = go.GetComponent<Canvas>();
            if (TextObj == null) {
                Debug.LogError("[DoorScript] Canvas component not found on text prefab!");
                Destroy(go);
                doorTexts.enabled = false;
                return;
            }

            theText = TextObj.GetComponentInChildren<Text>();
            if (theText == null) {
                Debug.LogError("[DoorScript] Text component not found in text prefab!");
                Destroy(go);
                doorTexts.enabled = false;
                return;
            }

            TextObj.enabled = false; 
        }
    }

    // Initialize lock visual
    void AddLock() {
        if(!keySystem.enabled) return;

        if(keySystem.LockPrefab != null) {
            GameObject lockObj = Instantiate(keySystem.LockPrefab, transform);
            lockObj.name = "DoorLock";
            LockAnim = lockObj.GetComponent<Animation>();
            if (LockAnim == null) {
                Debug.LogWarning("[DoorScript] Animation component not found on lock prefab!");
            }
        } else {
            Debug.LogWarning("[DoorScript] Lock prefab not set.");
        }
    }

    void AddAudioSource() {
        GameObject go = new GameObject("DoorSoundFX");
        go.transform.SetParent(transform);
        go.transform.localPosition = Vector3.zero;
        SoundFX = go.AddComponent<AudioSource>();
        SoundFX.volume = doorSounds.volume;
        SoundFX.spatialBlend = 1; // 3D sound
        SoundFX.playOnAwake = false;
        SoundFX.rolloffMode = AudioRolloffMode.Linear;
    }

    void DetectDoorKnob() {
        if(knob == null) {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            foreach(Transform child in children) {
                if(child.name == "doorKnob") {
                    knob = child;
                    Debug.Log($"[DoorScript] Found door knob: {child.name}");
                    break;
                }
            }
        }

        if(knob == null) {
            Debug.LogError("[DoorScript] Door knob object (child named 'doorKnob') not found!");
        }
    }
 
    void Update () {
        if (!doorAnimation.isPlaying && SoundFX.isPlaying) {
            SoundFX.Stop();
        }

        if(!inZone) {
            HideHint();
            return;
        }
        if(controls.openMethod == OpenStyle.AUTOMATIC && !Opened) {
            OpenDoor();
        }
        if(PLayerIsLookingAtDoorKnob()) {
            if(controls.openMethod == OpenStyle.BUTTON) {
                ShowHint();
            }
        } else {
            HideHint();
            return;
        }
        if(!Input.GetKeyDown(controls.openButton) || controls.openMethod != OpenStyle.BUTTON) {
            return;
        }

        if(Opened) {
            if(!controls.autoClose) {
                CloseDoor();
            }
        } 

        else {
            if(keySystem.enabled) {
                if(keySystem.isUnlock) {
                    OpenLockDoor();
                } 
                else {
                    // Check for required key
                    if (playerInventory != null && playerInventory.HasKey(keySystem.requiredKey)) {
                        Debug.Log($"[DoorScript] Detected {keySystem.requiredKey} key, unlocking door!");
                        keySystem.isUnlock = true;
                        OpenLockDoor();
                    } else {
                        string inventoryInfo = playerInventory != null 
                            ? string.Join(",", playerInventory.collectedKeys) 
                            : "No inventory component";
                        Debug.Log($"[DoorScript] Requires {keySystem.requiredKey} key. Inventory has: {inventoryInfo}");
                        PlayClosedFXs(); 
                    }
                }
            } 

            else {
                OpenDoor();
            }
        }
    }

    bool PLayerIsLookingAtDoorKnob() {
        if(knob == null || player == null) {
            return false;
        }

        Vector3 cameraForward = player.TransformDirection(Vector3.forward);
        Vector3 toKnob = knob.position - player.position;
        float dotProduct = Vector3.Dot(cameraForward.normalized, toKnob.normalized);
        return dotProduct > 0.9f; 
    }
 
    void OpenLockDoor() {
        Debug.Log("[DoorScript] Executing unlock and open logic.");
        if(keySystem.LockPrefab != null && LockAnim != null && LockAnim["Lock_open"] != null) {
            LockAnim.Play("Lock_open");
            Invoke("OpenDoor", 1f); 
        } else {
            OpenDoor(); 
        }
    }

    public void Unlock() {
        keySystem.isUnlock = true;
        Debug.Log("[DoorScript] Door force-unlocked.");
    }

    void OnTriggerEnter(Collider other) {
        if(other.tag != PlayerHeadTag) return;
        
        inZone = true;
        Debug.Log("[DoorScript] Player entered door trigger zone.");
    }

    void OnTriggerExit(Collider other) {
        if (other.tag != PlayerHeadTag) return;

        inZone = false;
        Debug.Log("[DoorScript] Player exited door trigger zone.");
        // Auto-close if enabled
        if(Opened && controls.autoClose) {
            CloseDoor();
        }
    }

    void ShowHint() {
    if (Opened) {
        if(!controls.autoClose) {
            CloseText();
        }
    } else {
        if(keySystem.enabled && !keySystem.isUnlock) {
            bool hasKey = playerInventory != null && playerInventory.HasKey(keySystem.requiredKey);
            if (hasKey) {
                ShowText(doorTexts.keyObtainedText); 
            } else {
                LockText();
            }
        } else {
            OpenText(); 
        }
    }
}

    // Hide all hints
    void HideHint() {
        if(controls.openMethod == OpenStyle.BUTTON) {
            HideText();
        }
    }

    // Play sound effect with pitch variation
    void PlaySFX(AudioClip clip) {
        if(!doorSounds.enabled || clip == null) return;

        SoundFX.pitch = UnityEngine.Random.Range(1 - doorSounds.pitchRandom, 1 + doorSounds.pitchRandom);
        SoundFX.clip = clip;
        SoundFX.Play();
    }

    void PlayClosedFXs() {
        if (doorSounds.closed != null) {
            PlaySFX(doorSounds.closed);
        }
        if(doorAnimation[AnimationNames.LockedAnim] != null) {
            doorAnimation.Play(AnimationNames.LockedAnim);
            doorAnimation[AnimationNames.LockedAnim].speed = 1;
            doorAnimation[AnimationNames.LockedAnim].normalizedTime = 0;
        } else {
            Debug.LogWarning($"[DoorScript] Locked animation '{AnimationNames.LockedAnim}' not found.");
        }
    }

    void CloseSound() {
        if(doorAnimation[AnimationNames.OpeningAnim].speed < 0 && doorSounds.close != null) {
            PlaySFX(doorSounds.close);
        }
    }
    void OpenText() {
        ShowText(doorTexts.openingText);
    }
    void LockText() {
        ShowText(doorTexts.lockText);
    }

    void CloseText() {
        ShowText(doorTexts.closingText);
    }
    void ShowText(string txt) {
        if(!doorTexts.enabled || TextObj == null || theText == null) return;

        string tempTxt = txt;
        if(controls.openMethod == OpenStyle.BUTTON) {
            tempTxt = txt.Replace("[BUTTON]", "'" + controls.openButton.ToString() + "'");
        }
        
        theText.text = tempTxt;
        TextObj.enabled = true;
    }
    void HideText() {
        if(!doorTexts.enabled || TextObj == null) return;
        TextObj.enabled = false;
    }
    void OpenDoor() {
        if(doorAnimation == null) return;

        if(doorAnimation[AnimationNames.OpeningAnim] == null) {
            Debug.LogError($"[DoorScript] Opening animation '{AnimationNames.OpeningAnim}' not found.");
            return;
        }

        doorAnimation.Play(AnimationNames.OpeningAnim);
        doorAnimation[AnimationNames.OpeningAnim].speed = controls.openingSpeed;
        if(doorSounds.open != null) {
            PlaySFX(doorSounds.open);
        }
        Opened = true;
        if (controls.openMethod == OpenStyle.BUTTON) {
            HideText();
        }
        keySystem.enabled = false; 
        Debug.Log("[DoorScript] Door opened.");
    }
    void CloseDoor() {
        if(doorAnimation == null || doorAnimation[AnimationNames.OpeningAnim] == null) return;

        if (doorAnimation[AnimationNames.OpeningAnim].normalizedTime < 0.98f && doorAnimation[AnimationNames.OpeningAnim].normalizedTime > 0) {
            doorAnimation[AnimationNames.OpeningAnim].speed = -controls.closingSpeed;
            doorAnimation.Play(AnimationNames.OpeningAnim);
        } else {
            doorAnimation[AnimationNames.OpeningAnim].speed = -controls.closingSpeed;
            doorAnimation[AnimationNames.OpeningAnim].normalizedTime = controls.closeStartFrom;
            doorAnimation.Play(AnimationNames.OpeningAnim);
        }

        if(doorAnimation[AnimationNames.OpeningAnim].normalizedTime > controls.closeStartFrom) {
            doorAnimation[AnimationNames.OpeningAnim].speed = -controls.closingSpeed;
            doorAnimation[AnimationNames.OpeningAnim].normalizedTime = controls.closeStartFrom;
            doorAnimation.Play(AnimationNames.OpeningAnim);
        }

        Opened = false;
        if (controls.openMethod == OpenStyle.BUTTON && !controls.autoClose) {
            HideText();
        }
        Debug.Log("[DoorScript] Door closed.");
    }
}