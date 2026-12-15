using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBulletBehavior : MonoBehaviour
{
    public float damage;
    public GameObject deadBodyPrefab;
    public ScoreManager scoreManager;
    private float duration = 5.0f;

    public void Initialize(float dmg)
    {
        damage = dmg;
    }

    void Start()
    {
        Destroy(gameObject, duration);
    }

    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (Obstacle.BlocksProjectile(col))
        {
            Impact();
            Destroy(gameObject);
            return;
        }
        if (col.CompareTag("Enemy"))
        {
            EnemyBehavior enemy = col.GetComponent<EnemyBehavior>();
            if (enemy != null)
            {
                bool isenemyDead = enemy.GetHit(damage, GetComponent<Rigidbody2D>().linearVelocity);
                if (isenemyDead)
                {
                    scoreManager = FindAnyObjectByType<ScoreManager>();
                    scoreManager.AddScore(100);
                    GameObject db = Instantiate(deadBodyPrefab, enemy.transform.position, Quaternion.identity);
                    DeadBodyInitializer dbinit = db.GetComponent<DeadBodyInitializer>();
                    dbinit.Initialize(enemy.size, enemy.leftLeg.GetComponent<Renderer>().material.color);
                }
                Impact();
                Destroy(gameObject);
            }
        }
    }

    private void Impact()
    {
        BulletImpact.Spawn(transform.position, GetComponent<Rigidbody2D>().linearVelocity);
    }
}
