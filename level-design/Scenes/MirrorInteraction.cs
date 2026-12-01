
using Godot;

public partial class MirrorInteraction : Area3D
{
	[Export] public Node3D mirror;

	[Export] public float position1 = 0.0f ;
	[Export] public float position2 =-30.0f;
	[Export] public float position3 = -90.0f;

	[Export] public float rotationDuration = 0.6f;

	private Label3D label;
	private Tween labelTween;
	private Tween rotationTween;

	private bool playerIsClose = false;
	private bool rotating = false;

	private int currentPosition = 0;
	private float initialRotation;
	private float[] positions;

	public override void _Ready()
	{
		label = GetNode<Label3D>("Label3D");
		label.Transparency = 1.0f;

		if (mirror == null)
		{
			mirror = GetParent<Node3D>();
		}

		initialRotation = mirror.RotationDegrees.Y;

		positions = new float[]
		{
			position1,
			position2,
			position3
		};

		Vector3 rotation = mirror.RotationDegrees;
		rotation.Y = initialRotation + positions[currentPosition];
		mirror.RotationDegrees = rotation;

		BodyEntered += Enter;
		BodyExited += Exit;
	}

	private void Enter(Node3D body)
	{
		if (body is Controller)
		{
			playerIsClose = true;

			labelTween?.Kill();
			labelTween = CreateTween();

			labelTween.TweenProperty(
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

			labelTween?.Kill();
			labelTween = CreateTween();

			labelTween.TweenProperty(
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
			GetViewport().SetInputAsHandled();

			if (!rotating)
			{
				RotateMirror();
			}
		}
	}

	private async void RotateMirror()
	{
		rotating = true;

		currentPosition =
			(currentPosition + 1) % positions.Length;

		float targetRotation =
			initialRotation + positions[currentPosition];

		rotationTween = CreateTween();

		rotationTween.SetTrans(Tween.TransitionType.Sine);
		rotationTween.SetEase(Tween.EaseType.InOut);

		rotationTween.TweenProperty(
			mirror,
			"rotation_degrees:y",
			targetRotation,
			rotationDuration
		);

		await ToSignal(
			rotationTween,
			Tween.SignalName.Finished
		);

		rotating = false;
	}
}
