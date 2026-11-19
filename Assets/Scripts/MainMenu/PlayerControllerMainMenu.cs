using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerControllerMainMenu : MonoBehaviour
{
    [Header("Menu Principal")] 
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button playButton;
    
    [Header("Config")]
    [SerializeField] private GameObject configPanel;
    [SerializeField] private Button configButton;

    private void Awake()
    {
        configPanel.SetActive(false);
    }
    
    private void Start()
    {
        //EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }
    
    public void LoadScene()
    {
        SceneManager.LoadScene("PerlinScene");
    }

    public void ConfiguredMenu()
    {
        //menuPanel.SetActive(false);
        configPanel.SetActive(true);
        
        EventSystem.current.SetSelectedGameObject(configButton.gameObject);
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }

    public void ExitConfigPanel()
    {
        configPanel.SetActive(false);
        //menuPanel.SetActive(true);
        
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }
}
