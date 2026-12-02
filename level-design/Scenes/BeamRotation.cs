using Godot;

public partial class BeamRotation : MeshInstance3D
{
	[Export] public float rotationSpeed = 25.0f;

	public override void _Process(double delta)
	{
		if (IsVisibleInTree())
		{
			RotateObjectLocal(
				Vector3.Back,
				Mathf.DegToRad(rotationSpeed) * (float)delta
			);
		}
	}
}
