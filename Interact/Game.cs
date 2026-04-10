using Godot;
using System;
using System.Threading.Tasks;
using Godot.Collections;

public partial class Game : Node
{

    public static Game Instance { get; private set; }
    [Export] private ColorRect Transfer;//场景过渡

    [Export] public States states;

    [Signal] public delegate void AfterLoadingFinishedEventHandler();

    [Export] private Timer timer;

    [Signal] public delegate void EnterTeleportStateEventHandler();

    [Export] private Timer AfterChangeSceneWait;

    public bool canClickButton = true;

    public override void _Ready()
    {
        if (Instance != null)
        {
            return;
        }
        else
        {
            Instance = this;
        }


        //开始时将透明度设置为0
        var color = Transfer.Color;
        color.A = 0f;
        Transfer.Color = color;

        this.AfterLoadingFinished += fadeOut;

    }


    public async Task ChangeScene(string path, string entryPoint)
    {
        GD.Print("进入场景切换");
        var tree = GetTree();


        canClickButton = false;
        #region 淡入效果
        Tween tween = CreateTween();
        tween.TweenProperty(Transfer, "color:a", 1.0f, 0.4);
        await ToSignal(tween, "finished");
        #endregion

        var currentCamera = GetViewport().GetCamera2D();
        if (currentCamera != null)
        {
            currentCamera.Enabled = false;
        }

        //用来存储旧场景的数据
        var oldName = tree.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        if (tree.CurrentScene is IDataSave dataSave1)
        {
            WorldStates[oldName] = dataSave1.ToDict();
        }

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);


        tree.ChangeSceneToFile(path);


        await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);


        var newName = tree.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        if (WorldStates.ContainsKey(newName))
        {
            if (tree.CurrentScene is IDataSave dataSave2)
            {
                dataSave2.FromDict(WorldStates[newName]);
            }
        }


        foreach (EntryPoint node in tree.GetNodesInGroup("EntryPoints"))
        {
            if (node.Name == entryPoint)
            {
                GD.Print("node: " + node.Name);
                Vector2 entryPosition = node.GlobalPosition;
                if (tree.CurrentScene is IPlayerUpdater playerUpdater)
                {
                    playerUpdater.UpdatePlayer(entryPosition);
                }
                break;
            }
        }

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);


        //将当前玩家转换为Teleport状态
        var player = GetTree().GetFirstNodeInGroup("Player") as Player;
        var stateMachine = player.GetNode<StateMachine>("StateMachine");

        if (stateMachine.currentState != (int)State.TELEPORT)
        {
            stateMachine.ForceTransitionTo((int)State.TELEPORT);
        }


        var newCamera = GetViewport().GetCamera2D();
        if (newCamera != null)
        {
            newCamera.Enabled = true;
            newCamera.ResetSmoothing();
            newCamera.ForceUpdateScroll();
        }
        else
        {
            GD.Print("camera为空");
        }

        // EmitSignal(SignalName.AfterLoadingFinished);


        await fadeOutAndEnablePlayer();


    }

    private async void fadeOut()
    {
        timer.Start();
        await ToSignal(timer, Timer.SignalName.Timeout);

        canClickButton = true;

        #region 淡出效果
        Tween tween = CreateTween();
        tween.TweenProperty(Transfer, "color:a", 0.0f, 0.4);
        await ToSignal(tween, "finished");
        #endregion

    }

    #region 暂停和启动游戏
    private void PauseGame()
    {
        GetTree().Paused = true;


        // // 可选：暂停所有音频
        // var audioPlayers = GetTree().GetNodesInGroup("Audio");
        // foreach (AudioStreamPlayer audioPlayer in audioPlayers)
        // {
        //     if (audioPlayer.Playing)
        //     {
        //         audioPlayer.StreamPaused = true;
        //     }
        // }

        GD.Print("游戏已暂停");
    }

    //恢复游戏
    private void ResumeGame()
    {
        GetTree().Paused = false;

        // // 恢复所有音频
        // var audioPlayers = GetTree().GetNodesInGroup("Audio");
        // foreach (AudioStreamPlayer audioPlayer in audioPlayers)
        // {
        //     if (audioPlayer.StreamPaused)
        //     {
        //         audioPlayer.StreamPaused = false;
        //     }
        // }

        GD.Print("游戏已恢复");
    }
    #endregion


    private async Task fadeOutAndEnablePlayer()
    {
        // 等待计时器
        timer.Start();
        await ToSignal(timer, Timer.SignalName.Timeout);

        canClickButton = true;

        #region 淡出效果
        Tween tween = CreateTween();
        tween.TweenProperty(Transfer, "color:a", 0.0f, 0.4);
        await ToSignal(tween, "finished");
        #endregion

        // 淡出完成后恢复玩家移动能力
        var player = GetTree().GetFirstNodeInGroup("Player") as Player;
        if (player != null)
        {
            var stateMachine = player.GetNode<StateMachine>("StateMachine");

            // GD.Print($"淡出完成，玩家当前状态: {stateMachine.currentState}, isCanJump: {player.isCanJump}");
            
            // 只有当玩家仍在 TELEPORT 状态时才转换到 IDLE
            if (stateMachine.currentState == (int)State.TELEPORT)
            {
                stateMachine.ForceTransitionTo((int)State.IDLE);
                player.isCanJump = true;
                // GD.Print($"状态转换完成，玩家新状态: {stateMachine.currentState}, isCanJump: {player.isCanJump}");
            }
        }
    }
    
}
