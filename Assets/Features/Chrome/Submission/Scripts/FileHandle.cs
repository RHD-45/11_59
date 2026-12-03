using UnityEngine;

public class FileHandle : MonoBehaviour
{
    [SerializeField] private AssignmentTracker assignmentTracker;
    [SerializeField] private GameObject submitBox;
    [SerializeField] private bool isDone = true;
    void Start()
    {
        submitBox.SetActive(false);
        if(assignmentTracker == null)
        {
            assignmentTracker = GameObject.Find("AssignmentTracker").GetComponent<AssignmentTracker>();
        }
    }

    // Update is called once per frame
    public void OnFileButtonClicked()
    {
        if (assignmentTracker.IsAssignmentCompleted(1) || isDone)
        {
            submitBox.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }
}

