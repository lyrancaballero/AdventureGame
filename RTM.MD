# GDD Requirement Traceability Matrix

GDD v1.7.0, §10. Status uses the lessons' `IMPLEMENTED—UNVERIFIED` terminology. All 36 IDs are mapped; evidence is source/test location and planned demo (A–E in `DEMO.MD`), not a claim of successful execution. Update status to verified only after actual build/tests/demos.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | `Room.Connect; Program.Main`; RoomTests; RoomConnectionTests; A | Reciprocal dungeon; Annex supplement. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | `Program.ShowRoom; LookCommand`; DoorTests; LeverTests; TreasureChestTests; A | Visible descriptions and contents. |
| AGB-FR-003 | IMPLEMENTED—UNVERIFIED | `Player.TryMove; GoCommand; Door`; PlayerTests; DoorTests; GoblinTests; A | Available exits and closed-door checks. |
| AGB-FR-004 | IMPLEMENTED—UNVERIFIED | `Player.TryMove; GoCommand`; PlayerTests; DoorTests; GoblinTests; A | Failure preserves location. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | `Program.HasLight; Program.ShowRoom`; DarknessStateTests; LampTests; B | Dark contents concealed; carried/dropped light local. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | `Program.Main; ICommand.DescribeInterruptedAttempt; Lamp`; GrueCommandTests; DarknessStateTests; B/C/E | Syntax, hazard, execution; safe retreat/reactivation/QUIT. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | `Lamp.Toggle; Lamp.TryUse; Program.HasLight`; LampTests; ItemUseTests; GrueCommandTests; B | Switch state and illumination persist through transfer. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | `Room.Items; PlaceItem`; ItemTests; A | Read-only collection. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | `Player.TryTake; TakeCommand; Room.RemoveItem`; TakeTests; A | Transfer same reference. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | `Player.Inventory; Program.ShowInventory; InventoryCommand`; TakeTests; A | Multiple carried Items. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | `Player.TryDrop; DropCommand; Room.PlaceItem`; TakeTests; A | Persistent drop/retake. |
| AGB-FR-012 | IMPLEMENTED—UNVERIFIED | `UseCommand; Item.TryUse`; ItemUseTests; LampTests; A | Select carried Item then virtual call. |
| AGB-FR-013 | IMPLEMENTED—UNVERIFIED | `Lamp; Potion; Weapon; Player.TryRecoverWithPotion`; ItemUseTests; GrueCommandTests; A | Target validation, heal/consume, Goblin removal. |
| AGB-FR-014 | IMPLEMENTED—UNVERIFIED | `Door; TreasureChest; Program.Main`; DoorTests; TreasureChestTests; supplemental baseline test; A | Wooden Door added to meet unlocked closed Door requirement. |
| AGB-FR-015 | IMPLEMENTED—UNVERIFIED | `Door.TryOpen; TreasureChest.TryOpen; Player.Carries`; DoorTests; TreasureChestTests; A | Exact compatible key; retained. |
| AGB-FR-016 | IMPLEMENTED—UNVERIFIED | `IOpenable; OpenCommand; Door; TreasureChest`; DoorTests; TreasureChestTests; A | Unlocked opening and repeated rejection. |
| AGB-FR-017 | IMPLEMENTED—UNVERIFIED | `IInteractable; Lever; InteractCommand; Room.Connect`; LeverTests; InteractableTests; A | Persistent reciprocal passage. |
| AGB-FR-018 | IMPLEMENTED—UNVERIFIED | `Room.Goblins; PlaceGoblin`; GoblinTests; A | Registered creatures; visibility. |
| AGB-FR-019 | IMPLEMENTED—UNVERIFIED | `Goblin.TryBlockPassage; Program.Main`; GoblinTests; GrueCommandTests; C/D | Different Grue and Goblin conditions. |
| AGB-FR-020 | IMPLEMENTED—UNVERIFIED | `Goblin; Player.ReceiveGoblinAttack; Weapon; Room.RemoveGoblin`; GoblinTests; ItemUseTests; GrueCommandTests; A/D | Wound, defeat, removal; unguarded exits. |
| AGB-FR-021 | IMPLEMENTED—UNVERIFIED | `TreasureChest; Program.Main`; TreasureChestTests; A | Initially locked Chest contains Treasure. |
| AGB-FR-022 | IMPLEMENTED—UNVERIFIED | `TreasureChest.TryOpen; Player.TryTake`; TreasureChestTests; GrueCommandTests; A | Release exact reference once; TAKE only afterward. |
| AGB-FR-023 | IMPLEMENTED—UNVERIFIED | `Program.Main; Player.Carries`; TreasureChestTests; GrueCommandTests; A | Victory derived from exact carried Treasure. |
| AGB-FR-024 | IMPLEMENTED—UNVERIFIED | `Player.Defeat; Player.IsDefeated; Program.Main`; GoblinTests; GrueCommandTests; C/D | Both defeat paths terminate. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `Program.Main; QUIT; NormalizeInput`; InputTests; GrueCommandTests; E | QUIT safe in lit and dark room. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | `Room; Player; TreasureChest; Program.Main`; ItemTests; TakeTests; TreasureChestTests; A | Unique placement is designer invariant; consumption/removal terminal locations. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | `Player.TryTake; Player.TryDrop; Room.PlaceItem/RemoveItem`; TakeTests; A | Transfer original object. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | `Room; Player; Door; Lever; Weapon`; TakeTests; DoorTests; LeverTests; ItemUseTests; A | Persistent world and inventory. |
| AGB-RULE-004 | IMPLEMENTED—UNVERIFIED | `Item.TryUse; OpenCommand; InteractCommand; TakeCommand`; ItemUseTests; LeverTests; TreasureChestTests; A/C | Reject unsupported actions when hazard allows. |
| AGB-RULE-005 | IMPLEMENTED—UNVERIFIED | `Item.TryUse overrides; IOpenable; IInteractable`; ItemUseTests; InteractableTests; TreasureChestTests; A | Different effects through common contracts. |
| AGB-NFR-001 | IMPLEMENTED—UNVERIFIED | `Program.Main; ICommand; NormalizeInput`; InputTests; CommandDispatchTests; A | Text interface. |
| AGB-NFR-002 | IMPLEMENTED—UNVERIFIED | `Command feedback; Player; Room; Door; Item subclasses`; GrueCommandTests; A–E | Expected explanatory feedback. |
| AGB-NFR-003 | IMPLEMENTED—UNVERIFIED | `Program.Main; HasValidArguments; UseCommand.TryParseArguments`; InputTests; CommandDispatchTests; GrueCommandTests; A/B | Reject malformed and unavailable inputs safely. |
| AGB-NFR-004 | IMPLEMENTED—UNVERIFIED | `Program.Main world setup; DEMO.MD`; DEMO.MD A–E; GrueCommandTests | Repeatable paths; actual demo pending. |
| AGB-NFR-005 | IMPLEMENTED—UNVERIFIED | `AdventureGame.slnx; both .csproj; .gitignore; README.MD`; Clone/restore/build/test/run instructions | Local Git clone can be checked; .NET unavailable here. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | `ICommand.DescribeInterruptedAttempt; Program.Main`; GrueCommandTests; C | Context-specific interrupted narration; DROP wording adjusted. |
