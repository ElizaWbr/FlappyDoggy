using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    ScoreManager score_manager;
    void Start()
    {
        score_manager = GameObject.FindGameObjectWithTag("Score").GetComponent<ScoreManager>();
    }

    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        score_manager.score += 1;
    }
}
