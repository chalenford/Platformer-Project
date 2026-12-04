using UnityEngine;
using UnityEngine.UI;

public class MushroomTouch : MonoBehaviour
{
    public GameObject pickupSound;
  
    public GameObject upperClone;
    public GameObject lowerClone;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject topClone = Instantiate(upperClone, transform.position + new Vector3(-1f, 4f, 0), Quaternion.identity);
            GameObject bottomClone = Instantiate(lowerClone, transform.position + new Vector3(-1f, -2f, 0), Quaternion.identity);
            Destroy(gameObject);

            GameObject temp = Instantiate(pickupSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }
    }
    //  When the player touches the mushroom, a large and small clone of the player are spawned in the hallway above and below the player
    //  I tried to think of a way to do more with this, but since the characters share controls, I thought it was just a neat 
    //  thing to do on the last hallway of the level.  If it was a bigger project it would be interesting to allow the player to have
    //  tangible control over one or several clones of the player character.  For now, it just looks pretty neat
}
