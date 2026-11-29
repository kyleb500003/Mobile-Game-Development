using UnityEngine;

public class RoadScroller : MonoBehaviour
{
    public float scrollSpeed = 10f;
    public float resetPositionY = -12f;
    public float spawnPositionY = 12f;

    void Update()
    {
        if (!UIManager.isGameActive) return;

        float currentSpeed = scrollSpeed * ScoreManager.gameSpeedMultiplier;
        transform.position += Vector3.down * currentSpeed * Time.deltaTime;
        
        if (transform.position.y <= resetPositionY)
        {
            transform.position = new Vector3(transform.position.x, spawnPositionY, transform.position.z);
        }
    }
}
