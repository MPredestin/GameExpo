using Godot;

public partial class Tutorial1 : Area3D{
	private Label3D label;
	private Tween tween;

	public override void _Ready(){
		label = GetNode<Label3D>("Label3D");
		label.Transparency = 1.0f;

		BodyEntered += Enter;
		BodyExited += Exit;
	}

	private void Enter(Node3D body){
		if(body is Controller){
			tween?.Kill();
			tween = CreateTween();

			// Wait before displaying the tutorial
			tween.TweenInterval(1.0f);

			// Fade in
			tween.TweenProperty(label, "transparency", 0.0f, 0.5f);
		}
	}

	private void Exit(Node3D body){
		if(body is Controller){
			tween?.Kill();
			tween = CreateTween();

			// Fade out
			tween.TweenProperty(label, "transparency", 1.0f, 0.5f);
		}
	}
}
