using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Node
{
    [Export] public int MaxHealth { get; set; } = 100;

    public int CurrentHealth { get; set; }

    [Signal] public delegate void HealthChangedEventHandler(int newHealth, int oldHealth);

    [Signal] public delegate void DiedEventHandler();


    public override void _Ready()
    {
        CurrentHealth = MaxHealth;

        // if(Owner is TestPlayer player)
        // {
        //     CurrentHealth = Game.Instance.HealthComponent.CurrentHealth;
        // }
    }



    public void TakeDamage(int damageAmount)
    {
        if (CurrentHealth <= 0) return;

        GD.Print("造成伤害");

        int oldHealth = CurrentHealth;
        CurrentHealth -= damageAmount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

        EmitSignal(SignalName.HealthChanged, CurrentHealth, oldHealth);//受到伤害后，发出信号（希望状态槽接受）

        GD.Print("当前血量: " + CurrentHealth );

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }


    private void Die()
    {
        GD.Print($"{Owner.Name} 死亡！");
    }
}
