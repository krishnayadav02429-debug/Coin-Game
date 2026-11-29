using UnityEngine;

/// <summary>
/// Moves a spawned ball downward and notifies GameManager when caught or missed.
/// </summary>
public class FallingBall : MonoBehaviour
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

        if (other.CompareTag("Player") || other.GetComponent<PaddleController>() != null)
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
