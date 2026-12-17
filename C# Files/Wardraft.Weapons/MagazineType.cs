// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Magazine Type", fileName = "MagazineType")]
public class MagazineType : ScriptableObject // TypeDefIndex: 124
{
	// Methods

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

