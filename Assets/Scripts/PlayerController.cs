using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering;
using TMPro;
//using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public bool animatedHeadThrow = false;

    public float speed = 1.0f;

    public float maxHealth = 5f;
    public float health;
    public Slider healthBar;
    public TMP_Text deathMessage;
    private float postPosessionInvincibilityTimer = .2f;
    private float invincibleDuration;

    public float bulletDamage = 1f;
    public float bulletSpeed = 10.0f;
    public float fireRate = 1.0f;
    private bool canTakeDamage;
    private float shootCooldown;
    private float shootCooldownTimestamp;

    public float headShootSpeed = 15.0f;

    public GameObject liveActivePlayer;
    public GameObject[] headThrowFrames;
    public float headThrowFrameTime = .15f;
    private bool isThrowing;

    public GameObject bullet;
    public GameObject headProjectile;
    public GameObject headModel;
    public GameObject deadBody;
    //public GameObject torso;
    public GameObject leftLeg;
    public GameObject rightLeg;
    public GameObject animatedArm;
    public Transform animatedArmHolder;
    public GameObject rightGun;
    public GameObject leftGun;
    //public TimerManager timerManager;
    public ScoreManager scoreManager;
    private bool canFireHead;
    private bool alive;
    private float deadTime = 2.5f;
    private float restartTimer;
    private Animator animator;
    public Color bodyColor = Color.white;
    private Renderer[] bodyColorRenderers;
    public Transform throwAnimationHolder;
    private CameraController cameraController;
    private Rigidbody2D rb;

    private void Awake()
    {
        ColorBodyParts[] parts = GetComponentsInChildren<ColorBodyParts>(true);
        bodyColorRenderers = new Renderer[parts.Length];
        for(int i = 0; i < parts.Length; i++)
        {
            bodyColorRenderers[i] = parts[i].GetComponent<Renderer>();
        }
        deathMessage.enabled = false;
    }

    public void Initialize(float ms, float mh, float bs, float fr, float bd, Vector3 s, Color c)
    {
        alive = true;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        speed = ms;
        maxHealth = mh;
        health = maxHealth;
        bulletSpeed = bs;
        fireRate = fr;
        shootCooldown = 1.0f / fireRate;
        bulletDamage = bd;
        gameObject.transform.localScale = s;
        //torso.GetComponent<Renderer>().material.color = c;
        //leftLeg.GetComponent<Renderer>().material.color = c;
        //rightLeg.GetComponent<Renderer>().material.color = c;
        //animatedArm.GetComponent<Renderer>().material.color = c;
        SetBodyColor(c);
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
        deathMessage.enabled = false;
    }

    void Start()
    {
        alive = true;
        shootCooldown = 1.0f/fireRate;
        health = maxHealth;
        canFireHead = true;
        canTakeDamage = true;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
        SetBodyColor(bodyColor);
        animator = GetComponentInChildren<Animator>();
        cameraController = Camera.main.GetComponentInParent<CameraController>();
        Footsteps.Attach(gameObject, FXEvent.PlayerStep);
        rb = GetComponent<Rigidbody2D>();
        // need to sort by height
        gameObject.AddComponent<SortingGroup>().sortingOrder = ObstacleSpawner.SortOrder;
        deathMessage.enabled = false;
    }

    void Update()
    {
        if (!alive || isThrowing)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (!alive)
        {
            transform.rotation = Quaternion.Euler(0, 0, -90f);
            if(Time.time > restartTimer)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        else if (!isThrowing)
        {
            MovementController();
            AimController();
            ShooterController();
            PosessionController();
        }

        if (Time.time > invincibleDuration)
        {
            canTakeDamage = true;
        }
    }

    private void MovementController()
    {
        Vector2 move = Vector2.zero;
        if (Input.GetKey(KeyCode.W))
        {
            move += Vector2.up;
            PlayWalkingAnimation();
        }
        if (Input.GetKey(KeyCode.A))
        {
            move += Vector2.left;
            PlayWalkingAnimation();
        }
        if (Input.GetKey(KeyCode.S))
        {
            move += Vector2.down;
            PlayWalkingAnimation();
        }
        if (Input.GetKey(KeyCode.D))
        {
            move += Vector2.right;
            PlayWalkingAnimation();
        }
        // stop at obstacles
        rb.linearVelocity = move * speed;
        if(!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.D))
        {
            StopWalkingAnimation();
        }
    }

    private void AimController()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDirection = (Vector2)(mousePos - animatedArmHolder.position);

        if(aimDirection.sqrMagnitude < .0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        animatedArmHolder.rotation = Quaternion.Euler(0f, 0f, angle);
        if(angle <= 90 && angle >= -90 && !rightGun.activeInHierarchy)
        {
            rightGun.SetActive(true);
            leftGun.SetActive(false);
        }
        else if((angle > 90 || angle < -90) && !leftGun.activeInHierarchy)
        {
            leftGun.SetActive(true);
            rightGun.SetActive(false);
        }
    }

    private void ShooterController()
    {
        if (Input.GetMouseButton(0))
        {
            if(Time.time < shootCooldownTimestamp)
            {
                return;
            }
            else
            {
                shootCooldownTimestamp = Time.time + shootCooldown;

                Transform firingPoint = animatedArmHolder.Find("FiringPoint");

                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 shootDirection = (Vector2)(mouseWorld - transform.position);
                shootDirection.Normalize();

                float bulletAngle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
                GameObject b = Instantiate(bullet, firingPoint.position, Quaternion.Euler(0f, 0f, bulletAngle));

                PlayerBulletBehavior pbb = b.GetComponent<PlayerBulletBehavior>();
                if (pbb != null)
                {
                    pbb.Initialize(bulletDamage);
                }

                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                rb.linearVelocity = shootDirection * bulletSpeed;
                FX.Play(FXEvent.PlayerShoot, firingPoint.gameObject, shootDirection);
                // spawn casing at player so floor plane aligns with ground
                FX.Play(FXEvent.PlayerCaseEject, gameObject);
            }
        }
    }

    private void PosessionController()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (animatedHeadThrow)
            {
                if(canFireHead && !isThrowing)
                {
                    StartCoroutine(HeadThrowRoutine());
                }
            }
            else
            {
                if (canFireHead)
                {
                    canFireHead = false;
                    headModel.SetActive(false);
                    GameObject hp = Instantiate(headProjectile, headModel.transform.position, Quaternion.identity);
                    Rigidbody2D rb = hp.GetComponent<Rigidbody2D>();
                    cameraController.ChangeTarget(hp);

                    Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Vector2 shootDirection = (Vector2)(mouseWorld - headModel.transform.position);
                    shootDirection.Normalize();

                    //Vector3 shootDirection = Input.mousePosition;
                    //shootDirection.z = 0.0f;
                    //shootDirection = Camera.main.ScreenToWorldPoint(shootDirection);
                    //shootDirection = shootDirection - headModel.transform.position;
                    //shootDirection = shootDirection.normalized;
                    //Vector2 vel = shootDirection * headShootSpeed;

                    rb.linearVelocity = shootDirection * headShootSpeed;
                }
            }
        }
    }

    public void ResetHead()
    {
        canFireHead = true;
        headModel.SetActive(true);
    }

    public void TriggerPosession()
    {
        //Instantiate(deadBody, transform.position, Quaternion.identity);
        deathMessage.enabled = false;
        ResetHead();
        FX.Play(FXEvent.Possession, gameObject);
        canTakeDamage = false;
        invincibleDuration = Time.time + postPosessionInvincibilityTimer;
    }

    public void GetHit(float dmg, Vector2 hitDirection = default)
    {
        if (canTakeDamage)
        {
            health -= dmg;
            healthBar.value = health;
            FX.Play(FXEvent.PlayerHit, gameObject, hitDirection);

            if (health <= 0 && alive)
            {
                deathMessage.enabled = true;
                alive = false;
                FX.Play(FXEvent.PlayerDeath, gameObject, hitDirection);
                restartTimer = Time.time + deadTime;
            }
        }
    }

    public void SetBodyColor(Color c)
    {
        bodyColor = c;
        foreach(Renderer r in bodyColorRenderers)
        {
            r.material.color = c;
        }
    }

    public void PlayWalkingAnimation()
    {
        animator.SetBool("isWalking", true);
    }

    public void StopWalkingAnimation()
    {
        animator.SetBool("isWalking", false);
    }

    private IEnumerator HeadThrowRoutine()
    {
        isThrowing = true;
        canFireHead = false;
        PosessionManager.pm.enemiesFrozen = true;
        StopWalkingAnimation();
        //Implement enemy fear system here

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = ((Vector2)(mousePos - headModel.transform.position)).normalized;

        if (dir.x < 0)
        {
            Vector3 s = throwAnimationHolder.localScale;
            s.x = -1;
            throwAnimationHolder.localScale = s;
        }
        else
        {
            Vector3 s = throwAnimationHolder.localScale;
            s.x = 1;
            throwAnimationHolder.localScale = s;
        }

        liveActivePlayer.SetActive(false);
        int i = 0;
        GameObject finalFrame = headThrowFrames[headThrowFrames.Length - 1];
        foreach (GameObject frame in headThrowFrames)
        {
            frame.SetActive(true);
            yield return new WaitForSeconds(headThrowFrameTime);
            if(i < 3)
            {
                frame.SetActive(false);
            }
            i++;
        }

        GameObject hp = Instantiate(headProjectile, headModel.transform.position, Quaternion.identity);
        hp.GetComponent<Rigidbody2D>().linearVelocity = dir * headShootSpeed;
        FX.Play(FXEvent.HeadThrow, hp, dir);
        cameraController.ChangeTarget(hp);

        yield return new WaitUntil(() => hp == null);
        cameraController.ResetTarget();

        PosessionManager.pm.enemiesFrozen = false;
        isThrowing = false;
        finalFrame.SetActive(false);
        liveActivePlayer.SetActive(true);
    }
}
