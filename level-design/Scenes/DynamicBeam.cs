using Godot;
using System.Collections.Generic;

public partial class DynamicBeam : Node3D
{
	[Export] public MeshInstance3D lightBeam;
	[Export] public RayCast3D rayCast;
	[Export] public StaticBody3D mirrorBody;

	[Export] public float maxDistance = 50.0f;
	[Export] public bool negativeZ = true;
	[Export] public bool debugBeam = false;

	[Export] public bool isSource = false;

	private Vector3 originalScale;
	private float meshLength;

	public override void _Ready()
	{
		originalScale = lightBeam.Scale;
		meshLength = lightBeam.GetAabb().Size.Z;

		if (mirrorBody != null)
		{
			rayCast.AddException(mirrorBody);
		}

		float direction = negativeZ ? -1.0f : 1.0f;

		rayCast.TargetPosition =
			new Vector3(0, 0, maxDistance * direction);

		AddToGroup("mirror_beams");

		if (!isSource)
		{
			lightBeam.Hide();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		// Only the starting mirror controls the chain.
		if (!isSource)
		{
			return;
		}

		HashSet<DynamicBeam> activeBeams =
			new HashSet<DynamicBeam>();

		if (lightBeam.Visible)
		{
			TraceBeam(activeBeams);
		}

		// Turn off mirrors no longer receiving light.
		foreach (Node node in
			GetTree().GetNodesInGroup("mirror_beams"))
		{
			if (node is DynamicBeam beam && !beam.isSource)
			{
				beam.lightBeam.Visible =
					activeBeams.Contains(beam);
			}
		}
	}

	private void TraceBeam(HashSet<DynamicBeam> activeBeams)
	{
		// Prevent infinite reflection loops.
		if (!activeBeams.Add(this))
		{
			return;
		}

		lightBeam.Show();

		rayCast.ForceRaycastUpdate();

		float distance = maxDistance;

		if (rayCast.IsColliding())
		{
			Vector3 hitPoint =
				ToLocal(rayCast.GetCollisionPoint());

			distance = hitPoint.Length();
		}

		float direction = negativeZ ? -1.0f : 1.0f;

		// Update the beam's length.
		lightBeam.Scale = new Vector3(
			originalScale.X,
			originalScale.Y,
			distance / meshLength
		);

		// Keep the beam attached to the mirror.
		lightBeam.Position = new Vector3(
			0,
			0,
			distance / 2.0f * direction
		);

		if (!rayCast.IsColliding())
		{
			return;
		}

		Node collider = rayCast.GetCollider() as Node;

		if (collider == null)
		{
			return;
		}

		if (debugBeam)
		{
			GD.Print("Beam hit: ", collider.GetPath());
		}

		// NEW: Check if the beam reached the door.
		// Check if the beam reached the door.
		if (collider.IsInGroup("puzzle_target"))
		{
			Node current = collider;

			while (current != null)
			{
				if (current is PuzzleDoor door)
				{
					door.UnlockDoor();
					break;
				}

				current = current.GetParent();
			}

			return;
		}

		// Only mirrors can redirect light.
		if (!collider.IsInGroup("mirrors"))
		{
			return;
		}

		Node mirror = collider.GetParent();

		DynamicBeam nextBeam =
			mirror.GetNodeOrNull<DynamicBeam>("BeamOrigin");

		if (nextBeam != null)
		{
			nextBeam.TraceBeam(activeBeams);
		}
	}
}
