using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    
    [Header("Screen Settings")]
    public GameObject settingsPanel;
    public UnityEngine.UI.Button fullscreenButton;
    public UnityEngine.UI.Button windowedButton;

    private void Start()
    {
        // Инициализация настроек экрана
        InitializeScreenSettings();
    }

    public void OnPlayButton()
    {
        if (!string.IsNullOrEmpty(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void OnExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    public void OnFullscreenButton()
    {
        SetFullscreenMode(true);
    }
    
    public void OnWindowedButton()
    {
        SetFullscreenMode(false);
    }
    
    private void InitializeScreenSettings()
    {
        // Загружаем сохраненные настройки экрана
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        SetFullscreenMode(isFullscreen);
        
        // Обновляем визуальное состояние кнопок
        UpdateScreenModeButtons();
    }
    
    private void SetFullscreenMode(bool fullscreen)
    {
        if (fullscreen)
        {
            // Полноэкранный режим
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
            PlayerPrefs.SetInt("Fullscreen", 1);
        }
        else
        {
            // Оконный режим
            Screen.SetResolution(1280, 720, false);
            PlayerPrefs.SetInt("Fullscreen", 0);
        }
        
        PlayerPrefs.Save();
        UpdateScreenModeButtons();
    }
    
    private void UpdateScreenModeButtons()
    {
        bool isFullscreen = Screen.fullScreen;
        
        if (fullscreenButton != null)
        {
            // Подсвечиваем активную кнопку
            var fullscreenColors = fullscreenButton.colors;
            fullscreenColors.normalColor = isFullscreen ? Color.green : Color.white;
            fullscreenButton.colors = fullscreenColors;
        }
        
        if (windowedButton != null)
        {
            var windowedColors = windowedButton.colors;
            windowedColors.normalColor = !isFullscreen ? Color.green : Color.white;
            windowedButton.colors = windowedColors;
        }
    }
}


