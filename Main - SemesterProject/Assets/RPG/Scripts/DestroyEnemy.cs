using UnityEngine;

public class DestroyEnemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void destroy()
    {
        if(GetComponent<Entity>().data.HP <= 0)
            GetComponent<SpriteRenderer>().enabled = false;
    }
}
