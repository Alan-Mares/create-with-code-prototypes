using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Target Settings")]
    public int pointValue = 1;
    public float speed = 2f;

    [Header("Effects")]
    public ParticleSystem explosionParticle;

    private GameManager gameManager;

    private void Start()
    {
        GameObject managerObject = GameObject.Find("Game Manager");

        if (managerObject != null)
        {
            gameManager = managerObject.GetComponent<GameManager>();
        }

        if (gameManager == null)
        {
            Debug.LogWarning("Target: no se encontró el GameManager en el objeto 'Game Manager'.");
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * speed);

        if (transform.position.y > 6f)
        {
            // Si un objetivo "Good" sale por arriba sin que se haga clic,
            // no hay penalización: simplemente desaparece.
            // Los objetivos "Bad" tampoco penalizan al perderse; solo
            // penalizan si se hace clic en ellos (ver OnMouseDown).
            Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        if (gameManager == null || !gameManager.isGameActive)
        {
            return;
        }

        // Guarda la posición antes de destruir el objetivo, para la explosión.
        Vector3 targetPosition = transform.position;
        bool isBadTarget = CompareTag("Bad");

        Destroy(gameObject);

        if (explosionParticle != null)
        {
            Instantiate(explosionParticle, targetPosition, explosionParticle.transform.rotation);
        }

        if (isBadTarget)
        {
            gameManager.GameOver();
            return;
        }

        gameManager.UpdateScore(pointValue);
    }
}
