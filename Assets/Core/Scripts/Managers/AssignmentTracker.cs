using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class AssignmentTracker : MonoBehaviour
{
    private int nextInstanceId = 1;

    private Dictionary<int,AssignmentState> assignments = new();
    private Dictionary<int, Coroutine> reminderCoroutines = new();
    private event Action<AssignmentState> OnAssignmentCompleted;
    public event Action<int,int> OnTaskCompleted;


    [Header("Reminder Settings")]
    [SerializeField] private float reminderInterval = 5f;
    private Coroutine reminderRoutine;

    public AssignmentState CreateNewAssignment(AssignmentDefinition definition)
    {
        int instanceId = nextInstanceId++;
        AssignmentState newState = new AssignmentState(instanceId, definition);
        assignments.Add(instanceId, newState);

        Coroutine routine = StartCoroutine(IndividualReminderRoutine(newState));
        reminderCoroutines[instanceId] = routine;

        return newState;
    }

    public bool TryCompleteTask(int id, int taskIndex)
    {
        if (!assignments.TryGetValue(id, out AssignmentState currentAssignment)){
            Debug.Log("no value gotten");
            return false;
        }
        
        bool taskCompleted =  currentAssignment.TryCompleteTask(taskIndex);
        Debug.Log($"Task completed = {taskCompleted}");
        if (!taskCompleted) return false;

        OnTaskCompleted?.Invoke(id, taskIndex);
        if (currentAssignment.isAssignmentCompleted)
        {
            StopReminderFor(id);
            OnAssignmentCompleted?.Invoke(currentAssignment);
        }

        return true;
        // OnAssignmentCompleted?.Invoke(currentAssignment);
        
    }

    public bool IsAssignmentCompleted(int id)
    {
        return assignments.TryGetValue(id, out AssignmentState assignment)
            && assignment.isAssignmentCompleted;
    }

    public bool HasIncompleteAssignment()
    {
        return assignments.Values.Any(assignment => !assignment.isAssignmentCompleted);
    }

    public bool HasEveryTaskCompletedOneTask()
    {
        return assignments.Values.All(assignment => assignment.hasCompletedOneTask);
    }

    public int GetMaximumAssignmentScore()
    {
        return 100 * assignments.Count;
    }

    public int GetTotalAssignmentScore()
    {
        return assignments.Values.Sum(
            assignment => assignment.Score
        );
    }

    // ---- notification coroutine ---

    private IEnumerator IndividualReminderRoutine(AssignmentState assignment)
    {
        WaitForSeconds wait = new WaitForSeconds(reminderInterval);

        // Vòng lặp chạy cho đến khi bài tập này được hoàn thành
        while (!assignment.isAssignmentCompleted)
        {
            yield return wait;

            // Kiểm tra lại lần nữa sau 5s (phòng trường hợp vừa làm xong đúng lúc hết 5s)
            if (assignment.isAssignmentCompleted) break;

            // Chỉ bắn thông báo khi game đang ở trạng thái Playing
            if (GameManager.State == GameState.Playing)
            {
                EventBroker.onToastRequested?.Invoke(
                    new ToastData(
                        ToastType.Assignment,
                        "BKeL - Nhắc nhở",
                        $"Bạn chưa hoàn thành bài tập {assignment.Definition.displayName}!",
                        4f,
                        true
                    )
                );
            }
        }

        // Dọn dẹp khỏi dictionary khi bài đã hoàn thành
        reminderCoroutines.Remove(assignment.InstanceId);
    }

    private void StopReminderFor(int instanceId)
    {
        if (reminderCoroutines.TryGetValue(instanceId, out Coroutine routine))
        {
            if (routine != null) StopCoroutine(routine);
            reminderCoroutines.Remove(instanceId);
        }
    }

    public void StopAllReminders()
    {
        foreach (var routine in reminderCoroutines.Values)
        {
            if (routine != null) StopCoroutine(routine);
        }
        reminderCoroutines.Clear();
    }

    // ------

    public void ResetRun()
    {
        assignments.Clear();
        nextInstanceId = 1;
    }
}
