using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PlatformerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float damageTimer = 0;   
    public float knockbackForce = 10f;
    public float groundCheckRadius = .2f;
    private float moveDir = 0;
    public int coins = 0;
    public int health = 100;
    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    private bool isBig = false;
    private bool isSmall = false;
    private bool isNormal = true;
    
    public LayerMask groundLayer;
    public LayerMask platformLayer; 
    public Transform groundCheck;
    private Rigidbody2D rb;       
    private Animator animator;
    private SpriteRenderer sprite;
    public TextMeshProUGUI coinCount;
    public TextMeshProUGUI healthBar;
    public GameObject sfxPlayer;
    public GameObject jumpSound;    
    public GameObject growSound;
    public GameObject shrinkSound;
    public GameObject resetSizeSound;    
    public GameObject checkpointText;
    public Vector3 originalSize;
    private Vector3 checkPoint;
    private Vector3 spawnLocation;

    //   Added variables for coins, HP, damage timer
    //   Added booleans for normal, big, and small state
    //   Added additional sounds
    //   Added vectors for a baseline transform size and a checkpoint system
    //   Added a counter for coins and HP




    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent <Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
        checkPoint = transform.position;
       
        isNormal = true;
        originalSize = transform.localScale;
        
        //  Set original player size for default state to return to
        //  Set spawn location as first checkpoint

    }

    
    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1;  //right

        if ((!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) ||  //not pressing A or D
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)))       //pressing A and D
        { 
            moveDir = 0; 
        }
                

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if(rb.linearVelocity.x < 0)
        {
            sprite.flipX = true;
        }
        else if(rb.linearVelocity.x > 0)
        {
            sprite.flipX = false;
        }
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if (isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);
       

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GameObject temp = Instantiate(jumpSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);            
        }
        //  Added jumping sound
        if (transform.position.y < -10)
        {            
            transform.position = checkPoint;
            isNormal = true;
            isSmall = false;
            isBig = false;
        }
        //  Position reset from falling off level resets to original size
        damageTimer += Time.deltaTime;
        healthBar.text = "HP: " + health;
        coinCount.text = "Coins: " + coins;
        //  Adds damage timer so player can only take damage after 1 second delay
        //  Adds health and coin counter

        if (isNormal)
        {            
            transform.localScale = originalSize;
            jumpForce = 10f;
        }
        if (isSmall)
        {           
            transform.localScale = new Vector3(.5f, .5f, .5f);
            jumpForce = 10f;
        }
        if (isBig)
        {            
            transform.localScale = new Vector3(3f, 3f, 3f);
            jumpForce = 20f;
        }
      //    Establishes different sizes for the player that can be changed with powerups

        
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;

        //  I can't remember if you did this in your video but my player was having all kinds of collision issues with the moving 
        //  platform so I guess the solution was to parent the player to the platform while riding it.  I had to change the collider
        //  types as well or I was getting an issue where the size transformed player was rapidly growing and shrinking as the platform
        //  moved.
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            GameObject temp = (Instantiate(checkpointText, transform.position, Quaternion.identity));
            Destroy(temp, 2.0f);
            checkPoint = collision.transform.position;           
            Destroy(collision.gameObject);
        }
        //  When a player touches a checkpoint, their new reset upon death or falling becomes that checkpoint.  Each checkpoint
        //  they collect becomes their new respawn.
        if (collision.gameObject.CompareTag("Coin"))
        {
            coins += 1;            
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Grapes"))
        {
            if (isNormal == false)
            {
                isNormal = true;
                isSmall = false;
                isBig = false;
                GameObject temp = Instantiate(resetSizeSound, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
            }         
        //  Grape pickup is used to reset player's size to its default state
            

        }
        if (collision.gameObject.CompareTag("BigCoin"))
        {
            if (isBig == false)
            {
                isBig = true;
                isNormal = false;
                isSmall = false;
                GameObject temp = Instantiate(growSound, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
            }  
        //  Large coin pickup increases the player's size
        }
        if (collision.gameObject.CompareTag("SmallCoin"))
        {
            if (isSmall == false)
            {
                isSmall = true;
                isNormal = false;
                isBig = false;
                GameObject temp = Instantiate(shrinkSound, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
            }
        //  Small coin pickup shriks the player's size  
        }
        else if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            if (damageTimer >= 1)
            {
                gettingKnockback = true;
                health -= 25;                
                damageTimer = 0;
            }
        //  Collision with enemy reduces health pool and resets the damage timer
            if(damageTimer < 1)
            {
                gettingKnockback = true;
            }          
        //  Collision before timer reset knocks back player but doesn't damage them
            if (health <= 0) 
            {
                health = 100;
                isNormal = true;
                isBig= false;
                isSmall= false;
                transform.position = checkPoint;
                coins -= 10;
                if(coins <= 0)
                {
                    coins = 0;
                }                                                      
            }   
        //  If health reaches zero, player is reset to their last chekpoint and their size is restored.  They also lose some coins
            
            if (collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
    }
}
