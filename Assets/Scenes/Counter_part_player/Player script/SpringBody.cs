using UnityEngine;

public class SpringBody : MonoBehaviour
{
    [Header("References")]
    public Rigidbody playerRb;

    [Header("Spring")]
    public float maxLean = 8f;
    public float springSpeed = 8f;
    public float returnSpeed = 5f;

    [Header("Bounce")]
    public float bounceAmount = 0.06f;
    public float bounceSpeed = 10f;

    Vector3 startPos;
    Quaternion startRot;

    float currentLeanX;
    float currentLeanZ;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
    }

    void LateUpdate()
    {
        if (playerRb == null)
            return;

#if UNITY_6000_0_OR_NEWER
        Vector3 velocity = playerRb.linearVelocity;
#else
        Vector3 velocity = playerRb.velocity;
#endif

        Vector3 localVelocity =
            playerRb.transform.InverseTransformDirection(velocity);

        float targetLeanZ = -localVelocity.x * maxLean;
        float targetLeanX = localVelocity.z * 2f;

        currentLeanZ = Mathf.Lerp(
            currentLeanZ,
            targetLeanZ,
            springSpeed * Time.deltaTime);

        currentLeanX = Mathf.Lerp(
            currentLeanX,
            targetLeanX,
            springSpeed * Time.deltaTime);

        transform.localRotation =
            startRot *
            Quaternion.Euler(
                currentLeanX,
                0,
                currentLeanZ);

        float bounce =
            Mathf.Sin(Time.time * bounceSpeed)
            * velocity.magnitude
            * bounceAmount;

        transform.localPosition =
            startPos + Vector3.up * bounce;
    }
}