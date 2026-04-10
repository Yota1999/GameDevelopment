using Godot;
using System;

[GlobalClass]
public partial class Teleporter : Interactable
{

	[Export(PropertyHint.File, "*.tscn")] private string _path;

	[Export] public string EntryPoint;

	[Export] private AnimatedSprite2D _iconShow;



	public override void _Ready()
	{
		base._Ready();
		_iconShow.Play();
		_iconShow.Visible = false;

		IconShow += showIcon;
		IconHide += hideIcon;
	}
	


	public override async void Interact()
	{
		base.Interact();

		//将当前玩家转换为Teleport状态
		var player = GetTree().GetFirstNodeInGroup("Player") as Player;
		var stateMachine = player.GetNode<StateMachine>("StateMachine");
		stateMachine.ForceTransitionTo((int)State.TELEPORT);

		// Game.Instance.EmitSignal(Game.SignalName.EnterTeleportState);

		await Game.Instance.ChangeScene(_path, EntryPoint);
	}

	private void showIcon()
	{
		_iconShow.Visible = true;
	}
	
	private void hideIcon()
	{
		_iconShow.Visible = false;
	}
}





