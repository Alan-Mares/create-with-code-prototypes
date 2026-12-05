using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    // Este script va en la comida y en los animales.
    // Para que funcione, los colliders de la comida y de los animales
    // deben tener activada la casilla "Is Trigger".
    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        Destroy(other.gameObject);
    }
}
