using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float horizontalInput;
    public float speed = 15.0f;
    public float xRange = 10.0f;

    public GameObject projectilePrefab;

    void Update()
    {
        // Leer la entrada horizontal (flechas izquierda/derecha o A/D)
        horizontalInput = Input.GetAxis("Horizontal");

        // Mover al jugador a izquierda/derecha
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);

        // Mantener al jugador dentro de los límites en X
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }

        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        // Disparar comida con la tecla Espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
