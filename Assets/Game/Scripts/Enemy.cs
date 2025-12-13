using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static float speed = 5f;

    // public AudioController audioController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            if (AudioController.instance != null)
            {
                AudioController.instance.PlayEatSound();                
            }

            if (GameManager.instance != null) GameManager.instance.UpdateHealth();

            Destroy(gameObject);
        }
    }
}
