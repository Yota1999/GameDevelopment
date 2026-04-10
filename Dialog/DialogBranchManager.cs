using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;

public enum InteractionMode
{
    NORMAL,
    BRANCH_SELECTION
}



public partial class DialogUi
{
    public List<DialogueBranch> _currentBranches;

    private string _currentJsonPath;

    /// <summary>
    /// 当前对话状态
    /// </summary>
    public InteractionMode CurrentInteractionMode { get; private set; } = InteractionMode.NORMAL;

    public int _currentSelectedBranchIndex = 0;


    /// <summary>
    /// 设置当前选中的分支
    /// </summary>
    /// <param name="index">索引</param>
    public void SetSelectedBranchIndex(int index)
    {
        if (_currentBranches == null || index < 0 || index >= _currentBranches.Count)
        {
            GD.PrintErr("分支为空 或 索引超出范围！！");
            return;
        }

        _currentSelectedBranchIndex = index;
        UpdateBranchesSelectionUI();
    }


    /// <summary>
    /// 更新选择分支的主题
    /// </summary>
    private void UpdateBranchesSelectionUI()
    {
        _branchButton1.RemoveThemeColorOverride("font_color");
        _branchButton2.RemoveThemeColorOverride("font_color");
        _branchButton3.RemoveThemeColorOverride("font_color");

        var selectedButton = GetBranchesButton(_currentSelectedBranchIndex);
        selectedButton.AddThemeColorOverride("font_color", new Color(1, 1, 0));
    }

    /// <summary>
    /// 确认当前选择的分支
    /// </summary>
    public void ConfirmCurrentBranchSelection()
    {
        OnBranchSelected(_currentSelectedBranchIndex);
    }

    
}
