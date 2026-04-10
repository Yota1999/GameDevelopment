using Godot;
using System;

public partial class TestStatusPanel : HBoxContainer
{
    private HealthComponent _healthComponent;

    [Export] private TextureProgressBar _healthBarBox;//绿色血条

    [Export] private TextureProgressBar _redHealthBar;//红色血条

    [Export] private MarginContainer _avatar;

    [Export] private bool _isShowAvatar = true;

    public override void _Ready()
    {
        _healthComponent = GetParent().GetNode<HealthComponent>("HealthComponent");



        _healthComponent.HealthChanged += OnHealthChanged;

        if (_isShowAvatar == true)
        {
            _avatar.Visible = true;
        }
        else
        {
            _avatar.Visible = false;
        }
    }


    private void OnHealthChanged(int CurrentHealth, int OldHealth)
    {

        GD.Print(_healthComponent.CurrentHealth + " " + _healthComponent.MaxHealth);

        float percentage = _healthComponent.CurrentHealth / (float)_healthComponent.MaxHealth;

        GD.Print("Percentage: " + percentage);

        GD.Print("Owner: " + Owner.Name + "的最大生命值为： " + _healthComponent.MaxHealth + ", "
        + "CurrentHealth: " + _healthComponent.CurrentHealth + ", Percentage: " + percentage );

        _healthBarBox.Value = percentage;

        CreateTween().TweenProperty(_redHealthBar, "value", percentage, 0.5);
    }

    

    public override void _ExitTree()
    {
        if (_healthComponent != null)
        {
            _healthComponent.HealthChanged -= OnHealthChanged;
        }
        base._ExitTree();
    }
}
