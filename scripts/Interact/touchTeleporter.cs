using Godot;
using System;

public partial class touchTeleporter : touchInteractable
{

    [Export(PropertyHint.File, "*.tscn")] private string _path;

    [Export] public string EntryPoint;
    
    public override void _Ready()
    {
        base._Ready();
    }

    public override async void TouchInteract()
    {
        base.TouchInteract();

        var player = GetTree().GetFirstNodeInGroup("Player") as Player;
        var stateMachine = player.GetNode<StateMachine>("StateMachine");
        stateMachine.ForceTransitionTo((int)State.TELEPORT);

        // Game.Instance.EmitSignal(Game.SignalName.EnterTeleportState);

        await Game.Instance.ChangeScene(_path, EntryPoint);
    }

}
