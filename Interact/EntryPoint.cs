using Godot;
using System;

[GlobalClass]
public partial class EntryPoint : Marker2D
{

    public override void _Ready()
    {
        CallDeferred(nameof(AddToEntryPointsGroup));
    }


    private void AddToEntryPointsGroup()
    {
        AddToGroup("EntryPoints");
    }
}
