using TMPro;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public TMP_Text highscoreText;
    public TMP_Text lastscoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey("highscore") && PlayerPrefs.HasKey("lastscore"))
        {
            int highscore = PlayerPrefs.GetInt("highscore");
            int lastscore = PlayerPrefs.GetInt("lastscore");
            
            highscoreText.text = "HIGHSCORE: " + highscore;
            lastscoreText.text = "Your score: " + lastscore;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
