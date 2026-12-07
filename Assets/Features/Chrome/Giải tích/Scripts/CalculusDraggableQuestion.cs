using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CalculusDraggableQuestion : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private CalculusQuestionCard questionCard;
    public Canvas parentCanvas;
    private GameObject currentClone;
    private RectTransform cloneRectTransform;
    private CanvasGroup cloneCanvasGroup;

    private void Awake()
    {
        if (parentCanvas == null)
        {
            parentCanvas = GetComponentInParent<Canvas>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {   
        RectTransform originalRect = GetComponent<RectTransform>();
        currentClone = Instantiate(gameObject, parentCanvas.transform);

        cloneRectTransform = currentClone.GetComponent<RectTransform>();
        cloneRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        cloneRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        cloneRectTransform.pivot = originalRect.pivot;
        cloneRectTransform.sizeDelta = originalRect.rect.size;
        cloneRectTransform.localScale = originalRect.lossyScale / parentCanvas.transform.lossyScale.x;
        cloneRectTransform.position = originalRect.position;

        cloneCanvasGroup = currentClone.GetComponent<CanvasGroup>();
        if (cloneCanvasGroup == null)
        {
            cloneCanvasGroup = currentClone.AddComponent<CanvasGroup>();
        }
        cloneCanvasGroup.blocksRaycasts = false;
        cloneCanvasGroup.alpha = 0.5f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentClone == null) return;

        // Move the clone smoothly with the mouse regardless of Canvas Scaler settings
        cloneRectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentClone == null) return;

        Destroy(currentClone);
        

        currentClone = null;
    }

    public CalculusQuestionData GetQuestionData()
    {
        return questionCard.CurrentData;
    }
}
