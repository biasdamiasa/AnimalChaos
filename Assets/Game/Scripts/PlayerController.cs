using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // public AudioController audioController;
    public float speed = 5f;
    public float xLimit = 8f;
    public GameObject bulletPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    public void MovePlayer()
    {
        Vector3 mouseScreenPos = Input.mousePosition;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

        Vector3 targetPosition = new Vector3(mouseWorldPos.x, transform.position.y, 0);

        targetPosition.x = Mathf.Clamp(targetPosition.x, -xLimit, xLimit);

        transform.position = targetPosition;
    }
    public void Shoot()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        if (AudioController.instance != null)
        {
            AudioController.instance.PlayThrowFoodSound();            
        }
    }
}
