// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public interface IAccountService // TypeDefIndex: 1798
{
	// Properties
	public abstract bool LoggedIn { get; }
	public abstract string PlayerId { get; }

	// Methods

	public abstract void Login(string customId, Action<LoginOutcome, string, string> done);

	public abstract bool get_LoggedIn();

	public abstract string get_PlayerId();
}

