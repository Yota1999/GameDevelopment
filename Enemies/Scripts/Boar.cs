using Godot;
using System;


public enum BoarState
{
    IDLE,
    WALK,
    RUN,
    HURT,
    DIE,
}


public partial class Boar : Enemy
{
    [Export] public RayCast2D _wallChecker;
    [Export] public RayCast2D _floorChecker;
    [Export] public RayCast2D _playerChecker;
    [Export] private Timer _calmDownTimer;
    [Export] private Area2D _hurtBox;
    

    private BoarMachine stateMachine;

    private float _boarStateTime;

    /// <summary>
    /// 受击后退的力度
    /// </summary>
    private static float _damageBackAmount = 130.0f;

    private Vector2 DamageDirection = new Vector2();

    private bool _wasPlayerVisible = false;

    public override void _Ready()
    {
        base._Ready();
        
        stateMachine = GetNode<BoarMachine>("BoarMachine");
        _boarStateTime = 0;

        // Player.Instance.PlayerDie += onPlayerDie;

        if (_hurtBox is HurtBox hurtBox)
        {
            hurtBox.Hurt += onHurtBoxEntered;
        }

    }

    private bool _canSeePlayer()
    {
        if (!_playerChecker.IsColliding())
        {
            return false;
        }
        return _playerChecker.GetCollider() is Player;
    }

    public void tick_physics(BoarState boarState, float delta)
    {
        switch (boarState)
        {
            case BoarState.IDLE:
                _boarStateTime += delta;
                move(0.0f, delta);
                break;
            case BoarState.WALK:
                move(_maxSpeed / 3f, delta);
                break;
            case BoarState.RUN:
                if (_wallChecker.IsColliding() || !_floorChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                }
                move(_maxSpeed, delta);
                break;
            case BoarState.HURT:
                if (!IsOnFloor())
                {
                    velocity.Y += gravity * delta;
                }
                Velocity = velocity;
                MoveAndSlide();
                break;
            case BoarState.DIE:
                move(0.0f, delta);
                break;
        }
    }


    public int get_next_state(BoarState boarState)
    {
        if (states.Health == 0)
        {
            return boarState == BoarState.DIE ? BoarMachine.KEEPCURRENT : (int)BoarState.DIE;
        }

        if (_pendingDamage != null)
        {
            return (int)BoarState.HURT;
        }


        switch (boarState)
        {
            case BoarState.IDLE:
                if (_canSeePlayer())
                {
                    _calmDownTimer.Start(3f);
                    return (int)BoarState.RUN;
                }
                if (_boarStateTime > 1f)
                {
                    _boarStateTime = 0;
                    return (int)BoarState.WALK;
                }
                break;
            case BoarState.WALK:
                if (_canSeePlayer())
                {
                    _calmDownTimer.Start(3f);
                    return (int)BoarState.RUN;
                }
                if (_wallChecker.IsColliding() || !_floorChecker.IsColliding())
                {
                    return (int)BoarState.IDLE;
                }
                break;
            case BoarState.RUN:
                if (!_canSeePlayer() && _calmDownTimer.IsStopped())
                {
                    _boarStateTime = 0.0f;
                    return (int)BoarState.WALK;
                }
                if (_canSeePlayer())
                {
                    _calmDownTimer.Start(3f);
                }
                break;
            case BoarState.HURT:
                if (!_animationPlayer.IsPlaying())
                {
                    return (int)BoarState.RUN;
                }
                break;
            case BoarState.DIE:
                break;
        }
        return BoarMachine.KEEPCURRENT;
    }

    public void transition_state(BoarState from, BoarState to)
    {
        // GD.Print($"[{from}] => [{to}]");
        switch (to)
        {
            case BoarState.IDLE:
                _animationPlayer.Play("stand");
                if (_wallChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                    _wallChecker.ForceRaycastUpdate();
                    _floorChecker.ForceRaycastUpdate();
                }

                break;
            case BoarState.WALK:
                _animationPlayer.Play("walk");
                if (!_floorChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                    _wallChecker.ForceRaycastUpdate();
                    _floorChecker.ForceRaycastUpdate();
                }
                break;
            case BoarState.RUN:
                _animationPlayer.Play("run");
                _wallChecker.ForceRaycastUpdate();
                _floorChecker.ForceRaycastUpdate();
                break;
            case BoarState.HURT:
                _animationPlayer.Play("getHurt");
                states.Health -= _pendingDamage.amount;
                DamageDirection = _pendingDamage.source.GlobalPosition.DirectionTo(GlobalPosition);

                if (DamageDirection.X > 0)
                {
                    Direction = Directions.LEFT;
                }
                else
                {
                    Direction = Directions.RIGHT;
                }
                velocity.X = DamageDirection.X * _damageBackAmount;
                velocity.Y = -30.0f;
                Velocity = velocity;

                _pendingDamage = null;
                break;
            case BoarState.DIE:
                _animationPlayer.Play("die");

                break;
        }
    }





    private void onPlayerDie(Player player)
    {
        GD.Print("关闭playerChencker");
        _playerChecker.Enabled = false;
    }

}




