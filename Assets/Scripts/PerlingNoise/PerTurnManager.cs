using UnityEngine;

public class PerTurnManager : MonoBehaviour
{
    public int CurrentPlayer { get; private set; } = 1;
    public int TurnNum { get; private set; } = 1;

    public void EndTurned()
    {
        if (CurrentPlayer == 1)
        {
            CurrentPlayer = 2;
        }
        else
        {
            CurrentPlayer = 1;
        }

        TurnNum++;
    }
}
