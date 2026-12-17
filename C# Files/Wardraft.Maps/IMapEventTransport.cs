// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public interface IMapEventTransport // TypeDefIndex: 587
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

	public abstract void Send(MapEventCode code, byte[] payload, int targetActor);
}

