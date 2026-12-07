using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using Unity.VisualScripting;

public class GeminiDisplayAnswer : MonoBehaviour
{
    [SerializeField] private GeminiDropZone dropZone;
    [SerializeField] private Image questionBox;
    [SerializeField] private Image displayImage;
    [SerializeField] private TMP_Text thinkingText;
    [SerializeField] private TMP_Text answerText;
    [SerializeField] private float solveDuration = 5f;
    private Coroutine solveCoroutine;
    private CalculusQuestionData questionData;

    private void OnEnable() => dropZone.OnQuestionDropped += HandleNewQuestionDropped;
    
    private void OnDisable() => dropZone.OnQuestionDropped -= HandleNewQuestionDropped;

    private void HandleNewQuestionDropped(CalculusQuestionData data)
    {
        if (solveCoroutine != null)
        {
            return;
        }

        questionBox.color = Color.white;
        questionData = data;
        displayImage.sprite = questionData.equationSprite;
        solveCoroutine = StartCoroutine(SolveCoroutine());
    }

    private IEnumerator SolveCoroutine()
    {
        answerText.gameObject.SetActive(false);
        thinkingText.gameObject.SetActive(true);
        yield return new WaitForSeconds(solveDuration);

        thinkingText.gameObject.SetActive(false);
        answerText.gameObject.SetActive(true);

        answerText.text = $"Đáp án của câu hỏi trên là: {questionData.answer}";

        solveCoroutine = null;
    }
}
