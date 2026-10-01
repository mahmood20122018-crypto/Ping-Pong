using UnityEngine;
using Vector2 = UnityEngine.Vector2;

public class Ball : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private const float Speed = 4f;

    private Vector2 _direction;
    
    private void SpawnBall()
    {
        float angle = Random.Range(-45, 45);
        if (Random.value > 0.5f)
        {
            angle +=180;
        }

        _direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;
        
        rb.linearVelocity = _direction * Speed;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        SpawnBall();
    }

    void Update()
    {
        
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            _direction.y = -_direction.y;
        }
        else if (collision.gameObject.CompareTag("Paddle"))
        {
            _direction.x = -_direction.x;
        }
        
        rb.linearVelocity = _direction * Speed;
    }
}