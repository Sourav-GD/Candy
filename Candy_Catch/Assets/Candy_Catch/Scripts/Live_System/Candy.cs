using UnityEngine;

public class Candy : MonoBehaviour
{
    public float fallSpeed = 5f;
    public float destroyY = -6f; // screen bottom

    void Update()
    {
        // Make candy fall
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // If missed
        if (transform.position.y < destroyY)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.LoseLife();
            }

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(1);
            }

            Destroy(gameObject);
        }
    }
}