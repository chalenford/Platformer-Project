using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BigBoy : MonoBehaviour
{  
    public GameObject deathSound;
    public TextMeshProUGUI ending;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject temp = Instantiate(deathSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(gameObject);
            Time.timeScale = 0;
            ending.text = "The coins didn't matter.  You still died.";

            if (Input.GetKey(KeyCode.Backspace))
            {                
                Time.timeScale = 1;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

        }
    }
}
