using UnityEngine;

// La cámara sigue al jugador manteniendo siempre la misma distancia (offset).
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -8f);
    [SerializeField] private float smoothSpeed = 6f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 goal = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, goal, smoothSpeed * Time.deltaTime);
    }
}
