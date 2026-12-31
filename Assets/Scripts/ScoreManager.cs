using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text score_text;
    public int score;

    void Start()
    {
        score_text.text = "0";
    }


    void Update()
    {
        DisplayScore();
    }

    void DisplayScore()
    {
        score_text.text = score.ToString();
    }
}
