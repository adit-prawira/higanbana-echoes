using Godot;

namespace HiganbanaEchoes.scripts.Exploration;

public class KeyboardMovementInput
{
    public static MovementIntent ReadMovementIntent()
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        return new MovementIntent(LateralMovement: input.X, LongitudinalMovement: -input.Y);
    }
}