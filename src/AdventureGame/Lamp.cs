namespace AdventureGame;

public class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description) : base(name, description)
	{

	}

	public string Toggle(Player player)
	{
		IsOn = !IsOn;

		if (IsOn) { return $"The {Name} is now on."; }

		return Program.HasLight(player)
			? $"The {Name} is now off."
			: $"The {Name} is now off." + System.Environment.NewLine + "The room falls dark.";
	}

	public override bool TryUse(Player player, string? target, out string message)
	{
		if (target is not null)
		{
			message = $"The {Name} does not accept a target.";
			return false;
		}


		message = Toggle(player);
		return true;
	}
}
