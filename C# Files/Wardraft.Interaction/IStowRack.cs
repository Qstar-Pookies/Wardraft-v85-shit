// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public interface IStowRack // TypeDefIndex: 674
{
	// Methods

	public abstract void ShowStowed(int slot, Grabbable item);

	public abstract void ClearStowed(int slot, Grabbable item);

	public abstract void PlayStowSound(int slot, bool draw);
}

