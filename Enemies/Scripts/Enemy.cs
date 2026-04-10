using Godot;
using System;

public enum Directions
{
    LEFT = -1,
    RIGHT = 1,
}

public partial class Enemy : CharacterBody2D
{
    /// <summary>
    /// 存储Enemy的Sprite2D，其他节点类型
    /// </summary>
    [Export] private Node2D _graphics;

    protected Vector2 velocity;

    private Directions _direction = Directions.LEFT;
    [Export]
    public Directions Direction
    {
        get => _direction;
        set
        {
            _direction = value;
            if (_graphics != null)
            {
                _graphics.Scale = new Vector2(-(int)value, _graphics.Scale.Y);
            }
            else
            {
                GD.Print("_graphics为空");
            }
            // GD.Print($"Direction changed to: {value}");
        }
    }


    [Export] public AnimationPlayer _animationPlayer;
    [Export] private Node EnemyMachine;

    protected float gravity = (float)ProjectSettings.GetSetting("physics/2d/default_gravity");

    [Export] public float _maxSpeed = 120f;
    [Export] public float acceleration = 1000f;

    [Export] public States states;

    /// <summary>
    /// 待处理伤害
    /// </summary>
    protected Damage _pendingDamage;

    public override void _Ready()
    {
        AddToGroup("enemies");
    }

#region 敌人伤害
    [Export] protected int _baseDamage = 1;

    public virtual int GetDamage()
    {
        return _baseDamage;
    }
#endregion

    


    public void move(float speed, float delta)
    {
        velocity.X = speed * (int)Direction;
        if (!IsOnFloor())
        {
            velocity.Y += gravity * delta;
        }
        else
        {
            velocity.Y = 0;
        }
        Velocity = velocity;
        MoveAndSlide();
    }

    public void Die()
    {
        QueueFree();
    }


}
