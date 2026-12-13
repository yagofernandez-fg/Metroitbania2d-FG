using UnityEngine;

public class BabosaScript : EnemyController
{
    [SerializeField] private float force = 5f;       
    [SerializeField] private float jumpForce = 5f;   

    private Transform player;
    private bool isJumping;
    private float jumpTime;

    void Start()
    {
        base.Start();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (isJumping) return;

        base.Update();
    }

    protected override void Attack()
    {
        if (isJumping || GameManager.instance.gameData.IsDeath) return;

        jumpTime = Time.time;
        isJumping = true;

        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(direction * force, jumpForce), ForceMode2D.Impulse);

        anim.SetTrigger("attack");
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground") && isJumping && Time.time > jumpTime + 0.2f)
        {
            rb.linearVelocity = Vector2.zero;
            isJumping = false;
        }
    }
}