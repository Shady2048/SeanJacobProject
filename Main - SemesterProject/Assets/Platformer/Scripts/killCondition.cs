using UnityEngine;
using UnityEngine.Tilemaps;

public class killCondition : MonoBehaviour
{
    //never let both be true - maybe replace with enum later
    public bool destroyOnDeath = true;
    public bool createOnDeath = false;

    private bool isSwitched = false;

    public Entity linkedStats;

    private BoxCollider2D boxCollider;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private TilemapRenderer tr;
    private TilemapCollider2D tileCollider;
    
    public AudioClip progressSound;
    private AudioSource audioSource;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        tr = GetComponent<TilemapRenderer>();
        tileCollider = GetComponent<TilemapCollider2D>();
        audioSource = saveState.instance.audioSource;
        progressSound = saveState.instance.progressSound;
    }

    // Update is called once per frame
    void Update()
    {
        if(linkedStats != null){
            if(destroyOnDeath && !isSwitched && linkedStats.data.HP <= 0){
                if(boxCollider != null) boxCollider.enabled = false;
                if(sr != null) sr.enabled = false;
                if(tr != null) tr.enabled = false;
                if(tileCollider != null) tileCollider.enabled = false;
                if(rb != null) rb.simulated = false;
                isSwitched = true;
                SetDirectChildrenActive(false);
                if(!linkedStats.data.hasUpdatedProgress){
                    audioSource.PlayOneShot(progressSound);
                    linkedStats.data.hasUpdatedProgress = true;
                }
            }

            if(createOnDeath && !isSwitched && linkedStats.data.HP <= 0){
                if(boxCollider != null) boxCollider.enabled = true;
                if(sr != null) sr.enabled = true;
                if(tr != null) tr.enabled = true;
                if(tileCollider != null) tileCollider.enabled = true;
                if(rb != null) rb.simulated = true;
                isSwitched = true;
                SetDirectChildrenActive(true);
                if(!linkedStats.data.hasUpdatedProgress){
                    audioSource.PlayOneShot(progressSound);
                    linkedStats.data.hasUpdatedProgress = true;
                }
            }
        }
    }

    public void SetDirectChildrenActive(bool isActive)
    {
        for (int i = 0; i < transform.childCount; i++) //
        {
            transform.GetChild(i).gameObject.SetActive(isActive); //
        }
    }
}
