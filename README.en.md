# StardewAnimalPet

[简体中文](README.md) · **English**　｜　[Quick start](#quick-start) · [Basket guide](#basket-guide) · [Saves and updates](#saves-and-updates) · [Build and test](#build-and-test)

Let a white chicken wander across your Windows desktop, or invite a duck to splash around in a pond that appears at its feet. StardewAnimalPet is an unofficial Stardew Valley fan project. It runs offline without a game installation.

<p align="center">
  <img src="preview/interactions.png" width="880" alt="A white chicken reacts to clicks, eats, lays an egg, naps and chases a ball. A duck splashes into a pond, swims and dives."><br>
  <a href="preview/StardewAnimal.gif">Watch the chicken and duck in action</a> · <a href="preview/pond.gif">See the pond up close</a>
</p>

**v1.3** · 27 pet variants · 13 baby forms · 25 collectibles · One pet on your desktop at a time

## Quick start

- **Portable build** — Extract `StardewAnimal-Windows.zip` to a folder where you can save files. Double-click `StardewAnimal.exe`. An adult white chicken appears near the bottom right of your main display.
- **Source from GitHub** — Open PowerShell at the repository root, run `.\build.ps1`, then double-click the resulting `StardewAnimal.exe`. See [Build and test](#build-and-test).

**To switch to English**, right-click your pet, open **设置** (the rightmost tab) and select **English** in the first row. Your pet keeps doing what it was doing, and the app remembers your choice. To switch back, choose **Options → Language → 简体中文**.

<p align="center">
  <img src="preview/menu0-en.png" width="32%" alt="Actions tab with Feed, Throw Ball and Lay an Egg">
  <img src="preview/menu1-en.png" width="32%" alt="Pets tab with the Coop roster and friendship score">
  <img src="preview/menu4-en.png" width="32%" alt="Options tab with language, speed and click-through controls">
</p>

### Three things to try

1. **Watch a duck swim.** Choose **Pets → Coop → Duck**, then **Actions → Go Swimming**. Watch the duck dive for food and splash back onto shore. The pond disappears after about 12.6 seconds at default speed. You can click through the water.
2. **Give your pet a name.** Click the name at the top left of the menu, type a nickname and press Enter. Save an empty name to restore the original. Each pet keeps its own nickname, friendship, fullness and energy.
3. **Collect a gift.** Switch to any cat and choose **Actions → Find a Gift**. Click the item to put it in your basket, or wait 10 seconds for automatic pickup.

> **Pet missing or ignoring clicks?** Click the chicken in the Windows system tray or launch the app again. This brings your pet back, turns off click-through and opens the menu. **Hide** pauses your pet. Choose **Exit** to close the app.

## Meet the pets

<p align="center">
  <img src="preview/animals.png" alt="All 27 adult variants, including chickens, a duck, a rabbit, a dinosaur, barn animals, cats, dogs, turtles and a horse">
</p>

Browse **Coop**, **Barn**, **Cats**, **Dogs** and **Other** under **Pets**. Left-click to pet an animal, right-click for the menu and drag to move it. Pets wander, forage and nap on their own. Cats stretch and groom, dogs chase balls, turtles peek out of their shells and the horse trots after butterflies.

For pets with a baby form, use **Set to Baby** or **Set to Adult** on the Pets tab. Babies grow up after **3–10 local calendar days** and start producing items as adults. Ducklings share the yellow chick sprite.

| Action | Result |
| --- | --- |
| Click several times | A heart, a musical note, then a question mark. A fourth click within 1.65 seconds makes your pet grumpy and costs 1 friendship point. |
| Drag to another display | Release to set a new home for roaming. |
| Right-click the tray icon | Call your pet to the cursor, toggle sounds or click-through, hide the pet or exit. |
| Navigate with the keyboard | Move with arrow keys, Tab or Shift+Tab. Select with Enter or Space. Press Esc to close the menu. |

## Basket guide

Pets find items on their own. You can also trigger each action from the **Actions** tab. Each drop costs **5 fullness**. Feed your pet first if fullness falls below 18. The basket is shared across pets and shows collected items first.

| Pet | Action | Usual item | Rare drop at 35+ friendship |
| --- | --- | --- | --- |
| White or blue chicken | Lay an Egg | White egg | Large white egg |
| Brown chicken | Lay an Egg | Brown egg | Large brown egg |
| Void or golden chicken | Lay an Egg | Void Egg or Golden Egg, respectively | — |
| Duck | Lay an Egg | Duck Egg | Duck Feather |
| Rabbit | Brush | Wool | Rabbit's Foot |
| Dinosaur or ostrich | Lay an Egg | Dinosaur Egg or Ostrich Egg, respectively | — |
| White or brown cow | Milk | Milk | Large Milk |
| Goat | Milk | Goat Milk | Large Goat Milk |
| Sheep | Shear | Wool, which grows back in about 78 seconds | — |
| Pig | Find Truffles | Truffle | — |
| Any cat | Find a Gift | Shrimp | Cheese |
| Any dog | Find a Gift | Bone Fragment or Stone | Hardwood |
| Green Turtle | Find a Gift | Clam | Coral |
| Iridium Turtle | Find a Gift | Clam | Nautilus Shell |

**How do I build friendship?** Check the score at the bottom of the Pets tab. Each pet starts at 20. Hand-feeding adds 3 points, completing a ball game adds 4 and collecting an item adds 1. Petting adds 2 points if you wait more than 5 seconds between strokes. Five completed feeds take a new pet to 35.

- **Duck Feathers and Rabbit's Feet** replace a normal drop. Choose **Lay an Egg** for a chance at a feather. Swimming restores fullness and adds friendship. Once a rabbit reaches 35 friendship, each brushing has a 17% chance of yielding a Rabbit's Foot.
- **Other rare drops** become more likely as friendship rises. At 35, 50 and 100 friendship, the chances are 23%, 32% and 64% respectively.
- **Stone** becomes available after you collect a particular dog's first gift. On subsequent finds, if the dog doesn't bring Hardwood, it has a 25% chance of bringing Stone. The horse plays with you but doesn't produce items.

## Desktop options

- **Size and movement** — Choose 3× to 7× scaling. Roam nearby, stay put or use the current display's work area. Speed settings of 50%, 75% (default) and 100% affect movement and animation. Pickup timers and break reminders follow real time.
- **Weather** — Choose Sunny, Wind, Rain, Snow or Storm. Auto simulates weather in three-hour blocks using the local date and time, without network or location access.
- **While you work** — Toggle always-on-top, animal sounds, click-through or hiding during full-screen apps. Set break reminders for 25 or 45 minutes. Sounds start off. Click-through lasts for the current session.

## Saves and updates

Exit from the tray before copying the entire `save/` folder next to `StardewAnimal.exe`. For an in-place update, keep that folder and replace the executable. To move to a new computer, copy the folder next to the new executable before launching.

- `save/pet.json` holds pet records, the basket and settings. If it cannot be read, the app tries `save/pet.json.bak`.
- Version 1.3 migrates older saves automatically. If the former purple cat or dog was selected, the app switches to the orange cat or yellow dog and uses that pet's own record.
- Desktop progress stays separate from the game. The app does not install fonts, add startup entries or read the game directory.

## Build and test

Use Windows, PowerShell and .NET Framework 4.x. The build script calls the system `csc.exe` compiler, builds the C# Windows Forms app from `src/` and embeds the images, sounds, icon and font from `assets/`. No NuGet downloads are required.

Run the commands you need at the repository root. Exit any copy running from this folder before rebuilding.

~~~powershell
.\build.ps1                 # Build StardewAnimal.exe
.\build.ps1 -Test           # Test behavior, saves, rendering and languages, then refresh preview/
.\build.ps1 -WindowTest     # Briefly open windows to test clicks and the tray on an interactive desktop
.\build.ps1 -Test -Package  # Run tests, then create dist/StardewAnimal-Windows.zip
~~~

The tests in `tests/` use isolated profiles under `tests/tmp/`. The `preview/` folder contains animated demos and screenshots in both languages. Git excludes personal saves, test profiles, executables and portable builds.

## Credits and assets

Thanks to ConcernedApe for creating Stardew Valley. This independent fan project uses animal sprites, emotes, icons, some environment tiles and animal sounds from the game. Text uses ValleyText with system font fallbacks. The assets belong to their respective rights holders. This repository grants no permission to redistribute them.
