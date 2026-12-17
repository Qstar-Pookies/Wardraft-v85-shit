// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public static class GunDataIndex // TypeDefIndex: 1636
{
	// Fields
	private static Dictionary<string, GunData> byName; // 0x0

	// Methods

	public static GunData Find(string name)
	{
		uint uVar1;
		bool bVar2;
		int length;
		System_String_o *pSVar3;
		Wardraft_Weapons_GunData_o *pWVar4;
		System_Collections_Generic_Dictionary_string__GunData__o *pSVar5;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		MethodInfo *method_00;
		ulong uVar6;
		UnityEngine_Object_o *pUVar7;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar8;
		UnityEngine_Object_o *x_00;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar9;
		ulong uVar10;
		Wardraft_Weapons_GunData_o *pWStack_68;

		pWStack_68 = 0x0;
		bVar2 = System_String.IsNullOrEmpty(name);
		pWVar4 = 0x0;
		if (!bVar2) {
			if (name == null) {
		LAB_02bd6f74:
				ThrowNullReferenceException();
			}
			length = System_String.IndexOf(name,0x40);
			if (length < 0) {
				if (Wardraft_Combat_GunDataIndex.byName == null) {
					pSVar5 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_GunData>_TypeInfo);
					System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar5,  Method_System_Collections_Generic_Dictionary<string,_GunData>__ctor__);
					Wardraft_Combat_GunDataIndex.byName = pSVar5;
					func_0x026009b8(Wardraft_Combat_GunDataIndex_TypeInfo.static_fields,pSVar5);
					x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02bd6f74;
						pWVar9 = x.items;
						if ((pWVar9 != null) && (0 < (int)pWVar9.Length)) {
							uVar10 = 0;
							uVar6 = pWVar9.Length & 0xffffffff;
							do {
								pWVar8 = pWVar9[uVar10];
								if (pWVar8 == null) {
									pUVar7 = 0x0;
								}
								else {
									pUVar7 = pWVar8.prefab;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
									pUVar7 = 0x0;
									if (bVar2) {
										if (pWVar8.prefab == null) goto LAB_02bd6f74;
										pUVar7 =  UnityEngine_GameObject.GetComponent<object>(pWVar8.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
									}
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
								if (bVar2) {
									if (pUVar7 == null) goto LAB_02bd6f74;
									x_00 = pUVar7[1].monitor;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
									if (bVar2) {
										if (pUVar7[1].monitor == null) goto LAB_02bd6f74;
										pSVar5 = Wardraft_Combat_GunDataIndex.byName;
										pSVar3 = UnityEngine_Object.get_name(pUVar7[1].monitor);
										if (pSVar5 == null) goto LAB_02bd6f74;
										bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( pSVar5,pSVar3,  Method_System_Collections_Generic_Dictionary<string,_GunData>_ContainsKey__);
										if (!bVar2) {
											if (pUVar7[1].monitor == null) goto LAB_02bd6f74;
											pSVar5 = Wardraft_Combat_GunDataIndex.byName;
											pSVar3 = UnityEngine_Object.get_name(pUVar7[1].monitor);
											if (pSVar5 == null) goto LAB_02bd6f74;
											System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar5, pSVar3,pUVar7[1].monitor,  Method_System_Collections_Generic_Dictionary<string,_GunData>_set_Item__);
										}
									}
								}
								uVar1 = (uint)pWVar9.Length;
								uVar6 = (ulong)uVar1;
								uVar10 = uVar10 + 1;
							} while ((long)uVar10 < (long)(int)uVar1);
						}
					}
				}
				pSVar5 = Wardraft_Combat_GunDataIndex.byName;
				if (pSVar5 == null) goto LAB_02bd6f74;
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar5, name,(Il2CppObject **)&pWStack_68,  Method_System_Collections_Generic_Dictionary<string,_GunData>_TryGetValue__);
				pWVar4 = pWStack_68;
				if (!bVar2) {
					pWVar4 = 0x0;
				}
			}
			else {
				pSVar3 = System_String.Substring(name,0,length);
				pWVar4 = Wardraft_Combat_GunDataIndex.Find(pSVar3,method_00);
				if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
				}
				pWVar4 = Wardraft_Weapons_Attachments_AttachmentStats.FromName(pWVar4,name);
			}
		}
		return pWVar4;
	}
}

