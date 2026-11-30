
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public enum InteractionType
    {
        Shop,
        CardTable,
        Exit
    }

    [Header("Interaccion")]
    [SerializeField] private InteractionType interactionType;
    [SerializeField] private Transform player;
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private BarUIManager uiManager;

    private bool wasNearby;
    private bool interactionReady = true;

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            interactionReady = false;
            return;
        }

        if (player == null || uiManager == null)
            return;

        bool gamepadHeld = Gamepad.current != null &&
            Gamepad.current.buttonSouth.isPressed;

        bool keyboardHeld = Keyboard.current != null &&
            Keyboard.current.eKey.isPressed;

        if (uiManager.IsBusy)
        {
            interactionReady = false;
            return;
        }

        if (!gamepadHeld && !keyboardHeld)
            interactionReady = true;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        bool nearby = distance <= interactionDistance;

        if (nearby && !wasNearby)
            uiManager.SetNearbyAction(GetActionName());

        if (!nearby && wasNearby)
            uiManager.ClearNearbyAction();

        wasNearby = nearby;

        if (!nearby || !interactionReady)
            return;

        bool interactPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        if (Gamepad.current != null &&
            Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
            interactPressed = true;
        }

        if (interactPressed)
        {
            interactionReady = false;
            Interact();
        }
    }

    private string GetActionName()
    {
        switch (interactionType)
        {
            case InteractionType.Shop:
                return "Tienda";

            case InteractionType.CardTable:
                return "Jugar partida";

            case InteractionType.Exit:
                return "Salir";

            default:
                return "Interactuar";
        }
    }

    private void Interact()
    {
        switch (interactionType)
        {
            case InteractionType.Shop:
                uiManager.OpenShop();
                break;

            case InteractionType.CardTable:
                uiManager.OpenCardGame();
                break;

            case InteractionType.Exit:
                uiManager.OpenMainMenu();
                break;
        }
    }
}
