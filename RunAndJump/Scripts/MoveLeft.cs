using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 15f;

    private PlayerController playerControllerScript;
    private float leftBound = -15f;

    void Start()
    {
        if (CompareTag("Background"))
        {
            speed = 30f;
        }

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            playerControllerScript = player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (playerControllerScript != null && playerControllerScript.gameOver)
        {
            return;
        }

        transform.Translate(Vector3.left * Time.deltaTime * speed);

        if (transform.position.x < leftBound && CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
