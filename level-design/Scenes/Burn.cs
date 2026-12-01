using Godot;

public partial class Burn : Area3D{
	public override void _Ready(){
		BodyEntered += OnBodyEntered;
	}
	
	private void OnBodyEntered(Node3D body){
		if(body is Controller player && player.candle){
			GetParent().QueueFree();
		}
	}
}
