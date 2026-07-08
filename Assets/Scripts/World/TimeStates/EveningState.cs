using UnityEngine;

public class EveningState : ITimeState
{
    public void Enter()
    {
        Debug.Log("Entering Evening State");
    }

    public void Exit()
    {
        Debug.Log("Exiting Evening State");
    }

    public void Update(float deltaTime)
    {
        
    }

    public DayPart GetCurrentDayPart()
    {
        return DayPart.Evening;
    }
}
