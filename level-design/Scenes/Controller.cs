
using Godot;

public partial class Controller : CharacterBody3D
{
	[Export] public float speed = 3.0f;
	[Export] public float sprint = 5.0f;
	[Export] public float jump = 3.0f;
	[Export] public Node3D held;

	// FOOTSTEP SETTINGS
	[Export] public AudioStreamPlayer3D footstepAudio;
	[Export] public float walkStepInterval = 0.5f;
	[Export] public float sprintStepInterval = 0.3f;
	[Export] public float minStepPitch = 0.9f;
	[Export] public float maxStepPitch = 1.1f;
	
	[Export] public AudioStreamPlayer3D pickupAudio;

	private float footstepTimer = 0.0f;

	private AnimationPlayer animation;
	private Node3D player;
	private bool jumping = false;
	private Node3D pivot;

	public bool candle = false;
	private bool pickup = false;
	public bool IsDying = false;
	public Vector3 checkpointPos;
	public float checkpointRot;
	public bool hasCheck = false;

	public override void _Ready()
	{
		animation = GetNode<AnimationPlayer>(
            "Player/AnimationPlayer"
		);

		player = GetNode<Node3D>("Player");
		pivot = GetNode<Node3D>("Pivot");

		held.Hide();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (pickup || IsDying)
		{
			Velocity = Vector3.Zero;

			StopFootsteps();

			return;
		}

		if (!IsOnFloor())
		{
			Velocity += GetGravity() * (float)delta;
		}

		if (Input.IsActionPressed("jump") && IsOnFloor()){
			jumping = true;
			Velocity = new Vector3(Velocity.X, jump, Velocity.Z);
			
			animation.Play("Movement/Jump", 0.0f);
			animation.Seek(0.2f, true);
		}

		float hor = Input.GetAxis("left", "right");
		float ver = Input.GetAxis("up", "down");

		float current = speed;

		bool isSprinting =
			Input.IsActionPressed("sprint");

		if (isSprinting)
		{
			current = sprint;
		}

		Vector3 direction = new Vector3(hor, 0, ver);

		direction = direction.Rotated(
			Vector3.Up,
			pivot.Rotation.Y
		);

		Velocity = new Vector3(
			direction.X * current,
			Velocity.Y,
			direction.Z * current
		);

		if (hor != 0 || ver != 0)
		{
			player.Rotation = new Vector3(
				0,
				Mathf.Atan2(direction.X, direction.Z),
				0
			);
		}

		MoveAndSlide();

		if (jumping && IsOnFloor()){
			jumping = false;
			
			if (candle){
				animation.Stop();
				animation.Play("Movement/Walk_Arm_Out", 0.0f);
				animation.Advance(0);
			}
		}

		if (IsOnFloor() && !jumping)
		{
			if (hor != 0 || ver != 0)
			{
				if (candle){
					animation.Play("Movement/Walk_Arm_Out", 0.0f);
				}
				else
				{
					animation.Play(
						"Movement/Walk",
						0.1f
					);
				}
			}
			else
			{
				animation.Stop();
			}
		}

		// UPDATE FOOTSTEP AUDIO
		UpdateFootsteps(delta, isSprinting);
	}

	private void UpdateFootsteps(
		double delta,
		bool isSprinting)
	{
		if (footstepAudio == null)
		{
			return;
		}

		Vector3 realVelocity = GetRealVelocity();

		Vector2 horizontalVelocity = new Vector2(
			realVelocity.X,
			realVelocity.Z
		);

		bool isMoving =
			horizontalVelocity.Length() > 0.1f;

		if (!isMoving ||
			!IsOnFloor() ||
			jumping ||
			pickup ||
			IsDying)
		{
			StopFootsteps();
			return;
		}

		float interval = isSprinting
			? sprintStepInterval
			: walkStepInterval;

		footstepTimer -= (float)delta;

		if (footstepTimer <= 0.0f)
		{
			footstepAudio.PitchScale =
				(float)GD.RandRange(
					minStepPitch,
					maxStepPitch
				);

			footstepAudio.Play();

			footstepTimer = interval;
		}
	}

	public void StopFootsteps()
	{
		footstepTimer = 0.0f;

		if (footstepAudio != null &&
			footstepAudio.Playing)
		{
			footstepAudio.Stop();
		}
	}

	
	public async void CollectItem()
{
	// Prevent repeated collection.
	if (pickup || candle || IsDying)
	{
		return;
	}

	pickup = true;

	StopFootsteps();

	animation.Play("Movement/PickUp", 0.1f);

	await ToSignal(
		animation,
		AnimationPlayer.SignalName.AnimationFinished
	);

	held.Show();

	candle = true;
	
	animation.Play("Movement/Jump", 0.0f);
	animation.Advance(0);
	animation.Play("Movement/Walk_Arm_Out", 0.0f);
	animation.Advance(0);
	animation.Pause();

	// PLAY ITEM PICKUP SOUND
	pickupAudio?.Play();

	Tween turn = CreateTween();

	turn.TweenProperty(
		pivot,
		"rotation:y",
		pivot.Rotation.Y + Mathf.Pi,
		1.5f
	);

	await ToSignal(
		turn,
		Tween.SignalName.Finished
	);

	pickup = false;
}

	public void SetCheckpoint(Vector3 position){
		checkpointPos = position;
		checkpointRot = pivot.Rotation.Y;
		hasCheck = true;
	}
	
	public void Respawn(){
		GlobalPosition = checkpointPos;
		pivot.Rotation = new Vector3(pivot.Rotation.X, checkpointRot, pivot.Rotation.Z);
		
		Velocity = Vector3.Zero;
		jumping = false;
		pickup = false;
		IsDying = false;
		
		StopFootsteps();
		SetPhysicsProcess(true);
	}
}
	
