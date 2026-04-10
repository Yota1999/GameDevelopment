using Godot;
using System;
using System.Collections.Generic;


[GlobalClass]
public partial class HitBoxComponent : Area2D
{
    [Export] public float Damage { get; set; } = 10.0f;

    [Export] public int KnockBackForce { get; set; } = 100;



    public override void _Ready()
    {
        AreaEntered += OnAreaEntered;
    }

    private void OnAreaEntered(Node2D body)
    {
        HealthComponent bodyHealthComponent = body.Owner.GetNode<HealthComponent>("HealthComponent");

        if (bodyHealthComponent != null)
        {
            bodyHealthComponent.TakeDamage((int)Damage);
        }
        else
        {
            GD.Print("没有生命组件");
        }
    }




}
