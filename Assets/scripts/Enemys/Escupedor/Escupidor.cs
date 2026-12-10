using System.Collections;
using UnityEngine;

public class Escupidor : MonoBehaviour
{

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackCooldown = 1f;
    

    private bool InRange = false;
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(Escupir());
    }

    IEnumerator Escupir()
    {
        while (true)
        {
            if (InRange)
            {
                anim.SetTrigger("Attack");
                Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
                yield return new WaitForSeconds(attackCooldown);
            }
            yield return null;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag=="Player")
        {
            InRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            InRange = false;
        }
    }
}
