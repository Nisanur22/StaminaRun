# Stamina Run

Stamina Run is a small 3D game where you control a football player (a cube) on a pitch with the keyboard (WASD / arrow keys).
Defenders run back and forth and drain your stamina when they touch you, energy drinks restore it, and golden balls give you goals.
Collect enough golden balls to win; if your stamina reaches 0, the player is too tired to move and the game is over.

## How to play

- **WASD / arrow keys:** move
- **Goal:** collect all golden balls (3 goals) before your stamina runs out
- Game messages (stamina, goals, win / game over) are shown in the Unity **Console**

## Classes

| File | Class | What it does |
|---|---|---|
| `PlayerController.cs` | `PlayerController` | The football player: keyboard movement, `Stamina` and `Goals` |
| `PitchObject.cs` | `PitchObject` (abstract) | Base class for everything on the pitch that affects the player |
| `Defender.cs` | `Defender` | Child class: takes stamina |
| `EnergyDrink.cs` | `EnergyDrink` | Child class: gives stamina, then disappears |
| `GoldenBall.cs` | `GoldenBall` | Child class: gives a goal, then disappears |
| `DrinkData.cs` | `DrinkData` | Plain C# data class for a drink (name, stamina gain) |
| `Mover.cs` | `Mover` | Moves the defenders back and forth |
| `GameManager.cs` | `GameManager` | Holds an array of all pitch objects and prints a pitch report |
| `IMovable.cs` | `IMovable` (interface) | Contract for things that move: `Move()` |

## OOP MAP

| # | Checklist item | Where (file → class) | Concept |
|---|---|---|---|
| 1 | All fields private / protected / `[SerializeField] private` | All scripts. Protected: `PitchObject.cs → PitchObject` (`amount`, `destroyOnTouch`) | **Encapsulation**: no public fields; other classes use properties and methods |
| 1 | 2+ properties with a guard in the setter | `PlayerController.cs → PlayerController`: `Stamina` (0 … `maxStamina`) and `Goals` (0 … `goalsToWin`) | **Property with guard**: the setter keeps the value between a minimum and a maximum. Calculated get-only properties: `IsTired`, `HasWon` |
| 2 | Normal C# class with a constructor with parameters, used in the game | `DrinkData.cs → DrinkData(string name, int staminaGain)`; created with `new` in `EnergyDrink.cs → EnergyDrink.Start()` | **Class / object / constructor**: not a MonoBehaviour, created with `new` |
| 3 | 1 base class and 3+ child classes | Base: `PitchObject.cs → PitchObject`. Children: `Defender`, `EnergyDrink`, `GoldenBall` | **Inheritance**: shared touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written once in the base class |
| 4 | Virtual / override method called through a list or array of the base type | `PitchObject.GetDescription()` is `virtual`; each child `override`s it and uses `base.GetDescription()`. Called in `GameManager.cs → GameManager.Start()` through `PitchObject[] pitchObjects` | **Polymorphism**: the array type is `PitchObject`, but each object runs its own version |
| 5 | Abstract base class with 1+ abstract method | `PitchObject.cs → abstract class PitchObject` with `protected abstract void Apply(PlayerController player)`; overridden in `Defender`, `EnergyDrink`, `GoldenBall` | **Abstraction**: the base class cannot be used alone; every child must say what happens on touch |
| 5 | 1 interface used in 2+ classes | `IMovable.cs → IMovable` (`void Move()`); implemented by `PlayerController.cs → PlayerController` and `Mover.cs → Mover` | **Interface**: a contract; both classes promise to have a `Move()` method |
| 6 | 6+ own classes, no class that does everything | 8 classes + 1 interface (see table above) | **Single responsibility**: each class has one job (movement, data, effect, managing) |
