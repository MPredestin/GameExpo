using Godot;

public partial class PuzzleDoor : Node3D
{
	[Export] public Node3D actualDoor;
	[Export] public MeshInstance3D shadowBlockage;
	[Export] public CollisionShape3D shadowCollision;

	[Export] public float openingAngle = 90.0f;
	[Export] public float openingDuration = 2.0f;

	private bool opened = false;

	public void OpenDoor()
	{
		if (opened)
		{
			return;
		}

		opened = true;

		GD.Print("Mirror puzzle completed!");

		// Remove the shadow blockage.
		shadowBlockage.Hide();

		// Remove its physical collision.
		shadowCollision.SetDeferred(
			"disabled", true
		);

		// Calculate the door's open position.
		float targetRotation =
			actualDoor.RotationDegrees.Y + openingAngle;

		Tween tween = CreateTween();

		tween.SetTrans(Tween.TransitionType.Sine);
		tween.SetEase(Tween.EaseType.InOut);

		tween.TweenProperty(
			actualDoor,
			"rotation_degrees:y",
			targetRotation,
			openingDuration
		);
	}
}
