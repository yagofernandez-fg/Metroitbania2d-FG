using UnityEngine;

public class StartFigth : MonoBehaviour
{
    [SerializeField] private rayoLaserBoss boss;
    [SerializeField] private AudioClip BossMusic;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.instance.PlayMusic(BossMusic, false, 1f, 0.6f);
            boss.StartFight();
            Destroy(gameObject);
        }
    }
}
