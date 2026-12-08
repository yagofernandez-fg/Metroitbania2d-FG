using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class StartBoss2 : MonoBehaviour
{

    [SerializeField] private Light2D[] lights;
    [SerializeField] private GameObject[] plataformsToLeave;
    public static Action OnCombatStart;
    [SerializeField] private GameObject DashGemaPrefab;
    [SerializeField] private GameObject GemaSpawnPoint;
    [SerializeField] private AudioClip BossMusic;
    [SerializeField] private AudioClip NormalMusic;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BossController.OnBossDefeated += defeatBoss;
     if (GameManager.instance.gameData.Boss2D)
        {
           StartCoroutine(EncenderLuz(true));
           StartCoroutine(DisplayPlataforms());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!GameManager.instance.gameData.Boss2D)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                AudioManager.instance.PlayMusic(BossMusic, false, 1f, 0.3f);
                StartCoroutine(EncenderLuz(true));
                OnCombatStart?.Invoke();
            }
        }
    }
    private void defeatBoss()
    {
        StartCoroutine(DisplayPlataforms());
        AudioManager.instance.StopMusic();
        AudioManager.instance.PlayMusic(NormalMusic, true, 1f, 0.3f);
        Instantiate(DashGemaPrefab, GemaSpawnPoint.transform.position, Quaternion.identity);
    }

    IEnumerator DisplayPlataforms()
    {
        foreach (var plataform in plataformsToLeave)
        {
            float elapsedTime = 0f;
            Vector3 targetPos = new Vector3(plataform.transform.position.x-2, plataform.transform.position.y, plataform.transform.position.z);
            while (elapsedTime < 1f)
            {
                plataform.transform.position = Vector3.Lerp(plataform.transform.position, targetPos, elapsedTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            plataform.transform.position = targetPos;
            yield return new WaitForSeconds(0.5f);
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

    private void OnDisable()
    {
            BossController.OnBossDefeated -= defeatBoss;
    }
}
