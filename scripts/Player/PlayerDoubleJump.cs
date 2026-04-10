using Godot;

public partial class Player
{
    [Export]
    public bool _ClearDoubleJump
    {
        get;
        set;
    }

    private bool _canDoubleJump = true;
    private bool _hasDoubleJumped = false;
    private float _remainingAirJump = 2f;
}
