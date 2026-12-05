using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShortcutItem : MonoBehaviour, IPointerClickHandler
{
    [Header("Tham chiếu object con (Tự tìm nếu để trống)")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;

    [Header("Cấu hình Double Click")]
    [SerializeField] private float doubleClickThreshold = 0.3f;

    private WindowFrame _windowSource;
    private WindowFrame _activeInstance;
    private Transform _windowLayer;
    private TaskbarHolder _taskbarHolder;
    private float _lastClickTime = -1f;

    private void Awake()
    {
        if (iconImage == null)
        {
            Transform iconTrans = transform.Find("icon");
            if (iconTrans != null) iconTrans.TryGetComponent(out iconImage);
        }

        if (nameText == null)
        {
            Transform nameTrans = transform.Find("name");
            if (nameTrans != null) nameTrans.TryGetComponent(out nameText);
        }

        _taskbarHolder = FindAnyObjectByType<TaskbarHolder>();
    }

    public void Bind(WindowFrame windowFrame, Transform windowLayer)
    {
        _windowSource = windowFrame;
        _windowLayer = windowLayer;
        if (_windowSource == null) return;

        gameObject.name = "Shortcut_" + _windowSource.name;

        if (_windowSource.gameObject.scene.IsValid())
        {
            _activeInstance = _windowSource;
        }

        // Lấy Icon từ "Header/Icon"
        Transform windowIconObj = _windowSource.transform.Find("Header/Icon");
        if (windowIconObj != null && windowIconObj.TryGetComponent<Image>(out var sourceImage))
        {
            if (iconImage != null) iconImage.sprite = sourceImage.sprite;
        }

        // Lấy Tên từ "Header/Title" hoặc tên GameObject
        if (nameText != null)
        {
            Transform headerTitle = _windowSource.transform.Find("Header/Title");
            if (headerTitle != null && headerTitle.TryGetComponent<TextMeshProUGUI>(out var sourceTitle))
                nameText.text = sourceTitle.text;
            else
                nameText.text = _windowSource.name;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (Time.unscaledTime - _lastClickTime <= doubleClickThreshold)
        {
            _lastClickTime = -1f;
            OpenWindow();
        }
        else
        {
            _lastClickTime = Time.unscaledTime;
        }
    }

    private void OpenWindow()
    {
        if (_windowSource == null)
        {
            Debug.LogWarning($"[{name}] _windowSource bị null (chưa Bind được WindowFrame)!");
            return;
        }

        Transform targetLayer = _windowLayer != null ? _windowLayer : transform.root;

        // 1. Check xem cửa sổ này đã tồn tại trên targetLayer chưa
        if (_activeInstance == null)
        {
            Transform existing = targetLayer.Find(_windowSource.name);
            if (existing != null)
            {
                existing.TryGetComponent(out _activeInstance);
            }
        }

        // 2. Nếu chưa tồn tại -> Instantiate thẳng vào targetLayer
        if (_activeInstance == null)
        {
            WindowFrame newWin = Instantiate(_windowSource, targetLayer);
            newWin.name = _windowSource.name;
            _activeInstance = newWin;
        }

        // 3. Bật cửa sổ, đưa lên trên cùng và đăng ký vào Taskbar
        if (_activeInstance != null)
        {
            _activeInstance.gameObject.SetActive(true);
            _activeInstance.transform.SetAsLastSibling();

            if (_taskbarHolder == null) _taskbarHolder = FindAnyObjectByType<TaskbarHolder>();
            if (_taskbarHolder != null)
            {
                _taskbarHolder.AddTaskbars(_activeInstance.transform);
            }
        }
    }
}