
using UnityEngine;
using UnityEngine.UI;

public class GameOptions : MonoBehaviour
{
    [Header("Elementos de UI")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;

    private void Start()
    {
        float savedVolume =
            PlayerPrefs.GetFloat("MasterVolume", 1f);

        volumeSlider.SetValueWithoutNotify(savedVolume);

        fullscreenToggle.SetIsOnWithoutNotify(
            Screen.fullScreen
        );

        SetVolume(savedVolume);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;
    }
}
