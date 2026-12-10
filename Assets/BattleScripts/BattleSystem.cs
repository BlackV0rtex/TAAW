using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleSystem : MonoBehaviour
{
    [Header("Пул вопросов")]
    public QuestionPool questionPool;

    [Header("Таймер")]
    public float timePerQuestion = 30f;

    [Header("Настройки боя")]
    public int playerMaxHP = 100;
    public int enemyMaxHP = 50;

    [Header("Урон")]
    public int damageToEnemy = 10;

    [Header("Ссылки")]
    public BattleUI ui;
    
    [Header("Визуальные эффекты (Назначаются кодом или в инспекторе)")]
    public BattleVisualEffects playerVisuals;
    public BattleVisualEffects enemyVisuals;

    public event Action OnBattleWon;
    public event Action OnBattleLost;

    private int playerHP;
    private int enemyHP;
    private float timer;
    private bool waitingForAnswer;
    private QuestionData currentQuestion;
    private EnemyType currentEnemyType;
    private int currentDifficulty = 1;
    private int currentEnemyDamageOnTimeout = 10;
    private bool useGenerator = false;

    private readonly HashSet<QuestionData> usedQuestions = new HashSet<QuestionData>();
    private readonly List<string> recentQuestionTexts = new List<string>();

    public void BeginBattle(
        EnemyType enemyType,
        int difficulty,
        int enemyHPOverride = -1,
        int enemyDamageOnTimeout = 10,
        bool useGenerator = false,
        int playerCurrentHP = -1,
        BattleVisualEffects enemyVisuals = null)
    {
        Debug.Log("4. BattleSystem.BeginBattle запущен");

        if (enemyVisuals != null) this.enemyVisuals = enemyVisuals;

        currentEnemyType = enemyType;
        currentDifficulty = difficulty;
        currentEnemyDamageOnTimeout = enemyDamageOnTimeout;
        this.useGenerator = useGenerator;

        enemyHP = enemyHPOverride > 0 ? enemyHPOverride : enemyMaxHP;
        playerHP = playerCurrentHP > 0 ? playerCurrentHP : playerMaxHP;

        usedQuestions.Clear();
        recentQuestionTexts.Clear();

        Debug.Log("5. Вызываю ui.Show()");
        if (ui != null)
        {
            ui.Show();
            ui.UpdateHP(playerHP, enemyHP);
        }
        else
        {
            Debug.LogError("ОШИБКА: В BattleSystem не назначен UI!");
        }

        NextQuestion();
    }

    private void Update()
    {
        if (!waitingForAnswer) return;

        timer -= Time.deltaTime;
        if (ui != null) ui.UpdateTimer(timer, timePerQuestion);

        if (timer <= 0f)
        {
            waitingForAnswer = false;
            StartCoroutine(WrongAnswerSequence());
        }
    }

    private void NextQuestion()
    {
        currentQuestion = useGenerator ? GenerateUniqueQuestion() : PickQuestionFromPool();
        if (ui != null) ui.DisplayQuestion(currentQuestion);
        timer = timePerQuestion;
        waitingForAnswer = true;
    }

    public void OnAnswerSelected(int index)
    {
        if (!waitingForAnswer) return;
        waitingForAnswer = false;

        if (index == currentQuestion.correctAnswerIndex)
            StartCoroutine(CorrectAnswerSequence());
        else
            StartCoroutine(WrongAnswerSequence());
    }

    private IEnumerator CorrectAnswerSequence()
    {
        if (playerVisuals != null) yield return StartCoroutine(playerVisuals.PlayAttack());
        
        enemyHP -= damageToEnemy;
        if (ui != null) ui.UpdateHP(playerHP, enemyHP);

        if (enemyVisuals != null) yield return StartCoroutine(enemyVisuals.PlayHit());

        if (enemyHP <= 0)
        {
            yield return new WaitForSeconds(0.5f);
            if (ui != null) ui.Hide();
            OnBattleWon?.Invoke();
        }
        else
        {
            NextQuestion();
        }
    }

    private IEnumerator WrongAnswerSequence()
    {
        if (enemyVisuals != null) yield return StartCoroutine(enemyVisuals.PlayAttack());

        playerHP -= currentEnemyDamageOnTimeout;
        if (playerHP < 0) playerHP = 0;
        if (ui != null) ui.UpdateHP(playerHP, enemyHP);

        if (playerVisuals != null) yield return StartCoroutine(playerVisuals.PlayHit());

        if (playerHP <= 0)
        {
            yield return new WaitForSeconds(0.5f);
            if (ui != null) ui.Hide();
            OnBattleLost?.Invoke();
        }
        else
        {
            NextQuestion();
        }
    }

    private QuestionData GenerateUniqueQuestion()
    {
        for (int i = 0; i < 10; i++)
        {
            var q = MathQuestionGenerator.Generate(currentDifficulty);
            if (!recentQuestionTexts.Contains(q.questionText))
            {
                recentQuestionTexts.Add(q.questionText);
                if (recentQuestionTexts.Count > 20) recentQuestionTexts.RemoveAt(0);
                return q;
            }
        }
        return MathQuestionGenerator.Generate(currentDifficulty);
    }

    private QuestionData PickQuestionFromPool()
    {
        if (questionPool == null || questionPool.questions.Count == 0)
            return MathQuestionGenerator.Generate(currentDifficulty);

        var candidates = questionPool.questions.FindAll(q =>
            (q.enemyType == currentEnemyType || q.enemyType == EnemyType.Any) &&
            q.difficulty <= currentDifficulty &&
            !usedQuestions.Contains(q));

        if (candidates.Count == 0)
        {
            usedQuestions.Clear();
            candidates = questionPool.questions;
        }

        var chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        usedQuestions.Add(chosen);
        return chosen;
    }
}