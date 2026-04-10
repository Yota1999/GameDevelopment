using Godot;
using System;
using System.Reflection.PortableExecutable;

public partial class MachineMenu : Interactable
{


    [Export] private AnimatedSprite2D _iconShow;

    [Export] public Panel machineMenu;



    public override void _Ready()
    {
        base._Ready();
        _iconShow.Play();
        _iconShow.Visible = false;
        machineMenu.Visible = false;

        //信号连接
        IconShow += showIcon;
        IconHide += hideIcon;
        MenusManager.Instance.BackToLastFloor += OnBackToLastFloor;

        machineMenu.ProcessMode = ProcessModeEnum.WhenPaused;
        MenusManager.Instance.ProcessMode = ProcessModeEnum.Always;
    }

    public override void Interact()
    {
        base.Interact();

        machineMenu.Visible = true;

        MenusManager.Instance.currentMenu = (int)MenuFloor.SecondFloorMenu;

        PauseGame();

    }

    public void OnBackToLastFloor()
    {
        machineMenu.Visible = false;

        MenusManager.Instance.currentMenu = (int)MenuFloor.MainMenu;

        ResumeGame();
    }



    private void showIcon()
    {
        _iconShow.Visible = true;
    }

    private void hideIcon()
    {
        _iconShow.Visible = false;
    }


    #region 暂停和启动游戏

    private void PauseGame()
    {

        GetTree().Paused = true;
    }

    private void ResumeGame()
    {
        GetTree().Paused = false;
    }

    #endregion
    

    /// <summary>
    /// 退出场景树时断开所有信号连接
    /// </summary>
    public override void _ExitTree()
    {

        base._ExitTree();

        // 取消订阅所有事件
        MenusManager.Instance.BackToLastFloor -= OnBackToLastFloor;
        
        // 可选：取消其他事件订阅
        IconShow -= showIcon;
        IconHide -= hideIcon;
        
        
    }
}
