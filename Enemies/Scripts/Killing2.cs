using Godot;
using System;

public enum Killing02State
{
    IDLE,
    WALK,
    FIND_PLAYER,
    ATTACK01,
    HURT,
    DIE,
}


public partial class Killing2 : Enemy
{

    [Export] private Sprite2D sprite2D;

    /// <summary>
    /// 受击区域
    /// </summary>
    [Export] private Area2D _hurtBox;

    /// <summary>
    /// 检测是否有玩家(if true ——> Attack)
    /// </summary>
    [Export] private Area2D _isAttackBox;

    private bool _shouldAttack = false;



    /// <summary>
    /// 状态（继承自野猪状态机）
    /// </summary>
    private BoarMachine stateMachine;

    /// <summary>
    /// 开始移动计时
    /// </summary>
    private float _killing02StateTime;

    /// <summary>
    /// 冷静计时器
    /// </summary>
    [Export] private Timer _calmDownTimer;

    [Export] private Timer _fightTime;

    private Vector2 DamageDirection = new Vector2();

    #region RayCast2D

    [Export] private RayCast2D _frontChecker;

    [Export] private RayCast2D _behindChecker;

    [Export] private RayCast2D _wallChecker;

    [Export] private RayCast2D _floorChecker;

    /// <summary>
    /// 受击闪烁计时器
    /// </summary>
    [Export] private Timer _hurtFlashTimer;

    /// <summary>
    /// 原始颜色
    /// </summary>
    private Color _originalColor;

    /// <summary>
    /// 受伤颜色（红色）
    /// </summary>
    private Color _hurtColor = new Color(1, 0, 0, 1);

    #endregion

    /// <summary>
    /// 这是一个判断方法，在enemy发现玩家后，是否持续播放findPlayer动画；
    /// </summary>
    [Export] private Timer _whenPlayFindPLayerAnimation;

    /// <summary>
    /// 受击后退距离
    /// </summary>
    private float _damageBackAmount = 80.0f;

    /// <summary>
    /// 后退衰减系数
    /// </summary>
    private float _knockbackDecay = 0.9f;

    /// <summary>
    /// 是否正在受击后退
    /// </summary>
    private bool _isKnockback = false;




    public override void _Ready()
    {
        base._Ready();

        stateMachine = GetNode<BoarMachine>("BoarMachine");
        _killing02StateTime = 0;

        _originalColor = sprite2D.Modulate;

        if (_hurtBox is HurtBox hurtBox)
        {
            hurtBox.Hurt += onHurtBoxEntered;
        }

        _isAttackBox.BodyEntered += OnBodyEntered;

        _hurtFlashTimer.Timeout += OnHurtFlashFinished;
    }

    private bool _frontCanSeePlayer()
    {
        if (!_frontChecker.IsColliding())
        {
            return false;
        }
        return _frontChecker.GetCollider() is Player;
    }

    private bool _behindCanSeePlayer()
    {
        if (!_behindChecker.IsColliding())
        {
            return false;
        }
        return _behindChecker.GetCollider() is Player;
    }

    public void tick_physics(Killing02State killing02State, float delta)
    {
        if (_isKnockback)
        {
            // 应用后退衰减
            velocity.X *= _knockbackDecay;
            velocity.Y += gravity * delta;

            // 如果后退速度很小，停止后退
            if (Mathf.Abs(velocity.X) < 5f)
            {
                velocity.X = 0;
                _isKnockback = false;
            }
        }
        else
        {
            switch (killing02State)
            {
                case Killing02State.IDLE:
                    _killing02StateTime += delta;
                    move(0.0f, delta);
                    break;
                case Killing02State.WALK:
                    move(_maxSpeed / 3f, delta);
                    if (!_floorChecker.IsColliding())
                    {
                        Direction = (Directions)((int)Direction * -1);
                        _wallChecker.ForceRaycastUpdate();
                        _floorChecker.ForceRaycastUpdate();
                    }
                    break;
                case Killing02State.FIND_PLAYER:
                    if (_behindChecker.IsColliding())
                    {
                        Direction = (Directions)((int)Direction * -1);
                        _wallChecker.ForceRaycastUpdate();
                        _floorChecker.ForceRaycastUpdate();
                    }
                    break;
                case Killing02State.ATTACK01:
                    move(0.0f, delta);
                    break;

                case Killing02State.HURT:
                    if (!IsOnFloor())
                    {
                        velocity.Y += gravity * delta;
                    }
                    Velocity = velocity;
                    MoveAndSlide();
                    break;

                case Killing02State.DIE:
                    move(0.0f, delta);
                    break;
            }
        }
        
        Velocity = velocity;
        MoveAndSlide();
    }

    public int get_next_state(Killing02State killing02State)
    {
        if (states.Health == 0)
        {
            return killing02State == Killing02State.DIE ? BoarMachine.KEEPCURRENT : (int)Killing02State.DIE;
        }

        // 如果在受击后退中，保持当前状态
        if (_isKnockback)
        {
            return BoarMachine.KEEPCURRENT;
        }

        switch (killing02State)
        {
            case Killing02State.IDLE:
                if (_frontCanSeePlayer())
                {
                    _fightTime.Start();
                    _calmDownTimer.Start();
                    return (int)Killing02State.WALK;
                }
                else if (_behindCanSeePlayer())
                {
                    _fightTime.Start();
                    _calmDownTimer.Start();
                    return (int)Killing02State.WALK;
                }


                if (_killing02StateTime > 1f)
                {
                    _killing02StateTime = 0;
                    return (int)Killing02State.WALK;
                }
                break;


            case Killing02State.WALK:
                if (_frontCanSeePlayer() && _whenPlayFindPLayerAnimation.IsStopped())
                {
                    _fightTime.Start();
                    return (int)Killing02State.FIND_PLAYER;
                }
                else if (_behindCanSeePlayer())
                {
                    _fightTime.Start();
                    _whenPlayFindPLayerAnimation.Stop();
                    return (int)Killing02State.FIND_PLAYER;
                }

                if (_frontCanSeePlayer() || _behindCanSeePlayer())
                {
                    _calmDownTimer.Start();
                }

                if (_wallChecker.IsColliding() || !_floorChecker.IsColliding())
                {
                    return (int)Killing02State.IDLE;
                }

                if (_shouldAttack)
                {
                    return (int)Killing02State.ATTACK01;
                }
                break;


            case Killing02State.FIND_PLAYER:
                if (!_animationPlayer.IsPlaying())
                {
                    _behindChecker.ForceRaycastUpdate();
                    return (int)Killing02State.WALK;
                }
                break;
            case Killing02State.ATTACK01:
                if (!_animationPlayer.IsPlaying())
                {
                    _shouldAttack = false;
                    return (int)Killing02State.WALK;
                }
                break;
            case Killing02State.DIE:
                break;
        }
        return BoarMachine.KEEPCURRENT;
    }


    public void transition_state(Killing02State from, Killing02State to)
    {
        switch (to)
        {
            case Killing02State.IDLE:
                _animationPlayer.Play("IDLE");
                if (_wallChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                    _wallChecker.ForceRaycastUpdate();
                    _floorChecker.ForceRaycastUpdate();
                }
                break;


            case Killing02State.WALK:
                _animationPlayer.Play("WALK");
                if (!_floorChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                    _wallChecker.ForceRaycastUpdate();
                    _floorChecker.ForceRaycastUpdate();
                }
                break;


            case Killing02State.FIND_PLAYER:
                if (_behindChecker.IsColliding())
                {
                    Direction = (Directions)((int)Direction * -1);
                    _wallChecker.ForceRaycastUpdate();
                    _floorChecker.ForceRaycastUpdate();
                }
                if (_whenPlayFindPLayerAnimation.IsStopped())
                {
                    _whenPlayFindPLayerAnimation.Start();
                    _animationPlayer.Play("FINDPLAYER");
                }
                break;


            case Killing02State.ATTACK01:
                _animationPlayer.Play("ATTACK01");
                break;


            // case Killing02State.HURT:
            //     _animationPlayer.Play("HURT");
            //     states.Health -= _pendingDamage.amount;
            //     DamageDirection = _pendingDamage.source.GlobalPosition.DirectionTo(GlobalPosition);

            //     if (DamageDirection.X > 0)
            //     {
            //         Direction = Directions.LEFT;
            //     }
            //     else
            //     {
            //         Direction = Directions.RIGHT;
            //     }
            //     velocity.X = DamageDirection.X * _damageBackAmount;
            //     velocity.Y = -30.0f;
            //     Velocity = velocity;

            //     _pendingDamage = null;
            //     break;


            case Killing02State.DIE:
                _animationPlayer.Play("DIE");
                break;
        }
    }


    private void onHurtBoxEntered(Damage damage)
    {
        GD.Print("检测到危险...");
        _pendingDamage = damage;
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
        // Velocity = velocity;
        _isKnockback = true;

        StartHurtFlash();

        

    }

    private void OnBodyEntered(Node2D body)
    {
        _shouldAttack = true;
    }

    private void StartHurtFlash()
    {

        _pendingDamage = null;
        // 变红
        sprite2D.Modulate = _hurtColor;

        // 启动计时器，0.15秒后恢复颜色
        _hurtFlashTimer.Start();
    }
    
    private void OnHurtFlashFinished()
    {
        sprite2D.Modulate = _originalColor;
    }
    


}
