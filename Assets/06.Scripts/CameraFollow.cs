using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float offsetY = 2f;

    private float targetY;

    void Start()
    {
        targetY = transform.position.y;
    }

    void LateUpdate()
    {
        if (player == null) return;

        float playerY = player.position.y + offsetY;

        if (playerY > transform.position.y + 2f ||
            playerY < transform.position.y - 2f)
        {
            targetY = playerY;
        }

        float direction = targetY - transform.position.y;

        if (direction > 0.05f || direction < -0.05f)
        {
            float movement = speed * Time.deltaTime;

            if (direction > 0)
                transform.position += Vector3.up * movement;
            else
                transform.position += Vector3.down * movement;
        }

        if (transform.position.y < -0.2f)
        {
            transform.position = new Vector3(transform.position.x, -0.2f, transform.position.z);
        }

        if (transform.position.y > 19.36f)
        {
            transform.position = new Vector3(transform.position.x, 19.36f, transform.position.z);
        }

    }
}
