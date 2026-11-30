using UnityEngine;

// Circular track: converts a distance along the lap and a sideways offset into a world position.
// Keep this object at the origin.
public class RunnerTrack : MonoBehaviour
{
    public float radius = 220f;
    public int laneCount = 3;
    public float laneWidth = 4.4f;
    public int checkpointCount = 8;
    public float roadHeight = 0.045f;

    public float LapLength
    {
        get { return 2f * Mathf.PI * radius; }
    }

    Vector3 Forward(float distance)
    {
        float angle = distance / radius;
        return new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
    }

    Vector3 Right(float distance)
    {
        float angle = distance / radius;
        return new Vector3(Mathf.Cos(angle), 0f, -Mathf.Sin(angle));
    }

    public Vector3 PointAt(float distance, float lateral, float height)
    {
        float angle = distance / radius;
        Vector3 onCircle = new Vector3(-Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
        return transform.position + onCircle + Right(distance) * lateral + Vector3.up * (roadHeight + height);
    }

    public Quaternion RotationAt(float distance)
    {
        return Quaternion.LookRotation(Forward(distance), Vector3.up);
    }

    public float LaneOffset(int lane)
    {
        return (lane - (laneCount - 1) * 0.5f) * laneWidth;
    }

    public float CheckpointDistance(int index)
    {
        return LapLength * index / checkpointCount;
    }
}
