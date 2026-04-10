using Godot;
using System;

[GlobalClass]
public partial class States : Node
{
    [Signal] public delegate void HealthChangeEventHandler();

    [Export] public int MaxHealth { get; set; } = 3;

    private int _health;
    public int Health
    {
        get => _health;
        set
        {
            value = Mathf.Clamp(value, 0, MaxHealth);
            if (_health == value)
            {
                return;
            }
            _health = value;
            EmitSignal(SignalName.HealthChange);
        }
    }


    public override void _Ready()
    {
        _health = MaxHealth;
    }
    
    

}
