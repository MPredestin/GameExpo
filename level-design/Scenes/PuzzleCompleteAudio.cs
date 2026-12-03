
using Godot;

public partial class PuzzleCompleteAudio : AudioStreamPlayer
{
	// Reference to the door's shadow blockage.
	[Export] public MeshInstance3D shadowBlockage;

	private bool puzzleCompleted = false;

	public override void _Ready()
	{
		Autoplay = false;

		if (shadowBlockage == null)
		{
			GD.PushWarning(
				"PuzzleCompleteAudio: ShadowBlockage not assigned."
			);

			SetProcess(false);
			return;
		}

		// Prevent the sound from playing if the
		// puzzle is already completed at startup.
		puzzleCompleted = !shadowBlockage.Visible;
	}

	public override void _Process(double delta)
	{
		if (puzzleCompleted || shadowBlockage == null)
		{
			return;
		}

		// Detect when the mirror puzzle is completed.
		if (!shadowBlockage.Visible)
		{
			puzzleCompleted = true;

			PlayCompletionSound();
		}
	}

	private void PlayCompletionSound()
	{
		if (Stream != null)
		{
			Play();

			GD.Print("Puzzle completion sound played!");
		}
	}
}
