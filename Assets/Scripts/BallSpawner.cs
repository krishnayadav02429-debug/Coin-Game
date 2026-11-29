using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Periodically spawns falling balls across the top of the camera view.
/// </summary>
public class BallSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private float spawnInterval = 1.25f;
    [SerializeField] private float spawnY = 5.4f;
    [SerializeField] private float baseFallSpeed = 4.2f;
    [SerializeField] private float horizontalMargin = 0.8f;

    private float timer;
    private bool isSpawning = true;
    private readonly List<GameObject> activeBalls = new List<GameObject>();

    private void Update()
    {
        if (!isSpawning || Time.timeScale == 0f || ballPrefab == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        Camera cam = Camera.main;
        float halfWidth = cam != null ? cam.orthographicSize * cam.aspect : 8.5f;
        float x = Random.Range(-halfWidth + horizontalMargin, halfWidth - horizontalMargin);

        GameObject ball = Instantiate(ballPrefab, new Vector3(x, spawnY, 0f), Quaternion.identity);
        FallingBall falling = ball.GetComponent<FallingBall>();
        if (falling != null)
        {
            falling.SetFallSpeed(baseFallSpeed);
        }
        Coin coin = ball.GetComponent<Coin>();
        if (coin != null)
        {
            coin.SetFallSpeed(baseFallSpeed);
        }
        activeBalls.Add(ball);
    }

    public void SetSpawning(bool active)
    {
        isSpawning = active;
    }

    public void ClearAllBalls()
    {
        for (int i = activeBalls.Count - 1; i >= 0; i--)
        {
            if (activeBalls[i] != null)
            {
                Destroy(activeBalls[i]);
            }
        }
        activeBalls.Clear();
        timer = 0f;
    }
}
