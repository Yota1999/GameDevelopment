using Godot;
using System;

public partial class NpcRobot02Moving : CharacterBody2D
{
	[Export] public float MoveSpeed = 100f;

	[Export] private Sprite2D _sprite;

	[Export] private Node2D _graphics;

	[Export] private RayCast2D _rayCast;

	[Export] private AnimationPlayer _animationPlay;

	private Vector2 _velocity = Vector2.Zero;

	private int _currentDirection = -1;

	private bool _isWorking = false;

	private bool _isReturningToRest = false;


	/// <summary>
	/// 休息时返回的位置
	/// </summary>
	private Vector2 _targetRestPosition;

	private Action _onReachedRestPosition;

	private float _returnSpeed = 80f;

	private bool _movementEnabled = true;

	[Signal] public delegate void SetCollisionShapeAbleEventHandler();


	public override void _Ready()
	{
		SetDirection(-1);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isReturningToRest)
		{
			HandleReturnToRest((float)delta);
		}
		else if (_isWorking && _movementEnabled)
		{
			HandleWorkingMovement((float)delta);
		}
		else if (_isWorking && !_movementEnabled)
		{
			// 移动被禁用时，确保速度为0
			Velocity = Vector2.Zero;
		}

		MoveAndSlide();

		if (_isWorking && !_isReturningToRest && _movementEnabled) //检测障碍物
		{
			CheckForObstacles();
		}
	}





	/// <summary>
	/// 开始工作函数
	/// </summary>
	public void StartWorking()
	{
		_isWorking = true;
		_isReturningToRest = false;
		_velocity = Vector2.Zero;
		_movementEnabled = true;// 默认启用移动
	}





	public void StopWorking()
	{
		_isWorking = false;
		_isReturningToRest = false;
		_velocity = Vector2.Zero;
	}

	/// <summary>
	/// 返回休息的点位
	/// </summary>
	/// <param name="restPosition"></param>
	/// <param name="onReached"></param>
	public void ReturnToRestPosition(Vector2 restPosition, Action onReached)
	{
		_isWorking = false;
		_targetRestPosition = restPosition;
		_onReachedRestPosition = onReached;
		_isReturningToRest = true;

		_animationPlay.Play("Walk");

		Vector2 directionToRest = (_targetRestPosition - GlobalPosition).Normalized();

		_currentDirection = directionToRest.X > 0 ? 1 : -1;
		UpdateSpriteFlip();
		UpdateGraphics();
		
		

	}

	/// <summary>
	/// 处理返回休息位置的移动
	/// </summary>
	/// <param name="delta"></param>
	private void HandleReturnToRest(float delta)
	{
		Vector2 direction = (_targetRestPosition - GlobalPosition).Normalized();

		Velocity = direction * _returnSpeed;

		if (direction.X != 0)
		{
			_currentDirection = direction.X > 0 ? 1 : -1;
			UpdateGraphics();
			UpdateSpriteFlip();
		}


		if (GlobalPosition.DistanceTo(_targetRestPosition) < 5f)
		{
			// _animationPlay.Play("IDLE");
			GlobalPosition = _targetRestPosition;
			_isReturningToRest = false;
			_velocity = Vector2.Zero;
			SetMovementEnabled(false);
			_onReachedRestPosition?.Invoke();
			EmitSignal(SignalName.SetCollisionShapeAble);
		}
	}


	/// <summary>
	/// 处理工作状态的移动
	/// </summary>
	private void HandleWorkingMovement(float delta)
	{
		Velocity = new Vector2(_currentDirection * MoveSpeed, 0);
	}



	/// <summary>
	/// 设置移动方向
	/// </summary>
	public void SetDirection(int direction)
	{
		_currentDirection = direction;
		UpdateSpriteFlip();
		UpdateGraphics();
	}



	/// <summary>
	/// 随机改变方向
	/// </summary>
	public void RandomizeDirection()
	{
		// 50%概率改变方向
		if (GD.Randf() > 0.5f)
		{
			_currentDirection *= -1;
			UpdateSpriteFlip();
			UpdateGraphics();
		}
	}


	/// <summary>
	/// 强制改变方向（遇到障碍物时使用）
	/// </summary>
	public void ChangeDirection()
	{
		_currentDirection *= -1;
		UpdateSpriteFlip();
		UpdateGraphics();
		
	}


	




	/// <summary>
	/// 更新精灵翻转
	/// </summary>
	private void UpdateSpriteFlip()
	{

		if (_sprite != null)
		{
			// 如果方向为右，翻转精灵；方向为左，不翻转
			_sprite.FlipH = _currentDirection == 1;
		}
	}





	private void UpdateGraphics()
	{
		if (_graphics != null)
		{
			GD.Print("翻转");
			_graphics.Scale = new Vector2(-_currentDirection, 1);

			// 强制更新射线检测
			_rayCast.ForceRaycastUpdate();
		}
	}




	/// <summary>
	/// 获取当前方向
	/// </summary>
	public int GetCurrentDirection()
	{
		return _currentDirection;
	}





	/// <summary>
	/// 获取是否在工作状态
	/// </summary>
	public bool IsWorking()
	{
		return _isWorking;
	}


	/// <summary>
	/// 获取是否正在返回休息位置
	/// </summary>
	public bool IsReturningToRest()
	{
		return _isReturningToRest;
	}


	/// <summary>
	/// 检查障碍物
	/// </summary>
	private void CheckForObstacles()
	{
		if (_rayCast.IsColliding())
		{
			// 遇到障碍物，改变方向
			ChangeDirection();
		}
	}

	/// <summary>
	/// 设置移动是否启用
	/// </summary>
	public void SetMovementEnabled(bool enabled)
	{
		_movementEnabled = enabled;
		if (!enabled)
		{
			Velocity = Vector2.Zero;
		}
	}
	


}


	
