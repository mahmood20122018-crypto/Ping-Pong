using UnityEngine;

public class AiPaddle : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private float _speed = 4;
    private int _newDirection = 1; // 1 -> Up, 2 -> Down
    public static int CurrentDirection;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        if ((rb.position.y+1) < Ball.BallYPosition && CurrentDirection != 1)
        {
            _newDirection = 1;
        }
        else if ((rb.position.y-1) > Ball.BallYPosition && CurrentDirection != 2)
        {
            _newDirection = 2;
        }

        if (_newDirection == 1)
        {
            rb.linearVelocity = Vector2.up * _speed;
            CurrentDirection = 1;
        }
        else if (_newDirection == 2)
        {
            rb.linearVelocity = Vector2.down * _speed;
            CurrentDirection = 2;
        }
    }
}
