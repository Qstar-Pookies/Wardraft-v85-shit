// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct Achievements.Def // TypeDefIndex: 1932
{
	// Fields
	public string id; // 0x0
	public string name; // 0x8
	public string line; // 0x10
	public int goal; // 0x18
	public string key; // 0x20
}

// Namespace: Wardraft.Arsenal
public static class Achievements // TypeDefIndex: 1933
{
	// Fields
	public const string Headshot = "badge_hs";
	public const string Victory = "badge_win";
	public const string Yukon = "badge_yk";
	public const string KHeadshots = "wd_ach_hs";
	public const string KWins = "wd_ach_win";
	public const string KYukon = "wd_ach_yk";
	public const string KClaimed = "wd_ach_claimed";
	public const string KKeys = "wd_ach_keys";
	public static readonly Achievements.Def[] All; // 0x0
	[CompilerGenerated]
	private static Action Changed; // 0x8
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x10
	private static HashSet<string> claimed; // 0x18

	// Properties
	public static int Version { get; set; }
	private static HashSet<string> Claimed { get; }

	// Methods

	public static bool IsBadge(string id)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		int iVar3;
		ulong uVar4;
		Wardraft_Arsenal_Achievements_Def_array *pWVar5;
		bool bVar6;
		ulong uVar7;
		Wardraft_Arsenal_Achievements_Def_array *pWVar8;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		pWVar5 = Wardraft_Arsenal_Achievements.All;
		iVar3 = (int)*(ulong *)(pWVar5 + 0x18);
		bVar6 = 0 < iVar3;
		if (0 < iVar3) {
			uVar7 = 0;
			uVar4 = *(ulong *)(pWVar5 + 0x18) & 0xffffffff;
			pWVar8 = pWVar5 + 0x20;
			do {
				bVar2 = System_String.op_Equality(*(System_String_o **)pWVar8,id);
				if (bVar2) {
					return bVar6;
				}
				uVar1 = *(uint *)(pWVar5 + 0x18);
				uVar4 = (ulong)uVar1;
				uVar7 = uVar7 + 1;
				pWVar8 = pWVar8 + 0x28;
				bVar6 = (long)uVar7 < (long)(int)uVar1;
			} while ((long)uVar7 < (long)(int)uVar1);
		}
		return bVar6;
	}

	public static Nullable<Achievements.Def> Find(string id)
	{
		Wardraft_Arsenal_Achievements_Def_array *pWVar1;
		MethodInfo *method_00;
		bool bVar2;
		MethodInfo *extraout_x1;
		ulong uVar3;
		System_String_o *a;
		Wardraft_Arsenal_Achievements_Def_array *pWVar4;
		ulong uVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		Wardraft_Arsenal_Achievements_Def_o WStack_68;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		pWVar4 = Wardraft_Arsenal_Achievements.All;
		if (0 < (int)*(ulong *)(pWVar4 + 0x18)) {
			uVar5 = 0;
			uVar3 = *(ulong *)(pWVar4 + 0x18) & 0xffffffff;
			pWVar1 = pWVar4;
			do {
				a = *(System_String_o **)(pWVar1 + 0x20);
				pSVar9 = *(System_String_o **)(pWVar1 + 0x30);
				pSVar8 = *(System_String_o **)(pWVar1 + 0x28);
				pSVar7 = *(System_String_o **)(pWVar1 + 0x40);
				uVar6 = *(undefined8 *)(pWVar1 + 0x38);
				bVar2 = System_String.op_Equality(a,id);
				method_00 = Method_System_Nullable<Achievements_Def>__ctor__;
				if (bVar2) {
					(__return_storage_ptr__.value).line = 0x0;
					(__return_storage_ptr__.value).name = 0x0;
					(__return_storage_ptr__.value).key = 0x0;
					*(undefined8 *)&(__return_storage_ptr__.value).goal = 0;
					(__return_storage_ptr__.value).id = 0x0;
					*(undefined8 *)__return_storage_ptr__ = 0;
					WStack_68.id = a;
					WStack_68.name = pSVar8;
					WStack_68.line = pSVar9;
					WStack_68._24_8_ = uVar6;
					WStack_68.key = pSVar7;
					System_Nullable<Achievements_Def>.ctor(__return_storage_ptr__,&WStack_68,method_00);
					return;
				}
				uVar3 = (ulong)*(uint *)(pWVar4 + 0x18);
				uVar5 = uVar5 + 1;
				pWVar1 = pWVar1 + 0x28;
			} while ((long)uVar5 < (long)(int)*(uint *)(pWVar4 + 0x18));
		}
		(__return_storage_ptr__.value).line = 0x0;
		(__return_storage_ptr__.value).name = 0x0;
		(__return_storage_ptr__.value).key = 0x0;
		*(undefined8 *)&(__return_storage_ptr__.value).goal = 0;
		(__return_storage_ptr__.value).id = 0x0;
		*(undefined8 *)__return_storage_ptr__ = 0;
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

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		a = Wardraft_Arsenal_Achievements.Changed;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_Achievements.Changed,pSVar2, a);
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

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		source = Wardraft_Arsenal_Achievements.Changed;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_Achievements.Changed,pSVar2, source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Achievements._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		Wardraft_Arsenal_Achievements._Version_k__BackingField = value;
		return;
	}

	public static int Progress(string id)
	{
		System_String_o *pSVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined1 auStack_80 [40];
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;
		System_String_o *pSStack_40;
		System_String_o *pSStack_38;
		System_String_o *pSStack_30;
		System_String_o *pSStack_28;

		pSStack_38 = 0x0;
		pSStack_40 = 0x0;
		pSStack_28 = 0x0;
		pSStack_30 = 0x0;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_80,id,method);
		pSStack_48 = auStack_80._8_8_;
		pSStack_50 = auStack_80._0_8_;
		pSVar1 = pSStack_50;
		pSStack_38 = auStack_80._24_8_;
		pSStack_40 = auStack_80._16_8_;
		pSStack_50._0_1_ = SUB81(auStack_80._0_8_,0);
		pSStack_28 = pSStack_58;
		pSStack_30 = auStack_80._32_8_;
		if (pSStack_50._0_1_ == false) {
			uVar2 = 0;
		}
		else {
			pSStack_50 = pSVar1;
			System_Nullable<Achievements_Def>.get_Value(auStack_80, &pSStack_50, Method_System_Nullable<Achievements_Def>_get_Value__);
			uVar2 = UnityEngine_PlayerPrefs.GetInt(auStack_80._32_8_,0);
			uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		}
		return uVar2;
	}

	public static float Fraction(string id)
	{
		System_String_o *pSVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		float fVar3;
		float fVar4;
		undefined1 auStack_90 [40];
		System_String_o *pSStack_68;
		System_String_o *pSStack_60;
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;
		System_String_o *pSStack_40;
		System_String_o *pSStack_38;

		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		pSStack_38 = 0x0;
		pSStack_40 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_90,id,method);
		pSStack_58 = auStack_90._8_8_;
		pSStack_60 = auStack_90._0_8_;
		pSVar1 = pSStack_60;
		pSStack_50 = auStack_90._16_8_;
		pSStack_60._0_1_ = SUB81(auStack_90._0_8_,0);
		pSStack_38 = pSStack_68;
		pSStack_40 = auStack_90._32_8_;
		fVar4 = 0.0;
		if (pSStack_60._0_1_ != false) {
			method_00 = extraout_x1_01;
			pSStack_60 = pSVar1;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			iVar2 = Wardraft_Arsenal_Achievements.Progress(id,method_00);
			System_Nullable<Achievements_Def>.get_Value(auStack_90, &pSStack_60, Method_System_Nullable<Achievements_Def>_get_Value__);
			if ((int)auStack_90._24_4_ < 2) {
				auStack_90._24_4_ = 1;
			}
			fVar3 = (float)iVar2 / (float)(int)auStack_90._24_4_;
			fVar4 = 0.0;
			if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
				fVar4 = 1.0;
			}
		}
		return fVar4;
	}

	public static bool Complete(string id)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		undefined1 auStack_80 [40];
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;
		System_String_o *pSStack_40;
		System_String_o *pSStack_38;
		System_String_o *pSStack_30;
		System_String_o *pSStack_28;

		pSStack_38 = 0x0;
		pSStack_40 = 0x0;
		pSStack_28 = 0x0;
		pSStack_30 = 0x0;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_80,id,method);
		pSStack_48 = auStack_80._8_8_;
		pSStack_50 = auStack_80._0_8_;
		pSVar1 = pSStack_50;
		pSStack_40 = auStack_80._16_8_;
		pSStack_50._0_1_ = SUB81(auStack_80._0_8_,0);
		pSStack_28 = pSStack_58;
		pSStack_30 = auStack_80._32_8_;
		if (pSStack_50._0_1_ == false) {
			bVar2 = false;
		}
		else {
			method_00 = extraout_x1_01;
			pSStack_50 = pSVar1;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			iVar3 = Wardraft_Arsenal_Achievements.Progress(id,method_00);
			System_Nullable<Achievements_Def>.get_Value(auStack_80, &pSStack_50, Method_System_Nullable<Achievements_Def>_get_Value__);
			bVar2 = (int)auStack_80._24_4_ <= iVar3;
		}
		return bVar2;
	}

	private static HashSet<string> get_Claimed()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_HashSet_object__o *pSVar4;
		System_Collections_Generic_HashSet_string__o **ppSVar5;
		System_String_o *pSVar6;
		System_String_array *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		ulong uVar9;
		ulong uVar10;
		System_String_array *pSVar8;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Achievements.claimed == null) {
			pSVar4 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(pSVar4, Method_System_Collections_Generic_HashSet<string>__ctor__);
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar5 = &Wardraft_Arsenal_Achievements.claimed;
			*ppSVar5 = pSVar4;
			func_0x026009b8(ppSVar5,pSVar4);
			pSVar6 = UnityEngine_PlayerPrefs.GetString("wd_ach_claimed","");
			if ((pSVar6 == null) || (pSVar7 = System_String.Split(pSVar6,0x7c,0), pSVar7 == null)) {
		LAB_02c85494:
				ThrowNullReferenceException();
			}
			if (0 < (int)pSVar7.Length) {
				uVar10 = 0;
				uVar9 = pSVar7.Length & 0xffffffff;
				pSVar8 = pSVar7;
				method_00 = extraout_x1;
				do {
					if (uVar9 <= uVar10) {
						ThrowIndexOutOfRangeException(pSVar8);
					}
					pSVar6 = pSVar7[uVar10];
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					bVar2 = Wardraft_Arsenal_Achievements.IsBadge(pSVar6,method_00);
					bVar3 = false;
					method_00 = extraout_x1_01;
					if (bVar2) {
						if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 =  Wardraft_Arsenal_Achievements.claimed;
						if (pSVar4 == null) goto LAB_02c85494;
						bVar3 = System_Collections_Generic_HashSet<object>.Add(pSVar4,pSVar6,  Method_System_Collections_Generic_HashSet<string>_Add__);
						method_00 = extraout_x1_02;
					}
					pSVar8 = (ulong)bVar3;
					uVar1 = (uint)pSVar7.Length;
					uVar9 = (ulong)uVar1;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar1);
			}
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Achievements.claimed;
	}

	public static bool IsClaimed(string id)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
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

		bVar4 = System_String.IsNullOrEmpty(id);
		if (bVar4) {
			return false;
		}
		method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar6 = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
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

	public static bool Claim(string id)
	{
		bool bVar1;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *this;
		System_String_o *message;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar2;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar1 = Wardraft_Arsenal_Achievements.IsBadge(id,method);
		if (bVar1) {
			pMVar2 = extraout_x1_01;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar2 = extraout_x1_02;
			}
			bVar1 = Wardraft_Arsenal_Achievements.Complete(id,pMVar2);
			if (bVar1) {
				pMVar2 = extraout_x1_03;
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar2 = extraout_x1_04;
				}
				bVar1 = Wardraft_Arsenal_Achievements.IsClaimed(id,pMVar2);
				if (!bVar1) {
					method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					this = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
					if (this != null) {
						bVar1 = System_Collections_Generic_HashSet<object>.Add(this, id,  Method_System_Collections_Generic_HashSet<string>_Add__);
						Wardraft_Arsenal_Achievements.SaveClaims((ulong)bVar1);
						message = System_String.Concat("[Achievements] claimed ",id,".");
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(message);
						method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							method_01 = func_0x02600b6c();
						}
						Wardraft_Arsenal_ArsenalStore.ReloadForTests(method_01);
						return true;
					}
					ThrowNullReferenceException();
				}
			}
		}
		return false;
	}

	private static void SaveClaims()
	{
		int iVar1;
		uint uVar2;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *collection;
		System_Collections_Generic_List_object__o *this;
		System_String_o *value;
		Wardraft_Arsenal_Achievements_StaticFields *pWVar3;
		System_Action_o *pSVar4;

		method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		collection = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,collection, Method_System_Collections_Generic_List<string>__ctor__);
		if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this != null) {
			System_Collections_Generic_List<object>.Sort(this, System_StringComparer.s_ordinal, Method_System_Collections_Generic_List<string>_Sort__);
			value = System_String.Join("|", this);
			UnityEngine_PlayerPrefs.SetString("wd_ach_claimed",value);
			UnityEngine_PlayerPrefs.Save();
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Arsenal_Achievements._Version_k__BackingField + 1;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar2 = (Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished;
				pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
				pWVar3._Version_k__BackingField = iVar1;
				if (uVar2 == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
				}
			}
			else {
				pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
				pWVar3._Version_k__BackingField = iVar1;
			}
			pSVar4 = pWVar3.Changed;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool Add(string id, string onceKey)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_List_string__o *this;
		System_String_o *pSVar4;
		MethodInfo *method_01;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar5;
		System_String_array *pSVar6;
		undefined1 auStack_90 [40];
		System_String_o *pSStack_68;
		System_String_o *pSStack_60;
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;
		System_String_o *pSStack_40;
		System_String_o *pSStack_38;

		pSVar4 = onceKey;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		pSStack_38 = 0x0;
		pSStack_40 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar4 = extraout_x1_00;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_90,id,pSVar4);
		pSStack_58 = auStack_90._8_8_;
		pSStack_60 = auStack_90._0_8_;
		pSVar4 = pSStack_60;
		pSStack_48 = auStack_90._24_8_;
		pSStack_50 = auStack_90._16_8_;
		pSStack_60._0_1_ = SUB81(auStack_90._0_8_,0);
		pSStack_38 = pSStack_68;
		pSStack_40 = auStack_90._32_8_;
		if (pSStack_60._0_1_ == false) {
		LAB_02c85cac:
			bVar2 = false;
		}
		else {
			pSStack_60 = pSVar4;
			bVar2 = System_String.IsNullOrEmpty(onceKey);
			if (!bVar2) {
				method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				this = Wardraft_Arsenal_Achievements.Keys(method_00);
				pSVar4 = System_String.Concat(id,":",onceKey);
				if (this == null) {
		LAB_02c85de4:
					ThrowNullReferenceException();
				}
				bVar2 = System_Collections_Generic_List<object>.Contains(this,pSVar4,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				if (bVar2) goto LAB_02c85cac;
				pSVar6 = this._items;
				this._version = this._version + 1;
				if (pSVar6 == null) goto LAB_02c85de4;
				uVar1 = this._size;
				if (uVar1 < (uint)pSVar6.Length) {
					this._size = uVar1 + 1;
					pSVar6[(int)uVar1] = pSVar4;
					func_0x026009b8(pSVar6.m_Items + (int)uVar1,pSVar4);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(this,pSVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
				iVar3 = this._size;
				while (0x30 < iVar3) {
					System_Collections_Generic_List<object>.RemoveAt(this,0, Method_System_Collections_Generic_List<string>_RemoveAt__);
					iVar3 = this._size;
				}
				pSVar4 = System_String.Join("|", this);
				UnityEngine_PlayerPrefs.SetString("wd_ach_keys",pSVar4);
			}
			System_Nullable<Achievements_Def>.get_Value(auStack_90, &pSStack_60, Method_System_Nullable<Achievements_Def>_get_Value__);
			pMVar5 = extraout_x1_01;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_02;
			}
			iVar3 = Wardraft_Arsenal_Achievements.Progress(id,pMVar5);
			UnityEngine_PlayerPrefs.SetInt(auStack_90._32_8_,iVar3 + 1);
			UnityEngine_PlayerPrefs.Save();
			Wardraft_Arsenal_Achievements.Bump(method_01);
			bVar2 = true;
		}
		return bVar2;
	}

	private static List<string> Keys()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_string__o *this;
		System_String_o *pSVar3;
		System_String_array *pSVar4;
		System_String_array *pSVar5;
		uint uVar6;

		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<string>__ctor__);
		pSVar3 = UnityEngine_PlayerPrefs.GetString("wd_ach_keys","");
		if ((pSVar3 != null) && (pSVar4 = System_String.Split(pSVar3,0x7c,0), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar3 = pSVar4[(int)uVar6];
					if (pSVar3 == null) goto LAB_02c85f58;
					if (0 < pSVar3._stringLength) {
						if (this == null) goto LAB_02c85f58;
						pSVar5 = this._items;
						this._version = this._version + 1;
						if (pSVar5 == null) goto LAB_02c85f58;
						uVar1 = this._size;
						if (uVar1 < (uint)pSVar5.Length) {
							this._size = uVar1 + 1;
							pSVar5[(int)uVar1] = pSVar3;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(this,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
			return this;
		}
		LAB_02c85f58:
		ThrowNullReferenceException();
	}

	private static void Bump()
	{
		int iVar1;
		uint uVar2;
		Wardraft_Arsenal_Achievements_StaticFields *pWVar3;
		System_Action_o *pSVar4;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_Achievements._Version_k__BackingField + 1;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = (Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished;
			pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			pWVar3._Version_k__BackingField = iVar1;
			if (uVar2 == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			}
		}
		else {
			pWVar3 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			pWVar3._Version_k__BackingField = iVar1;
		}
		pSVar4 = pWVar3.Changed;
		if (pSVar4 != null) {
			(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
		}
		return;
	}

	public static void Reload()
	{
		int iVar1;
		uint uVar2;
		System_Collections_Generic_HashSet_string__o **ppSVar3;
		Wardraft_Arsenal_Achievements_StaticFields *pWVar4;
		System_Action_o *pSVar5;

		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_Arsenal_Achievements.claimed;
		*ppSVar3 = 0x0;
		func_0x026009b8(ppSVar3,0);
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_Achievements._Version_k__BackingField + 1;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = (Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished;
			pWVar4 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			pWVar4._Version_k__BackingField = iVar1;
			if (uVar2 == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			}
		}
		else {
			pWVar4 = Wardraft_Arsenal_Achievements_TypeInfo.static_fields;
			pWVar4._Version_k__BackingField = iVar1;
		}
		pSVar5 = pWVar4.Changed;
		if (pSVar5 != null) {
			(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Arsenal_Achievements_Def_array *pWVar1;
		System_String_o *pSStack_88;
		System_String_o *pSStack_80;
		System_String_o *pSStack_78;
		undefined8 uStack_70;
		System_String_o *pSStack_68;

		pWVar1 =  func_0x02600adc(Wardraft_Arsenal_Achievements_Def___TypeInfo,3);
		pSStack_88 = "badge_hs";
		pSStack_78 = 0x0;
		pSStack_80 = 0x0;
		pSStack_68 = 0x0;
		uStack_70 = 0;
		func_0x026009b8(&pSStack_88);
		pSStack_80 = "HEADSHOT";
		func_0x026009b8(&pSStack_80);
		pSStack_78 = "Get 100 headshot kills";
		func_0x026009b8(&pSStack_78);
		pSStack_68 = "wd_ach_hs";
		uStack_70 = CONCAT44(uStack_70._4_4_,100);
		func_0x026009b8(&pSStack_68);
		if (pWVar1 != null) {
			if (*(int *)(pWVar1 + 0x18) != 0) {
				*(System_String_o **)(pWVar1 + 0x40) = pSStack_68;
				*(System_String_o **)(pWVar1 + 0x28) = pSStack_80;
				*(System_String_o **)(pWVar1 + 0x20) = pSStack_88;
				*(undefined8 *)(pWVar1 + 0x38) = uStack_70;
				*(System_String_o **)(pWVar1 + 0x30) = pSStack_78;
				func_0x026009b8(pWVar1 + 0x20,0);
				pSStack_88 = "badge_win";
				pSStack_68 = 0x0;
				uStack_70 = 0;
				pSStack_78 = 0x0;
				pSStack_80 = 0x0;
				func_0x026009b8(&pSStack_88);
				pSStack_80 = "VICTORY";
				func_0x026009b8(&pSStack_80);
				pSStack_78 = "Finish #1 in 10 public matches";
				func_0x026009b8(&pSStack_78);
				pSStack_68 = "wd_ach_win";
				uStack_70 = CONCAT44(uStack_70._4_4_,10);
				func_0x026009b8(&pSStack_68);
				if (1 < *(uint *)(pWVar1 + 0x18)) {
					*(System_String_o **)(pWVar1 + 0x68) = pSStack_68;
					*(undefined8 *)(pWVar1 + 0x60) = uStack_70;
					*(System_String_o **)(pWVar1 + 0x58) = pSStack_78;
					*(System_String_o **)(pWVar1 + 0x50) = pSStack_80;
					*(System_String_o **)(pWVar1 + 0x48) = pSStack_88;
					func_0x026009b8(pWVar1 + 0x48,0);
					pSStack_88 = "badge_yk";
					pSStack_68 = 0x0;
					uStack_70 = 0;
					pSStack_78 = 0x0;
					pSStack_80 = 0x0;
					func_0x026009b8(&pSStack_88);
					pSStack_80 = "WINTER";
					func_0x026009b8(&pSStack_80);
					pSStack_78 = "Play 500 matches on WINTER";
					func_0x026009b8(&pSStack_78);
					pSStack_68 = "wd_ach_yk";
					uStack_70 = CONCAT44(uStack_70._4_4_,500);
					func_0x026009b8(&pSStack_68);
					if (2 < *(uint *)(pWVar1 + 0x18)) {
						*(System_String_o **)(pWVar1 + 0x90) = pSStack_68;
						*(System_String_o **)(pWVar1 + 0x78) = pSStack_80;
						*(System_String_o **)(pWVar1 + 0x70) = pSStack_88;
						*(undefined8 *)(pWVar1 + 0x88) = uStack_70;
						*(System_String_o **)(pWVar1 + 0x80) = pSStack_78;
						func_0x026009b8(pWVar1 + 0x70,0);
						Wardraft_Arsenal_Achievements.All = pWVar1;
						func_0x026009b8(Wardraft_Arsenal_Achievements_TypeInfo.static_fields,pWVar1);
						return;
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

