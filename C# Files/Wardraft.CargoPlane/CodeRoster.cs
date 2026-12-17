// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class CodeRoster // TypeDefIndex: 265
{
	// Fields
	private static readonly List<string> away; // 0x0
	private static string forCode; // 0x8
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x10
	[CompilerGenerated]
	private static float <RefreshedAt>k__BackingField; // 0x14

	// Properties
	public static IReadOnlyList<string> Away { get; }
	public static int Version { get; set; }
	public static float RefreshedAt { get; set; }

	// Methods

	public static IReadOnlyList<string> get_Away()
	{
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_CargoPlane_CodeRoster.away;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_CodeRoster._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo,method);
		}
		Wardraft_CargoPlane_CodeRoster._Version_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_RefreshedAt()
	{
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_CodeRoster._RefreshedAt_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RefreshedAt(float value)
	{
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_CodeRoster._RefreshedAt_k__BackingField = value;
		return;
	}

	public static void Set(string code, List<string> names)
	{
		System_String_o *a;
		int iVar1;
		int iVar2;
		bool bVar3;
		System_String_o *a_00;
		System_String_o *b;
		System_String_o **ppSVar4;
		Wardraft_CargoPlane_CodeRoster_c *pWVar5;
		int index;
		System_Collections_Generic_List_string__o *pSVar6;
		float fVar7;

		a = "";
		if (code != null) {
			a = code;
		}
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = System_String.op_Equality(a,Wardraft_CargoPlane_CodeRoster.forCode);
		if (bVar3) {
			if (names == null) goto LAB_02cacba8;
			iVar1 = names._size;
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_CargoPlane_CodeRoster.away;
			if (pSVar6 == null) goto LAB_02cacba8;
			if (iVar1 != pSVar6._size) goto LAB_02caca40;
			iVar1 = 0;
			do {
				index = iVar1;
				iVar2 = names._size;
				if (iVar2 <= index) break;
				a_00 =  System_Collections_Generic_List<object>.get_Item(names,index,  Method_System_Collections_Generic_List<string>_get_Item__);
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo);
				}
				pSVar6 = Wardraft_CargoPlane_CodeRoster.away;
				if (pSVar6 == null) goto LAB_02cacba8;
				b =  System_Collections_Generic_List<object>.get_Item(pSVar6,index, Method_System_Collections_Generic_List<string>_get_Item__);
				bVar3 = System_String.op_Equality(a_00,b);
				iVar1 = index + 1;
			} while (bVar3);
			bVar3 = iVar2 <= index;
		}
		else {
		LAB_02caca40:
			bVar3 = false;
		}
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_CargoPlane_CodeRoster.forCode;
		*ppSVar4 = a;
		func_0x026009b8(ppSVar4,a);
		fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_CodeRoster_TypeInfo;
		Wardraft_CargoPlane_CodeRoster._RefreshedAt_k__BackingField = fVar7;
		if (!bVar3) {
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_CargoPlane_CodeRoster_TypeInfo;
			}
			pSVar6 = pWVar5.static_fields.away;
			if (pSVar6 == null) {
		LAB_02cacba8:
				ThrowNullReferenceException();
			}
			iVar1 = pSVar6._size;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < iVar1) {
				System_Array.Clear(pSVar6._items,0,iVar1);
				pSVar6 = Wardraft_CargoPlane_CodeRoster.away;
				if (pSVar6 == null) goto LAB_02cacba8;
			}
			System_Collections_Generic_List<object>.AddRange(pSVar6, names, Method_System_Collections_Generic_List<string>_AddRange__);
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_CargoPlane_CodeRoster._Version_k__BackingField;
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_CodeRoster._Version_k__BackingField = iVar1 + 1;
		}
		return;
	}

	public static void Clear()
	{
		int iVar1;
		bool bVar2;
		Wardraft_CargoPlane_CodeRoster_c *pWVar3;
		Wardraft_CargoPlane_CodeRoster_StaticFields *pWVar4;
		System_Collections_Generic_List_string__o *pSVar5;

		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_CodeRoster_TypeInfo.static_fields;
		if (pWVar4.away != null) {
			if (pWVar4.away._size == 0) {
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_CodeRoster_TypeInfo.static_fields;
				}
				bVar2 = System_String.op_Equality(pWVar4.forCode,"");
				if (bVar2) {
					return;
				}
			}
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_CargoPlane_CodeRoster_TypeInfo.static_fields;
			pSVar5 = pWVar4.away;
			if (pSVar5 != null) {
				iVar1 = pSVar5._size;
				pSVar5._size = 0;
				pSVar5._version = pSVar5._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar5._items,0,iVar1);
					pWVar4 = Wardraft_CargoPlane_CodeRoster_TypeInfo.static_fields;
				}
				pWVar4.forCode = "";
				func_0x026009b8();
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_CodeRoster_TypeInfo;
				Wardraft_CargoPlane_CodeRoster._RefreshedAt_k__BackingField = -1.0;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_CodeRoster_TypeInfo;
				}
				iVar1 = pWVar3.static_fields._Version_k__BackingField;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_CodeRoster_TypeInfo;
				}
				pWVar3.static_fields._Version_k__BackingField = iVar1 + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool IsFor(string code)
	{
		ushort *puVar1;
		ushort *puVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		MethodInfo *extraout_x1;
		long lVar10;

		if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_CodeRoster_TypeInfo,method);
		}
		pSVar5 = Wardraft_CargoPlane_CodeRoster.forCode;
		pSVar3 = "";
		if (code != null) {
			pSVar3 = code;
		}
		if (pSVar5 == pSVar3) {
			return true;
		}
		if (pSVar5 == null) {
			return false;
		}
		if (pSVar3 != null) {
			if (pSVar5._stringLength != pSVar3._stringLength) {
				return false;
			}
			puVar1 = &pSVar5._firstChar;
			puVar2 = &pSVar3._firstChar;
			lVar10 = (long)pSVar5._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar6 = FUN_04b9ca54(0,0,lVar10,0);
				uVar7 = FUN_04b9ca60(lVar10,0);
				uVar8 = FUN_04b9ca6c(uVar7,0);
				if (7 < uVar8) {
					lVar10 = FUN_04b9ca80(uVar7,8,0);
					while( true ) {
						uVar8 = FUN_04b9ca6c(lVar10,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
						if (uVar8 <= uVar9) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar8 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
						if ((uVar8 & 1) != 0) break;
						lVar6 = FUN_04b9ca78(lVar6,8,0);
					}
					return false;
				}
				uVar8 = FUN_04b9ca6c(uVar7,0);
				uVar9 = FUN_04b9ca6c(lVar6,0);
				if (uVar9 < uVar8) {
					do {
						bVar4 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
						if (!bVar4) {
							return bVar4;
						}
						lVar6 = FUN_04b9ca78(lVar6,1,0);
						uVar8 = FUN_04b9ca6c(uVar7,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
					} while (uVar9 < uVar8);
					return bVar4;
				}
			}
			return true;
		}
		return false;
	}

	private static void .cctor()
	{
		System_Collections_Generic_List_string__o *this;

		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,10, Method_System_Collections_Generic_List<string>__ctor__);
		Wardraft_CargoPlane_CodeRoster.away = this;
		func_0x026009b8(Wardraft_CargoPlane_CodeRoster_TypeInfo.static_fields,this);
		Wardraft_CargoPlane_CodeRoster.forCode = "";
		func_0x026009b8();
		Wardraft_CargoPlane_CodeRoster._RefreshedAt_k__BackingField = -1.0;
		return;
	}
}

