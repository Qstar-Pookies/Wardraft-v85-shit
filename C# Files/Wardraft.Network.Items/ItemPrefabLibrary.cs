// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class ItemPrefabLibrary.Entry // TypeDefIndex: 472
{
	// Fields
	public string key; // 0x10
	public GameObject prefab; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Network.Items
[CreateAssetMenu(menuName = "WARDRAFT/Item Prefab Library", fileName = "ItemPrefabLibrary")]
public class ItemPrefabLibrary : ScriptableObject // TypeDefIndex: 473
{
	// Fields
	public ItemPrefabLibrary.Entry[] items; // 0x18
	private static ItemPrefabLibrary cached; // 0x0

	// Methods

	public static ItemPrefabLibrary Get()
	{
		bool bVar1;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar2;

		pWVar2 = Wardraft_Network_Items_ItemPrefabLibrary.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ItemPrefabLibrary", Method_UnityEngine_Resources_Load<ItemPrefabLibrary>__);
			Wardraft_Network_Items_ItemPrefabLibrary.cached = pWVar2;
			func_0x026009b8(Wardraft_Network_Items_ItemPrefabLibrary_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Network_Items_ItemPrefabLibrary.cached;
	}

	public int IndexOf(string key)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar3;
		ulong uVar4;

		pWVar3 = this.items;
		if (pWVar3 != null) {
			uVar4 = 0;
			while (uVar1 = (uint)pWVar3.Length, (long)uVar4 < (long)(int)uVar1) {
				if (pWVar3[uVar4] != null) {
					bVar2 = System_String.op_Equality(pWVar3[uVar4].key,key);
					if (bVar2) goto LAB_0279d660;
					pWVar3 = this.items;
				}
				uVar4 = uVar4 + 1;
			}
		}
		uVar4 = 0xffffffff;
		LAB_0279d660:
		return (int)uVar4;
	}

	public GameObject Prefab(int index)
	{
		uint uVar1;
		UnityEngine_GameObject_o *pUVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar3;

		pUVar2 = 0x0;
		if ((-1 < index) && (pWVar3 = this.items, pWVar3 != null)) {
			uVar1 = (uint)pWVar3.Length;
			if (index < (int)uVar1) {
				pUVar2 = pWVar3[(uint)index].prefab;
			}
			else {
				pUVar2 = 0x0;
			}
		}
		return pUVar2;
	}

	public string Key(int index)
	{
		uint uVar1;
		System_String_o **ppSVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar3;

		ppSVar2 = &"";
		if ((-1 < index) && (pWVar3 = this.items, pWVar3 != null)) {
			uVar1 = (uint)pWVar3.Length;
			if (index < (int)uVar1) {
				ppSVar2 = &pWVar3[(uint)index].key;
			}
			else {
				ppSVar2 = &"";
			}
		}
		return *ppSVar2;
	}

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

