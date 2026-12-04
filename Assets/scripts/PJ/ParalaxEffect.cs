using UnityEngine;

public class ParalaxEffect : MonoBehaviour
{
    private Transform cameraTransform;
    [SerializeField] private float porcentaje;
    private Vector3 previosPosition;

    [SerializeField] private float yMin; // hasta donde puede bajar
    [SerializeField] private float yMax; // hasta donde puede subir

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        previosPosition = cameraTransform.position; // evita el salto del primer frame
    }

    public void UpdateParalaxEffect()
    {
        Vector3 deltaPosition = cameraTransform.position - previosPosition;

        transform.Translate(deltaPosition * porcentaje, Space.World);

        float clampedY = Mathf.Clamp(transform.position.y, yMin, yMax);
        transform.position = new Vector3(transform.position.x, clampedY, 0);

        previosPosition = cameraTransform.position;
    }
}