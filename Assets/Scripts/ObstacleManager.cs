using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    ScoreManager score_manager;
    public GameObject CloudColumns;
    public float spawn_rate;
    float cool_down;

    void Start()
    {
        cool_down = 0;
        score_manager = GameObject.FindGameObjectWithTag("Score").GetComponent<ScoreManager>();
    }

    void FixedUpdate()
    {
        SpawnColumnTimer();
    }

    void SpawnColumnTimer()
    {
        if (cool_down <= 0)
        {
            SpawnObstacle();
            cool_down = (spawn_rate - (score_manager.score / 10f));
        }
        else
        {
            cool_down -= Time.deltaTime;
        }
    }

    void SpawnObstacle()
    {
        /* Quaternion é a rotação padrão */
        GameObject current_cloud = Instantiate(CloudColumns, new Vector3(5, Random.Range(-3, 3), 0), Quaternion.identity);
        Destroy(current_cloud, 10);
    }
}
