// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct HubVerdicts.Entry // TypeDefIndex: 218
{
	// Fields
	public string id; // 0x0
	public bool ban; // 0x8
	public string[] deny; // 0x10
}

// Namespace: Wardraft.Player
public static class HubVerdicts // TypeDefIndex: 219
{
	// Fields
	private static readonly Dictionary<string, HubVerdicts.Entry> hub; // 0x0
	private static readonly HashSet<string> relayed; // 0x8
	private static int relayFrom; // 0x10
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x14
	[CompilerGenerated]
	private static Action Changed; // 0x18
	public static Func<string> LocalId; // 0x20
	[CompilerGenerated]
	private static int <HubState>k__BackingField; // 0x28
	[CompilerGenerated]
	private static int <RelaysIgnored>k__BackingField; // 0x2C

	// Properties
	public static int Version { get; set; }
	public static int HubState { get; set; }
	public static int RelayFrom { get; }
	public static int RelaysIgnored { get; set; }
	public static bool AnyBan { get; }

	// Methods

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_HubVerdicts._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		Wardraft_Player_HubVerdicts._Version_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		a = Wardraft_Player_HubVerdicts.Changed;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Player_HubVerdicts.Changed,pSVar2,a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		source = Wardraft_Player_HubVerdicts.Changed;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Player_HubVerdicts.Changed,pSVar2, source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static int get_HubState()
	{
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_HubVerdicts._HubState_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HubState(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		Wardraft_Player_HubVerdicts._HubState_k__BackingField = value;
		return;
	}

	public static int get_RelayFrom()
	{
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_HubVerdicts.relayFrom;
	}

	[CompilerGenerated]
	public static int get_RelaysIgnored()
	{
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_HubVerdicts._RelaysIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RelaysIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		Wardraft_Player_HubVerdicts._RelaysIgnored_k__BackingField = value;
		return;
	}

	private static string Me()
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		System_Func_string__o *pSVar3;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Player_HubVerdicts.LocalId;
		if (pSVar3 == null) {
			pSVar2 = 0x0;
		}
		else {
			pSVar2 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
		}
		pSVar1 = "";
		if (pSVar2 != null) {
			pSVar1 = pSVar2;
		}
		return pSVar1;
	}

	public static void SetHubState(int vv)
	{
		int iVar1;
		System_Action_o *pSVar2;
		long lVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		ulong uVar5;
		uint uVar6;
		ulong uVar7;

		uVar6 = (uint)(0 < vv);
		if (vv < 0) {
			uVar6 = 0xffffffff;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (uVar6 == Wardraft_Player_HubVerdicts._HubState_k__BackingField) {
			return;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_HubVerdicts._HubState_k__BackingField = uVar6;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_HubVerdicts._Version_k__BackingField;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Player_HubVerdicts.Changed;
		Wardraft_Player_HubVerdicts._Version_k__BackingField = iVar1 + 1;
		if (pSVar2 != null) {
			lVar3 = (*(pSVar2.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar2,(pSVar2.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
				uVar7 = 0;
				uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
				do {
					puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar7 * 8);
					if (*puVar4 != System_Action_TypeInfo) {
						ThrowInvalidCastException();
					}
					(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
					uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)*(uint *)(lVar3 + 0x18));
			}
		}
		return;
	}

	public static void ApplyHub(IList<HubVerdicts.Entry> list)
	{
		ushort uVar1;
		undefined1 a [8];
		undefined1 auVar2 [8];
		System_String_array *pSVar3;
		Il2CppObject *key;
		bool bVar4;
		bool bVar5;
		System_String_o *b;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Wardraft_Player_HubVerdicts_c *pWVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		System_Collections_Generic_IList_HubVerdicts_Entry__c *pSVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		undefined1 auVar15 [16];
		undefined1 auStack_120 [8];
		ulong uStack_118;
		System_String_array *pSStack_110;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_108;
		ulong uStack_100;
		System_String_array *pSStack_f8;
		undefined8 uStack_f0;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_e0;
		ulong uStack_d8;
		System_String_array *pSStack_d0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		System_String_array *pSStack_98;
		undefined8 uStack_90;
		undefined4 uStack_80;
		undefined3 uStack_7c;
		Wardraft_Player_HubVerdicts_Entry_o WStack_78;

		uStack_7c = 0;
		uStack_80 = 0;
		uStack_90 = 0;
		SStack_c0._current.value = 0x0;
		SStack_c0._current.key = 0x0;
		pSStack_98 = 0x0;
		SStack_c0._getEnumeratorRetType = 0;
		SStack_c0._36_4_ = 0;
		SStack_c0._version = 0;
		SStack_c0._index = 0;
		SStack_c0._dictionary = 0x0;
		pSStack_e0 = 0x0;
		uStack_d8 = 0;
		pSStack_d0 = 0x0;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		pWVar10 = Wardraft_Player_HubVerdicts_TypeInfo;
		Wardraft_Player_HubVerdicts._HubState_k__BackingField = 1;
		b = Wardraft_Player_HubVerdicts.Me(pWVar10);
		pSVar6 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.ctor(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>__ctor__);
		method_00 = extraout_x1_02;
		if (list != null) {
			pSVar11 = list.klass;
			uVar1._0_1_ = (pSVar11._2).rank;
			uVar1._1_1_ = (pSVar11._2).minimumAlignment;
			uVar13 = (ulong)uVar1;
			if (uVar13 != 0) {
				piVar14 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IEnumerable<HubVerdicts_Entry>_TypeInfo) {
						pVVar7 = pSVar11.vtable + *piVar14;
						goto LAB_02ab1d78;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(list,System_Collections_Generic_IEnumerable<HubVerdicts_Entry>_TypeInfo,0);
		LAB_02ab1d78:
			plVar8 = (long *)(*pVVar7.methodPtr)(list,pVVar7.method);
			do {
				lVar12 = *plVar8;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar9 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_02ab1df8;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02ab1df8:
				auVar15 = (*(code *)*puVar9)(plVar8,puVar9[1]);
				method_00 = auVar15._8_8_;
				if ((auVar15._0_8_ & 1) == 0) {
					if (plVar8 == (long *)0x0) break;
					lVar12 = *plVar8;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 == 0) goto LAB_02ab1f54;
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					goto LAB_02ab1f3c;
				}
				lVar12 = *plVar8;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_HubVerdicts_Entry__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<HubVerdicts_Entry>_TypeInfo) {
							puVar9 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_02ab1e54;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar9 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<HubVerdicts_Entry>_TypeInfo,0);
		LAB_02ab1e54:
				(*(code *)*puVar9)(auStack_120,plVar8,puVar9[1]);
				pSVar3 = pSStack_110;
				uVar13 = uStack_118;
				a = auStack_120;
				bVar5 = uStack_118._0_1_;
				uStack_7c = (undefined3)(uStack_118 >> 0x28);
				uStack_80 = uStack_118._1_4_;
				bVar4 = System_String.IsNullOrEmpty(auStack_120);
				if (((!bVar4) && (bVar4 = System_String.op_Equality(a,b), auVar2 = auStack_120, !bVar4)) && (((uVar13 & 1) != 0 || ((pSVar3 != 0x0 && (pSVar3.Length != 0)))))) {
					auStack_120._4_3_ = uStack_7c;
					auStack_120[3] = uStack_80._3_1_;
					auStack_120[7] = auVar2[7];
					auStack_120._0_3_ = (undefined3)uStack_80;
					auVar2 = auStack_120;
					WStack_78.id = a;
					WStack_78.ban = bVar5;
					WStack_78._13_3_ = uStack_7c;
					WStack_78._9_4_ = auStack_120._0_4_;
					WStack_78.deny = pSVar3;
					auStack_120 = auVar2;
					System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.set_Item(pSVar6,a,&WStack_78,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_set_Item__);
				}
			} while( true );
		}
		goto LAB_02ab1f80;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_02ab1f3c:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02ab1f70;
			}
		}
		LAB_02ab1f54:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_02ab1f70:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		method_00 = extraout_x1_03;
		LAB_02ab1f80:
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_04;
		}
		bVar5 = Wardraft_Player_HubVerdicts.SameAs(pSVar6, method_00);
		if (!bVar5) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Player_HubVerdicts.hub;
			System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.GetEnumerator(auStack_120, pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_GetEnumerator__);
			SStack_c0._version = (undefined4)uStack_118;
			SStack_c0._index = uStack_118._4_4_;
			SStack_c0._dictionary = auStack_120;
			SStack_c0._current.value = pSStack_108;
			SStack_c0._current.key = &pSStack_110.obj;
			pSStack_98 = pSStack_f8;
			SStack_c0._32_8_ = uStack_100;
			uStack_90 = uStack_f0;
			while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<object,_HubVerdicts_Entry>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_HubVerdicts_Entry>_MoveNext__), key = SStack_c0._current.key, bVar5) {
				uStack_d8 = SStack_c0._32_8_;
				pSStack_e0 = SStack_c0._current.value;
				pSStack_d0 = pSStack_98;
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 =  Wardraft_Player_HubVerdicts.hub;
				uStack_118 = uStack_d8;
				auStack_120 = (undefined1  [8])pSStack_e0;
				pSStack_110 = pSStack_d0;
				System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.set_Item(pSVar6,key,auStack_120,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_set_Item__);
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_HubVerdicts_Entry>.Dispose(&SStack_c0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_HubVerdicts_Entry>_Dispose__);
			pWVar10 = Wardraft_Player_HubVerdicts_TypeInfo;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				pWVar10 = func_0x02600b6c();
			}
			Wardraft_Player_HubVerdicts.Bump(pWVar10);
		}
		return;
	}

	private static bool SameAs(Dictionary<string, HubVerdicts.Entry> next)
	{
		Il2CppObject *key;
		byte bVar1;
		long lVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		uint uVar7;
		uint uVar8;
		ulong uVar9;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;
		long lStack_a8;
		undefined8 uStack_a0;
		Wardraft_Player_HubVerdicts_Entry_o WStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_80;
		long lStack_58;
		undefined8 uStack_50;

		uStack_50 = 0;
		WStack_98.id = 0x0;
		WStack_98.ban = false;
		WStack_98._9_7_ = 0;
		SStack_80._current.value = 0x0;
		SStack_80._current.key = 0x0;
		lStack_58 = 0;
		SStack_80._getEnumeratorRetType = 0;
		SStack_80._36_4_ = 0;
		SStack_80._version = 0;
		SStack_80._index = 0;
		SStack_80._dictionary = 0x0;
		WStack_98.deny = 0x0;
		if (next != null) {
			iVar4 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Count(next,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Count__);
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			pSVar6 =  Wardraft_Player_HubVerdicts.hub;
			if (pSVar6 != null) {
				iVar5 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Count(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Count__);
				if (iVar4 == iVar5) {
					System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.GetEnumerator(&SStack_d0,next,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_GetEnumerator__);
					SStack_80._version = SStack_d0._version;
					SStack_80._index = SStack_d0._index;
					SStack_80._dictionary = SStack_d0._dictionary;
					SStack_80._current.value = SStack_d0._current.value;
					SStack_80._current.key = SStack_d0._current.key;
					lStack_58 = lStack_a8;
					SStack_80._getEnumeratorRetType = SStack_d0._getEnumeratorRetType;
					SStack_80._36_4_ = SStack_d0._36_4_;
					uStack_50 = uStack_a0;
					while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<object,_HubVerdicts_Entry>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_HubVerdicts_Entry>_MoveNext__), lVar2 = lStack_58, key = SStack_80._current.key, bVar3) {
						bVar1 = (byte)SStack_80._getEnumeratorRetType;
						if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 =  Wardraft_Player_HubVerdicts.hub;
						bVar3 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.TryGetValue(pSVar6,key,&WStack_98,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_TryGetValue__);
						if ((!bVar3) || (((WStack_98.ban ^ bVar1) & 1) != 0)) {
		LAB_02ab2458:
							iVar4 = 7;
							goto LAB_02ab245c;
						}
						if (WStack_98.deny == null) {
							uVar7 = 0;
							if (lVar2 == 0) goto LAB_02ab23e0;
		LAB_02ab23d0:
							uVar8 = *(uint *)(lVar2 + 0x18);
						}
						else {
							uVar7 = (uint)(WStack_98.deny).Length;
							if (lVar2 != 0) goto LAB_02ab23d0;
		LAB_02ab23e0:
							uVar8 = 0;
						}
						if (uVar7 != uVar8) goto LAB_02ab2458;
						if (0 < (int)uVar7) {
							if (WStack_98.deny == null) {
		LAB_02ab244c:
								ThrowNullReferenceException();
							}
							uVar9 = 0;
							while( true ) {
								bVar3 = System_String.op_Inequality((WStack_98.deny)[uVar9], *(System_String_o **)(lVar2 + 0x20 + uVar9 * 8));
								if (bVar3) goto LAB_02ab2458;
								uVar9 = uVar9 + 1;
								if (uVar7 == uVar9) break;
								if (WStack_98.deny == null) goto LAB_02ab244c;
							}
						}
					}
					iVar4 = 0x10;
		LAB_02ab245c:
					System_Collections_Generic_Dictionary_Enumerator<object,_HubVerdicts_Entry>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_HubVerdicts_Entry>_Dispose__);
					bVar3 = iVar4 != 7;
				}
				else {
					bVar3 = false;
				}
				return bVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool ApplyRelay(int authority, IList<string> ids)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Player_HubVerdicts_c *method_00;
		System_String_o *b;
		System_Collections_Generic_HashSet_object__o *this;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		System_String_o *value;
		System_Collections_Generic_HashSet_object__o *pSVar7;
		MethodInfo *method_01;
		System_Collections_Generic_IList_string__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			iVar1 = Wardraft_Player_HubVerdicts._HubState_k__BackingField;
			method_00 = Wardraft_Player_HubVerdicts_TypeInfo;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
		}
		else {
			iVar1 = Wardraft_Player_HubVerdicts._HubState_k__BackingField;
			method_00 = Wardraft_Player_HubVerdicts_TypeInfo;
		}
		if (iVar1 == 1) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Player_HubVerdicts._RelaysIgnored_k__BackingField;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_HubVerdicts._RelaysIgnored_k__BackingField = iVar1 + 1;
			return false;
		}
		b = Wardraft_Player_HubVerdicts.Me(method_00);
		this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(this,Method_System_Collections_Generic_HashSet<string>__ctor__);
		if (ids != null) {
			pSVar8 = ids.klass;
			uVar2._0_1_ = (pSVar8._2).rank;
			uVar2._1_1_ = (pSVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar2;
			if (uVar10 != 0) {
				piVar11 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<string>_TypeInfo) {
						pVVar4 = pSVar8.vtable + *piVar11;
						goto LAB_02ab277c;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(ids,System_Collections_Generic_IEnumerable<string>_TypeInfo,0);
		LAB_02ab277c:
			plVar5 = (long *)(*pVVar4.methodPtr)(ids,pVVar4.method);
			do {
				lVar9 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02ab27f4;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02ab27f4:
				uVar10 = (*(code *)*puVar6)(plVar5,puVar6[1]);
				if ((uVar10 & 1) == 0) {
					if (plVar5 == (long *)0x0) break;
					lVar9 = *plVar5;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 == 0) goto LAB_02ab28dc;
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					goto LAB_02ab28c4;
				}
				lVar9 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02ab2850;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_Generic_IEnumerator<string>_TypeInfo,0);
		LAB_02ab2850:
				value = (*(code *)*puVar6)(plVar5,puVar6[1]);
				bVar3 = System_String.IsNullOrEmpty(value);
				if ((!bVar3) && (bVar3 = System_String.op_Inequality(value,b), bVar3)) {
					System_Collections_Generic_HashSet<object>.Add(this,value, Method_System_Collections_Generic_HashSet<string>_Add__);
				}
			} while( true );
		}
		goto LAB_02ab2914;
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
		LAB_02ab28c4:
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_02ab28f8;
			}
		}
		LAB_02ab28dc:
		puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02ab28f8:
		(*(code *)*puVar6)(plVar5,puVar6[1]);
		LAB_02ab2914:
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		if (Wardraft_Player_HubVerdicts.relayFrom == authority) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			if (this == null) goto LAB_02ab29f8;
			bVar3 = System_Collections_Generic_HashSet<object>.SetEquals(this, Wardraft_Player_HubVerdicts.relayed,  Method_System_Collections_Generic_HashSet<string>_SetEquals__);
			if (bVar3) {
				return true;
			}
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		pSVar7 =  Wardraft_Player_HubVerdicts.relayed;
		Wardraft_Player_HubVerdicts.relayFrom = authority;
		if (pSVar7 != null) {
			System_Collections_Generic_HashSet<object>.Clear(pSVar7, Method_System_Collections_Generic_HashSet<string>_Clear__);
			pSVar7 =  Wardraft_Player_HubVerdicts.relayed;
			if (pSVar7 != null) {
				System_Collections_Generic_HashSet<object>.UnionWith(pSVar7,this, Method_System_Collections_Generic_HashSet<string>_UnionWith__);
				Wardraft_Player_HubVerdicts.Bump(method_01);
				return true;
			}
		}
		LAB_02ab29f8:
		ThrowNullReferenceException();
	}

	public static void DropRelay()
	{
		int iVar1;
		System_Action_o *pSVar2;
		long lVar3;
		undefined8 *puVar4;
		System_Collections_Generic_HashSet_object__o *this;
		ulong uVar5;
		Wardraft_Player_HubVerdicts_StaticFields *pWVar6;
		ulong uVar7;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
		if (pWVar6.relayFrom == 0) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
			}
			if (pWVar6.relayed == null) goto LAB_02ab2ba4;
			if (pWVar6.relayed._count == 0) {
				return;
			}
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Player_HubVerdicts.relayed;
		Wardraft_Player_HubVerdicts.relayFrom = 0;
		if (this != null) {
			System_Collections_Generic_HashSet<object>.Clear(this, Method_System_Collections_Generic_HashSet<string>_Clear__);
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Player_HubVerdicts._Version_k__BackingField;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Player_HubVerdicts.Changed;
			Wardraft_Player_HubVerdicts._Version_k__BackingField = iVar1 + 1;
			if (pSVar2 != null) {
				lVar3 = (*(pSVar2.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar2,(pSVar2.klass.vtable)._9_GetInvocationList.method);
				if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
					uVar7 = 0;
					uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
					do {
						puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar7 * 8);
						if (*puVar4 != System_Action_TypeInfo) {
							ThrowInvalidCastException();
						}
						(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
						uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)*(uint *)(lVar3 + 0x18));
				}
			}
			return;
		}
		LAB_02ab2ba4:
		ThrowNullReferenceException();
	}

	public static bool BannedByHub(string id)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Wardraft_Player_HubVerdicts_Entry_o WStack_38;

		WStack_38.id = 0x0;
		WStack_38.ban = false;
		WStack_38._9_7_ = 0;
		WStack_38.deny = 0x0;
		bVar1 = System_String.IsNullOrEmpty(id);
		if (!bVar1) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Player_HubVerdicts.hub;
			bVar1 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.TryGetValue(this,id,&WStack_38,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_TryGetValue__);
			if (bVar1) {
				return (bool)(WStack_38.ban & 1);
			}
		}
		return false;
	}

	public static bool BannedByRelay(string id)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_HashSet_string__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar16;
		uint uVar17;
		int iVar18;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo,method);
		}
		if ((Wardraft_Player_HubVerdicts._HubState_k__BackingField != 0) || (bVar4 = System_String.IsNullOrEmpty(id), bVar4)) {
			return false;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar6 = Wardraft_Player_HubVerdicts.relayed;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_0469ccb8(pSVar6,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar18 = 0;
			if (uVar17 != 0) {
				iVar18 = iVar5 / (int)uVar17;
			}
			uVar2 = iVar5 - iVar18 * uVar17;
			if (uVar17 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar2] - 1;
			if (-1 < (int)uVar17) {
				pSVar16 = pSVar6._slots;
				if (pSVar16 == null) goto LAB_04698560;
				uVar10 = pSVar16.Length;
				iVar18 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					if (pSVar16[uVar17].hashCode == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_04698560;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar15 = pSVar16[uVar17].value;
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar1._0_1_ = (pSVar11._2).rank;
						uVar1._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar1;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_046984bc;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_046984bc:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,pIVar15,id,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar16.Length;
					}
					if ((int)(uint)uVar10 <= iVar18) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar3);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					uVar17 = pSVar16[uVar17].next;
					iVar18 = iVar18 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}

	public static bool Banned(string id)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_HashSet_string__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar16;
		uint uVar17;
		int iVar18;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar4 = Wardraft_Player_HubVerdicts.BannedByHub(id,method);
		if (bVar4) {
			return true;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts._HubState_k__BackingField != 0) || (bVar4 = System_String.IsNullOrEmpty(id), bVar4)) {
			return false;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar6 = Wardraft_Player_HubVerdicts.relayed;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_0469ccb8(pSVar6,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar18 = 0;
			if (uVar17 != 0) {
				iVar18 = iVar5 / (int)uVar17;
			}
			uVar2 = iVar5 - iVar18 * uVar17;
			if (uVar17 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar2] - 1;
			if (-1 < (int)uVar17) {
				pSVar16 = pSVar6._slots;
				if (pSVar16 == null) goto LAB_04698560;
				uVar10 = pSVar16.Length;
				iVar18 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					if (pSVar16[uVar17].hashCode == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_04698560;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar15 = pSVar16[uVar17].value;
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar1._0_1_ = (pSVar11._2).rank;
						uVar1._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar1;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_046984bc;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_046984bc:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,pIVar15,id,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar16.Length;
					}
					if ((int)(uint)uVar10 <= iVar18) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar3);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					uVar17 = pSVar16[uVar17].next;
					iVar18 = iVar18 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}

	public static bool get_AnyBan()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Player_HubVerdicts_StaticFields *pWVar2;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_50;
		ulong uStack_38;
		undefined8 uStack_30;

		uStack_30 = 0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._dictionary = 0x0;
		uStack_38 = 0;
		SStack_50._currentValue = 0x0;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Player_HubVerdicts.hub;
		if ((this != null) && (__this_00 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Values(this, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Values__), __this_00 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<object,_HubVerdicts_Entry>.GetEnumerator(&SStack_50,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<string,_HubVerdicts_Entry>_GetEnumerator__);
			while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_HubVerdicts_Entry>.MoveNext(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_HubVerdicts_Entry>_MoveNext__), bVar1) {
				if ((uStack_38 & 1) != 0) {
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_HubVerdicts_Entry>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_HubVerdicts_Entry>_Dispose__);
					return true;
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_HubVerdicts_Entry>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_HubVerdicts_Entry>_Dispose__);
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
			if (pWVar2._HubState_k__BackingField != 0) {
				return false;
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
			}
			if (pWVar2.relayed != null) {
				return 0 < pWVar2.relayed._count;
			}
		}
		ThrowNullReferenceException();
	}

	public static string[] Denied(string id)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		long lVar3;
		Wardraft_Player_HubVerdicts_Entry_o WStack_38;

		WStack_38.id = 0x0;
		WStack_38.ban = false;
		WStack_38._9_7_ = 0;
		WStack_38.deny = 0x0;
		bVar2 = System_String.IsNullOrEmpty(id);
		if (!bVar2) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Player_HubVerdicts.hub;
			bVar2 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.TryGetValue(this,id,&WStack_38,  Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_TryGetValue__);
			if ((bVar2) && (WStack_38.deny != null)) {
				return WStack_38.deny;
			}
		}
		pMVar1 = Method_System_Array_Empty<string>__;
		lVar3 = *(long *)(Method_System_Array_Empty<string>__ + 0x38);
		if (lVar3 == 0) {
			func_0x025e3510(Method_System_Array_Empty<string>__);
			lVar3 = *(long *)(pMVar1 + 0x38);
		}
		lVar3 = *(long *)(lVar3 + 0x10);
		if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
			lVar3 = func_0x025e34b4();
		}
		if (*(int *)(lVar3 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar3 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x10);
		if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
			lVar3 = func_0x025e34b4();
		}
		return **(undefined8 **)(lVar3 + 0xb8);
	}

	public static void HubBans(List<string> into)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_Comparison_T__o *__this_01;
		System_String_array *pSVar4;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_70;
		ulong uStack_58;
		undefined8 uStack_50;

		uStack_50 = 0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._dictionary = 0x0;
		uStack_58 = 0;
		SStack_70._currentValue = 0x0;
		if (into != null) {
			length = into._size;
			into._size = 0;
			into._version = into._version + 1;
			if (0 < length) {
				System_Array.Clear(into._items,0,length);
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Player_HubVerdicts.hub;
			if ((this != null) && (__this_00 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Values(this, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Values__), __this_00 != null)) {
				System_Collections_Generic_Dictionary_ValueCollection<object,_HubVerdicts_Entry>.GetEnumerator(&SStack_70,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<string,_HubVerdicts_Entry>_GetEnumerator__);
				while( true ) {
					do {
						bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_HubVerdicts_Entry>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_HubVerdicts_Entry>_MoveNext__);
						pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
						if (!bVar3) {
							System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_HubVerdicts_Entry>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_HubVerdicts_Entry>_Dispose__);
							__this_01 =  func_0x02600c80(System_Comparison<string>_TypeInfo);
							System_Comparison<object>.ctor(__this_01,0x0,(longlong)Method_System_String_CompareOrdinal__,null);
							System_Collections_Generic_List<object>.Sort(into,__this_01, Method_System_Collections_Generic_List<string>_Sort__);
							return;
						}
					} while ((uStack_58 & 1) == 0);
					pSVar4 = into._items;
					into._version = into._version + 1;
					if (pSVar4 == null) break;
					uVar1 = into._size;
					if (uVar1 < (uint)pSVar4.Length) {
						into._size = uVar1 + 1;
						pSVar4[(int)uVar1] = SStack_70._currentValue;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(into,SStack_70._currentValue, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		bool bVar1;
		int iVar2;
		System_Action_o *pSVar3;
		long lVar4;
		undefined8 *puVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		System_Collections_Generic_HashSet_object__o *this;
		Wardraft_Player_HubVerdicts_c *pWVar7;
		ulong uVar8;
		Wardraft_Player_HubVerdicts_StaticFields *pWVar9;
		ulong uVar10;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 =  Wardraft_Player_HubVerdicts.hub;
		if (pSVar6 == null) goto LAB_02ab35b4;
		iVar2 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Count(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Count__);
		if (0 < iVar2) goto LAB_02ab3490;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		pWVar9 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
		if (pWVar9.relayed == null) goto LAB_02ab35b4;
		if (pWVar9.relayed._count < 1) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
				pWVar9 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
			}
			if (pWVar9.relayFrom != 0) goto LAB_02ab3490;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			bVar1 = Wardraft_Player_HubVerdicts._HubState_k__BackingField == -1;
		}
		else {
		LAB_02ab3490:
			bVar1 = false;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		pSVar6 =  Wardraft_Player_HubVerdicts.hub;
		if (pSVar6 != null) {
			System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.Clear(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_Clear__);
			this =  Wardraft_Player_HubVerdicts.relayed;
			if (this != null) {
				System_Collections_Generic_HashSet<object>.Clear(this, Method_System_Collections_Generic_HashSet<string>_Clear__);
				pWVar7 = Wardraft_Player_HubVerdicts_TypeInfo;
				Wardraft_Player_HubVerdicts.relayFrom = 0;
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Player_HubVerdicts_TypeInfo;
				}
				pWVar7.static_fields._HubState_k__BackingField = -1;
				if (bVar1) {
					return;
				}
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Player_HubVerdicts._Version_k__BackingField;
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Player_HubVerdicts.Changed;
				Wardraft_Player_HubVerdicts._Version_k__BackingField = iVar2 + 1;
				if (pSVar3 != null) {
					lVar4 = (*(pSVar3.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar3,(pSVar3.klass.vtable)._9_GetInvocationList.method);
					if (0 < (int)*(ulong *)(lVar4 + 0x18)) {
						uVar10 = 0;
						uVar8 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
						do {
							puVar5 = *(undefined8 **)(lVar4 + 0x20 + uVar10 * 8);
							if (*puVar5 != System_Action_TypeInfo) {
								ThrowInvalidCastException();
							}
							(*(code *)puVar5[3])(puVar5[8],puVar5[5]);
							uVar8 = (ulong)*(uint *)(lVar4 + 0x18);
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)*(uint *)(lVar4 + 0x18));
					}
				}
				return;
			}
		}
		LAB_02ab35b4:
		ThrowNullReferenceException();
	}

	private static void Bump()
	{
		int iVar1;
		System_Action_o *pSVar2;
		long lVar3;
		undefined8 *puVar4;
		ulong uVar5;
		ulong uVar6;

		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_HubVerdicts._Version_k__BackingField;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Player_HubVerdicts.Changed;
		Wardraft_Player_HubVerdicts._Version_k__BackingField = iVar1 + 1;
		if (pSVar2 != null) {
			lVar3 = (*(pSVar2.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar2,(pSVar2.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
				uVar6 = 0;
				uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
				do {
					puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar6 * 8);
					if (*puVar4 != System_Action_TypeInfo) {
						ThrowInvalidCastException();
					}
					(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
					uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)*(uint *)(lVar3 + 0x18));
			}
		}
		return;
	}

	private static void .cctor()
	{
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Collections_Generic_HashSet_string__o **ppSVar1;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.ctor(this, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>__ctor__);
		Wardraft_Player_HubVerdicts.hub = this;
		func_0x026009b8(Wardraft_Player_HubVerdicts_TypeInfo.static_fields,this);
		__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(__this_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
		ppSVar1 = &Wardraft_Player_HubVerdicts.relayed;
		*ppSVar1 = __this_00;
		func_0x026009b8(ppSVar1,__this_00);
		Wardraft_Player_HubVerdicts._HubState_k__BackingField = -1;
		return;
	}
}

