using Godot;
using System;

public partial class Main : Node2D
{
	[Export]
	public PackedScene BlockScene { get; set; }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var block = GetNode<Block>("block");
		block.BlockLeft += _on_block_left;
		block.BlockRight += _on_block_right;
		block.BlockUp += _on_block_up;
		block.BlockDown += _on_block_down;
		
		var start = GetNode<Startscreen>("/root/startscreen");
		var player = GetNode<Player>("player");

		start.StartPlaying += () => player.OnStartPlaying();
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public int test()
	{
		var blocks = GetTree().GetNodesInGroup("block");
		int count = blocks.Count; 
		GD.Print(count);
		return count;
	}
	public void _on_block_left(Vector2 pos)
	{
		if (test() < 700)
		{
		pos.X += -64;
		var block = BlockScene.Instantiate<Block>();
		AddChild(block);
		block.Position = pos;
		block.BlockLeft += _on_block_left;
		block.BlockRight += _on_block_right;
		block.BlockUp += _on_block_up;
		block.BlockDown += _on_block_down;
		}
		
	}
	public void _on_block_right(Vector2 pos)
	{
		if (test() < 700)
		{
		pos.X += 64;
		var block = BlockScene.Instantiate<Block>();
		AddChild(block);
		block.Position = pos;
		block.BlockLeft += _on_block_left;
		block.BlockRight += _on_block_right;
		block.BlockUp += _on_block_up;
		block.BlockDown += _on_block_down;
		}
	}
	public void _on_block_up(Vector2 pos)
	{
		if (test() < 700)
		{
		if (pos.Y > -300)
		{
		pos.Y += -64;
		var block = BlockScene.Instantiate<Block>();
		AddChild(block);
		block.Position = pos;
		block.BlockLeft += _on_block_left;
		block.BlockRight += _on_block_right;
		block.BlockUp += _on_block_up;
		block.BlockDown += _on_block_down;
		}
		}
	}
	public void _on_block_down(Vector2 pos)
	{
		if (test() < 700)
		{
		pos.Y += 64;
		var block = BlockScene.Instantiate<Block>();
		AddChild(block);
		block.Position = pos;
		block.BlockLeft += _on_block_left;
		block.BlockRight += _on_block_right;
		block.BlockUp += _on_block_up;
		block.BlockDown += _on_block_down;
		}
	}
	
}
