
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementParcial2 : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private PlayerStatsSO stats;

    private Rigidbody rb;
    private Vector2 moveInput;

    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        moveInput = Vector2.zero;

        if (Time.timeScale == 0f)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed) input.x += 1f;
        }

        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            Vector2 dpad = Gamepad.current.dpad.ReadValue();

            if (stick.magnitude > 0.2f)
                input = stick;

            if (dpad.sqrMagnitude > 0f)
                input = dpad;
        }

        moveInput = input.normalized;
    }

    private void OnDisable()
    {
        moveInput = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (stats == null)
            return;

        Vector3 direction = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        Vector3 targetPosition =
            rb.position +
            direction * stats.moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);
    }
}
