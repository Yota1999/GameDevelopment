using Godot;
using System;

[GlobalClass]
public partial class Item : Resource
{
    [Export] public string name;
    [Export(PropertyHint.MultilineText)] public string des;
    [Export] public Texture2D texture;
    [Export] public bool isCountAble;
}
