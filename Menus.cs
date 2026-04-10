using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;



public enum MenuState//用枚举来定义菜单的层数
	{
		Closed,
		MainMenu,
		Settings,
		BackToTitleConfirm,
		QuitGameConfirm
	}

public partial class Menus : CanvasLayer
{


	/// <summary>
	/// 单例模式
	/// </summary>
	public static Menus Instance { get; private set; }

	/// <summary>
	/// 菜单默认状态 ————关闭
	/// </summary>
	public MenuState _currentState = MenuState.Closed;



	[Export] private MarginContainer _headOptions;
	[Export] private MarginContainer _mainOptions;
	[Export] private MarginContainer _setting;

	[Export] private TextureButton _BackLogoButton;

	[Export] private Button _reset;
	[Export] private Button _settingButton;


	#region Setting
	[Export] private Button _backToMenuButton;//返回背包菜单
	[Export] private Button _backToTitleButton;//返回主界面
	[Export] private Button _quitGame;//退出游戏

	#region BackToTitle_Confirm
	[Export] private VBoxContainer _BackToTitleConfirmUI;//确认是否退出到主界面的界面
	[Export] private Button _yesButton01;//确定退出
	[Export] private Button _noButton01;//取消退出
	#endregion

	#region Quit_Confirm
	[Export] private VBoxContainer _QuitConfirmUI;//确认是否退出游戏的界面
	[Export] private Button _yesButton02;//确定退出
	[Export] private Button _noButton02;//取消退出
	#endregion

	private Vector2 _cameraSize;


	#region Test Only!!!
	private PlayerData _playerData = PlayerData.Load();//玩家数据
	#endregion

	#endregion

	public bool _canOpenMenu = false;


	#region (_Ready)
	public override void _Ready()
	{
		Instance = this;//单例初始化
		ProcessMode = ProcessModeEnum.Always; //让 UI 不受游戏暂停影响

		Visible = false;

		_QuitConfirmUI.Visible = false;
		_BackToTitleConfirmUI.Visible = false;
		_setting.Visible = false;
		_headOptions.Visible = true;
		_mainOptions.Visible = true;

		_BackLogoButton.Pressed += OnBackLogoButtonPressed;
		_settingButton.Pressed += OnSettingPressed;


		_backToMenuButton.Pressed += OnBackToMenuButtonPressed;
		_backToTitleButton.Pressed += OnBackToTitleButtonPressed;
		_quitGame.Pressed += OnQuitGameButtonPressed;


		#region BackToTitle_Confirm
		_yesButton01.Pressed += OnYesButton01Pressed;
		_noButton01.Pressed += OnNoButton01Pressed;
		#endregion

		#region Quit_Confirm
		_yesButton02.Pressed += OnYesButton02Pressed;
		_noButton02.Pressed += OnNoButton02Pressed;
		#endregion



		#region PlayerDataReSet(!!!Test Only)

		_reset.Pressed += OnResetButtonPressed;
		#endregion

	}
	#endregion



	#region Main Menu Options
	//当点击了主菜单的'BackLogo'按钮...
	private void OnBackLogoButtonPressed()
	{
		Visible = false; // 关闭菜单
		GetTree().Paused = false; // 恢复游戏（如果之前暂停了）
		_currentState = MenuState.Closed;
	}

	//当点击了主菜单的'Setting'按钮...
	private void OnSettingPressed()
	{
		_headOptions.Visible = false;
		_mainOptions.Visible = false;
		_setting.Visible = true;

		_currentState = MenuState.Settings;
	}
	#endregion

	#region In 'Setting' Option
	//当点击了'Setting'中的'Back To Menu'按钮...
	private void OnBackToMenuButtonPressed()
	{
		_setting.Visible = false;
		_headOptions.Visible = true;
		_mainOptions.Visible = true;
		_currentState = MenuState.MainMenu;
	}

	//当点击了'Setting'中的'Back To Title'按钮...
	private void OnBackToTitleButtonPressed()
	{
		_setting.Visible = false;
		_BackToTitleConfirmUI.Visible = true;
		_currentState = MenuState.BackToTitleConfirm;
	}

	//当点击了'Setting'中的'Quit Game'按钮...
	private void OnQuitGameButtonPressed()
	{
		_setting.Visible = false;
		_QuitConfirmUI.Visible = true;
		_currentState = MenuState.QuitGameConfirm;
	}
	#endregion

	#region BackToTitle Confirm Functions
	//当点击了'BackToTitle Confirm'中的'Yes'按钮...
	private void OnYesButton01Pressed()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://Scene/beginning.tscn");

	}

	//当点击了'BackToTitle Confirm'中的'No'按钮...
	private void OnNoButton01Pressed()
	{
		_BackToTitleConfirmUI.Visible = false;
		_setting.Visible = true;

	}
	#endregion

	#region Quit Confirm Functions
	//当点击了'Quit Confirm'中的'Yes'按钮...
	private void OnYesButton02Pressed()
	{
		GetTree().Quit();
	}

	//当点击了'Quit Confirm'中的'No'按钮...
	private void OnNoButton02Pressed()
	{
		_QuitConfirmUI.Visible = false;
		_setting.Visible = true;

	}
	#endregion


	#region 返回按键设置

	public void HandleEscapePress()
	{
		switch (_currentState)
		{
			case MenuState.Closed:
				OpenMenu();
				break;
			case MenuState.MainMenu:
				CloseMenu();
				break;

			case MenuState.Settings:
				ReturnToMainMenu();
				break;

			case MenuState.BackToTitleConfirm:
			case MenuState.QuitGameConfirm:
				ReturnToSettings();
				break;
		}
	}

	private void OpenMenu()
	{
		_currentState = MenuState.MainMenu;
	}

	private void CloseMenu()
	{
		Visible = false;
		_currentState = MenuState.Closed;
		GetTree().Paused = false;
	}

	private void ReturnToMainMenu()
	{
		_setting.Visible = false;
		_headOptions.Visible = true;
		_mainOptions.Visible = true;
		_currentState = MenuState.MainMenu;
	}

	private void ReturnToSettings()
	{
		_BackToTitleConfirmUI.Visible = false;
		_QuitConfirmUI.Visible = false;
		_setting.Visible = true;
		_currentState = MenuState.Settings;
	}


	#endregion


	#region PlayerDataReSet(!!!Test Only)
	private void OnResetButtonPressed()
	{
		_playerData.ResetData();
	}
	#endregion
}
