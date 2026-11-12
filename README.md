# Mastermind in Minecraft

A Mastermind game built inside Minecraft Bedrock Edition from redstone, buttons and command blocks. A C# program generates the Minecraft world and saves it as a `.mcworld` file that Minecraft can import.

The game itself is not built yet. For now the program makes the simplest possible world: a flat world with nothing in it.

## Download

Download the latest world: https://github.com/langnox/mastermind-minecraft/releases/latest/download/Mastermind.mcworld

Every change to the code is published automatically as a new release. Older versions are on the releases page at https://github.com/langnox/mastermind-minecraft/releases.

## Importing the world into Minecraft

You need Minecraft Bedrock Edition. This is the version for Windows, consoles, phones and tablets, not the Java Edition.

Open the downloaded `Mastermind.mcworld` file. Minecraft starts and imports the world. The new world is called Mastermind and appears in your world list.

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

## License

The project is licensed under the MIT License. See the `LICENSE` file.
