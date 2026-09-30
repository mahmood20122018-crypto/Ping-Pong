using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddle : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float minHeight = -3.655973f;
    [SerializeField] private float maxHeight = 3.655973f;
    private bool _direction; //false = Down, True = Up

    public int p1Points = 0;
    public int p2Points = 0;
    
    public void Move()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            _direction = true;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            _direction = false;
        }

        if (_direction && transform.position.y < maxHeight)
        {
            transform.Translate(Vector2.up * (speed * Time.deltaTime));
        }
        else if (!_direction && transform.position.y > minHeight)
        {
            transform.Translate(Vector2.down * (speed * Time.deltaTime));
        }
    }

    void Update()
    {
        Move();
    }
}