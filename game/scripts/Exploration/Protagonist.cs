using Godot;
using HiganbanaEchoes.scripts.Exploration;

public partial class Protagonist : CharacterBody3D
{
	[Export]
	public float MovementSpeed { get; set; } = 3.0f;

	private Node3D _cameraRig = null;

	public override void _Ready()
	{
		_cameraRig = GetNode<Node3D>("CameraRig");
	}

	public override void _PhysicsProcess(double delta)
	{
		MovementIntent movementIntent = KeyboardMovementInput.ReadMovementIntent();
		Vector3 direction = GetWorldDirection(movementIntent);
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		velocity.X = direction.X * MovementSpeed;
		velocity.Z = direction.Z * MovementSpeed;
		
		Velocity = velocity;
		MoveAndSlide();
	}

	private Vector3 GetWorldDirection(MovementIntent movementIntent)
	{
		Vector3 cameraRightDirection = _cameraRig.GlobalBasis.X;
		cameraRightDirection.Y = 0.0f;
		cameraRightDirection = cameraRightDirection.Normalized();

		Vector3 cameraForwardDirection = -_cameraRig.GlobalBasis.Z;
		cameraForwardDirection.Y = 0.0f;
		cameraForwardDirection = cameraForwardDirection.Normalized();
		
		Vector3 movementDirection = (cameraRightDirection * movementIntent.LateralMovement) 
			+ (cameraForwardDirection * movementIntent.LongitudinalMovement);
		
		return movementDirection.LengthSquared() > 1.0f ? movementDirection.Normalized() : movementDirection;
	}
}
