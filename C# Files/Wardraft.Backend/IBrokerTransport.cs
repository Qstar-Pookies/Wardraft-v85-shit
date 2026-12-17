// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public interface IBrokerTransport // TypeDefIndex: 1803
{
	// Methods

	public abstract void Login(string customId, bool create, Action<LoginOutcome, string, string> done);

	public abstract void Call(string fn, Dictionary<string, object> args, Action<bool, string> done);

	public abstract void TitleValue(string key, Action<string> done);

	public abstract void Adopt(string playFabId, string sessionTicket, string entityToken, string entityId, string entityType);

	public abstract void UnlinkLegacy(string customId, Action<bool> done);
}

