using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winView;
    [SerializeField] private GameObject loseView;

    private World world;

    // TODO вынести логику в отдельный класс менеджер
    public void Init(World world)
    {
        this.world = world;
        
        world.Player.OnDied += ShowLosePanel;
        world.TimeSystem.OnDayChanged += ShowWinPanel;
    }

    public void ShowWinPanel(int dayNumber)
    {
        if (dayNumber >= 2 && world.Player.CurrentHealth > 0)
        {
            
            gameOverPanel.SetActive(true);
            loseView.SetActive(false);
            winView.SetActive(true);
        }
    }
    public void ShowLosePanel()
    {
        gameOverPanel.SetActive(true);
        winView.SetActive(false);
        loseView.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
