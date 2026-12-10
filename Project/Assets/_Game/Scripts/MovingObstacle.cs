using UnityEngine;

// Obstáculo que se mueve de ida y vuelta (empuja al jugador).
[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 moveOffset = new Vector3(3f, 0f, 0f); // hasta dónde se mueve
    [SerializeField] private float speed = 1f;

    private Rigidbody rb;
    private Vector3 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // PingPong va de 0 a 1 y vuelve; lo usamos para ir de -offset a +offset
        float t = Mathf.PingPong(Time.time * speed, 1f) * 2f - 1f;
        rb.MovePosition(startPosition + moveOffset * t);
    }
}
