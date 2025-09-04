using Godot;
using System;

public partial class Main : Node
{
	public override void _Ready()
	{
		NewGame();
	}
	
	public void NewGame()
	{
		var mapa = GetNode<Node2D>("World");
		var player = GetNode<Player>("Player");
		var enemy = GetNode<Enemy>("Inimigo");
		var startPosition = GetNode<Marker2D>("PlayerStartPosition");
		var enemyPosition = GetNode<Marker2D>("SkeletonStartPosition");
		enemy.Start(enemyPosition.Position);
		player.Start(startPosition.Position);
	}
}
