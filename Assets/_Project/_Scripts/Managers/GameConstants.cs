// Constants.cs
using UnityEngine;

public enum GameState {
    Menu,
    Playing,
    Paused,
    GameOver
}

public static class GameConstants {
    public const float GAME_WIDTH = 8f;
    public const float PLAYER_SPEED = 6f;
    public const float PLAYER_JUMP_FORCE = 8f;
    public const float PROJECTILE_SPEED = 12f;
    public const float PROJECTILE_LIFETIME = 3f;
}
