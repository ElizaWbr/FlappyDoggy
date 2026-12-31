using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed;
    void Start()
    {

    }

    void FixedUpdate()
    {
        MoveColumn();
    }

    void MoveColumn()
    {
        transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
    }
}
