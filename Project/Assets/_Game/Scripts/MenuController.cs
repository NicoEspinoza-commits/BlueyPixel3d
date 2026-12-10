using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Botones de los menús (MainMenu, panel de victoria y GameOver).
public class MenuController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText; // solo en GameOver (puede quedar vacío)
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float clickDelay = 0.2f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (resultText != null)
            resultText.text = "Game Over\nMonedas: " + GameManager.FinalCoins +
                              "\nTiempo: " + GameTimer.FormatTime(GameManager.FinalTime);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadAfterClick(sceneName));
    }

    public void QuitGame()
    {
        audioSource.PlayOneShot(clickSound);
        Application.Quit();
    }

    private IEnumerator LoadAfterClick(string sceneName)
    {
        audioSource.PlayOneShot(clickSound);
        yield return new WaitForSeconds(clickDelay);
        SceneManager.LoadScene(sceneName);
    }
}
