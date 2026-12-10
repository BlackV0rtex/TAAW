using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class JsonQuestionSource : IQuestionSource
{
    private List<QuestionData> allQuestions = new List<QuestionData>();
    private HashSet<QuestionData> used = new HashSet<QuestionData>();

    public JsonQuestionSource(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogError($"JSON с вопросами не найден: {path}");
            return;
        }

        string json = File.ReadAllText(path);
        var wrapper = JsonUtility.FromJson<QuestionList>(json);
        if (wrapper?.questions == null)
        {
            Debug.LogError("Не удалось распарсить JSON с вопросами.");
            return;
        }

        foreach (var entry in wrapper.questions)
        {
            allQuestions.Add(new QuestionData
            {
                questionText = entry.questionText,
                answers = entry.answers,
                correctAnswerIndex = entry.correctIndex,
                difficulty = entry.difficulty
            });
        }
        Debug.Log($"Загружено вопросов для боссов: {allQuestions.Count}");
    }

    public QuestionData GetQuestion(int difficulty)
    {
        var candidates = allQuestions.FindAll(q =>
            q.difficulty <= difficulty && !used.Contains(q));

        if (candidates.Count == 0)
        {
            used.Clear();
            candidates = allQuestions.FindAll(q => q.difficulty <= difficulty);
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("Нет доступных JSON-вопросов. Использую арифметику.");
            return MathQuestionGenerator.Generate(difficulty);
        }

        var chosen = candidates[Random.Range(0, candidates.Count)];
        used.Add(chosen);
        return chosen;
    }

    public void ResetUsage() => used.Clear();

    [System.Serializable]
    private class QuestionList { public QuestionEntry[] questions; }

    [System.Serializable]
    private class QuestionEntry
    {
        public string questionText;
        public string[] answers;
        public int correctIndex;
        public int difficulty;
    }
}