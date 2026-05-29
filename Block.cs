using Godot;
using System;

public partial class Block : Node2D
{
	[Signal]
	public delegate void BlockLeftEventHandler(Vector2 pos);
	[Signal]
	public delegate void BlockRightEventHandler(Vector2 pos);
	[Signal]
	public delegate void BlockUpEventHandler(Vector2 pos);
	[Signal]
	public delegate void BlockDownEventHandler(Vector2 pos);
	
	private static Random rng = new Random();

private RayCast2D ray_up;
private RayCast2D ray_down;
private RayCast2D ray_left;
private RayCast2D ray_right;

public override async void _Ready()
{
	ray_up = GetNode<RayCast2D>("top");
	ray_down = GetNode<RayCast2D>("bottom");
	ray_left = GetNode<RayCast2D>("left");
	ray_right = GetNode<RayCast2D>("right");
		
	await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
	await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

	RunLogic();
}
private void RunLogic(){
		Vector2 pos = Position;
		ray_up = GetNode<RayCast2D>("top");
	ray_down = GetNode<RayCast2D>("bottom");
	ray_left = GetNode<RayCast2D>("left");
	ray_right = GetNode<RayCast2D>("right");
		ray_down.ForceRaycastUpdate();
		ray_up.ForceRaycastUpdate();
		ray_left.ForceRaycastUpdate();
		ray_right.ForceRaycastUpdate();
		
		var down_collider = ray_down.GetCollider();
		var up_collider = ray_up.GetCollider();
		var left_collider = ray_left.GetCollider();
		var right_collider = ray_right.GetCollider();
		
		
		if (ray_down.IsColliding()) //this is wwhats not triggering
		{
			if (!ray_up.IsColliding())
			{
				int numb = rng.Next(4);
				if (numb == 1)
				{
					EmitSignal(SignalName.BlockUp, pos);
				}
			if (!ray_left.IsColliding())
				{
				int numbr = rng.Next(4);
				if (numbr == 1)
				{
					EmitSignal(SignalName.BlockLeft, pos);
				}
				}
			if (!ray_right.IsColliding())
			{
				int number = rng.Next(4);
				if (number == 1)
				{
					EmitSignal(SignalName.BlockRight, pos);
				}
				}
			}
			if (down_collider is Node node && node.Name.ToString().Contains("Static"))
			{	
				EmitSignal(SignalName.BlockUp, pos);
				if (!ray_left.IsColliding())
				{
					EmitSignal(SignalName.BlockLeft, pos);
				}
				if (!ray_right.IsColliding())
				{
					EmitSignal(SignalName.BlockRight, pos);
				}
				
			}
			if (down_collider is Block)
			{
				if (!ray_left.IsColliding())
				{
					int numb = rng.Next(2);
					if (numb == 0)
					{
						EmitSignal(SignalName.BlockLeft, pos);
					}
				}
				if (!ray_right.IsColliding())
				{
					int numb = rng.Next(2);
					if (numb == 0)
					{
						EmitSignal(SignalName.BlockRight, pos);
					}
				}
		else 
		{
			int numb = rng.Next(4);
			if (numb == 1)
			{
				EmitSignal(SignalName.BlockDown, pos);
			}
			else{				QueueFree();			}
		}
			
			}
		}
		
	}
	public void _on_area_2d_body_entered()
	{
		QueueFree();
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
