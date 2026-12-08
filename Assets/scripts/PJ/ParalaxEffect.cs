using UnityEngine;

public class ParalaxEffect : MonoBehaviour
{
    private Transform cameraTransform;
    private Vector3 startPosition;
    private Vector3 startCameraPosition;

    [SerializeField] private float porcentaje = 0.5f;    
    [SerializeField] private float alturaLimite = 10f;   

    [SerializeField, Range(0f, 1f)] private float seguimientoSobreLimite = 1f;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        startPosition = transform.position;
        startCameraPosition = cameraTransform.position;
    }

    public void UpdateParalaxEffect()
    {
        Vector3 camPos = cameraTransform.position;

        float offsetX = (camPos.x - startCameraPosition.x) * porcentaje;

        float tramoParalax = Mathf.Min(camPos.y, alturaLimite) - startCameraPosition.y;
        float tramoSobreLimite = Mathf.Max(0f, camPos.y - alturaLimite);
        float offsetY = tramoParalax * porcentaje + tramoSobreLimite * seguimientoSobreLimite;

        transform.position = new Vector3(
            startPosition.x + offsetX,
            startPosition.y + offsetY,
            startPosition.z
        );
    }
}