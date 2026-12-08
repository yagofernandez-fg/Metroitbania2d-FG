using System;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float ImpulseForce;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float dmg;
    private Collider2D collider;
    private bool IsInAir = false;
    
    private Transform player;
    [Header("Sonidos")]
    [SerializeField] private AudioClip launchSound;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        collider = gameObject.GetComponent<Collider2D>();
        Destroy(this.gameObject, 3);
        
        //if (transform.position.x <= player.position.x)
        //{
        //    derecha = -1;
        //}
    }

    private void FixedUpdate()
    {
        if (!IsInAir) return;
        
        // Quaternion rot = Quaternion.FromToRotation(-Vector3.right,rb.linearVelocity.normalized );
        // transform.rotation = transform.rotation*rot;

        float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + 180f);
    }

    public void ImpulseProjectile(Transform PlayerTransform)
    {
        AudioManager.instance.PlaySfx(launchSound);
        IsInAir = true;
        player = PlayerTransform;
        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y + 1,
            transform.position.z
        );
        Vector3 dir = (targetPosition - transform.position).normalized;
        
        rb.AddForce(dir * ImpulseForce);
        
        
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angle-180);
    }

    public void ImpulseProjectile()
    {
        IsInAir = true;

        AudioManager.instance.PlaySfx(launchSound);
        rb.AddForce(transform.right * ImpulseForce);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PJController>().GetDamage(dmg);
            Destroy(gameObject);
        }

        if (other.gameObject.tag == "ground")
        {
            IsInAir = false;
            rb.linearVelocity = Vector2.zero;
            collider.enabled = false;
            rb.bodyType = RigidbodyType2D.Static;
        }
        
    }
}
