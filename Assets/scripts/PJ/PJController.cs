using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class PJController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float runMaxSpeed = 8f;
    [SerializeField] private float groundAccel = 60f;
    [SerializeField] private float groundDecel = 70f;
    [SerializeField] private float airAccel = 40f;
    [SerializeField] private float airDecel = 30f;

    [SerializeField] private float runAccelAmount;
    [SerializeField] private float runDeccelAmount;

    private float coyoteCounter;
    private float jumpBufferCounter;
    [SerializeField] private float inmunityTime;
    [SerializeField] private AnimationCurve inmunityCurve;
    [Header("Salto")]

    [SerializeField] private float jumpForce;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField] private float fallGravityMultiplier = 1.8f;
    [SerializeField] private float maxFallSpeed = 18f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    private Rigidbody2D rb;
    private float NormalGravity;
    private Animator animator;
    private int jumpCount;
    private bool IsFalling;
    private bool IsGrounded;
    private bool IsDashing;
    private bool CanDash= true;
    [SerializeField]private float dashForce;
    [SerializeField]private TrailRenderer TrailDash;
    //private float accelRate;
    private int comboCount=0;
    private float moveInput;

    [SerializeField] private float attackRate = 0.3f;
    [SerializeField] private GameObject MagicPrefab;
    [SerializeField] private float ManaMagicCost=1;
    [SerializeField] private ParticleSystem healParticules;

    [SerializeField] private GameObject LanternPrefab;
    [Header("Suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.4f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    [Header("Sonidos")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip attack1Sound;
    [SerializeField] private AudioClip attack2Sound;
    [SerializeField] private AudioClip hardAttackSound;
    [SerializeField] private AudioClip magicSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip drinkPotionSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hitEnemySound;
    [SerializeField] private AudioClip noManaSound;

    [Header("Footsteps")]
    [SerializeField] private AudioClip[] stepSounds;
    [SerializeField] private float stepInterval = 0.3f;
    private float stepTimer;


    private LvlManager lvlManager;

    private float TimerPas = 10;
    bool canAttack = true;
    bool canMove = true;
    private bool isHardWeapon;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        NormalGravity = rb.gravityScale;
        
        lvlManager = GameObject.Find("LvlManager").GetComponent<LvlManager>();

        if (GameManager.instance.gameData.IsLampColected)
        {
            GameObject lantern = Instantiate(LanternPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
            lantern.GetComponent<Lantern>().PJ = this.gameObject;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameData.IsDeath || GameManager.instance.Intransition) return;

        TimerPas += Time.deltaTime;
        if (Input.GetButtonDown("Jump")) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;
        if (!IsDashing)
        {
            move();
            CheckGround();
            jump();
            ReadMoveInput();
            Flip();
            UpdateRunAnimation();

            Footsteps();
        }
        
        if (TimerPas >= attackRate)
        {
            canAttack = true;
        }
        if ((canAttack || comboCount==1 ))
        {
            Attack();
        }

        if (IsGrounded && canAttack)
        {
            if (GameManager.instance.gameData.CanBrakeWalls)
            {
                hardAttack();
            }
        }

        if (IsGrounded && canAttack)
        {
            if (GameManager.instance.gameData.CanCastMagic)
            {
                Magic();
            }
        }

        if (GameManager.instance.gameData.HasDash)
        {
            
            if (CanDash && canAttack)
            {
                dash();
            }
            
        }
            DrinckPoti();

    }
    private void CheckGround()
    {
        bool wasGrounded = IsGrounded;

        bool touching = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
        IsGrounded = touching && rb.linearVelocityY <= 0.01f;
        if (IsGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (!wasGrounded && IsGrounded && stepSounds.Length > 0)
        {
            AudioManager.instance.PlaySfx(stepSounds[UnityEngine.Random.Range(0, stepSounds.Length)]);
        }
    }

    void FixedUpdate()
    {
        if (GameManager.instance.gameData.IsDeath || GameManager.instance.Intransition) return;
        ApplyGravity();
        if (IsDashing || !canMove) return;

        move();
    }
    private void ApplyGravity()
    {
        if (IsDashing) return;

        rb.gravityScale = rb.linearVelocityY < 0 ? NormalGravity * fallGravityMultiplier : NormalGravity;

        if (rb.linearVelocityY < -maxFallSpeed)
            rb.linearVelocityY = -maxFallSpeed;
    }

    IEnumerator dashColdTime()
    {
        yield return new WaitForSeconds(1f);
        CanDash = true;
    }

    private void Magic()
    {
            if (Input.GetButtonDown("Magic"))
            {
                if (GameManager.instance.gameData.Mana > 0)
                {
                isHardWeapon = false;
                TimerPas = 0;
                canAttack = false;
                rb.linearVelocityX = 0;
                animator.SetTrigger("Magic");
                AudioManager.instance.PlaySfx(magicSound);
                Vector2 dir = transform.position;
                    Vector2 dirProjectil = Vector2.zero;
                    if (transform.eulerAngles == Vector3.zero) dir.x += 1;
                    else dir.x -= 1;
                    dir.y += 1;

                    GameObject BolaF = Instantiate(MagicPrefab, dir, transform.rotation);
                    BolaF.GetComponent<Rigidbody2D>().AddForce(transform.right * 10, ForceMode2D.Impulse);
                    
                    GameManager.instance.gameData.Mana -= ManaMagicCost;

                canMove = false;
                lvlManager.UpdateManaBar();
            }
            else
            {
                AudioManager.instance.PlaySfx(noManaSound);
                lvlManager.ShackManabar();
            }
        }
    }

    public void invokeKnockBack(Vector2 dir, float force)
    {
        StartCoroutine(knockBack(dir, force));
    }

    public void incokeInmunity()
    {
        StartCoroutine(Inmunity());
    }
    
    IEnumerator Inmunity(){
        this.gameObject.layer = 3;
        SpriteRenderer sr = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        float t = 0;
        while (t<inmunityTime)
        {
            t += Time.deltaTime;
            float value = inmunityCurve.Evaluate(t);
            Color color = new Color(sr.color.r, sr.color.g, sr.color.b, value);
            sr.color = color;
            yield return null;
        }
        this.gameObject.layer = 0;
        sr.color = Color.white;
    }

    IEnumerator knockBack(Vector2 dir, float force)
    {
        CanMove(false);
        rb.AddForce(dir * force, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.4f);
        CanMove(true);
    }

    private void DrinckPoti()
    {
               if (Input.GetButtonDown("Poti"))
        {
            if (GameManager.instance.gameData.PotionCount <= 0) return;
            AudioManager.instance.PlaySfx(drinkPotionSound);
            healParticules.Play();
            if (GameManager.instance.gameData.Life+4 >=GameManager.instance.gameData.MaxLife)
            {
                GameManager.instance.gameData.Life = GameManager.instance.gameData.MaxLife;
            }
            else GameManager.instance.gameData.Life += 4;

            GameManager.instance.gameData.PotionCount--;

            lvlManager.UpdatePotionCount();
            lvlManager.UpdateLifeBar();
        }
    }

    private void hardAttack()
    {
        if (Input.GetButtonDown("HardAttck"))
        {
            isHardWeapon = true;
            TimerPas = 0;
            canAttack = false;
            rb.linearVelocityX =0;
            animator.SetTrigger("HardAttack");
            AudioManager.instance.PlaySfx(hardAttackSound);
            canMove =  false;
        }
    }
    private void ReadMoveInput()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
    }
    private void Flip()
    {
        if (!canMove || comboCount > 0 || moveInput == 0) return;
        transform.eulerAngles = moveInput > 0 ? Vector3.zero : new Vector3(0, 180, 0);
    }
    private void UpdateRunAnimation()
    {
        animator.SetBool("run", canMove && comboCount == 0 && moveInput != 0);
    }
    //private void move()
    //{
    //    if(!canMove) return;
    //    float x = Input.GetAxis("Horizontal");
    //    if (comboCount > 0) x = 0;

    //    float targetSpeed = x * runMaxSpeed;
    //    targetSpeed = Mathf.Lerp(rb.linearVelocityX, targetSpeed, 1);
    //    accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? runAccelAmount : runDeccelAmount;
    //    float speedDif = targetSpeed - rb.linearVelocityX;

    //    float movement = speedDif * accelRate;

    //    rb.AddForce(movement * Vector2.right, ForceMode2D.Force);
    //    //rb.linearVelocityX = x * speed;
    //    if (x != 0)
    //    {
    //        animator.SetBool("run", true);
    //        if (x > 0 && comboCount <= 0) transform.eulerAngles = Vector3.zero;
    //        else if (x < 0 && comboCount <= 0) transform.eulerAngles = new Vector3(0, 180,0);
    //    }
    //    else
    //    {
    //        animator.SetBool("run", false);
    //    }
    //}
    private void move()
    {
        float targetSpeed;

        if (comboCount > 0)
        {
            targetSpeed = 0;
        }
        else
        {
            targetSpeed = moveInput * runMaxSpeed;
        }

        float rate;

        if (Mathf.Abs(targetSpeed) > 0.01f)
        {
            rate = runAccelAmount;
        }
        else
        {
            rate = runDeccelAmount;
        }

        rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, rate * Time.fixedDeltaTime);
    }

    private void jump()
    {
        if (!canMove) return;

        if (jumpBufferCounter > 0 && comboCount == 0)
        {
            bool groundJump = coyoteCounter > 0;
            bool airJump = jumpCount < GameManager.instance.gameData.MaxJump;

            if (groundJump || airJump)
            {
                rb.linearVelocityY = jumpForce;
                AudioManager.instance.PlaySfx(jumpSound);
                animator.SetBool("jump", true);
                IsGrounded = false;
                if(groundJump)
                {
                    jumpCount = 1;
                }
                else
                {
                    jumpCount++;
                }
                coyoteCounter = 0;
                jumpBufferCounter = 0;
            }
        }

        if (Input.GetButtonUp("Jump") && !IsGrounded && rb.linearVelocityY > 0)
        {
            rb.linearVelocityY *= jumpCutMultiplier;
        }
        if (coyoteCounter <= 0 && jumpCount == 0) jumpCount = 1;

        if (IsGrounded)
        {
            animator.SetBool("jump", false);
            animator.SetBool("falling", false);
            jumpCount = 0;
        }
        else
        {
            animator.SetBool("falling", true);
        }
    }

    private void Attack()
    {
        if (Input.GetButtonDown("Attack1")&& IsGrounded)
        {
            isHardWeapon = false;
            rb.linearVelocityX = 0;
            canMove = false;
            canAttack = false;
            TimerPas = 0;
            comboCount = Mathf.Clamp(comboCount + 1, 0, 2);
            AudioManager.instance.PlaySfx(comboCount == 1 ? attack1Sound : attack2Sound);

            animator.SetInteger("Combo", comboCount);
        }
    }

    public void finishAttack1()
    {
        if (comboCount <= 1)
        {
            comboCount = 0;
            animator.SetInteger("Combo", comboCount);
            // canMove = true;
            CanMove(true);
        }
    }    
    public void finishAttack2()
    {
        comboCount = 0;
        animator.SetInteger("Combo", comboCount);
        //canMove =  true;
        CanMove(true);
    }
    
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {

            print("Golpeado a enemigo");

            Vector3 direccion = (transform.position - other.transform.position).normalized;
            if (isHardWeapon)
            {
                other.gameObject.GetComponent<EnemyController>().GetDamage(GameManager.instance.gameData.Dmg*2);
                other.gameObject.GetComponent<EnemyController>().GetHit(-direccion);
            }
            else
            {
                other.gameObject.GetComponent<EnemyController>().GetDamage(GameManager.instance.gameData.Dmg);
                other.gameObject.GetComponent<EnemyController>().GetHit(-direccion);
            }  
        }
    }

    public void GetDamage(float damage)
    {
            GameManager.instance.gameData.Life -= damage;
            lvlManager.UpdateLifeBar();
            print(damage+" le queda : "+GameManager.instance.gameData.Life);
            if (GameManager.instance.gameData.Life <= 0 && !GameManager.instance.gameData.IsDeath)
            {
                print("GameOver");
                animator.SetTrigger("Die");
                
            rb.bodyType = RigidbodyType2D.Static;

            AudioManager.instance.PlaySfx(deathSound);
            GameManager.instance.gameData.IsDeath = true;
                rb.linearVelocityX = 0;
                GameObject.Find("LvlManager").GetComponent<LvlManager>().gameOver();
            //Destroy(gameObject);
        }
            else if(GameManager.instance.gameData.Life > 0)
            {
                animator.SetTrigger("Hit");
            AudioManager.instance.PlaySfx(hurtSound);
            comboCount = 0;
                incokeInmunity();
                animator.SetInteger("Combo", comboCount);
            }
    }



    public void dash()
    {
        if (Input.GetButtonDown("Dash"))
        {
            CanDash = false;
            StartCoroutine(Dash());
            rb.AddForce(transform.right*dashForce,ForceMode2D.Impulse); 
            print(TrailDash == null);
            animator.SetTrigger("Dash");
            AudioManager.instance.PlaySfx(dashSound);
            StartCoroutine(dashColdTime());
        }
    }


    IEnumerator Dash()
    {
        IsDashing = true;
        TrailDash.emitting = true;
        yield return new WaitForSeconds(0.5f);
        TrailDash.emitting = false;
        IsDashing = false;
    }

    private void Footsteps()
    {
        if (!IsGrounded || !canMove || Mathf.Abs(rb.linearVelocityX) < 0.5f)
        {
            stepTimer = 0;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0 && stepSounds.Length > 0)
        {
            AudioManager.instance.PlaySfx(stepSounds[UnityEngine.Random.Range(0, stepSounds.Length)]);
            stepTimer = stepInterval;
        }
    }

    public void CanMove(bool _canMove = true)
    {
        canMove = _canMove;
    }
}
