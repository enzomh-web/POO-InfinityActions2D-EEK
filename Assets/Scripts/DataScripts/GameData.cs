using UnityEngine;

public static class GameData
{
    public static int turnsPassed;
    public enum SceneEnum
    {
        TITLE = 0,
        PLAY = 1,
        CREDITS = 2,
        ENDGAME = 3
    }
}
