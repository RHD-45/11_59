using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CalculusQuestion", menuName = "Game Data/Calculus/Question")]
public class CalculusQuestionData : ScriptableObject
{
    public string questionId;
    public Sprite equationSprite;
    public string answer;
}
