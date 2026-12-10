using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndlessManager : MonoBehaviour
{
    [Header("Ссылки")]
    public BattleSystem battleSystem;
    public GameOverUI gameOverUI;

    [Header("Настройки режима")]
    public int startingPlayerHP = 100;
    public int hpRestorePerWin = 20;

    [Header("Сложность")]
    public int winsPerDifficultyStep = 2;
    public int maxDifficulty = 5;

    [Header("Враг")]
    public int baseEnemyHP = 20;
    public int enemyHPPerDifficulty = 15;
    public int baseEnemyDamage = 5;
    public int enemyDamagePerDifficulty = 5;

    [Header("PlayerPrefs")]
    public string bestScoreKey = "EndlessBestScore";

    [Header("Сцены")]
    [Tooltip("Точное имя сцены, куда мы вернемся при нажатии 'В меню'")]
    public string mainSceneName = "BaseScene"; // ВПИШИ СЮДА ИМЯ ТВОЕЙ ОСНОВНОЙ СЦЕНЫ!

    private int currentHP;
    private int wins;
    private int bestScore;

    public int CurrentHP => currentHP;
    public int Wins => wins;
    public int BestScore => bestScore;

    private void Awake()
    {
        bestScore = PlayerPrefs.GetInt(bestScoreKey, 0);
        currentHP = startingPlayerHP;
        wins = 0;
    }

    private void OnEnable()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleWon += HandleVictory;
            battleSystem.OnBattleLost += HandleDefeat;
        }
    }

    private void OnDisable()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleWon -= HandleVictory;
            battleSystem.OnBattleLost -= HandleDefeat;
        }
    }

    private void Start()
    {
        StartNextBattle();
    }

    private int CurrentDifficulty =>
        Mathf.Clamp(1 + wins / Mathf.Max(1, winsPerDifficultyStep), 1, maxDifficulty);

    private void StartNextBattle()
    {
        int diff = CurrentDifficulty;
        int enemyHP = baseEnemyHP + (diff - 1) * enemyHPPerDifficulty;
        int enemyDmg = baseEnemyDamage + (diff - 1) * enemyDamagePerDifficulty;

        battleSystem.BeginBattle(
            enemyType: EnemyType.Any,
            difficulty: diff,
            enemyHPOverride: enemyHP,
            enemyDamageOnTimeout: enemyDmg,
            useGenerator: true,
            playerCurrentHP: currentHP
        );

        if (gameOverUI != null)
            gameOverUI.UpdateHUD(currentHP, wins, bestScore, diff);
    }

    private void HandleVictory()
    {
        wins++;
        currentHP = Mathf.Min(currentHP + hpRestorePerWin, startingPlayerHP);

        if (wins > bestScore)
        {
            bestScore = wins;
            PlayerPrefs.SetInt(bestScoreKey, bestScore);
            PlayerPrefs.Save();
        }

        if (gameOverUI != null)
            gameOverUI.UpdateHUD(currentHP, wins, bestScore, CurrentDifficulty);
            
        StartNextBattle();
    }

    private void HandleDefeat()
    {
        if (gameOverUI != null)
            gameOverUI.ShowGameOver(wins, bestScore);
    }

    public void ReturnToMainMenu()
    {
        StartCoroutine(FadeAndLoadScene(mainSceneName));
    }

    public void RestartEndless()
    {
        StartCoroutine(FadeAndLoadScene(SceneManager.GetActiveScene().name));
    }

    // ЕДИНСТВЕННЫЙ метод для плавной загрузки сцены
    private IEnumerator FadeAndLoadScene(string sceneName)
    {
        if (ScreenFader.Instance != null)
            yield return StartCoroutine(ScreenFader.Instance.FadeOut(0.5f));

        SceneManager.LoadScene(sceneName);
        // ScreenFader сам сделает FadeIn при загрузке новой сцены
    }
}