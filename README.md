# Mastermind in Minecraft

A Mastermind game built inside Minecraft Bedrock Edition from redstone, buttons and command blocks. A C# program generates the Minecraft world and saves it as a `.mcworld` file that Minecraft can import.

## Download

Download the latest world: https://github.com/langnox/mastermind-minecraft/releases/latest/download/Mastermind.mcworld

Every change to the code is published automatically as a new release. Older versions are on the releases page at https://github.com/langnox/mastermind-minecraft/releases.

## Importing the world into Minecraft

You need Minecraft Bedrock Edition. This is the version for Windows, consoles, phones and tablets, not the Java Edition.

Open the downloaded `Mastermind.mcworld` file. Minecraft starts and imports the world. The new world is called Mastermind and appears in your world list.

Delete any older Mastermind world first.

## How to play

The goal is to find a secret code of four colors. Each color is a wool block, and the game picks the code at random. There are six colors (red, orange, yellow, lime, blue and purple), and a color can appear more than once. You have 10 guesses.

The board is a tall wall with one row for each guess. The bottom row is the first guess. You start next to a ladder at the foot of the wall, and the ladder reaches the higher rows.

This version is not finished. Only New game and placing wool work. Submit and Clear row do not work yet, so the game cannot score your guess.

The three buttons are at the foot of the wall. From left to right they are Clear row, Submit and New game. A sign above each button says what it does.

1. Press the New game button. The game picks a new code and clears the board. You are put in Adventure mode, and your hotbar fills with wool in the six colors and shears.
2. Place wool in the four slots of the bottom row. You can only place wool on the gold blocks, and you can break wool with the shears.

## Getting the code onto your machine

You need Git, a free program that copies projects like this one onto your computer.

Once it is installed, open a terminal and type these two commands, pressing Enter after each:

```sh
git clone https://github.com/langnox/mastermind-minecraft.git
cd mastermind-minecraft
```

The first command downloads the project into a new folder called `mastermind-minecraft`. The second moves the terminal into that folder, which is where the commands below must be run.

## Building the world on your machine

You need the .NET 11 SDK. You can get it from https://dotnet.microsoft.com/download.

Run this command:

```sh
dotnet run --project src/MastermindMinecraft
```

The program writes the world to `output/Mastermind.mcworld`. Open that file to import it into Minecraft.

To run the tests, use this command:

```sh
dotnet test
```

## License

The project is licensed under the MIT License. See the `LICENSE` file.
