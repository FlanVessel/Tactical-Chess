using UnityEngine;
using System.Collections.Generic;

public class PerBoardOccupancy : MonoBehaviour
{
    private Dictionary<Vector3Int, PerUnit> _unitCells = new Dictionary<Vector3Int, PerUnit>();
    
    public PerUnit UnitAt(Vector3Int cell)
    {
        PerUnit perUnit;
        _unitCells.TryGetValue(cell, out perUnit);
        return perUnit;
    }

    public bool RegisterUnit(PerUnit perUnit, Vector3Int cell)
    {
        _unitCells.Add(cell, perUnit);
        return true;
    }

    public bool MoveUnit(PerUnit perUnit, Vector3Int origin, Vector3Int destination)
    {
        PerUnit unitAtOrigin = UnitAt(origin);  //buscamos una unidad que se encuentre en origen y lo guardamos en unitAtOrigin
        
        if (unitAtOrigin != perUnit) return false;

        if (_unitCells.ContainsKey(destination)) return false;

        _unitCells.Remove(origin);  //remueve
        _unitCells.Add(destination, perUnit);  //agrega

        return true;
    }

    public void RemoveUnit(PerUnit perUnit)
    {
        if (perUnit == null) return;

        Vector3Int cell = perUnit.CurrentCell;

        if (UnitAt(cell) == perUnit) _unitCells.Remove(cell);
    }

    public bool AllDeathUnit(int player)
    {
        foreach (PerUnit unit in _unitCells.Values)
        {
            if (unit == null || unit.IsDead) continue;

            if (player == 1 && unit is PerUnitPawn) return true;
            if (player == 2 && unit is PerUnitEnemy) return true;
        }

        return false;
    }
}
