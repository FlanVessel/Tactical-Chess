using TMPro;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    [Header("Referencias para cargar el nivel")]
    [SerializeField] private PerlingMapController perlingMapController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Spawner spawnerController;
    [SerializeField] private PerBoardOccupancy perBoardOccupancy;
    [SerializeField] private PerTurnManager perTurnManager;
    
    [Header("Inicio del TileSelected")]
    [SerializeField] private Vector3Int initialCell;
    
    [Header("Panel de Victoria")]
    [SerializeField] private GameObject pawnVictoryPanel;
    [SerializeField] private GameObject slimesVictoryPanel;

    public bool IsGameOver { get; private set; }

    private void Start()
    {
        LoadLevelMap();
    }

    private void LoadLevelMap()
    {
        perlingMapController.GenerateMap();
        
        playerController.ConfigPlayer(perlingMapController, perlingMapController.SelectionTilemap, initialCell, perBoardOccupancy, perlingMapController.HightlightTilemap, perTurnManager, this);
        
        spawnerController.ConfigSpawner(perlingMapController, perBoardOccupancy);
        spawnerController.SpawnAll();
    }

    public void VictorPanel()
    {
        int currentPlayer = perTurnManager.CurrentPlayer;
        int rival = currentPlayer == 1 ? 2 : 1;

        if (perBoardOccupancy.AllDeathUnit(rival)) return;
        
        IsGameOver = true;

        if (currentPlayer == 1)
        {
            pawnVictoryPanel.SetActive(true);
        }
        else
        {
            slimesVictoryPanel.SetActive(true);
        }
    }
}
