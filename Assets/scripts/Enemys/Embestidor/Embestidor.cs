using System.Collections;
using UnityEngine;

public class Embestidor : EnemyController
{
    [Header("Embestida")]
    [SerializeField] private float windupTime = 0.6f;       
    [SerializeField] private float chargeSpeed = 12f;       
    [SerializeField] private float chargeDuration = 0.8f;   
    [SerializeField] private float recoveryTime = 1f;       
    [SerializeField] private float wallCheckDistance = 0.6f;      

    private bool isCharging = false;
    private bool isHitWall = false;
    protected override void ChasePlayer()
    {
        if (PlayerTransform == null) return;
        if (IsDead || IsKnockback || isCharging) return;

        StartCoroutine(ChargeRoutine());
    }

    private IEnumerator ChargeRoutine()
    {
        isHitWall = false;
        isCharging = true;

        float dir = PlayerTransform.position.x < transform.position.x ? -1f : 1f;
        transform.eulerAngles = dir < 0 ? Vector3.zero : new Vector3(0, 180, 0);

        rb.linearVelocityX = 0;
        anim.SetBool("run", false);
        yield return new WaitForSeconds(windupTime);

        float t = 0f;
        while (t < chargeDuration)
        {
            if (IsDead) break;
            if (IsKnockback) break;
            if (isHitWall) break;

            rb.linearVelocityX = dir * chargeSpeed;
            anim.SetBool("Attack", true);  

            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocityX = 0;
        anim.SetBool("Attack", false);

        t = 0f;
        while (t < recoveryTime)
        {
            if (IsDead) yield break;
            t += Time.deltaTime;
            yield return null;
        }

        isCharging = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.gameObject.tag == "Muro")// pegado con la pared
        {
            isHitWall = true;
        }
    }
}