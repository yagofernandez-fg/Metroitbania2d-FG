using UnityEngine;

public class Lantern : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private GameObject PJ;

    [Header("Seguimiento")]
    [SerializeField] private float speed = 3f;          
    [SerializeField] private float height = 2f;         

    [Header("Flotación")]
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobFrequency = 2f;   

    private float angle;
    private bool playerHasIt=false;


    void Start()
    {
        angle = Random.Range(0f, 360f);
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
        }
    }
}