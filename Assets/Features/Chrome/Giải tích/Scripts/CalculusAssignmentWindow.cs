using UnityEngine;

public class CalculusAssignmentWindow : AssignmentWindow
{
    [SerializeField] private CalculusQuestionCard questionCard;
    [SerializeField] private int totalTasks = 4;

    private const string QuestionsResourcePath = "CalculusQuestions";
    private CalculusQuestionData[] allQuestions;
    private int currentTaskIndex = 0;

    public override void Initialize(int newAssignmentId, AssignmentTracker newTracker)
    {
        base.Initialize(newAssignmentId, newTracker); // Khóa nút đóng (canClose = false)

        allQuestions = Resources.LoadAll<CalculusQuestionData>(QuestionsResourcePath);
        if (allQuestions == null || allQuestions.Length == 0)
        {
            Debug.LogError($"Không tìm thấy CalculusQuestionData nào trong Resources/{QuestionsResourcePath}");
            return;
        }

        if (questionCard == null)
            questionCard = GetComponentInChildren<CalculusQuestionCard>(true);

        currentTaskIndex = 0;
        questionCard.Initialize(HandleAnswerEvaluated);
        questionCard.ShowQuestion(PickNextQuestion(null));
    }

    private void HandleAnswerEvaluated(bool isCorrect)
    {
        if (isCorrect)
        {
            tracker.TryCompleteTask(assignmentId, currentTaskIndex);
            currentTaskIndex++;

            if (tracker.IsAssignmentCompleted(assignmentId) || currentTaskIndex >= totalTasks)
            {
                windowFrame.SetCloseStatus(true); // Xong hết 4 câu -> mở khóa nút X
                questionCard.ShowCompletedState();
                return;
            }
        }

        // Nếu đúng -> sang câu tiếp theo; nếu sai -> chưa tăng taskIndex, vẫn đổi sang câu mới
        questionCard.ShowQuestion(PickNextQuestion(questionCard.CurrentData));
    }

    private CalculusQuestionData PickNextQuestion(CalculusQuestionData current)
    {
        if (allQuestions.Length == 1) return allQuestions[0];

        CalculusQuestionData picked;
        do
        {
            picked = allQuestions[Random.Range(0, allQuestions.Length)];
        } while (picked == current);

        return picked;
    }
}