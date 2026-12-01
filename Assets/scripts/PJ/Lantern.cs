using UnityEngine;

public class Lantern : MonoBehaviour
{
    [Header("Objetivo")]
    public GameObject PJ;

    [Header("Seguimiento")]
    [SerializeField] private float speed = 2f;          
    [SerializeField] private float height = 2f;         

    [Header("Flotación")]
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobFrequency = 1.5f;   

    private float angle;
    private bool playerHasIt=false;
    [SerializeField] private bool naturalLamp = false;


    void Start()
    {
        angle = Random.Range(0f, 360f);
        if (naturalLamp&&GameManager.instance.gameData.IsLampColected)
        {
            Destroy(this.gameObject);
        }
    }

    void Update()
    {
        if (!playerHasIt) return;
        float bob = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        Vector3 targetPos = PJ.transform.position  + Vector3.up * (height + bob);

        transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerHasIt = true;
            this.gameObject.GetComponent<Collider2D>().enabled = false;
            GameManager.instance.gameData.IsLampColected = true;
        }
    }
}