using UnityEngine;

public class NightState : ITimeState
{
    public void Enter()
    {
        Debug.Log("Entering Night State");
    }

    public void Exit()
    {
        Debug.Log("Exiting Night State");
    }

    public void Update(float deltaTime)
    {
    
    }

    public DayPart GetCurrentDayPart()
    {
        return DayPart.Night;
    }
}
