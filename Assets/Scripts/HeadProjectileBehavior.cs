using UnityEngine;

public class HeadProjectileBehavior : MonoBehaviour
{
    public GameObject player;
    public float duration = 2.0f;
    public GameObject circleGiblet;
    public GameObject squareGiblet;
    public int gibletCount = 10;
    public float minGibletForce = 5f;
    public float maxGibletForce = 15f;
    public float gibletAngle = 180f;
    private float radius;
    private float lifetime;
    private PlayerController pc;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        pc = player.GetComponent<PlayerController>();
        lifetime = Time.time + duration;
        radius = transform.localScale.x;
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
                    for(int i = 0; i < gibletCount; i++)
                    {
                        Vector2 offset = Random.insideUnitCircle * radius;
                        Vector3 gibletPos = transform.position + new Vector3(offset.x, offset.y, 0f);
                        GameObject curGiblet;
                        if(i%2 == 0)
                        {
                            curGiblet = Instantiate(squareGiblet, gibletPos, Quaternion.identity);
                            float randAngle = Random.Range(-gibletAngle, gibletAngle);
                            Vector2 gibletDir = Quaternion.Euler(0f, 0f, randAngle) * Vector2.up;
                            float force = Random.Range(minGibletForce, maxGibletForce);
                            curGiblet.GetComponent<Rigidbody2D>().AddForce(gibletDir * force, ForceMode2D.Impulse);
                        }
                        else
                        {
                            curGiblet = Instantiate(circleGiblet, gibletPos, Quaternion.identity);
                            float randAngle = Random.Range(-gibletAngle, gibletAngle);
                            Vector2 gibletDir = Quaternion.Euler(0f, 0f, randAngle) * Vector2.up;
                            float force = Random.Range(minGibletForce, maxGibletForce);
                            curGiblet.GetComponent<Rigidbody2D>().AddForce(gibletDir * force, ForceMode2D.Impulse);
                        }
                    }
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
