using Godot;

public partial class ChapterIntro : CanvasLayer
{
	[Export] public ColorRect fade;
	[Export] public Label chapterTitle;

	[Export] public float titleFadeIn = 1.5f;
	[Export] public float titleDuration = 2.5f;
	[Export] public float titleFadeOut = 1.0f;
	[Export] public float screenFadeOut = 2.0f;

	public override void _Ready()
	{
		fade.Modulate = new Color(1, 1, 1, 1);
		chapterTitle.Modulate = new Color(1, 1, 1, 0);

		PlayIntro();
	}

	private async void PlayIntro()
	{
		Tween tween = CreateTween();

		tween.SetTrans(Tween.TransitionType.Sine);
		tween.SetEase(Tween.EaseType.InOut);

		// Fade in the chapter title.
		tween.TweenProperty(
			chapterTitle,
			"modulate:a",
			1.0f,
			titleFadeIn
		);

		// Keep the title visible.
		tween.TweenInterval(titleDuration);

		// Fade out the chapter title.
		tween.TweenProperty(
			chapterTitle,
			"modulate:a",
			0.0f,
			titleFadeOut
		);

		// Reveal the house.
		tween.TweenProperty(
			fade,
			"modulate:a",
			0.0f,
			screenFadeOut
		);

		await ToSignal(
			tween,
			Tween.SignalName.Finished
		);

		// Remove the introduction overlay.
		fade.Hide();
	}
}
