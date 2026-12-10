using UnityEngine;

public class LoginHandle : MonoBehaviour
{
    [SerializeField] private GameObject SubmitPage;

    void Start()
    {
        SubmitPage.SetActive(false);
    }

    // Update is called once per frame
    public void OnLoginButtonClicked()
    {
        SubmitPage.SetActive(true);
        this.gameObject.SetActive(false);
    }


}
