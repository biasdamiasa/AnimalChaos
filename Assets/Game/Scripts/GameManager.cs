using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Timer timerScript;
    
    public int score = 0;
    public int highscore = 0;
    public TMP_Text scoreText;

    public int maxHealth = 10;
    public Image healthFill;
    public int damage;
    public bool healthIsZero = false;

    public Spawner spawner;

    private void Awake() 
    {
        instance = this;    
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("highscore"))
        {
            highscore = PlayerPrefs.GetInt("highscore");
        }
        UpdateScore();
    }

    void Update()
    {
        if (healthIsZero || timerScript.timeIsOver)
        {
            spawner.StopSpawning();
            
            if (score > highscore) 
            {
                highscore = score;
                PlayerPrefs.SetInt("highscore", highscore);
            }

            PlayerPrefs.SetInt("lastscore", score);
            PlayerPrefs.Save();

            SceneManager.LoadScene("GameOverScene");
        }
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScore();
    }

    public void UpdateHealth()
    {
        // tambah nilai damage
        damage++;

        // kurangi currentHealth
        int currentHealth = maxHealth - damage;

        // kalau currentHealth negatif, lock nilainya di 0
        if (currentHealth < 0) currentHealth = 0;

        // update fillAmount sesuai currentHealth
        healthFill.fillAmount = (float) currentHealth / maxHealth;

        if (currentHealth == 0) 
        {
            healthIsZero = true;
        }

    }

    // Update is called once per frame
    public void UpdateScore()
    {
        scoreText.text = "Score: " + score;        
    }
}
