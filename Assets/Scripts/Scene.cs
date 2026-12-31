using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Scene : MonoBehaviour
{
    public Button restart;
    void Start() { }

    void Update() { }

    public void PlayAgain()
    {
        SceneManager.LoadScene("GameScene");
    }


}
