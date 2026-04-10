using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;

public partial class DialogUi : CanvasLayer
{
	//单例模式
	public static DialogUi Instance { get; private set; }

	//引用对话UI

	[Export] private Label _speakerName_Left; //说话者名字(左)
	[Export] private Label _speakerName_Right;//说话者名字(右)
	[Export] private TextureRect _speakerPortrait_Left; //说话者头像(左)
	[Export] private TextureRect _speakerPortrait_right; //说话者名字(右)
	[Export] private Label _dialogContent; //对话内容
	[Export] private AnimatedSprite2D _icon; //“对话继续”箭头标识

	//当前对话数据
	private List<DialogueLine> _currentLines;
	private int _currentLineIndex;
	private List<DialogueParticipant> _currentParticipants;

	/// <summary>
	/// ?开始对话
	/// </summary>
	public bool _isStartDialog { get; private set; }

	//打字机效果
	/// <summary>
	/// 打字速度
	/// </summary>
	private float _typingSpeed = 0.05f;
	/// <summary>
	/// 是否正在打字
	/// </summary>
	public bool _isTyping = false;
	private string _currentFullText = "";
	private Timer _typingTimer;


	/// <summary>
	/// 是否存在分支
	/// </summary>
	public bool _isDialogInBranch;

	/// <summary>
	/// 分支选项
	/// </summary>

	[Export] private Panel BranchOption;

	[Export] private Button _branchButton1;
	[Export] private Button _branchButton2;
	[Export] private Button _branchButton3;

	[Signal] public delegate void DialogFinishEventHandler();

	public bool _shouldChangePlayerPosition = false;

	[Signal] public delegate void EndDialogAndCanMoveEventHandler();

	public override void _Ready()
	{
		Instance = this;
		Instance.Hide();
		_isStartDialog = false;

		_typingTimer = new Timer();
		AddChild(_typingTimer);
		_typingTimer.Timeout += OnTypingTimerTimeOut;

		//开始先将分支选项场景关闭
		if (BranchOption == null) { GD.Print("BranchOption为空"); }
		BranchOption.Visible = false;

		if (_branchButton1 != null) { _branchButton1.Pressed += () => OnBranchSelected(0); }
		if (_branchButton2 != null) { _branchButton2.Pressed += () => OnBranchSelected(1); }
		if (_branchButton3 != null) { _branchButton3.Pressed += () => OnBranchSelected(2); }

	}




	/// <summary>
	/// 开始对话
	/// </summary>
	/// <param name="dialogueData"></param>
	public void StartDialog(DialogueData dialogueData, string jsonPath)
	{
		_currentJsonPath = jsonPath;
		_currentLines = dialogueData.Lines;
		_currentParticipants = dialogueData.Participants;
		_currentLineIndex = 0;
		_isStartDialog = true;
		_icon.Play("jump");
		Visible = true;
		ShowNextLine();
	}
	
	/// <summary>
	/// 兼容jsonPath无参
	/// </summary>
	/// <param name="dialogueData"></param>
	public void StartDialog(DialogueData dialogueData)
	{
		StartDialog(dialogueData, "");
	}


	//展示下一句
	public void ShowNextLine()
	{
		_icon.Hide();

		if (_currentLines == null || _currentLineIndex >= _currentLines.Count)
		{
			EndDialog();
			return;
		}

		var currentLine = _currentLines[_currentLineIndex];

		if (currentLine.Branches != null && currentLine.Branches.Count > 0)
		{
			ShowBranchOptions(currentLine.Branches);
			return;
		}


		_currentLineIndex++;

		if (currentLine.SpeakerIndex < _currentParticipants.Count)//该判断条件是防止说话者的索引越界
		{
			var speaker = _currentParticipants[currentLine.SpeakerIndex];

			if (currentLine.ShowAvatar)
			{
				if (speaker.Type == 0)
				{
					_speakerName_Right.Hide();
					_speakerName_Left.Text = speaker.Name;
					_speakerName_Left.Show();
					_speakerPortrait_right.Hide();
					_speakerPortrait_Left.Texture = GD.Load<Texture2D>(speaker.TexturePath);
					_speakerPortrait_Left.Show();
				}
				else if (speaker.Type >= 1)
				{
					_speakerName_Left.Hide();
					_speakerName_Right.Text = speaker.Name;
					_speakerName_Right.Show();
					_speakerPortrait_Left.Hide();
					_speakerPortrait_right.Texture = GD.Load<Texture2D>(speaker.TexturePath);
					_speakerPortrait_right.Show();
				}
			}
			else
			{
				_speakerName_Left.Hide();
				_speakerName_Right.Hide();
				_speakerPortrait_Left.Hide();
				_speakerPortrait_right.Hide();
			}


		}

		StartTypingEffect(currentLine.Text);

	}

	private void StartTypingEffect(string fullText)
	{
		_currentFullText = fullText;
		_isTyping = true;
		_dialogContent.Text = "";
		_typingTimer.Start(_typingSpeed);
	}

	private void OnTypingTimerTimeOut()
	{
		if (_dialogContent.Text.Length < _currentFullText.Length)
		{
			_dialogContent.Text += _currentFullText[_dialogContent.Text.Length];
			_typingTimer.Start(_typingSpeed);
		}
		else
		{
			_isTyping = false;
			_typingTimer.Stop();
			_icon.Show();
		}
	}

	public void CompleteCurrentText()
	{
		if (_isTyping)
		{
			_dialogContent.Text = _currentFullText;
			_isTyping = false;
			_typingTimer.Stop();
			_icon.Show();
		}
	}

	private void EndDialog()
	{
		GD.Print("EndDialog结束对话");
		CurrentInteractionMode = InteractionMode.NORMAL;
		_isStartDialog = false;
		_isTyping = false;
		_icon.Hide();
		Visible = false;

		EmitSignal(SignalName.DialogFinish);
		EmitSignal(SignalName.EndDialogAndCanMove);
		
	}

	//从json接受对话数据
	public static DialogueData LoadDialogueFromJson(string jsonPath, string dialogueId)
	{
		if (!FileAccess.FileExists(jsonPath))
		{
			GD.PrintErr($"JSON文件不存在: {jsonPath}");
			return null;
		}
		var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);
		var json = file.GetAsText();
		var jsonData = JsonSerializer.Deserialize<DialogueJsonData>(json);

		if (jsonData == null)
		{
			// GD.PrintErr("JSON反序列化失败，返回null");
			return null;
		}
		if (jsonData.Dialogues == null)
		{
			// GD.PrintErr("JSON数据中没有Dialogues字段或字段为null");
			return null;
		}


		foreach (var dialogue in jsonData.Dialogues)
		{
			if (dialogue.Id == dialogueId)
			{
				return dialogue;
			}
		}


		GD.PrintErr($"未找到ID为{dialogueId}的对话");
		return null;
	}


#region Branches
    public void ShowBranchOptions(List<DialogueBranch> branches)
    {
        _isDialogInBranch = true;
        _currentBranches = branches;
		CurrentInteractionMode = InteractionMode.BRANCH_SELECTION;

        _branchButton1.Visible = false;
        _branchButton2.Visible = false;
        _branchButton3.Visible = false;

        for (int i = 0; i < Math.Min(branches.Count, 3); i++)
        {
            var button = GetBranchesButton(i);
            button.Text = branches[i].Text;
            button.Visible = true;
        }

        BranchOption.Visible = true;
    }


    /// <summary>
    /// 获取分支按钮
    /// </summary>
    /// <param name="index">按钮索引</param>
    /// <returns></returns>
    private Button GetBranchesButton(int index)
    {
        return index switch
        {
            0 => _branchButton1,
            1 => _branchButton2,
            2 => _branchButton3,
            _ => null
        };
    }

    private void OnBranchSelected(int branchIndex)
    {
        if (_currentBranches == null || branchIndex >= _currentBranches.Count)
        {
            GD.Print("分支为空");
            return;
        }

        var selectedBranch = _currentBranches[branchIndex];
        BranchOption.Visible = false;

		_isDialogInBranch = false;
        _currentBranches = null;
		CurrentInteractionMode = InteractionMode.NORMAL;

        string jsonPath = string.IsNullOrEmpty(selectedBranch.JsonPath) ? _currentJsonPath : selectedBranch.JsonPath;

        var dialogueData = LoadDialogueFromJson(jsonPath, selectedBranch.NextDialogueId);
        if (dialogueData != null)
        {
            StartDialog(dialogueData);
        }
        else
        {
            _currentLineIndex++;
            ShowNextLine();
        }
    }
	#endregion
}


#region json数据结构 
public class DialogueJsonData{
	public List<DialogueData> Dialogues{get; set;}
}

public class DialogueData
{
	public string Id{get; set;}
	public List<DialogueParticipant> Participants{get; set;}
	public List<DialogueLine> Lines{get; set;}
}

/// <summary>
/// json参数0.1.0
/// </summary>
public class DialogueParticipant
{
	public string Name { get; set; }
	public string TexturePath { get; set; }
	/// <summary>
	/// 0头像和姓名在左，1头像和姓名在右
	/// </summary>
	public int Type { get; set; }
}

/// <summary>
/// json参数0.0.1
/// </summary>
public class DialogueLine
{
	public int SpeakerIndex { get; set; } //对应participants的索引

	public string Text { get; set; }

	public bool ShowAvatar { get; set; }

	public List<DialogueBranch> Branches { get; set; }
}


public class DialogueBranch
{
	public string Text { get; set; }

	public string NextDialogueId { get; set; }
	
	public string JsonPath{ get; set; }
}
#endregion





