using Godot;
using System;

public partial class bubuInteract01 : Node2D
{
    private enum BuBuState
    {
        IdleLeft,//向左空闲状态
        SeeRight,//看向右侧状态
        IdleRight,//向右空闲状态
        SeeLeft,//看向左侧状态
        UpHand,//抬手状态
        WaveHand,//挥手状态
        PutHandDown,//放下手状态
    }

    [Export] private Sprite2D _mainSprite;

    [Export] private AnimationPlayer _animationPlayer;

    [Export] private Area2D _seePlayer;

    private BuBuState _currentState = BuBuState.IdleLeft;

    public bool _shouldWaveHand = true;//判断BuBu是否可以挥手

    private bool _shouldChangeBuBuPosition = false;//是否需要改变bubu的朝向

    private bool _startWaveHand = false;//开始执行挥手动作

    private bool _isStopWaveHand = true;//判断是否结束挥手动作

    [Export] private Timer _checkPlayerTimer;//持续检测玩家的位置(循环计时)

    [Export] private Timer _stopWaveHand;//bubu挥手的持续时间（one shot）

    private Player _currentPlayer;




    public override void _Ready()
    {
        _animationPlayer.Play("IdleLeft");
        _seePlayer.BodyEntered += OnSeePlayerBodyEntered;
        _seePlayer.BodyExited += OnSeePlayerBodyExited;
        _checkPlayerTimer.Timeout += OnCheckPlayerTimerTimeOut;
    }

    public override void _PhysicsProcess(double delta)
    {
        BuBuState newState = (BuBuState)buBuStateChange(_currentState);
        
        // 如果状态发生变化，执行状态转换
        if (newState != _currentState)
        {
            _currentState = newState;
            transition_state(_currentState);
        }
    }



    private int buBuStateChange(BuBuState _currentState)
    {
        BuBuState nextState = _currentState;
        switch (_currentState)
        {
            case BuBuState.IdleLeft:
                if(_startWaveHand)
                {
                    _startWaveHand = false;
                    _isStopWaveHand = false;
                    nextState = BuBuState.UpHand;
                }
                if (_shouldChangeBuBuPosition && _isStopWaveHand)
                {
                    nextState = BuBuState.SeeRight;
                    _animationPlayer.Stop();
                    _shouldChangeBuBuPosition = false;
                }
                break;
            case BuBuState.SeeRight:
                if (!_animationPlayer.IsPlaying())
                {
                    nextState = BuBuState.IdleRight;
                }
                break;
            case BuBuState.IdleRight:
                if (_shouldChangeBuBuPosition)
                {
                    nextState = BuBuState.SeeLeft;
                    _animationPlayer.Stop();
                    _shouldChangeBuBuPosition = false;
                }
                break;
            case BuBuState.SeeLeft:
                if (!_animationPlayer.IsPlaying())
                {
                    nextState = BuBuState.IdleLeft;
                }
                break;
            case BuBuState.UpHand:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Stop();
                    _stopWaveHand.Start();
                    nextState = BuBuState.WaveHand;
                }
                break;
            case BuBuState.WaveHand:
                if (_stopWaveHand.IsStopped())
                {
                    _animationPlayer.Stop();
                    nextState = BuBuState.PutHandDown;
                }
                
                break;
            case BuBuState.PutHandDown:
                if (!_animationPlayer.IsPlaying())
                {
                    nextState = BuBuState.IdleLeft;
                    _isStopWaveHand = true;
                }
                break;
        }

        return (int)nextState;
    }


    private void transition_state(BuBuState to)
    {
        switch (to)
        {
            case BuBuState.IdleLeft:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("IdleLeft");
                }
                break;
            case BuBuState.SeeRight:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("SeeRight");
                }
                break;
            case BuBuState.IdleRight:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("IdleRight");
                }
                break;
            case BuBuState.SeeLeft:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("SeeLeft");
                }
                break;
            case BuBuState.UpHand:
                _animationPlayer.Play("HandsUp");
                break;
            case BuBuState.WaveHand:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("WaveHand");
                }
                break;
            case BuBuState.PutHandDown:
                if (!_animationPlayer.IsPlaying())
                {
                    _animationPlayer.Play("PutHandDown");
                }
                break;
        }
    }


    public void OnSeePlayerBodyEntered(Node2D body)
    {   
        if(body is Player player)
        {
            if(_shouldWaveHand == true && _currentState == BuBuState.IdleLeft)
            {
                _shouldWaveHand = false;
                _startWaveHand = true;
            }
            _currentPlayer = player;
            _checkPlayerTimer.Start();
        }
    }

    public void OnSeePlayerBodyExited(Node2D body)
    {
        if (body is Player player && player == _currentPlayer)
        {
            _checkPlayerTimer.Stop();
            _currentPlayer = null;
        }
    }
    

    private void OnCheckPlayerTimerTimeOut()
    {
        if (_currentPlayer != null && _isStopWaveHand)
        {
            CheckPlayerPosition(_currentPlayer);
        }
    }


    private void CheckPlayerPosition(Node2D body)
    {
        if (body is Player player)
        {
            if (player.GlobalPosition.X - GlobalPosition.X < 0)
            {
                if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "IdleLeft")
                {
                    return;
                }
                if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "IdleRight")
                {
                    _shouldChangeBuBuPosition = true;
                }
            }
            else if (player.GlobalPosition.X - GlobalPosition.X >= 0)
            {
                if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "IdleLeft")
                {
                    _shouldChangeBuBuPosition = true;
                }
                if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "IdleRight")
                {
                    return;
                }
            }
        }

    }

}
