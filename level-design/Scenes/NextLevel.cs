using Godot;

public partial class NextLevel : Area3D{
	public override void _Ready(){
		BodyEntered += OnBodyEntered;
	}
	
	private void OnBodyEntered(Node3D body){
		if(body is Controller){
			GetTree().CallDeferred("change_scene_to_file", "res://Scenes/Scene_2_Front_House.tscn");
		}
	}
}
