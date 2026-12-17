// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public static class AttachmentsUnlocked // TypeDefIndex: 169
{
	// Fields
	public static bool All; // 0x0

	// Methods

	public static bool IsUnlocked(AttachmentId id)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo,method);
		}
		return id == 0 || Wardraft_Weapons_Attachments_AttachmentsUnlocked.All != false;
	}

	private static void .cctor()
	{
		Wardraft_Weapons_Attachments_AttachmentsUnlocked.All = true;
		return;
	}
}

