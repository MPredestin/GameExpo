using Godot;

public partial class Controller : CharacterBody3D{
	[Export] public float speed = 3.0f;
	[Export] public float sprint = 5.0f;
	[Export] public float jump = 3.0f;
	[Export] public float delay = 0.1f;
	[Export] public Node3D held;
	[Export] public AudioStreamPlayer3D footsteps;
	
	
	private AnimationPlayer animation;
	private Node3D player;
	private bool jumping = false;
	private float time = 0.0f;
	private Node3D pivot;
	public bool candle = false;
	private bool pickup = false;
	public bool IsDying = false;

	public override void _Ready(){
		animation = GetNode<AnimationPlayer>("Player/AnimationPlayer");
		player = GetNode<Node3D>("Player");
		pivot = GetNode<Node3D>("Pivot");
		held.Hide();
	}

	public override void _PhysicsProcess(double delta){
		if(pickup){
		Velocity = Vector3.Zero;
		footsteps.Stop();
		return;
	}
		if(!IsOnFloor()){
			Velocity += GetGravity() * (float)delta;
		}

		if(Input.IsActionJustPressed("jump") && IsOnFloor() && !jumping){
			jumping = true;
			time = delay;
			animation.Play("Movement/Jump", 0.1f);
		}
		
		if(time > 0){
			time -= (float)delta;
			
			if(time <= 0 && IsOnFloor()){
				Velocity = new Vector3(Velocity.X, jump, Velocity.Z);
			}
		}

		float hor = Input.GetAxis("left", "right");
		float ver = Input.GetAxis("up", "down");
		float current = speed;
		
		if(Input.IsActionPressed("sprint")){
			current = sprint;
		}
		
		Vector3 direction = new Vector3(hor, 0, ver);
		direction = direction.Rotated(Vector3.Up, pivot.Rotation.Y);
		Velocity = new Vector3(direction.X * current, Velocity.Y, direction.Z * current);
		
		if(hor != 0 || ver != 0){
			player.Rotation = new Vector3(0, Mathf.Atan2(direction.X, direction.Z), 0);
		}
		MoveAndSlide();
		
		// Stop footsteps when the player stops moving
Vector2 horizontalVelocity = new Vector2(
	Velocity.X,
	Velocity.Z
);

if (horizontalVelocity.Length() < 0.1f ||
	!IsOnFloor() ||
	jumping ||
	IsDying)
{
	footsteps.Stop();
}
		
		if(jumping && IsOnFloor() && !animation.IsPlaying()){
			jumping = false;
		}
		
		if(IsOnFloor() && !jumping){
			if(hor != 0 || ver != 0){
				if(candle){
					animation.Play("Movement/Walk_Arm_Out", 1.0f);
				}else{
					animation.Play("Movement/Walk", 0.1f);
				}
			}else{
				animation.Stop();
			}
		}
	}
	
	public async void CollectItem(){
		pickup = true;
		animation.Play("Movement/PickUp", 0.1f);
		await ToSignal(animation, AnimationPlayer.SignalName.AnimationFinished);
		held.Show();
		candle = true;
		Tween turn = CreateTween();
		turn.TweenProperty(pivot, "rotation:y", pivot.Rotation.Y + Mathf.Pi, 1.5f);
		await ToSignal(turn, Tween.SignalName.Finished);
		pickup = false;
	}
	

public void Footstep()
{
	// Only play when actually walking on the ground
	if (!IsOnFloor() || jumping || IsDying)
		return;

	Vector2 horizontalVelocity = new Vector2(
		Velocity.X,
		Velocity.Z
	);

	if (horizontalVelocity.Length() < 0.1f)
		return;

	// Avoid restarting a sound that is already playing
	if (!footsteps.Playing)
	{
		footsteps.Play();
	}
}

	
	
}
