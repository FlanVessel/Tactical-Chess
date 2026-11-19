using UnityEngine;
using System.Collections.Generic;
using System.Numerics;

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
        PerUnit unitAtDestination = UnitAt(destination);  //buscamos una unidad que se encuentre en destino y guardamos en unitAtDestination

        _unitCells.Remove(origin);  //remueve
        _unitCells.Add(destination, perUnit);  //agrega

        return true;
    }
}
