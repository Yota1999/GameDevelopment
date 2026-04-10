using Godot;
using System;

public partial class EnemyPanel : HBoxContainer
{
    [Export]private States states;

    [Export] private TextureProgressBar _HealthBarBox;
    [Export] private TextureProgressBar _redHealthBar;
    

    public override void _Ready()
    {

        states.HealthChange += updateHealth;

    }


    private void updateHealth()
    {
        var percentage = states.Health / (float)states.MaxHealth;
        _HealthBarBox.Value = percentage;
        
        //TweenProperty(节点，"属性"，目标值，持续时间)
        CreateTween().TweenProperty(_redHealthBar, "value", percentage, 0.5);
    }
}
