using Godot;
using System;
using System.Threading.Tasks;

[GlobalClass]
public partial class StateMachine : Node
{
	public static int KEEPCURRENT = -1;
	private int _currentState = -1;
	public int currentState
	{
		get => _currentState;
		set
		{
			if (Owner is Player player)
			{
				player.transition_state((State)currentState, (State)value);
			}
			_currentState = value;

			
		}
	}



	public override async void _Ready()
	{
		await ToSignal(Owner, Node.SignalName.Ready);
		currentState = 0;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Owner is Player player)
		{
			while (true)
			{
				var next = player.get_next_state((State)currentState);
				if (next == KEEPCURRENT)
				{
					break;
				}
				currentState = (int)next;
			}
			player.tick_physics((State)currentState, delta);
		} 
	}

	public void ForceTransitionTo(int newState)
	{
		if (Owner is Player player)
		{
			player.transition_state((State)currentState, (State)newState);
			_currentState = newState;
		}
		else if (Owner is Boar boar)
        {
            boar.transition_state((BoarState)currentState, (BoarState)newState);
            _currentState = newState;
        }
    }

}
