using Godot;

namespace HiganbanaEchoes.scripts.Exploration;

public partial class PauseMenu : CanvasLayer
{
    public override void _Ready()
    {
        GetNode<Button>("MenuCenter/PausePanel/MenuItems/ResumeButton").Pressed += Resume;
        GetNode<Button>("MenuCenter/PausePanel/MenuItems/ExitButton").Pressed += Exit;
    }

    public override void _UnhandledKeyInput(InputEvent inputEvent)
    {
        if (!inputEvent.IsActionPressed("pause")) return;
        
        if (GetTree().Paused) Resume();
        else Pause();
        
        GetViewport().SetInputAsHandled();
    }

    private void Pause()
    {
        GetTree().Paused = true;
        Visible = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void Resume()
    {
        GetTree().Paused = false;
        Visible = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    private void Exit()
    {
        GetTree().Quit();
    }
}