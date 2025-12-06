using UnityEngine;

public class Bullet : MonoBehaviour
{
    // public AudioController audioController;
    public float speed = 10f;
    public int value = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            if (AudioController.instance != null)
            {
                AudioController.instance.PlayDestroyAnimalSound();                
            }
            GameManager.instance.AddScore(value);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
