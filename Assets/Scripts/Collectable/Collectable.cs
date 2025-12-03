using UnityEngine;

public class Collectable : MonoBehaviour
{
    [Header("Score Settings")]
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private bool isSelfDestroying = true;

    private bool isCollected = false;

    void OnTriggerEnter(Collider other)
    {
        if (!isCollected && other.CompareTag("Ball"))
        {
            Collect();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if ((!isCollected || !isSelfDestroying) && collision.gameObject.CompareTag("Ball"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        isCollected = true;
        if (GameInfoManager.Instance != null)
        {
            GameInfoManager.Instance.AddScore(scoreValue);
        }
        else
        {
            Debug.LogError("GameInfoManager.Instance is null!");
        }
        if (isSelfDestroying)
            Destroy(gameObject);
    }

    public void SetScoreValue(int value)
    {
        scoreValue = value;
    }

    public int GetScoreValue()
    {
        return scoreValue;
    }
}