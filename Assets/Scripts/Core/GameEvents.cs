using System;

public static class GameEvents
{
    // Player Events
    public static Action<int, int> OnPlayerHPChanged; // Current, Max
    public static Action<int, int> OnPlayerXPChanged; // Current, NextLevelXP
    public static Action<int> OnPlayerLevelUp; // New Level

    // Game State Events
    public static Action OnPlayerDied;
    public static Action OnWaveIncremented;
}