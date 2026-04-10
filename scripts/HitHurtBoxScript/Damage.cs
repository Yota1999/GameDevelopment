using Godot;
using System;

public partial class Damage : RefCounted
{
    /// <summary>
    /// 伤害量
    /// </summary>
    public int amount;

    /// <summary>
    /// 伤害来源
    /// </summary>
    public Node2D source;

    /// <summary>
    /// 伤害
    /// </summary>
    /// <param name="amount">伤害值</param>
    /// <param name="source">伤害来源</param>
    public Damage(int amount, Node2D source)
    {
        this.amount = amount;
        this.source = source;
    }
}
