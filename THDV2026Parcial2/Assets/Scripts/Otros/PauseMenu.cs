
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Compatibilidad con Naipe Runico")]
    [SerializeField] private BarUIManager barUIManager;

    [Header("Compatibilidad con Carreras")]
    [SerializeField] private RaceManager raceManager;

    [Header("Seleccion inicial")]
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject volumeSlider;
    [SerializeField] private GameObject optionsButton;
    [SerializeField] private GameObject controlsButton;
    [SerializeField] private GameObject controlsBackButton;

    [Header("Escena principal")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPaused && barUIManager != null &&
            barUIManager.IsBusy)
            return;

        if (LevelManager.Instance != null &&
            LevelManager.Instance.LevelFinished)
            return;

        if (raceManager != null &&
            raceManager.RaceFinished)
            return;

        bool pausePressed =
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;

        if (Gamepad.current != null &&
            Gamepad.current.startButton.wasPressedThisFrame)
        {
            pausePressed = true;
        }

        if (pausePressed)
        {
            if (optionsPanel.activeSelf)
                CloseOptions();
            else if (controlsPanel != null &&
                     controlsPanel.activeSelf)
                CloseControls();
            else if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        // Volver con Circulo o B.
        if (isPaused &&
            Gamepad.current != null &&
            Gamepad.current.buttonEast.wasPressedThisFrame &&
            !pausePressed)
        {
            if (optionsPanel.activeSelf)
                CloseOptions();
            else if (controlsPanel != null &&
                     controlsPanel.activeSelf)
                CloseControls();
            else
                ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (raceManager != null &&
            raceManager.RaceFinished)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        SelectElement(resumeButton);
    }

    public void ResumeGame()
    {
        if (raceManager != null &&
            raceManager.RaceFinished)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        SelectElement(null);
    }

    public void OpenOptions()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);

        SelectElement(volumeSlider);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);

        SelectElement(optionsButton);
    }

    public void OpenControls()
    {
        if (controlsPanel == null)
            return;

        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);

        SelectElement(controlsBackButton);
    }

    public void CloseControls()
    {
        if (controlsPanel == null)
            return;

        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);

        SelectElement(controlsButton);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private void SelectElement(GameObject element)
    {
        if (EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}
