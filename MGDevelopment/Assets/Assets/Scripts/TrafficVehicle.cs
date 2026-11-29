using UnityEngine;

public class TrafficVehicle : MonoBehaviour
{
    public float speed = 6f;
    public float despawnY = -12f;
    public float moveSpeed = 5f;

    void Update()
    {
        float currentSpeed = moveSpeed * ScoreManager.gameSpeedMultiplier;
        transform.position += Vector3.down * currentSpeed * Time.deltaTime;

        if (transform.position.y <= despawnY) {
            Destroy(gameObject);
        }
    }
}
