using UnityEngine;

public class WalkController : MonoBehaviour {
    [Header("Movement Parameters")]
    [Tooltip("Character movement speed")]
    public float moveSpeed = 3f;
    
    [Tooltip("Character rotation speed")]
    public float rotateSpeed = 3f;
    
    [Tooltip("Ground check distance")]
    public float groundCheckDistance = 1.5f;
    
    [Tooltip("Allowed step down height")]
    public float stepDownDistance = 0.3f;
    
    [Tooltip("Gravity strength")]
    public float gravity = -15f;
    
    [Tooltip("Layer mask for ground detection")]
    public LayerMask groundLayer; 

    [Header("Component References")]
    [Tooltip("Animator component reference")]
    public Animator animator;
    
    [Tooltip("Main camera (for direction判断)")]
    public Transform cameraTransform;

    private CharacterController cc;
    private Vector3 moveDir;
    private bool isGrounded;
    private RaycastHit groundHit;
    private bool isMoving;

    void Start() {
        cc = GetComponent<CharacterController>();
        if (cc == null) {
            cc = gameObject.AddComponent<CharacterController>();
        }
        
        cc.height = 1.8f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 0.9f, 0);
        cc.stepOffset = 0.3f;
        cc.slopeLimit = 45f;
        
        if (animator != null) {
            animator.speed = 0;
        } else {
            Debug.LogWarning("Animator component not assigned, animations will not play");
        }

        if (cameraTransform == null) {
            cameraTransform = Camera.main.transform;
            if (cameraTransform == null) {
                Debug.LogWarning("Main camera not found, will use character's own direction");
            }
        }
    }

    void Update() {
        CheckGrounded();
        HandleRotation();
        HandleInput();
        CalculateMoveDirection();
        ApplyGravityAndGrounding();
        cc.Move(moveDir * Time.deltaTime);
        ControlAnimation();
    }

    private void CheckGrounded() {
        Vector3 origin = transform.position + cc.center - new Vector3(0, cc.height / 2, 0);
        isGrounded = Physics.Raycast(origin, Vector3.down, out groundHit, groundCheckDistance, groundLayer);
        
        if (!isGrounded) {
            isGrounded = Physics.CheckSphere(origin, cc.radius * 0.9f, groundLayer);
        }
    }

    private void HandleRotation() {
        if (cameraTransform != null) {
            Quaternion targetRot = Quaternion.Euler(
                transform.eulerAngles.x,
                cameraTransform.eulerAngles.y,
                transform.eulerAngles.z
            );
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }
    }

    private void HandleInput() {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        isMoving = Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f;
    }

    private void CalculateMoveDirection() {
        if (isMoving) {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            
            if (cameraTransform != null) {
                Vector3 camForward = Vector3.Scale(cameraTransform.forward, new Vector3(1, 0, 1)).normalized;
                moveDir.x = (v * camForward.x + h * cameraTransform.right.x) * moveSpeed;
                moveDir.z = (v * camForward.z + h * cameraTransform.right.z) * moveSpeed;
            } else {
                moveDir.x = h * moveSpeed;
                moveDir.z = v * moveSpeed;
            }
        } else {
            moveDir.x = 0;
            moveDir.z = 0;
        }
    }

    private void ApplyGravityAndGrounding() {
        if (isGrounded) {
            if (groundHit.distance > 0.01f && groundHit.distance <= stepDownDistance) {
                moveDir.y = -groundHit.distance / Time.deltaTime;
            } else {
                moveDir.y = -1f;
            }
        } else {
            moveDir.y += gravity * Time.deltaTime;
            
            if (moveDir.y < -10f) {
                moveDir.y = -10f;
            }
        }
    }

    private void ControlAnimation() {
        if (animator != null) {
            animator.speed = isMoving ? 1f : 0f;
        }
    }

    void OnDrawGizmos() {
        if (cc == null) return;
        
        Vector3 origin = transform.position + cc.center - new Vector3(0, cc.height / 2, 0);
        
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(origin, origin + Vector3.down * groundCheckDistance);
        
        Gizmos.DrawWireSphere(origin, cc.radius * 0.9f);
    }
}
