using Godot;
using System;

public partial class Player1
{
    [Export] public CharacterType CharacterType { get; set; }

    [Export] public CharacterData CharacterData { get; set; }

    private HealthComponent healthComponent;
}
