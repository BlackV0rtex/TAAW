using System.Collections.Generic;
using UnityEngine;

public class EquationGeneratorSource : IQuestionSource
{
    public QuestionData GetQuestion(int difficulty)
    {
        int variant = PickVariant(difficulty);
        return variant switch
        {
            0 => LinearSimple(difficulty),
            1 => LinearWithCoefficient(difficulty),
            2 => LinearWithConstant(difficulty),
            _ => SystemTwoUnknowns(difficulty)
        };
    }

    private int PickVariant(int d)
    {
        if (d <= 2) return Random.Range(0, 2);
        if (d == 3) return Random.Range(0, 3);
        return Random.Range(0, 4);
    }

    private QuestionData LinearSimple(int d)
    {
        int x = Random.Range(1, 10 + d * 5);
        int a = Random.Range(1, 10 + d * 5);
        int b = x + a;
        return BuildQuestion($"x + {a} = {b}. Чему равен x?", x, d);
    }

    private QuestionData LinearWithCoefficient(int d)
    {
        int x = Random.Range(1, 5 + d * 3);
        int a = Random.Range(2, 5 + d);
        int b = a * x;
        return BuildQuestion($"{a}x = {b}. Чему равен x?", x, d);
    }

    private QuestionData LinearWithConstant(int d)
    {
        int x = Random.Range(1, 5 + d * 3);
        int a = Random.Range(2, 5 + d);
        int c = Random.Range(1, 10 + d * 3);
        int b = a * x + c;
        return BuildQuestion($"{a}x + {c} = {b}. Чему равен x?", x, d);
    }

    private QuestionData SystemTwoUnknowns(int d)
    {
        int x, y;
        do
        {
            x = Random.Range(1, 10 + d * 3);
            y = Random.Range(1, 10 + d * 3);
        } while ((x + y) % 2 != 0 || (x - y) % 2 != 0);

        int sum = x + y;
        int diff = x - y;
        return BuildQuestion($"x + y = {sum}\nx − y = {diff}\nЧему равен x?", x, d);
    }

    private QuestionData BuildQuestion(string expr, int correct, int difficulty)
    {
        var variants = new HashSet<int> { correct };
        int guard = 0;
        while (variants.Count < 6 && guard++ < 300)
        {
            int delta = Random.Range(-5, 6);
            if (delta == 0) continue;
            int wrong = correct + delta;
            if (wrong >= 0) variants.Add(wrong);
        }
        while (variants.Count < 6) variants.Add(variants.Count + correct + 1);

        var list = new List<int>(variants);
        Shuffle(list);

        var q = new QuestionData
        {
            questionText = expr,
            answers = new string[6],
            difficulty = difficulty
        };

        for (int i = 0; i < 6; i++)
        {
            q.answers[i] = list[i].ToString();
            if (list[i] == correct) q.correctAnswerIndex = i;
        }
        return q;
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}