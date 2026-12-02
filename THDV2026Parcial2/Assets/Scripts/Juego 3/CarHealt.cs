using System.Collections;
using UnityEngine;

public class CarHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damageCooldown = 0.5f;

    [Header("Humo")]
    [SerializeField] private ParticleSystem smokeSystem;
    [SerializeField] private float maxSmokeEmission = 40f;

    [Header("Sonido")]
    [SerializeField] private AudioSource crashAudio;
    [SerializeField] private AudioClip crashSound;

    [Header("Camera Shake")]
    [SerializeField] private Transform raceCamera;
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeIntensity = 0.12f;

    private Vector3 originalCameraPosition;
    private Coroutine shakeCoroutine;

    private float currentHealth;
    private float nextDamageTime;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateSmoke();
        if (raceCamera != null)
            originalCameraPosition = raceCamera.localPosition;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        if (Time.time < nextDamageTime)
            return;

        nextDamageTime = Time.time + damageCooldown;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        if (crashAudio != null && crashSound != null)
        {
            crashAudio.PlayOneShot(crashSound);
            if (raceCamera != null)
            {
                if (shakeCoroutine != null)
                    StopCoroutine(shakeCoroutine);

                shakeCoroutine = StartCoroutine(CameraShake());
            }
        }

        UpdateSmoke();

        Debug.Log("Vida restante: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void UpdateSmoke()
    {
        if (smokeSystem == null)
            return;

        float damagePercentage = 1f - (currentHealth / maxHealth);

        var emission = smokeSystem.emission;

        emission.rateOverTime = damagePercentage * maxSmokeEmission;
    }

    private void Die()
    {
        isDead = true;

        Debug.Log("GAME OVER");
    }
    private IEnumerator CameraShake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float intensity = Mathf.Lerp(
                shakeIntensity,
                0f,
                elapsed / shakeDuration
            );

            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;

            raceCamera.localPosition =
                originalCameraPosition +
                new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;

            yield return null;
        }

        raceCamera.localPosition = originalCameraPosition;
        shakeCoroutine = null;
    }
    private void OnDisable()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = null;

        if (raceCamera != null)
            raceCamera.localPosition = originalCameraPosition;
    }
}
