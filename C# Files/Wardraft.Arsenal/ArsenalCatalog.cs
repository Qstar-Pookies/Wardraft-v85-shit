// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
[CreateAssetMenu(menuName = "WARDRAFT/Arsenal Catalog", fileName = "ArsenalCatalog")]
public sealed class ArsenalCatalog : ScriptableObject // TypeDefIndex: 1934
{
	// Fields
	public const string ResourcePath = "ArsenalCatalog";
	public List<ArsenalItemDefinition> items; // 0x18
	[Tooltip("The item in the FEATURED slot (empty = an empty featured frame).")]
	public ArsenalItemDefinition featured; // 0x20
	[Tooltip("(cosmetics_1121) The store / locker thumbnails' atlas material (one texture, items point into it with thumbRect).")]
	public Material thumbMaterial; // 0x28
	private static ArsenalCatalog cached; // 0x0

	// Methods

	public static ArsenalCatalog Get()
	{
		bool bVar1;
		Wardraft_Arsenal_ArsenalCatalog_o *pWVar2;

		pWVar2 = Wardraft_Arsenal_ArsenalCatalog.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ArsenalCatalog", Method_UnityEngine_Resources_Load<ArsenalCatalog>__);
			Wardraft_Arsenal_ArsenalCatalog.cached = pWVar2;
			func_0x026009b8(Wardraft_Arsenal_ArsenalCatalog_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Arsenal_ArsenalCatalog.cached;
	}

	public ArsenalItemDefinition Find(string id)
	{
		bool bVar1;
		System_Collections_Generic_List_ArsenalItemDefinition__o *pSVar2;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar3;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar4;
		uint index;

		bVar1 = System_String.IsNullOrEmpty(id);
		if (bVar1) {
			return 0x0;
		}
		pSVar2 = this.items;
		if (pSVar2 != null) {
			index = 0;
			do {
				if (pSVar2._size <= (int)index) {
					return 0x0;
				}
				x =  System_Collections_Generic_List<object>.get_Item(pSVar2,index,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if ((this.items == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(this.items,index,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar3 == null)) break;
					bVar1 = System_String.op_Equality(pIVar3[1].monitor,id);
					if (bVar1) {
						pSVar2 = this.items;
						if (pSVar2 != null) {
							if ((uint)pSVar2._size <= index) {
								FUN_04b71db8(0,index, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
							pWVar4 = pSVar2._items;
							if (pWVar4 != null) {
								if (index < (uint)pWVar4.Length) {
									return pWVar4[(int)index];
								}
								ThrowIndexOutOfRangeException();
							}
							ThrowNullReferenceException();
						}
						break;
					}
				}
				pSVar2 = this.items;
				index = index + 1;
			} while (pSVar2 != null);
		}
		ThrowNullReferenceException();
	}

	public void ItemsOf(ArsenalCategory category, List<ArsenalItemDefinition> into)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar4;
		int iVar5;

		if (into != null) {
			iVar5 = into._size;
			into._size = 0;
			into._version = into._version + 1;
			if (0 < iVar5) {
				System_Array.Clear(into._items,0,iVar5);
			}
			__this_00 = this.items;
			if (__this_00 != null) {
				iVar5 = 0;
				do {
					if (__this_00._size <= iVar5) {
						return;
					}
					x =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					pMVar2 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__;
					if (bVar3) {
						if (x == null) break;
						if ((x.forSale != false) && (x.category == category)) {
							pWVar4 = into._items;
							into._version = into._version + 1;
							if (pWVar4 == null) break;
							uVar1 = into._size;
							if (uVar1 < (uint)pWVar4.Length) {
								into._size = uVar1 + 1;
								pWVar4[(int)uVar1] = x;
								func_0x026009b8(pWVar4.m_Items + (int)uVar1,x);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(into,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					__this_00 = this.items;
					iVar5 = iVar5 + 1;
				} while (__this_00 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ArsenalItemDefinition>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<ArsenalItemDefinition>__ctor__);
		this.items = __this_00;
		func_0x026009b8(&this.items,__this_00);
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

