using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq; 

public partial class TeamSystem : Node
{
    private static TeamSystem instance;
    public static TeamSystem Instance => instance;

    /// <summary>
    /// 当前队伍(最多4个角色)
    /// </summary>
    public Godot.Collections.Dictionary<TeamSlot, CharacterType> CurrentTeam { get; private set; }
    = new Godot.Collections.Dictionary<TeamSlot, CharacterType>();

    /// <summary>
    /// 所有可用的角色
    /// </summary>
    public List<CharacterType> AvailableCharacters { get; set; } = new List<CharacterType>();

    /// <summary>
    /// 当前控制的角色
    /// </summary>
    public CharacterType CurrentControlledCharacter { get; private set; }

    /// <summary>
    /// 队伍变化的信号
    /// </summary>
    [Signal] public delegate void TeamChangedEventHandler();
    
    /// <summary>
    /// 切换角色的信号
    /// </summary>
    /// <param name="newCharacter"></param>
    [Signal] public delegate void CharacterSwitchedEventHandler(CharacterType newCharacter);


    public override void _Ready()
    {
        if (instance == null)
        {
            instance = this;
        }

        InitializeDefaultTeam();
    }

    /// <summary>
    /// 初始化队伍
    /// </summary>
    private void InitializeDefaultTeam()
    {
        //初始化可用的角色
        AvailableCharacters.Add(CharacterType.Tyrant);
        AvailableCharacters.Add(CharacterType.Leader);

        //设置默认的队伍
        CurrentTeam[TeamSlot.Slot1] = CharacterType.Tyrant;
        CurrentTeam[TeamSlot.Slot2] = CharacterType.Leader;

        CurrentControlledCharacter = CharacterType.Tyrant;
    }


    /// <summary>
    /// 切换当前控制的角色
    /// </summary>
    /// <param name="characterType"></param>
    /// <returns></returns>
    public bool SwitchCharacter(CharacterType characterType)
    {
        if (!CurrentTeam.Values.Contains(characterType))
        {
            GD.PrintErr($"角色 {characterType} 不在当前队伍中");
            return false;
        }

        CurrentControlledCharacter = characterType;
        //发送信号（通过CharacterManager接受信号），通知CharacterManager需要切换角色
        EmitSignal(SignalName.CharacterSwitched, (int)characterType);
        GD.Print($"切换到角色: {characterType}");
        return true;
    }

    /// <summary>
    /// 切换到下一个角色
    /// </summary>
    public void SwitchToNextCharacter()
    {
        //将CurrentTeam字典中的值(CharacterType)重新转换为一个新的List列表
        var teamList = CurrentTeam.Values.ToList();
        if (teamList.Count == 0) return;

        int currentIndex = teamList.IndexOf(CurrentControlledCharacter);
        int nextIndex = (currentIndex + 1) % teamList.Count;

        SwitchCharacter(teamList[nextIndex]);
    }

    /// <summary>
    /// 更新队伍配置
    /// </summary>
    /// <param name="newTeam"></param>
    public void UpdateTeam(Godot.Collections.Dictionary<TeamSlot, CharacterType> newTeam)
    {
        CurrentTeam = new Godot.Collections.Dictionary<TeamSlot, CharacterType>(newTeam);
        EmitSignal(SignalName.TeamChanged);
    }

    /// <summary>
    /// 获取当前队伍的角色列表
    /// </summary>
    /// <returns></returns>
    public List<CharacterType> GetCurrentTeamList()
    {
        return CurrentTeam.Values.ToList();
    }

    /// <summary>
    /// 检查角色是否在队伍中
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public bool IsCharacterInTeam(CharacterType character)
    {
        return CurrentTeam.Values.Contains(character);
    }
    

    
}
