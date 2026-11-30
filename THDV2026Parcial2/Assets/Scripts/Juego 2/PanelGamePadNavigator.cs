
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PanelGamepadNavigation : MonoBehaviour
{
    private void LateUpdate()
    {
        if (Gamepad.current == null ||
            EventSystem.current == null ||
            Time.timeScale == 0f)
            return;

        GameObject selected =
            EventSystem.current.currentSelectedGameObject;

        if (selected != null &&
            selected.activeInHierarchy &&
            selected.transform.IsChildOf(transform))
        {
            Selectable current = selected.GetComponent<Selectable>();

            if (current != null && current.IsInteractable())
                return;
        }

        Selectable[] elements =
            GetComponentsInChildren<Selectable>();

        foreach (Selectable element in elements)
        {
            if (element.IsInteractable() &&
                element.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(
                    element.gameObject
                );

                return;
            }
        }
    }
}
