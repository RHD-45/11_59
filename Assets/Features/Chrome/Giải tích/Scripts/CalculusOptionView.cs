using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalculusOptionView : MonoBehaviour
{
    [Header("Option UI")]
    [SerializeField] private Button optionButton;
    [SerializeField] private GameObject checkDot;
    [SerializeField] private TMP_Text prefixText;
    [SerializeField] private TMP_Text optionText;
    [SerializeField] private Image feedbackIcon;

    [Header("Feedback Sprites")]
    [SerializeField] private Sprite correctSprite;
    [SerializeField] private Sprite wrongSprite;

    private int optionIndex;
    private CalculusQuestionCard ownerCard;

    public void Setup(int index, string prefix, string optionLabel, CalculusQuestionCard card)
    {
        optionIndex = index;
        ownerCard = card;

        if (prefixText != null) prefixText.text = prefix;
        if (optionText != null) optionText.text = optionLabel;

        SetSelected(false);
        SetInteractable(true);
        ClearFeedback();
    }

    // Gắn hàm này vào Button -> On Click () trong Inspector của từng Option
    public void OnOptionClicked()
    {
        Debug.Log("clicked");
        if (ownerCard != null)
            ownerCard.SelectOption(optionIndex);
    }

    public void SetSelected(bool selected)
    {
        if (checkDot != null)
            checkDot.SetActive(selected);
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
        if (optionButton != null)
            optionButton.interactable = interactable;
    }
}
