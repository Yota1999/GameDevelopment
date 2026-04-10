using Godot;
using System;

public partial class TreasureBox : StaticBody2D
{
	[Export] private AnimatedSprite2D _animatedSprite2D;
	[Export] private Area2D _box;
	[Export] private AnimatedSprite2D _icon;


	private bool _isOpened = false; // 添加一个状态标记，防止重复打开TreasureBox


	public override void _Ready()
	{
		AddToGroup("Box");

		_icon.Hide();
		_icon.Play("_icon");

		_animatedSprite2D.Play("Close");
		_animatedSprite2D.AnimationFinished += OnAnimationFinished; // 连接动画完成信号

		_box.BodyEntered += OnBoxBodyEntered;
		_box.BodyExited += OnBoxBodyExited;



	}


	#region 接受Player进入area的信号
	private void OnBoxBodyEntered(Node2D body)
	{
		if (body is Player player && !_isOpened)
		{
			GD.Print("玩家进入宝箱范围！");
			EventManager.Instance.EmitSignal(EventManager.SignalName.TreasureBoxEntered, this);
			_icon.Show();
		}
	}

	private void OnBoxBodyExited(Node2D body)
	{
		if (body is Player player)
		{
			EventManager.Instance.EmitSignal(EventManager.SignalName.TreasureBoxExited, this);
			_icon.Hide();
		}
	}
	#endregion





	public void openBox()
	{
		GD.Print("宝箱被打开！");
		_isOpened = true;
		_animatedSprite2D.Play("WhileOpen");
		_icon.Hide(); // 打开后隐藏图标
	}


	private void OnAnimationFinished()
	{
		if (_animatedSprite2D.Animation == "WhileOpen")
		{
			_animatedSprite2D.Play("Open");
			getBonusFromTreasureBox();
		}
	}

	#region Treasure-content
	private void getBonusFromTreasureBox()
	{
		Random random = new Random();
		int goldAmount = random.Next(5, 11);
		Player player = GetTree().GetNodesInGroup("Player")[0] as Player;
		if (player != null)
		{
			player.AddGold(goldAmount);
			GD.PrintRich($"[color=yellow]获得金币: {goldAmount}[/color]");
		}
		
	}
	#endregion

	
	

}
