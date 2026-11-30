
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MainMenu : MonoBehaviour
{
    [Header("Escena del juego")]
    [SerializeField] private string gameScene = "TemplePlatform";

    [Header("Paneles")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Seleccion inicial")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject optionsButton;
    [SerializeField] private GameObject volumeSlider;
    [SerializeField] private GameObject controlsButton;
    [SerializeField] private GameObject controlsBackButton;

    private void Start()
    {
        Time.timeScale = 1f;

        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        SelectElement(playButton);
    }

    private void Update()
    {
        bool backPressed =
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;

        if (Gamepad.current != null &&
            Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            backPressed = true;
        }

        if (!backPressed)
            return;

        if (optionsPanel.activeSelf)
            CloseOptions();
        else if (controlsPanel != null &&
                 controlsPanel.activeSelf)
            CloseControls();
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameScene);
    }

    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);

        SelectElement(volumeSlider);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);

        SelectElement(optionsButton);
    }

    public void OpenControls()
    {
        if (controlsPanel == null)
            return;

        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);

        SelectElement(controlsBackButton);
    }

    public void CloseControls()
    {
        if (controlsPanel == null)
            return;

        controlsPanel.SetActive(false);
        mainPanel.SetActive(true);

        SelectElement(controlsButton);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    private void SelectElement(GameObject element)
    {
        if (EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}
