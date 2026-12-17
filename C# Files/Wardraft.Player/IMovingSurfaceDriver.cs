// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public interface IMovingSurfaceDriver // TypeDefIndex: 235
{
	// Methods

	public abstract void SurfacePose(float secondsAhead, out Vector3 localPosition, out Quaternion localRotation);
}

