using Godot;
using System;

public partial class Startscreen : Node2D
{
	[Export]
	public PackedScene MainScene { get; set; }
	
	[Signal]
	public delegate void StartPlayingEventHandler();
	
	public Main main;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_button_pressed()
	{		
		
		wait(90);
	}
	public async void wait(int framecount)
	{
	var main = MainScene.Instantiate<Main>();
	GetTree().Root.AddChild(main);
	main.Hide();
	var self = GetNode<Node2D>(".");
	self.Hide();
			for (int i = 0; i < framecount; i++)
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
	}
	EmitSignal(SignalName.StartPlaying);
	main.Show();
	
	
	}
}
