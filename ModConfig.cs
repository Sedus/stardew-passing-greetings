namespace PassingGreetings;

internal sealed class ModConfig
{
    // Limits: the single source of truth, used by Normalize() and the config menu.
    public const float MinRadius = 0.5f;
    public const float MaxRadius = 10f;
    public const int MinCheckIntervalTicks = 1;
    public const int MaxCheckIntervalTicks = 120;
    public const int MinFriendshipPoints = 0;
    public const int MaxFriendshipPoints = 1000;
    public const int MinGreetingDelayTicks = 0;
    public const int MaxGreetingDelayTicks = 120;
    public const int MaxGreetingLength = 30;
    public const string DefaultGreetingText = "Hey!";

    /// <summary>Whether automatic daily chat is enabled.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Maximum distance from the farmer to an NPC, measured in tiles.</summary>
    public float ProximityRadius { get; set; } = 2.0f;

    /// <summary>How often to check nearby NPCs, measured in game update ticks.</summary>
    public int CheckIntervalTicks { get; set; } = 15;

    /// <summary>Friendship points awarded for the daily chat.</summary>
    public int FriendshipPoints { get; set; } = 20;

    /// <summary>Whether the NPC displays a response.</summary>
    public bool ShowNpcGreeting { get; set; } = true;

    /// <summary>Text displayed above the NPC.</summary>
    public string NpcGreetingText { get; set; } = DefaultGreetingText;

    /// <summary>Delay before the NPC responds, measured in ticks.</summary>
    public int NpcGreetingDelayTicks { get; set; } = 18;

    /// <summary>Clamp every value into its valid range and clean up the greeting text.</summary>
    public void Normalize()
    {
        ProximityRadius = Math.Clamp(ProximityRadius, MinRadius, MaxRadius);
        CheckIntervalTicks = Math.Clamp(CheckIntervalTicks, MinCheckIntervalTicks, MaxCheckIntervalTicks);
        FriendshipPoints = Math.Clamp(FriendshipPoints, MinFriendshipPoints, MaxFriendshipPoints);
        NpcGreetingDelayTicks = Math.Clamp(NpcGreetingDelayTicks, MinGreetingDelayTicks, MaxGreetingDelayTicks);

        string text = (NpcGreetingText ?? DefaultGreetingText).Trim();
        if (text.Length > MaxGreetingLength)
            text = text[..MaxGreetingLength].TrimEnd();

        NpcGreetingText = text;
    }
}
