
using Godot;

public partial class ShadowEnemy : Node3D
{
	[Export] public float speed = 4.0f;
	[Export] public float respawnDistance = 8.0f;
	[Export] public Controller player;
	[Export] public Camera3D camera;
	[Export] public ColorRect fade;
	
	// CHASE AUDIO SETTINGS
	[Export] public AudioStreamPlayer forestAmbience;
	[Export] public AudioStreamPlayer chaseMusic;

	[Export] public float musicFadeDuration = 2.0f;
	[Export] public float chaseVolume = -8.0f;
	
	[Export] public AudioStreamPlayer screechAudio;

	private Tween musicTween;

	// Chase message settings.
	[Export] public float runMessageDuration = 2.0f;
	[Export] public float runFadeIn = 0.2f;
	[Export] public float runFadeOut = 1.0f;

	private Node3D enemy;
	private AnimationPlayer animation;
	private MeshInstance3D shadow;
	private Area3D trigger;
	private Area3D hitbox;
	private Camera3D camera3D;

	private Label runMessage;
	private Tween runTween;
	private Label deathMessage;

	private bool started = false;
	private bool chasing = false;
	private bool dead = false;

	public override void _Ready()
	{
		enemy = GetNode<Node3D>("Enemy");

		animation = GetNode<AnimationPlayer>(
			"Enemy/AnimationPlayer"
		);

		shadow = GetNode<MeshInstance3D>("MeshInstance3D");
		trigger = GetNode<Area3D>("ChaseTrigger");
		hitbox = GetNode<Area3D>("HitBox");
		camera3D = GetNode<Camera3D>("Camera3D");

		// Get the chase message.
		runMessage = GetNode<Label>("ChaseUI/RunMessage");
		deathMessage = fade.GetNode<Label>("DeathMessage");

		runMessage.Text = "RUN.";

		// Initially invisible.
		runMessage.Modulate = new Color(1, 1, 1, 0);
		runMessage.Hide();

		enemy.Hide();
		shadow.Hide();

		trigger.BodyEntered += Start;
		hitbox.BodyEntered += Kill;
	}

	private async void Start(Node3D body)
	{
		if (body == player && player.candle && !started)
		{
			started = true;

			player.StopFootsteps();
			player.SetPhysicsProcess(false);

			camera3D.MakeCurrent();
			
			StartChaseMusic();

			Vector3 size = shadow.Scale;

			shadow.Scale = new Vector3(
				0.01f,
				size.Y,
				0.01f
			);

			shadow.Show();

			Tween grow = CreateTween();

			grow.SetTrans(Tween.TransitionType.Sine);
			grow.SetEase(Tween.EaseType.InOut);

			grow.TweenProperty(
				shadow,
				"scale",
				size,
				3.0f
			);

			await ToSignal(
				grow,
				Tween.SignalName.Finished
			);

			Vector3 original = enemy.Position;

			enemy.Position -= new Vector3(0, 4.0f, 0);

			enemy.Show();

			animation.Play("Emerge");

			Tween rise = CreateTween();

			rise.TweenProperty(
				enemy,
				"position",
				original,
				animation.GetAnimation("Emerge").Length
			);

			await ToSignal(
				animation,
				AnimationPlayer.SignalName.AnimationFinished
			);

			// Cutscene finishes.
			animation.Play("Chase");

			camera.MakeCurrent();

			player.SetPhysicsProcess(true);

			shadow.Hide();

			chasing = true;

			// Display the RUN message.
			ShowRunMessage();
		}
	}

	
private void ShowRunMessage()
{
	runTween?.Kill();

	runMessage.Modulate = new Color(1, 1, 1, 0);

	runMessage.Show();

	// Play the enemy screech.
	if (screechAudio != null)
	{
		screechAudio.Play();
	}

	runTween = CreateTween();

	// Quickly fade in.
	runTween.TweenProperty(
		runMessage,
		"modulate:a",
		1.0f,
		runFadeIn
	);

	// Keep the message visible.
	runTween.TweenInterval(runMessageDuration);

	// Slowly fade out.
	runTween.TweenProperty(
		runMessage,
		"modulate:a",
		0.0f,
		runFadeOut
	);

	// Hide the message completely.
	runTween.TweenCallback(
		Callable.From(() => runMessage.Hide())
	);
}


	public override void _PhysicsProcess(double delta)
	{
		if (chasing && !dead && !player.IsDying)
		{
			Vector3 direction =
				player.GlobalPosition - GlobalPosition;

			direction.Y = 0;

			direction = direction.Normalized();

			GlobalPosition +=
				direction * speed * (float)delta;

			enemy.GlobalRotation = new Vector3(
				0,
				Mathf.Atan2(direction.X, direction.Z),
				0
			);
		}
	}

	private async void Kill(Node3D body)
	{
		if (body == player && chasing && !dead && !player.IsDying)
		{
			dead = true;
			chasing = false;
			player.IsDying = true;
			
			player.StopFootsteps();
			player.SetPhysicsProcess(false);

			// Remove the RUN message if the player dies.
			runTween?.Kill();
			runMessage.Hide();
			deathMessage.Text = "You should have kept running.";
			Tween tween = CreateTween();

			tween.TweenProperty(
				fade,
				"modulate:a",
				1.0f,
				1.5f
			);

			await ToSignal(
				tween,
				Tween.SignalName.Finished
			);
			await ToSignal(
				GetTree().CreateTimer(3.0),
				SceneTreeTimer.SignalName.Timeout
			);
			
			if(player.hasCheck){
				GetTree().CallGroup("ForestShadows", "ResetShadows");
				player.Respawn();
				Vector3 behind = Vector3.Back.Rotated(Vector3.Up, player.checkpointRot);
				GlobalPosition = player.GlobalPosition + behind * respawnDistance;
				fade.Modulate = new Color(1, 1, 1, 0);
				deathMessage.Text = "";
				dead = false;
				chasing = true;
			}else{
				GetTree().ReloadCurrentScene();
			}
		}
	}
	
	private void StartChaseMusic()
{
	musicTween?.Kill();

	// Start the chase music at an inaudible volume.
	if (chaseMusic != null)
	{
		chaseMusic.VolumeDb = -80.0f;
		chaseMusic.Play();
	}

	// Fade both audio tracks simultaneously.
	musicTween = CreateTween();

	musicTween.SetParallel(true);

	musicTween.SetTrans(Tween.TransitionType.Sine);
	musicTween.SetEase(Tween.EaseType.InOut);

	// Fade out the forest ambience.
	if (forestAmbience != null)
	{
		musicTween.TweenProperty(
			forestAmbience,
			"volume_db",
			-80.0f,
			musicFadeDuration
		);
	}

	// Fade in the chase music.
	if (chaseMusic != null)
	{
		musicTween.TweenProperty(
			chaseMusic,
			"volume_db",
			chaseVolume,
			musicFadeDuration
		);
	}

	// Stop the forest ambience after the transition.
	musicTween.Chain().TweenCallback(
		Callable.From(() =>
		{
			forestAmbience?.Stop();
		})
	);
}
	
}
