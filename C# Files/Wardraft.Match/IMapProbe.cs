// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public interface IMapProbe // TypeDefIndex: 543
{
	// Properties
	public abstract PlayableArea Area { get; }

	// Methods

	public abstract PlayableArea get_Area();

	public abstract bool SpawnSpot(float x, float z, out Vector3 ground);

	public abstract bool CanSee(Vector3 from, Vector3 to);
}

