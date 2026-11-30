using Godot;

public partial class Shadow : Area3D{
	[Export] public ColorRect fade;
	
	private MeshInstance3D shadow;
	private bool trigger = false;
	
	public override void _Ready(){
		shadow = GetNode<MeshInstance3D>("MeshInstance3D");
		shadow.Position -= new Vector3(0, 1.5f, 0);
		fade.Modulate = new Color(1, 1, 1, 0);
		BodyEntered += OnBodyEntered;
	}
	
	private async void OnBodyEntered(Node3D body){
		if(body is Controller && !trigger){
			trigger = true;
			Tween rise = CreateTween();
			rise.TweenProperty(shadow, "position:y", shadow.Position.Y + 1.5f, 2.0f);
			
			await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
			Tween tween = CreateTween();
			tween.TweenProperty(fade, "modulate:a", 1.0f, 1.5f);
			await ToSignal(tween, Tween.SignalName.Finished);
			GetTree().ReloadCurrentScene();
		}
	}
}
