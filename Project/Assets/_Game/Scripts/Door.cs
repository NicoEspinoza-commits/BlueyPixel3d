using UnityEngine;

// Puerta que bloquea el paso al segundo escenario.
// Se abre (baja) cuando el jugador recogió las monedas necesarias del primer escenario.
public class Door : MonoBehaviour
{
    [SerializeField] private int coinsRequired = 5;
    [SerializeField] private float openDepth = 3.5f;   // cuánto baja la puerta
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private AudioClip openSound;

    private Vector3 closedPosition;
    private bool isOpen;

    private void Start()
    {
        closedPosition = transform.position;
    }

    private void Update()
    {
        if (!isOpen && GameManager.Instance.CollectedCoins >= coinsRequired)
        {
            isOpen = true;
            AudioSource.PlayClipAtPoint(openSound, Camera.main.transform.position);
        }

        if (isOpen)
        {
            Vector3 target = closedPosition + Vector3.down * openDepth;
            transform.position = Vector3.MoveTowards(transform.position, target, openSpeed * Time.deltaTime);
        }
    }
}
