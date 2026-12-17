using UnityEngine;

public class GibletController : MonoBehaviour
{
    public float lifespan;
    private Rigidbody2D rb;

    void Start()
    {
        lifespan = Time.time + Random.Range(.5f, 1f);
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(Time.time > lifespan)
        {
            rb.simulated = false;
        }
    }
}
