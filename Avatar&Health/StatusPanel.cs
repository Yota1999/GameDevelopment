using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class StatusPanel : HBoxContainer
{

    private States states;

    [Export] private TextureProgressBar _HealthBarBox;
    [Export] private TextureProgressBar _redHealthBar;

    [Export] private MarginContainer _avatar;

    [Export] private bool _isShowAvatar = true;

    

    public override void _Ready()
    {
        states = Game.Instance.states;

        states.HealthChange += updateHealth;
        if (_isShowAvatar == true)
        {
            _avatar.Visible = true;
        }
        else
        {
            _avatar.Visible = false;
        }

        updateHealth(false);
        
    }

    private void updateHealth()
    {
        updateHealth(true);
    }


    private void updateHealth(bool playAnimation = true)
    {
        var percentage = states.Health / (float)states.MaxHealth;
        _HealthBarBox.Value = percentage;



        if (playAnimation)
        {
            //TweenProperty(节点，"属性"，目标值，持续时间)
            CreateTween().TweenProperty(_redHealthBar, "value", percentage, 0.5);
        }
        else
        {
            _redHealthBar.Value = percentage;
        }

        
    }
    
    /// <summary>
    /// 推出场景后自动断开连接
    /// </summary>
    public override void _ExitTree()
    {
        if (states != null)
        {
            states.HealthChange -= updateHealth;
        }
        base._ExitTree();
    }
}
