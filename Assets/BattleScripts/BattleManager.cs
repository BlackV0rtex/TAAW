using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Точки на поле боя")]
    public Transform enemyBattleSpot;
    public Transform playerBattleSpot;
    public Transform playerReturnSpot;

    [Header("Ссылки")]
    public CameraScript cameraScript;
    public BattleSystem battleSystem;

    [Header("Поведение")]
    public bool disablePlayerControlInBattle = true;

    public bool InBattle { get; private set; }

    private GameObject currentEnemy;
    private GameObject currentPlayer;
    private Vector3 playerWorldPosition;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null && battleSystem != null)
            battleSystem.playerVisuals = playerObj.GetComponent<BattleVisualEffects>();
    }

    private void OnEnable()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleWon += OnPlayerVictory;
            battleSystem.OnBattleLost += OnPlayerDefeat;
        }
    }

    private void OnDisable()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleWon -= OnPlayerVictory;
            battleSystem.OnBattleLost -= OnPlayerDefeat;
        }
    }

    public void StartBattle(GameObject enemy, GameObject player)
    {
        if (InBattle || enemy == null || player == null) return;
        StartCoroutine(StartBattleRoutine(enemy, player));
    }

    private IEnumerator StartBattleRoutine(GameObject enemy, GameObject player)
    {
        InBattle = true;
        currentEnemy = enemy;
        currentPlayer = player;
        playerWorldPosition = player.transform.position;

        // 1. ЗАТЕМНЕНИЕ
        if (ScreenFader.Instance != null)
            yield return StartCoroutine(ScreenFader.Instance.FadeOut(0.5f));

        // 2. Телепорт и камеры
        if (enemyBattleSpot != null) enemy.transform.position = enemyBattleSpot.position;
        if (playerBattleSpot != null) player.transform.position = playerBattleSpot.position;

        var world = enemy.GetComponent<EnemyWorld>();
        if (world != null) world.EnterBattle();

        if (disablePlayerControlInBattle)
        {
            var pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = false;
        }

        if (cameraScript != null) cameraScript.SwitchToBattle();

        // 3. Запуск UI боя
        if (battleSystem != null)
        {
            BattleVisualEffects enemyVisuals = enemy.GetComponent<BattleVisualEffects>();
            battleSystem.BeginBattle(
                enemyType: world != null ? world.enemyType : EnemyType.Any,
                difficulty: world != null ? world.difficulty : 1,
                enemyHPOverride: world != null ? world.enemyHP : -1,
                enemyDamageOnTimeout: world != null ? world.damageOnTimeout : 10,
                useGenerator: world != null && world.useGenerator,
                playerCurrentHP: -1,
                enemyVisuals: enemyVisuals
            );
        }

        // 4. ОСВЕТЛЕНИЕ
        if (ScreenFader.Instance != null)
            yield return StartCoroutine(ScreenFader.Instance.FadeIn(0.5f));
    }

    public void OnPlayerVictory() => StartCoroutine(EndBattleRoutine(true));
    public void OnPlayerDefeat() => StartCoroutine(EndBattleRoutine(false));

    private IEnumerator EndBattleRoutine(bool isVictory)
    {
        if (!isVictory)
        {
            if (ScreenFader.Instance != null)
                yield return StartCoroutine(ScreenFader.Instance.FadeOut(0.5f));
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        if (currentEnemy != null) { Destroy(currentEnemy); currentEnemy = null; }

        // 1. ЗАТЕМНЕНИЕ
        if (ScreenFader.Instance != null)
            yield return StartCoroutine(ScreenFader.Instance.FadeOut(0.5f));

        InBattle = false;

        // 2. Возврат игрока
        if (currentPlayer != null)
        {
            if (playerReturnSpot != null) currentPlayer.transform.position = playerReturnSpot.position;
            else currentPlayer.transform.position = playerWorldPosition;

            if (disablePlayerControlInBattle)
            {
                var pc = currentPlayer.GetComponent<PlayerController>();
                if (pc != null) pc.enabled = true;
            }
            currentPlayer = null;
        }

        if (cameraScript != null) cameraScript.SwitchToWorld();

        // 3. ОСВЕТЛЕНИЕ
        if (ScreenFader.Instance != null)
            yield return StartCoroutine(ScreenFader.Instance.FadeIn(0.5f));
    }
}