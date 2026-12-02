
using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using TMPro;

public class RaceManager : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private Transform player;
    [SerializeField] private CarHealth carHealth;
    [SerializeField] private CarMovement carMovement;
    [SerializeField] private AudioSource engineAudio;

    [Header("Carrera")]
    [SerializeField] private Transform[] racePoints;
    [SerializeField] private float timeLimit = 120f;

    [Header("Sonidos")]
    [SerializeField] private AudioSource raceAudio;
    [SerializeField] private AudioClip startSound;
    [SerializeField] private AudioClip finishSound;
    [SerializeField] private AudioClip countdownSound;
    [SerializeField] private bool useCountdown = true;
    [SerializeField] private float startAdvance = 0.3f;

    [Header("Paneles de finalizacion")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Seleccion inicial")]
    [SerializeField] private GameObject victoryButton;
    [SerializeField] private GameObject gameOverButton;

    [Header("Cuenta regresiva inicial")]
    [SerializeField] private TMP_Text startCountdown;
    [SerializeField] private float goDisplayTime = 0.7f;

    private int nextPoint = 1;
    private float remainingTime;
    private float totalDistance;
    private float completedDistance;

    private bool raceStarted;
    private bool raceFinished;
    private bool countdownPlayed;
    private bool audioPaused;

    public float RemainingTime => remainingTime;
    public float Progress { get; private set; }
    public bool RaceFinished => raceFinished;
    public bool RaceStarted => raceStarted;

    private void Start()
    {
        remainingTime = timeLimit;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        for (int i = 1; i < racePoints.Length; i++)
        {
            totalDistance += Vector3.Distance(
                racePoints[i - 1].position,
                racePoints[i].position
            );
        }

        StartCoroutine(StartRace());
    }


    private IEnumerator StartRace()
    {
        carMovement.enabled = false;

        if (engineAudio != null)
            engineAudio.Stop();

        PlayRaceSound(startSound);

        float countdownDuration = 3f;

        if (startSound != null && raceAudio != null)
        {
            countdownDuration = Mathf.Max(
                0.1f,
                startSound.length - startAdvance
            );
        }

        if (startCountdown != null)
            startCountdown.gameObject.SetActive(true);

        for (int i = 3; i >= 1; i--)
        {
            if (startCountdown != null)
                startCountdown.text = i.ToString();

            yield return new WaitForSeconds(
                countdownDuration / 3f
            );
        }

        if (startCountdown != null)
        {
            startCountdown.text = "¡YA!";
        }

        raceStarted = true;

        carMovement.enabled = true;

        if (engineAudio != null)
            engineAudio.Play();

        yield return new WaitForSeconds(goDisplayTime);

        if (startCountdown != null)
            startCountdown.gameObject.SetActive(false);
    }


    private void Update()
    {
        if (raceFinished) return;

        UpdateAudioPause();

        if (!raceStarted || Time.timeScale == 0f)
            return;

        remainingTime = Mathf.Max(
            0f, remainingTime - Time.deltaTime
        );

        UpdateProgress();

        if (remainingTime <= 0f || carHealth.IsDead)
        {
            FinishRace(false);
            return;
        }

        UpdateCountdown();
    }

    private void UpdateProgress()
    {
        if (nextPoint >= racePoints.Length) return;

        Vector3 start = racePoints[nextPoint - 1].position;
        Vector3 end = racePoints[nextPoint].position;

        Vector3 segment = end - start;

        float segmentProgress = Mathf.Clamp01(
            Vector3.Dot(player.position - start, segment)
            / segment.sqrMagnitude
        );

        float currentDistance = completedDistance
            + segment.magnitude * segmentProgress;

        Progress = Mathf.Clamp01(
            currentDistance / totalDistance
        );
    }

    public void ReachPoint(int pointIndex)
    {
        if (!raceStarted || raceFinished ||
            pointIndex != nextPoint)
            return;

        completedDistance += Vector3.Distance(
            racePoints[nextPoint - 1].position,
            racePoints[nextPoint].position
        );

        nextPoint++;

        if (nextPoint >= racePoints.Length)
        {
            Progress = 1f;
            FinishRace(true);
        }
    }

    private void FinishRace(bool victory)
    {
        if (raceFinished)
            return;

        raceFinished = true;

        carMovement.enabled = false;

        if (engineAudio != null)
            engineAudio.Stop();

        if (raceAudio != null)
            raceAudio.Stop();

        if (victory)
        {
            PlayRaceSound(finishSound);

            if (victoryPanel != null)
                victoryPanel.SetActive(true);

            SelectElement(victoryButton);
        }
        else
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            SelectElement(gameOverButton);
        }

        Debug.Log(victory ? "VICTORY" : "GAME OVER");

        Time.timeScale = 0f;
    }

    private void PlayRaceSound(AudioClip sound)
    {
        if (raceAudio == null || sound == null)
            return;

        raceAudio.PlayOneShot(sound);
    }

    private void UpdateCountdown()
    {
        if (!useCountdown || countdownPlayed)
            return;

        if (countdownSound == null || raceAudio == null)
            return;

        if (remainingTime <= countdownSound.length)
        {
            countdownPlayed = true;

            PlayRaceSound(countdownSound);
        }
    }

    private void UpdateAudioPause()
    {
        if (raceAudio == null) return;

        if (Time.timeScale == 0f && !audioPaused)
        {
            raceAudio.Pause();
            audioPaused = true;
        }
        else if (Time.timeScale > 0f && audioPaused)
        {
            raceAudio.UnPause();
            audioPaused = false;
        }
    }

    private void SelectElement(GameObject element)
    {
        if (EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}
