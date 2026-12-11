# Final Project: Pirate Treasure Adventure

## Description

This is a text-based adventure game written in C#. The player reads a scene and
chooses an option by entering a number.

Your choices set flags that can affect later scenes and endings.

## Requirements

- .NET 10 SDK
- A terminal, such as Command Prompt, PowerShell, or the Visual Studio Code terminal

## How to Run

1. Open a terminal.
2. Change to the project folder:

   ```powershell
   cd final\FinalProject
   ```

3. Run the application:

   ```powershell
   dotnet run
   ```

## How to Play

1. Read the displayed scene.
2. Enter the number shown before the choice you want.
3. Press Enter.
4. Continue choosing options until the game reaches an ending.

Example:

```text
0. Start your journey
1. Prepare for the journey
Choose an option:
```

Enter `0` to choose "Start your journey" or `1` to choose "Prepare for the
journey".

## Troubleshooting

- If `dotnet` is not recognized, install the .NET 10 SDK and reopen the terminal.
- Enter only one of the numbers displayed for the current scene.
- To stop the game early, press `Ctrl+C`.
