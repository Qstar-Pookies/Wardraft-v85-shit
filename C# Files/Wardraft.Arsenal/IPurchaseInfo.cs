// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public interface IPurchaseInfo // TypeDefIndex: 1961
{
	// Properties
	public abstract string LastError { get; }
	public abstract bool LastCancelled { get; }

	// Methods

	public abstract string PurchaseIdOf(string sku);

	public abstract string get_LastError();

	public abstract bool get_LastCancelled();
}

