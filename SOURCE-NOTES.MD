# Source notes and deviations

## Authoritative materials

- Capstone Instructions v1.2.3 (revision 2026.11.30.1)
- Lesson 00 — Game Design Document v1.7.0
- Lessons 01–10, supplied in this project. C# code blocks in Design and Coding and Automated Verification were extracted and combined in sequence, including the later replacements and test migrations. No outside game implementation was used.

## What was reconstructed rather than copied verbatim

| Files / location | Reason |
|---|---|
| `AdventureGame.slnx`, both `.csproj` files, `.gitignore` | Lesson 01 gives `dotnet new` commands rather than the generated file contents. These files were manually reconstructed. .NET 10, xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1 and xUnit VS runner 3.1.4 were selected; the source does not specify versions. The minimal ignore file is not the full SDK-generated template. |
| `Program.cs`, `Room.cs`, `Player.cs`, command classes and tests | Existing code blocks were joined, indented and migrated as directed. Member order and blank lines may differ from the lesson examples. SDK implicit usings supply standard namespaces. |
| `README.MD`, `RTM.MD`, `DEMO.MD`, this document | Written for the capstone deliverables; based on the supplied requirements, not copied from an existing student repository. |
| Git history | Reconstructed snapshots from lesson instructions, with truthful commit messages indicating verification pending. Not evidence that the student completed each lesson separately at the time it was taught. |

## Necessary gameplay additions (separate capstone commit after Lesson 10)

The strict six-room lesson dungeon contains only one locked Door and one Lamp. GDD v1.7.0 FR-014 requires an initially unlocked closed Door; GDD §9.2 also requires an available alternative exit in unlit darkness and TAKE/USE on an off dropped Lamp. The original single-Lamp layout cannot normally create an off Lamp lying in Archive: turning the only carried Lamp off makes the following DROP fatal.

- `src/AdventureGame/Program.cs`: add a lit Annex north of Archive, connected by an initially unlocked, closed Wooden Door using the existing `Door` constructor. Place one Spare Lamp there. No original rooms, connections, placements or puzzle prerequisites are removed or replaced. The spare uses the lesson's existing `Lamp` class (the lessons already use the name Spare Lamp in multiple-light tests). After the door is opened, north is a second available Archive exit; the original retreat remains south when entering from Gallery.
- `src/AdventureGame/Lamp.cs`: interpolate `Name` in switch/target feedback so the two lamps are distinguishable. Original Lamp messages remain identical.
- `src/AdventureGame/DropCommand.cs`: adjust the interrupted DROP narration from an assertion that an item was dropped to fumbling with the item. GDD FR-006/NFR-006 prohibit implying that an interrupted action succeeded. No behavior changed.
- `tests/AdventureGame.Tests/GrueCommandTests.cs`: add supplemental tests at the end for the unlocked door and alternate exit, both dropped-off-Lamp attempts, and a light source left in another room/dark QUIT. Existing lesson assertions are preserved apart from the explicit migrations required in Lessons 06, 09 and 10.

The exact six-room lesson-only checkpoint remains accessible at `lesson-10` (`git switch --detach lesson-10`). Return to `main` for the GDD supplement. The optional MAP bonus was not implemented because it is not required and would add code not provided in the lessons.

## Instruction conflicts and verification blockers

- The capstone rubric lists abstract classes among OOP examples. Lessons 04 and 09 explicitly explain why the game does **not** introduce an abstract command superclass or make Item abstract. The implementation follows those explicit design instructions. Discuss the distinction between abstract classes and interfaces during the walkthrough; do not falsely claim an abstract class is implemented. Confirm with the instructor if an actual abstract class is separately required.
- The capstone walkthrough checklist says “one command lifecycle” while its grading requirement explicitly says two. Follow the two-command requirement.
- The older GDD deliverable point allocation conflicts with the capstone. Use the capstone's 30/30/40 allocation and its 5–7 and 10–15 minute limits.
- GDD §9.1 lists the Lever after the Goblin, but the lesson route requires activating the Lever before reaching Workshop; GDD also says its checklists are grouped by purpose rather than prescribing a fixed sequence. Demonstrate the Lever at the point it is actually required.
- The .NET executable was not installed in the reconstruction environment. Actual invocations of `dotnet --info`, `dotnet restore`, `dotnet build`, `dotnet test`, and `dotnet run --project src/AdventureGame` returned `dotnet: command not found`. SDK download was blocked by DNS. No compilation, successful test execution or gameplay output was observed here. Tests and demo sequences are provided as expected evidence, not as passed evidence.
- Public GitHub publication, student face/voice recording, YouTube uploads, caption verification and external-link checks must still be completed by the student. No URLs or successful execution results have been invented.
