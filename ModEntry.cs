using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace PassingGreetings;

internal sealed class ModEntry : Mod
{
    private ModConfig Config = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        Config.Normalize();

        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;

        Monitor.Log(
            $"Enabled: {Config.Enabled}. Daily chat triggers within {Config.ProximityRadius:0.##} tiles.",
            LogLevel.Info
        );
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        IGenericModConfigMenuApi? api =
            Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(
                "spacechase0.GenericModConfigMenu"
            );

        if (api is null)
        {
            Monitor.Log(
                "Generic Mod Config Menu wasn't found. The mod will use config.json; install Generic Mod Config Menu to edit settings in-game.",
                LogLevel.Warn
            );
            return;
        }

        api.Register(
            ModManifest,
            reset: () => Config = new ModConfig(),
            save: () =>
            {
                Config.Normalize();
                Helper.WriteConfig(Config);
            }
        );

        api.AddParagraph(ModManifest, () =>
            "Automatically completes the daily talk interaction when you walk close to an NPC. Changes apply immediately after saving.");

        // General settings
        api.AddBoolOption(
            ModManifest,
            getValue: () => Config.Enabled,
            setValue: value => Config.Enabled = value,
            name: () => "Enable automatic daily chat",
            tooltip: () => "Turn proximity-based daily conversations on or off."
        );

        api.AddNumberOption(
            ModManifest,
            getValue: () => Config.ProximityRadius,
            setValue: value => Config.ProximityRadius = value,
            name: () => "Detection radius (tiles)",
            tooltip: () => "Maximum distance between you and an NPC. Measured in tiles.",
            min: ModConfig.MinRadius,
            max: ModConfig.MaxRadius,
            interval: 0.5f,
            formatValue: value => $"{value:0.0} tiles"
        );

        api.AddNumberOption(
            ModManifest,
            getValue: () => Config.CheckIntervalTicks,
            setValue: value => Config.CheckIntervalTicks = value,
            name: () => "Detection frequency (ticks)",
            tooltip: () => "How often nearby NPCs are checked. Lower values react faster but check more often.",
            min: ModConfig.MinCheckIntervalTicks,
            max: ModConfig.MaxCheckIntervalTicks,
            interval: 1
        );

        api.AddNumberOption(
            ModManifest,
            getValue: () => Config.FriendshipPoints,
            setValue: value => Config.FriendshipPoints = value,
            name: () => "Friendship points per chat",
            tooltip: () => "Vanilla daily talking normally gives 20 friendship points. Higher values act as a cheat.",
            min: ModConfig.MinFriendshipPoints,
            max: ModConfig.MaxFriendshipPoints,
            interval: 5
        );

        // NPC response settings
        api.AddSectionTitle(
            ModManifest,
            () => "NPC responses"
        );

        api.AddBoolOption(
            ModManifest,
            getValue: () => Config.ShowNpcGreeting,
            setValue: value => Config.ShowNpcGreeting = value,
            name: () => "Show NPC response",
            tooltip: () => "Display a response above the NPC."
        );

        api.AddTextOption(
            ModManifest,
            getValue: () => Config.NpcGreetingText,
            setValue: value => Config.NpcGreetingText = value,
            name: () => "NPC response",
            tooltip: () => $"Text displayed above the NPC (max {ModConfig.MaxGreetingLength} characters; longer text is shortened when saved)."
        );

        api.AddNumberOption(
            ModManifest,
            getValue: () => Config.NpcGreetingDelayTicks,
            setValue: value => Config.NpcGreetingDelayTicks = value,
            name: () => "NPC response delay",
            tooltip: () => "Delay before the NPC responds. 60 ticks is approximately one second.",
            min: ModConfig.MinGreetingDelayTicks,
            max: ModConfig.MaxGreetingDelayTicks,
            interval: 3,
            formatValue: value => $"{value / 60f:0.0}s"
        );

        Monitor.Log("Registered settings with Generic Mod Config Menu.", LogLevel.Info);
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        // IsPlayerFree also covers menus, events, fades and minigames.
        if (!Config.Enabled || !Context.IsPlayerFree)
            return;

        int interval = Math.Max(1, Config.CheckIntervalTicks);

        if (e.Ticks % (uint)interval != 0)
            return;

        Farmer player = Game1.player;
        GameLocation location = player.currentLocation;

        float radiusSquared =
            Config.ProximityRadius * Config.ProximityRadius;

        foreach (NPC npc in location.characters)
        {
            // Skip hidden NPCs and ones the player couldn't normally talk to.
            if (npc.IsInvisible || !npc.CanSocialize)
                continue;

            // Only process NPCs with an existing friendship record.
            if (!player.friendshipData.TryGetValue(
                npc.Name,
                out Friendship friendship))
            {
                continue;
            }

            if (friendship.TalkedToToday)
                continue;

            if (Vector2.DistanceSquared(player.Tile, npc.Tile) > radiusSquared)
                continue;

            // Complete daily chat and award friendship.
            player.changeFriendship(Config.FriendshipPoints, npc);
            friendship.TalkedToToday = true;

            // Show the NPC response. preTimer is in milliseconds and the game
            // handles the delay, so no pending-greeting queue is needed.
            if (Config.ShowNpcGreeting &&
                !string.IsNullOrWhiteSpace(Config.NpcGreetingText))
            {
                int delayMs = Config.NpcGreetingDelayTicks * 1000 / 60;

                npc.showTextAboveHead(
                    Config.NpcGreetingText,
                    preTimer: delayMs
                );
            }

            Monitor.Log(
                $"Automatically completed daily chat with {npc.Name}.",
                LogLevel.Info
            );
        }
    }
}
