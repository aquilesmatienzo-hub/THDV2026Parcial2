
using UnityEngine;

public class BarrierDamage : MonoBehaviour
{
    [Header("Daño por impacto")]
    [SerializeField] private float damageMultiplier = 1.5f;
    [SerializeField] private float minimumImpactSpeed = 3f;
    [SerializeField] private float maxDamage = 35f;

    private void OnCollisionEnter(Collision collision)
    {
        CarHealth carHealth =
            collision.gameObject.GetComponentInParent<CarHealth>();

        if (carHealth == null)
            return;

        float impactSpeed = 0f;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.y) > 0.5f)
                continue;

            float speed = Mathf.Abs(Vector3.Dot(
                collision.relativeVelocity,
                contact.normal
            ));

            impactSpeed = Mathf.Max(impactSpeed, speed);
        }

        if (impactSpeed < minimumImpactSpeed)
            return;

        float damage = Mathf.Min(
            impactSpeed * damageMultiplier,
            maxDamage
        );

        carHealth.TakeDamage(damage);
    }
}
