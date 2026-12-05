using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game State")]
    public bool isGameActive;
    public int score;
    public float timeRemaining = 60f;

    [Header("Spawning")]
    public List<GameObject> targetPrefabs;
    public float spawnRate = 1.0f;
    private float spawnInterval = 1.0f;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public GameObject titleScreen;

    private void Start()
    {
        isGameActive = false;
        score = 0;
        timeRemaining = 60f;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(false);
            restartButton.onClick.AddListener(RestartGame);
        }

        if (titleScreen != null)
        {
            titleScreen.SetActive(true);
        }

        UpdateScoreText();
        UpdateTimerText();
    }

    private void Update()
    {
        if (!isGameActive)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerText();
            GameOver();
            return;
        }

        UpdateTimerText();
    }

    public void StartGame(int difficulty)
    {
        if (difficulty < 1)
        {
            difficulty = 1;
        }

        isGameActive = true;
        score = 0;
        timeRemaining = 60f;

        // A mayor dificultad, menor intervalo entre objetivos.
        spawnInterval = spawnRate / difficulty;

        if (titleScreen != null)
        {
            titleScreen.SetActive(false);
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(false);
        }

        UpdateScoreText();
        UpdateTimerText();

        StartCoroutine(SpawnTarget());
    }

    public void UpdateScore(int scoreToAdd)
    {
        if (!isGameActive)
        {
            return;
        }

        score += scoreToAdd;
        UpdateScoreText();
    }

    public void GameOver()
    {
        // Si el juego ya terminó, no se vuelve a procesar.
        if (!isGameActive)
        {
            return;
        }

        isGameActive = false;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (!isGameActive)
            {
                yield break;
            }

            if (targetPrefabs == null || targetPrefabs.Count == 0)
            {
                yield break;
            }

            int index = Random.Range(0, targetPrefabs.Count);
            GameObject prefabToSpawn = targetPrefabs[index];

            if (prefabToSpawn == null)
            {
                continue;
            }

            float randomX = Random.Range(-4f, 4f);
            float randomY = Random.Range(-3f, 3f);
            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

            Instantiate(prefabToSpawn, spawnPosition, prefabToSpawn.transform.rotation);
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
        }
    }
}
