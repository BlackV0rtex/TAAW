using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Панели UI")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("Сцены")]
    public string endlessSceneName = "EndlessScene";

    private PlayerController playerController;
    private Rigidbody2D playerRb;

    private void Start()
    {
        // Находим игрока на сцене
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerController = playerObj.GetComponent<PlayerController>();
            playerRb = playerObj.GetComponent<Rigidbody2D>();
        }

        // Проверяем, нужно ли открыть меню при загрузке (например, при возврате из бесконечного режима)
        if (GameState.OpenMenuOnLoad)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            GameState.OpenMenuOnLoad = false;
            DisablePlayerControl();
        }
        else
        {
            // Если меню изначально открыто (как в стартовой сцене), блокируем игрока
            if (mainMenuPanel != null && mainMenuPanel.activeSelf)
            {
                DisablePlayerControl();
            }
        }
    }

    // --- Кнопка "Играть" ---
    public void StartGame()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        EnablePlayerControl(); // Включаем управление
    }

    // --- Кнопка "Настройки" ---
    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
    }

    // --- Кнопка "Закрыть настройки" ---
    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    // --- Кнопка "Бесконечный режим" ---
    public void StartEndlessMode()
    {
        SceneManager.LoadScene(endlessSceneName);
    }

    // --- Кнопка "Выйти" ---
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // --- Вспомогательные методы для управления игроком ---

    private void DisablePlayerControl()
    {
        if (playerController != null) playerController.enabled = false;
        
        // Останавливаем физику, чтобы игрок не падал сквозь землю, пока мы в меню
        if (playerRb != null) 
        {
            playerRb.linearVelocity = Vector2.zero; 
        }
    }

    private void EnablePlayerControl()
    {
        if (playerController != null) playerController.enabled = true;
    }
}