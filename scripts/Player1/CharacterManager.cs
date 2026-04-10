using Godot;
using System;
using System.Collections.Generic;

public partial class CharacterManager : Node
{
    /// <summary>
    /// 用来创建所有角色的实例
    /// </summary>
    private Godot.Collections.Dictionary<CharacterType, Player1> characterInstances
    = new Godot.Collections.Dictionary<CharacterType, Player1>();

    /// <summary>
    /// 当前活跃的角色
    /// </summary>
    private Player1 currentActiveCharacter;

    [Export] private Node2D characterContainer;

    public override void _Ready()
    {
        //连接TeamSystem的信号
        TeamSystem.Instance.CharacterSwitched += OnCharacterSwitched;

        //初始化TeamSystem中的角色
        InitializeCharacters();
    }

    /// <summary>
    /// 初始化TeamSystem中所有的角色类型
    /// </summary>
    private void InitializeCharacters()
    {
        foreach (var characterType in TeamSystem.Instance.GetCurrentTeamList())
        {
            //创建所有角色的实例
            CreateCharacterInstance(characterType);
        }

        SwitchToCharacter(TeamSystem.Instance.CurrentControlledCharacter);
    }
    
    /// <summary>
    /// 创建所有角色的实例
    /// </summary>
    /// <param name="characterType"></param>
    private void CreateCharacterInstance(CharacterType characterType)
    {
        if (characterInstances.ContainsKey(characterType)) return;
        
        var characterData = CharacterData.DefaultData[characterType];
        var character = new Player1();

        character.CharacterType = characterType;
        character.CharacterData = characterData;

        characterInstances[characterType] = character;
        characterContainer.AddChild(character);
    
        // 初始时隐藏所有角色
        character.Visible = false;
        character.SetProcess(false);
        character.SetPhysicsProcess(false);
    }

    /// <summary>
    /// 信号方法
    /// </summary>
    /// <param name="characterType"></param>
    private void OnCharacterSwitched(CharacterType characterType)
    {
        SwitchToCharacter(characterType);
    }

    /// <summary>
    /// 切换到下一个角色
    /// </summary>
    /// <param name="characterType"></param>
    private void SwitchToCharacter(CharacterType characterType)
    {
        if (currentActiveCharacter != null)
        {
            currentActiveCharacter.Visible = false;
            currentActiveCharacter.SetProcess(false);
            currentActiveCharacter.SetPhysicsProcess(false);
        }

        if (characterInstances.TryGetValue(characterType, out var newCharacter))
        {
            newCharacter.Visible = true;
            newCharacter.SetProcess(true);
            newCharacter.SetPhysicsProcess(true);
            newCharacter.GlobalPosition = currentActiveCharacter?.GlobalPosition ?? Vector2.Zero;
            currentActiveCharacter = newCharacter;
        }
    }
    
    public Player1 GetCurrentActiveCharacter()
    {
        return currentActiveCharacter;
    }



    






}
