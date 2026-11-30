
using UnityEngine;

[CreateAssetMenu(
    fileName = "CarStats",
    menuName = "Racing/Car Stats"
)]
public class CarStatsSO : ScriptableObject
{
    [Header("Velocidades")]
    public float forwardSpeed = 15f;
    public float reverseSpeed = 6f;
    public float rotationSpeed = 120f;

    [Header("Aceleracion y frenado")]
    public float acceleration = 20f;
    public float braking = 25f;
    public float deceleration = 2f;

    [Header("Colisiones")]
    public float impactSpeedRetention = 0.15f;

    [Header("Derrape")]
    public float driftRotationMultiplier = 1.5f;
    public float normalGrip = 12f;
    public float driftGrip = 2f;
}
