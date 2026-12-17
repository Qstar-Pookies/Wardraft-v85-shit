// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public interface IEntitlementSource // TypeDefIndex: 1790
{
	// Methods

	public abstract void Check(Action<bool, bool, string> done);

	public abstract void Recheck(Action<bool, bool, string> done);
}

