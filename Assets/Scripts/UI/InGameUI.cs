using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private GameObject inGamePanel;
    [SerializeField] private GameObject pausePanel;
    private bool isGamePaused;
    [SerializeField] private Button mainMenuBtn;
    [SerializeField] private TMP_Text pauseInfoText;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private GameObject crosshairNormal;
    [SerializeField] private GameObject crosshairZoomed;
    private void Start()
    {
        pauseInfoText.text = "Press P to pause game.";
        inGamePanel.SetActive(true);
        pausePanel.SetActive(false);
        isGamePaused = false;
    }

    private void OnEnable()
    {
        mainMenuBtn.onClick.AddListener(ReturnToMainMenu);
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

    public void PlayerPauseInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
          PauseUnpause();
        }
    }
    private void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    private void PauseUnpause()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused) { Time.timeScale = 0f; 
        pauseInfoText.text = string.Empty;
            pausePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;

        }
        else {  Time.timeScale = 1f;
            pauseInfoText.text = "Press P to pause game.";
            pausePanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void OnDisable()
    {
        mainMenuBtn.onClick.RemoveListener(ReturnToMainMenu);
    }
}
