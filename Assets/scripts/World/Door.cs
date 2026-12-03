using UnityEngine;

public class Door : MonoBehaviour
{
    private Animator DoorAnimator;
    private bool IsClosed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        DoorAnimator = GetComponent<Animator>();
        if (GameManager.instance.scenarioData.DoorOpen)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
        
    }

    public void DoorStates(bool open)
    {
        if (open)
        {
            GameManager.instance.scenarioData.DoorOpen = true;
            OpenDoor();
        }
        else
        {
            GameManager.instance.scenarioData.DoorOpen = false;
            CloseDoor();
        } 
        
    }

    private void OpenDoor()
    {
        IsClosed = false;
        DoorAnimator.SetBool("Open",true);
    }

    private void CloseDoor()
    {
        IsClosed = true;
        DoorAnimator.SetBool("Open", false);
    }
}
