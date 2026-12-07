using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalculusQuestionCard : MonoBehaviour
{
    [Header("Question UI")]
    [SerializeField] private Image equationImage;

    [Header("Options")]
    [SerializeField] private CalculusOptionView[] optionViews = new CalculusOptionView[4];

    [Header("Submit / Next Button")]
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;
    [SerializeField] private string selectLabel = "Chọn";
    [SerializeField] private string nextLabel = "Tiếp";
    [SerializeField] private string completedLabel = "Hoàn thành";

    [Header("Feedback")]
    [SerializeField] private TMP_Text statusText; // Optional: có thể để None nếu không dùng

    private static readonly string[] Prefixes = { "a.", "b.", "c.", "d." };

    private CalculusQuestionData currentData;
    private string[] currentOptions;
    private int correctOptionIndex = -1;
    private int selectedIndex = -1;
    private bool hasChecked = false;
    private bool lastAnswerCorrect = false;
    private bool isCompletedAll = false;

    private Action<bool> onAnswerEvaluated; // true = đúng, false = sai

    public CalculusQuestionData CurrentData => currentData;

    public void Initialize(Action<bool> answerEvaluatedCallback)
    {
        onAnswerEvaluated = answerEvaluatedCallback;
        isCompletedAll = false;

        if (actionButtonText == null && actionButton != null)
            actionButtonText = actionButton.GetComponentInChildren<TMP_Text>(true);
    }

    public void ShowQuestion(CalculusQuestionData data)
    {
        isCompletedAll = false;
        BindQuestion(data);
    }

    public void ShowCompletedState()
    {
        isCompletedAll = true;
        hasChecked = true;

        foreach (var view in optionViews)
        {
            if (view != null)
                view.SetInteractable(false);
        }

        if (actionButton != null)
            actionButton.interactable = false;

        SetActionButtonLabel(completedLabel);

        if (statusText != null)
            statusText.text = "Đã hoàn thành!";
    }

    public void SelectOption(int index)
    {
        if (isCompletedAll || hasChecked) return;
        if (index < 0 || index >= optionViews.Length) return;

        selectedIndex = index;

        for (int i = 0; i < optionViews.Length; i++)
        {
            if (optionViews[i] != null)
            {
                optionViews[i].SetSelected(i == selectedIndex);
                optionViews[i].ClearFeedback();
            }
        }

        if (actionButton != null)
            actionButton.interactable = true;

        if (statusText != null)
            statusText.text = "";
    }

    // Gắn hàm này vào Submit Button -> On Click () trong Inspector
    public void OnActionButtonClicked()
    {
        if (isCompletedAll) return;

        if (!hasChecked)
        {
            if (selectedIndex < 0) return;

            hasChecked = true;
            lastAnswerCorrect = (selectedIndex == correctOptionIndex);

            foreach (var view in optionViews)
            {
                if (view != null)
                    view.SetInteractable(false);
            }

            if (lastAnswerCorrect)
            {
                optionViews[selectedIndex].ShowFeedback(true);
            }
            else
            {
                optionViews[selectedIndex].ShowFeedback(false);
                if (correctOptionIndex >= 0 && correctOptionIndex < optionViews.Length)
                    optionViews[correctOptionIndex].ShowFeedback(true);
            }

            if (statusText != null)
                statusText.text = lastAnswerCorrect ? "Chính xác!" : "Sai rồi!";

            SetActionButtonLabel(nextLabel);
            if (actionButton != null)
                actionButton.interactable = true;
        }
        else
        {
            onAnswerEvaluated?.Invoke(lastAnswerCorrect);
        }
    }

    private void BindQuestion(CalculusQuestionData data)
    {
        currentData = data;
        selectedIndex = -1;
        hasChecked = false;
        lastAnswerCorrect = false;

        if (equationImage != null)
        {
            bool hasEq = data.equationSprite != null;
            equationImage.gameObject.SetActive(hasEq);
            equationImage.sprite = data.equationSprite;
            equationImage.preserveAspect = true;
        }

        GenerateOptions(data.answer, out currentOptions, out correctOptionIndex);

        for (int i = 0; i < optionViews.Length; i++)
        {
            if (optionViews[i] == null) continue;
            optionViews[i].gameObject.SetActive(true);
            optionViews[i].Setup(i, Prefixes[i], currentOptions[i], this);
        }

        SetActionButtonLabel(selectLabel);
        if (actionButton != null)
            actionButton.interactable = false;

        if (statusText != null)
            statusText.text = "";
    }

    private void GenerateOptions(string rawAnswer, out string[] generatedOptions, out int correctIndex)
    {
        int optionCount = optionViews.Length;
        generatedOptions = new string[optionCount];

        if (optionCount == 0)
        {
            correctIndex = -1;
            return;
        }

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

    private void SetActionButtonLabel(string label)
    {
        if (actionButtonText != null)
            actionButtonText.text = label;
    }
}
