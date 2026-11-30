using UnityEngine;

// A coin worth 1 point. The 'spin' child rotates.
public class RunnerCoin : MonoBehaviour
{
    public Transform spin;
    public float spinSpeed = 220f;

    void Update()
    {
        spin.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    public void Collect()
    {
        gameObject.SetActive(false);
        RunnerGameManager.Instance.AddCoin();
    }
}
