using System;
public enum DayPart
{
    Morning,
    Day,
    Evening,
    Night
}

public class TimeStateMachine
{
    public ITimeState CurrentState { get; private set; }

    private readonly MorningState morning = new MorningState();
    private readonly DayState day = new DayState();
    private readonly EveningState evening = new EveningState();
    private readonly NightState night = new NightState();

    public event Action<DayPart> OnDayPartChanged;

    public void ChangeState(DayPart part)
    {
        ITimeState newState = GetStateForDayPart(part);

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();

        OnDayPartChanged?.Invoke(CurrentState.GetCurrentDayPart());
    }

    public void Update(float deltaTime)
    {
        CurrentState?.Update(deltaTime);
    }

    private ITimeState GetStateForDayPart(DayPart part)
    {
        return part switch
        {
            DayPart.Morning => morning,
            DayPart.Day => day,
            DayPart.Evening => evening,
            DayPart.Night => night,
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, null)
        };
    }
}
