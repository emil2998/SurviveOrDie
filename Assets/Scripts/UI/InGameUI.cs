using System.Collections;
using TMPro;
using Unity.Cinemachine;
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

    [SerializeField] private CinemachineCameraOffset cinemachineCameraOffset;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    private void Start()
    {
        pauseInfoText.text = "PRESS P TO PAUSE GAME.";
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
    private IEnumerator ZoomOutOnDeath(Vector3 targetOffset, float duration)
    {
        Vector3 startOffset = cinemachineCameraOffset.Offset;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            cinemachineCameraOffset.Offset = Vector3.Lerp(startOffset, targetOffset, t);
           
            yield return null;
        }

        cinemachineCameraOffset.Offset = targetOffset;
        Time.timeScale = 0f;
        inGamePanel.SetActive(false);
        pausePanel.SetActive(false);
        deathPanel.SetActive(true);
    }
    public void PlayerDead()
    {
        StartCoroutine(ZoomOutOnDeath(new Vector3(0, 2, -6), 2f));
        Cursor.lockState = CursorLockMode.Confined;  
        deathText.text = "YOU DIED! \n WAVES SURVIVED: " + (enemySpawner.GetCurrentWaveNumber()-1).ToString();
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
            pauseInfoText.text = "PRESS P TO PAUSE GAME.";
            pausePanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
