using UnityEngine;

// Controla el carro del prototipo Driving Simulator.
// El carro avanza y retrocede con las teclas W/S o flecha arriba/abajo,
// y gira a la izquierda y derecha con las teclas A/D o flechas laterales.
public class PlayerController : MonoBehaviour
{
    // Velocidad de avance del carro, en unidades por segundo.
    public float speed = 20f;

    // Velocidad de giro del carro, en grados por segundo.
    public float turnSpeed = 45f;

    // Entrada horizontal (-1 a 1): A/D o flecha izquierda/derecha.
    private float horizontalInput;

    // Entrada vertical (-1 a 1): W/S o flecha arriba/abajo.
    private float forwardInput;

    // Update se ejecuta una vez por cada fotograma del juego.
    void Update()
    {
        // Leemos la entrada del jugador en este fotograma.
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        // Movemos el carro hacia adelante o hacia atrás.
        // Time.deltaTime hace que el movimiento sea igual de rápido
        // sin importar cuántos fotogramas por segundo tenga el juego.
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);

        // Giramos el carro a la izquierda o a la derecha.
        // Vector3.up es el eje vertical, por eso el giro es sobre ese eje.
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime);
    }
}
