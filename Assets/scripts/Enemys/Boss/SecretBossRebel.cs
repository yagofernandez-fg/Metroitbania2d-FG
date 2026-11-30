using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SecretBossRebel : RebelSecret
{
    [SerializeField] private Light2D[] lights;
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(EncenderLuz(true));
            if (!GameManager.instance.gameData.Boss1D)
            {
                // bloquer camino asta derrotar al boss
                animator.SetTrigger("Derrumbe");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(EncenderLuz(false));

           
        }
    }

    IEnumerator EncenderLuz(bool ligth)
    {
         foreach (var light in lights)
        {
            light.enabled = ligth;
            yield return new WaitForSeconds(0.5f);
        }   
    }
    private void bossDefited()
    {
        animator.SetTrigger("Explotar");
    }

}
