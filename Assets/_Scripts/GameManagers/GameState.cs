using UnityEngine;

public static class GameState
{
    public enum GameStages
    {
        TUTORIAL,
        FOREST_1,
        FOREST_2,
        KINGDOM,
        WORLD
    }

    public static GameStages CurrStage { get; private set; } = GameStages.TUTORIAL;
}
