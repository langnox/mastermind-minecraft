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

The board is a tall wall with one row for each guess. The bottom row is the first guess. You start next to a ladder at the foot of the wall, and the ladder reaches the higher rows. You cannot fall off the platform.

The three buttons are at the foot of the wall. From left to right they are Clear row, Submit and New game. A sign above each button says what it does.

1. Press the New game button. The game picks a new code and clears the board. You are put in Adventure mode, and your hotbar fills with wool in the six colors and shears.
2. Place wool in the four slots of the active row. The active row is the one with gold blocks, and you can only place wool on gold.
3. Press Submit. The game scores your guess with black and white blocks next to the row. A black block means one wool has the right color in the right place. A white block means one wool has a right color in the wrong place. The blocks are not in the same order as the slots.
4. If the code is not cracked, the gold moves up to the next row. Repeat from step 2.
5. You win when all four blocks are black. You lose when the 10th guess is wrong. Either way, the code is shown at the top of the wall. The words "you win" or "you lose" also appear on the far side of the platform, behind you.

If you place a wool block in the wrong slot, break it with the shears, or press Clear row to remove all the wool from the active row. Wool in rows you already submitted cannot be broken.

The game also tells you in the chat what it does.

To see how the game works, look behind the wall. Signs there explain the command blocks.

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
