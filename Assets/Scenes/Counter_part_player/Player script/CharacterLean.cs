using UnityEngine;

public class CharacterLean : MonoBehaviour
{
    public float maxLean = 12f;
    public float leanSpeed = 8f;

    private float currentLean;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        float targetLean = -horizontal * maxLean;

        currentLean = Mathf.Lerp(
            currentLean,
            targetLean,
            Time.deltaTime * leanSpeed);

        transform.localRotation =
            Quaternion.Euler(0, 0, currentLean);
    }
}