using Godot;

public partial class ShadowEnemy: Node3D{
	[Export] public float speed = 4.0f;
	[Export] public Controller player;
	[Export] public Camera3D camera;
	[Export] public ColorRect fade;
	
	private Node3D enemy;
	private AnimationPlayer animation;
	private MeshInstance3D shadow;
	private Area3D trigger;
	private Area3D hitbox;
	private Camera3D camera3D;
	private bool started = false;
	private bool chasing = false;
	private bool dead = false;
	
	public override void _Ready(){
		enemy = GetNode<Node3D>("Enemy");
		animation = GetNode<AnimationPlayer>("Enemy/AnimationPlayer");
		shadow = GetNode<MeshInstance3D>("MeshInstance3D");
		trigger = GetNode<Area3D>("ChaseTrigger");
		hitbox = GetNode<Area3D>("HitBox");
		camera3D = GetNode<Camera3D>("Camera3D");
		
		enemy.Hide();
		shadow.Hide();
		trigger.BodyEntered += Start;
		hitbox.BodyEntered += Kill;
	}
	
	private async void Start(Node3D body){
		if(body == player && player.candle && !started){
			started = true;
			player.SetPhysicsProcess(false);
			camera3D.MakeCurrent();
			
			Vector3 size = shadow.Scale;
			shadow.Scale = new Vector3(0.01f, size.Y, 0.01f);
			shadow.Show();
			Tween grow = CreateTween();
			grow.TweenProperty(shadow, "scale", size, 3.0f);
			grow.SetTrans(Tween.TransitionType.Sine);
			grow.SetEase(Tween.EaseType.InOut);
			
			await ToSignal(grow, Tween.SignalName.Finished);
			Vector3 original = enemy.Position;
			enemy.Position -= new Vector3(0, 4.0f, 0);
			enemy.Show();
			animation.Play("Emerge");
			Tween rise = CreateTween();
			rise.TweenProperty(enemy, "position", original, animation.GetAnimation("Emerge").Length);
			await ToSignal(animation, AnimationPlayer.SignalName.AnimationFinished);
			
			animation.Play("Chase");
			camera.MakeCurrent();
			player.SetPhysicsProcess(true);
			shadow.Hide();
			chasing = true;
		}
	}
	
	public override void _PhysicsProcess(double delta){
		if(chasing && !dead){
			Vector3 direction = player.GlobalPosition - GlobalPosition;
			direction.Y = 0;
			direction = direction.Normalized();
			
			GlobalPosition += direction * speed * (float)delta;
			enemy.GlobalRotation = new Vector3(0, Mathf.Atan2(direction.X, direction.Z), 0);
		}
	}
	
	private async void Kill(Node3D body){
		if(body == player && chasing && !dead){
			dead = true;
			chasing = false;
			player.SetPhysicsProcess(false);
			
			Tween tween = CreateTween();
			tween.TweenProperty(fade, "modulate:a", 1.0f, 1.5f);
			await ToSignal(tween, Tween.SignalName.Finished);
			GetTree().ReloadCurrentScene();
		}
	}
}
