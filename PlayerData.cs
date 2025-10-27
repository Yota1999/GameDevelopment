using Godot;
using System;

public partial class PlayerData : Resource
{

    [Export]public int Gold { get; set; } = 0; // 初始金币为0

    // 可以添加其他玩家数据
    [Export]
    public Godot.Collections.Dictionary<string, int> Inventory { get; set; } = new();

    // 保存方法
    public void Save()
    {
        ResourceSaver.Save(this, "user://player_data.tres");
    }

    // 静态加载方法
    public static PlayerData Load()
    {
        if (ResourceLoader.Exists("user://player_data.tres"))
        {
            return ResourceLoader.Load<PlayerData>("user://player_data.tres");
        }
        return new PlayerData(); // 如果不存在则创建新数据
    }

    #region PlayerDataReset(!!!!TestOnly)
    public void ResetData()
    {
        GD.PrintRich("[color=red]已将金币数量重置为: [/color][color=yellow]0[/color]");
        Gold = 0;
        Inventory.Clear();
        Save(); // 立即保存
    }
    #endregion

    public void AddGold(int amount)
    {
        Gold = Math.Max(0, Gold + amount); // 确保金币不会变成负数
        Save(); // 自动保存
    }
}
