
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;

    [Header("Compatibilidad con Naipe Runico")]
    [SerializeField] private BarUIManager barUIManager;

    [Header("Seleccion inicial")]
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject volumeSlider;
    [SerializeField] private GameObject optionsButton;

    [Header("Escena principal")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPaused && barUIManager != null && barUIManager.IsBusy)
            return;
        if (LevelManager.Instance != null &&
    LevelManager.Instance.LevelFinished)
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
            else
                ResumeGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);

        SelectElement(resumeButton);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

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
