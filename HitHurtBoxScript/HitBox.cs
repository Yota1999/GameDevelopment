using Godot;
using System;

[GlobalClass]
public partial class HitBox : Area2D
{

    [Signal] public delegate void HitEventHandler(HurtBox hurtBox);

    public override void _Ready()
    {
        AreaEntered += onAreaEntered;
    }

    private void onAreaEntered(Area2D area2D)
    {
        if (area2D is HurtBox hurtBox)
        {
            GD.Print($"[{Owner.Name}] hit [{hurtBox.Owner.Name}]");

            int damage = 1;
            if (Owner is Enemy enemy)
            {
                damage = enemy.GetDamage();
            }
            else if (Owner is Player player)
            {
                damage = player.GetCurrentAttackDamage();
            }

            var damageInstance = new Damage(damage,(Node2D)Owner);

            hurtBox.EmitSignal(HurtBox.SignalName.Hurt, damageInstance);
        }
    }

}
