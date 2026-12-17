using UnityEngine;

public class checkpoint : MonoBehaviour
{

    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        // Check if the colliding object is tagged as battleZone
        if (trigger.gameObject.CompareTag("Player"))
        {
            saveState.respawnPoint = transform.position;
            spriteRenderer.color = new Color32(0,255,0,255);
        }
    }
}
