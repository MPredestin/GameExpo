
using Godot;

public partial class DynamicBeam : Node3D
{
	[Export] public MeshInstance3D lightBeam;
	[Export] public RayCast3D rayCast;
	[Export] public StaticBody3D mirrorBody;

	[Export] public float maxDistance = 50.0f;
	[Export] public bool negativeZ = true;
	[Export] public bool debugBeam = false;

	private Vector3 originalScale;
	private float meshLength;

	public override void _Ready()
	{
		originalScale = lightBeam.Scale;

		// Get the actual length of the mesh.
		meshLength = lightBeam.GetAabb().Size.Z;

		if (mirrorBody != null)
		{
			rayCast.AddException(mirrorBody);
		}

		float direction = negativeZ ? -1.0f : 1.0f;

		rayCast.TargetPosition =
			new Vector3(0, 0, maxDistance * direction);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!lightBeam.Visible)
		{
			return;
		}

		UpdateBeam();
	}

	private void UpdateBeam()
	{
		rayCast.ForceRaycastUpdate();

		float distance = maxDistance;

		if (rayCast.IsColliding())
		{
			Vector3 hitPoint =
				ToLocal(rayCast.GetCollisionPoint());

			distance = hitPoint.Length();

			if (debugBeam)
			{
				GD.Print(
					"Beam hit: ",
					rayCast.GetCollider(),
					" | Distance: ",
					distance
				);
			}
		}

		float direction = negativeZ ? -1.0f : 1.0f;

		// Adjust the beam to its actual required length.
		lightBeam.Scale = new Vector3(
			originalScale.X,
			originalScale.Y,
			distance / meshLength
		);

		// Keep the beam attached to BeamOrigin.
		lightBeam.Position = new Vector3(
			0,
			0,
			distance / 2.0f * direction
		);
	}
}
