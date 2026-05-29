using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public bool playing;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		playing = false;

	}
	public float Speed = 300f;
	public float JumpForce = -600f;
	public float Gravity = 900f;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (playing == true)
		{
		var body = GetNode<CharacterBody2D>(".");
		
		Vector2 vel = Velocity;

		vel.Y += Gravity * (float)delta;

		if (Input.IsActionPressed("jump") && IsOnFloor())
		{
			vel.Y = JumpForce;
		}

		if (Input.IsActionPressed("left"))
		{
			vel.X = -Speed;
		}
		else if (Input.IsActionPressed("right"))
		{
			vel.X = Speed;
		}
		else
		{
			vel.X = 0;
		}

		Velocity = vel;
		MoveAndSlide();
		}
	
	}
	public void OnStartPlaying()
	{
		playing=true;
	}
	
	
}
