// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public interface IHandInteractable // TypeDefIndex: 675
{
	// Properties
	public abstract int GrabPriority { get; }

	// Methods

	public abstract int get_GrabPriority();

	public abstract bool TryGetGrabDistance(HandGrabber hand, out float distance);

	public abstract void BeginInteract(HandGrabber hand);

	public abstract void EndInteract(HandGrabber hand, Vector3 throwVelocity, Vector3 throwAngularVelocity);
}

