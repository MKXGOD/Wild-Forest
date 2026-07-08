using System;

public class TimeSystem
{
    public float CurrentTime { get; private set; }
    public int DayNumber { get; private set; }

    public float DayDuration = 120f;

    /*
        0-30     Morning
        30-60    Day
        60-90    Evening
        90-120   Night
    */

    public float DayPartDuration => DayDuration / 4f;

    public DayPart CurrentDayPart { get; private set; }

    public event Action<DayPart> OnDayPartChanged;
    public event Action<int> OnDayChanged;

    public TimeSystem(float currentTime = 0f, int dayNumber = 1)
    {
        CurrentTime = currentTime;
        DayNumber = dayNumber;

        CurrentDayPart = CalculateDayPart(CurrentTime);
    }

    public void Tick(float deltaTime)
    {
        CurrentTime += deltaTime;

        var newPart = CalculateDayPart(CurrentTime);

        if (newPart != CurrentDayPart)
        {
            CurrentDayPart = newPart;
            OnDayPartChanged?.Invoke(CurrentDayPart);
        }

        if (CurrentTime >= DayDuration)
        {
            CurrentTime = 0f;
            DayNumber++;

            OnDayChanged?.Invoke(DayNumber);
        }
    }

    private DayPart CalculateDayPart(float time)
    {
        if (time < DayPartDuration) return DayPart.Morning;
        if (time < DayPartDuration * 2) return DayPart.Day;
        if (time < DayPartDuration * 3) return DayPart.Evening;
        return DayPart.Night;
    }

}
