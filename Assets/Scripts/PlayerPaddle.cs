using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddle : MonoBehaviour
{
    private const float Speed = 4;
    
    void Update()
    {
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            transform.Translate(Vector2.up * (Speed * Time.deltaTime));
        }
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            transform.Translate(Vector2.down * (Speed * Time.deltaTime)); 
        }
    }
}