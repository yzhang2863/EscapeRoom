using UnityEngine;

public class PlayerController : MonoBehaviour {
    public float moveSpeed = 3f;     
    public float rotateSpeed = 5f;    
    public float groundCheckDistance = 2f; 
    private CharacterController cc;

    void Start() {
        cc = GetComponent<CharacterController>();
        if (cc == null) {
            cc = gameObject.AddComponent<CharacterController>();
        }

        cc.height = 1.8f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 0.9f, 0);
    }

    void Update() {
        float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
        transform.Rotate(Vector3.up, mouseX);

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveDir = transform.right * horizontal + transform.forward * vertical;
        moveDir.y = 0;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance)) {
            float targetY = hit.point.y + cc.height / 2 - cc.radius;
            transform.position = new Vector3(
                transform.position.x,
                Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * 10f),
                transform.position.z
            );
        }

        cc.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
    }
}