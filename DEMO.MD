# Capstone recording and baseline demonstration checklist

All command paths below are **planned** inputs and **expected** results, not observed runs. Run `dotnet run --project src/AdventureGame` before each fresh session. Practice before recording. Use the capstone rubric's 5–7 minute demo and 10–15 minute walkthrough.

## Demo video (5–7 minutes)

First minute: demonstrate public repo `git clone`, `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet run --project src/AdventureGame` with readable successful output. The remaining 4–6 minutes should cover the GDD baseline; use allowed cuts/time-lapse to condense waiting, not to misrepresent results. The paths below cover GDD §9.1–9.6; compatible checks are grouped together.

### A. Winning run — §9.1, §9.4, §9.5

Enter one command per line, in this order:

```text
LOOK
GO NORTH
GO UP
FLY NORTH
GO
LOOK EXTRA
go east
LOOK
USE LAMP
TAKE OLD COIN
TAKE COPPER RING
INVENTORY
USE OLD COIN
DROP OLD COIN
INVENTORY
LOOK
GO WEST
GO EAST
TAKE OLD COIN
GO EAST
OPEN IRON DOOR
TAKE LAMP
USE LAMP ON GOBLIN
USE LAMP ON
USE ON GOBLIN
USE LAMP ON GOBLIN ON GOBLIN
USE LAMP
GO NORTH
LOOK
TAKE IRON KEY
GO NORTH
OPEN WOODEN DOOR
GO NORTH
GO SOUTH
GO SOUTH
OPEN IRON DOOR
INVENTORY
GO EAST
GO WEST
OPEN IRON DOOR
GO EAST
GO NORTH
TAKE LEVER
INTERACT LEVER
INTERACT LEVER
TAKE WEAPON
GO NORTH
GO SOUTH
GO NORTH
TAKE POTION
USE POTION ON GOBLIN
USE POTION
USE WEAPON
USE WEAPON ON DRAGON
INVENTORY
GO EAST
USE POTION
INVENTORY
USE WEAPON ON GOBLIN
LOOK
GO EAST
GO WEST
LOOK
GO EAST
TAKE TREASURE
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
OPEN TREASURE CHEST
LOOK
INVENTORY
TAKE TREASURE
```

Expected checkpoints: lit Entrance; normal syntax/invalid movement feedback; multiword/case-insensitive input; uncarried and unsupported USE rejected; item transfer, inventory and recovery after travel; closed Iron Door blocked and missing-key rejection; carried Lamp lights Archive; Wooden Door opens without a key; Iron Key remains in inventory; Iron Door remains open; Storage NORTH missing until Lever activates; Lever cannot be collected and repeated interaction leaves passage open; Potion kept when Healthy; targeted Lamp/Potion and malformed USE rejected; missing/unavailable Weapon targets fail; Goblin wounds without movement; Potion consumed on healing; Weapon defeats Goblin, which remains absent after revisiting; Iron Key alone cannot open Chest; Treasure inaccessible until Chest opened; Chest Key retained; second OPEN has no effect; TAKE TREASURE wins and ends the game.

### B. Darkness, reactivation, dropping active Lamp, light in another room, safe retreat — §9.2

```text
GO EAST
GO NORTH
LOOK EXTRA
FLY NORTH
GO SOUTH
TAKE LAMP
GO NORTH
USE LAMP
LOOK
USE LAMP
USE LAMP
LOOK
DROP LAMP
LOOK
USE LAMP
TAKE LAMP
GO SOUTH
DROP LAMP
GO NORTH
GO SOUTH
QUIT
```

Expected: first entry dark with no contents, malformed/unknown commands safe, actual retreat safe. Second dark entry with off carried Lamp allows reactivation; no automatic room redisplay. Turning off completes; turning on again is safe. Active dropped Lamp keeps Archive lit; uncarried USE fails normally; TAKE recovers it. Active Lamp left in Gallery cannot illuminate Archive. QUIT normal.

### C. Grue fatal attempts — §9.2 (each row is a fresh game)

| Commands in sequence (semicolon means next input) | Expected |
|---|---|
| `GO EAST; GO NORTH; GO UP` | Grue before unsupported direction feedback. |
| `GO EAST; GO NORTH; TAKE BRASS TOKEN` | Grue before otherwise valid TAKE. No take message. Inspect the `archive.Items` and `player.Inventory` references at the hazard if showing state directly. |
| `GO EAST; TAKE LAMP; USE LAMP; GO NORTH; OPEN WOODEN DOOR; GO SOUTH; USE LAMP; GO NORTH; GO NORTH` | Wooden Door was opened, so NORTH is available but is not the actual entry route. Grue interrupts before movement. |

For both dropped-off-Lamp cases, use this shared **fresh game** setup twice:

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
OPEN WOODEN DOOR
GO NORTH
TAKE SPARE LAMP
USE SPARE LAMP
GO SOUTH
USE LAMP
DROP LAMP
GO SOUTH
USE SPARE LAMP
GO NORTH
```

On the first run, finish with `TAKE LAMP`; on the second, finish with `USE LAMP`. Both must trigger the Grue before ordinary execution. Original Lamp is off and remains on the Archive floor; the spare is carried but off. The supplementary world setup exists precisely to make these scenarios reachable without violating the hazard rules.

### D. Goblin defeat — §9.3 (fresh game)

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
INTERACT LEVER
GO NORTH
GO EAST
GO EAST
```

First guarded attempt wounds and stays in Workshop; second ends in defeat.

### E. Voluntary termination — §9.6 (two fresh games)

- `QUIT` from Entrance.
- `GO EAST`, `GO NORTH`, `QUIT` in unlit Archive. No Grue.

## Code-walkthrough (10–15 minutes)

Use OBS with continuous readable IDE capture and webcam picture-in-picture. No script reading; the following is an outline for finding code, not a spoken script.

**First 5 minutes — OOP concepts:**

- Encapsulation: `Room.Items`, `Player.Inventory`, `CurrentRoom`, `Health`, `Door.IsOpen/IsLocked`, `Lamp.IsOn` private setters/read-only views; guarded changes in domain methods.
- Inheritance: `Lamp`, `Potion`, `Weapon` inherit concrete `Item`, call `base(name, description)` and override `TryUse`.
- Interfaces and abstraction: `ICommand` is the command contract; `IOpenable` supports Door and TreasureChest; `IInteractable` supports mechanisms such as Lever. No actual abstract class exists in the assigned baseline (Lessons 04/09 explain why); discuss that distinction accurately.
- Polymorphism: `selected.Execute` dispatches through `ICommand`; `selectedItem.TryUse` dispatches through virtual Item behavior; `openable.TryOpen` dispatches through `IOpenable`.
- Object identity: compatible key check, one shared Door reference, same Treasure reference from chest to room to player.

**Next 5–10 minutes — two non-QUIT command lifecycles:**

1. `GO EAST` in Workshop (with Goblin present): `Program.Main` → `NormalizeInput` → `FindCommand` → `GoCommand.HasValidArguments` → central `HasLight`/Grue decision → `GoCommand.Execute` → `Player.TryMove` → `Room.GetNeighbor`, `Room.GetDoor`, `Room.FindGuard` → `Goblin.TryBlockPassage` → `Player.ReceiveGoblinAttack` → return messages via GoCommand → `Program.Main` terminal check. Explain first wound versus second fatal attempt and why location/return direction do not change.
2. `OPEN TREASURE CHEST` in Inner Hall (with Chest Key): `Program.Main` → normalization/dispatch/validation/hazard → `OpenCommand.Execute` → `Room.FindOpenable` → `IOpenable.TryOpen` / `TreasureChest.TryOpen` → `Player.Carries` → `Room.PlaceItem` → Chest clears contained reference and changes state → result returns to OpenCommand → `Program.Main` checks defeat and `player.Carries(treasure)`. Opening alone does not win; TAKE subsequently uses the inherited `Player.TryTake` transfer and victory check.

## Submit only after completing actual checks

- Public GitHub repository URL with full solution, tests, RTM, README and commit history.
- YouTube demo URL (5–7 minutes), Public or Unlisted.
- YouTube walkthrough URL (10–15 minutes), Public or Unlisted, face visible and no script reading.
- Set correct spoken language; verify readable selectable closed captions on both, correct auto-caption errors or upload corrected captions manually.
- Confirm audio and video throughout; test all three links in an Incognito/InPrivate window.
