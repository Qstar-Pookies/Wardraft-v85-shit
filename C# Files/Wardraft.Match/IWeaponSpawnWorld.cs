// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public interface IWeaponSpawnWorld // TypeDefIndex: 550
{
	// Properties
	public abstract int NowMs { get; }

	// Methods

	public abstract int get_NowMs();

	public abstract void CollectPlayers(List<Vector3> into);

	public abstract object SpawnGun(int spawner, int libIndex, Vector3 spotPosition, Quaternion spotRotation);

	public abstract bool Taken(object handle, Vector3 spotPosition);

	public abstract void FindLooseTagged(int spawner, List<KeyValuePair<object, Vector3>> into);

	public abstract void Flush();

	public abstract void Send(byte[] payload, int target);
}

