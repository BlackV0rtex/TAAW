using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel; // Панель меню паузы

    private bool isPaused = false;

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        // По нажатию Escape ставим/снимаем паузу
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; // Останавливаем время (замирает физика и анимации)
        Debug.Log("Игра на паузе");
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; // Возвращаем время
        Debug.Log("Игра продолжается");
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f; // ОБЯЗАТЕЛЬНО сбрасываем время перед сменой сцены!
        SceneManager.LoadScene("MainMenu"); // Укажи точное имя твоей сцены меню
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}