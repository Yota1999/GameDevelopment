using Godot;
using System;

public partial class TestPlayer : CharacterBody2D
{
    [Export] public int speed { get; set; } = 200;

    public override void _PhysicsProcess(double delta)
    {
        var movement = Input.GetAxis("MoveLeft", "MoveRight");

        Velocity = new Vector2(movement * speed, Velocity.Y);

        MoveAndSlide();
    }

}
