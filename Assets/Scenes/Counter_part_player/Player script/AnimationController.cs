using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AnimationController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        if (rb == null)
            Debug.LogError("No Rigidbody found!");

        if (animator == null)
            Debug.LogError("No Animator found!");
    }

    private void Update()
    {
        if (rb == null || animator == null)
            return;

#if UNITY_6000_0_OR_NEWER
        Vector3 velocity = rb.linearVelocity;
#else
        Vector3 velocity = rb.velocity;
#endif

        velocity.y = 0f;

        animator.SetFloat("Speed", velocity.magnitude);
    }
}