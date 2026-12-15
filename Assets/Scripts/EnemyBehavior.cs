using NUnit.Framework;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class EnemyBehavior : MonoBehaviour
{
    public List<GameObject> faces;
    public GameObject goonFace;
    public GameObject fearFace;
    public float range = 10.0f;
    public float moveSpeed = 10.0f;

    public float maxHealth = 5f;
    public float health;
    public Slider healthBar;
    public Vector3 size;

    public float bulletSpeed = 1.0f;
    public float fireRate = 1.0f;
    private float shootCooldown;
    private float shootCooldownTimestamp;
    public float shootRange = 10.0f;
    public float bulletDamage = 1f;
    public float bulletDuration = 5.0f;

    private int numChanges;
    private float scaleModifier;

    public GameObject bullet;
    //public GameObject torso;
    public GameObject leftLeg;
    public GameObject rightLeg;
    public GameObject animatedArm;
    public Transform animatedArmHolder;
    public GameObject rightGun;
    public GameObject leftGun;
    public Transform animatedSprite;
    public Transform head;
    private Transform pc;
    private Animator animator;

    private Rigidbody2D rb;
    public float sightCheckInterval = 0.2f;
    private bool canSeePlayer = true;
    private float nextSightCheck;

    public void Initialize(float r, float ms, float mh, float bs, float fr, float sr, float bd, float bdur, int nc, Color c)
    {
        range = r;
        moveSpeed = ms;
        maxHealth = mh;
        health = maxHealth;
        bulletSpeed = bs;
        fireRate = fr;
        shootRange = sr;
        bulletDamage = bd;
        bulletDuration = bdur;
        numChanges = nc;
        //torso.GetComponent<Renderer>().material.color = c;
        leftLeg.GetComponent<Renderer>().material.color = c;
        rightLeg.GetComponent<Renderer>().material.color = c;
        animatedArm.GetComponent<Renderer>().material.color = c;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
        // skip adding this for now
        // Footsteps.Attach(gameObject, FXEvent.EnemyStep);
    }

    void Start()
    {
        pc = GameObject.FindGameObjectWithTag("Player").transform;

        if(pc == null)
        {
            Destroy(gameObject);
        }

        health = maxHealth;
        shootCooldown = 1.0f / fireRate;

        float scaleModifierModifier = Random.Range(75, 150);
        scaleModifier = numChanges / scaleModifierModifier;
        gameObject.transform.localScale = new Vector3(1 + scaleModifier, 1 + scaleModifier, 0);
        size = gameObject.transform.localScale;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        goonFace = faces[Random.Range(0, faces.Count)];
        goonFace.SetActive(true);

        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        // sort by height on screen against obstacles and other characters
        gameObject.AddComponent<SortingGroup>().sortingOrder = ObstacleSpawner.SortOrder;
    }

    void Update()
    {
        if(PosessionManager.pm != null && PosessionManager.pm.enemiesFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            StopWalkingAnimation();
            FearResponse();
            return;
        }
        NoFear();
        MoveController();
        AimController();
        ShootController();
    }

    private void MoveController()
    {
        UpdateLineOfSight();

        // keep closing in while out of range, or while an obstacle is in the way of a shot
        // physics stops them at obstacles and they slide around the edge
        if (Vector2.Distance(pc.position, transform.position) > range || !canSeePlayer)
        {
            Vector2 dir = ((Vector2)(pc.position - transform.position)).normalized;
            rb.linearVelocity = dir * moveSpeed;
            animatedSprite.rotation = Quaternion.Euler(0f, dir.x < 0f ? 180f : 0f, 0f);
            PlayWalkingAnimation();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            StopWalkingAnimation();
        }
    }

    // periodic check every few seconds, sensor check
    private void UpdateLineOfSight()
    {
        if (Time.time < nextSightCheck) return;
        nextSightCheck = Time.time + sightCheckInterval;
        RaycastHit2D hit = Physics2D.Linecast(transform.position, pc.position, ObstacleSpawner.ObstacleMask);
        canSeePlayer = hit.collider == null || !Obstacle.BlocksProjectile(hit.collider);
    }

    private void AimController()
    {
        if(pc == null)
        {
            return;
        }

        Vector2 aimDirection = (Vector2)(pc.position - animatedArmHolder.position);

        if(aimDirection.sqrMagnitude < .0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        animatedArmHolder.rotation = Quaternion.Euler(0f, 0f, angle);
        if (angle <= 90 && angle >= -90 && !rightGun.activeInHierarchy)
        {
            rightGun.SetActive(true);
            leftGun.SetActive(false);
        }
        else if ((angle > 90 || angle < -90) && !leftGun.activeInHierarchy)
        {
            leftGun.SetActive(true);
            rightGun.SetActive(false);
        }
    }

    private void ShootController()
    {
        if(Vector2.Distance(pc.transform.position, gameObject.transform.position) <= shootRange && canSeePlayer)
        {
            if (Time.time < shootCooldownTimestamp)
            {
                return;
            }
            else
            {
                shootCooldownTimestamp = Time.time + shootCooldown;

                Vector2 aimDirection = (pc.position - transform.position).normalized;
                Transform firingPoint = animatedArmHolder.Find("FiringPoint");

                // bullet sprite point on +X axis need to rotate it here
                float bulletAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
                GameObject b = Instantiate(bullet, firingPoint.position, Quaternion.Euler(0f, 0f, bulletAngle));

                EnemyBulletBehavior ebb = b.GetComponent<EnemyBulletBehavior>();
                if (ebb != null)
                {
                    ebb.Initialize(bulletDamage, bulletDuration);
                }

                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                Vector2 bulletDirection = aimDirection.normalized;
                Vector2 velocity = bulletDirection * bulletSpeed;
                rb.linearVelocity = velocity;
                // firing point as target so the muzzle flash spawns at the gun
                FX.Play(FXEvent.EnemyShoot, firingPoint.gameObject, bulletDirection);
            }
        }
    }

    public void TriggerPosession(Vector2 hitDirection = default)
    {
        Transform h = head != null ? head : FindChild(transform, "Head");
        FX.Play(FXEvent.HeadExplode, h != null ? h.gameObject : gameObject, hitDirection);

        PosessionManager.pm.TriggerPosession(gameObject.transform.position, moveSpeed, maxHealth,
            bulletSpeed, fireRate, bulletDamage, size, leftLeg.GetComponent<Renderer>().material.color);
        Destroy(gameObject);
    }

    public bool GetHit(float dmg, Vector2 hitDirection = default)
    {
        health -= dmg;
        healthBar.value = health;
        FX.Play(FXEvent.EnemyHit, gameObject, hitDirection);

        if (health <= 0f)
        {
            FX.Play(FXEvent.EnemyKilled, gameObject, hitDirection);
            Destroy(gameObject);
            return true;
        }
        return false;
    }

    // should really stick this somewhere more gneral, static lib
    private static Transform FindChild(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name) return child;
        }
        return null;
    }

    public void PlayWalkingAnimation()
    {
        animator.SetBool("isWalking", true);
    }

    public void StopWalkingAnimation()
    {
        animator.SetBool("isWalking", false);
    }

    public void FearResponse()
    {
        goonFace.SetActive(false);
        fearFace.SetActive(true);
    }

    public void NoFear()
    {
        fearFace.SetActive(false);
        goonFace.SetActive(true);
    }
}
