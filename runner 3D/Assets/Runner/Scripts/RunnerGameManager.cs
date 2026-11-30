using UnityEngine;
using TMPro;

// Keeps the score, plays the coin sound and the checkpoint sparks.
[RequireComponent(typeof(AudioSource))]
public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager Instance;

    public TMP_Text scoreText;
    public Transform coinsRoot;
    public Transform sparksRoot;
    public AudioClip coinSound;

    int score;
    AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void AddCoin()
    {
        AddScore(1);
        audioSource.PlayOneShot(coinSound);
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "SCORE  " + score;
    }

    // linked to the Reset button
    public void ResetScore()
    {
        score = 0;
        scoreText.text = "SCORE  0";
    }

    // puts all coins back after each lap
    public void ResetCoins()
    {
        foreach (Transform coin in coinsRoot) coin.gameObject.SetActive(true);
    }

    // plays the sparks of a checkpoint gate (0 = start / finish)
    public void PlayCheckpointEffect(int index)
    {
        if (index >= sparksRoot.childCount) return;
        foreach (ParticleSystem sparks in sparksRoot.GetChild(index).GetComponentsInChildren<ParticleSystem>())
            sparks.Play();
    }
}
