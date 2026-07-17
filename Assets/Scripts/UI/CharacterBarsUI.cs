using UnityEngine;
using UnityEngine.UI;

public class CharacterBarsUI : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider temperatureSlider;


    private void Start()
    {
        playerController.OnHealthChanged += UpdateHealth;
        playerController.OnTemperatureChanged += UpdateTemperature;

        healthSlider.minValue = 0;
        healthSlider.maxValue = 1;
        
        temperatureSlider.minValue = 0;
        // TODO убрать жёстко заданное значение и сделать его динамическим, чтобы оно соответствовало максимальной температуре игрока
        temperatureSlider.maxValue = 100; // максимальная температура, которую может достичь игрок 
    }


    private void OnDestroy()
    {
        if(playerController != null)
            playerController.OnHealthChanged -= UpdateHealth;

        if(playerController != null)
            playerController.OnTemperatureChanged -= UpdateTemperature;
    }


    private void UpdateHealth(float current, float max)
    {
        healthSlider.value = current / max;
    }

    private void UpdateTemperature(float temperature)
    {
        temperatureSlider.value = temperature;
    }
}
