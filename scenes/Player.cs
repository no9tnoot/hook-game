using Godot;
using System;

public partial class Player : RigidBody2D
{
	[Export]
	public int Acceleration { get; set; } = 40; // How fast the player will move (pixels/sec).

	[Export]
	public int WalkSpeed { get; set; } = 300; // How fast the player will move (pixels/sec).

	[Export]
	public int JumpForce { get; set; } = 200; // How fast the player will move (pixels/sec).

	
	public Vector2 ScreenSize; // Size of the game window.

	private bool _isOnFloor = false; //can jump etc

	private float _isOnFloorTimer = 0; //for jump buffer

	private float _isOnFloorBuffer = 0.05f; //for jump buffer


	[Signal]
	public delegate void HitEventHandler();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		LinearVelocity = Vector2.Zero;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		_isOnFloor = CheckIsOnFloor((float)delta);
		Vector2 applied = Vector2.Zero;
		if (Input.IsActionPressed("pull"))
		{

			Hook hook = GetNode<Hook>("Hook");
			if (hook.Status == Hook.StatusType.Hooked)
			{
				Vector2 direction = hook.Position - Position; //direction towards hook
				applied = direction.Normalized() * Acceleration; //move towards hook
			}
		}
		else
		{
			Vector2 move = Vector2.Zero;
			if (Input.IsActionPressed("left")) {
				move += Vector2.Left * WalkSpeed  * (float)delta;
			}
			if (Input.IsActionPressed("right"))
			{
				move += Vector2.Right * WalkSpeed  * (float)delta;
			}

			if (Input.IsActionJustPressed("jump") && _isOnFloor)
			{
				applied += Vector2.Up * JumpForce;
			}

			Position += move;
		}
		LinearVelocity += applied;
	}

	private bool CheckIsOnFloor(float delta)
	{
		RayCast2D floorChecker = GetNode<RayCast2D>("FloorChecker");
		if (floorChecker.IsColliding())
		{
			_isOnFloorTimer = _isOnFloorTimer = 0;
			return true;
		}
		else
		{
			_isOnFloorTimer += delta;
			if (_isOnFloorTimer > _isOnFloorBuffer)
			{
				return false;
			}
			else
			{
				return true;
			}
		}
	}
}
