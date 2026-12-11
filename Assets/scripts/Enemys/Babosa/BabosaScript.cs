using UnityEngine;

public class BabosaScript : EnemyController
{
    [SerializeField] private float force;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }

    protected override void Attack()
    {
        if (!GameManager.instance.gameData.IsDeath)
        {
            rb.AddForce((transform.forward + Vector3.up) * force, (ForceMode2D)ForceMode.Impulse);
            anim.SetTrigger("attack");
            
        }
    }
}
