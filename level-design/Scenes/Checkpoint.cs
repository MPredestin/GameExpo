using Godot;
using System;

public partial class Checkpoint : Area3D{
	private bool activated = false;
	
	public override void _Ready(){
		BodyEntered += Activate;
	}
	
	private void Activate(Node3D body){
		if(body is Controller player && !activated && !player.IsDying){
			activated = true;
			player.SetCheckpoint(GetNode<Marker3D>("Spawn").GlobalPosition);
		}
	}
}
