using UnityEngine;

public class PlayerInputRouter : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement movement;
    public BodyLook bodyLook;
    public Player1Look playerLook;

    void Update()
    {
        // ===== Player 2 =====
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        movement.SetMoveInput(new Vector2(h, v));

        if (Input.GetKeyDown(KeyCode.Space))
            movement.Jump();

        bodyLook.SetYawInput(Input.GetAxisRaw("Mouse X"));

        // ===== Player 1 =====
        playerLook.SetPitchInput(Input.GetAxisRaw("Mouse Y"));
    }
}