using Godot;
using System;
using System.Runtime.Serialization;


[GlobalClass]
public partial class touchInteractable : Area2D
{
    [Signal] public delegate void TouchInteractedEventHandler();

    [Signal] public delegate void IconShowEventHandler();

    [Signal] public delegate void IconHideEventHandler();


    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = 0;
        SetCollisionMaskValue(3, true);

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

    }

    public void OnBodyEntered(Node2D node2D)
    {
        if (node2D is Player player)
        {
            player.RegisterTouchInteract(this);
        }
    }

    public void OnBodyExited(Node2D node2D)
    {
        if (node2D is Player player)
        {
            player.UnregisterTouchInteract();
        }
    }

    public virtual void TouchInteract()
    {
        EmitSignal(SignalName.TouchInteracted);
    }


    

}
