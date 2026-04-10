using Godot;
using Godot.Collections;
using System;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

public partial class LoadingScene : Control
{
	[Export] public string next_scene { get; set; } = "res://Scene/scene_01.tscn";
	public bool IsFromMainMenu { get; set; } = false;

	private ProgressBar progressBar;
	private bool _isLoadingComplete = false;

	private float last_progress = 0f;

	public override void _Ready()
	{
		progressBar = GetNode<ProgressBar>("ProgressBar");//获取ProgressBar节点

		ResourceLoader.LoadThreadedRequest(next_scene);

		Menus.Instance._canOpenMenu = false;
	}


	public override void _Process(double delta)
	{
		var progress = new Godot.Collections.Array();

		var loadStatus = ResourceLoader.LoadThreadedGetStatus(next_scene, progress);

		var new_progress = (double)progress[0] * 100.0;

		if (new_progress > last_progress)
		{
			last_progress = (float)new_progress;
		}

		progressBar.Value = Mathf.Lerp(progressBar.Value, last_progress, (float)delta * 5);

		GD.Print(progressBar.Value);

		if (loadStatus == ResourceLoader.ThreadLoadStatus.Loaded)
		{
			if (loadStatus == ResourceLoader.ThreadLoadStatus.Loaded && !_isLoadingComplete)
			{
				_isLoadingComplete = true;
				OnLoadingComplete(); // 触发异步加载完成逻辑
			}
		}

	}

	private async void OnLoadingComplete()
	{
		progressBar.Value = 100f;
		var packed_next_scene = ResourceLoader.LoadThreadedGet(next_scene);

		// 等待 0.5 秒
		await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
		if (IsFromMainMenu == true)
		{
			SceneManager.Instance.ShouldCreatePlayer = true;

			
			PlayerGlobalManager.Instance.EmitSignal(PlayerGlobalManager.SignalName.ChangePlayerPosition);//新游戏加载完成后对玩家进行处理

			GetTree().ChangeSceneToPacked((PackedScene)packed_next_scene);
			IsFromMainMenu = false;
		}
		else
		{
			GetTree().ChangeSceneToPacked((PackedScene)packed_next_scene);
		}
			
	}
	
	
}
