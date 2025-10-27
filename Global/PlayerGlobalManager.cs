using Godot;
using System;

public partial class PlayerGlobalManager : Node
{
    public static PlayerGlobalManager Instance { get; private set; }

    [Signal] public delegate void ChangePlayerPositionEventHandler();

    public bool _isChangePlayerPosition = false;

    public override void _EnterTree()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            QueueFree(); // 防止重复实例
        }
    }

    public override void _Ready()
    {
        ChangePlayerPosition += OnChangePlayerPosition;
    }



    public void OnChangePlayerPosition()
	{
		GD.Print("进入玩家位置修改方法");
        _isChangePlayerPosition = true;
    }







}
