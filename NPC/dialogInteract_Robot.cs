using Godot;
using System;

[GlobalClass]
public partial class dialogInteract_Robot : Interactable, IHasDialogPositions
{
	[Export] public Marker2D LeftPosition;
	[Export] public Marker2D RightPosition;
	[Export] private AnimatedSprite2D _iconShow;
	[Export] private string _dialogueId;
	[Export] private string _dialogueJsonPath;
	[Export] private Timer _startDialogue;
	[Export] private AnimationPlayer _animationPlayer; 
	[Export] private Area2D _seePlayer;
	[Export] private Timer _checkPlayerPosition;
	[Export] private Timer _continuousCheckTimer;
	[Export] private Timer _waitBeforeTurnTimer; //转头前的等待计时器

	
	public override void OnBodyEntered(Node2D body)
	{
		base.OnBodyEntered(body);
		if (body is Player player)
		{
			DialogUi.Instance._shouldChangePlayerPosition = true;
		}
	}

	public override void OnBodyExited(Node2D body)
	{
		base.OnBodyExited(body);
		if (body is Player player)
		{
			DialogUi.Instance._shouldChangePlayerPosition = false;
		}
	}

	public override void Interact()
	{
		base.Interact();

		if (DialogUi.Instance._isDialogInBranch)
		{
			return;
		}

		if (DialogUi.Instance._isStartDialog)
		{
			if (DialogUi.Instance._isTyping)
			{
				DialogUi.Instance.CompleteCurrentText();
				return;
			}

			DialogUi.Instance.ShowNextLine();
			return;
		}
		else
		{
			_startDialogue.Start();
		}
	}

	private void OnTimeOut()
	{
		var dialogueData = DialogUi.LoadDialogueFromJson(_dialogueJsonPath, _dialogueId);
		if (dialogueData != null)
		{
			DialogUi.Instance.StartDialog(dialogueData, _dialogueJsonPath);
		}
		return;
	}

	private void showIcon()
	{
		_iconShow.Visible = true;
	}

	private void hideIcon()
	{
		_iconShow.Visible = false;
	}

	#region 获取LeftPosition和RightPosition的位置
	public Vector2 GetLeftGlobalPosition()
	{
		return LeftPosition.GlobalPosition;
	}

	public Vector2 GetRightGlobalPosition()
	{
		return RightPosition.GlobalPosition;
	}
	#endregion
}
