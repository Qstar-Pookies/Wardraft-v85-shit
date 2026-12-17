// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public interface ILaserPanelExtras // TypeDefIndex: 500
{
	// Properties
	public abstract bool LaserSelfGated { get; }

	// Methods

	public abstract bool get_LaserSelfGated();

	public abstract bool LaserButtonPoint(int button, out Vector3 world);

	public abstract bool LaserIsBack(int button);
}

