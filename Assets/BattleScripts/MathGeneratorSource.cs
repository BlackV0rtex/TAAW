using System.Collections.Generic;
using UnityEngine;

public static class MathQuestionGenerator
{
    public static QuestionData Generate(int difficulty)
    {
        int maxNum = 5 + difficulty * 5;
        int opCount = Mathf.Clamp(difficulty, 1, 4);

        int a = Random.Range(1, maxNum);
        int b = Random.Range(1, maxNum);

        int op = Random.Range(0, opCount);
        string sign;
        int correct;

        switch (op)
        {
            case 0:
                sign = "+"; correct = a + b; break;
            case 1:
                if (a < b) (a, b) = (b, a);
                sign = "-"; correct = a - b; break;
            case 2:
                a = Random.Range(1, 5 + difficulty * 2);
                b = Random.Range(1, 5 + difficulty * 2);
                sign = "*"; correct = a * b; break;
            default:
                b = Random.Range(1, 6 + difficulty * 2);
                correct = Random.Range(1, 6 + difficulty * 2);
                a = b * correct;
                sign = "/"; break;
        }

        var values = new HashSet<int> { correct };
        int guard = 0;
        while (values.Count < 6 && guard++ < 200)
        {
            int delta = Random.Range(-5 - difficulty, 6 + difficulty);
            if (delta == 0) continue;
            int wrong = correct + delta;
            if (wrong >= 0) values.Add(wrong);
        }
        while (values.Count < 6) values.Add(values.Count + correct + 1);

        var list = new List<int>(values);
        Shuffle(list);

        var q = ScriptableObject.CreateInstance<QuestionData>();
        q.questionText = $"{a} {sign} {b} = ?";
        q.answers = new string[6];
        for (int i = 0; i < 6; i++)
        {
            q.answers[i] = list[i].ToString();
            if (list[i] == correct) q.correctAnswerIndex = i;
        }
        q.topic = "Математика";
        q.difficulty = difficulty;
        q.enemyType = EnemyType.Any;
        return q;
    }

    private static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}