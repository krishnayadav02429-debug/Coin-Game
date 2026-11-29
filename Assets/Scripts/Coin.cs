using UnityEngine;

/// <summary>
/// Handles falling coin/ball movement, catching by CollectorBox, and missing off-screen.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 4.5f;
    [SerializeField] private float missY = -5.6f;

    private bool resolved;

    public void SetFallSpeed(float speed)
    {
        fallSpeed = speed;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || resolved) return;

        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);

        if (transform.position.y < missY)
        {
            resolved = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (resolved) return;

        if (other.CompareTag("Player") || other.GetComponent<CollectorBox>() != null)
        {
            resolved = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }
            Destroy(gameObject);
        }
    }
}
