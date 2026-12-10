using Unity.VisualScripting;
using UnityEngine;

public class ChemistryAssignmentWindow : AssignmentWindow
{
    [SerializeField] private ChemistryManager manager;

    public override void Initialize(
        int newAssignmentId,
        AssignmentTracker newTracker)
    {
        base.Initialize(newAssignmentId, newTracker);

        manager.onSubmitTaskCount.AddListener(HandleTubesCompleted);
    }

    private void HandleTubesCompleted(int numTubes)
    {
        Debug.Log($"{numTubes} sent to window");
        int taskIndex = -1;
        if (numTubes == 1) taskIndex = 0;       // INDEX 0: LÀM ĐƯỢC 1 ỐNG
        else if (numTubes == 3) taskIndex = 1;  // INDEX 1: XONG HẾT ỐNG

        if (taskIndex == -1) return;
        Debug.Log($"Task Index: {taskIndex}");

        if (!tracker.TryCompleteTask(assignmentId, taskIndex))
            return;

        if (tracker.IsAssignmentCompleted(assignmentId))
        {
            windowFrame.SetCloseStatus(true);
        }
    }

    private void OnDestroy()
    {
        manager.onSubmitTaskCount.RemoveAllListeners();
    }
}
