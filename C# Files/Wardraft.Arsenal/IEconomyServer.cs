// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public interface IEconomyServer // TypeDefIndex: 1955
{
	// Methods

	public abstract void Buy(string itemId, Action<EconomyAnswer> done);

	public abstract void GrantDurable(string sku, Action<EconomyAnswer> done);

	public abstract void ConsumePack(string sku, string purchaseId, Action<EconomyAnswer> done);

	public abstract void Refresh(Action<EconomyAnswer> done);
}

