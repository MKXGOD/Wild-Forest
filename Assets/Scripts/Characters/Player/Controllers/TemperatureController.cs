using System;
using UnityEngine;

public class TemperatureController
{
    public event Action<float> OnTemperatureChanged;

    public float Temperature { get; private set; }
    public float MaxTemperature { get; }
    public float MinTemperature { get; }
    public float FreezeDamagePerSecond { get; }

    public bool IsFreezing => Temperature <= MinTemperature;

    private readonly float _morningWarmingRate;
    private readonly float _dayWarmingRate;
    private readonly float _eveningCoolingRate;
    private readonly float _nightCoolingRate;

    // Знак задаёт направление: положительное значение — нагрев, отрицательное — охлаждение.
    private float _baseRatePerSecond;
    private float _coolingMultiplier = 1f;
    private bool _coolingBlocked;

    public TemperatureController(TemperatureControllerSettings settings)
    {
        MaxTemperature = settings.MaxTemperature;
        MinTemperature = settings.MinTemperature;
        FreezeDamagePerSecond = settings.FreezeDamagePerSecond;

        _morningWarmingRate = settings.MorningWarmingRate;
        _dayWarmingRate = settings.DayWarmingRate;
        _eveningCoolingRate = settings.EveningCoolingRate;
        _nightCoolingRate = settings.NightCoolingRate;

        Temperature = Mathf.Clamp(settings.InitialTemperature, MinTemperature, MaxTemperature);
    }

    public void SetDayPart(DayPart part)
    {
        _baseRatePerSecond = part switch
        {
            DayPart.Morning => _morningWarmingRate,
            DayPart.Day => _dayWarmingRate,
            DayPart.Evening => -_eveningCoolingRate,
            DayPart.Night => -_nightCoolingRate,
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, null)
        };
    }

    public void Tick(float deltaTime)
    {
        if (_coolingBlocked)
            return;

        float previousTemperature = Temperature;

        Temperature += _baseRatePerSecond * _coolingMultiplier * deltaTime;
        Temperature = Mathf.Clamp(Temperature, MinTemperature, MaxTemperature);

        if (!Mathf.Approximately(Temperature, previousTemperature))
            OnTemperatureChanged?.Invoke(Temperature);
    }

    // Точка расширения: внешний нагрев (костёр и т.п.)
    public void AddHeat(float amount)
    {
        if (amount <= 0) return;

        Temperature = Mathf.Clamp(Temperature + amount, MinTemperature, MaxTemperature);
        OnTemperatureChanged?.Invoke(Temperature);
    }

    // Точка расширения: бонусы/дебаффы к скорости охлаждения (топливо, экипировка)
    public void SetCoolingMultiplier(float multiplier)
    {
        _coolingMultiplier = multiplier;
    }

    // Точка расширения: временная блокировка охлаждения (дом)
    public void SetCoolingBlocked(bool blocked)
    {
        _coolingBlocked = blocked;
    }
}

public class TemperatureControllerSettings
{
    public float MaxTemperature { get; set; } = 100f;
    public float MinTemperature { get; set; } = 0f;
    public float InitialTemperature { get; set; } = 100f;

    public float MorningWarmingRate { get; set; } = 1.0f;
    public float DayWarmingRate { get; set; } = 1.5f;
    public float EveningCoolingRate { get; set; } = 0.2f;
    public float NightCoolingRate { get; set; } = 0.5f;

    public float FreezeDamagePerSecond { get; set; } = 1f;
}
