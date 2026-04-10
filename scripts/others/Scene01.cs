using Godot;
using Godot.Collections;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
public partial class Scene01 : sceneBase
{
	private Player _nearByPlayer;
	private Vector2 _targetPosition01 = new Vector2(200, 820);

	/// <summary>
    /// 新游戏开始的时候对玩家全局场景位置进行的移动处理
    /// </summary>
	[Export] private Marker2D _newGamePlayerPositionToMove;

	public override void _Ready()
	{
		Menus.Instance._canOpenMenu = true;
	}


	public override void _EnterTree()
	{
		var currentPlayer = GetNode<Player>("Player");
		if (PlayerGlobalManager.Instance._isChangePlayerPosition && currentPlayer != null)
		{
			currentPlayer.GlobalPosition = _newGamePlayerPositionToMove.GlobalPosition;
		}
	}



	private void OnHouseDoorEntered(Node2D node)
	{
		if (node is Player player)
		{
			GD.Print("玩家进入区域： houseDoor");
			_nearByPlayer = player;
		}
	}

	private void OnHouseDoorExited(Node2D node)
	{
		if (node is Player player)
		{
			_nearByPlayer = null;
		}
	}

	

}
