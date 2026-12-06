# Exploration

## Responsibility

Exploration lets the Player control the visible Protagonist as they traverse an Exploration Space. The current slice covers entering at a Spawn Point, keyboard-driven walking, and third-person camera orbit.

## Canonical Language

- **Player:** The person operating the game.
- **Protagonist:** The visible character controlled by the Player.
- **Movement Intent:** The horizontal movement requested by the Player, independent of the input device. Positive lateral movement requests rightward movement; positive longitudinal movement requests forward movement.
- **Spawn Point:** A valid location where the Protagonist enters an Exploration Space.

## Godot and Domain Boundary

The Exploration context owns the meaning of Movement Intent and Spawn Point. Movement Intent contains no keyboard, mouse, or Godot input types.

Godot owns:

- Keyboard and mouse input events
- Character physics, gravity, and collision
- Camera transforms and obstruction handling
- Rendering and presentation
- Scene lifecycle and scene-tree pausing

`KeyboardMovementInput` adapts Godot input actions into Movement Intent. `Protagonist` translates that intent into camera-relative velocity, while Godot's `CharacterBody3D.MoveAndSlide()` performs movement and collision.

`FirstSteps` reads the Godot `Marker3D` representing the Spawn Point and places the Protagonist there. `ThirdPersonCamera` belongs to Godot-managed presentation rather than the engine-independent domain model.

Future input devices or gameplay contexts should be introduced only when their required behavior appears.
