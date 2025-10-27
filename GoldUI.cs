using Godot;
using System;

public partial class GoldUI : CanvasLayer
{
	
	[Export]public Player GoldSystem { get; set; }

	[Export] private Label _getGoldAmountLabel;


	public override void _Ready()
	{
		GoldSystem.GoldChanged += OnGoldChanged;
		UpdateGoldDisplay(GoldSystem.CurrentGold);
	}

	private void OnGoldChanged(int newAmount, int change)
	{
		UpdateGoldDisplay(newAmount);
		
		// 可以在这里添加金币变化动画效果
		if (change > 0)
		{
			// 获得金币的动画
		}
		else if (change < 0)
		{
			// 消耗金币的动画
		}
	}
	
	private void UpdateGoldDisplay(int newAmount)
	{
		_getGoldAmountLabel.Text = newAmount.ToString();
	}
}
