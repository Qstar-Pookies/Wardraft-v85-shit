// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public interface IMatchTransport // TypeDefIndex: 523
{
	// Properties
	public abstract bool Online { get; }
	public abstract int LocalActor { get; }
	public abstract int MasterActor { get; }
	public abstract int ServerTimeMs { get; }

	// Methods

	public abstract bool get_Online();

	public abstract int get_LocalActor();

	public abstract int get_MasterActor();

	public abstract int get_ServerTimeMs();

	public abstract bool IsActorInRoom(int actor);

	public abstract string PlayerName(int actor);

	public abstract void Send(MatchMessage code, byte[] payload, int targetActor);

	public abstract void GetActors(List<int> actors);
}

