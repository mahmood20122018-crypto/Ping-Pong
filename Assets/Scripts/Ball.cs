using UnityEngine;
using Vector2 = UnityEngine.Vector2;

public class Ball : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private float _speed = 6f;
    public static float BallYPosition;
    private Vector2 _direction;
    private static float _p1Velocity;
    private static float _p2Velocity;
    
    private void SpawnBall()
    {
        _speed = 6f;
        rb.position = new Vector2(0, 0);
        float angle = Random.Range(-45, 45);
        if (Random.value > 0.5f)
        {
            angle +=180;
        }

        _direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;
        
        rb.linearVelocity = _direction * _speed;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        SpawnBall();
    }

    void Update()
    {
        BallYPosition = rb.position.y;
        if (PlayerPaddle.CurrentDirection == 1)
        {
            _p1Velocity = 0.5f;
        }
        else if (PlayerPaddle.CurrentDirection == 2)
        {
            _p1Velocity = -0.5f;
        }
        
        if (AiPaddle.CurrentDirection == 1)
        {
            _p2Velocity = 0.5f;
        }
        else if (AiPaddle.CurrentDirection == 2)
        {
            _p2Velocity = -0.5f;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            _direction.y = -_direction.y;
        }
        else if (collision.gameObject.CompareTag("P1"))
        {
            _direction.x = -_direction.x;
            _direction.y += _p1Velocity;
        }
        else if (collision.gameObject.CompareTag("P2"))
        {
            _direction.x = -_direction.x;
            _direction.y += _p2Velocity;
        }
        else if (collision.gameObject.CompareTag("RG"))
        {
            ScoreManager.P1Score++;
            SpawnBall();
        }
        else if (collision.gameObject.CompareTag("LG"))
        {
            ScoreManager.P2Score++;
            SpawnBall();
        }
        rb.linearVelocity = _direction * _speed;
        _speed += 0.5f;
    }
}