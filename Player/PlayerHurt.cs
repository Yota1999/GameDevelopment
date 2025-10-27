using Godot;
using System;

public partial class Player
{
    private Vector2 DamageDirection = new Vector2();
    private static float _damageBackAmount = 150.0f;

    [Export]private Timer _afterHurt;


    /// <summary>
    /// 玩家受击
    /// </summary>
    /// <param name="damage">伤害值（来源：HitBox————> onAreaEntered ————> damageInstance</param>
    private void onHurtBoxEntered(Damage damage)
    {
        if (_afterHurt.IsStopped())
        {
            _pendingDamage = damage;
        }
    }

    
    /// <summary>
    /// 将_animatedSprite2D设为'可见'
    /// </summary>
    private void beforeIDLEEnter()
    {
        _whenHurt = false;
        if (_animatedSprite2D.Visible == false)
        {
            _animatedSprite2D.Visible = true;
        }
    }
}
