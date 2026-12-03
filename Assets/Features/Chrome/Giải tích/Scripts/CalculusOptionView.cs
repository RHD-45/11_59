using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalculusOptionView : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private TMP_Text prefixText;
    [SerializeField] private TMP_Text optionText;
    [SerializeField] private Image formulaImage;
    [SerializeField] private Image feedbackIcon;

    [Header("Feedback Sprites")]
    [SerializeField] private Sprite correctSprite;
    [SerializeField] private Sprite wrongSprite;

    private int optionIndex;
    private Action<int> onSelected;

    public void Setup(int index, string prefix, string optionLabel, ToggleGroup group, Action<int> selectCallback)
    {
        optionIndex = index;
        onSelected = selectCallback;

        if (prefixText != null) prefixText.text = prefix;
        if (optionText != null) optionText.text = optionLabel;

        toggle.onValueChanged.RemoveAllListeners();
        toggle.toggleTransition = Toggle.ToggleTransition.None;
        toggle.group = group;
        toggle.SetIsOnWithoutNotify(false);
        toggle.interactable = true;
        SetCheckDotAlpha(false);
        toggle.onValueChanged.AddListener(HandleToggleChanged);

        ClearFeedback();
    }

    private void HandleToggleChanged(bool isOn)
    {
        SetCheckDotAlpha(isOn);
        if (isOn)
            onSelected?.Invoke(optionIndex);
    }

    public void ShowFeedback(bool isCorrect)
    {
        if (feedbackIcon == null) return;
        feedbackIcon.gameObject.SetActive(true);
        feedbackIcon.sprite = isCorrect ? correctSprite : wrongSprite;
        feedbackIcon.color = isCorrect ? new Color(0.18f, 0.55f, 0.24f) : Color.red;
    }

    public void ClearFeedback()
    {
        if (feedbackIcon != null)
            feedbackIcon.gameObject.SetActive(false);
    }

    public void SetInteractable(bool interactable)
    {
        toggle.interactable = interactable;
    }

    private void SetCheckDotAlpha(bool visible)
    {
        if (toggle != null && toggle.graphic != null)
            toggle.graphic.canvasRenderer.SetAlpha(visible ? 1f : 0f);
    }

    public void ResetSelection()
    {
        toggle.SetIsOnWithoutNotify(false);
        SetCheckDotAlpha(false);
        ClearFeedback();
    }
}