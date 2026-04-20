using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private float playerSpeed;
    private float horizontalInput;
    private float verticalInput;

    private float horizontalScreenLimit = 9.5f;
    private float bottomScreenLimit = -3.5f;
    private float middleScreenLimit = 0f;

    public int lives = 3;
    public int score = 0;

    public GameObject bulletPrefab;
    public GameObject bigBulletPrefab;
    public GameObject explosionPrefab;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverText;
    public AudioSource backgroundAudio;

    public bool hasShield = false;
    public GameObject shieldVisual;

    public AudioSource powerAudioSource;
    public AudioClip powerUpSound;
    public AudioClip powerDownSound;

    public GameObject replayButton;

    void Start()
    {
        playerSpeed = 6f;

        UpdateLivesUI();
        UpdateScoreUI();

        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    void Update()
    {
        Movement();
        Shooting();

        // Restart game when dead
        if (lives <= 0 && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    void Movement()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * playerSpeed);

        // Wrap horizontally
        if (transform.position.x > horizontalScreenLimit)
        {
            transform.position = new Vector3(-horizontalScreenLimit, transform.position.y, 0);
        }
        else if (transform.position.x < -horizontalScreenLimit)
        {
            transform.position = new Vector3(horizontalScreenLimit, transform.position.y, 0);
        }

        // Clamp vertically (bottom half only)
        float clampedY = Mathf.Clamp(transform.position.y, bottomScreenLimit, middleScreenLimit);
        transform.position = new Vector3(transform.position.x, clampedY, 0);
    }

    void Shooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);

            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.player = this;
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            GameObject bigBullet = Instantiate(bigBulletPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);

            Bullet bulletScript = bigBullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.player = this;
            }
        }
    }

    public void TakeDamage()
    {
        // Shield absorbs one hit
        if (hasShield)
        {
            hasShield = false;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(false);
            }

            if (powerAudioSource != null && powerDownSound != null)
            {
                powerAudioSource.PlayOneShot(powerDownSound);
            }

            Debug.Log("Shield absorbed the hit");
            return;
        }

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        lives--;
        UpdateLivesUI();

        Debug.Log("Player hit! Lives left: " + lives);

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void GameOver()
    {
        Debug.Log("Game Over");

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
        }

        if (replayButton != null)
        {
            replayButton.SetActive(true);
        }

        if (backgroundAudio != null)
        {
            backgroundAudio.Stop();
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PowerUp"))
        {
            ActivateShield();
            Destroy(other.gameObject);
        }
    }

    public void ActivateShield()
    {
        hasShield = true;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }

        if (powerAudioSource != null && powerUpSound != null)
        {
            powerAudioSource.PlayOneShot(powerUpSound);
        }

        Debug.Log("Shield activated");
    }
}