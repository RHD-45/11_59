using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalculusQuestionCard : MonoBehaviour
{
    [Header("Question UI")]
    [SerializeField] private Image equationImage;

    [Header("Options")]
    [SerializeField] private ToggleGroup toggleGroup;
    [SerializeField] private CalculusOptionView[] optionViews = new CalculusOptionView[4];

    [Header("Feedback")]
    [SerializeField] private TMP_Text statusText; // Optional: có thể để None nếu không dùng
    [SerializeField] private float feedbackDelay = 1.0f;

    private static readonly string[] Prefixes = { "a.", "b.", "c.", "d." };

    private CalculusQuestionData currentData;
    private string[] currentOptions;
    private int correctOptionIndex = -1;
    private bool isTransitioning = false;
    private bool pendingWasCorrect = false;
    private bool isCompletedAll = false;

    private Action<bool> onAnswerEvaluated; // true = đúng, false = sai

    public CalculusQuestionData CurrentData => currentData;

    public void Initialize(Action<bool> answerEvaluatedCallback)
    {
        onAnswerEvaluated = answerEvaluatedCallback;
        isCompletedAll = false;
    }

    public void ShowQuestion(CalculusQuestionData data)
    {
        StopAllCoroutines();
        isCompletedAll = false;
        BindQuestion(data);
    }

    public void ShowCompletedState()
    {
        StopAllCoroutines();
        isCompletedAll = true;
        isTransitioning = false;

        foreach (var view in optionViews)
            view.SetInteractable(false);

        if (statusText != null)
            statusText.text = "Đã hoàn thành!";
    }

    private void OnDisable()
    {
        // Nếu người chơi minimize cửa sổ đúng lúc đang chờ 1s feedback -> hoàn tất chuyển câu ngay
        if (isTransitioning && !isCompletedAll)
        {
            StopAllCoroutines();
            bool result = pendingWasCorrect;
            isTransitioning = false;
            onAnswerEvaluated?.Invoke(result);
        }
    }

    private void BindQuestion(CalculusQuestionData data)
    {
        currentData = data;
        isTransitioning = false;

        if (equationImage != null)
        {
            bool hasEq = data.equationSprite != null;
            equationImage.gameObject.SetActive(hasEq);
            equationImage.sprite = data.equationSprite;
            equationImage.preserveAspect = true;
        }

        GenerateOptions(data.answer, out currentOptions, out correctOptionIndex);

        toggleGroup.allowSwitchOff = true;
        toggleGroup.SetAllTogglesOff(false);

        for (int i = 0; i < optionViews.Length; i++)
        {
            optionViews[i].gameObject.SetActive(true);
            optionViews[i].Setup(i, Prefixes[i], currentOptions[i], toggleGroup, HandleOptionSelected);
        }

        if (statusText != null) statusText.text = "";
    }

    private void GenerateOptions(string rawAnswer, out string[] generatedOptions, out int correctIndex)
    {
        int optionCount = optionViews.Length;
        generatedOptions = new string[optionCount];

        string correctAnswer = string.IsNullOrWhiteSpace(rawAnswer) ? "0" : rawAnswer.Trim();
        HashSet<string> usedValues = new HashSet<string> { correctAnswer };
        List<string> wrongOptions = new List<string>(optionCount - 1);

        while (wrongOptions.Count < optionCount - 1)
        {
            int randomNum = UnityEngine.Random.Range(1, 101); // 1 đến 100
            string candidate = randomNum.ToString();
            if (usedValues.Add(candidate))
            {
                wrongOptions.Add(candidate);
            }
        }

        correctIndex = UnityEngine.Random.Range(0, optionCount);
        int wrongIdx = 0;
        for (int i = 0; i < optionCount; i++)
        {
            generatedOptions[i] = (i == correctIndex) ? correctAnswer : wrongOptions[wrongIdx++];
        }
    }

    private void HandleOptionSelected(int index)
    {
        if (isCompletedAll || isTransitioning) return;

        bool isCorrect = (index == correctOptionIndex);
        StartCoroutine(FeedbackThenNextCoroutine(index, isCorrect));
    }

    private IEnumerator FeedbackThenNextCoroutine(int selectedIndex, bool isCorrect)
    {
        isTransitioning = true;
        pendingWasCorrect = isCorrect;

        foreach (var view in optionViews)
            view.SetInteractable(false);

        optionViews[selectedIndex].ShowFeedback(isCorrect);

        if (statusText != null)
            statusText.text = isCorrect ? "Chính xác!" : "Sai rồi!";

        yield return new WaitForSeconds(feedbackDelay);

        isTransitioning = false;
        onAnswerEvaluated?.Invoke(isCorrect);
    }
}