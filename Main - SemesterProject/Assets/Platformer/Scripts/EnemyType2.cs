using UnityEngine;

public class EnemyType2 : MonoBehaviour
{
 
    public Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    public enemyBasics eb;
    private SpriteRenderer spriteRenderer;
    private Animator spriteAnimator;


    //jump vars
    public LayerMask groundlayer;

    public float jumpSpeed = 10f;
    private float nextJump = 0f;
    public float jumpDelay = 1f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         //grab other elements attached to this GO for use
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        eb = GetComponent<enemyBasics>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteAnimator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time >= nextJump && boxCollider.IsTouchingLayers(groundlayer)){
            rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
            nextJump = Time.time + jumpDelay;
        }

        if(boxCollider.IsTouchingLayers(groundlayer)){
            spriteAnimator.SetBool("IsJumping", false);
        }else{
            spriteAnimator.SetBool("IsJumping", true);
        }



    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        // Check if the colliding object is tagged as an Enemy
        if (trigger.gameObject.CompareTag("sword")){
            spriteAnimator.SetTrigger("GetHurt");
        }
    }

}
