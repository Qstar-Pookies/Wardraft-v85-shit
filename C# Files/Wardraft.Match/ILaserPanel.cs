// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public interface ILaserPanel // TypeDefIndex: 535
{
	// Properties
	public abstract bool LaserVisible { get; }

	// Methods

	public abstract bool get_LaserVisible();

	public abstract bool LaserRaycast(Ray ray, out Vector3 point, out int button);

	public abstract void LaserHover(int button);

	public abstract void LaserPress(int button);
}

