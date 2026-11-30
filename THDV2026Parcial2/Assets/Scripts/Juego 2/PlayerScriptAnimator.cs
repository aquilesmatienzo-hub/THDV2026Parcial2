
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerScriptAnimator : MonoBehaviour
{
    [SerializeField] private PlayerMovementParcial2 playerMovement;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 lastDirection = Vector2.down;
    private string currentAnimation = "";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (playerMovement == null)
            playerMovement = GetComponentInParent<PlayerMovementParcial2>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Vector2 direction = Vector2.zero;

        if (playerMovement != null && playerMovement.enabled)
            direction = playerMovement.MoveInput;

        bool moving = direction.sqrMagnitude > 0f;

        if (moving)
            lastDirection = direction;

        Vector2 facing = moving ? direction : lastDirection;

        string animationName;

        if (Mathf.Abs(facing.x) > Mathf.Abs(facing.y))
        {
            animationName = moving ? "Walk_Right" : "Idle_Right";
            spriteRenderer.flipX = facing.x < 0f;
        }
        else if (facing.y > 0f)
        {
            animationName = moving ? "Walk_Up" : "Idle_Up";
            spriteRenderer.flipX = false;
        }
        else
        {
            animationName = moving ? "Walk_Down" : "Idle_Down";
            spriteRenderer.flipX = false;
        }

        if (currentAnimation != animationName)
        {
            animator.Play(animationName);
            currentAnimation = animationName;
        }
    }
}
