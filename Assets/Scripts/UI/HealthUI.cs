using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private Slider slider;


    private void Start()
    {
        playerController.OnHealthChanged += UpdateHealth;
        
        slider.minValue = 0;
        slider.maxValue = 1;
    }


    private void OnDestroy()
    {
        if(playerController != null)
            playerController.OnHealthChanged -= UpdateHealth;
    }


    private void UpdateHealth(float current, float max)
    {
        slider.value = current / max;
    }
}
