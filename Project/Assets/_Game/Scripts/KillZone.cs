using UnityEngine;

// Zona bajo el nivel: si el jugador cae, pierde.
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.LoseGame();
    }
}
