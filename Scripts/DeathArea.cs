using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.lives--;

            Debug.Log("Vidas: " + GameManager.lives);

            if(GameManager.lives <= 0)
            {
                GameManager.score = 0;
                SceneManager.LoadScene("GameOver");
            }
            else
            {
                GameManager.score = 0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
