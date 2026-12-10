using UnityEngine;

// Hace girar un objeto constantemente. Se usa en las monedas y en la barra giratoria.
public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f); // grados por segundo en cada eje

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
    }
}
