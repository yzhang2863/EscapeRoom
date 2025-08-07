using UnityEngine;

public class CameraController : MonoBehaviour {
    [Header("Required: Target Character")]
    public Transform target; 

    [Header("View Parameters")]
    public float distance = 3f; 
    public float height = 0.8f; 
    public float xSensitivity = 2f; 
    public float ySensitivity = 2f; 

    [Header("View Restrictions")]
    public float minYAngle = -30f; 
    public float maxYAngle = 60f; 

    private float xAngle; 
    private float yAngle; 

    void Start() {
        if (target != null) {
            Vector3 angles = transform.eulerAngles;
            xAngle = angles.y;
            yAngle = angles.x;
        } else {
            Debug.LogError("Camera is not associated with a character! Please drag the character into the target field");
        }
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate() {
        if (target == null) return;

        xAngle += Input.GetAxis("Mouse X") * xSensitivity;
        yAngle -= Input.GetAxis("Mouse Y") * ySensitivity;
        yAngle = Mathf.Clamp(yAngle, minYAngle, maxYAngle);

        Quaternion rotation = Quaternion.Euler(yAngle, xAngle, 0);
        Vector3 targetPos = target.position + Vector3.up * height;
        Vector3 offset = new Vector3(0, 0, -distance);
        transform.position = targetPos + rotation * offset;
        transform.LookAt(targetPos);
    }
}
