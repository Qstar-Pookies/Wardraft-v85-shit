// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public interface IStorePrices // TypeDefIndex: 1801
{
	// Methods

	public abstract string PriceOf(string sku);

	[CompilerGenerated]
	public abstract void add_PricesChanged(Action value);

	[CompilerGenerated]
	public abstract void remove_PricesChanged(Action value);
}

