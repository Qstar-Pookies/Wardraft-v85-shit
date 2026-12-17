// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public interface IHandZone // TypeDefIndex: 672
{
	// Methods

	public abstract bool TryGrab(HandGrabber hand);

	public abstract bool TryRelease(HandGrabber hand, IHandInteractable item);
}

