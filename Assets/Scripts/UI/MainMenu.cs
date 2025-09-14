using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playBtn;
    [SerializeField] private Button creditsBtn;
    [SerializeField] private Button optionsBtn;
    [SerializeField] private Button exitBtn;
    [SerializeField] private Button returnBtn;
    [SerializeField] private Button returnOptionsBtn;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject optionsPanel;

    private void OnEnable()
    {
        playBtn.onClick.AddListener(Play);
        creditsBtn.onClick.AddListener(Credits);
        optionsBtn.onClick.AddListener(Options);
        exitBtn.onClick.AddListener(Exit);
        returnBtn.onClick.AddListener(ReturnToMainMenu);
        returnOptionsBtn.onClick.AddListener(ReturnToMainMenu);

        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    private void Options()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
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
        optionsPanel.SetActive(false);
    }

    private void Exit()
    {
        Application.Quit();
    }

}
