using UnityEngine;

public class SwordMechanics : MonoBehaviour
{
    private int facing = -1;

    //entity stats
    private Entity stats;

    //enemy sound effects
    public AudioClip damageDeltSound;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = GetComponentInParent<Entity>();
        audioSource = GetComponentInParent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void flipPosition(float face){
        if(face < 0 && facing == 1) {
            transform.parent.parent.rotation = Quaternion.Euler(0f, 0f, 0f);
            facing = -facing;
        }else if(face > 0 && facing == -1) {
            transform.parent.parent.rotation = Quaternion.Euler(0f, 180f, 0f);
            facing = -facing;
        }
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        // Check if the colliding object is tagged as an Enemy
        if (trigger.gameObject.CompareTag("enemy"))
        {
            audioSource.PlayOneShot(damageDeltSound);
            trigger.gameObject.GetComponent<Entity>().Damage(stats.data.Attack); //maybe update to be a seperate attack value for platformer later for balancing reasons
            //Debug.Log(trigger.gameObject.GetComponent<Entity>().data.HP);  //uncoment to debug and see enemy health in debug log
            if(trigger.gameObject.GetComponent<Entity>().data.HP <= 0){
                trigger.gameObject.GetComponent<enemyBasics>().killEnemy();
            }
            
        }
    }
}
