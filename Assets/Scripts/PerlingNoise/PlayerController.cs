using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("TileBase de Selected")] 
    [SerializeField] private TileBase selectedTileBase;
    
    [Header("TileBase de Hightlight")]
    [SerializeField] private TileBase hightlightTileBase;
    
    [Header("TileBase de Ataque")]
    [SerializeField] private TileBase attackTileBase;
    
    private PerlingMapController _mapController;
    private PerBoardOccupancy _perBoardOccupancy;
    private PerTurnManager _perTurnManager;
    private LevelController _levelController;
    
    private Vector3Int _cellPosition;
    
    private PlayerInput _playerInput;

    private InputAction _moveAction;
    private InputAction _confirmAction;
    private InputAction _endTurnAction;
    private InputAction _attackAction;
    
    private Tilemap _selectedTilemap;
    private Tilemap _hightlightTilemap;
    
    private PerUnit _selectedPawn;
    
    public PerUnit SelectedPawn => _selectedPawn;

    private bool _movementLocked;
    

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions.FindAction("Player/Move");
        _confirmAction = _playerInput.actions.FindAction("Player/Confirm");
        _endTurnAction = _playerInput.actions.FindAction("Player/EndTurn");
        _attackAction = _playerInput.actions.FindAction("Player/Attack");
    }

    private void OnEnable()
    {
        _moveAction.performed += SelectedMove;
        _moveAction.canceled += MoveCancel;

        _confirmAction.performed += ConfirmSelection;

        _endTurnAction.performed += EndTurnAction;

        _attackAction.performed += AttackSelection;
    }

    private void OnDisable()
    {
        _moveAction.performed -= SelectedMove;
        _moveAction.canceled -= MoveCancel;
        
        _confirmAction.performed -= ConfirmSelection;
        
        _endTurnAction.performed -= EndTurnAction;
        
        _attackAction.performed -= AttackSelection;
    }

    public void ConfigPlayer(PerlingMapController perlingMapController, Tilemap selectedTilemap, Vector3Int cellPosition, PerBoardOccupancy perBoardOccupancy, Tilemap hightlightTilemap, PerTurnManager perTurnManager, LevelController levelController)
    {
        _mapController = perlingMapController;
        _selectedTilemap = selectedTilemap;
        _cellPosition = cellPosition;
        _perBoardOccupancy = perBoardOccupancy;
        _hightlightTilemap = hightlightTilemap;
        _perTurnManager = perTurnManager;
        _levelController = levelController;
        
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
        
        _movementLocked  = true;
        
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
        PerUnit unit = _perBoardOccupancy.UnitAt(_cellPosition);
        
        //Si presionas en un peon, llamamos a Move para moverlo.
        if (_selectedPawn != null && (unit == null || !BelongsToCurrentPlayer(unit)))
        {
            MoveSelection();
            return;
        }
        
        //Si confirmas encima de una casilla vacia.
        if (unit == null)
        {
            Debug.Log("No hay seleccion. Apuntaste a la nada?.");
            return;
        }
        
        //Si confirmas encima de uno que no sea tuyo.
        if (!BelongsToCurrentPlayer(unit))
        {
            Debug.Log("Esa unidad no pertenece al jugador que esta jugando ahorita mismo. Sueltalo ni que fuera tu ex para seguir.");
            return;
        }
        
        //Si presionas encima de un Peon.
        _selectedPawn = unit;
        
        //Preguntamos si ya lo movimos
        if (unit.CanMove(_perTurnManager.TurnNum))
        {
            ShowHiglight();
        }
        else
        {
            _hightlightTilemap.ClearAllTiles();
        }
        
        ShowAttackHighlights();
        
        Debug.Log("Peon seleccionado.");
    }

    private void MoveSelection()
    {
        int turnNumber = _perTurnManager.TurnNum;

        if (!_selectedPawn.CanMove(turnNumber))
        {
            Debug.Log("Ya la moviste.");
            return;
        }
        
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

        //Por si el jugador al confirmar encima de una pieza que no sea suya.
        if (unitAtDestination !=  null && !BelongsToCurrentPlayer(unitAtDestination))
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("Este es un enemigo. No puedes colocarlo aqui.");
            return;
        }

        //Por si el jugador al confirmar un peon lo coloca encima de un aliado? Alguien realmente lo haria?
        if (unitAtDestination != null)
        {
            _selectedPawn = null;
            _hightlightTilemap.ClearAllTiles();
            Debug.Log("Estas intentando colocar encima de otro tuyo?");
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

        _selectedPawn.MarkMove(turnNumber);
        _selectedPawn = null;
        _hightlightTilemap.ClearAllTiles();
    }
    
    //Para mostrar las casillas que son alcanzables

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
    
    //Mostramos casillas que pueden atacar
    
    private void ShowAttackHighlights()
    {
        if (_selectedPawn == null || attackTileBase == null) return;
        if (!_selectedPawn.CanAttack(_perTurnManager.TurnNum)) return;

        Vector3Int origin = _selectedPawn.CurrentCell;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                Vector3Int cell = origin + new Vector3Int(x, y, 0);
                PerUnit target = _perBoardOccupancy.UnitAt(cell);

                if (target != null && !BelongsToCurrentPlayer(target))
                {
                    _hightlightTilemap.SetTile(cell, attackTileBase);
                }
            }
        }
    }
    
    //Al final de los turnos

    private void EndTurnAction(InputAction.CallbackContext ctx)
    {
        _selectedPawn = null;
        _hightlightTilemap.ClearAllTiles();
        _perTurnManager.EndTurned();
    }

    private bool BelongsToCurrentPlayer(PerUnit unit)
    {
        if (_perTurnManager.CurrentPlayer == 1)
        {
            return unit is PerUnitPawn;
        }

        return unit is PerUnitEnemy;
    }
    
    //El ataque

    private void AttackSelection(InputAction.CallbackContext ctx)
    {
        if (_selectedPawn == null || !BelongsToCurrentPlayer(_selectedPawn))
        {
            Debug.Log("Primero selecciona una unidad de tu equipo.");
            return;
        }
        
        int turnNumber = _perTurnManager.TurnNum;

        if (!_selectedPawn.CanAttack(turnNumber))
        {
            Debug.Log("Ya te lo gastaste.");
            return;
        }
        
        PerUnit target = _perBoardOccupancy.UnitAt(_cellPosition);

        if (target == null || BelongsToCurrentPlayer(target))
        {
            Debug.Log("Apunta a una unidad rival.");
            return;
        }
        
        Vector3Int origin = _selectedPawn.CurrentCell;
        int distanceX = Mathf.Abs(target.CurrentCell.x - origin.x);
        int distanceY = Mathf.Abs(target.CurrentCell.y - origin.y);

        if (distanceX != 1 || distanceY != 1) return;

        int damage = _selectedPawn.AttackDamage;
        target.TakeDamage(damage);
        _selectedPawn.MarkAttack(turnNumber);
        
        Debug.Log($"{_selectedPawn} ataco a {target}. Vida restante: {target.CurrentHealth}.");

        if (target.IsDead)
        {
            _perBoardOccupancy.RemoveUnit(target);
            Destroy(target.gameObject);
            _levelController.VictorPanel();
        }

        _selectedPawn = null;
        _hightlightTilemap.ClearAllTiles();
    }
}
