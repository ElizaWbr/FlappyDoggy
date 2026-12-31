using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameObject game_over;
    public float velocidade;

    void Start()
    {

    }
    void Update()
    {
        WASDMovement();
    }

    void WASDMovement()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * velocidade, ForceMode2D.Impulse);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            /* Faz o script parar de funcionar, ou seja, o jogador perde o controle */
            this.enabled = false;
            Destroy(this.gameObject);
            game_over.SetActive(true);
        }
    }
}
