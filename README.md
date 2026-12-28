[![GitHub Release](https://img.shields.io/github/v/release/Solid-Wires/CU-SolidsSensibleCraftables?logo=github)](https://github.com/Solid-Wires/CU-SolidsSensibleCraftables/releases)
[![Nexus Page](https://img.shields.io/endpoint?url=https%3A%2F%2Fgist.githubusercontent.com%2Fradj307%2Fe9a80731ee236cc67fb00b698e75201e%2Fraw%2F5230074dfb1a60fba917a1232f9382fa5cfec5db%2Fendpoint.json)](https://www.nexusmods.com/scavprototype/mods/1218)
[![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/Solid-Wires/CU-SolidsSensibleCraftables/total?logo=github&color=blue)](https://github.com/Solid-Wires/CU-SolidsSensibleCraftables)
![Static Badge](https://img.shields.io/badge/game_version-v1.1.0-green)
![Static Badge](https://img.shields.io/badge/license-MIT-green)

# Description
Adds various crafting recipes that I thought were missing from the game and I wanted to have them available to extend Casualties: Unknown's progression in crafting. 

This mod as of now is only published on Nexus. Releases are also available on Github.

# Installation instructions
You need BepInEx and CUCoreLib (v1.2.1 nightly recommended), as all CU mods require the former and this mod requires the latter modding library in order to register its recipes. Drag and drop this mod's plugin DLL into BepInEx's plugins directory, located in your game folder within BepInEx/plugins.

# Build instructions
I just do dotnet build in this project directory and it should create a .DLL in ./bin/Debug/netstandard2.1. With that being said you need a .NET SDK and its respective compiler to build this project, however you want to do it as long as it builds the library.

# Shout outs
SillyLKH's crafting recipe mods helped me get an understanding about how crafting recipes work in this game. This mod uses a completely different implementation that does not require a third party data-driven recipe library on top of CUCoreLib. It includes more than one recipe included out-of-the-box and allows you to exclude this mod's own recipes in its settings. Also shout out to Jimmyking for maintaining CUCoreLib and BepInEx. Of course, shout out to Orsoniks for creating Casualties: Unknown. 
