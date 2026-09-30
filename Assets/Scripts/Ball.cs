using JetBrains.Annotations;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 4;
    [SerializeField] private float minHeight = -4.7f;
    [SerializeField] private float maxHeight = 4.7f;
    
    private PlayerPaddle _paddle;
    private Vector2 _direction;
    private Rigidbody2D _rb;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        InitBall();
    }

    void Update()
    {
        if (transform.position.y > maxHeight ||  transform.position.y < minHeight)
        {
            _direction.y = -_direction.y;
            _rb.linearVelocity = _direction * speed;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            _direction.x = -_direction.x;
            _rb.linearVelocity = _direction * speed;
        }
        else if (collision.gameObject.CompareTag("LG"))
        {
            _paddle.p2Points++;
            InitBall();
        }
        else if (collision.gameObject.CompareTag("RG"))
        {
            _paddle.p1Points++;
            InitBall();
        }
    }

    private void InitBall()
    {
        float angle = Random.Range(-45, 45);
        if (Random.value > 0.5f)
        {
            angle += 180f;
        }
        
        _direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;
        _rb.linearVelocity = _direction * speed;
    }
}