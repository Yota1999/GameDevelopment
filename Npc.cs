using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Npc : StaticBody2D
{

	[Export] private string _dialogueId = "npc1_intro";
	[Export] private string _dialogueJsonPath = "res://Json/talk01.json";

	private AnimatedSprite2D _icon;
	private Area2D _interact;

	//其他
	private DialogUi dialogEnd;
	[Export]private AnimatedSprite2D _sprite; // 添加一个精灵引用用于控制方向
	private Player _currentPlayer; // 存储当前交互的玩家


	public override void _Ready()
	{
		AddToGroup("NPC");

		_icon = GetNode<AnimatedSprite2D>("icon");
		_icon.Play();
		_icon.Hide();

		_interact = GetNode<Area2D>("Area2D");
		_interact.BodyEntered += OnBodyEntered;
		_interact.BodyExited += OnBodyExited;


	}


	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			// _icon.Show();
			_currentPlayer = player;//用于判断转向
			// EmitSignal(SignalName.NpcEntered, this);
			EventManager.Instance.EmitSignal(EventManager.SignalName.NpcEntered, this);
			_icon.Show();
		}

	}


	private void OnBodyExited(Node2D body)
	{
		if (body is Player player)
		{
			// _icon.Hide();
			_currentPlayer = null;
			// EmitSignal(SignalName.NpcExited, this);
			EventManager.Instance.EmitSignal(EventManager.SignalName.NpcExited, this);
			_icon.Hide();
		}

	}

	public void Interact()
	{
		// 如果正在打字，完成当前文本
		if (DialogUi.Instance._isTyping)
		{
			DialogUi.Instance.CompleteCurrentText();
			return;
		}

		if (_currentPlayer != null)
		{
			FacePlayer(_currentPlayer);
		}


		if (!DialogUi.Instance._isStartDialog)
		{
			var dialogueData = DialogUi.LoadDialogueFromJson(_dialogueJsonPath, _dialogueId);
			if (dialogueData != null)
			{
				DialogUi.Instance.StartDialog(dialogueData);
			}
			return;
		}

		//否则开始下一句话
		DialogUi.Instance.ShowNextLine();

	}
	
	// 转向玩家的方法
    private void FacePlayer(Player player)
    {
        if (_sprite == null) return;
        
        if (player.GlobalPosition.X < this.GlobalPosition.X)
        {
            // 玩家在NPC左侧，NPC朝左
            _sprite.FlipH = true;
        }
        else
        {
            // 玩家在NPC右侧，NPC朝右
            _sprite.FlipH = false;
        }
    }
}
