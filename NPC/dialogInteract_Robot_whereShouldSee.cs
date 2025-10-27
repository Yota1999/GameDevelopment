using Godot;
using System;


public partial class dialogInteract_Robot : Interactable
{
    private string[] idleAnimations = { "IDLE01", "IDLE02", "IDLE02" };
    private Player _detectedPlayer;
    private bool _isPlayerInSeeRange = false;

    // 机器人状态枚举
    private enum RobotState
    {
        Idle,           // 空闲状态
        SeeingRight,    // 正在播放SEERIGHT动画
        AfterSeeingRight, // 正在播放AFTERSEERIGHT动画
        SeeingLeft,     // 正在播放SEELEFT动画
        WaitingToTurn   // 新增：等待转头状态
    }

    private RobotState _currentState = RobotState.Idle;

    /// <summary>
    /// 记录玩家上一次的位置
    /// </summary>
    private bool _wasPlayerOnRight = false;

    /// <summary>
    /// 记录需要转向的方向
    /// </summary>
    private bool _shouldTurnLeft = false;

    public override void _Ready()
    {
        base._Ready();
        _iconShow.Play();
        _iconShow.Visible = false;

        IconShow += showIcon;
        IconHide += hideIcon;

        _startDialogue.Timeout += OnTimeOut;

        _seePlayer.BodyEntered += OnSeePlayerBodyEntered;
        _seePlayer.BodyExited += OnSeePlayerBodyExited;
        _checkPlayerPosition.Timeout += OnCheckPlayerPositionTimerTimeOut;
        _continuousCheckTimer.Timeout += OnContinuousCheckTimerTimeOut;
        //等待计时器事件
        _waitBeforeTurnTimer.Timeout += OnWaitBeforeTurnTimerTimeOut;

        // 添加统一的动画完成监听
        _animationPlayer.AnimationFinished += OnAnimationFinished;

        // 初始状态播放Idle动画
        PlayRandomIdleAnimation();
    }

    private void OnSeePlayerBodyEntered(Node2D body)
    {
        if (body is Player player && !_isPlayerInSeeRange)
        {
            _isPlayerInSeeRange = true;
            _detectedPlayer = player;
            _checkPlayerPosition.Start();

        }
    }

    private void OnSeePlayerBodyExited(Node2D body)
    {
        if (body is Player player && _isPlayerInSeeRange)
        {
            _isPlayerInSeeRange = false;
            _detectedPlayer = null;
            _checkPlayerPosition.Stop();
            _continuousCheckTimer.Stop();


            // 如果当前正在看见右边动画状态，启动等待计时器而不是立即回头
            if (_currentState == RobotState.SeeingRight || _currentState == RobotState.AfterSeeingRight)
            {

                _shouldTurnLeft = true; // 标记需要向左转
                _currentState = RobotState.WaitingToTurn;
                _waitBeforeTurnTimer.Start();
            }
        }
    }

    private void OnCheckPlayerPositionTimerTimeOut()
    {
        if (!_isPlayerInSeeRange || _detectedPlayer == null)
        {
            return;
        }

        CheckPlayerPositionAndReact();

        // 初次检测完成后，启动持续检测
        _continuousCheckTimer.Start();
    }

    /// <summary>
    /// 持续检测计时器事件
    /// </summary>
    private void OnContinuousCheckTimerTimeOut()
    {

        if (!_isPlayerInSeeRange || _detectedPlayer == null)
        {

            _continuousCheckTimer.Stop();
            return;
        }
        CheckPlayerPositionAndReact();
    }

    /// <summary>
    /// 等待计时器事件 - 等待结束后执行转头
    /// </summary>
    private void OnWaitBeforeTurnTimerTimeOut()
    {

        //等待计时器结束，执行转头
        if (_shouldTurnLeft)
        {
            // 向左转头
            PlaySeeLeftAnimation();
        }
        else
        {
            // 向右转头（如果需要的话）
            PlaySeeRightAnimation();
        }

        _shouldTurnLeft = false; // 重置标记
    }

    /// <summary>
    /// 检测玩家位置并做出相应反应
    /// </summary>
    private void CheckPlayerPositionAndReact()
    {
        Vector2 robotPosition = GlobalPosition;
        Vector2 playerPosition = _detectedPlayer.GlobalPosition;
        bool isPlayerOnLeft = playerPosition.X < robotPosition.X;
        bool isPlayerOnRight = !isPlayerOnLeft;

        bool positionChanged = (_wasPlayerOnRight && isPlayerOnLeft) || (!_wasPlayerOnRight && isPlayerOnRight);
        _wasPlayerOnRight = isPlayerOnRight;

        if (isPlayerOnLeft)
        {
            if (positionChanged && (_currentState == RobotState.SeeingRight || _currentState == RobotState.AfterSeeingRight))
            {
                _shouldTurnLeft = true;
                _currentState = RobotState.WaitingToTurn;
                _waitBeforeTurnTimer.Start();
            }
        }
        else
        {
            if (positionChanged && (_currentState == RobotState.Idle || _currentState == RobotState.SeeingLeft))
            {
                // 从左边移动到右边，立即播放动画（不需要等待）
                PlaySeeRightAnimation();
            }
            // 如果玩家一直在右边，且当前是Idle状态，也需要播放SEERIGHT动画
            else if (!positionChanged && _currentState == RobotState.Idle)
            {
                PlaySeeRightAnimation();
            }
        }
    }

    /// <summary>
    /// 统一的动画完成事件处理
    /// </summary>
    private void OnAnimationFinished(StringName animName)
    {

        switch (_currentState)
        {
            case RobotState.Idle:
                // Idle动画完成，继续播放随机Idle动画
                if (Array.Exists(idleAnimations, anim => anim == animName))
                {
                    PlayRandomIdleAnimation();
                }
                break;

            case RobotState.SeeingRight:
                // SEERIGHT动画完成
                if (animName == "SEERIGHT")
                {
                    if (_isPlayerInSeeRange)
                    {
                        // 重新检测玩家位置
                        Vector2 robotPosition = GlobalPosition;
                        Vector2 playerPosition = _detectedPlayer.GlobalPosition;
                        bool isPlayerOnLeft = playerPosition.X < robotPosition.X;

                        if (!isPlayerOnLeft)
                        {
                            // 玩家还在右边，播放AFTERSEERIGHT
                            _currentState = RobotState.AfterSeeingRight;
                            _animationPlayer.Play("AFTERSEERIGHT");
                        }
                        else
                        {
                            // 玩家移动到左边，启动等待计时器
                            _shouldTurnLeft = true;
                            _currentState = RobotState.WaitingToTurn;
                            _waitBeforeTurnTimer.Start();
                        }
                    }
                    else
                    {
                        // 玩家已离开，启动等待计时器
                        _shouldTurnLeft = true;
                        _currentState = RobotState.WaitingToTurn;
                        _waitBeforeTurnTimer.Start();
                    }
                }
                break;

            case RobotState.AfterSeeingRight:
                // AFTERSEERIGHT动画完成
                if (animName == "AFTERSEERIGHT")
                {
                    if (_isPlayerInSeeRange)
                    {
                        // 重新检测玩家位置
                        Vector2 robotPosition = GlobalPosition;
                        Vector2 playerPosition = _detectedPlayer.GlobalPosition;
                        bool isPlayerOnLeft = playerPosition.X < robotPosition.X;

                        if (!isPlayerOnLeft)
                        {
                            // 玩家还在右边，循环播放AFTERSEERIGHT
                            _animationPlayer.Play("AFTERSEERIGHT");
                        }
                        else
                        {
                            // 玩家移动到左边，启动等待计时器
                            _shouldTurnLeft = true;
                            _currentState = RobotState.WaitingToTurn;
                            _waitBeforeTurnTimer.Start();
                        }
                    }
                    else
                    {
                        // 玩家已离开，启动等待计时器
                        _shouldTurnLeft = true;
                        _currentState = RobotState.WaitingToTurn;
                        _waitBeforeTurnTimer.Start();
                    }
                }
                break;

            case RobotState.SeeingLeft:
                // SEELEFT动画完成，返回Idle状态
                if (animName == "SEELEFT")
                {
                    ReturnToIdleAnimation();
                }
                break;

            case RobotState.WaitingToTurn:
                // 等待状态不应该有动画完成事件，这里做安全处理
                break;
        }
    }

    /// <summary>
    /// 播放看见右边的动画
    /// </summary>
    private void PlaySeeRightAnimation()
    {
        _currentState = RobotState.SeeingRight;
        _animationPlayer.Play("SEERIGHT");
    }

    /// <summary>
    /// 播放看见左边的动画
    /// </summary>
    private void PlaySeeLeftAnimation()
    {
        _currentState = RobotState.SeeingLeft;
        _animationPlayer.Play("SEELEFT");

    }

    /// <summary>
    /// 返回Idle状态
    /// </summary>
    private void ReturnToIdleAnimation()
    {
        _currentState = RobotState.Idle;
        PlayRandomIdleAnimation();

    }

    /// <summary>
    /// 随机播放一个Idle动画
    /// </summary>
    private void PlayRandomIdleAnimation()
    {
        if (_currentState != RobotState.Idle) return;

        int index = GD.RandRange(0, idleAnimations.Length - 1);
        string animName = idleAnimations[index];
        _animationPlayer.Play(animName);
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        // 移除事件监听
        if (_animationPlayer != null)
        {
            _animationPlayer.AnimationFinished -= OnAnimationFinished;
        }

        // 停止所有计时器
        _checkPlayerPosition.Stop();
        _continuousCheckTimer.Stop();
        _waitBeforeTurnTimer.Stop();
    }

    
}
