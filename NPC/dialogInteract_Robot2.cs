using Godot;
using System;
using System.Collections;

[GlobalClass]
public partial class dialogInteract_Robot2 : Interactable, IHasDialogPositions
{
	[Export] private CollisionShape2D _interactCollisionShape;

	[Export] public Marker2D LeftPosition;
	[Export] public Marker2D RightPosition;
	/// <summary>
	/// 交互图标
	/// </summary>
	[Export] private AnimatedSprite2D _iconShow;
	/// <summary>
	/// json文件id
	/// </summary>
	[Export] private string _dialogueId;
	[Export] private string _dialogueJsonPath;
	[Export] private Timer _startDialogue;
	[Export] private AnimationPlayer _animationPlayer;
	[Export] private Area2D _seePlayer;
	[Export] private Timer _checkPlayerPosition;
	[Export] private Timer _continuousCheckTimer;
	[Export] private Timer _waitBeforeTurnTimer;

	private enum WorkingState
	{
		REST,           //休息状态
		WORKING         //工作状态
	}

	private enum WhenRestState
	{
		IDLE,
		ToSleep,
		SLEEP,
		WakeUP1,
		WakeUP2,
		SeeingRight,
		AfterSeeingRight,
		SeeingLeft,
		WaitingToTurn,
	}

	private enum WhenWorkingState
	{
		WALKING,
		TurnToClean,
		CLEAN,
		CleanToWalk,
	}


	//Working状态npc移动过程中的朝向
	private enum NpcDirection
	{
		LEFT = -1,
		RIGHT = 1,
	}


	private WorkingState _currentWorkingState;

	private WhenRestState _currentWhenRestState = WhenRestState.IDLE;

	private WhenWorkingState _currentWhenWorkingState = WhenWorkingState.WALKING;

	private int _currentDirection;

	/// <summary>
	/// 开始休息的计时器
	/// </summary>
	[Export] private Timer RestTimer;
	/// <summary>
	/// 开始工作的计时器
	/// </summary>
	[Export] private Timer WorkingTimer;
	/// <summary>
	/// 工作期间开始打扫的时间
	/// </summary>
	[Export] private Timer CleanTimer;


	#region 移动时的属性
	[Export] private float _npcSpeed = 100;

	/// <summary>
	/// 计算再walking状态下什么时候停止走路的计时器
	/// </summary>
	[Export] private Timer StopWalkTimer;

	/// <summary>
	/// 速度
	/// </summary>
	protected Vector2 velocity;


	#endregion




	#region 以下属性全部是在WorkingState = Rest时触发

	private Player _detectedPlayer;

	private bool _isPlayerInSeeRange = false;

	/// <summary>
	/// 记录玩家上一次的位置
	/// </summary>
	private bool _wasPlayerOnRight = false;

	/// <summary>
	/// 记录需要转向的方向
	/// </summary>
	private bool _shouldTurnLeft = false;
	#endregion



	/// <summary>
	/// 父节点移动控制器
	/// </summary>
	private NpcRobot02Moving _movementController;

	/// <summary>
	/// 休息的位置
	/// </summary>
	private Vector2 _restPosition;

	/// <summary>
	/// 是否正在返回休息位置
	/// </summary>
	private bool _isReturningToRest = false;




	public override void _Ready()
	{
		base._Ready();

		_movementController = GetParent<NpcRobot02Moving>();
		if (_movementController == null)
		{
			return;
		}

		_restPosition = _movementController.GlobalPosition;


		_iconShow.Play();
		_iconShow.Visible = false;

		IconShow += showIcon;
		IconHide += hideIcon;

		_startDialogue.Timeout += OnTimeOut;//1
		_seePlayer.BodyEntered += OnSeePlayerBodyEntered;//2
		_seePlayer.BodyExited += OnSeePlayerBodyExited;//3
		_checkPlayerPosition.Timeout += OnCheckPlayerPositionTimerTimeOut;//4
		_continuousCheckTimer.Timeout += OnContinuousCheckTimerTimeOut;//5

		//等待计时器事件
		_waitBeforeTurnTimer.Timeout += OnWaitBeforeTurnTimerTimeOut;//6

		// 添加统一的动画完成监听
		_animationPlayer.AnimationFinished += OnAnimationFinished;//7

		_animationPlayer.AnimationFinished += OnCleanToWalkFinished;//8

		//连接工作计时器和休息计时器
		WorkingTimer.Timeout += OnWorkingTimerTimeOut;//9
		RestTimer.Timeout += OnRestTimerTimeOut;//10

		//移动时的停止计时器
		StopWalkTimer.Timeout += OnStopWalkTimerTimeOut;//11

		CleanTimer.Timeout += OnCleanTimerTimeOut;

		_movementController.SetCollisionShapeAble += OnSetCollisionShapeAble;


		// 初始状态播放Idle动画,启动WorkingTimer
		WorkingTimer.Start();
		_currentWorkingState = WorkingState.REST;
		_animationPlayer.Play("IDLE");

		//初始设置npc的朝向为左 => -1
		_currentDirection = (int)NpcDirection.LEFT;





	}





	#region 工作计时器
	private void OnWorkingTimerTimeOut()
	{
		_interactCollisionShape.Disabled = true;


		_currentWorkingState = WorkingState.WORKING;
		_isReturningToRest = false;


		//通知移动控制器开始工作
		_movementController.StartWorking();

		_currentWhenWorkingState = WhenWorkingState.WALKING;
		_animationPlayer.Play("Walk");

		RestTimer.Start();//10
		StopWalkTimer.Start();//11

	}
	#endregion





	#region 休息计时器
	private void OnRestTimerTimeOut()
	{
		if (_currentWorkingState == WorkingState.WORKING)
		{
			_currentWorkingState = WorkingState.REST;
			_isReturningToRest = true;
			//通知移动控制器返回休息位置
			_movementController.ReturnToRestPosition(_restPosition, () => { OnReachedRestPosition(); });
		}

	}
	#endregion


	#region OnReachedRestPosition函数
	private void OnReachedRestPosition()
	{
		_isReturningToRest = false;

		//确保朝向为左
		_movementController.SetDirection(-1);

		//开始休息状态
		_currentWhenRestState = WhenRestState.IDLE;
		_animationPlayer.Play("IDLE");

		WorkingTimer.Start();
	}
	#endregion


	#region _PhysicsProcess
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);

		if (_currentWorkingState == WorkingState.WORKING && !_isReturningToRest)
		{
			HandleWorkingState((float)delta);
		}
	}
	#endregion


	#region 工作时不同状态下的处理
	private void HandleWorkingState(float delta)
	{
		switch (_currentWhenWorkingState)
		{
			case WhenWorkingState.WALKING:
				// 移动逻辑由父节点处理，这里只处理动画和状态转换
				_animationPlayer.Play("Walk");
				break;

			case WhenWorkingState.TurnToClean:
				_animationPlayer.Play("TurnToClean");
				break;

			case WhenWorkingState.CLEAN:
				_animationPlayer.Play("Clean");
				break;

			case WhenWorkingState.CleanToWalk:
				_animationPlayer.Play("CleanToWalk");
				break;
		}
	}
	#endregion


	#region OnStopWalkTimerTimeOut
	private void OnStopWalkTimerTimeOut()
	{
		if (_currentWorkingState == WorkingState.WORKING && !_isReturningToRest)
		{
			_currentWhenWorkingState = WhenWorkingState.TurnToClean;

			_movementController.SetMovementEnabled(false);
		}
	}
	#endregion


	#region OnSeePlayerBodyEntered
	private void OnSeePlayerBodyEntered(Node2D body)
	{
		if (body is Player player && !_isPlayerInSeeRange)
		{
			_isPlayerInSeeRange = true;
			_detectedPlayer = player;
			_checkPlayerPosition.Start();
			// 交互时暂停工作计时器
			if (WorkingTimer.TimeLeft > 0 && !WorkingTimer.Paused)
			{
				WorkingTimer.Paused = true;
			}
		}
	}
	#endregion


	#region OnSeePlayerBodyExited
	private void OnSeePlayerBodyExited(Node2D body)
	{
		if (body is Player player && _isPlayerInSeeRange)
		{
			_isPlayerInSeeRange = false;
			_detectedPlayer = null;
			_checkPlayerPosition.Stop();
			_continuousCheckTimer.Stop();



			if (_currentWhenRestState == WhenRestState.SeeingRight || _currentWhenRestState == WhenRestState.AfterSeeingRight)
			{

				_shouldTurnLeft = true; // 标记需要向左转
				_currentWhenRestState = WhenRestState.WaitingToTurn;
				_waitBeforeTurnTimer.Start();
			}

			if (WorkingTimer.Paused)
			{
				WorkingTimer.Paused = false;
			}
		}
	}
	#endregion





	#region 检查玩家位置计时器逻辑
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
	#endregion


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


	#region #Main -- OnAnimationFinished
	private void OnAnimationFinished(StringName animName)
	{
		if (_currentWorkingState == WorkingState.REST)
		{
			switch (_currentWhenRestState)
			{
				case WhenRestState.IDLE:
					_animationPlayer.Play("IDLE");
					break;

				case WhenRestState.SeeingRight:
					if (animName == "SEERIGHT")
					{
						if (_isPlayerInSeeRange)
						{
							Vector2 robotPosition = GlobalPosition;
							Vector2 playerPosition = _detectedPlayer.GlobalPosition;
							bool isPlayerOnLeft = playerPosition.X < robotPosition.X;

							if (!isPlayerOnLeft)
							{
								_currentWhenRestState = WhenRestState.AfterSeeingRight;
								_animationPlayer.Play("AfterSeeRight");
							}
							else
							{
								_shouldTurnLeft = true;
								_currentWhenRestState = WhenRestState.WaitingToTurn;
								_waitBeforeTurnTimer.Start();
							}
						}
						else
						{
							_shouldTurnLeft = true;
							_currentWhenRestState = WhenRestState.WaitingToTurn;
							_waitBeforeTurnTimer.Start();
						}
					}
					break;

				case WhenRestState.AfterSeeingRight:
					if (animName == "AFTERSEERIGHT")
					{
						if (_isPlayerInSeeRange)
						{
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
								_currentWhenRestState = WhenRestState.WaitingToTurn;
								_waitBeforeTurnTimer.Start();
							}
						}
						else
						{
							_shouldTurnLeft = true;
							_currentWhenRestState = WhenRestState.WaitingToTurn;
							_waitBeforeTurnTimer.Start();
						}
					}
					break;

				case WhenRestState.SeeingLeft:
					if (animName == "SEELEFT")
					{
						_currentWhenRestState = WhenRestState.IDLE;
						_animationPlayer.Play("IDLE");
					}
					break;

				case WhenRestState.WaitingToTurn:
					//无逻辑，仅等待waitTimer
					break;

				case WhenRestState.ToSleep:
					break;

				case WhenRestState.SLEEP:
					break;

				case WhenRestState.WakeUP1:
					break;

				case WhenRestState.WakeUP2:
					break;
			}
		}
		else if (_currentWorkingState == WorkingState.WORKING && !_isReturningToRest)
		{
			switch (_currentWhenWorkingState)
			{
				case WhenWorkingState.WALKING:
					if (animName == "Walk")
					{
						_currentWhenWorkingState = WhenWorkingState.TurnToClean;
						_animationPlayer.Play("TurnToClean");
						_movementController.SetMovementEnabled(false);
					}
					break;

				case WhenWorkingState.TurnToClean:
					if (animName == "TurnToClean")
					{
						_currentWhenWorkingState = WhenWorkingState.CLEAN;
						_animationPlayer.Play("Clean");
						CleanTimer.Start();
						_movementController.SetMovementEnabled(false);
					}
					break;

				case WhenWorkingState.CLEAN:
					//OnCleanTimerTimeOut()
					break;
				case WhenWorkingState.CleanToWalk:
					if (animName == "CleanToWalk")// 清洁后行走，随机改变方向
					{
						_currentWhenWorkingState = WhenWorkingState.WALKING;
						_movementController.RandomizeDirection(); // 随机改变方向
						_animationPlayer.Play("Walk");
						StopWalkTimer.Start();
						_movementController.SetMovementEnabled(true);
					}
					break;
			}
		}
	}
	#endregion


	#region OnCleanTimerTimeOut
	private void OnCleanTimerTimeOut()
	{

		_currentWhenWorkingState = WhenWorkingState.CleanToWalk;
		_animationPlayer.Play("CleanToWalk");
		_movementController.SetMovementEnabled(false);
	}
	#endregion


	#region OnCleanToWalkFinished
	private void OnCleanToWalkFinished(StringName animName)
	{
		// if (animName == "CleanToWalk")
		// {
		// 	_currentWhenWorkingState = WhenWorkingState.WALKING;
		// 	_animationPlayer.Play("Walk");
		// 	StopWalkTimer.Start();
		// }
	}
	#endregion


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
			if (positionChanged && (_currentWhenRestState == WhenRestState.SeeingRight || _currentWhenRestState == WhenRestState.AfterSeeingRight))
			{
				_shouldTurnLeft = true;
				_currentWhenRestState = WhenRestState.WaitingToTurn;
				_waitBeforeTurnTimer.Start();
			}
		}
		else
		{
			if (positionChanged && (_currentWhenRestState == WhenRestState.IDLE || _currentWhenRestState == WhenRestState.SeeingLeft))
			{
				PlaySeeRightAnimation();
			}
			else if (!positionChanged && _currentWhenRestState == WhenRestState.IDLE)
			{
				PlaySeeRightAnimation();
			}
		}


	}


	public override void OnBodyEntered(Node2D body)
	{
		base.OnBodyEntered(body);
		if (body is Player player)
		{
			DialogUi.Instance._shouldChangePlayerPosition = true;
		}
	}


	public override void OnBodyExited(Node2D body)
	{
		base.OnBodyExited(body);
		if (body is Player player)
		{
			DialogUi.Instance._shouldChangePlayerPosition = false;
		}
	}


	public override void Interact()
	{
		base.Interact();

		if (DialogUi.Instance._isDialogInBranch)
		{
			return;
		}

		if (DialogUi.Instance._isStartDialog)
		{
			if (DialogUi.Instance._isTyping)
			{
				DialogUi.Instance.CompleteCurrentText();
				return;
			}

			DialogUi.Instance.ShowNextLine();
			return;
		}
		else
		{
			_startDialogue.Start();
		}
	}


	private void OnTimeOut()
	{
		var dialogueData = DialogUi.LoadDialogueFromJson(_dialogueJsonPath, _dialogueId);
		if (dialogueData != null)
		{
			if (WorkingTimer.TimeLeft > 0 && !WorkingTimer.Paused)
			{
				WorkingTimer.Paused = true;
			}
			DialogUi.Instance.StartDialog(dialogueData, _dialogueJsonPath);
		}
		return;
	}


	private void showIcon()
	{
		_iconShow.Visible = true;
	}


	private void hideIcon()
	{
		_iconShow.Visible = false;
	}

	#region 获取LeftPosition和RightPosition的位置
	public Vector2 GetLeftGlobalPosition()
	{
		return LeftPosition.GlobalPosition;
	}

	public Vector2 GetRightGlobalPosition()
	{
		return RightPosition.GlobalPosition;
	}
	#endregion


	/// <summary>
	/// 播放看见右边的动画
	/// </summary>
	private void PlaySeeRightAnimation()
	{
		_currentWhenRestState = WhenRestState.SeeingRight;
		_animationPlayer.Play("SEERIGHT");
	}


	/// <summary>
	/// 播放看见左边的动画
	/// </summary>
	private void PlaySeeLeftAnimation()
	{
		_currentWhenRestState = WhenRestState.SeeingLeft;
		_animationPlayer.Play("SEELEFT");

	}


	private void OnSetCollisionShapeAble()
	{
		_interactCollisionShape.Disabled = false;
	}


	public override void _ExitTree()
	{
		base._ExitTree();

		if (_animationPlayer != null)
		{
			_animationPlayer.AnimationFinished -= OnAnimationFinished;
		}

		

		_checkPlayerPosition.Stop();
		_continuousCheckTimer.Stop();
		_waitBeforeTurnTimer.Stop();
		WorkingTimer.Stop();
		RestTimer.Stop();

		if (WorkingTimer.Paused)
		{
			WorkingTimer.Paused = false;
		}
	}
}
