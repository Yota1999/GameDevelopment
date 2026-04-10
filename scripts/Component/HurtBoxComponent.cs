using Godot;
using System;


[GlobalClass]
public partial class HurtBoxComponent : Area2D
{

    public override void _Ready()
    {
        AreaEntered += OnAreaEntered;
    }


    private void OnAreaEntered(Node2D body)
    {
        
    }


}
