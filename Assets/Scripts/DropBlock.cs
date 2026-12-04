using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DropBlock : MonoBehaviour
{
    public GameObject bigboi;
    public TextMeshProUGUI ending;
    public GameObject deathSound;


    void Update()
    {
        if (Input.GetKey(KeyCode.Backspace))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    //  Reloads the game scene
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Instantiate(bigboi, transform.position + new Vector3(0, 30f, 0), Quaternion.identity);
            Camera.main.orthographicSize = 13;
    //  Zoomed out just a little to see the big guy falling on the player.  Looks a bit jarring

        }
        if (collision.gameObject.CompareTag("BigBoi"))
        {
            GameObject temp = Instantiate(deathSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Time.timeScale = 0;
            ending.text = "The Coins Didn't Matter.  You Still Died.\r\nPress Backspace to Restart\r\n\r\nTHE END";        

        }
    //  Adds the end scenario.  Player collides with a gameobject that spawns in a giant enemy that crushes the player.
    //  Game ends and player has option to restart.
    }
}
