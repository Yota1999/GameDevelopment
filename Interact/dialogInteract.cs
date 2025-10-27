using Godot;
using System;
using System.Windows.Markup;

[GlobalClass]
public partial class dialogInteract : Interactable, IHasDialogPositions
{
    [Export] public Marker2D LeftPosition;
    [Export] public Marker2D RightPosition;
    [Export] private AnimatedSprite2D _iconShow;
    [Export] private string _dialogueId;
    [Export] private string _dialogueJsonPath;

    [Export] private Timer _startDialogue;

    /// <summary>
    /// 对话管理状态
    /// </summary>

    public override void _Ready()
    {
        base._Ready();
        _iconShow.Play();
        _iconShow.Visible = false;

        IconShow += showIcon;
        IconHide += hideIcon;

        _startDialogue.Timeout += OnTimeOut;
    }

    public override void OnBodyEntered(Node2D body)
    {
        base.OnBodyEntered(body);
        if (body is Player player)
        {
            DialogUi.Instance._shouldChangePlayerPosition = true;
        }
    }

    public override void OnBodyExited(Node2D body)
    {
        base.OnBodyExited(body);
        if (body is Player player)
        {
            DialogUi.Instance._shouldChangePlayerPosition = false;
        }
    }



    public override void Interact()
    {
        base.Interact();

        if (DialogUi.Instance._isDialogInBranch)
        {
            return;
        }


        if (DialogUi.Instance._isStartDialog)
        {
            if (DialogUi.Instance._isTyping)
            {
                DialogUi.Instance.CompleteCurrentText();
                return;
            }

            DialogUi.Instance.ShowNextLine();
            return;
        }
        else
        {
            _startDialogue.Start();
        }

    }

    private void OnTimeOut()
    {
        var dialogueData = DialogUi.LoadDialogueFromJson(_dialogueJsonPath, _dialogueId);
        if (dialogueData != null)
        {
            DialogUi.Instance.StartDialog(dialogueData, _dialogueJsonPath);
        }
        return;
    }

    


    private void showIcon()
    {
        _iconShow.Visible = true;
    }

    private void hideIcon()
    {
        _iconShow.Visible = false;
    }

    #region 获取LeftPosition和RightPosition的位置
    public Vector2 GetLeftGlobalPosition()
    {
        return LeftPosition.GlobalPosition;
    }

    public Vector2 GetRightGlobalPosition()
    {
        return RightPosition.GlobalPosition;
    }
    #endregion

    
    
}
