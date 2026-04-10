using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

public partial class EventManager : Node
{
	private static EventManager _instance;
	public static EventManager Instance => _instance;



	//Npc信号相关
	[Signal] public delegate void NpcEnteredEventHandler(Npc npc);
	[Signal] public delegate void NpcExitedEventHandler(Npc npc);

	[Signal] public delegate void TreasureBoxEnteredEventHandler(TreasureBox treasureBox);
	[Signal] public delegate void TreasureBoxExitedEventHandler(TreasureBox treasureBox);

	

	public override void _Ready()
	{
		if (_instance != null)
		{
			QueueFree(); // 避免重复创建
			return;
		}
		_instance = this;
	}

	

	
}
