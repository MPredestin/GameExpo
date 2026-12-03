using Godot;

public partial class PauseMenu : Control{
	public override void _Ready(){
		ProcessMode = ProcessModeEnum.Always;
		
		GetNode<Button>("Buttons/Restart").Pressed += Restart;
		GetNode<Button>("Buttons/Main Menu").Pressed += ReturnToMenu;
		GetNode<Button>("Buttons/Quit").Pressed += Quit;
		Hide();
	}
	
	public override void _Input(InputEvent @event){
		if(@event.IsActionPressed("ui_cancel")){
			GetTree().Paused = !GetTree().Paused;
			Visible = GetTree().Paused;
		}
	}
	
	private void Restart(){
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}
	
	private void ReturnToMenu(){
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
	}
	
	private void Quit(){
		GetTree().Quit();
	}
}
