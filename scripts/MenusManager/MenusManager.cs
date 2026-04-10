using Godot;
using System;

public enum MenuFloor
{
    MainMenu,
    SecondFloorMenu,
    ThirdFloorMenu,

}



public partial class MenusManager : Node
{
    public static MenusManager Instance => _instance;
    private static MenusManager _instance;

    public int currentMenu { get; set; } = (int)MenuFloor.MainMenu;

    [Signal] public delegate void BackToLastFloorEventHandler();

    public override void _Ready()
    {
        _instance = this;
    }


    public override void _Input(InputEvent @event)
    {
        //当按下按钮'Esc'时，打开菜单
        if (@event.IsActionPressed("Esc") && Game.Instance.canClickButton)
        {
            if (Menus.Instance != null && Menus.Instance._canOpenMenu)
            {
                if (!Menus.Instance.Visible && Menus.Instance._currentState == MenuState.Closed && currentMenu == (int)MenuFloor.MainMenu)
                {
                    Menus.Instance.Visible = true;
                    GetTree().Paused = Menus.Instance.Visible;
                    Menus.Instance._currentState = MenuState.MainMenu;
                }
                else if (Menus.Instance.Visible && currentMenu == (int)MenuFloor.MainMenu)
                {
                    // 关闭菜单或返回上一层
                    Menus.Instance.HandleEscapePress();
                }
                else if (!Menus.Instance.Visible && currentMenu == (int)MenuFloor.SecondFloorMenu)
                {
                    EmitSignal(SignalName.BackToLastFloor);
                }
            }
            GetViewport().SetInputAsHandled();
        }
	}




}
