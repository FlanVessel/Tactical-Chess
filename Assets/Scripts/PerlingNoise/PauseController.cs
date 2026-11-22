using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [Header("Menu Pausa")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button configButton;
    [SerializeField] private Button returnButton;
    
    [Header("Menu Config")]
    [SerializeField] private GameObject configMenu;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private PlayerInput _playerInput;

    private InputActionMap _systemActionMap;
    private InputAction _pauseAction;
    
    private bool _isPaused;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _systemActionMap = _playerInput.actions.FindActionMap("System");
        
        _pauseAction = _playerInput.actions.FindAction("Pause");
        
        pauseMenu.SetActive(false);
        configMenu.SetActive(false);
        
        //Los botones de panel Pausa es lo que van a escuchar y ejecutar

        continueButton.onClick.AddListener(LoadScene);
        configButton.onClick.AddListener(ConfigPanel);
        returnButton.onClick.AddListener(ReturnToMenu);
        
        //Los botones de panel Config es lo que van a escuchar y ejecutar
        
        cancelButton.onClick.AddListener(ReturnMenuPanel);
    }

    private void OnEnable()
    {
        _systemActionMap.Enable();
        _pauseAction.performed += Pause;
    }

    private void OnDisable()
    {
        _pauseAction.performed -= Pause;
        _systemActionMap.Disable();
    }

    private void Pause(InputAction.CallbackContext ctx)
    {
        if (_isPaused)
        {
            _isPaused = false;
            pauseMenu.SetActive(false);
            _playerInput.SwitchCurrentActionMap("Player");
            
        }
        else
        {
            _isPaused = true;
            pauseMenu.SetActive(true);
            _playerInput.SwitchCurrentActionMap("UI");
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }
    }
    
    private void LoadScene()
    {
        SceneManager.LoadScene("PerlinScene");
    }

    private void ConfigPanel()
    {
        pauseMenu.SetActive(false);
        configMenu.SetActive(true);
        
        EventSystem.current.SetSelectedGameObject(confirmButton.gameObject);
    }
    
    private void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void ReturnMenuPanel()
    {
        configMenu.SetActive(false);
        pauseMenu.SetActive(true);
        
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }
    
}
