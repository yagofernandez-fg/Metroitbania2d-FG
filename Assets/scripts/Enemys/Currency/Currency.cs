using System.Collections;
using UnityEngine;

public class Currency : MonoBehaviour
{
    [SerializeField] private float flyDuration = 0.5f;
    [SerializeField] private int currencyValue = 1;

    [SerializeField] private float min = 0.5f;
    [SerializeField] private float max = 2f;
    [SerializeField] private float velo = 2f;

    [SerializeField] private AudioClip getCoin;

    private bool IsOsciling = true;
    private Vector3 posicionInicial;

    private static RectTransform currencyIcon;
    private static Camera cam;

    void Start()
    {
        posicionInicial = transform.position;

        currencyIcon = GameObject.Find("Currency").GetComponent<RectTransform>();
        cam = Camera.main;
    }

    void Update()
    {
        if (!IsOsciling) return;

        if (transform.position.y >= posicionInicial.y + max) velo = -Mathf.Abs(velo);
        else if (transform.position.y <= posicionInicial.y - min) velo = Mathf.Abs(velo);

        transform.position += Vector3.up * velo * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        AudioManager.instance.PlaySfx(getCoin,0.5f);
        IsOsciling = false;
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(GetCoin());
    }

    private Vector3 GetTargetWorldPos()
    {
        Vector3 screenPos = currencyIcon.position;
        screenPos.z = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector3 world = cam.ScreenToWorldPoint(screenPos);// :) increible
        world.z = transform.position.z;
        return world;
    }

    private IEnumerator GetCoin()
    {
        Vector3 startPos = transform.position;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / flyDuration;
            float eased = t * t;

            transform.position = Vector3.Lerp(startPos, GetTargetWorldPos(), eased);
            yield return null;
        }

        CollectCoin();
    }

    private void CollectCoin()
    {
        GameManager.instance.gameData.Currency += currencyValue;
        GameObject.Find("LvlManager").GetComponent<LvlManager>().UpdateCurrencyCount();
        Destroy(gameObject);
    }
}