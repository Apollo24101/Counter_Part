using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    public Transform target;

    [Header("Orbit")]
    public float mouseSensitivity = 180f;
    public float smoothSpeed = 12f;

    [Header("Vertical")]
    public float minPitch = -25f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * mouseSensitivity * Time.deltaTime;
        pitch -= mouseY * mouseSensitivity * Time.deltaTime;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion targetRotation =
            Quaternion.Euler(pitch, yaw, 0);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            smoothSpeed * Time.deltaTime);

        transform.position = target.position;
    }
}