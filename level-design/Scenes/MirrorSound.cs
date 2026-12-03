
using Godot;
using System.Collections.Generic;

public partial class MirrorSound : AudioStreamPlayer3D
{
	// Stores the previous rotation of every mirror.
	private Dictionary<Node3D, Vector3> previousRotations =
		new Dictionary<Node3D, Vector3>();

	// Stores whether each mirror is currently rotating.
	private Dictionary<Node3D, bool> rotatingMirrors =
		new Dictionary<Node3D, bool>();

	private const float rotationThreshold = 0.001f;

	public override void _Ready()
	{
		// Wait until the scene has finished initializing.
		CallDeferred(nameof(FindAllMirrors));
	}

	private void FindAllMirrors()
	{
		ScanNodes(GetTree().CurrentScene);

		GD.Print(
			"Mirrors detected: " + previousRotations.Count
		);
	}

	private void ScanNodes(Node node)
	{
		if (node == null)
		{
			return;
		}

		// Find every mirror using MirrorInteraction.
		if (node is MirrorInteraction interaction)
		{
			Node3D mirror = interaction.mirror;

			if (mirror != null &&
				!previousRotations.ContainsKey(mirror))
			{
				previousRotations.Add(
					mirror,
					mirror.Rotation
				);

				rotatingMirrors.Add(
					mirror,
					false
				);
			}
		}

		// Search all children recursively.
		foreach (Node child in node.GetChildren())
		{
			ScanNodes(child);
		}
	}

	public override void _Process(double delta)
	{
		foreach (Node3D mirror in previousRotations.Keys)
		{
			if (!GodotObject.IsInstanceValid(mirror))
			{
				continue;
			}

			Vector3 currentRotation = mirror.Rotation;

			Vector3 previousRotation =
				previousRotations[mirror];

			float difference =
				currentRotation.DistanceTo(previousRotation);

			bool isMoving =
				difference > rotationThreshold;

			// Play only when a mirror starts rotating.
			if (isMoving && !rotatingMirrors[mirror])
			{
				PlayMirrorSound();
			}

			rotatingMirrors[mirror] = isMoving;

			previousRotations[mirror] = currentRotation;
		}
	}

	private void PlayMirrorSound()
	{
		if (Stream == null)
		{
			return;
		}

		// Prevent restarting the sound during rotation.
		if (Playing)
		{
			return;
		}

		PitchScale = (float)GD.RandRange(
			0.95,
			1.05
		);

		Play();
	}
}
