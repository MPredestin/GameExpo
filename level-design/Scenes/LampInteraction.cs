using Godot;

public partial class LampInteraction : Area3D
{
	[Export] public SpotLight3D light1;
	[Export] public SpotLight3D light2;
	[Export] public bool startsOn = false;
	[Export] public MeshInstance3D lightBeam;

	// AUDIO SETTINGS
	[Export] public AudioStreamPlayer3D flickerAudio;
	[Export] public AudioStreamPlayer3D switchAudio;

	// Flickering hint light.
	[Export] public OmniLight3D hintLight;

	[Export] public float minimumEnergy = 0.0f;
	[Export] public float maximumEnergy = 2.5f;

	[Export] public float minimumInterval = 0.08f;
	[Export] public float maximumInterval = 0.35f;

	[Export] public float darknessChance = 0.20f;
	[Export] public float minimumDarkness = 0.3f;
	[Export] public float maximumDarkness = 0.8f;

	private Label3D label;
	private Tween tween;
	private Tween flickerTween;

	private RandomNumberGenerator random =
		new RandomNumberGenerator();

	private bool playerIsClose = false;
	private bool lightIsOn;

	private float flickerTimer = 0.0f;

	public override void _Ready()
	{
		label = GetNode<Label3D>("Label3D");
		label.Transparency = 1.0f;

		random.Randomize();

		lightIsOn = startsOn;

		UpdateLights();

		BodyEntered += Enter;
		BodyExited += Exit;
	}

	public override void _Process(double delta)
	{
		// Only flicker when the lamp is off.
		if (lightIsOn || hintLight == null)
		{
			return;
		}

		flickerTimer -= (float)delta;

		if (flickerTimer <= 0.0f)
		{
			Flicker();
		}
	}

	private void Flicker()
	{
		flickerTween?.Kill();

		float targetEnergy;

		// Occasionally go completely dark.
		if (random.Randf() < darknessChance)
		{
			targetEnergy = 0.0f;

			flickerTimer = random.RandfRange(
				minimumDarkness,
				maximumDarkness
			);
		}
		else
		{
			// Random brightness.
			targetEnergy = random.RandfRange(
				minimumEnergy,
				maximumEnergy
			);

			// Random time until the next flicker.
			flickerTimer = random.RandfRange(
				minimumInterval,
				maximumInterval
			);
		}

		flickerTween = CreateTween();

		flickerTween.TweenProperty(
			hintLight,
			"light_energy",
			targetEnergy,
			flickerTimer * 0.35f
		);
	}

	private void Enter(Node3D body)
	{
		if (body is Controller)
		{
			playerIsClose = true;

			tween?.Kill();
			tween = CreateTween();

			tween.TweenProperty(
				label,
				"transparency",
				0.0f,
				0.5f
			);
		}
	}

	private void Exit(Node3D body)
	{
		if (body is Controller)
		{
			playerIsClose = false;

			tween?.Kill();
			tween = CreateTween();

			tween.TweenProperty(
				label,
				"transparency",
				1.0f,
				0.5f
			);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (playerIsClose &&
			@event.IsActionPressed("interact"))
		{
			// Toggle the lamp.
			lightIsOn = !lightIsOn;

			// Update lights and flickering audio.
			UpdateLights();

			// NEW: Play the switch sound.
			PlaySwitchSound();

			GetViewport().SetInputAsHandled();
		}
	}

	private void UpdateLights()
	{
		if (light1 != null)
		{
			light1.Visible = lightIsOn;
		}

		if (light2 != null)
		{
			light2.Visible = lightIsOn;
		}

		if (lightBeam != null)
		{
			lightBeam.Visible = lightIsOn;
		}

		if (lightIsOn)
		{
			StopFlickering();
		}
		else
		{
			StartFlickering();
		}

		// Update the electrical buzzing sound.
		UpdateFlickerAudio();
	}

	private void StartFlickering()
	{
		if (hintLight == null)
		{
			return;
		}

		flickerTween?.Kill();

		hintLight.Show();
		hintLight.LightEnergy = 0.0f;

		flickerTimer = 0.0f;
	}

	private void StopFlickering()
	{
		flickerTween?.Kill();

		if (hintLight != null)
		{
			hintLight.LightEnergy = 0.0f;
			hintLight.Hide();
		}
	}

	private void UpdateFlickerAudio()
	{
		if (flickerAudio == null)
		{
			return;
		}

		if (!lightIsOn)
		{
			if (!flickerAudio.Playing)
			{
				flickerAudio.Play();
			}
		}
		else
		{
			flickerAudio.Stop();
		}
	}

	// NEW: Play the electrical switch sound.
	private void PlaySwitchSound()
	{
		if (switchAudio == null)
		{
			return;
		}

		// Slight pitch variation for a natural sound.
		switchAudio.PitchScale = random.RandfRange(
			0.95f,
			1.05f
		);

		switchAudio.Play();
	}
}
