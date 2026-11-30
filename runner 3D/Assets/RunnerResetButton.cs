using UnityEngine;

/// <summary>Click this object with the mouse to set the score back to 0.</summary>
public class RunnerResetButton : MonoBehaviour
{
    void OnMouseDown()
    {
        if (RunnerGameManager.Instance != null) RunnerGameManager.Instance.ResetScore();
    }
}
