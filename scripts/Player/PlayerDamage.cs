using Godot;
using System;

public partial class Player
{
    #region GetCurrentAttackDamage
    public int GetCurrentAttackDamage()
    {
        var stateMachine = GetNode<StateMachine>("StateMachine");
        State currentState = (State)stateMachine.currentState;

        if (_attackDamage.TryGetValue(currentState, out int damage))
        {
            return damage;
        }
        return 0; // 非攻击状态返回0
    }
    #endregion



    #region GetCurrentAttackCollisionShape
    private CollisionShape2D GetCurrentAttackCollisionShape()
    {
        var stateMachine = GetNode<StateMachine>("StateMachine");
        State currentState = (State)stateMachine.currentState;

        return currentState switch
        {
            State.ATTACK1 => _attackShape,
            State.ATTACK2 => _attackShape02,
            State.ATTACK3 => _attackShape03,
            State.ATTACK4 => _attackShape04,
            _ => null
        };
    }
    #endregion




    #region onAttackAnimationFinished
    private void OnAttackAnimationFinished(StringName animName)
    {
        int damage = 1;
        var stateMachine = GetNode<StateMachine>("StateMachine");
        State currentState = (State)stateMachine.currentState;

        if (currentState >= State.ATTACK1 && currentState <= State.ATTACK4)
        {
            damage = _attackDamage[currentState];
            CollisionShape2D attackCollision = GetCurrentAttackCollisionShape();
            if (attackCollision == null) return;
        }

        foreach (Area2D area in _hitBox.GetOverlappingAreas())
        {
            if (area is HurtBox hurtBox)
            {
                var damageInstance = new Damage(damage, this);
                hurtBox.EmitSignal(HurtBox.SignalName.Hurt, damageInstance);
            }
        }

        if (animName == "Attack03")
        {


            if (!_isComboRequested)
            {
                velocity.X = 0;
                Velocity = velocity;

                _whenAttack = false;
                _canMove = true;
                _graphics.Visible = false;
                _animatedSprite2D.Visible = true;
                stateMachine.currentState = (int)State.IDLE;
            }
        }
        else if (animName == "Attack01" || animName == "Attack02" || animName == "Attack04")
        {

            if (!_isComboRequested || animName == "Attack04")
            {
                _whenAttack = false;
                _canMove = true;
                _graphics.Visible = false;
                _animatedSprite2D.Visible = true;
                stateMachine.currentState = (int)State.IDLE;
            }
        }
    }
    #endregion

}
