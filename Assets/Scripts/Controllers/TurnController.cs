using UnityEngine;

public class TurnController : MonoBehaviour
{
    private int turnsPassed = -1;

    public void PassTurn()
    {
        turnsPassed++;
        GameData.turnsPassed = turnsPassed;
    }
}
