using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // Required for scene switching

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public SwordMechanics swordActions;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator animator;
    private Animator spriteAnimator;

    public BoxCollider2D swordCollider;
    public BoxCollider2D groundCollider;

    [Header("entity stats")]
    public float moveSpeed = 10f;
    private Entity stats;

    private float horizontalMovement;

    public float jumpSpeed = 5f;
    public float maxVertical = 5f;

    public float fallGravity = 2f;

    public LayerMask groundlayer;

    [Header("UI info")]
    public GameObject UIPannel;

    [Header("knockback vars")]
    public float knockbackDuration = 0.2f;
    private float stopKnockback = 0f;
    private Vector2 knockbackDirection;

    [Header("attack delay")]
    public float attackDuration = 1.0f;
    private float nextAttack = 0f;

    [Header("sound effects")]
    public AudioClip jumpSound;
    public AudioClip attackSound;
    public AudioClip damageDeltSound;
    private AudioSource audioSource;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //grab other elements attached to this GO for use
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<Entity>();
        animator = GetComponent<Animator>();
        spriteAnimator = transform.Find("PlayerSprite").GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        //enable player controls
        saveState.controls.Player.Enable();
        saveState.instance.allEnemiesDontExist();
        saveState.leaving = false;

    }

    // Update is called once per frame
    void Update()
    {
        //update movement
        if(Time.time >= stopKnockback){
            rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, (rb.linearVelocity.y <= maxVertical) ? rb.linearVelocity.y : maxVertical);
            if(horizontalMovement != 0) spriteAnimator.SetBool("IsRunning", true); else spriteAnimator.SetBool("IsRunning", false);
        }

        //update sword position
        swordActions.flipPosition(horizontalMovement);

        //kill player if dead
        if(stats.data.HP <= 0){
            saveState.controls.Player.Disable();
            SceneManager.LoadScene("Retry");
        }


        //for easy input control
        if(saveState.controls.Player.enabled){
            //
        }

        if(saveState.controls.Player.enabled && !saveState.isPaused){
            if(saveState.controls.Player.Attack.WasPressedThisFrame() && Time.time >= nextAttack){
                audioSource.PlayOneShot(attackSound);
                animator.SetTrigger("isAttacking");
                spriteAnimator.SetTrigger("IsAttacking");
                nextAttack = Time.time + attackDuration;
            }

            horizontalMovement = saveState.controls.Player.Move.ReadValue<Vector2>().x;
        }


        //for jump animation
        if(groundCollider.IsTouchingLayers(groundlayer)){
            spriteAnimator.SetBool("IsFalling", false);
            spriteAnimator.SetBool("IsJumping", false);
            rb.gravityScale = 1f;
        }else if(rb.linearVelocity.y < 0){
            spriteAnimator.SetBool("IsFalling", true);
            spriteAnimator.SetBool("IsJumping", false);
            rb.gravityScale = fallGravity;
        }else if(rb.linearVelocity.y > 0){
            spriteAnimator.SetBool("IsFalling", false);
            spriteAnimator.SetBool("IsJumping", true);
            rb.gravityScale = 1f;
        }

        UIPannel.GetComponent<PlayerStatUI>().UpdateUI();

    }


    public void jump(InputAction.CallbackContext context)
    {
        if(context.started && groundCollider.IsTouchingLayers(groundlayer) && !saveState.isPaused)
        {
            rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
            audioSource.PlayOneShot(jumpSound);
        }

        if(context.canceled && !saveState.isPaused)
        {
            if(rb.linearVelocity.y > 0) rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y/2);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the colliding object is tagged as an Enemy
        if (collision.gameObject.CompareTag("enemy"))
        {
            audioSource.PlayOneShot(damageDeltSound);

            // Calculate direction away from the enemy
            Vector2 knockbackDirection = (transform.position - collision.transform.position).normalized;

            // Apply instantaneous force
            enemyBasics check = collision.gameObject.GetComponent<enemyBasics>();
            if(check != null)
            rb.AddForce(knockbackDirection * check.knockbackForceToPlayer, ForceMode2D.Impulse);

            //delay movement change
            stopKnockback = Time.time + knockbackDuration; //buffer to get off the wall
        }

        if (collision.gameObject.CompareTag("goal"))
        {
            saveState.controls.Player.Disable();
            SceneManager.LoadScene("Win");
        }
    }


    public void tryEnterBattle(){
        if(saveState.instance.getBattleEnemies().Count == 0 || saveState.isPaused) return; //if no enemies are in battle state, or game is paused, return

        //save all entity positions at this time
        Entity[] allEntities = FindObjectsByType<Entity>();

        foreach(Entity entity in allEntities){
            entity.savePos();
        }

        saveState.leaving = true;
        saveState.controls.Player.Disable();
        SceneManager.LoadScene("RPGTest");
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        // Check if the colliding object is tagged as battleZone
        if (trigger.gameObject.CompareTag("FallZone"))
        {
            stats.data.HP = 0;
        }

        if (trigger.gameObject.CompareTag("SP"))
        {
            if(stats.data.SP < stats.data.MaxSP) stats.data.SP += 1;
            trigger.GetComponent<SpriteRenderer>().enabled = false;
            trigger.GetComponent<BoxCollider2D>().enabled = false;
            saveState.instance.destroyItem(trigger.transform.position);
        }
        if (trigger.gameObject.CompareTag("LargeSP"))
        {
            if(stats.data.SP < (stats.data.MaxSP - 5)) stats.data.SP += 5;
            else if(stats.data.SP > (stats.data.MaxSP - 5)) stats.data.SP = stats.data.MaxSP;
            trigger.GetComponent<SpriteRenderer>().enabled = false;
            trigger.GetComponent<BoxCollider2D>().enabled = false;
            saveState.instance.destroyItem(trigger.transform.position);
        }
    }


    void turnOnSword(){
        swordCollider.enabled = true;
    }

    void turnOffSword(){
        swordCollider.enabled = false;
    }

}
