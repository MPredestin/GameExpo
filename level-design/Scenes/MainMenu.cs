using Godot;

public partial class MainMenu : Control{
	public override void _Ready(){
		GetNode<Button>("Buttons/Play").Pressed += Play;
		GetNode<Button>("Buttons/Controls").Pressed += Controls;
		GetNode<Button>("Buttons/Credits").Pressed += Credits;
		GetNode<Button>("Buttons/Quit").Pressed += Quit;
		GetNode<Button>("ControlsPanel/Back").Pressed += Back;
		GetNode<Button>("CreditsPanel/Back").Pressed += Back;
	}
	
	private void Play(){
		GetTree().ChangeSceneToFile("res://Scenes/Scene_1_Chase_Sequence.tscn");
	}
	
	private void Controls(){
		GetNode<Control>("Buttons").Hide();
		GetNode<Control>("Footer").Hide();
		GetNode<Control>("ControlsPanel").Show();
	}
	
	private void Credits(){
		GetNode<Control>("Buttons").Hide();
		GetNode<Control>("Footer").Hide();
		GetNode<Control>("CreditsPanel").Show();
	}
	
	private void Back(){
		GetNode<Control>("ControlsPanel").Hide();
		GetNode<Control>("CreditsPanel").Hide();
		GetNode<Control>("Buttons").Show();
		GetNode<Control>("Footer").Show();
	}
	
	private void Quit(){
		GetTree().Quit();
	}
}
