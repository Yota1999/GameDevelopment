using Godot;
using System;


public partial class Player
{
    public void HandleBranchesSelectionInput(InputEvent @event)
    {
        if (@event.IsActionPressed("jump"))
        {
            SelectPreviousBranchOption();
            return;
        }

        if (@event.IsActionPressed("down"))
        {
            SelectNextBranchOption();
            return;
        }

        if (@event.IsActionPressed("Z"))
        {
            ConfirmBranchSelection();
            return;
        }
    }



    // 选择下一个分支选项
    private void SelectNextBranchOption()
    {
        if (DialogUi.Instance == null || DialogUi.Instance._currentBranches == null) return;

        int currentIndex = DialogUi.Instance._currentSelectedBranchIndex;
        int nextIndex = (currentIndex + 1) % DialogUi.Instance._currentBranches.Count;
        DialogUi.Instance.SetSelectedBranchIndex(nextIndex);
    }

    // 选择上一个分支选项
    private void SelectPreviousBranchOption()
    {
        if (DialogUi.Instance == null || DialogUi.Instance._currentBranches == null) return;

        int currentIndex = DialogUi.Instance._currentSelectedBranchIndex;
        int previousIndex = (currentIndex - 1 + DialogUi.Instance._currentBranches.Count) % DialogUi.Instance._currentBranches.Count;
        DialogUi.Instance.SetSelectedBranchIndex(previousIndex);
    }

    // 确认分支选择
    private void ConfirmBranchSelection()
    {
        if (DialogUi.Instance == null || DialogUi.Instance._currentBranches == null) return;

        DialogUi.Instance.ConfirmCurrentBranchSelection();
    }
}
