// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public interface IImpactMarkCarrier // TypeDefIndex: 714
{
	// Properties
	public abstract float MarkPhase { get; }

	// Methods

	public abstract float get_MarkPhase();

	public abstract bool MarkShift(Vector3 worldAtHit, float phaseAtHit, out Vector3 shift);
}

