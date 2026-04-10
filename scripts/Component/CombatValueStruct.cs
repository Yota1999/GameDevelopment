using Godot;
using System;

/// <summary>
/// 初始默认的GSA属性
/// </summary>
/// 这是初始的值，即初始化玩家时，基础属性值 = 当前属性值
public struct CombatValue
{
    public float BaseValue;
    public float CurrentValue;

    public CombatValue(float baseValue)
    {
        BaseValue = baseValue;
        CurrentValue = baseValue;
    }
}

