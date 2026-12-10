using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("HUD (во время боя)")]
    public TMP_Text hudHPText;
    public TMP_Text hudScoreText;
    public TMP_Text hudBestText;
    public TMP_Text hudDifficultyText;

    [Header("Экран Game Over")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverScoreText;
    public TMP_Text gameOverBestText;
    public Button returnToMenuButton;
    public Button restartButton;

    private EndlessManager manager;

    private void Awake()
    {
        manager = FindAnyObjectByType<EndlessManager>();

        if (returnToMenuButton != null)
            returnToMenuButton.onClick.AddListener(() => manager.ReturnToMainMenu());
        if (restartButton != null)
            restartButton.onClick.AddListener(() => manager.RestartEndless());

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void UpdateHUD(int hp, int wins, int best, int difficulty)
    {
        if (hudHPText != null) hudHPText.text = $"HP: {hp}";
        if (hudScoreText != null) hudScoreText.text = $"Побед: {wins}";
        if (hudBestText != null) hudBestText.text = $"Рекорд: {best}";
        if (hudDifficultyText != null) hudDifficultyText.text = $"Сложность: {difficulty}";
    }

    public void ShowGameOver(int wins, int best)
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverScoreText != null) gameOverScoreText.text = $"Твой результат: {wins}";
        if (gameOverBestText != null) gameOverBestText.text = $"Рекорд: {best}";
    }
}