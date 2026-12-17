// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public interface IConsumableStore // TypeDefIndex: 1943
{
	// Methods

	public abstract void Buy(string sku, Action<bool, string, bool, string> done);

	public abstract void Consume(string sku, string purchaseId, Action<bool> done);

	public abstract void Pending(Action<List<PendingPurchase>> done);

	public abstract string PriceOf(string sku);
}

