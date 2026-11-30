
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaceUI : MonoBehaviour
{
    [Header("Referencias del auto")]
    [SerializeField] private Rigidbody carRigidbody;
    [SerializeField] private CarHealth carHealth;

    [Header("Velocimetro")]
    [SerializeField] private RectTransform needle;
    [SerializeField] private float maxDisplaySpeed = 180f;
    [SerializeField] private float minAngle = 135f;
    [SerializeField] private float maxAngle = -135f;

    [Header("Estado del auto")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image healthFill;

    [Header("Colores de vida")]
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color damagedColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    [Header("Carrera")]
    [SerializeField] private RaceManager raceManager;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Slider progressSlider;

    private void Update()
    {
        UpdateSpeedometer();
        UpdateHealth();
        UpdateRace();
    }

    private void UpdateSpeedometer()
    {
        Vector3 velocity = carRigidbody.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude * 3.6f;

        float percentage = Mathf.Clamp01(
            speed / maxDisplaySpeed
        );

        float angle = Mathf.Lerp(
            minAngle,
            maxAngle,
            percentage
        );

        needle.localRotation = Quaternion.Euler(
            0f, 0f, angle
        );
    }

    private void UpdateHealth()
    {
        float percentage = Mathf.Clamp01(
            carHealth.CurrentHealth / carHealth.MaxHealth
        );

        healthSlider.value = percentage * 100f;

        if (healthText != null)
        {
            healthText.text =
                Mathf.RoundToInt(percentage * 100f) + "%";
        }

        if (healthFill != null)
        {
            if (percentage > 0.5f)
                healthFill.color = healthyColor;
            else if (percentage > 0.25f)
                healthFill.color = damagedColor;
            else
                healthFill.color = criticalColor;
        }
    }

    private void UpdateRace()
    {
        int seconds = Mathf.CeilToInt(
            raceManager.RemainingTime
        );

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text =
            $"{minutes:00}:{remainingSeconds:00}";

        progressSlider.value = raceManager.Progress;
    }
}
