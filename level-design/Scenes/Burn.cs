
using Godot;

public partial class Burn : Area3D
{
	[Export] public float fadeDuration = 0.5f;
	[Export] public float messageDuration = 3.0f;

	private Label3D label;

	private Tween labelTween;
	private Tween messageTween;

	private Controller player;

	private bool playerIsClose = false;
	private bool burned = false;

	public override void _Ready()
	{
		label = GetNode<Label3D>("Label3D");

		label.Transparency = 1.0f;
		label.Text = "E to inspect";

		BodyEntered += Enter;
		BodyExited += Exit;
	}

	private void Enter(Node3D body)
	{
		if (burned)
		{
			return;
		}

		if (body is Controller controller)
		{
			player = controller;
			playerIsClose = true;

			UpdateLabel();

			FadeLabel(0.0f);
		}
	}

	private void Exit(Node3D body)
	{
		if (burned)
		{
			return;
		}

		if (body is Controller)
		{
			playerIsClose = false;
			player = null;

			messageTween?.Kill();

			FadeLabel(1.0f);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!playerIsClose || player == null || burned)
		{
			return;
		}

		if (@event.IsActionPressed("interact"))
		{
			GetViewport().SetInputAsHandled();

			if (player.candle)
			{
				BurnBush();
			}
			else
			{
				ShowLockedMessage();
			}
		}
	}

	private void UpdateLabel()
	{
		if (player == null)
		{
			return;
		}

		label.Text = player.candle
			? "E to burn"
			: "E to inspect";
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

	private void ShowLockedMessage()
	{
		messageTween?.Kill();

		label.Text =
			"A dark presence blocks your path...";

		FadeLabel(0.0f);

		messageTween = CreateTween();

		messageTween.TweenInterval(messageDuration);

		messageTween.TweenCallback(Callable.From(() =>
		{
			if (playerIsClose && !burned)
			{
				UpdateLabel();
			}
		}));
	}

	private async void BurnBush()
	{
		if (burned)
		{
			return;
		}

		burned = true;

		messageTween?.Kill();
		labelTween?.Kill();

		GD.Print("Bush burned!");

		Node3D bush = GetParent<Node3D>();

		// Hide the bush mesh immediately.
		bush.GetNode<MeshInstance3D>(
			"MeshInstance3D"
		).Hide();

		// Disable the physical obstruction.
		bush.GetNode<CollisionShape3D>(
			"StaticBody3D/CollisionShape3D"
		).SetDeferred("disabled", true);

		// Display the successful burn message.
		label.Text =
			"The dark presence withers away...";

		FadeLabel(0.0f);

		// Wait before fading the message out.
		await ToSignal(
			GetTree().CreateTimer(messageDuration),
			SceneTreeTimer.SignalName.Timeout
		);

		// Fade the message out.
		FadeLabel(1.0f);

		await ToSignal(
			labelTween,
			Tween.SignalName.Finished
		);

		// Remove the entire bush and remaining nodes.
		bush.QueueFree();
	}
}
