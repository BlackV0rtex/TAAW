using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestionPool", menuName = "Quiz/Question Pool")]
public class QuestionPool : ScriptableObject
{
    public List<QuestionData> questions = new List<QuestionData>();
}