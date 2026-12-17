// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public interface ILocalAvatarLink // TypeDefIndex: 220
{
	// Properties
	public abstract Transform Head { get; }
	public abstract Transform LeftHand { get; }
	public abstract Transform RightHand { get; }
	public abstract GameObject OwnNetworkedModel { get; }
	public abstract int CosmeticsVersion { get; }

	// Methods

	public abstract Transform get_Head();

	public abstract Transform get_LeftHand();

	public abstract Transform get_RightHand();

	public abstract GameObject get_OwnNetworkedModel();

	public abstract int get_CosmeticsVersion();

	public abstract void ApplyCosmetics(GameObject avatarModel);
}

