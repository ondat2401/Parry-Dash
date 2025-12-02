// GameManager.cs
using UnityEngine;
using System;
using OTD.Utils.Patterns;

public class GameManager : SingletonMono<GameManager> {
    public GameState State { get; private set; } = GameState.Menu;

    public event Action<GameState> OnStateChanged;
    public void SetState(GameState newState) {
        if (State == newState) return;
        State = newState;
        OnStateChanged?.Invoke(newState);
    }

    // Simple helpers
    public void StartGame() => SetState(GameState.Playing);
    public void PauseGame() => SetState(GameState.Paused);
    public void EndGame() => SetState(GameState.GameOver);
}
