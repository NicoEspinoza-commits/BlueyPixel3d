using UnityEngine;

// Obstáculo mortal: si el jugador choca contra él, pierde.
// Se usa en la barra giratoria (escenario 1) y en los pilares (escenario 2).
public class DeadlyObstacle : MonoBehaviour
{
    // Se llama cuando un collider sólido choca con este objeto
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            GameManager.Instance.LoseGame();
    }
}
