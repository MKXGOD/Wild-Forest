public interface ITimeState
{
    void Enter();
    void Exit();
    void Update(float deltaTime);

    DayPart GetCurrentDayPart();
}
