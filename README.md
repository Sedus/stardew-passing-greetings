# Passing Greetings

A SMAPI mod for Stardew Valley 1.6 that automatically completes the normal daily NPC talk when you walk close to a villager. No button press and no dialogue window: just walk by, and the day's friendship points are awarded.

## Features

- Completes the daily talk (friendship points and the "talked today" flag) when you come within range of an NPC.
- Triggers once per NPC per day, like vanilla talking.
- Optional speech bubble above the NPC, with configurable text and delay.
- Fully configurable in-game through Generic Mod Config Menu (optional).

## Requirements

- Stardew Valley 1.6 (1.6.15 or later)
- [SMAPI](https://smapi.io/) 4.5.2 or later
- [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) (optional, for in-game settings)

## Installation

1. Install SMAPI.
2. Download the latest release zip from the [Releases](https://github.com/Sedus/stardew-passing-greetings/releases) page.
3. Extract it so you have `Stardew Valley/Mods/PassingGreetings/` containing `manifest.json` and `PassingGreetings.dll`.
4. Launch the game through SMAPI.

## Configuration

With Generic Mod Config Menu installed, open the mod's settings page from the title screen or the in-game Options menu. Changes apply immediately after saving; no restart is needed.

| Setting | Range | Default | Description |
| --- | --- | --- | --- |
| Enable automatic daily chat | on / off | on | Turns the feature on or off. |
| Detection radius | 0.5–10 tiles | 2 | Maximum distance between you and an NPC. |
| Detection frequency | 1–120 ticks | 15 | How often nearby NPCs are checked. Lower reacts faster but checks more often. |
| Friendship points per chat | 0–1000 | 20 | 20 matches vanilla talking. Higher values act as a cheat. |
| Show NPC response | on / off | on | Shows a speech bubble above the NPC. |
| NPC response | up to 30 characters | "Hey!" | Text shown above the NPC. Longer text is shortened when saved. |
| NPC response delay | 0–120 ticks | 18 | Delay before the bubble appears. 60 ticks is about one second. |

### Editing config.json

Without Generic Mod Config Menu, edit `config.json` in the mod folder (it is created the first time you run the game). `config.json` is read at startup, so restart the game after editing it. Out-of-range values are clamped to the limits above, and the response text is trimmed and shortened to 30 characters.

## How it works

- Checks nearby NPCs at the configured interval, using straight-line distance in tiles.
- Only runs while you are free to act: it pauses during menus, events, cutscenes, and minigames.
- Skips hidden NPCs and NPCs you can't normally talk to.
- Ignores NPCs you haven't met yet (no friendship record). Talk to them normally once first.
- Does not open dialogue or simulate dialogue choices. It completes the daily-talk friendship interaction only, so dialogue-based quests and event scripts still need a real conversation.

## Known limitations

- Not tested in multiplayer or split-screen.
- Friendship caps still apply (for example, the cap for NPCs you aren't dating or married to).

## Building from source

Requires a [.NET SDK](https://dotnet.microsoft.com/download) that can build `net6.0` projects (built and tested with the .NET 11 SDK). The project targets `net6.0` because Stardew Valley 1.6 runs on .NET 6; don't change the target framework.

```powershell
dotnet build -c Release
```

The project uses [Pathoschild.Stardew.ModBuildConfig](https://www.nuget.org/packages/Pathoschild.Stardew.ModBuildConfig) to reference the game and SMAPI assemblies and to package the mod. A Release build produces a ready-to-install zip.
