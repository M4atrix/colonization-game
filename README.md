# Project Colonization — Final Project

Based on the instructor's latest `bu_colonization_demo` project, with artwork from the previous assignments. Open the project in Unity 6000.6.0f1 and run `Assets/Scenes/MainMenu.unity`.

## Assignment assets

- Open and forest terrain tiles, land units, and six ships.
- European flags and leaders; eight Assignment 6 Native factions with flags, portraits, and settlements.
- Sixteen goods and sixteen town buildings.
- Town and European harbor artwork, dialogue character artwork, main menu and seven story screens.
- Additional assignment PNGs are in `Assets/Resources/AssignmentArt`.

Existing instructor asset GUIDs and scene paths are retained wherever possible. Native faction enum values retain their original order, with Assignment 6 identities substituted.

## Added feature: town workshops

Open a colony and drag an idle land unit onto a production building. At the end of the turn, an ordinary worker converts up to three units; the matching specialist converts up to six. Production consumes warehouse materials and stops when supplies run out. Click an occupied building to release its worker.

| Building | Input → Output |
|---|---|
| Armory | Tools → Muskets |
| Blacksmith's House | Iron Ore → Tools |
| Carpenter's Shop | Lumber → Hammers |
| Fur Trader's House | Furs → Coats |
| Rum Distiller's House | Sugar → Rum |
| Tobacconist's House | Tobacco → Cigars |
| Weaver's House | Cotton → Cloth |

Newly processed goods cannot pass through another workshop until the following turn. Hammers appear in the town's information panel. The remaining nine building icons are displayed as artwork; they do not add new building effects. The instructor's existing field specialist bonus and immigration system are not claimed as new features.

## Additional gameplay

- **Colony growth:** a colony that stores 200 food produces a new Free Colonist (the colony screen shows how many turns remain).
- **King's request:** sell 100 Sugar, 100 Tobacco and 100 Cotton in Europe to earn a 3000 gold reward. Progress is shown on the map HUD.
- **Combat:** results are a weighted roll (attacker strength vs. defender strength) instead of "stronger always wins". Defenders get +50% in a settlement and +25% in forest or hills. The combat panel shows the win chance. Attacking ends the unit's turn.
- **Founding colonies:** any European colonist can found a colony. Hardy Pioneers still pay 20 tools, and they restock tools from the warehouse when they stand in one of your colonies.
- **Europe market:** prices depend on how far the stock is from its normal level and recover over time. Purchases are limited to what you can afford.
- **Map HUD:** shows gold, year, the selected unit (moves, strength, tools, cargo) and context buttons. The camera stays within the map and pans faster when zoomed out.

## Controls

Use the instructor's unit selection and movement controls. The map also includes buttons for selecting the next unit, ending the turn, visiting Europe, clearing forest, and founding a colony. Town units can be dragged between terrain slots, idle space, and production buildings. Story images close when clicked.

The main menu's Load Saved Game entry is disabled because this project does not implement saved games.

## Development

`Assignment > Apply Final Artwork and Check Production` rebuilds the assignment UI and runs production checks. `Assignment > Build Windows Game` creates a Windows player. Scene artwork is saved in the project, so applying the setup is not required for normal play.

Source: instructor download supplied for the final assignment. Artwork: previous assignment assets, including AI-assisted illustrations. Final grading remains the instructor's decision.

## Validation

Verified in Unity 6000.6.0f1: compilation, menu-to-map flow, town and dialogue layouts, material limits, expert bonuses, and the workshop drop handler followed by town production (10 ore became 4 ore and 6 tools). A Windows x64 build completed successfully. Asset metadata GUIDs are unique.
