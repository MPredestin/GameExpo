using Godot;
using System;
using System.Threading.Tasks;

public partial class FinalScene : Control
{
	[Export] public NodePath DialogueLabelPath { get; set; } = "DialogueLabel";
	[Export] public float FadeInDuration { get; set; } = 1.2f;
	[Export] public float HoldDuration { get; set; } = 2.0f;
	[Export] public float FadeOutDuration { get; set; } = 1.2f;
	[Export] public float PauseBetweenLines { get; set; } = 0.6f;
	[Export] public bool AllowSkipInput { get; set; } = true;
	[Export(PropertyHint.File, "*.tscn")] public string NextScenePath { get; set; } = "";

	private readonly string[] _lines =
	[
		"you killed her",
		"The lady in the shadow",
		"your love",
		"You always forget silly man. I will always be here to remind you",
		"Till we meet again",
		"In the shadows"
	];

	private Label _label;
	private Tween _activeTween;
	private TaskCompletionSource<bool> _stepAdvanceSource;
	private bool _isPlaying;

	public override void _Ready()
	{
		_label = GetNode<Label>(DialogueLabelPath);
		Color initialColor = _label.Modulate;
		initialColor.A = 0f;
		_label.Modulate = initialColor;
		_label.Text = string.Empty;

		_ = PlayCutsceneAsync();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!AllowSkipInput || !_isPlaying)
		{
			return;
		}

		if (@event.IsPressed() && !@event.IsEcho())
		{
			if (@event is InputEventKey or InputEventMouseButton)
			{
				_stepAdvanceSource?.TrySetResult(true);
			}
		}
	}

	private async Task PlayCutsceneAsync()
	{
		_isPlaying = true;

		for (int i = 0; i < _lines.Length; i++)
		{
			if (!IsInsideTree())
			{
				return;
			}

			_label.Text = _lines[i];
			await FadeToAlphaAsync(1f, FadeInDuration);

			if (!IsInsideTree())
			{
				return;
			}

			await WaitOrSkipAsync(HoldDuration);

			if (!IsInsideTree())
			{
				return;
			}

			await FadeToAlphaAsync(0f, FadeOutDuration);

			if (!IsInsideTree())
			{
				return;
			}

			if (i < _lines.Length - 1 && PauseBetweenLines > 0f)
			{
				await WaitOrSkipAsync(PauseBetweenLines);
			}
		}

		_isPlaying = false;
		OnCutsceneFinished();
	}

	private async Task FadeToAlphaAsync(float targetAlpha, float duration)
	{
		_activeTween?.Kill();
		_activeTween = CreateTween();
		_activeTween.SetEase(Tween.EaseType.InOut);
		_activeTween.SetTrans(Tween.TransitionType.Sine);
		_activeTween.TweenProperty(_label, "modulate:a", targetAlpha, Math.Max(0.01f, duration));

		_stepAdvanceSource = new TaskCompletionSource<bool>();
		Task tweenFinished = AwaitSignalAsTask(ToSignal(_activeTween, Tween.SignalName.Finished));
		Task skipped = _stepAdvanceSource.Task;

		await Task.WhenAny(tweenFinished, skipped);

		if (skipped.IsCompletedSuccessfully && _activeTween.IsRunning())
		{
			_activeTween.CustomStep(duration);
			_activeTween.Kill();
			Color c = _label.Modulate;
			c.A = targetAlpha;
			_label.Modulate = c;
		}
	}

	private async Task WaitOrSkipAsync(float seconds)
	{
		if (seconds <= 0f)
		{
			return;
		}

		_stepAdvanceSource = new TaskCompletionSource<bool>();
		SceneTreeTimer timer = GetTree().CreateTimer(seconds);
		Task timerFinished = AwaitSignalAsTask(ToSignal(timer, SceneTreeTimer.SignalName.Timeout));

		await Task.WhenAny(timerFinished, _stepAdvanceSource.Task);
	}

	private static async Task AwaitSignalAsTask(SignalAwaiter awaiter)
	{
		await awaiter;
	}

	private void OnCutsceneFinished()
	{
		if (!string.IsNullOrWhiteSpace(NextScenePath))
		{
			GetTree().ChangeSceneToFile(NextScenePath);
		}
	}
}
