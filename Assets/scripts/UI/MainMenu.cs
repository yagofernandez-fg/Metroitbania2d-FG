using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioClip MenuMusic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.instance.PlayMusic(MenuMusic, true, 1f, 0.3f);
    }

}
