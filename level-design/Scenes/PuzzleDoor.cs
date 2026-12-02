
using Godot;

public partial class PuzzleDoor : Node3D
{
	[Export] public Node3D actualDoor;
	[Export] public MeshInstance3D shadowBlockage;
	[Export] public CollisionShape3D shadowCollision;

	[Export] public Area3D interactionArea;
	[Export] public Label3D label;

	[Export] public float openingAngle = 90.0f;
	[Export] public float openingDuration = 2.0f;
	[Export] public float fadeDuration = 0.5f;
	[Export] public float messageDuration = 3.0f;
	[Export] public Area3D levelTransition;
	[Export] public PackedScene nextLevel;
	[Export] public ColorRect transitionFade;
	[Export] public float transitionDuration = 1.5f;
	
	

	private bool transitioning = false;

	private bool unlocked = false;
	private bool opened = false;
	private bool playerIsClose = false;

	private Tween labelTween;
	private Tween messageTween;

	public override void _Ready()
	{
		label.Transparency = 1.0f;
		label.Text = "E to inspect";

		interactionArea.BodyEntered += Enter;
		interactionArea.BodyExited += Exit;

		levelTransition.BodyEntered += EnterNextLevel;
		transitionFade.Modulate = new Color(1, 1, 1, 0);
	}

	private void Enter(Node3D body)
	{
		if (body is Controller && !opened)
		{
			playerIsClose = true;

			UpdateLabel();
			FadeLabel(0.0f);
		}
	}
	
	private async void EnterNextLevel(Node3D body)
		{
			if (body is Controller && opened && !transitioning)
			{
				if (nextLevel == null || transitionFade == null)
				{
					GD.PrintErr("Missing transition references!");
					return;
				}

				transitioning = true;

				GD.Print("Entering Level 3!");

				// Fade the screen to black.
				Tween tween = CreateTween();

				tween.TweenProperty(
					transitionFade,
					"modulate:a",
					1.0f,
					transitionDuration
				);

				await ToSignal(
					tween,
					Tween.SignalName.Finished
				);

				// Load the next level.
				GetTree().CallDeferred(
					SceneTree.MethodName.ChangeSceneToPacked,
					nextLevel
				);
			}
		}

	private void Exit(Node3D body)
	{
		if (body is Controller)
		{
			playerIsClose = false;

			messageTween?.Kill();

			FadeLabel(1.0f);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!playerIsClose || opened)
		{
			return;
		}

		if (@event.IsActionPressed("interact"))
		{
			GetViewport().SetInputAsHandled();

			if (unlocked)
			{
				OpenDoor();
			}
			else
			{
				ShowLockedMessage();
			}
		}
	}

	private void FadeLabel(float transparency)
	{
		labelTween?.Kill();
		labelTween = CreateTween();

		labelTween.TweenProperty(
			label,
			"transparency",
			transparency,
			fadeDuration
		);
	}

	private void UpdateLabel()
	{
		label.Text = unlocked
			? "E to open"
			: "E to inspect";
	}

	private void ShowLockedMessage()
{
	messageTween?.Kill();

	label.Text =
		"It is locked, not by lock,\nbut by something more...";

	FadeLabel(0.0f);

	messageTween = CreateTween();

	messageTween.TweenInterval(messageDuration);

	messageTween.TweenCallback(Callable.From(() =>
	{
		if (playerIsClose && !opened)
		{
			UpdateLabel();
		}
	}));
}

	public void UnlockDoor()
	{
		if (unlocked)
		{
			return;
		}

		unlocked = true;

		GD.Print("Mirror puzzle completed!");

		// Remove the shadow blockage.
		shadowBlockage.Hide();

		// Disable the shadow collision.
		shadowCollision.SetDeferred(
			"disabled", true
		);

		messageTween?.Kill();

		// Update the interaction message.
		UpdateLabel();

		if (playerIsClose)
		{
			FadeLabel(0.0f);
		}
	}

	private void OpenDoor()
{
	if (!unlocked || opened)
	{
		return;
	}

	opened = true;

	messageTween?.Kill();

	// Hide the interaction message.
	FadeLabel(1.0f);

	GD.Print("Door opened!");

	// Store the original global orientation.
	Basis initialBasis = actualDoor.GlobalTransform.Basis;

	float angle = Mathf.DegToRad(openingAngle);

	Tween tween = CreateTween();

	tween.SetTrans(Tween.TransitionType.Sine);
	tween.SetEase(Tween.EaseType.InOut);

	// Rotate around the world's vertical Y axis.
	tween.TweenMethod(
		Callable.From<float>(progress =>
		{
			Transform3D transform = actualDoor.GlobalTransform;

			transform.Basis = initialBasis.Rotated(
				Vector3.Up,
				angle * progress
			);

			actualDoor.GlobalTransform = transform;
		}),
		0.0f,
		1.0f,
		openingDuration
	);
}
}
