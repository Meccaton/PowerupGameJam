using UnityEngine;

public class HeadProjectileBehavior : MonoBehaviour
{
    public GameObject player;
    public float duration = 2.0f;
    private float lifetime;
    private PlayerController pc;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        pc = player.GetComponent<PlayerController>();
        lifetime = Time.time + duration;

    }

    void Update()
    {
        if (Time.time > lifetime)
        {
            FX.Play(FXEvent.HeadMiss, gameObject);
            pc.ResetHead();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // head bonks off obstacles
        if (Obstacle.BlocksProjectile(col))
        {
            FX.Play(FXEvent.HeadMiss, gameObject);
            pc.ResetHead();
            Destroy(gameObject);
            return;
        }
        if (col.CompareTag("Enemy"))
        {
            EnemyBehavior enemy = col.GetComponent<EnemyBehavior>();
            if (enemy != null)
            {
                if(enemy.health <= enemy.maxHealth / 2)
                {
                    enemy.TriggerPosession(GetComponent<Rigidbody2D>().linearVelocity);
                    pc.TriggerPosession();
                    Destroy(gameObject);
                }
                else
                {
                    FX.Play(FXEvent.HeadBonk, enemy.gameObject);
                    pc.ResetHead();
                    Destroy(gameObject);
                }
            }
        }
    }
}
