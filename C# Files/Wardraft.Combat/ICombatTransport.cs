// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public interface ICombatTransport // TypeDefIndex: 1634
{
	// Properties
	public abstract bool Online { get; }
	public abstract int LocalActor { get; }

	// Methods

	public abstract bool get_Online();

	public abstract int get_LocalActor();

	public abstract bool IsActorInRoom(int actor);

	public abstract void Send(CombatMessage kind, byte[] payload, int targetActor = 0);

	public abstract string GetPlayerName(int actor);
}

