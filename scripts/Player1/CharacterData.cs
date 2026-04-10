using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class CharacterData : Resource
{
    [Export] public CharacterType Type { get; set; }//角色类型
    [Export] public string CharacterName { get; set; }//角色名字
    [Export] public string Description { get; set; }//角色描述

    [ExportGroup("基础属性")]
    [Export] public float BaseHealth { get; set; }//基础生命值（可通过升级，道具可提升）
    [Export] public float BaseAttack { get; set; }//基础攻击力（可通过升级，道具可提升）
    [Export] public float BaseDefense { get; set; }//基础防御力（可通过升级，道具可提升）
    [Export] public float BaseMagic{ get; set; }//基础魔法强度（可通过升级，道具可提升）
    [Export] public float BaseMagicResist { get; set; }//基础魔法抗性（可通过升级，道具可提升）
    [Export] public float BaseSpeed { get; set; }//基础速度（可通过道具可提升）
    [Export] public float BaseJumpVelocity { get; set; }//基础跳跃速度(可通过道具提升)


    [ExportGroup("成长属性")]
    [Export] public float HealthGrowth { get; set; }//成长生命值
    [Export] public float AttackGrowth { get; set; }//成长攻击力
    [Export] public float DefenseGrowth { get; set; }//成长防御力
    [Export] public float MagicGrowth { get; set; }//成长魔法强度
    [Export] public float MagicResistGrowth { get; set; }//成长魔法抗性


    [ExportGroup("技能配置")]
    [Export] public string[] SkillIds { get; set; }
    [Export] public string UltimateSkillId { get; set; }


    [ExportGroup("动画配置")]
    [Export] public string SpriteFramesPath { get; set; }
    [Export] public string AnimationPlayerPath { get; set; }


    
    public static Godot.Collections.Dictionary<CharacterType, CharacterData> DefaultData =
    new Godot.Collections.Dictionary<CharacterType, CharacterData>()
    {
        {
            CharacterType.Tyrant, new CharacterData
            {
                Type = CharacterType.Tyrant,
                CharacterName = "暴君",
                Description = "擅长使用便携式枪械，因在学校表现出均衡的能力数值而成为极为强力的进攻型武器",
                BaseHealth = 100f,
                BaseAttack = 20f,
                BaseDefense = 12f,
                BaseMagic = 5f,
                BaseMagicResist = 8f,
                BaseSpeed = 200f,
                BaseJumpVelocity = 400f,
                HealthGrowth = 25f,
                AttackGrowth = 5f,
                DefenseGrowth = 5f,
                MagicGrowth = 3f,
                MagicResistGrowth = 2f,
            }
        },
        {
            CharacterType.Leader, new CharacterData
            {
                Type = CharacterType.Leader,
                CharacterName = "英勇执旗手",
                Description = "来路不明的生物，既不是布布也不是人类。除了具备人和步步的外表外，意外的具有领袖风范，还是说......假聪明？",
                BaseHealth = 80f,
                BaseAttack = 10f,
                BaseDefense = 10f,
                BaseMagic = 12f,
                BaseMagicResist = 8f,
                BaseSpeed = 200f,
                BaseJumpVelocity = 400f,
                HealthGrowth = 20f,
                AttackGrowth = 3f,
                DefenseGrowth = 4f,
                MagicGrowth = 5f,
                MagicResistGrowth = 4f,
            }
        }
    };
    
}
