using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PJController>().GetDamage(damage);
        }
    }
}
