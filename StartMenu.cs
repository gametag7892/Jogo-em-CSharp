using Godot;
using System;

public partial class StartMenu : Control
{
	private Control menu;
	private void OnJogarPressed(){
		GetTree().ChangeSceneToFile("res://main.tscn");
		menu = GetNode<Control>("Control");
		menu.Visible = false;
	}
}
