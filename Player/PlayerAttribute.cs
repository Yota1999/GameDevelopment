using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

public partial class Player
{
    public static readonly State[] GroundStates = { State.IDLE, State.RUNNING, State.LANDING, State.ATTACK1, State.ATTACK2, State.ATTACK3, State.ATTACK4 };

    #region Part01
    private PlayerData _playerData = PlayerData.Load();//玩家数据


    /// <summary>
    /// 背包相关
    /// </summary>
    [Export] public Inventory InventoryData;


    [Export] public float Speed = 200.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float FloorAcceleration = 900.0f;
    [Export] public float AirAcceleration = 10000.0f;

    #region 计时器
    [Export] private Timer _coyoteTimer;
    [Export] private Timer _jumpRequestTimer;

    #endregion

    private float gravity = (float)ProjectSettings.GetSetting("physics/2d/default_gravity") * 1.5f;
    public Camera2D camera2D;//摄影机
    [Export] private AnimatedSprite2D _animatedSprite2D;
    //检测npc
    private Area2D area2D;

    //其他
    /// <summary>
    /// 判断附近是否有NPC
    /// </summary>
    private Npc _nearByNpc;
    /// <summary>
    /// 判断附近是否有宝箱
    /// </summary>
    private TreasureBox _nearByTreasureBox;
    [Signal] public delegate void GoldChangedEventHandler(int newAmount, int change);

    protected Damage _pendingDamage;

    private Vector2 velocity;


    //玩家下落高度的判断
    public float _fallingStartHeight;
    private const float _highFallThreshold = 200.0f;

    //判断玩家是否能移动（用于LANDING状态）
    /// <summary>
    /// ?可以移动
    /// </summary>
    private bool _canMove = true;

    /// <summary>
    /// ?可以跳跃
    /// </summary>
    public bool isCanJump = true;

    /// <summary>
    /// ?可以交互
    /// </summary>
    private bool _canInteract = true;

    #endregion

    /// <summary>
    /// 攻击动画
    /// </summary>
    [Export] private Node2D _graphics;

    [Export] private Sprite2D _attackSprite;

    /// <summary>
    /// 攻击动画播放器
    /// </summary>
    [Export] private AnimationPlayer _animationPlayer;

    /// <summary>
    /// ?选择连击
    /// </summary>
    [Export] private bool _canCombo = false;

    /// <summary>
    /// ?进行连击
    /// </summary>
    [Export] private bool _isComboRequested = false;

    /// <summary>
    /// ?攻击
    /// </summary>
    private bool _whenAttack = false;

    /// <summary>
    /// ?受击
    /// </summary>
    private bool _whenHurt = false;

    /// <summary>
    /// 攻击范围
    /// </summary>
    [Export] private Area2D _hitBox;

    /// <summary>
    /// 受击范围
    /// </summary>
    [Export] private Area2D _hurtBox;

    [Export] private CollisionShape2D _mainCollisionShape;

    private States states;

    // [Export] private Area2D _playerHurtBox;

    private int getDirection { get; set; }

    private Direction _currentDirection = Direction.RIGHT;
    public Direction CurrentDirection => _currentDirection;

    [Export] private RayCast2D _shouldAhead;


    [Export] private CollisionShape2D _attackShape;
    [Export] private CollisionShape2D _attackShape02;
    [Export] private CollisionShape2D _attackShape03;
    [Export] private CollisionShape2D _attackShape04;

    private Dictionary<State, int> _attackDamage = new Dictionary<State, int>()
    {
        {State.ATTACK1, 1},
        {State.ATTACK2,1},
        {State.ATTACK3,2},
        {State.ATTACK4,4},
    };



    [Export]
    public Direction Directions
    {
        get
        {
            return _currentDirection;
        }
        set
        {
            _currentDirection = value;
        }
    }

    /// <summary>
    /// 目标位置（主要用于与npc对话时，玩家选择移动至npc左侧还是右侧）
    /// </summary>
    private Vector2 targetPosition;

    /// <summary>
    /// 对话开始的朝向（主要用于判断在与npc对话开始时，移动位置前的朝向）
    /// </summary>
    private int _dialogueStartDirection;

    private float DirectionX;

    private bool isMovingToInteraction = false;

    public Interactable _lockedInteractable;

    

}
