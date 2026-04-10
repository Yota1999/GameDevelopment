using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

public partial class SceneManager : Node
{

	private static SceneManager _instance;
	public static SceneManager Instance => _instance;

	public bool ShouldCreatePlayer { get; set; } = false;
	private Dictionary<string, Godot.Vector2> _previousPosition = new Dictionary<string, Godot.Vector2>();
	private Player _newPlayer;


	public override void _Ready()
	{
		if (_instance != null)
		{
			QueueFree();
			return;
		}
		_instance = this;
	}

	/// <summary>
	/// 场景切换
	/// </summary>
	/// <param name="path">下一个场景路径</param>
	/// <param name="playerPosition">当前场景的位置</param>
	/// <param name="player">选择玩家</param>
	/// <param name="marked2dName">mark2d的名称</param>
	public async void ChangeScene(string path, Godot.Vector2 playerPosition, Player player, string marked2dName)
	{
		// if (TransitionEffect.Instance != null)
		// {
		// 	await TransitionEffect.Instance.FadeOut();
		// }

		CallDeferred(nameof(DeferredChangeScene), path, playerPosition, player, marked2dName);

		await ToSignal(GetTree().CreateTimer(0.5), "timeout");

		await ToSignal(GetTree(), "process_frame");


		// if (TransitionEffect.Instance != null)
		// {
		// 	await TransitionEffect.Instance.FadeIn();
		// }
	}

	private async void DeferredChangeScene(string path, Godot.Vector2 playerPosition, Player player, string marked2dName)
	{
		if (player == null)
		{
			GD.Print("player为空");
			return;
		}
		_newPlayer = player;

		previousPlayerPosition(path, player.GlobalPosition);

		Node playerParent = player.GetParent();
		if (playerParent != null)
		{
			playerParent.RemoveChild(player);
			await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		}
		else
		{
			GD.Print("警告：玩家节点没有父节点");
		}


		GetTree().ChangeSceneToFile(path);

		for (int i = 0; i < 3; i++)
		{
			await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		}

		// 添加玩家到新场景
		if (_newPlayer == null || GetTree().CurrentScene == null)
		{
			GD.PrintErr("场景加载失败");
			return;
		}

		

		if (_newPlayer.GetParent() == null)
		{
			GetTree().CurrentScene.AddChild(_newPlayer);
			nextScenePosition(marked2dName, _newPlayer);
		}
		else
		{
			GD.Print("Player 已存在于新场景中，无需重复添加");
		}
	}



	/// <summary>
	/// 记录上一个场景玩家的位置
	/// </summary>
	/// <param name="path">上一个场景的路径(string)</param>
	/// <param name="previousPlayerPosition">上一个场景玩家的位置(Godot.Vector2)</param>
	private void previousPlayerPosition(string path, Godot.Vector2 previousPlayerPosition)
	{
		_previousPosition[path] = previousPlayerPosition;
	}

	/// <summary>
	/// 记录新场景传送锚点的名称
	/// </summary>
	/// <param name="marked2dName">传送锚点名称(string)</param>
	private void nextScenePosition(string marked2dName, Player newPlayer)
	{
		if (marked2dName == null)
		{
			GD.Print("marked2dName is null");
			return;
		}


		Marker2D BornPosition = GetTree().CurrentScene.FindChild(marked2dName) as Marker2D;
		if (newPlayer == null)
		{
			GD.Print("newPlayer is null");
			return;
		}
		else if (BornPosition == null)
		{
			GD.Print("BornPosition is null");
			return;
		}

		newPlayer.GlobalPosition = BornPosition.GlobalPosition;
	}

	public string NewScenePath(string pathName)
	{
		string newScenePath = "res://Scene/" + pathName + ".tscn";
		return newScenePath;
	}
}


