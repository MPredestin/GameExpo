
using Godot;

public partial class Shadow : Area3D
{
	[Export] public ColorRect fade;

	private Label deathMessage;
	private bool trigger = false;

	private string[] deathMessages =
	{
		"The darkness has found you.",
		"You were never alone.",
		"Some things are better left unseen.",
		"The forest remembers.",
		"You cannot outrun your own shadow.",
		"Don't let the light go out.",
		"Something was watching you.",
		"The shadows are waiting.",
		"You should have kept running.",
        "Not everything wants you to escape."
	};

	public override void _Ready()
	{
		AddToGroup("ForestShadows");
		
		foreach (Node child in GetChildren())
		{
			if (child is MeshInstance3D ||
				child is CsgPolygon3D)
			{
				Node3D mesh = (Node3D)child;
				mesh.Position -= new Vector3(0, 1.5f, 0);
			}
		}

		fade.Modulate = new Color(1, 1, 1, 0);

		deathMessage = fade.GetNode<Label>("DeathMessage");
		deathMessage.Text = "";

		BodyEntered += OnBodyEntered;
	}
	
	public void Rise(){
		if(trigger){
			return;
		}
		
		trigger = true;
		
		foreach(Node child in GetChildren()){
			if(child is MeshInstance3D || child is CsgPolygon3D){
				Node3D mesh = (Node3D)child;
				Tween rise = CreateTween();
				rise.TweenProperty(mesh, "position:y", mesh.Position.Y + 1.5f, 2.0f);
			}
		}
	}
	
	public void ResetShadows(){
		if(!trigger){
			return;
		}
		
		trigger = false;
		
		foreach(Node child in GetChildren()){
			if(child is MeshInstance3D || child is CsgPolygon3D){
				Node3D mesh = (Node3D)child;
				mesh.Position -= new Vector3(0, 1.5f, 0);
			}
		}
	}
	
	private async void OnBodyEntered(Node3D body)
	{
		if (body is Controller controller &&
			!trigger &&
			!controller.IsDying)
		{
			
			// Select the message only once
			int randomIndex = GD.RandRange(
				0,
				deathMessages.Length - 1
			);

			deathMessage.Text = deathMessages[randomIndex];

			// Raise the shadows
			GetTree().CallGroup("ForestShadows", "Rise");

			await ToSignal(
				GetTree().CreateTimer(3.0),
				SceneTreeTimer.SignalName.Timeout
			);
			
			if(controller.IsDying){
				return;
			}
			
			controller.IsDying = true;
			
			// Disable player movement
			controller.StopFootsteps();
			controller.SetPhysicsProcess(false);

			// Fade to black
			Tween tween = CreateTween();

			tween.TweenProperty(
				fade,
				"modulate:a",
				1.0f,
				1.5f
			);

			await ToSignal(
				tween,
				Tween.SignalName.Finished
			);

			// Give the player time to read
			await ToSignal(
				GetTree().CreateTimer(3.0),
				SceneTreeTimer.SignalName.Timeout
			);

			if(controller.hasCheck){
				GetTree().CallGroup("ForestShadows", "ResetShadows");
				controller.Respawn();
				fade.Modulate = new Color(1, 1, 1, 0);
				deathMessage.Text = "";
			}else{
				GetTree().ReloadCurrentScene();
			}
		}
	}
}
