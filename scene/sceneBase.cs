using Godot;
using Godot.Collections;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

public partial class sceneBase : Node2D, IPlayerUpdater, IDataSave
{
	[Export] private CharacterBody2D _player;


    public override void _Ready()
    {
        Menus.Instance._canOpenMenu = true;
    }



	public void UpdatePlayer(Vector2 position)
	{
		var player = GetTree().CurrentScene.GetNodeOrNull<CharacterBody2D>("Player");

		if (player != null)
		{
			player.GlobalPosition = position;
			GD.Print("玩家为空");
		}
		else
		{

			// 尝试通过节点组查找
			var players = GetTree().GetNodesInGroup("Player");
			if (players.Count > 0 && players[0] is CharacterBody2D playerInGroup)
			{
				playerInGroup.GlobalPosition = position;

				// GD.Print($"Player found in group, position updated to: {position}");
			}
		}
	}

	#region DataSave
	public Dictionary ToDict()
	{
		var enemiesAlive = new Godot.Collections.Array();

		foreach (Enemy enemy in GetTree().GetNodesInGroup("enemies"))
		{
			var path = GetPathTo(enemy);
			enemiesAlive.Add(path);
		}

		return new Dictionary
		{
			{"enemiesAlive", enemiesAlive}
		};
	}

	public void FromDict(Dictionary dict)
	{
		foreach (Enemy enemy in GetTree().GetNodesInGroup("enemies"))
		{
			var path = GetPathTo(enemy);

			if (dict.ContainsKey("enemiesAlive"))
			{
				var enemiesAliveVar = dict["enemiesAlive"];
				var enemiesAlive = enemiesAliveVar.AsGodotArray();

				if (!enemiesAlive.Contains(path))
				{
					enemy.QueueFree();
				}
			}
		}
	}
	#endregion
}
