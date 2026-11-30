
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChemistryManager : MonoBehaviour, IPointerClickHandler
{
    [Header("Puzzle Rules")]
    [SerializeField] private int requiredLayersToComplete = 3;

    private const int TotalTasks = 3;

    [Header("Submit Event")]
    [SerializeField] public UnityEvent<int> onSubmitTaskCount;

    [Header("Victory Settings")]
    public CanvasGroup completionPanel;

    private ChemicalTube selectedSource;
    private ChemicalTube[] tubes;

    private void Awake()
    {
        tubes = GetComponentsInChildren<ChemicalTube>(true);

        if (tubes.Length != TotalTasks)
        {
            Debug.LogWarning(
                $"Expected {TotalTasks} tubes, found {tubes.Length}."
            );
        }

        if (completionPanel != null)
        {
            completionPanel.alpha = 0;
            completionPanel.interactable = false;
            completionPanel.blocksRaycasts = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null)
            return;

        GameObject clickedObject =
            eventData.pointerCurrentRaycast.gameObject;

        if (clickedObject == null)
            return;

        ChemicalTube clickedTube =
            clickedObject.GetComponentInParent<ChemicalTube>();

        if (clickedTube == null)
            return;

        HandleTubeSelection(clickedTube);
    }

    private void HandleTubeSelection(ChemicalTube tube)
    {
        // Chọn ống nguồn.
        if (selectedSource == null)
        {
            if (tube.IsEmpty)
            {
                Debug.Log("This tube is empty. Select a source tube.");
                return;
            }

            selectedSource = tube;
            Debug.Log($"Selected source: {tube.name}");
            return;
        }

        // Click lại ống nguồn để bỏ chọn.
        if (selectedSource == tube)
        {
            selectedSource = null;
            Debug.Log("Selection cancelled.");
            return;
        }

        // Chọn ống đích.
        PourLiquid(selectedSource, tube);
        selectedSource = null;
    }
    private void Start()
{
    // Lưu trạng thái ban đầu sau khi các ChemicalTube đã Awake.
    foreach (ChemicalTube tube in tubes)
    {
        if (tube != null)
        {
            tube.CaptureInitialState();
        }
    }
}
    private void PourLiquid(
        ChemicalTube source,
        ChemicalTube destination)
    {
        // Không đổ vào ống đầy.
        if (destination.IsFull)
        {
            Debug.Log("Destination tube is full.");
            return;
        }

        // Lấy lớp màu trên cùng từ ống nguồn.
        if (!source.RemoveTopLayer(out Color liquidColor))
        {
            Debug.Log("Source tube has no liquid.");
            return;
        }

        // Đổ màu vào ống đích.
        if (!destination.AddLiquid(liquidColor))
        {
            source.AddLiquid(liquidColor);
            Debug.LogWarning("Failed to pour liquid.");
            return;
        }

        Debug.Log(
            $"Poured liquid from {source.name} to {destination.name}."
        );

        SubmitCurrentState();
        Debug.Log(
            $"Current completed tasks: {GetCompletedTaskCount()}/{TotalTasks}"
        );
    }

    // Tính số task đang hoàn thành theo trạng thái hiện tại.
    public int GetCompletedTaskCount()
    {
        int completedTasks = 0;

        if (tubes == null)
            return 0;

        foreach (ChemicalTube tube in tubes)
        {
            if (tube != null &&
                tube.IsComplete(requiredLayersToComplete))
            {
                completedTasks++;
            }
        }

        return completedTasks;
    }

    // Gắn hàm này vào Button Submit trong Inspector.
    public void SubmitCurrentState()
    {
        int completedTasks = GetCompletedTaskCount();

        Debug.Log(
            $"Submitted Chemistry Lab: {completedTasks}/{TotalTasks} tasks completed."
        );

        if (completedTasks == 3) PlayVictoryAnimation();

        // Gửi số task hiện tại sang phần xử lý API sau này.
        onSubmitTaskCount?.Invoke(completedTasks);
    }

    private void PlayVictoryAnimation()
    {
        // if (completionPanel != null)
        // {
        //     completionPanel.interactable = true;
        //     completionPanel.blocksRaycasts = true;

        //     float timer = 0f;

        //     while (timer < fadeDuration)
        //     {
        //         timer += Time.deltaTime;

        //         completionPanel.alpha =
        //             Mathf.Clamp01(timer / fadeDuration);

        //         yield return null;
        //     }

            completionPanel.alpha = 1f;
        // }
    }
    public void ResetCurrentState()
{
    // Bỏ chọn ống nguồn hiện tại.
    selectedSource = null;

    // Khôi phục cả 3 ống về trạng thái ban đầu.
    foreach (ChemicalTube tube in tubes)
    {
        if (tube != null)
        {
            tube.ResetToInitialState();
        }
    }

    Debug.Log("Chemistry Lab has been reset.");
}
}
