using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerControllerMainMenu : MonoBehaviour
{
    [Header("Menu Principal")] 
    [SerializeField] private Button playButton;
    [SerializeField] private GameObject configPanel;

    private void Awake()
    {
        configPanel.SetActive(false);
    }
    
    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }
    
    public void LoadScene()
    {
        SceneManager.LoadScene("PerlinScene");
    }

    public void ConfiguredMenu()
    {
        configPanel.SetActive(true);
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }
}
