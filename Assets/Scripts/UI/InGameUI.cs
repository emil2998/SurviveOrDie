using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private GameObject inGamePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject deathPanel;
    private bool isGamePaused;
    [SerializeField] private Button mainMenuDeadBtn;
    [SerializeField] private Button mainMenuPauseBtn;
    [SerializeField] private TMP_Text pauseInfoText;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private GameObject crosshairNormal;
    [SerializeField] private GameObject crosshairZoomed;
    [SerializeField] private EnemySpawner enemySpawner;
    private void Start()
    {
        pauseInfoText.text = "Press P to pause game.";
        inGamePanel.SetActive(true);
        pausePanel.SetActive(false);
        isGamePaused = false;
    }

    private void Update()
    {
        if (mouseLook.IsAiming && !isGamePaused)
        {
            crosshairZoomed.SetActive(true);
            crosshairNormal.SetActive(false);
        }
        else
        {
            crosshairZoomed.SetActive(false);
            crosshairNormal.SetActive(true);
        }
    }

    public void PlayerDead()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.Confined;
        inGamePanel.SetActive(false);
        pausePanel.SetActive(false);
        deathPanel.SetActive(true);
        deathText.text = "You died! \n Waves survived: " + enemySpawner.GetCurrentWaveNumber().ToString();
    }

    public void PlayerPauseInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
          PauseUnpause();
        }
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    private void PauseUnpause()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused) { Time.timeScale = 0f; 
        pauseInfoText.text = string.Empty;
            pausePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.Confined;

        }
        else {  Time.timeScale = 1f;
            pauseInfoText.text = "Press P to pause game.";
            pausePanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
