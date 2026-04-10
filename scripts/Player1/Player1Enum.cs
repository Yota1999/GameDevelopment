using Godot;
using System;

/// <summary>
/// 队伍中的成员枚举
/// </summary>
public enum Member
{
    tyrant,//暴君
    leader,//英勇执旗手
}

/// <summary>
/// 角色类型
/// </summary>
public enum CharacterType
{
    Tyrant,
    Leader,
}

/// <summary>
/// 队伍槽位
/// </summary>
public enum TeamSlot
{
    Slot1,
    Slot2,
    Slot3,
    Slot4,
}

/// <summary>
/// 暴君角色枚举
/// </summary>
public enum Tyrant : int
{
    IDLE,//空闲
    RUNNING,//奔跑状态
    JUMP,//跳跃
    FALL,//下落
    LANDING,//着陆
    ATTACK1,//攻击第1段
    ATTACK2,//攻击第2段
    ATTACK3,//攻击第3段
    ATTACK4,//攻击第4段
    SHOOT,//冲刺
    HURT,//受伤
    DIE,//死亡
    TELEPORT//传送
}

/// <summary>
/// 英勇执旗手角色枚举
/// </summary>
public enum Leader : int
{
    IDLE,//空闲
    RUNNING,//奔跑状态
    JUMP,//跳跃
    FALL,//下落
    LANDING,//着陆
    ATTACK1,//攻击状态1
    ATTACK2,//攻击状态2
    SHOOT,//冲刺
    HURT,//受伤
    DIE,//死亡
    TELEPORT//传送
}


/// <summary>
/// 属性类型枚举
/// </summary>
public enum StatType
{
    Health,
    MaxHealth,
    Attack,
    Defense,
    Magic,
    MagicResist,
    MoveSpeed,
    JumpVelocity,
}




public enum PlayerDirection : int
{
    LEFT = -1,
    RIGHT = 1
}