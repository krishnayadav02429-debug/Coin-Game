using UnityEngine;

/// <summary>
/// Controls horizontal movement of the player paddle within screen bounds.
/// Supports keyboard (A/D or Arrow keys) and mouse/touch drag.
/// </summary>
public class PaddleController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float screenPadding = 0.2f;

    private float minX;
    private float maxX;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        UpdateBounds();
    }

    private void UpdateBounds()
    {
        if (mainCamera == null) return;

        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float halfPaddleWidth = sr != null ? sr.bounds.extents.x : 1.4f;

        minX = -halfWidth + halfPaddleWidth + screenPadding;
        maxX = halfWidth - halfPaddleWidth - screenPadding;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        float input = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;

        if (Mathf.Abs(input) > 0.01f)
        {
            pos.x += input * moveSpeed * Time.deltaTime;
        }
        else if (Input.GetMouseButton(0) && mainCamera != null)
        {
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            // Ignore clicks near the top-left pause button
            if (worldPos.y < mainCamera.orthographicSize - 1.2f)
            {
                pos.x = Mathf.MoveTowards(pos.x, worldPos.x, moveSpeed * 1.5f * Time.deltaTime);
            }
        }

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    public void ResetPosition()
    {
        Vector3 pos = transform.position;
        pos.x = 0f;
        transform.position = pos;
    }
}
