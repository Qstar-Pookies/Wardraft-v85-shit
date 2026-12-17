// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public interface IEntitlements // TypeDefIndex: 1960
{
	// Methods

	public abstract bool Owns(string sku);

	public abstract void Purchase(string sku, Action<bool> done);

	[CompilerGenerated]
	public abstract void add_Changed(Action<string> value);

	[CompilerGenerated]
	public abstract void remove_Changed(Action<string> value);
}

