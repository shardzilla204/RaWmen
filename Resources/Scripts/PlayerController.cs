using Godot;

namespace RaWmen;

public partial class PlayerController : Node3D
{
    [Signal]
    public delegate void InteractedEventHandler();

    [Signal]
    public delegate void MovedEventHandler();

    [Export]
    private float _movementSpeed = 25f;

    private Player _player;
    private float _gravity = (float) ProjectSettings.GetSetting("physics/3d/default_gravity");

    const string InteractAction = "Interact";
    const string MoveForwardAction = "MoveForward";
    const string MoveBackwardAction = "MoveBackward";
    const string MoveLeftAction = "MoveLeft";
    const string MoveRightAction = "MoveRight";

    public override void _Ready()
    {
        _player = GetParent<Player>();
    }

    public override void _Process(double delta)
    {
        bool hasInteracted = Input.IsActionJustPressed(InteractAction);
        if (!hasInteracted || DialogueManager.IsActive || !_player.CanInteract) return;

        EmitSignal(SignalName.Interacted);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (DialogueManager.IsActive) return; // Prevent player from moving while talking

        if (!_player.IsOnFloor())
        {
            float playerVelocityY = _player.Velocity.Y - (_gravity * (float) delta);
            _player.Velocity = new Vector3(_player.Velocity.X, playerVelocityY, _player.Velocity.Z);
        }        
        Movement();
    }

    private void Movement()
    {
        Vector3 direction = GetDirection();
        Vector3 speed = direction * _movementSpeed;

        _player.Velocity = speed;
        _player.MoveAndSlide();

        if (speed.X != 0 || speed.Z != 0)
        {
            EmitSignal(SignalName.Moved);
        }
    }

    private Vector3 GetDirection()
	{
        Vector3 direction = new Vector3(0, _player.Velocity.Y, 0);
		if (Input.IsActionPressed(MoveForwardAction))
		{
			direction += Vector3.Forward;
		}

		if (Input.IsActionPressed(MoveLeftAction))
		{
			direction += Vector3.Left;
		}

		if (Input.IsActionPressed(MoveBackwardAction))
		{
			direction += Vector3.Back;
		}

		if (Input.IsActionPressed(MoveRightAction))
		{
			direction += Vector3.Right;
		}
        return (_player.Basis * direction).Normalized();
	}
}
