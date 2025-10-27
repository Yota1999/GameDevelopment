using Godot;
using System;

[GlobalClass]
public partial class BoarMachine : Node
{

    public static int KEEPCURRENT = -1;

    private int _currentState = -1;
    public int CurrentState
    {
        get => _currentState;
        set
        {
            if (Owner is Boar boar)
            {
                boar.transition_state((BoarState)_currentState, (BoarState)value);
                _currentState = value;
            }
            if (Owner is Killing2 killing2)
            {
                killing2.transition_state((Killing02State)_currentState, (Killing02State)value);
                _currentState = value;
            }
            
        }
    }

    public override async void _Ready()
    {
        await ToSignal(Owner, Node.SignalName.Ready);
        CurrentState = 0; // 初始状态设为 IDLE
        
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Owner is Boar boar)
        {
            // 处理状态转换
            while (true)
            {
                var nextState = boar.get_next_state((BoarState)_currentState);
                if (nextState == KEEPCURRENT)//_currentState == (int)nextState
                {
                    break;
                }
                CurrentState = (int)nextState;
            }

            // 更新物理逻辑
            boar.tick_physics((BoarState)_currentState, (float)delta);
        }

        if (Owner is Killing2 killing2)
        {
            // 处理状态转换
            while (true)
            {
                var nextState = killing2.get_next_state((Killing02State)_currentState);
                if (nextState == KEEPCURRENT)//_currentState == (int)nextState
                {
                    break;
                }
                CurrentState = (int)nextState;
            }

            // 更新物理逻辑
            killing2.tick_physics((Killing02State)_currentState, (float)delta);
        }
    }

    public void ForceTransitionTo(BoarState newState)
    {
        if (Owner is Boar boar)
        {
            boar.transition_state((BoarState)_currentState, newState);
            _currentState = (int)newState;
        }
        
    }
}