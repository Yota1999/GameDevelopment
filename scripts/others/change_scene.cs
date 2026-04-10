using Godot;
using GodotPlugins.Game;
using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

public partial class change_scene : Control
{
	[Export] private TextureButton Play; //(测试游戏开始按钮)开始按钮
	[Export] private TextureButton Setting; //设置按钮
	[Export] private TextureButton Credits; //开发人员按钮
	[Export] private TextureButton Quit; //退出按钮
	[Export] private Button Back01; //返回按钮
	[Export] private Button Back02; //返回按钮 
	

	[Export] public string TargetScenePath = "res://Scene/scene_01.tscn";
	public static PackedScene LoadingScreen = GD.Load<PackedScene>("res://Scene/loading_scene.tscn");

	[Export] private Node2D MainMenu;
	[Export] private VBoxContainer SettingMenu;
	[Export] private VBoxContainer CreditsMenu;


	[Export] private CheckBox isFullScreen { get; set; }

	[Export] private ColorRect _colorRect;

	private Vector2I _windowedSize = new Vector2I(1280, 720);

	private Tween tween;


	public override void _Ready()
	{
		
		_colorRect.Visible = true;

		tween = CreateTween();
        tween.TweenProperty(_colorRect, "color:a", 0.0f, 1.5f);
		_connectButton();

		Menus.Instance._canOpenMenu = false;

		MainMenu.Visible = true;
		SettingMenu.Visible = false;
		CreditsMenu.Visible = false;

		

	}

	private async void _connectButton()
	{
		await ToSignal(tween, "finished");

		Play.Pressed += OnPlayButtonPressed;
		Setting.Pressed += OnSettingButtonPressed;
		Credits.Pressed += OnCreditsButtonPressed;
		Quit.Pressed += OnQuitButtonPressed;
		Back01.Pressed += OnBackButtonPressed;
		Back02.Pressed += OnBackButtonPressed;

		LoadSettings();

		// 然后设置窗口模式
    	var shouldBeFullscreen = isFullScreen.ButtonPressed;
    	DisplayServer.WindowSetMode(shouldBeFullscreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
		isFullScreen.ButtonPressed = shouldBeFullscreen;
		isFullScreen.Toggled += OnFullScreenPressed;
	}

	

	private void OnPlayButtonPressed()
	{
		var loading_scene = LoadingScreen.Instantiate<LoadingScene>();
		loading_scene.next_scene = "res://Scene/scene_01.tscn";
		loading_scene.IsFromMainMenu = true;//设置为从主页面来
		AddChild(loading_scene);
	}
	
	private void OnSettingButtonPressed()
	{
		MainMenu.Visible = false;
		SettingMenu.Visible = true;
	}

	private void OnCreditsButtonPressed()
	{
		MainMenu.Visible = false;
		CreditsMenu.Visible = true;
	}

	private void OnQuitButtonPressed()
	{
		GetTree().Quit();
	}

	private void OnBackButtonPressed()
	{
		MainMenu.Visible = true;
		SettingMenu.Visible = false;
		CreditsMenu.Visible = false;
	}

	private void OnFullScreenPressed(bool toggledOn)
	{
		if (toggledOn)
		{
			//进入全屏前保存当前尺寸
			_windowedSize = DisplayServer.WindowGetSize();
			// 切换到全屏
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
		}
		else
		{
			// 退出全屏，切换为窗口化
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);

			// 可选：设置窗口大小（如果需要）
			DisplayServer.WindowSetSize(_windowedSize);
			DisplayServer.WindowSetPosition(DisplayServer.ScreenGetSize() / 2 - _windowedSize / 2);
			SaveSettings();
		}
	}

	private void SaveSettings()
	{
		var config = new ConfigFile();
		config.SetValue("Display", "Fullscreen", isFullScreen.ButtonPressed);
		config.SetValue("Display", "WindowWidth", _windowedSize.X);
		config.SetValue("Display", "WindowHeight", _windowedSize.Y);
		config.Save("user://settings.cfg");
	}


	private void LoadSettings()
	{
		var config = new ConfigFile();
		if (config.Load("user://settings.cfg") == Error.Ok)
		{
			isFullScreen.ButtonPressed = (bool)config.GetValue("Display", "Fullscreen", false);
			_windowedSize.X = (int)config.GetValue("Display", "WindowWidth", 1280);
			_windowedSize.Y = (int)config.GetValue("Display", "WindowHeight", 720);
		}
		else
		{
			// 默认设置
			isFullScreen.ButtonPressed = false;
			_windowedSize = new Vector2I(1280, 720);
		}
	}
}
