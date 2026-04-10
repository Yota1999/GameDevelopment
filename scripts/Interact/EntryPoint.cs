using Godot;
using System;

[GlobalClass]
public partial class EntryPoint : Marker2D
{

    public override void _Ready()
    {
        // 延迟到当前帧结束后执行，了确保节点完全初始化后再添加到组中
        CallDeferred(nameof(AddToEntryPointsGroup));
    }


    private void AddToEntryPointsGroup()
    {
        AddToGroup("EntryPoints");
    }
}
