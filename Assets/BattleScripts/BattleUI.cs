using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class BattleUI : MonoBehaviour
{
    [Header("Панель боя")]
    public GameObject battlePanel;

    [Header("Тексты")]
    public TMP_Text questionText;
    public TMP_Text timerText;
    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;

    [Header("Кнопки ответов (6 штук)")]
    public Button[] answerButtons = new Button[6];
    public TMP_Text[] answerLabels = new TMP_Text[6];

    [Header("Ссылка на боевую систему")]
    public BattleSystem battleSystem;

    private int currentSelectedIndex = 0;

    private void Start()
    {
        if (battlePanel != null) battlePanel.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] == null) continue;

            int idx = i;
            answerButtons[i].onClick.AddListener(() => 
            {
                if (battleSystem != null) battleSystem.OnAnswerSelected(idx);
            });

            var nav = answerButtons[i].navigation;
            nav.mode = Navigation.Mode.None;
            answerButtons[i].navigation = nav;

            var img = answerButtons[i].GetComponent<Image>();
            if (img != null) img.raycastTarget = false;

            var texts = answerButtons[i].GetComponentsInChildren<TMP_Text>(true);
            foreach (var t in texts)
                if (t != null) t.raycastTarget = false;
        }
    }

    private void Update()
    {
        if (battlePanel == null || !battlePanel.activeSelf) return;
        if (Time.timeScale == 0f) return;

        if (Input.GetKeyDown(KeyCode.DownArrow)) MoveSelection(2);
        if (Input.GetKeyDown(KeyCode.UpArrow)) MoveSelection(-2);
        if (Input.GetKeyDown(KeyCode.RightArrow)) MoveSelection(1);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) MoveSelection(-1);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            if (battleSystem != null) battleSystem.OnAnswerSelected(currentSelectedIndex);
        }
    }

    private void MoveSelection(int step)
    {
        int newIndex = currentSelectedIndex;

        if (step == 1 && currentSelectedIndex % 2 == 0) newIndex++;
        else if (step == -1 && currentSelectedIndex % 2 == 1) newIndex--;
        else if (step == 2 && currentSelectedIndex + 2 < answerButtons.Length) newIndex += 2;
        else if (step == -2 && currentSelectedIndex - 2 >= 0) newIndex -= 2;

        if (newIndex != currentSelectedIndex)
        {
            currentSelectedIndex = newIndex;
            HighlightCurrentButton();
        }
    }

    private void HighlightCurrentButton()
    {
        if (EventSystem.current != null && answerButtons.Length > currentSelectedIndex)
        {
            if (answerButtons[currentSelectedIndex] != null)
                EventSystem.current.SetSelectedGameObject(answerButtons[currentSelectedIndex].gameObject);
        }
    }

    public void Show()
    {
        Debug.Log("6. BattleUI.Show() сработал");
        if (battlePanel != null)
        {
            battlePanel.SetActive(true);
            currentSelectedIndex = 0;
            HighlightCurrentButton();
        }
        else
        {
            Debug.LogError("ОШИБКА: В BattleUI не назначен Battle Panel!");
        }
    }

    public void Hide()
    {
        if (battlePanel != null) battlePanel.SetActive(false);
    }

    public void DisplayQuestion(QuestionData q)
    {
        if (questionText != null) questionText.text = q.questionText;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerLabels.Length > i && answerLabels[i] != null)
                answerLabels[i].text = q.answers[i];

            if (answerButtons[i] != null)
                answerButtons[i].interactable = true;
        }

        currentSelectedIndex = 0;
        HighlightCurrentButton();
    }

    public void UpdateTimer(float current, float max)
    {
        if (timerText != null) timerText.text = Mathf.CeilToInt(current).ToString();
    }

    public void UpdateHP(int playerHP, int enemyHP)
    {
        if (playerHPText != null) playerHPText.text = $"Игрок: {playerHP}";
        if (enemyHPText != null) enemyHPText.text = $"Враг: {enemyHP}";
    }
}