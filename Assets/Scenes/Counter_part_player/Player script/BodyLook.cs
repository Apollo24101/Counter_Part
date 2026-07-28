using UnityEngine;

public class BodyLook : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float sensitivity = 250f;

    private float yaw;
    private float yawInput;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
    }

    // Called by PlayerInputRouter
    public void SetYawInput(float input)
    {
        yawInput = input;
    }

    private void Update()
    {
        yaw += yawInput * sensitivity * Time.deltaTime;

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}