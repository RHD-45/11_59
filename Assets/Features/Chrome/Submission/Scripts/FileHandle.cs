using UnityEngine;
using UnityEngine.UI;

public class FileHandle : MonoBehaviour
{
    [SerializeField] private TypeWriterText btlText;
    [SerializeField] private GameObject submitBox;
    [SerializeField] private Button fileButton;
    [SerializeField] private bool isDone = false;

    private void Awake()
    {
        if (fileButton == null)
        {
            fileButton = GetComponent<Button>();
        }

        // Tự động lấy TypeWriterText từ BTL trong GameManager nếu chưa kéo vào Inspector
        if (btlText == null && GameManager.Instance != null && GameManager.Instance.BTL != null)
        {
            btlText = GameManager.Instance.BTL.GetComponent<TypeWriterText>();
        }
    }

    private void Start()
    {
        if (submitBox != null)
        {
            submitBox.SetActive(false);
        }
    }

    private void Update()
    {
        if (fileButton != null)
        {
            bool canInteract = GameManager.Instance != null && GameManager.Instance.CanPlayerInteract;
            fileButton.interactable = isDone || canInteract;
        }
    }

    public bool CanOpenSubmitBox()
    {
        if (isDone)
        {
            return true;
        }

        if (GameManager.Instance == null || !GameManager.Instance.CanPlayerInteract)
        {
            return false;
        }

        // Kiểm tra BTL đã gõ xong 100% chưa
        bool isBTLFinished = btlText != null && btlText.GetBTLProgress() >= 0.999f;
        if (!isBTLFinished)
        {
            return false;
        }

        return true;
    }

    public void OnFileButtonClicked()
    {
        if (!CanOpenSubmitBox())
        {
            Debug.Log("Chưa hoàn thành BTL!");
            EventBroker.onToastRequested?.Invoke(
                new ToastData(
                    ToastType.Assignment, // hoặc ToastType phù hợp với enum ToastType của bạn
                    "Thông báo",
                    "Chưa hoàn thành BTL nên chưa thể nộp bài.",
                    3f,
                    true
                )
            );
            return;
        }

        if (submitBox != null)
        {
            submitBox.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}