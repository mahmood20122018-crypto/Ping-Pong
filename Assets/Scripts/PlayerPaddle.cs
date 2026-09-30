using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddle : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private const float Speed = 4;
    private int _newDirection = 1; // 1 -> Up, 2 -> Down
    private int _currentDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if ((Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                && _currentDirection != 1)
        {
            _newDirection = 1;
        }
        else if ((Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                && _currentDirection != 2)
        {
            _newDirection = 2;
        }

        if (_newDirection == 1)
        {
            rb.linearVelocity = Vector2.up * Speed;
            _currentDirection = 1;
        }
        else if (_newDirection == 2)
        {
            rb.linearVelocity = Vector2.down * Speed;
            _currentDirection = 2;
        }
    }
}