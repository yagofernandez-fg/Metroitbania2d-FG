using UnityEngine;

public class StartFigth : MonoBehaviour
{
    [SerializeField] private rayoLaserBoss boss;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            boss.StartFight();
            Destroy(gameObject);
        }
    }
}
