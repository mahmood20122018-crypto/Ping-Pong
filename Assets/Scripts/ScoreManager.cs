using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMPro .TextMeshProUGUI scoreText;
    
    public static int P1Score;
    public static int P2Score;

    void Start()
    {
        P1Score = 0;
        P2Score = 0;
        scoreText.text = "0 : 0";
    }

    void Update()
    {
        scoreText.text = P1Score+" : "+P2Score;
    }
}