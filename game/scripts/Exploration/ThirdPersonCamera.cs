using Godot;

namespace HiganbanaEchoes.scripts.Exploration;

public partial class ThirdPersonCamera : Node3D
{
    [Export]
    public float MouseSensitivity { get; set; } = 0.003f;
    
    [Export]
    public float MinimumPitchDegrees { get; set; } = -60.0f;
    
    [Export]
    public float MaximumPitchDegrees { get; set; } = 30.0f;

    private SpringArm3D _springArm = null;
    private float _pitch;

    public override void _Ready()
    {
        _springArm = GetNode<SpringArm3D>("SpringArm3D");
        _pitch = _springArm.Rotation.X;
        _springArm.AddExcludedObject(((CharacterBody3D) GetParent()).GetRid());
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        bool canOrbitCamera = inputEvent is InputEventMouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured;
        if (!canOrbitCamera) return;

        InputEventMouseMotion mouseMotion = (InputEventMouseMotion)inputEvent;
        
        float yRotation = Rotation.Y - mouseMotion.Relative.X * MouseSensitivity;
        Rotation =  new Vector3(0.0f, yRotation, 0.0f);
        
        _pitch = Mathf.Clamp(_pitch - mouseMotion.Relative.Y  * MouseSensitivity, Mathf.DegToRad(MinimumPitchDegrees), Mathf.DegToRad(MaximumPitchDegrees));
        _springArm.Rotation = new Vector3(_pitch, 0.0f, 0.0f);
    }
}