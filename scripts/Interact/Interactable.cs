using Godot;
using System;

[GlobalClass]
public partial class Interactable : Area2D
{

	[Signal] public delegate void InteractedEventHandler();

	[Signal] public delegate void IconShowEventHandler();

	[Signal] public delegate void IconHideEventHandler();

	private Player _lastInteractingPlayer;

	[Export] private bool _isDialogTarget = false;



	public override void _Ready()
	{
		CollisionLayer = 0;
		CollisionMask = 0;
		SetCollisionMaskValue(3, true);

		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;

		if (_isDialogTarget == true)
		{
			Callable.From(ConnectToDialogSignals).CallDeferred();//将ConnectToDialogSignals这一操作推迟到下一帧执行
		}
	}

	private void ConnectToDialogSignals()
	{
		if (DialogUi.Instance != null)
		{
			Callable myCallable = new Callable(this, nameof(OnDialogFinished));
			GD.Print("连接信号 - " + Name);
			DialogUi.Instance.Connect(DialogUi.SignalName.DialogFinish, myCallable);
		}
		else
		{
			GD.PrintErr("DialogUi.Instance 仍然为 null - " + Name);
		}
	}

	public virtual void Interact()
	{
		EmitSignal(SignalName.Interacted);
	}

	public virtual void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			_lastInteractingPlayer = player;

			player.RegisterInteractable(this);

			EmitSignal(SignalName.IconShow);
		}
	}

	public virtual void OnBodyExited(Node2D body)
	{
		if (body is Player player)
		{

			// 如果玩家正在移动交互（锁定中），则不移除交互对象
			if (player._lockedInteractable == this)
			{
				EmitSignal(SignalName.IconHide); // 只隐藏图标
				return;
			}
			if (DialogUi.Instance == null || !DialogUi.Instance._isStartDialog)
			{
				RemoveInteractable(player);
			}
			else
			{
				//正在对话的话只隐藏图标
				EmitSignal(SignalName.IconHide);
			}
		}
	}

	private void OnDialogFinished()
	{
		GD.Print("接受到对话结束信号，结束对话");
		if (_lastInteractingPlayer != null)
		{
			var players = GetOverlappingBodies();
			GD.Print("数量为 " + players);

			bool playerStillInArea = false;

			foreach (var body in players)
			{
				if (body == _lastInteractingPlayer)
				{
					GD.Print("设置playerStillInArea为true");
					playerStillInArea = true;
					break;
				}
			}

			if (!playerStillInArea && _lastInteractingPlayer.InteractableWith.Contains(this))
			{
				GD.Print("移除玩家");
				RemoveInteractable(_lastInteractingPlayer);
			}
		}


		DialogUi.Instance._shouldChangePlayerPosition = true;
		_lastInteractingPlayer = null;
	}

	private void RemoveInteractable(Player player)
	{
		player._lockedInteractable = null;
		player.UnregisterInteractable(this);
		EmitSignal(SignalName.IconHide);
	}
	
	public override void _ExitTree()
	{
		if (DialogUi.Instance != null && _isDialogTarget)
		{
			DialogUi.Instance.Disconnect(DialogUi.SignalName.DialogFinish, new Callable(this, nameof(OnDialogFinished)));
		}
		
		// 清理时也移除交互
		if (_lastInteractingPlayer != null && _lastInteractingPlayer.InteractableWith.Contains(this))
		{
			RemoveInteractable(_lastInteractingPlayer);
		}
		
		base._ExitTree();
	}
	
	

}
