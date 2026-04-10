using Godot;
using System;
using System.Linq;
using System.Threading.Tasks; 
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public enum State : int
{
	IDLE,
	RUNNING,
	JUMP,
	Fall,
	LANDING,
	ATTACK1,
	ATTACK2,
	ATTACK3,
	ATTACK4,
	HURT,
	DIE,
	TELEPORT,
}

public enum Direction : int
{
	LEFT = -1,
	RIGHT = 1,
}

public partial class Player : CharacterBody2D
{

	#region (_Ready)
	public override void _Ready()
	{
		states = Game.Instance.states;

		if (InteractableWith == null)
		{
			GD.Print("数组为空");
		}
		else
		{
			GD.Print(InteractableWith);
		}

		#region 01
		AddToGroup("Player");

		camera2D = GetNode<Camera2D>("Camera2D");

		// _animatedSprite2D.FlipH = true;
		area2D = GetNode<Area2D>("Area2D");


		_animatedSprite2D.AnimationFinished += OnAnimationFinished;//判断LANDING动画是否结束？
		#endregion

		#region 攻击动画部分
		_graphics.Visible = false;


		_animationPlayer.AnimationFinished += OnAttackAnimationFinished;

		if (_hurtBox is HurtBox hurtBox)
		{
			hurtBox.Hurt += onHurtBoxEntered;
		}

		#endregion

		DialogUi.Instance.EndDialogAndCanMove += OnEndDialogAndCanMove;

	}

	#endregion


	#region 移动相关(_PhysicsProcess)

	public override void _UnhandledInput(InputEvent @event)
	{
		//如果正在对话，判断是否按下的是Z键
		if (DialogUi.Instance != null && DialogUi.Instance._isStartDialog)
		{
			if (DialogUi.Instance.CurrentInteractionMode == InteractionMode.BRANCH_SELECTION)
			{
				HandleBranchesSelectionInput(@event);
				return;
			}

			if (!@event.IsActionPressed("Z"))
			{
				return;
			}
		}


		if (@event.IsActionPressed("Z")
			&& Game.Instance.canClickButton
			&& InteractableWith.Count != 0
			&& IsOnFloor()
			&& _canInteract
			// && !isMovingToInteraction
			)
		{
			GD.Print("对话！！");
			if (DialogUi.Instance._shouldChangePlayerPosition == true)
			{
				ChangePlayerPosition();
				DialogUi.Instance._shouldChangePlayerPosition = false;
				InteractableWith[InteractableWith.Count - 1].Interact();
			}
			else
			{
				InteractableWith[InteractableWith.Count - 1].Interact();
			}
		}

		if (@event.IsActionPressed("jump") && isCanJump)
		{
			_jumpRequestTimer.Start();
		}

		if (@event.IsActionReleased("jump") && isCanJump)
		{
			_jumpRequestTimer.Stop();
			if (velocity.Y < JumpVelocity / 2)
			{
				velocity.Y = JumpVelocity / 2;
			}
		}

		if (@event.IsActionPressed("Attack") && _canCombo)
		{
			_isComboRequested = true;
		}


	}

	/// <summary>
	/// 玩家与npc交互时
	/// </summary>
	private async void ChangePlayerPosition()
	{

		if (InteractableWith.Count == 0) return;

		_dialogueStartDirection = (int)_currentDirection;
		GD.Print("_dialoguestartDirection的值为：" + _dialogueStartDirection);

		var targetInteractable = InteractableWith[InteractableWith.Count - 1];
		_lockedInteractable = targetInteractable; // 锁定交互对象

		if (InteractableWith[InteractableWith.Count - 1] is IHasDialogPositions _dialogInteract)
		{
			Vector2 leftPosition = _dialogInteract.GetLeftGlobalPosition();
			Vector2 rightPosition = _dialogInteract.GetRightGlobalPosition();

			// 只计算水平方向的距离，保持Y坐标与玩家当前位置相同
			float distanceToLeft = Mathf.Abs(GlobalPosition.X - leftPosition.X);
			float distanceToRight = Mathf.Abs(GlobalPosition.X - rightPosition.X);


			targetPosition = distanceToLeft < distanceToRight ? leftPosition : rightPosition;
		}
		else
		{
			return;
		}

		await MoveToPosition(targetPosition);

		GD.Print("开始执行Interact()");
		GD.Print("_lockedInteractable为： " + _lockedInteractable.Name);
		_lockedInteractable.Interact();
		
	}

	private async Task MoveToPosition(Vector2 targetPos)
	{
		var stateMachine = GetNode<StateMachine>("StateMachine");

		stateMachine.SetProcess(false);
		stateMachine.SetPhysicsProcess(false);

		float arrivalThreshold = 3f;
		float _directionX = Mathf.Sign(targetPos.X - GlobalPosition.X);

		while (Mathf.Abs(GlobalPosition.X - targetPos.X) > arrivalThreshold)
		{

			// 计算移动方向
			float directionX = _directionX;
			DirectionX = _directionX;


			velocity.X = directionX * Speed * 0.3f;
			// velocity.Y = 0; // 确保Y轴速度为0，不应用重力


			if (directionX != 0)
			{
				_animatedSprite2D.FlipH = directionX < 0;
				_currentDirection = directionX < 0 ? Direction.LEFT : Direction.RIGHT;
				
				GD.Print("_currentDirection为： " + _currentDirection);
			}

			if (!_animatedSprite2D.IsPlaying() || _animatedSprite2D.Animation != "walk")
			{
				_animatedSprite2D.Play("walk");
			}

			Velocity = velocity;

			MoveAndSlide();

			await ToSignal(GetTree(), "process_frame");

		}

		// 移动结束后播放站立动画
		_animatedSprite2D.Play("stand");


		if (_currentDirection == Direction.LEFT && _dialogueStartDirection > 0)
		{
			
			UpdateDirection(false); // 面向右
		}
		else if (_currentDirection == Direction.LEFT && _dialogueStartDirection < 0)
		{
			
			UpdateDirection(false); // 面向右
		}
		else if (_currentDirection == Direction.RIGHT && _dialogueStartDirection > 0)
		{
			
			UpdateDirection(true); // 面向左
		}
		else if (_currentDirection == Direction.RIGHT && _dialogueStartDirection < 0)
		{
			
			UpdateDirection(true); // 面向左
		}

		Velocity = Vector2.Zero;

		await ToSignal(GetTree(), "process_frame");

	}
	

	private void UpdateDirection(bool facingLeft)
	{
		// 更新动画精灵的翻转
		_animatedSprite2D.FlipH = facingLeft;
		_attackSprite.FlipH = facingLeft;
		
		// 更新_graphics的缩放（如果使用缩放来翻转）
		if(_currentDirection == Direction.LEFT){_graphics.Scale = new Vector2(facingLeft ? -1 : 1, 1);}
		
		
		// 更新碰撞框的缩放
		float directionSign = facingLeft ? -1 : 1;
		_hitBox.Scale = new Vector2(directionSign * Mathf.Abs(_hitBox.Scale.X), _hitBox.Scale.Y);
		_hurtBox.Scale = new Vector2(directionSign * Mathf.Abs(_hurtBox.Scale.X), _hurtBox.Scale.Y);
		
		// 更新当前方向
		_currentDirection = facingLeft ? Direction.LEFT : Direction.RIGHT;
	}

	private void OnEndDialogAndCanMove()
	{
		var stateMachine = GetNode<StateMachine>("StateMachine");
		stateMachine.SetProcess(true);
		stateMachine.SetPhysicsProcess(true);
		stateMachine.ForceTransitionTo(stateMachine.currentState);//强制更新角色的状态
	}




	#region tick_physics
	/// <summary>
	/// 子进程
	/// </summary>
	/// <param name="state">当前状态</param>
	/// <param name="delta"></param>
	public void tick_physics(State state, double delta)
	{

		var _animatedSprite2DModulate = _animatedSprite2D.Modulate;
		var _graphicsModulate = _graphics.Modulate;
		if (_afterHurt.TimeLeft > 0)//受伤后角色的闪烁动画
		{
			var _sin = Mathf.Sin(Time.GetTicksMsec() * 0.04f);

			_animatedSprite2DModulate.A = _sin + 0.5f;
			_animatedSprite2D.Modulate = _animatedSprite2DModulate;

			_graphicsModulate.A = _sin + 0.5f;
			_graphics.Modulate = _graphicsModulate;
		}
		else
		{
			_animatedSprite2DModulate.A = 1;
			_animatedSprite2D.Modulate = _animatedSprite2DModulate;

			_graphicsModulate.A = 1;
			_graphics.Modulate = _graphicsModulate;
		}


		if (state == State.LANDING && !_canMove)
		{
			Velocity = new Vector2(0, 0);
			MoveAndSlide();
			return;
		}

		switch (state)
		{
			case State.IDLE:
				move(Speed, delta);
				break;

			case State.RUNNING:
				move(Speed, delta);
				break;

			case State.JUMP:
				move(Speed, delta);
				break;

			case State.Fall:
				move(Speed, delta);
				break;

			case State.LANDING:
				move(Speed, delta);
				break;

			case State.ATTACK1:
				move(0, delta);
				break;

			case State.ATTACK2:
				move(0, delta);
				break;

			case State.ATTACK3:
				if (_shouldAhead.IsColliding())
				{
					velocity.X = 600 * (int)_currentDirection;
				}
				else
				{
					velocity.X = 0;
				}
				Velocity = velocity;
				MoveAndSlide();
				break;

			case State.ATTACK4:
				velocity.X = 0;
				Velocity = velocity;
				break;

			case State.HURT:
				if (!IsOnFloor())
				{
					velocity.Y += gravity * (float)delta;
				}
				Velocity = velocity;
				MoveAndSlide();
				break;

			case State.DIE:
				velocity.X = 0;
				velocity.Y = 100.0f;
				Velocity = velocity;
				MoveAndSlide();
				break;

			case State.TELEPORT:
				// 在传送状态下，玩家完全静止
				velocity.X = 0;
				if (!IsOnFloor())
				{
					velocity.Y = 1000;
				}
                else
                {
					velocity.Y = 0;
                }
				Velocity = velocity;
				MoveAndSlide();
				break;
		}
	}
	#endregion


	#region move
	/// <summary>
	/// 移动和转向
	/// </summary>
	/// <param name="Speed">速度大小</param>
	/// <param name="delta"></param>
	public void move(float Speed, double delta)
	{
		if (!_canMove)
		{
			Velocity = new Vector2(0, Velocity.Y); // 禁止移动时水平速度归零
			MoveAndSlide();
			return;
		}

		// 如果是攻击状态，禁止方向更新
		var stateMachine = GetNode<StateMachine>("StateMachine");
		if (stateMachine.currentState >= (int)State.ATTACK1 && stateMachine.currentState <= (int)State.ATTACK4)
		{
			Velocity = new Vector2(0, Velocity.Y);
			MoveAndSlide();
			return;
		}


		//非攻击状态下的正常逻辑
		var moveMent = Input.GetAxis("MoveLeft", "MoveRight");

		var acceleration = IsOnFloor() ? FloorAcceleration : AirAcceleration;

		velocity.X = moveMent * Speed;

		if (!IsOnFloor())
		{
			velocity.Y += (float)(gravity * delta);
		}
		else
		{
			velocity.Y = Mathf.MoveToward(velocity.Y, 0, (float)(gravity * delta * 0.1f));
		}

		if (moveMent != 0)
		{

			_animatedSprite2D.FlipH = moveMent < 0;
			_attackSprite.FlipH = moveMent < 0;

			//在转向时，翻转攻击框，受击框，主碰撞框的位置
			_hitBox.Scale = new Vector2(Mathf.Sign(moveMent) * Mathf.Abs(_hitBox.Scale.X), _hitBox.Scale.Y);
			_hurtBox.Scale = new Vector2(Mathf.Sign(moveMent) * Mathf.Abs(_hurtBox.Scale.X), _hurtBox.Scale.Y);
			// _mainCollisionShape.Position = new Vector2(Mathf.Sign(direction) * Mathf.Abs(_mainCollisionShape.Position.X) * -1, _mainCollisionShape.Position.Y);

			bool facingLeft = moveMent < 0;
			_currentDirection = facingLeft ? Direction.LEFT : Direction.RIGHT;
		}

		Velocity = velocity;

		MoveAndSlide();
	}
	#endregion
	#endregion


	#region 金币相关原始代码

	// 当前金币属性，设置时会触发信号和UI更新
	public int CurrentGold
	{
		get
		{
			if (_playerData == null)
			{
				GD.PrintRich("[color=red]PlayerData为空[/color]");
			}
			return _playerData.Gold;
		}
		private set
		{
			int oldValue = _playerData.Gold;
			_playerData.Gold = Math.Max(0, value);
			EmitSignal(SignalName.GoldChanged, _playerData.Gold, _playerData.Gold - oldValue);
			_playerData.Save(); // 每次金币变动都自动保存
			GD.PrintRich($"[color=green]当前金币: {_playerData.Gold}[/color]");
		}
	}

	//添加金币
	public void AddGold(int amount)
	{
		if (amount > 0)
		{
			CurrentGold += amount;
		}
	}

	// 消费金币
	public bool SpendGold(int amount)
	{
		if (amount <= 0)
		{
			GD.PrintRich("[color=red]金币消费量必须大于0[/color]");
			return false;
		}

		if (CurrentGold >= amount)
		{
			CurrentGold -= amount;
			return true;
		}

		GD.PrintRich("[color=red]金币不足[/color]");
		return false;
	}
	#endregion


	#region 重置金币
	/// <summary>
	/// 开发期间使用，使玩家的数据（如金币变为0）
	/// </summary>
	public void ResetGold()
	{
		GD.PrintRich("[color=green]金币已重置为0[/color]");
		_playerData.Gold = 0; // 这会自动触发保存
	}
	#endregion


	#region 移动相关(进阶)

	#region get_next_state
	public int get_next_state(State state)
	{
		//如果在传送状态，则保持状态不变
		if (state == State.TELEPORT)
		{
			return StateMachine.KEEPCURRENT;
		}

		if (states.Health == 0)
		{
			return state == State.DIE ? StateMachine.KEEPCURRENT : (int)State.DIE;
		}

		//减除血量
		if (_pendingDamage != null)
		{
			_whenHurt = true;
			_whenAttack = false;
			return (int)State.HURT;
		}

		var canJump1 = IsOnFloor();
		var canJump2 = _coyoteTimer.TimeLeft > 0;
		var shouldJump1 = canJump1 && _jumpRequestTimer.TimeLeft > 0;
		var shouldJump2 = canJump2 && _jumpRequestTimer.TimeLeft > 0;

		if (shouldJump1 && !_whenAttack && !_whenHurt)
		{
			_canInteract = false;
			_remainingAirJump -= 1;
			return (int)State.JUMP;
		}

		if (shouldJump1 && !_whenAttack && !_whenHurt)
		{
			_canInteract = false;
			return (int)State.JUMP;
		}

		var direction = Input.GetAxis("MoveLeft", "MoveRight");
		var isStill = direction == 0 && velocity.X == 0;

		switch (state)
		{
			case State.IDLE:
				beforeIDLEEnter();
				_canInteract = true;

				if (Input.IsActionJustPressed("Attack") && isStill && IsOnFloor())
				{
					_canInteract = false;
					_canMove = false;
					_whenAttack = true;

					_graphics.Visible = true;
					_animatedSprite2D.Visible = false;
					return (int)State.ATTACK1;
				}
				if (!isStill)
				{
					return (int)State.RUNNING;
				}
				if (!IsOnFloor())
				{
					_canInteract = false;
					velocity.Y = 0;
					return (int)State.Fall;
				}
				break;

			case State.RUNNING:
				if (Input.IsActionJustPressed("Attack") && !isStill && IsOnFloor())
				{

					_canMove = false;
					_whenAttack = true;

					_graphics.Visible = true;
					_animatedSprite2D.Visible = false;

					//使玩家在攻击后不会再强制移动
					velocity.X = 0;
					velocity.Y = 0;
					Velocity = velocity;

					MoveAndSlide();

					return (int)State.ATTACK1;
				}
				if (isStill)
				{
					return (int)State.IDLE;
				}
				if (!IsOnFloor())
				{
					velocity.Y = 0;
					return (int)State.Fall;
				}
				break;

			case State.JUMP:
				if (_ClearDoubleJump && _canDoubleJump && _remainingAirJump > 0 && Input.IsActionJustPressed("jump") && !IsOnFloor())
				{
					velocity.Y = JumpVelocity;
					_remainingAirJump -= 1.0f;
				}


				if (velocity.Y > 0)
				{
					return (int)State.Fall;
				}
				else if (IsOnCeiling())
				{
					velocity.Y = 0;
					return (int)State.Fall;
				}
				break;

			case State.Fall:
				if (_ClearDoubleJump && _canDoubleJump && _remainingAirJump > 0f && Input.IsActionJustPressed("jump") && !IsOnFloor())
				{
					_remainingAirJump -= 1;
					return (int)State.JUMP;
				}
				if (IsOnFloor())
				{

					_canDoubleJump = true;
					_remainingAirJump = 2f;

					float fallDistance = Mathf.Abs(_fallingStartHeight - GlobalPosition.Y);
					if (fallDistance >= _highFallThreshold)
					{
						isCanJump = false;
						return (int)State.LANDING;
					}
					else
					{
						return isStill ? (int)State.IDLE : (int)State.RUNNING;
					}
				}

				break;

			case State.LANDING:
				if (!_animatedSprite2D.IsPlaying())
				{
					return (int)State.IDLE;
				}
				break;

			case State.ATTACK1:
			case State.ATTACK2:
			case State.ATTACK4:

				if (_animationPlayer.CurrentAnimation == "" || !_animationPlayer.IsPlaying())
				{
					if (_isComboRequested && state == State.ATTACK1)
					{
						return (int)State.ATTACK2;
					}
					else if (_isComboRequested && state == State.ATTACK2)
					{
						return (int)State.ATTACK3;
					}
					else
					{
						velocity.X = 0;
						Velocity = velocity;
						return (int)State.IDLE;
					}
				}
				break;
			case State.ATTACK3:
				if (!_animationPlayer.IsPlaying())
				{
					if (_isComboRequested)
					{
						return (int)State.ATTACK4;
					}
					else
					{
						velocity.X = 0;
						Velocity = velocity;
						return (int)State.IDLE;
					}
				}
				break;

			case State.HURT:
				if (!_animationPlayer.IsPlaying())
				{
					_graphics.Visible = false;
					_afterHurt.Start();
					return (int)State.IDLE;
				}
				break;
			case State.TELEPORT:
				return StateMachine.KEEPCURRENT;

		}
		return StateMachine.KEEPCURRENT;
	}
	#endregion



	#region transition_state
	public void transition_state(State from, State to)
	{
		if (!GroundStates.Contains(from) && GroundStates.Contains(to))
		{
			_canMove = true;
			_coyoteTimer.Stop();
		}
		switch (to)
		{
			case State.IDLE:
				_animatedSprite2D.Play("stand");
				//重置二连跳
				_canDoubleJump = true;
				_remainingAirJump = 2;
				break;
			case State.RUNNING:
				_animatedSprite2D.Play("walk");
				//重置二连跳
				_canDoubleJump = true;
				_remainingAirJump = 2;
				break;

			case State.JUMP:
				_animatedSprite2D.Play("jump");

				velocity.Y = JumpVelocity;
				_coyoteTimer.Stop();
				_jumpRequestTimer.Stop();
				break;

			case State.Fall:
				_animatedSprite2D.Play("fall");
				_fallingStartHeight = GlobalPosition.Y;
				if (GroundStates.Contains(from))
				{
					_remainingAirJump += 1;
					_coyoteTimer.Start();
				}
				break;

			case State.LANDING:
				_animatedSprite2D.Play("landing");
				_canMove = false;
				_canInteract = false;
				//重置二连跳
				_canDoubleJump = true;
				_hasDoubleJumped = false;
				break;
			case State.ATTACK1:
				_animationPlayer.Play("Attack01");
				_isComboRequested = false;
				break;
			case State.ATTACK2:
				_animationPlayer.Play("Attack02");
				_isComboRequested = false;
				break;
			case State.ATTACK3:
				_animationPlayer.Play("Attack03");
				_isComboRequested = false;

				UpdateDirectionDuringAttack();//允许改变方向
				break;
			case State.ATTACK4:
				_animationPlayer.Play("Attack04");
				_isComboRequested = false;

				UpdateDirectionDuringAttack();//允许改变方向
				break;
			case State.HURT:
				_attackShape.Disabled = true;
				_attackShape02.Disabled = true;
				_attackShape03.Disabled = true;
				_attackShape04.Disabled = true;

				_animatedSprite2D.Visible = false;
				_graphics.Visible = true;

				_animationPlayer.Play("getHurt");
				states.Health -= _pendingDamage.amount;
				DamageDirection = _pendingDamage.source.GlobalPosition.DirectionTo(GlobalPosition);
				velocity.X = DamageDirection.X * _damageBackAmount;
				velocity.Y = DamageDirection.Y * _damageBackAmount;
				Velocity = velocity;

				_pendingDamage = null;
				_whenAttack = false;
				isCanJump = true;
				break;
			case State.DIE:
				_animatedSprite2D.Visible = false;
				_graphics.Visible = true;
				InteractableWith.Clear();
				_animationPlayer.Play("die");
				break;
			case State.TELEPORT:
				_animatedSprite2D.Play("stand");
				_canMove = false;
				_canInteract = false;
				isCanJump = false;

				_hurtBox.SetDeferred("monitorable", false);
				_attackShape.SetDeferred("disabled", true);
				_attackShape02.SetDeferred("disabled", true);
				_attackShape03.SetDeferred("disabled", true);
				_attackShape04.SetDeferred("disabled", true);

				_animatedSprite2D.Visible = true;
				_graphics.Visible = false;
				break;
			default:
				if (from == State.TELEPORT)
				{
					_canMove = true;
					_canInteract = true;
					isCanJump = true;

					// 重置跳跃相关状态
					_jumpRequestTimer.Stop();
					_coyoteTimer.Stop();
					
					// 重置二连跳
					_canDoubleJump = true;
					_remainingAirJump = 2f;

					_hurtBox.SetDeferred("monitorable", true);
					_attackShape.SetDeferred("disabled", false);
					_attackShape02.SetDeferred("disabled", false);
					_attackShape03.SetDeferred("disabled", false);
					_attackShape04.SetDeferred("disabled", false);
				}
				break;
		}
	}

	#endregion

	#region 用于更新方向
	private void UpdateDirectionDuringAttack()
	{

		if (DialogUi.Instance != null && DialogUi.Instance._isStartDialog)
        {
            return;
        }
        
		var moveMent2 = Input.GetAxis("MoveLeft", "MoveRight");
		if (moveMent2 != 0)
		{
			_animatedSprite2D.FlipH = moveMent2 < 0;
			_attackSprite.FlipH = moveMent2 < 0;
			_currentDirection = moveMent2 < 0 ? Direction.LEFT : Direction.RIGHT;

			_hitBox.Scale = new Vector2(Mathf.Sign(moveMent2) * Mathf.Abs(_hitBox.Scale.X), _hitBox.Scale.Y);
			_hurtBox.Scale = new Vector2(Mathf.Sign(moveMent2) * Mathf.Abs(_hurtBox.Scale.X), _hurtBox.Scale.Y);
		}
	}
	#endregion



	private void OnAnimationFinished()
	{
		if (_animatedSprite2D.Animation == "landing")
		{
			_canMove = true; // 动画结束后恢复移动
			_canInteract = true;
			_coyoteTimer.Stop(); // 清除残留的计时器
			isCanJump = true;
		}
	}


	private void sprite0Player1()
	{
		_animatedSprite2D.Visible = false;
		_graphics.Visible = true;
	}
	#endregion


	#region ATTACK03状态--方法
	private void startAttack03()
	{
		velocity.X = 400 * (int)_currentDirection;
		Velocity = velocity;
		MoveAndSlide();
	}

	private void setSpeedToZero()
	{
		velocity.X = 0;
		Velocity = velocity;
	}
	#endregion
	


}
