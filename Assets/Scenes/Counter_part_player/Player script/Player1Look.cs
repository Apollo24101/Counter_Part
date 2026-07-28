using UnityEngine;

public class Player1Look : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float sensitivity = 250f;
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;

    private float pitch;
    private float pitchInput;

    // Called by PlayerInputRouter
    public void SetPitchInput(float input)
    {
        pitchInput = input;
    }

    private void Update()
    {
        pitch -= pitchInput * sensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}