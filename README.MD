# Adventure Game — COMP2400

Text-based C# Adventure Game reconstructed incrementally from the assigned Lessons 01–10 and Lesson 00 GDD v1.7.0. The original six-room route remains intact. A small baseline supplement covers GDD scenarios that the lessons' dungeon cannot otherwise demonstrate (see `SOURCE-NOTES.MD`).

## Prerequisites

- Git
- .NET 10 SDK (project target selected to match the modern `.slnx` solution layout; the lesson does not pin an SDK version)
- VS Code or another C# IDE
- Internet access for NuGet restore

## Clone, restore, build, test, run

From a terminal (replace `<your-username>` with the public repository owner):

```sh
git clone https://github.com/<your-username>/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

To produce a deployable build and run it with the installed runtime:

```sh
dotnet publish src/AdventureGame -c Release -o artifacts/publish
dotnet artifacts/publish/AdventureGame.dll
```

Do not commit generated `bin`, `obj`, `artifacts`, test results or credentials.

## Commands

`GO NORTH|SOUTH|EAST|WEST`, `LOOK`, `TAKE <object>`, `DROP <object>`, `USE <object> [ON <target>]`, `OPEN <object>`, `INTERACT <object>`, `INVENTORY`, `QUIT`.

Commands are case-insensitive; names may contain multiple words. The Grue checks well-formed unsafe commands in unlit darkness before their normal effect. Safe exceptions are actual entry-route retreat, untargeted activation of a carried off Lamp, and QUIT.

## Dungeon

```
                       Annex (Spare Lamp)
                          |
                   Wooden Door (closed, unlocked)
                          |
                       Archive (dark; Brass Token, Iron Key)
                          |
Entrance ---- Gallery ---- Iron Door ---- Storage (Weapon, Lever)
              (Old Coin,                     |
               Copper Ring,            Lever-enabled NORTH
               Lamp)                         |
                                           Workshop ---- Inner Hall
                                           (Potion;       (Chest Key;
                                           Goblin EAST)   locked Treasure Chest)
```

## Evidence and history

- `RTM.MD`: all 36 GDD requirement/rule identifiers mapped to implementation and intended evidence. No results are marked verified without actual execution.
- `DEMO.MD`: baseline command paths and expected outputs; recording and submission checklist.
- `SOURCE-NOTES.MD`: exact source boundaries, necessary additions and known blockers.
- `tests/AdventureGame.Tests`: xUnit tests from the lessons plus supplemental end-to-end checks.
- `git log --oneline --reverse`: ten sequential lesson commits plus capstone supplement/documentation. Branches `lesson-01` through `lesson-10` identify their respective reconstructed checkpoints. They are not claimed as student-performed or verified checkpoints.

## Verification status

The reconstruction environment had Git but no `dotnet` executable. Restore, build, test, and run could not execute. Verify all commands above on your course machine before publishing. Update RTM statuses and record actual test results only after verification.
