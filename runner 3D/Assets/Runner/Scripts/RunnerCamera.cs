using UnityEngine;

// Follows the player from behind and slightly above.
public class RunnerCamera : MonoBehaviour
{
    public RunnerPlayer target;
    public float distanceBehind = 6.4f;
    public float height = 3.6f;
    public float lookAhead = 9f;

    void LateUpdate()
    {
        RunnerTrack track = target.track;
        float lateral = target.Lateral * 0.7f;
        Vector3 position = track.PointAt(target.Distance - distanceBehind, lateral, height);
        Vector3 lookAt = track.PointAt(target.Distance + lookAhead, lateral, 0.8f);
        transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position));
    }
}
