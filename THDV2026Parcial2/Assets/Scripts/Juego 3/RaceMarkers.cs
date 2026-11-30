
using UnityEngine;

public class RaceMarker : MonoBehaviour
{
    [SerializeField] private RaceManager raceManager;
    [SerializeField] private int pointIndex;

    private void OnTriggerEnter(Collider other)
    {
        CarHealth car = other.GetComponentInParent<CarHealth>();

        if (car == null) return;

        raceManager.ReachPoint(pointIndex);
    }
}
