# StardewAnimalPet

[简体中文](README.md) · **English**　｜　[Download for Windows](#download-for-windows) · [Quick start](#quick-start) · [Basket guide](#basket-guide) · [Saves and updates](#saves-and-updates) · [Build and test](#build-and-test)

**Windows · v1.4.0**　Let a white chicken wander across your desktop, brush a rabbit or watch a duck dive into a pond that appears at its feet. StardewAnimal is an unofficial Stardew Valley desktop pet. It runs offline without a game installation.

<p align="center">
  <img src="docs/images/interactions.png" width="880" alt="A white chicken reacts to clicks, eats, lays an egg, naps and chases a ball. A duck splashes into a pond, swims and dives.">
</p>

## Download for Windows

**[Download StardewAnimal v1.4.0 · Windows portable ZIP (about 990 KiB)](https://github.com/ShaobinAi/StardewAnimalPet/releases/download/v1.4.0/StardewAnimal-Win-v1.4.0.zip)** · [Release notes](https://github.com/ShaobinAi/StardewAnimalPet/releases/tag/v1.4.0) · [SHA-256](https://github.com/ShaobinAi/StardewAnimalPet/releases/download/v1.4.0/StardewAnimal-Win-v1.4.0.zip.sha256)

This repository is private. Sign in to a GitHub account with access. On the release page, choose `StardewAnimal-Win-v1.4.0.zip` under **Assets**. GitHub also lists **Source code** archives for developers.

## Quick start

Extract the entire ZIP to a folder you can write to and double-click `StardewAnimal.exe`. The app requires Windows and .NET Framework 4.x. No installer is needed. The included `NOTICE.txt` contains credits in English and Chinese.

An adult white chicken appears near the bottom right of your main screen on first launch. Each time you start the app, a [copyright notice](docs/images/notice-en.png) appears beside the pet. Click **OK**, let it close after 15 seconds or right-click the animal to open the menu directly.

**New installs start in English.** Right-click your pet and choose **Options → Language → 简体中文** to switch to Chinese. To switch back, open **设置** (the rightmost tab) and choose **English** in the first row. Menus, tray commands and hints change immediately. Existing saves keep their language. Older saves without a language setting open in Chinese.

<p align="center">
  <img src="docs/images/menu4-en.png" width="32%" alt="Options with Language at the top and Start with Windows at the bottom">
  <img src="docs/images/menu0-en.png" width="32%" alt="Actions including Feed, Throw Ball and Lay an Egg">
  <img src="docs/images/menu1-en.png" width="32%" alt="Pets tab showing chickens, a duck, a rabbit and a dinosaur in the Coop">
</p>

## Getting to know your pet

- **Pet the chicken.** Left-click for a heart, a musical note and a question mark in turn. A fourth click within 1.65 seconds makes your pet grumpy and costs one friendship point.
- **Make a pond appear.** Choose **Pets → Coop → Duck**, then **Actions → Go Swimming**. The duck dives for food and climbs back onto shore. At default speed the pond lasts about 12.6 seconds. You can click through the water.
- **Collect your first gift.** Choose a cat under **Pets → Cats**, then select **Actions → Find a Gift**. Click the item to pick it up or wait 10 seconds for automatic pickup.
- **Move or rename a pet.** Drag it to a new spot or another monitor to set its home. Click its name at the top left of the menu and press Enter to save a nickname. Save an empty name to restore the default.

![The 27 adult variants in the Coop, Barn, Cats, Dogs and Other groups](docs/images/animals.png)

One pet appears on your desktop at a time. Each keeps its own nickname, friendship, fullness and energy. For the 13 pets with a baby form, choose **Set to Baby** on the Pets tab. Babies start producing items once they grow up after 3–10 local calendar days. You can also choose **Set to Adult**.

## Basket guide

Your pets share a [basket](docs/images/menu3-en.png) with **25 collectibles**. They produce items on their own, or you can use the **Actions** tab. Each drop costs 5 fullness. Feed your pet first if fullness falls below 18. A rare drop replaces the usual item for that turn.

| Pet | Action | Usual item | Rare drop at 35+ friendship |
| --- | --- | --- | --- |
| White or blue chicken | Lay an Egg | White egg | Large white egg |
| Brown chicken | Lay an Egg | Brown egg | Large brown egg |
| Void chicken | Lay an Egg | Void Egg | — |
| Golden chicken | Lay an Egg | Golden Egg | — |
| Duck | Lay an Egg | Duck Egg | Duck Feather |
| Rabbit | Brush | Wool | Rabbit's Foot |
| Dinosaur | Lay an Egg | Dinosaur Egg | — |
| White or brown cow | Milk | Milk | Large Milk |
| Goat | Milk | Goat Milk | Large Goat Milk |
| Sheep | Shear | Wool, which grows back in about 78 seconds | — |
| Pig | Find Truffles | Truffle | — |
| Ostrich | Lay an Egg | Ostrich Egg | — |
| Any cat | Find a Gift | Shrimp | Cheese |
| Any dog | Find a Gift | Bone Fragment or Stone | Hardwood |
| Green Turtle | Find a Gift | Clam | Coral |
| Iridium Turtle | Find a Gift | Clam | Nautilus Shell |

Check friendship at the bottom of the Pets tab. Each pet starts at 20. Hand-feeding adds 3 points, completing a ball game adds 4 and collecting an item adds 1. Petting adds 2 points when you wait more than 5 seconds between strokes. Five completed feeds take a new pet to 35.

- **Duck Feathers** come from **Lay an Egg**. Swimming restores fullness and adds friendship. Diving does not yield feathers.
- **Rabbit's Foot** has a 17% chance per brushing after the rabbit reaches 35 friendship. For other rare items the chance rises with friendship, from 23% at 35 points to 32% at 50 and 64% at 100.
- **Stone** becomes available after you collect that dog's first gift. On subsequent finds, if the dog doesn't bring Hardwood, it has a 25% chance of bringing Stone.
- **The horse** can trot and chase butterflies. It doesn't produce basket items.

## Desktop options

| Goal | What to do |
| --- | --- |
| Launch at sign-in | Turn on **Options → Start with Windows**. This option is off by default and applies only to the current Windows user. |
| Adjust size and roaming | In [Options](docs/images/menu4-en.png), choose 3× to 7× scaling. Stay put, roam nearby or use the current monitor's work area. |
| Slow down the action | Choose 50%, 75% (default) or 100% speed. Pickup and break reminders still follow real time. |
| Change the weather | Pick Sunny, Wind, Rain, Snow or Storm under [Weather](docs/images/menu2-en.png). Auto simulates weather in three-hour blocks using the local date and time, without location access. |
| Work without interruptions | Toggle always-on-top, animal sounds, click-through or hiding during full-screen apps. Set breaks for 25 or 45 minutes. Click-through lasts for the current session. |
| Use the keyboard | Navigate with the arrow keys, Tab or Shift+Tab. Press Enter or Space to select and Esc to close the menu. |

**Pet missing or ignoring clicks?** Click the chicken in the Windows system tray or launch the app again. This brings back your pet, turns off click-through and opens the menu. Right-click the tray icon to call your pet to the cursor. **Hide** pauses activity. Choose **Exit** to close the app.

## Saves and updates

1. Exit the old copy from the system tray. If it's still running, launching another copy brings back the old window.
2. Back up the entire `save/` folder beside the executable. The app stores pets, the basket and settings in `pet.json`. If that file cannot be read, it tries `pet.json.bak`.
3. To update in place, replace `StardewAnimal.exe` and `NOTICE.txt` and keep `save/`. To move to a new computer, copy `save/` next to the new executable before starting it.

**Start with Windows is separate from your save.** Enabling it creates `StardewAnimal.lnk` in the current user's Windows Startup folder. If you move the app and see **Another copy**, turn on the option in the new location to update the path. Disable it before removing the app. Copying a save does not enable startup on another computer.

The app migrates older pet records automatically. If a retired purple cat or dog was selected, it switches to the orange cat or yellow dog and uses that animal's own record. Desktop progress stays separate from Stardew Valley saves.

## Build and test

[Download the v1.4.0 source ZIP](https://github.com/ShaobinAi/StardewAnimalPet/archive/refs/tags/v1.4.0.zip) for the [application code](src/), [tests](tests/) and [README images](docs/images/). To run the pet, use the [Windows portable ZIP](#download-for-windows).

On Windows with .NET Framework 4.x, open PowerShell in the folder containing [build.ps1](build.ps1). You can run this check directly from a clean checkout or an extracted source archive.

~~~powershell
.\build.ps1 -CheckSource
~~~

This compiles the application and test code and checks save recovery, language preferences, migration of older pet records and startup shortcuts. [GitHub Actions](.github/workflows/windows.yml) runs the same checks and verifies the tracked files and README images. Tests use isolated saves and a simulated Startup folder under `tests/tmp/`.

**Full builds require local assets.** Place the images, icon, sound effects and font in `assets/` at the project root. The script uses the system `csc.exe` compiler to embed them in the executable. Exit any copy running from this folder before building.

| Command | Result |
| --- | --- |
| `.\build.ps1` | Build `StardewAnimal.exe`. |
| `.\build.ps1 -Test` | Run the full suite and generate screenshots and animations locally in `preview/`. |
| `.\build.ps1 -WindowTest` | Test clicks, dragging, language changes and tray recovery on an interactive Windows desktop. |
| `.\build.ps1 -Test -Package` | After the tests pass, write the portable ZIP and SHA-256 checksum to the local `dist/` folder. |

Source archives exclude `assets/`, `dist/`, `preview/` and personal saves in `save/`. The portable ZIP and checksum are available from [GitHub Releases](https://github.com/ShaobinAi/StardewAnimalPet/releases/tag/v1.4.0).

## Credits and assets

Thanks to ConcernedApe for creating Stardew Valley. StardewAnimal is an unofficial fan project. The developer holds the copyright to the original code. Animal sprites, emotes, icons, scenery tiles and sound effects come from the game. ValleyText uses glyphs derived from the game's font atlases. The app, screenshots and animations use these assets. See [NOTICE.txt](NOTICE.txt) for attribution. This repository includes no open-source license or permission to redistribute the game assets.
