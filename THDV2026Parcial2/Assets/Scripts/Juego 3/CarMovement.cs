
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CarMovement : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float forwardSpeed = 15f;
    [SerializeField] private float reverseSpeed = 6f;
    [SerializeField] private float rotationSpeed = 120f;

    [Header("Aceleracion y frenado")]
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float braking = 25f;
    [SerializeField] private float deceleration = 2f;

    [Header("Colisiones")]
    [SerializeField] private float impactSpeedRetention = 0.15f;

    [Header("Derrape")]
    [SerializeField] private float driftRotationMultiplier = 1.5f;
    [SerializeField] private float normalGrip = 12f;
    [SerializeField] private float driftGrip = 2f;

    [Header("Sonido del motor")]
    [SerializeField] private AudioSource engineAudio;
    [SerializeField] private float minPitch = 0.75f;
    [SerializeField] private float maxPitch = 1.7f;
    [SerializeField] private float pitchSmoothness = 5f;

    private Rigidbody rb;

    private float throttleInput;
    private float steeringInput;
    private float currentSpeed;

    private bool isDrifting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        UpdateEngineSound();

        throttleInput = 0f;
        steeringInput = 0f;
        isDrifting = false;

        if (Time.timeScale == 0f)
            return;

        if (Keyboard.current != null)
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard.zKey.isPressed)
                throttleInput += 1f;

            if (keyboard.xKey.isPressed)
                throttleInput -= 1f;

            if (keyboard.aKey.isPressed ||
                keyboard.leftArrowKey.isPressed)
                steeringInput -= 1f;

            if (keyboard.dKey.isPressed ||
                keyboard.rightArrowKey.isPressed)
                steeringInput += 1f;

            isDrifting = keyboard.leftShiftKey.isPressed ||
                         keyboard.rightShiftKey.isPressed;
        }

        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.isPressed)
                throttleInput = 1f;

            if (Mouse.current.rightButton.isPressed)
                throttleInput = -1f;
        }

        if (Gamepad.current != null)
        {
            Gamepad gamepad = Gamepad.current;

            float triggers =
                gamepad.rightTrigger.ReadValue() -
                gamepad.leftTrigger.ReadValue();

            if (Mathf.Abs(triggers) > 0.05f)
                throttleInput = triggers;

            float stick = gamepad.leftStick.x.ReadValue();
            float dpad = gamepad.dpad.x.ReadValue();

            if (Mathf.Abs(stick) > 0.2f)
                steeringInput = stick;

            if (Mathf.Abs(dpad) > 0.2f)
                steeringInput = dpad;

            isDrifting = isDrifting ||
                         gamepad.leftShoulder.isPressed;
        }
    }

    private void FixedUpdate()
    {
        float targetSpeed = throttleInput >= 0f
            ? throttleInput * forwardSpeed
            : throttleInput * reverseSpeed;

        float speedChange;

        if (Mathf.Abs(throttleInput) < 0.05f)
        {
            speedChange = deceleration;
        }
        else if (currentSpeed * throttleInput < 0f)
        {
            speedChange = braking;
        }
        else
        {
            speedChange = acceleration;
        }

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            speedChange * Time.fixedDeltaTime
        );

        float turnSpeed = rotationSpeed;

        if (isDrifting)
            turnSpeed *= driftRotationMultiplier;

        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float rotation =
                steeringInput *
                turnSpeed *
                Mathf.Sign(currentSpeed) *
                Time.fixedDeltaTime;

            rb.MoveRotation(
                rb.rotation *
                Quaternion.Euler(0f, rotation, 0f)
            );
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        float lateralSpeed =
            Vector3.Dot(rb.linearVelocity, right);

        float grip = isDrifting ? driftGrip : normalGrip;

        lateralSpeed = Mathf.MoveTowards(
            lateralSpeed,
            0f,
            grip * Time.fixedDeltaTime
        );

        Vector3 velocity =
            forward * currentSpeed +
            right * lateralSpeed;

        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.y) < 0.5f)
            {
                currentSpeed *= impactSpeedRetention;
                break;
            }
        }
    }

    private void UpdateEngineSound()
    {
        if (engineAudio == null) return;

        if (Time.timeScale == 0f)
        {
            if (engineAudio.isPlaying)
                engineAudio.Pause();

            return;
        }

        if (!engineAudio.isPlaying)
            engineAudio.UnPause();

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speedPercentage = Mathf.Clamp01(
            velocity.magnitude / forwardSpeed
        );

        float targetPitch = Mathf.Lerp(
            minPitch,
            maxPitch,
            speedPercentage
        );

        engineAudio.pitch = Mathf.Lerp(
            engineAudio.pitch,
            targetPitch,
            Time.deltaTime * pitchSmoothness
        );
    }
}
