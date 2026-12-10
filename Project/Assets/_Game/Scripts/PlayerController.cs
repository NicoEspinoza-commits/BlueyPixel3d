using UnityEngine;
using UnityEngine.InputSystem;

// Mueve la bola del jugador con fuerzas físicas y la hace saltar.
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveForce = 12f;   // fuerza para rodar
    [SerializeField] private float jumpForce = 6f;    // impulso del salto
    [SerializeField] private float groundDistance = 0.6f; // distancia del rayo hacia el suelo

    [Header("Audio")]
    [SerializeField] private AudioClip jumpSound;

    private Rigidbody rb;
    private AudioSource audioSource;
    private Vector3 moveInput;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update: leemos el teclado cada frame
    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || !canMove) { moveInput = Vector3.zero; return; }

        float x = 0f, z = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  z -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    z += 1f;
        moveInput = new Vector3(x, 0f, z).normalized;

        if (kb.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            audioSource.PlayOneShot(jumpSound);
        }
    }

    // FixedUpdate: aplicamos la física
    private void FixedUpdate()
    {
        rb.AddForce(moveInput * moveForce);
    }

    // Lanza un rayo hacia abajo para saber si la bola toca el suelo
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundDistance);
    }

    // El GameManager lo llama al ganar para detener al jugador
    public void StopPlayer()
    {
        canMove = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
