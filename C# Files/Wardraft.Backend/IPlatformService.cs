// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public interface IPlatformService // TypeDefIndex: 1796
{
	// Properties
	public abstract bool Available { get; }
	public abstract string UserId { get; }
	public abstract string UserName { get; }

	// Methods

	public abstract bool get_Available();

	public abstract string get_UserId();

	public abstract string get_UserName();

	public abstract void Start(Action<bool, bool, string> done);

	public abstract void ReportUser(string metaUserId, Action<bool> done);
}

