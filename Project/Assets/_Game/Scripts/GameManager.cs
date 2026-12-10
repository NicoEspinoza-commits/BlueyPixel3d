using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla las monedas, la victoria y la derrota.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // "static": se conservan al cambiar de escena (para mostrarlos en GameOver)
    public static int FinalCoins;
    public static float FinalTime;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private GameObject winPanel;          // panel oculto hasta ganar
    [SerializeField] private TextMeshProUGUI winText;

    [Header("Referencias")]
    [SerializeField] private GameTimer timer;
    [SerializeField] private PlayerController player;
    [SerializeField] private string gameOverScene = "GameOver";

    public int CollectedCoins { get; private set; }
    private int totalCoins;
    private bool gameEnded;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Cuenta automáticamente todas las monedas del nivel
        totalCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        winPanel.SetActive(false);
        UpdateCoinText();
    }

    public void CollectCoin()
    {
        CollectedCoins++;
        UpdateCoinText();

        // Condición de victoria: recogió todas las monedas
        if (CollectedCoins >= totalCoins)
            WinGame();
    }

    private void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        timer.StopTimer();
        player.StopPlayer();
        winText.text = "¡Ganaste!\nMonedas recolectadas: " + CollectedCoins +
                       "\nTiempo: " + GameTimer.FormatTime(timer.ElapsedTime);
        winPanel.SetActive(true); // se activa el mensaje por código
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        timer.StopTimer();
        FinalCoins = CollectedCoins;
        FinalTime = timer.ElapsedTime;
        SceneManager.LoadScene(gameOverScene);
    }

    private void UpdateCoinText()
    {
        coinText.text = "Monedas: " + CollectedCoins + " / " + totalCoins;
    }
}
