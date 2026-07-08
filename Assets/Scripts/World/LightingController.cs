using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightingController : MonoBehaviour
{
    [SerializeField] private Light2D _globalLight;

    [SerializeField] private float _transitionDuration = 5f;

    [Header("Morning")]
    [SerializeField] private Color _morningColor = Color.white;
    [SerializeField] private float _morningIntensity = .7f;

    [Header("Day")]
    [SerializeField] private Color _dayColor = Color.white;
    [SerializeField] private float _dayIntensity = 1f;

    [Header("Evening")]
    [SerializeField] private Color _eveningColor = new(1f, 0.8f, 0.6f);
    [SerializeField] private float _eveningIntensity = .6f;

    [Header("Night")]
    [SerializeField] private Color _nightColor = new(0.3f, 0.4f, 0.8f);
    [SerializeField] private float _nightIntensity = 0.2f;

    private Color _targetColor;
    private float _targetIntensity;

    private void Update()
    {
        _globalLight.color = Color.Lerp(_globalLight.color, _targetColor, Time.deltaTime / _transitionDuration);
        _globalLight.intensity = Mathf.Lerp(_globalLight.intensity, _targetIntensity, Time.deltaTime / _transitionDuration);
    }

    public void SetDayPart(DayPart part)
    {
        switch (part)
        {
            case DayPart.Morning:
                _targetColor = _morningColor;
                _targetIntensity = _morningIntensity;
                break;

            case DayPart.Day:
                _targetColor = _dayColor;
                _targetIntensity = _dayIntensity;
                break;

            case DayPart.Evening:
                _targetColor = _eveningColor;
                _targetIntensity = _eveningIntensity;
                break;

            case DayPart.Night:
                _targetColor = _nightColor;
                _targetIntensity = _nightIntensity;
                break;
        }
    }
}
