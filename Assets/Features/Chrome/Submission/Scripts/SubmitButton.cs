using UnityEngine;

public class SubmitButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private AssignmentTracker assignmentTracker;
    [SerializeField] private UploadingBarHandle uploadingBarHandle;
    void Start()
    {
        if(assignmentTracker == null)
        {
            assignmentTracker = GameObject.Find("AssignmentTracker").GetComponent<AssignmentTracker>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnFileButtonClicked()
    {
        if (uploadingBarHandle.IsCompleted())
        {
           // ddienef phan hoan thanh game
           Debug.Log("Hoan thanh game");
        }
    }
}
