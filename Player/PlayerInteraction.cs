
using System.Linq;
using System.Linq.Expressions;
using Godot;
using Godot.Collections;

public partial class Player
{
    public Array<Interactable> InteractableWith = new Array<Interactable>();

    public touchInteractable touchInteractableWith;


    #region 按键交互
    public void RegisterInteractable(Interactable value)
    {
        var stateMachine = GetNode<StateMachine>("StateMachine");
        if (stateMachine.currentState == (int)State.DIE)
        {
            return;
        }
        if (InteractableWith.Contains(value))
        {
            return;
        }
        InteractableWith.Add(value);
        
    }



    public void UnregisterInteractable(Interactable value)
    {
        InteractableWith.Remove(value);
    }
    #endregion


    #region 碰撞交互
    public void RegisterTouchInteract(touchInteractable value)
    {
        touchInteractableWith = value;

        
        touchInteractableWith.TouchInteract();

    }
    public void UnregisterTouchInteract()
    {
        touchInteractableWith = null;
    }
    #endregion

}
