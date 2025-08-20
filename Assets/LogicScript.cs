using UnityEngine;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int score;
    public Text scoreText;
    [ContextMenu("Score +")]
    public void addScorce()
    {
        score++;
        scoreText.text = score.ToString();
    }
}
