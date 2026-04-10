using Godot;
using System;

public partial class Scene02 : Node2D
{
	private Player _nearByPlayer01;
	private Player _nearByPlayer02;

	[Export] private Area2D _houseDoor01;
	[Export] private AnimatedSprite2D house01;

	[Export] private Area2D _goToWorld;
	[Export] private AnimatedSprite2D _doorToWorld;

	public override async void _Ready()
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		house01 = GetNode<AnimatedSprite2D>("House01");
		house01.Play("jump");
		house01.Hide();

		_houseDoor01 = GetNode<Area2D>("Area2D");
		_houseDoor01.BodyEntered += OnHouseDoorEntered;
		_houseDoor01.BodyExited += OnHouseDoorExited;

		_doorToWorld = GetNode<AnimatedSprite2D>("DoorToWorld2");
		_doorToWorld.Play("jump");
		_doorToWorld.Hide();

		_goToWorld = GetNode<Area2D>("DoorToWorldArea");
		_goToWorld.BodyEntered += OnGoToWorldBodyEnter;
		_goToWorld.BodyExited += OnGoToWorldBodyExited;
	}

	private void OnHouseDoorEntered(Node2D node)
	{
		if (node is Player player)
		{
			GD.Print("玩家进入区域： houseDoor");
			house01.Show();
			_nearByPlayer01 = player;
		}
	}

	private void OnHouseDoorExited(Node2D node)
	{
		if (node is Player player)
		{
			GD.Print("离开区域");
			house01.Hide();
			_nearByPlayer01 = null;
		}
	}

	private void OnGoToWorldBodyEnter(Node2D node)
	{
		if (node is Player player)
		{
			GD.Print("玩家进入区域: GoToWorld");
			_doorToWorld.Show();
			_nearByPlayer02 = player;
		}
	}

	private void OnGoToWorldBodyExited(Node2D node)
	{
		if (node is Player player)
		{
			_doorToWorld.Hide();
			_nearByPlayer02 = null;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("Z") && _nearByPlayer01 != null)
		{
			GD.Print("离开房间");
			SceneManager.Instance.ChangeScene("res://Scene/scene_01.tscn", _nearByPlayer01.GlobalPosition, _nearByPlayer01, "OutsidePosition");
		}

		if (@event.IsActionPressed("Z") && _nearByPlayer02 != null)
		{
			GD.Print("离开房间");
			SceneManager.Instance.ChangeScene("res://Scene/World.tscn", _nearByPlayer02.GlobalPosition, _nearByPlayer02, "worldSceneMarked01");

		}

	}
}
