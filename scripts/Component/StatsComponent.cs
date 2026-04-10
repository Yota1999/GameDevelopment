using Godot;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;

public partial class StatsComponent : Node
{
    /// <summary>
    /// 状态改变时的信号
    /// </summary>
    /// <param name="statType"></param>
    /// <param name="newValue"></param>
    /// <param name="oldValue"></param>
    [Signal] public delegate void StatsChangedEventHandler(StatType statType, float newValue, float oldValue);



    /// <summary>
    /// 存储所有属性的字典
    /// </summary>
    /// 这里的Dictionary是System.Collections.Generic中的，并非Godot中的
    private Dictionary<StatType, CombatValue> states = new Dictionary<StatType, CombatValue>();


    /// <summary>
    /// 初始化所有活跃的修正器
    /// </summary>
    private List<StatModifier> stateModifiers = new List<StatModifier>();



    public override void _Ready()
    {
        InitializeDefaultStats();
    }

    /// <summary>
    /// 初始化所有的状态
    /// </summary>
    private void InitializeDefaultStats()
    {
        foreach (StatType statType in Enum.GetValues(typeof(StatType)))
        {
            states[statType] = new CombatValue(0f);
        }
    }




}
