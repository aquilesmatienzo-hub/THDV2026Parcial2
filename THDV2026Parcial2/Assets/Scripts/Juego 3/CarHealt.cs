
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
}
