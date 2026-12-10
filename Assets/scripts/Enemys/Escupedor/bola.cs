using System.Collections;
using UnityEngine;

public class bola : MonoBehaviour
{
    [SerializeField] private float damage = 3f;
    [SerializeField] private float bounceForce = 4f;
    [SerializeField] private float fadeDuration = 0.6f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false; 
            collision.gameObject.GetComponent<PJController>().GetDamage(damage);
            float dirX = Random.Range(-1f, 1f);
            BounceAndFade(new Vector2(dirX, 1f));
        }
        else if (collision.gameObject.CompareTag("ground"))
        {
            GetComponent<Collider2D>().enabled = false;
            float dirX = Random.Range(-1f, 1f);
            BounceAndFade(new Vector2(dirX, 1f));
        }
    }

    private void BounceAndFade(Vector2 direction)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * bounceForce;   
        rb.angularVelocity = Random.Range(-360f, 360f);

        StartCoroutine(FadeAndDestroy());
    }

    private IEnumerator FadeAndDestroy()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color startColor = sr.color;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

}
