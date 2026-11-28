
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

    [Header("Seleccion inicial")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject optionsButton;
    [SerializeField] private GameObject volumeSlider;

    private void Start()
    {
        Time.timeScale = 1f;

        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);

        SelectElement(playButton);
    }

    private void Update()
    {
        if (!optionsPanel.activeSelf)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseOptions();
        }

        if (Gamepad.current != null &&
            Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            CloseOptions();
        }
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
