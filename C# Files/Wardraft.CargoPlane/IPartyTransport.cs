// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public interface IPartyTransport // TypeDefIndex: 277
{
	// Properties
	public abstract bool Synced { get; }
	public abstract string JoinedCode { get; }
	public abstract bool IsChannelMaster { get; }

	// Methods

	public abstract void Join(string code);

	public abstract bool get_Synced();

	public abstract string get_JoinedCode();

	public abstract bool get_IsChannelMaster();

	public abstract void PublishLocal(PartyMember me);

	public abstract void SetLeader(string expected, string leader, int leaderOrder);

	public abstract void SetMode(string leader, PartyMode mode);

	public abstract void SetMatch(string expectedSession, string session, PartyMode mode);
}

