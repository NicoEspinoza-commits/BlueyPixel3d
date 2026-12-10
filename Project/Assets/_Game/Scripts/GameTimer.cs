using TMPro;
using UnityEngine;

// Temporizador: suma el tiempo cada frame y lo muestra en pantalla.
public class GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    public float ElapsedTime { get; private set; }
    private bool running = true;

    private void Update()
    {
        if (!running) return;

        ElapsedTime += Time.deltaTime;
        timerText.text = "Tiempo: " + FormatTime(ElapsedTime);
    }

    // Se llama al terminar el juego para congelar el tiempo
    public void StopTimer()
    {
        running = false;
    }

    // Convierte segundos a formato mm:ss
    public static string FormatTime(float seconds)
    {
        int min = (int)(seconds / 60);
        int sec = (int)(seconds % 60);
        return min.ToString("00") + ":" + sec.ToString("00");
    }
}
