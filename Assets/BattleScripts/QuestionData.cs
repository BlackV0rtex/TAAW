using UnityEngine;

public enum EnemyType { Any, Slime, Goblin, Skeleton, Boss }

[CreateAssetMenu(fileName = "Question", menuName = "Quiz/Question")]
public class QuestionData : ScriptableObject
{
    [Header("Текст вопроса")]
    [TextArea(2, 5)]
    public string questionText;

    [Header("6 вариантов ответа")]
    public string[] answers = new string[6];

    [Tooltip("Индекс правильного ответа: 0..5")]
    [Range(0, 5)]
    public int correctAnswerIndex;

    [Header("Привязка")]
    public EnemyType enemyType = EnemyType.Any;
    [Range(1, 5)] public int difficulty = 1;
    public string topic = "Математика";
}