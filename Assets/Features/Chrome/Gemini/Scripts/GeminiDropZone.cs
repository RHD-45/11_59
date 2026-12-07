using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class GeminiDropZone : MonoBehaviour, IDropHandler
{
    private CalculusDraggableQuestion question;
    public event Action<CalculusQuestionData> OnQuestionDropped;
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        question = dropped.GetComponent<CalculusDraggableQuestion>();
        // if (question == null) Debug.Log("question is null");
        OnQuestionDropped?.Invoke(question.GetQuestionData());
    }

}
