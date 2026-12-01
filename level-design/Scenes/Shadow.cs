using Godot;

public partial class Shadow : Area3D{
	[Export] public ColorRect fade;

	private bool trigger = false;

	public override void _Ready(){
		foreach(Node child in GetChildren()){
			if(child is MeshInstance3D || child is CsgPolygon3D){
				Node3D mesh = (Node3D)child;
				mesh.Position -= new Vector3(0, 1.5f, 0);
			}
		}
		fade.Modulate = new Color(1, 1, 1, 0);
		BodyEntered += OnBodyEntered;
	}

	private async void OnBodyEntered(Node3D body){
		if(body is Controller && !trigger){
			trigger = true;

			foreach(Node child in GetChildren()){
				if(child is MeshInstance3D || child is CsgPolygon3D){
					Node3D mesh = (Node3D)child;
					Tween rise = CreateTween();
					rise.TweenProperty(mesh, "position:y", mesh.Position.Y + 1.5f, 2.0f);
				}
			}

			await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
			body.SetPhysicsProcess(false);
			Tween tween = CreateTween();
			tween.TweenProperty(fade, "modulate:a", 1.0f, 1.5f);
			await ToSignal(tween, Tween.SignalName.Finished);
			GetTree().ReloadCurrentScene();
		}
	}
}
