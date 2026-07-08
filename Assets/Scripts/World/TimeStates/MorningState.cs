using UnityEngine;

public class MorningState : ITimeState
{
    public void Enter()
    {
        Debug.Log("Entering Morning State");
    }

    public void Exit()
    {
        Debug.Log("Exiting Morning State");
    }

    public void Update(float deltaTime)
    {
        
    }

    public DayPart GetCurrentDayPart()
    {
        return DayPart.Morning;
    }
}
