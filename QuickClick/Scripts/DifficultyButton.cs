using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    [Header("Difficulty")]
    public int difficulty = 1;

    [Header("References")]
    public GameManager gameManager;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();

        if (gameManager == null)
        {
            GameObject managerObject = GameObject.Find("Game Manager");

            if (managerObject != null)
            {
                gameManager = managerObject.GetComponent<GameManager>();
            }
        }

        if (gameManager == null)
        {
            Debug.LogWarning("DifficultyButton: no se encontró el GameManager en el objeto 'Game Manager'.");
        }

        // La llamada a OnClick se conecta desde el Inspector:
        // Button -> On Click (+) -> DifficultyButton.OnClick.
        // No se añade un listener por código para evitar que
        // StartGame se llame dos veces si también está en el Inspector.
        if (button == null)
        {
            Debug.LogWarning("DifficultyButton: este GameObject no tiene un componente Button.");
        }
    }

    public void OnClick()
    {
        if (gameManager == null)
        {
            Debug.LogWarning("DifficultyButton: GameManager no asignado, no se puede iniciar el juego.");
            return;
        }

        if (difficulty < 1)
        {
            difficulty = 1;
        }

        gameManager.StartGame(difficulty);
    }
}
