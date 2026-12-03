using Godot;

public partial class MenuButton : Button{
	private string origin;
	
	public override void _Ready(){
		origin = Text;
		MouseEntered += Hover;
		MouseExited += Leave;
	}
	
	private void Hover(){
		Text = "◆  " + origin;
	}
	
	private void Leave(){
		Text = origin;
	}
}
