
using UnityEngine;
using UnityEngine.InputSystem;

public class FacingPivot : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private Transform facingPivot;

    [Header("Animaciones")]
    [SerializeField] private float movementThreshold = 0.1f;

    private string currentAnimation = "";

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;
        if (animator == null || playerRb == null)
            return;

        float direction = 0f;

        // Direccion con teclado.
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                direction = -1f;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                direction = 1f;
        }

        // Direccion con joystick.
        if (Gamepad.current != null)
        {
            float stickInput =
                Gamepad.current.leftStick.x.ReadValue();

            float dpadInput =
                Gamepad.current.dpad.x.ReadValue();

            if (Mathf.Abs(stickInput) > 0.2f)
                direction = Mathf.Sign(stickInput);

            if (Mathf.Abs(dpadInput) > 0.2f)
                direction = Mathf.Sign(dpadInput);
        }

        // Girar el personaje completo.
        if (facingPivot != null)
        {
            if (direction > 0f)
                facingPivot.localRotation =
                    Quaternion.Euler(0f, 0f, 0f);

            else if (direction < 0f)
                facingPivot.localRotation =
                    Quaternion.Euler(0f, 180f, 0f);
        }

        // Seleccionar animacion.
        float horizontalSpeed =
            Mathf.Abs(playerRb.linearVelocity.x);

        float verticalSpeed =
            playerRb.linearVelocity.y;

        string nextAnimation;

        if (verticalSpeed > 0.1f)
            nextAnimation = "Jump";
        else if (verticalSpeed < -0.1f)
            nextAnimation = "Fall";
        else if (horizontalSpeed > movementThreshold)
            nextAnimation = "Run";
        else
            nextAnimation = "Idle";

        if (nextAnimation != currentAnimation)
        {
            animator.CrossFade(nextAnimation, 0.08f);
            currentAnimation = nextAnimation;
        }
    }
}
