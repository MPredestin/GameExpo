using Godot;

public partial class Turn: Area3D{
	[Export] public float angle = -90.0f;
	
	public override void _Ready(){
		BodyEntered += Enter;
	}
	
	private void Enter(Node3D body){
		if(body is Controller player && !player.candle){
			Node3D pivot = body.GetNode<Node3D>("Pivot");
			Tween tween = CreateTween();
			tween.TweenProperty(pivot, "rotation_degrees:y", angle, 1.0f);
		}
	}
}
