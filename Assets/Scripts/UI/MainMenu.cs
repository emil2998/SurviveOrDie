using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playBtn;
    [SerializeField] private Button creditsBtn;
    [SerializeField] private Button exitBtn;
    [SerializeField] private Button returnBtn;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    private void OnEnable()
    {
        playBtn.onClick.AddListener(Play);
        creditsBtn.onClick.AddListener(Credits);
        exitBtn.onClick.AddListener(Exit);
        returnBtn.onClick.AddListener(ReturnToMainMenu);

        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    private void Play()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1.0f;
    }

    private void Credits()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    private void ReturnToMainMenu()
    {
        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    private void Exit()
    {
        Application.Quit();
    }

    private void OnDisable()
    {
        playBtn.onClick.RemoveListener(Play);
        creditsBtn.onClick.RemoveListener(Credits);
        exitBtn.onClick.RemoveListener(Exit);
        returnBtn.onClick.RemoveListener(ReturnToMainMenu);
    }
}
