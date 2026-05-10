using Godot;
using System;
using System.Reflection;

public partial class Hook : Area2D
{
	[Export]
	public int Speed { get; set; } = 1000; // How fast the hook will move (pixels/sec).
	
	public StatusType Status { get; set; } = StatusType.Ready;

	[Signal]
	public delegate void HitEventHandler();

	private RigidBody2D _player;

	private Vector2 _direction = Vector2.Zero;

	private Vector2 _initialOffset = new(- 27, 1);

	private int _initialRotation = 135;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<RigidBody2D>("/root/Main/Player");
		Reset(StatusType.Ready);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("shoot"))
		{
			if (Status == StatusType.Moving)
			{
				Vector2 applied = _direction * Speed * (float)delta;
				GlobalPosition += applied;
			}
			else if (Status == StatusType.Ready)
			{
				TopLevel = true;
				GlobalPosition = _player.GlobalPosition + _initialOffset;
				_direction = (GetGlobalMousePosition() - GlobalPosition).Normalized();
				Rotation = GetAngleTo(GetGlobalMousePosition()) - Mathf.DegToRad(_initialRotation) + Mathf.Pi;
				Status = StatusType.Moving;
			}
		}
		else if (Status != StatusType.Ready)
		{
			Reset(StatusType.Ready);
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		EmitSignal(SignalName.Hit);

		if (body.IsInGroup("Grappleable"))
		{
			GD.Print("Hit " + body.Name);
			Status = StatusType.Hooked;
		}
		else if (!body.IsInGroup("Player"))
		{
			Reset(StatusType.Caught);
		}
	}

	private void Reset(StatusType status)
	{
		TopLevel = false;
		Position = _initialOffset;
		Rotation = Mathf.DegToRad(_initialRotation);
		Status = status;
	}

	public enum StatusType
	{
		Moving = 1,
		Hooked = 2,
		Ready = 3,
		Caught = 4
	}

}
