using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("TileBase de Selected")] 
    [SerializeField] private TileBase selectedTileBase;
    
    [Header("TileBase de Hightlight")]
    [SerializeField] private TileBase hightlightTileBase;
    
    private PerlingMapController _mapController;
    private PerBoardOccupancy _perBoardOccupancy;
    
    private Vector3Int _cellPosition;
    
    private PlayerInput _playerInput;

    private InputAction _moveAction;
    private InputAction _confirmAction;
    
    private Tilemap _selectedTilemap;
    private Tilemap _hightlightTilemap;
    
    private PerUnitPawn _selectedPawn;

    private bool _movementLocked;
    
    public PerUnitPawn SelectedPawn => _selectedPawn;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions.FindAction("Player/Move");
        _confirmAction = _playerInput.actions.FindAction("Player/Confirm");
    }

    private void OnEnable()
    {
        _moveAction.performed += SelectedMove;
        _moveAction.canceled += MoveCancel;

        _confirmAction.performed += ConfirmSelection;
    }

    private void OnDisable()
    {
        _moveAction.performed -= SelectedMove;
        _moveAction.canceled -= MoveCancel;
        
        _confirmAction.performed -= ConfirmSelection;
    }

    public void ConfigPlayer(PerlingMapController perlingMapController, Tilemap selectedTilemap, Vector3Int cellPosition, PerBoardOccupancy perBoardOccupancy, Tilemap hightlightTilemap)
    {
        _mapController = perlingMapController;
        _selectedTilemap = selectedTilemap;
        _cellPosition = cellPosition;
        _perBoardOccupancy = perBoardOccupancy;
        _hightlightTilemap = hightlightTilemap;
        
        ShowSelection();
    }
    
    //Todo lo de aqui es para mover el tile select 
    //Movimiento del Tile en vectores3int con valores del control o teclado de vectores2

    private void SelectedMove(InputAction.CallbackContext ctx)
    {
        if (_movementLocked) return;
        
        Vector2 input = ctx.ReadValue<Vector2>();
        float miniumInput = 0.5f;
        Vector3Int direction = Vector3Int.zero;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            if (input.x > miniumInput)
            {
                direction = Vector3Int.right;
            }
            else if (input.x < -miniumInput)
            {
                direction = Vector3Int.left;
            }
        }
        else
        {
            if (input.y > miniumInput)
            {
                direction = Vector3Int.up;
            }
            else if (input.y < -miniumInput)
            {
                direction = Vector3Int.down;
            }
        }
        
        if (direction == Vector3Int.zero) return;
        
        //_movementLocked  = true;
        
        Vector3Int cell = _cellPosition + direction;

        if (_mapController.CellExists(cell))
        {
            _cellPosition = cell;
            ShowSelection();
        }
    }
    
    private void MoveCancel(InputAction.CallbackContext ctx)
    {
        _movementLocked = false;
    }
    
    //Mostrar el tile (directamente lo actualizamos cuando lo movemos, limpiando su anterior movimiento
    
    private void ShowSelection()
    {
        _selectedTilemap.ClearAllTiles();
        _selectedTilemap.SetTile(_cellPosition, selectedTileBase);
    }
    
    //Cuando se llama la confirmacion, pasa...
    
    private void ConfirmSelection(InputAction.CallbackContext ctx)
    {
        //Si presionas en un peon, llamamos a Move para moverlo.
        if (_selectedPawn != null)
        {
            MoveSelection();
            return;
        }
        
        //Si confirmas encima de una casilla vacia.
        PerUnit perUnitAtCell = _perBoardOccupancy.UnitAt(_cellPosition);
        if (perUnitAtCell == null)
        {
            Debug.Log("No hay seleccion. Apuntaste a la nada?.");
            return;
        }
        
        //Si confirmas encima de un enemigo.
        PerUnitPawn perUnitPawnAtCell = perUnitAtCell as PerUnitPawn;
        if (perUnitPawnAtCell == null)
        {
            Debug.Log("Esto es un enemigo");
            return;
        }
        
        //Si presionas encima de un Peon.
        _selectedPawn = perUnitPawnAtCell;
        ShowHiglight();
        Debug.Log("Peon seleccionado.");
    }

    private void MoveSelection()
    {
        Vector3Int origin = _selectedPawn.CurrentCell;
        Vector3Int destination = _cellPosition;
        
        int distanceX = Mathf.Abs(origin.x - destination.x);
        int distanceY = Mathf.Abs(origin.y - destination.y);
        
        int distance = distanceX + distanceY;
        int movementPawn = _selectedPawn.MovementPoints;

        if (distance > movementPawn)
        {
            Debug.Log("Los puntos de movimiento no son suficientes para llegar.");
            return;
        }
        
        PerUnit unitAtDestination = _perBoardOccupancy.UnitAt(destination);

        //Por si el jugador al confirmar un peon lo pone encima de un enemigo.
        if (unitAtDestination is PerUnitEnemy)
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("Este es un enemigo. No puedes colocarlo aqui.");
            return;
        }

        //Por si el jugador al confirmar un peon lo coloca encima de un peon? Alguien realmente lo haria?
        if (unitAtDestination is PerUnitPawn)
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("Estas intentando colocar encima de otro Peon?");
            return;
        }

        //Si la casilla es un obstaculo. No podras colocar el peon.
        if (!_mapController.IsWalkable(destination))
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("Esta casilla es un obstaculo.");
            return;
        }

        bool moved = _perBoardOccupancy.MoveUnit(_selectedPawn, origin, destination);
        
        if (!moved)
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("No se movera el peon");
            return;
        }
        
        _selectedPawn.SetCurrentCell(destination);

        Vector3 worldPos = _mapController.BoardTilemap.GetCellCenterWorld(destination);
        _selectedPawn.transform.position = worldPos;

        Debug.Log($"Peon se movera de {origin} a {destination}.");

        _selectedPawn = null;
        _hightlightTilemap.ClearAllTiles();
    }

    private void ShowHiglight()
    {
        _hightlightTilemap.ClearAllTiles();
        
        Vector3Int origin = _selectedPawn.CurrentCell;
        int points = _selectedPawn.MovementPoints;
        
        for (int x = -points; x <= points; x++)
        {
            for (int y = -points; y <= points; y++)
            {
                int distance = Mathf.Abs(x) + Mathf.Abs(y);

                if (distance == 0 || distance > points) continue;
                
                Vector3Int cell = origin + new Vector3Int(x, y, 0);

                if (!_mapController.IsWalkable(cell)) continue;
                
                if (_perBoardOccupancy.UnitAt(cell) != null) continue;

                _hightlightTilemap.SetTile(cell, hightlightTileBase);
            }
        }
    }

}
