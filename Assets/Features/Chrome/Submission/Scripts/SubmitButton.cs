using UnityEngine;
using UnityEngine.UI;

public class SubmitButton : MonoBehaviour
{
    [SerializeField] private TypeWriterText btlText;
    [SerializeField] private UploadingBarHandle uploadingBarHandle;
    [SerializeField] private Button submitButton;

    private void Awake()
    {
        if (submitButton == null)
        {
            submitButton = GetComponent<Button>();
        }

        // Tự động lấy TypeWriterText từ BTL trong GameManager nếu chưa kéo vào Inspector
        if (btlText == null && GameManager.Instance != null && GameManager.Instance.BTL != null)
        {
            btlText = GameManager.Instance.BTL.GetComponent<TypeWriterText>();
        }
    }

    private void Update()
    {
        if (submitButton != null)
        {
            submitButton.interactable = CanSubmit();
        }
    }

    public bool CanSubmit()
    {
        if (GameManager.Instance == null || !GameManager.Instance.CanPlayerInteract)
        {
            return false;
        }

        // Kiểm tra BTL đã gõ xong 100% chưa
        bool isBTLFinished = btlText != null && btlText.GetBTLProgress() >= 0.999f;
        Debug.Log($"BTL Progress: {btlText.GetBTLProgress() * 100f}%");
        if (!isBTLFinished)
        {
            return false;
        }

        // Kiểm tra thanh upload (nếu có dùng)
        if (uploadingBarHandle != null && !uploadingBarHandle.IsCompleted())
        {
            return false;
        }

        return true;
    }

    public void OnFileButtonClicked()
    {
        if (!CanSubmit())
        {
            Debug.LogWarning("Chưa hoàn thành BTL!");
            return;
        }

        Debug.Log("Hoàn thành game - Nộp BTL thành công");
        GameManager.Instance.ChangeState(GameState.Submitting);
    }
}