using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    public int score = 0;
    public int life = 3;
    public bool gameOver = false;

    public TMP_Text scoreText;
    public TMP_Text lifeText;
    public GameObject gameOverText;

    public AudioSource audioSource;
    public AudioClip bgm;
    public AudioClip gameOverSound;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        UpdateUI();

        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (audioSource != null && bgm != null)
        {
            audioSource.clip = bgm;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    public void AddScore()
    {
        if (gameOver) return;

        score++;
        UpdateUI();
        Debug.Log("점수: " + score);
    }

    public void TakeDamage()
    {
        if (gameOver) return;

        life--;
        UpdateUI();
        Debug.Log("목숨: " + life);

        if (life <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (lifeText != null)
            lifeText.text = "Life: " + life;
    }

    void GameOver()
    {
        gameOver = true;

        if (audioSource != null)
        {
            audioSource.Stop();

            if (gameOverSound != null)
            {
                audioSource.loop = false;
                audioSource.PlayOneShot(gameOverSound);
            }
        }

        if (gameOverText != null)
            gameOverText.SetActive(true);

        Debug.Log("게임오버");

        Time.timeScale = 0f;
    }
}