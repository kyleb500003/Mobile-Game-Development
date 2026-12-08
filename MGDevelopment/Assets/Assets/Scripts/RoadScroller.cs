using UnityEngine;

public class RoadScroller : MonoBehaviour
{
    public float scrollSpeed = 10f;
    public float resetPositionY = -12f;
    public float spawnPositionY = 12f;
    public float menuScrollSpeed = 2.5f;

    void Update()
    {
        if (UIManager.isPaused) return;

        /* old code
        float currentSpeed = scrollSpeed * ScoreManager.gameSpeedMultiplier;
        transform.position += Vector3.down * currentSpeed * Time.deltaTime;
        */

        float currentSpeed = 0;

        if (UIManager.isGameActive) {
            currentSpeed = scrollSpeed * ScoreManager.gameSpeedMultiplier;
        } else {
            currentSpeed = menuScrollSpeed;
        }

        transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);

        if (transform.position.y <= resetPositionY)
        {
            // transform.position = new Vector3(transform.position.x, spawnPositionY, transform.position.z); // old code

            Vector3 targetPos = transform.position;
            targetPos.y += (spawnPositionY - resetPositionY);
            transform.position = targetPos;
        }
    }
}
