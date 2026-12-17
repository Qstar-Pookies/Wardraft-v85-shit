// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network.Items
public interface IItemTransport // TypeDefIndex: 461
{
	// Properties
	public abstract bool InRoom { get; }
	public abstract bool Connecting { get; }
	public abstract int LocalActor { get; }
	public abstract int MasterActor { get; }
	public abstract int ServerTimeMs { get; }
	public abstract float SendRate { get; }

	// Methods

	public abstract bool get_InRoom();

	public abstract bool get_Connecting();

	public abstract int get_LocalActor();

	public abstract int get_MasterActor();

	public abstract bool IsActorInRoom(int actor);

	public abstract int get_ServerTimeMs();

	public abstract float get_SendRate();

	public abstract void Send(ItemMessage kind, byte[] payload, bool reliable, int targetActor = 0);

	public abstract void CompareAndSetHolder(int itemId, bool hasExpected, int expected, int value);

	public abstract void SetHolder(int itemId, int value);

	public abstract void SetHolders(IReadOnlyList<KeyValuePair<int, int>> values);

	public abstract void ReadAllHolderValues(Action<int, int> onValue);

	public abstract Transform GetPlayerHand(int actor, bool left);

	public abstract IStowRack GetPlayerRack(int actor);
}

