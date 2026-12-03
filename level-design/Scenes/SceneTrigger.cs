using Godot;

public partial class SceneTrigger : Area3D
{
	[Export(PropertyHint.File, "*.tscn")] public string TargetScenePath { get; set; } = "";
	[Export] public bool TriggerOnce { get; set; } = true;

	private bool _hasTriggered;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (TriggerOnce && _hasTriggered)
		{
			return;
		}

		if (body is not CharacterBody3D)
		{
			return;
		}

		if (string.IsNullOrWhiteSpace(TargetScenePath))
		{
			GD.PushError("SceneTrigger3D: TargetScenePath is empty.");
			return;
		}

		_hasTriggered = true;
		CallDeferred(MethodName.SwitchScene);
	}

	private void SwitchScene()
	{
		if (IsInsideTree())
		{
			GetTree().ChangeSceneToFile(TargetScenePath);
		}
	}
}
