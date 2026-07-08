using UnityEngine;

public class DayState : ITimeState
{
    public void Enter()
    {
        Debug.Log("Entering Day State");
    }

    public void Exit()
    {
        Debug.Log("Exiting Day State");
    }

    public void Update(float deltaTime)
    {
        
    }

    public DayPart GetCurrentDayPart()
    {
        return DayPart.Day;
    }
}
