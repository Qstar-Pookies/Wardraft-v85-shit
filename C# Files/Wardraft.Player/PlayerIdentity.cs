// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public static class PlayerIdentity // TypeDefIndex: 240
{
	// Fields
	private const string Key = "wd_puid";
	private static string uid; // 0x0
	public static string Override; // 0x8

	// Properties
	public static string Uid { get; }

	// Methods

	public static string get_Uid()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Player_PlayerIdentity_StaticFields *pWVar3;
		System_Guid_o SStack_30;

		SStack_30 = (System_Guid_o)ZEXT816(0);
		bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.Override);
		if (bVar1) {
			bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.uid);
			if (bVar1) {
				pSVar2 = UnityEngine_PlayerPrefs.GetString("wd_puid","");
				bVar1 = System_String.IsNullOrEmpty(pSVar2);
				if (bVar1) {
					SStack_30 = System_Guid.NewGuid();
					pSVar2 = System_Guid.ToString(&SStack_30,"N");
					pSVar2 = System_String.Substring(pSVar2,0,0x10);
					UnityEngine_PlayerPrefs.SetString("wd_puid",pSVar2);
					UnityEngine_PlayerPrefs.Save();
				}
				Wardraft_Player_PlayerIdentity.uid = pSVar2;
				func_0x026009b8(Wardraft_Player_PlayerIdentity_TypeInfo.static_fields,pSVar2);
			}
			pWVar3 = Wardraft_Player_PlayerIdentity_TypeInfo.static_fields;
		}
		else {
			pWVar3 = (Wardraft_Player_PlayerIdentity_StaticFields *) &Wardraft_Player_PlayerIdentity.Override;
		}
		return pWVar3.uid;
	}
}

