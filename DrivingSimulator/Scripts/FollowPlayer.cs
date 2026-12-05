using UnityEngine;

// Hace que la cámara siga al carro durante todo el juego.
// Se asigna el carro en el Inspector arrastrándolo al campo Player.
public class FollowPlayer : MonoBehaviour
{
    // El carro que la cámara debe seguir.
    public GameObject player;

    // Distancia a la que la cámara se mantiene del carro:
    // 0 a los lados, 5 unidades arriba y 7 unidades detrás.
    private Vector3 offset = new Vector3(0, 5, -7);

    // LateUpdate se ejecuta después de Update, en cada fotograma.
    // Por eso la cámara se mueve después de que el carro ya se movió,
    // y no se ve ningún retraso ni temblor en la imagen.
    void LateUpdate()
    {
        // Si no hay jugador asignado, no hacemos nada para evitar errores.
        if (player == null)
        {
            return;
        }

        // Colocamos la cámara en la posición del carro más el offset.
        transform.position = player.transform.position + offset;
    }
}
