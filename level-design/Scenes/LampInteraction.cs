
using Godot;

public partial class LampInteraction : Area3D
{
	[Export] public SpotLight3D light1;
	[Export] public SpotLight3D light2;
	[Export] public bool startsOn = false;
	[Export] public MeshInstance3D lightBeam;

	private Label3D label;
	private Tween tween;

	private bool playerIsClose = false;
	private bool lightIsOn;

	public override void _Ready()
	{
		label = GetNode<Label3D>("Label3D");
		label.Transparency = 1.0f;

		lightIsOn = startsOn;

		UpdateLights();

		BodyEntered += Enter;
		BodyExited += Exit;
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
			lightIsOn = !lightIsOn;

			UpdateLights();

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
}
}
