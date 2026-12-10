using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int playerScore;
    [SerializeField] private int aiScore;
    [SerializeField] private TextMeshProUGUI playerScoreText;
    [SerializeField] private TextMeshProUGUI aiScoreText;
    private int multiplierRound;
    TextMeshProUGUI multiplier;
    public void PlayerAddPoint()
    {
        playerScore++;
        playerScoreText.text = playerScore.ToString();

    }


    public void AiAddPoint()
    {
        aiScore++;
        aiScoreText.text = aiScore.ToString();

    }

    public void Update()
    {
      
        
        
        }



    }

