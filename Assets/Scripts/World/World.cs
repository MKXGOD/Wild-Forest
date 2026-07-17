using UnityEngine;

public class World : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private EnemySpawnerManager _enemySpawnerManager;
    [SerializeField] private LightingController _lightingController;
    [SerializeField] private GameOverUI _gameOverUI;

    private TimeSystem _timeSystem;
    private TimeStateMachine _stateMachine;

    public PlayerController Player => _player;
    public TimeSystem TimeSystem => _timeSystem;
    public TimeStateMachine StateMachine => _stateMachine;
    
    public void Start()
    {
        _player.Init(100, 10, 5, 10, 6);

        _timeSystem = new TimeSystem();
        _stateMachine = new TimeStateMachine();

        _stateMachine.OnDayPartChanged += _player.SetDayPart;

        _timeSystem.OnDayPartChanged += HandleDayPartChanged;
        _timeSystem.OnDayChanged += HandleDayChanged;

        _timeSystem.OnDayPartChanged += _lightingController.SetDayPart;
        _lightingController.SetDayPart(_timeSystem.CurrentDayPart);

        HandleDayPartChanged(_timeSystem.CurrentDayPart);

        _enemySpawnerManager.Init(this, _player.transform);
        _gameOverUI.Init(this);
    }

    public void Update()
    {
        _timeSystem.Tick(Time.deltaTime);
    }

    private void HandleDayPartChanged(DayPart part)
    {
        switch (part)
        {
            case DayPart.Morning:
                _stateMachine.ChangeState(DayPart.Morning);
                break;

            case DayPart.Day:
                _stateMachine.ChangeState(DayPart.Day);
                break;

            case DayPart.Evening:
                _stateMachine.ChangeState(DayPart.Evening);
                break;

            case DayPart.Night:
                _stateMachine.ChangeState(DayPart.Night);
                break;
        }
    }

    private void HandleDayChanged(int day)
    {
        Debug.Log($"New Day: {day}");
    }
}
