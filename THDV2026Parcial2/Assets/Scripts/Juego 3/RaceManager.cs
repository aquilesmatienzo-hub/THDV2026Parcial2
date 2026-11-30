
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private Transform player;
    [SerializeField] private CarHealth carHealth;

    [Header("Carrera")]
    [SerializeField] private Transform[] racePoints;
    [SerializeField] private float timeLimit = 120f;

    private int nextPoint = 1;
    private float remainingTime;
    private float totalDistance;
    private float completedDistance;
    private bool raceFinished;

    public float RemainingTime => remainingTime;
    public float Progress { get; private set; }
    public bool RaceFinished => raceFinished;

    private void Start()
    {
        remainingTime = timeLimit;

        for (int i = 1; i < racePoints.Length; i++)
        {
            totalDistance += Vector3.Distance(
                racePoints[i - 1].position,
                racePoints[i].position
            );
        }
    }

    private void Update()
    {
        if (raceFinished) return;

        remainingTime = Mathf.Max(
            0f, remainingTime - Time.deltaTime
        );

        UpdateProgress();

        if (remainingTime <= 0f || carHealth.IsDead)
        {
            FinishRace(false);
        }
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
        if (raceFinished || pointIndex != nextPoint) return;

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
        raceFinished = true;

        Debug.Log(victory ? "VICTORY" : "GAME OVER");

        Time.timeScale = 0f;
    }
}
