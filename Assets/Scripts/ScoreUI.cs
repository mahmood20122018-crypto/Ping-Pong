using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private PlayerPaddle paddle;
    [SerializeField] private TMP_Text scoreText;
    void Start()
    {
        scoreText.text = "0 : 0";
    }
    
    void Update()
    {
        scoreText.text = paddle.p1Points+" : "+paddle.p2Points;
    }
}