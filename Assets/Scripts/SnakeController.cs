using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SnakeController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public Vector2 moveDirection = Vector2.right;

    [Header("Body")]
    public GameObject bodyPrefab;
    public List<Transform> bodySegments = new List<Transform>();

    [Header("Food and Bounds")]
    public Transform food;
    public float minX = -7.5f;
    public float maxX = 7.5f;
    public float minY = -3.5f;
    public float maxY = 3.5f;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverText;

    [Header("Speed Ramp")]
    public bool useSpeedRamp = true;
    public float speedIncreaseAmount = 1f;

    [Header("Self Collision")]
    public float collisionDistance = 0.15f;

    private int score = 0;
    private int foodEaten = 0;
    private bool isGameOver = false;

    void Start()
    {
        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(true);
            scoreText.text = "Score: 0";
        }

        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }

        if (scoreText == null)
            Debug.LogWarning("ScoreText is not assigned.");

        if (gameOverText == null)
            Debug.LogWarning("GameOverText is not assigned.");

        if (food == null)
            Debug.LogWarning("Food is not assigned.");

        if (bodyPrefab == null)
            Debug.LogWarning("Body Prefab is not assigned.");
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) && moveDirection != Vector2.down)
            moveDirection = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow) && moveDirection != Vector2.up)
            moveDirection = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) && moveDirection != Vector2.right)
            moveDirection = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow) && moveDirection != Vector2.left)
            moveDirection = Vector2.right;
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        MoveSnake();
        CheckSelfCollision();
    }

    void MoveSnake()
    {
        Vector3 oldHeadPosition = transform.position;

        transform.position += (Vector3)(moveDirection * moveSpeed * Time.fixedDeltaTime);

        Vector3 previousPosition = oldHeadPosition;

        for (int i = 0; i < bodySegments.Count; i++)
        {
            Vector3 currentPosition = bodySegments[i].position;
            bodySegments[i].position = previousPosition;
            previousPosition = currentPosition;
        }
    }

    void CheckSelfCollision()
    {
        // Ignore self-collision until snake is long enough
        if (bodySegments.Count < 3) return;

        // Skip first few segments so eating food doesn't instantly kill the snake
        for (int i = 2; i < bodySegments.Count; i++)
        {
            if (Vector2.Distance(transform.position, bodySegments[i].position) < collisionDistance)
            {
                GameOver();
                return;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Food"))
        {
            EatFood();
        }
        else if (other.CompareTag("Wall"))
        {
            GameOver();
        }
    }

    void EatFood()
    {
        score++;
        foodEaten++;

        UpdateScoreUI();
        AddBodySegment();
        RepositionFood();

        if (useSpeedRamp && foodEaten % 5 == 0)
        {
            moveSpeed += speedIncreaseAmount;
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void AddBodySegment()
    {
        if (bodyPrefab == null) return;

        Vector3 spawnPosition;

        if (bodySegments.Count == 0)
            spawnPosition = transform.position;
        else
            spawnPosition = bodySegments[bodySegments.Count - 1].position;

        GameObject newSegment = Instantiate(bodyPrefab, spawnPosition, Quaternion.identity);
        bodySegments.Add(newSegment.transform);
    }

    void RepositionFood()
    {
        if (food == null) return;

        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);

        food.position = new Vector3(Mathf.Round(x), Mathf.Round(y), 0f);
    }

    void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(false);
        }

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);

            TextMeshProUGUI tmp = gameOverText.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = "GAME OVER\nPress R to Restart";
            }
        }

        Debug.Log("GAME OVER");
    }
}