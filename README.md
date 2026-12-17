# Stamina Run

Stamina Run is a small 3D game where you control a football player (a cube) on a pitch with the keyboard (WASD / arrow keys).
Defenders run back and forth and drain your stamina when they touch you, while energy drinks on the pitch restore it.
If your stamina reaches 0, the player is too tired to move and the game is over.

## Roles (Step 1)

- **Main character** = `PlayerController` (the football player, keyboard movement)
- **Protected value** = `Stamina` (guarded property: never below 0, never above `maxStamina`; calculated property `IsTired`)
- **Decreases it** = `Defender` (moving defenders that take stamina on contact)
- **Increases it** = `EnergyDrink` (pickup that gives stamina and disappears)
- **Data class** = `DrinkData(name, staminaGain)` (plain C# class, created with `new` in `EnergyDrink`)

## Inheritance (Step 2)

- **Base class** = `PitchObject : MonoBehaviour` — everything on the pitch that affects the player
  - shared touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here
  - `protected int amount` and `protected bool destroyOnTouch` are used by the children
  - virtual method: `protected virtual void Apply(PlayerController player)`
- **Child classes** (each overrides `Apply` and calls `base.Apply()`):
  - `Defender : PitchObject` — decreases stamina by `amount`
  - `EnergyDrink : PitchObject` — increases stamina using a `DrinkData` object, then disappears
- `Mover` — separate script that moves the defenders back and forth

## Controls

- WASD or arrow keys: move
