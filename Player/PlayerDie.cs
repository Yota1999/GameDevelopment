using Godot;
using System;

public partial class Player
{

    [Signal] public delegate void PlayerDieEventHandler(Player player);
    private void die()
    {
        GD.Print("你死了");
        EmitSignal(nameof(PlayerDie),this);
    }
}
