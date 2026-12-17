// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public static class ArsenalStore // TypeDefIndex: 1938
{
	// Fields
	public const string CurrencyName = "DRAFTS";
	public const int StartingCredits = 1000;
	private const string KeyCredits = "wd_arsenal_credits";
	private const string KeyOwned = "wd_arsenal_owned";
	private const string KeyEquipped = "wd_arsenal_equipped";
	private const string KeyInit = "wd_arsenal_init";
	private static bool loaded; // 0x0
	private static int credits; // 0x4
	private static readonly List<string> owned; // 0x8
	private static readonly Dictionary<string, string> equipped; // 0x10
	[CompilerGenerated]
	private static Action Changed; // 0x18
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x20

	// Properties
	public static int Version { get; set; }
	public static int Credits { get; }
	public static IReadOnlyList<string> Owned { get; }
	public static IEnumerable<KeyValuePair<string, string>> EquippedSlots { get; }

	// Methods

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		a = Wardraft_Arsenal_ArsenalStore.Changed;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_ArsenalStore.Changed,pSVar2, a);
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

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		source = Wardraft_Arsenal_ArsenalStore.Changed;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_ArsenalStore.Changed,pSVar2, source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_ArsenalStore._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore._Version_k__BackingField = value;
		return;
	}

	public static int get_Credits()
	{
		Wardraft_Arsenal_ArsenalStore_c *method_00;

		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		return Wardraft_Arsenal_ArsenalStore.credits;
	}

	public static IReadOnlyList<string> get_Owned()
	{
		Wardraft_Arsenal_ArsenalStore_c *method_00;

		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		return  Wardraft_Arsenal_ArsenalStore.owned;
	}

	public static bool IsFree(string id)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		MethodInfo *extraout_x1;
		System_String_o *pSVar8;
		long lVar9;

		if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Cosmetics_PlayerColors_TypeInfo,method);
		}
		bVar3 = System_String.op_Equality(id,Wardraft_Cosmetics_PlayerColors.FreeMask);
		if (bVar3) {
			return true;
		}
		if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Cosmetics_PlayerColors.FreeOutfit;
		if (id == pSVar8) {
			return true;
		}
		if (id == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (id._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &id._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)id._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public static bool IsOwned(string id)
	{
		ushort uVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *pSVar5;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_List_string__o *this;
		VirtualInvokeData *pVVar6;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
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

		method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_01);
		bVar3 = System_String.IsNullOrEmpty(id);
		if (bVar3) {
			bVar3 = false;
		}
		else {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Arsenal_ArsenalStore.owned;
			bVar3 = System_Collections_Generic_List<object>.Contains(this,id,  Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar3) {
				pMVar7 = extraout_x1_00;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_01;
				}
				bVar3 = Wardraft_Arsenal_ArsenalStore.IsFree(id,pMVar7);
				if (!bVar3) {
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = System_String.IsNullOrEmpty(id);
					if (bVar3) {
						return false;
					}
					method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					pSVar5 = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
					pMVar7 = Method_System_Collections_Generic_HashSet<string>_Contains__;
					if (pSVar5._buckets != null) {
						iVar4 = FUN_0469ccb8(pSVar5,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
						pSVar9 = pSVar5._buckets;
						if (pSVar9 == null) {
		LAB_04698560:
							ThrowNullReferenceException();
						}
						uVar17 = (uint)pSVar9.Length;
						iVar18 = 0;
						if (uVar17 != 0) {
							iVar18 = iVar4 / (int)uVar17;
						}
						uVar2 = iVar4 - iVar18 * uVar17;
						if (uVar17 <= uVar2) {
		LAB_04698520:
							ThrowIndexOutOfRangeException();
						}
						uVar17 = pSVar9[(int)uVar2] - 1;
						if (-1 < (int)uVar17) {
							pSVar16 = pSVar5._slots;
							if (pSVar16 == null) goto LAB_04698560;
							uVar10 = pSVar16.Length;
							iVar18 = 0;
							do {
								if ((uint)uVar10 <= uVar17) goto LAB_04698520;
								if (pSVar16[uVar17].hashCode == iVar4) {
									pSVar14 = pSVar5._comparer;
									if (pSVar14 == null) goto LAB_04698560;
									pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x20);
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
												pVVar6 = pSVar11.vtable + *piVar13;
												goto LAB_046984bc;
											}
											uVar12 = uVar12 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar12 != 0);
									}
									pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_046984bc:
									uVar12 = (*pVVar6.methodPtr)(pSVar14,pIVar15,id,pVVar6.method);
									if ((uVar12 & 1) != 0) {
										return true;
									}
									uVar10 = pSVar16.Length;
								}
								if ((int)(uint)uVar10 <= iVar18) {
									func_0x02600a20(&System_InvalidOperationException_TypeInfo);
									__this_00 = func_0x02600c80();
									message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
									System_InvalidOperationException.ctor(__this_00,message);
									FUN_02600b5c(__this_00,pMVar7);
								}
								if ((uint)uVar10 <= uVar17) goto LAB_04698520;
								uVar17 = pSVar16[uVar17].next;
								iVar18 = iVar18 + 1;
							} while (-1 < (int)uVar17);
						}
					}
					return false;
				}
			}
			bVar3 = true;
		}
		return bVar3;
	}

	public static string SlotOf(ArsenalItemDefinition item)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		int iStack_24;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		pSVar2 = "";
		if (!bVar1) {
			iStack_24 = item.category;
			if (iStack_24 == 4) {
				pSVar2 = System_String.Concat("4:",item.gunKey);
			}
			else {
				pSVar2 = System_Int32.ToString((int)&iStack_24);
			}
		}
		return pSVar2;
	}

	public static string SlotOf(ArsenalCategory c)
	{
		System_String_o *pSVar1;
		int iStack_4;

		iStack_4 = c;
		pSVar1 = System_Int32.ToString((int)&iStack_4);
		return pSVar1;
	}

	public static string EquippedId(ArsenalCategory c)
	{
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		int iStack_24;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		iStack_24 = c;
		pSVar1 = System_Int32.ToString((int)&iStack_24);
		pSVar1 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar1,method_00);
		return pSVar1;
	}

	public static string EquippedInSlot(string slot)
	{
		bool bVar1;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		System_Collections_Generic_Dictionary_string__string__o *this;
		MethodInfo *extraout_x1;
		System_String_o *pSStack_28;

		pSStack_28 = 0x0;
		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		if (slot == null) {
			pSStack_28 = 0x0;
		}
		else {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Arsenal_ArsenalStore.equipped;
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this, slot,(Il2CppObject **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			if (!bVar1) {
				pSStack_28 = 0x0;
			}
		}
		return pSStack_28;
	}

	public static bool IsEquipped(ArsenalItemDefinition item)
	{
		ushort *puVar1;
		ushort *puVar2;
		ushort uVar3;
		uint uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *pSVar7;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_List_string__o *this;
		System_String_o *pSVar8;
		VirtualInvokeData *pVVar9;
		System_InvalidOperationException_o *__this_00;
		long lVar10;
		undefined8 uVar11;
		ulong uVar12;
		ulong uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar14;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *pSVar15;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		Il2CppClass *pIVar16;
		long lVar17;
		System_Int32_array *pSVar18;
		ulonglong uVar19;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar20;
		int *piVar21;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar22;
		Il2CppObject *pIVar23;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar24;
		uint uVar25;
		int iVar26;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(item,null);
		if (bVar5) {
			return false;
		}
		if (item.category == 2) {
			if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Cosmetics_PlayerColors.LocalOutfit();
			pSVar8 = Wardraft_Cosmetics_PlayerColors.OutfitId(iVar6);
		}
		else {
			if (item.category != 1) {
				pMVar14 = extraout_x1_02;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar14 = extraout_x1_03;
				}
				pSVar8 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar14);
				pSVar8 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar8,method_02);
				bVar5 = System_String.op_Equality(pSVar8,item.id);
				if (!bVar5) {
					return false;
				}
				pSVar8 = item.id;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					method_01 = func_0x02600b6c();
				}
				Wardraft_Arsenal_ArsenalStore.Load(method_01);
				bVar5 = System_String.IsNullOrEmpty(pSVar8);
				if (bVar5) {
					bVar5 = false;
				}
				else {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = Wardraft_Arsenal_ArsenalStore.owned;
					bVar5 = System_Collections_Generic_List<object>.Contains(this, pSVar8,  Method_System_Collections_Generic_List<string>_Contains__);
					if (!bVar5) {
						pMVar14 = extraout_x1;
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar14 = extraout_x1_00;
						}
						bVar5 = Wardraft_Arsenal_ArsenalStore.IsFree(pSVar8,pMVar14);
						if (!bVar5) {
							if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = System_String.IsNullOrEmpty(pSVar8);
							if (bVar5) {
								return false;
							}
							method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
							if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							pSVar7 = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
							pMVar14 = Method_System_Collections_Generic_HashSet<string>_Contains__;
							if (pSVar7._buckets != null) {
								iVar6 = FUN_0469ccb8(pSVar7,pSVar8, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
								pSVar18 = pSVar7._buckets;
								if (pSVar18 == null) {
		LAB_04698560:
									ThrowNullReferenceException();
								}
								uVar25 = (uint)pSVar18.Length;
								iVar26 = 0;
								if (uVar25 != 0) {
									iVar26 = iVar6 / (int)uVar25;
								}
								uVar4 = iVar6 - iVar26 * uVar25;
								if (uVar25 <= uVar4) {
		LAB_04698520:
									ThrowIndexOutOfRangeException();
								}
								uVar25 = pSVar18[(int)uVar4] - 1;
								if (-1 < (int)uVar25) {
									pSVar24 = pSVar7._slots;
									if (pSVar24 == null) goto LAB_04698560;
									uVar19 = pSVar24.Length;
									iVar26 = 0;
									do {
										if ((uint)uVar19 <= uVar25) goto LAB_04698520;
										if (pSVar24[uVar25].hashCode == iVar6) {
											pSVar22 = pSVar7._comparer;
											if (pSVar22 == null) goto LAB_04698560;
											pIVar16 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x20);
											pIVar23 = pSVar24[uVar25].value;
											if (((pIVar16._2).field_0x6d & 1) == 0) {
												pIVar16 = func_0x025e34b4(pIVar16);
											}
											pSVar20 = pSVar22.klass;
											uVar3._0_1_ = (pSVar20._2).rank;
											uVar3._1_1_ = (pSVar20._2).minimumAlignment;
											uVar12 = (ulong)uVar3;
											if (uVar12 != 0) {
												piVar21 = &((pSVar20._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == pIVar16) {
														pVVar9 = pSVar20.vtable + *piVar21;
														goto LAB_046984bc;
													}
													uVar12 = uVar12 - 1;
													piVar21 = piVar21 + 4;
												} while (uVar12 != 0);
											}
											pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar16,0);
		LAB_046984bc:
											uVar12 = (*pVVar9.methodPtr)(pSVar22,pIVar23,pSVar8,pVVar9.method);
											if ((uVar12 & 1) != 0) {
												return true;
											}
											uVar19 = pSVar24.Length;
										}
										if ((int)(uint)uVar19 <= iVar26) {
											func_0x02600a20(&System_InvalidOperationException_TypeInfo);
											__this_00 = func_0x02600c80();
											pSVar8 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
											System_InvalidOperationException.ctor(__this_00,pSVar8);
											FUN_02600b5c(__this_00,pMVar14);
										}
										if ((uint)uVar19 <= uVar25) goto LAB_04698520;
										uVar25 = pSVar24[uVar25].next;
										iVar26 = iVar26 + 1;
									} while (-1 < (int)uVar25);
								}
							}
							return false;
						}
					}
					bVar5 = true;
				}
				return bVar5;
			}
			if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Cosmetics_PlayerColors.LocalMask();
			pSVar8 = Wardraft_Cosmetics_PlayerColors.MaskId(iVar6);
		}
		pSVar15 = item.id;
		if (pSVar8 == pSVar15) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar15 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar15._stringLength) {
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar15._firstChar;
			lVar17 = (long)pSVar8._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar10 = FUN_04b9ca54(0,0,lVar17,0);
				uVar11 = FUN_04b9ca60(lVar17,0);
				uVar12 = FUN_04b9ca6c(uVar11,0);
				if (7 < uVar12) {
					lVar17 = FUN_04b9ca80(uVar11,8,0);
					while( true ) {
						uVar12 = FUN_04b9ca6c(lVar17,0);
						uVar13 = FUN_04b9ca6c(lVar10,0);
						if (uVar12 <= uVar13) {
							return *(long *)((long)puVar1 + lVar17) == *(long *)((long)puVar2 + lVar17);
						}
						uVar12 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar10), *(undefined8 *)((long)puVar2 + lVar10),0);
						if ((uVar12 & 1) != 0) break;
						lVar10 = FUN_04b9ca78(lVar10,8,0);
					}
					return false;
				}
				uVar12 = FUN_04b9ca6c(uVar11,0);
				uVar13 = FUN_04b9ca6c(lVar10,0);
				if (uVar13 < uVar12) {
					do {
						bVar5 = *(char *)((long)puVar1 + lVar10) == *(char *)((long)puVar2 + lVar10);
						if (!bVar5) {
							return bVar5;
						}
						lVar10 = FUN_04b9ca78(lVar10,1,0);
						uVar12 = FUN_04b9ca6c(uVar11,0);
						uVar13 = FUN_04b9ca6c(lVar10,0);
					} while (uVar13 < uVar12);
					return bVar5;
				}
			}
			return true;
		}
		return false;
	}

	public static IEnumerable<KeyValuePair<string, string>> get_EquippedSlots()
	{
		Wardraft_Arsenal_ArsenalStore_c *method_00;

		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		return  Wardraft_Arsenal_ArsenalStore.equipped;
	}

	public static ArsenalResult Purchase(ArsenalItemDefinition item)
	{
		ushort uVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		System_Collections_Generic_List_string__o *pSVar4;
		Wardraft_Arsenal_Economy_c *pWVar5;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x0;
		System_Action_EconomyAnswer__o *this;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		System_String_o *pSVar8;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar9;
		System_String_array *pSVar10;
		Wardraft_Arsenal_IEconomyServer_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Arsenal_IEconomyServer_o *pWVar14;

		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(item,null);
		if (bVar3) {
			return 1;
		}
		if (item != null) {
			bVar3 = System_String.IsNullOrEmpty(item.id);
			if (bVar3) {
				return 1;
			}
			if (item.forSale == false) {
				return 2;
			}
			if (item.category - 5U < 2) {
				return 6;
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar4 != null) {
				bVar3 = System_Collections_Generic_List<object>.Contains(pSVar4, item.id,  Method_System_Collections_Generic_List<string>_Contains__);
				if (bVar3) {
					return 3;
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Arsenal_ArsenalStore.credits < item.price) {
					return 4;
				}
				pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Arsenal_Economy.get_Active(pWVar5);
				if (!bVar3) {
					pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					bVar3 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar5);
					if (bVar3) {
						return 7;
					}
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
				pSVar4 = pWVar9.owned;
				pWVar9.credits = pWVar9.credits - (item.price & (item.price >> 0x1f ^ 0xffffffffU));
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar4 != null) {
					pSVar8 = item.id;
					pSVar10 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pSVar10 != null) {
						uVar2 = pSVar4._size;
						if (uVar2 < (uint)pSVar10.Length) {
							pSVar4._size = uVar2 + 1;
							pSVar10[(int)uVar2] = pSVar8;
							pMVar6 = func_0x026009b8(pSVar10.m_Items + (int)uVar2);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar4,pSVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
							pMVar6 = extraout_x0;
						}
						Wardraft_Arsenal_ArsenalStore.Save(pMVar6);
						pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							pWVar5 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Arsenal_Economy.get_Active(pWVar5);
						if (bVar3) {
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar8 = item.id;
							pWVar14 = Wardraft_Arsenal_Economy._Server_k__BackingField;
							this =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
							System_Action<EconomyAnswer>.ctor(this,0x0,(longlong)Method_Wardraft_Arsenal_Economy_Apply__, 0x0);
							if (pWVar14 == null) goto LAB_02c87868;
							pWVar11 = pWVar14.klass;
							uVar1._0_1_ = (pWVar11._2).rank;
							uVar1._1_1_ = (pWVar11._2).minimumAlignment;
							uVar12 = (ulong)uVar1;
							if (uVar12 != 0) {
								piVar13 = &((pWVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
										pVVar7 = pWVar11.vtable + *piVar13;
										goto LAB_02c8784c;
									}
									uVar12 = uVar12 - 1;
									piVar13 = piVar13 + 4;
								} while (uVar12 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Arsenal_IEconomyServer_TypeInfo,0);
		LAB_02c8784c:
							(*pVVar7.methodPtr)(pWVar14,pSVar8,this,pVVar7.method);
						}
						return 0;
					}
				}
			}
		}
		LAB_02c87868:
		ThrowNullReferenceException();
	}

	public static List<string> Grant(IEnumerable<string> ids)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Wardraft_Arsenal_ArsenalStore_c *pWVar5;
		System_Collections_Generic_List_string__o *this;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		System_String_o *value;
		System_Collections_Generic_List_string__o *pSVar9;
		MethodInfo *extraout_x1;
		System_Collections_Generic_IEnumerable_string__c *pSVar10;
		long lVar11;
		System_String_array *pSVar12;
		ulong uVar13;
		int *piVar14;

		pWVar5 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar5 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar5);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<string>__ctor__);
		if (ids == null) {
			return this;
		}
		pSVar10 = ids.klass;
		uVar1._0_1_ = (pSVar10._2).rank;
		uVar1._1_1_ = (pSVar10._2).minimumAlignment;
		uVar13 = (ulong)uVar1;
		if (uVar13 != 0) {
			piVar14 = &((pSVar10._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IEnumerable<string>_TypeInfo) {
					pVVar6 = pSVar10.vtable + *piVar14;
					goto LAB_02c87f9c;
				}
				uVar13 = uVar13 - 1;
				piVar14 = piVar14 + 4;
			} while (uVar13 != 0);
		}
		pVVar6 = (VirtualInvokeData *) func_0x025e35b8(ids,System_Collections_Generic_IEnumerable<string>_TypeInfo,0);
		LAB_02c87f9c:
		plVar7 = (long *)(*pVVar6.methodPtr)(ids,pVVar6.method);
		do {
			lVar11 = *plVar7;
			uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02c8801c;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c8801c:
			uVar13 = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((uVar13 & 1) == 0) {
				if (plVar7 == (long *)0x0) goto LAB_02c88210;
				lVar11 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar13 == 0) goto LAB_02c881e8;
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				break;
			}
			lVar11 = *plVar7;
			uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02c88078;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<string>_TypeInfo,0);
		LAB_02c88078:
			value = (*(code *)*puVar8)(plVar7,puVar8[1]);
			bVar4 = System_String.IsNullOrEmpty(value);
			if (!bVar4) {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = Wardraft_Arsenal_ArsenalStore.owned;
				bVar4 = System_Collections_Generic_List<object>.Contains(pSVar9,value,  Method_System_Collections_Generic_List<string>_Contains__);
				if (!bVar4) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar9 = Wardraft_Arsenal_ArsenalStore.owned;
					pSVar12 = pSVar9._items;
					pSVar9._version = pSVar9._version + 1;
					uVar2 = pSVar9._size;
					if (uVar2 < (uint)pSVar12.Length) {
						pSVar9._size = uVar2 + 1;
						pSVar12[(int)uVar2] = value;
						func_0x026009b8(pSVar12.m_Items + (int)uVar2,value);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar9,value, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					}
					pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar12 = this._items;
					this._version = this._version + 1;
					uVar2 = this._size;
					if (uVar2 < (uint)pSVar12.Length) {
						this._size = uVar2 + 1;
						pSVar12[(int)uVar2] = value;
						func_0x026009b8(pSVar12.m_Items + (int)uVar2,value);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(this,value, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
		} while( true );
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02c88204;
			}
		}
		LAB_02c881e8:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_02c88204:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_02c88210:
		if (this != null) {
			if (0 < this._size) {
				pWVar5 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				Wardraft_Arsenal_ArsenalStore.Save(pWVar5);
			}
			return this;
		}
		ThrowNullReferenceException();
	}

	public static void ApplyServerInventory(int drafts, string[] serverOwned)
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *id;
		bool bVar3;
		int iVar4;
		Wardraft_Arsenal_ArsenalStore_c *pWVar5;
		System_Collections_Generic_List_object__o *pSVar6;
		System_Collections_Generic_List_string__o *pSVar7;
		System_String_array *pSVar8;
		System_String_o *pSVar9;
		System_Collections_Generic_Dictionary_string__string__o *pSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar11;
		System_Object_array *pSVar12;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_b0;
		uint uStack_84;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		uStack_84 = 0;
		SStack_b0._getEnumeratorRetType = 0;
		SStack_b0._36_4_ = 0;
		SStack_b0._version = 0;
		SStack_b0._index = 0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._current.value = 0x0;
		SStack_b0._current.key = 0x0;
		pWVar5 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar5);
		Wardraft_Arsenal_ArsenalStore.credits = drafts & (drafts >> 0x1f ^ 0xffffffffU);
		pSVar6 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar6,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar7 = Wardraft_Arsenal_ArsenalStore.owned;
		if (pSVar7 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8, pSVar7, Method_System_Collections_Generic_List<string>_GetEnumerator__);
			SStack_80._index = SStack_d8._version;
			SStack_80._version = SStack_d8._index;
			SStack_80._list = SStack_d8._dictionary;
			SStack_80._current = SStack_d8._current.key;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar2 = SStack_80._current, bVar3) {
				pMVar11 = extraout_x1;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_00;
				}
				bVar3 = Wardraft_Arsenal_ArsenalStore.IsFree(pIVar2,pMVar11);
				if ((!bVar3) && (iVar4 = System_Array.IndexOf<object>(serverOwned,pIVar2, Method_System_Array_IndexOf<string>__), pMVar11 = Method_System_Collections_Generic_List<string>_Add__, iVar4 < 0)) {
					pSVar12 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					uVar1 = pSVar6._size;
					if (uVar1 < (uint)pSVar12.Length) {
						pSVar6._size = uVar1 + 1;
						pSVar12[(int)uVar1] = pIVar2;
						func_0x026009b8(pSVar12.m_Items + (int)uVar1,pIVar2);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar6,pIVar2, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
			if (pSVar6 != null) {
				if (0 < pSVar6._size) {
					pSVar8 = func_0x02600adc(string___TypeInfo,5);
					if (pSVar8 == null) goto LAB_02c88ab0;
					if ((int)pSVar8.Length == 0) {
		LAB_02c88ab4:
						ThrowIndexOutOfRangeException();
					}
					pSVar8[0] = "[Economy] ECONOMY_VERIFY the server's inventory does not list ";
					func_0x026009b8(pSVar8.m_Items);
					uStack_84 = pSVar6._size;
					pSVar9 = System_Int32.ToString((int)&uStack_84);
					if ((uint)pSVar8.Length < 2) goto LAB_02c88ab4;
					pSVar8[1] = pSVar9;
					func_0x026009b8(pSVar8.m_Items + 1,pSVar9);
					if ((uint)pSVar8.Length < 3) goto LAB_02c88ab4;
					pSVar8[2] = " locally cached item(s): ";
					func_0x026009b8(pSVar8.m_Items + 2);
					pSVar9 = System_String.Join(", ", pSVar6);
					if ((uint)pSVar8.Length < 4) goto LAB_02c88ab4;
					pSVar8[3] = pSVar9;
					func_0x026009b8(pSVar8.m_Items + 3,pSVar9);
					if ((uint)pSVar8.Length < 5) goto LAB_02c88ab4;
					pSVar8[4] = " (server = the truth; the server's locker recovery restores items of an old save)";
					func_0x026009b8();
					pSVar9 = System_String.Concat(pSVar8);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar9);
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Arsenal_ArsenalStore.owned;
				if (pSVar7 != null) {
					iVar4 = pSVar7._size;
					pSVar7._size = 0;
					pSVar7._version = pSVar7._version + 1;
					if (0 < iVar4) {
						System_Array.Clear(pSVar7._items,0,iVar4);
					}
					uStack_84 = 0;
					if (serverOwned != null) {
						uVar1 = (uint)serverOwned.Length;
						if (0 < (int)uVar1) {
							do {
								if (uVar1 <= uStack_84) goto LAB_02c88ab4;
								pSVar9 = serverOwned[(int)uStack_84];
								bVar3 = System_String.IsNullOrEmpty(pSVar9);
								if (!bVar3) {
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar7 = Wardraft_Arsenal_ArsenalStore.owned;
									if (pSVar7 == null) goto LAB_02c88ab0;
									bVar3 = System_Collections_Generic_List<object>.Contains(pSVar7, pSVar9,  Method_System_Collections_Generic_List<string>_Contains__);
									if (!bVar3) {
										if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar11 = Method_System_Collections_Generic_List<string>_Add__;
										pSVar7 = Wardraft_Arsenal_ArsenalStore.owned;
										if (pSVar7 == null) goto LAB_02c88ab0;
										pSVar8 = pSVar7._items;
										pSVar7._version = pSVar7._version + 1;
										if (pSVar8 == null) goto LAB_02c88ab0;
										uVar1 = pSVar7._size;
										if (uVar1 < (uint)pSVar8.Length) {
											pSVar7._size = uVar1 + 1;
											pSVar8[(int)uVar1] = pSVar9;
											func_0x026009b8(pSVar8.m_Items + (int)uVar1,pSVar9);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar7, pSVar9, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
								uStack_84 = uStack_84 + 1;
								uVar1 = (uint)serverOwned.Length;
							} while ((int)uStack_84 < (int)uVar1);
						}
						pSVar6 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(pSVar6, Method_System_Collections_Generic_List<string>__ctor__);
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Arsenal_ArsenalStore.equipped;
						if (pSVar10 != null) {
							System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_d8,pSVar10, Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
							SStack_b0._version = SStack_d8._version;
							SStack_b0._index = SStack_d8._index;
							SStack_b0._dictionary = SStack_d8._dictionary;
							SStack_b0._current.value = SStack_d8._current.value;
							SStack_b0._current.key = SStack_d8._current.key;
							SStack_b0._getEnumeratorRetType = SStack_d8._getEnumeratorRetType;
							SStack_b0._36_4_ = SStack_d8._36_4_;
							while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), id = SStack_b0._current.value, pIVar2 = SStack_b0._current.key, bVar3) {
								pMVar11 = extraout_x1_01;
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar11 = extraout_x1_02;
								}
								bVar3 = Wardraft_Arsenal_ArsenalStore.IsOwned(id,pMVar11);
								if (!bVar3) {
									pMVar11 = extraout_x1_03;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar11 = extraout_x1_04;
									}
									bVar3 = Wardraft_Arsenal_ArsenalStore.GrantPending(id,pMVar11);
									pMVar11 = Method_System_Collections_Generic_List<string>_Add__;
									if (!bVar3) {
										pSVar12 = pSVar6._items;
										pSVar6._version = pSVar6._version + 1;
										uVar1 = pSVar6._size;
										if (uVar1 < (uint)pSVar12.Length) {
											pSVar6._size = uVar1 + 1;
											pSVar12[(int)uVar1] = pIVar2;
											func_0x026009b8(pSVar12.m_Items + (int)uVar1,pIVar2);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar6,pIVar2, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
							if (pSVar6 != null) {
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,pSVar6,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
								SStack_80._index = SStack_d8._version;
								SStack_80._version = SStack_d8._index;
								SStack_80._list = SStack_d8._dictionary;
								SStack_80._current = SStack_d8._current.key;
								while( true ) {
									bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
									pIVar2 = SStack_80._current;
									if (!bVar3) {
										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
										pWVar5 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
										if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
											pWVar5 = func_0x02600b6c();
										}
										Wardraft_Arsenal_ArsenalStore.Save(pWVar5);
										return;
									}
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar10 = Wardraft_Arsenal_ArsenalStore.equipped;
									if (pSVar10 == null) break;
									System_Collections_Generic_Dictionary<object,_object>.Remove(pSVar10,pIVar2, Method_System_Collections_Generic_Dictionary<string,_string>_Remove__);
								}
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		LAB_02c88ab0:
		ThrowNullReferenceException();
	}

	private static bool GrantPending(string itemId)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Arsenal_BundleGrants_c *method_00;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		UnityEngine_Object_o *x;
		MethodInfo *method_01;
		System_Collections_Generic_IEnumerable_BundleDefinition__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;

		bVar2 = System_String.IsNullOrEmpty(itemId);
		if (bVar2) {
			bVar2 = false;
		}
		else {
			method_00 = Wardraft_Arsenal_BundleGrants_TypeInfo;
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Arsenal_BundleGrants.All(method_00);
			pSVar8 = pSVar4.klass;
			uVar1._0_1_ = (pSVar8._2).rank;
			uVar1._1_1_ = (pSVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar11 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo) {
						pVVar5 = pSVar8.vtable + *piVar11;
						goto LAB_02c88d6c;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar4, System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo,0);
		LAB_02c88d6c:
			plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			do {
				do {
					lVar9 = *plVar6;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_02c88dfc;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c88dfc:
					uVar10 = (*(code *)*puVar7)(plVar6,puVar7[1]);
					if ((uVar10 & 1) == 0) {
						bVar2 = false;
						goto joined_r0x02c88f04;
					}
					lVar9 = *plVar6;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_BundleDefinition__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo) {
								puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_02c88e58;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					puVar7 = (undefined8 *) func_0x025e35b8(plVar6, System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo,0);
		LAB_02c88e58:
					x = (*(code *)*puVar7)(plVar6,puVar7[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
				} while (bVar2);
				bVar2 = System_String.IsNullOrEmpty(x[3].m_CachedPtr);
			} while (((bVar2) || (bVar2 = Wardraft_Arsenal_Entitlements.Owns(x[3].m_CachedPtr,method_01), !bVar2)) || (((x[4].m_CachedPtr == 0x0 || (iVar3 = System_Array.IndexOf<object>(x[4].m_CachedPtr,itemId, Method_System_Array_IndexOf<string>__), iVar3 < 0)) && ((bVar2 = System_String.op_Equality(x[3].m_CachedPtr,"og_pack"), !bVar2 || (bVar2 = System_String.op_Equality(itemId,"soundboard"), !bVar2))))));
			bVar2 = true;
		joined_r0x02c88f04:
			if (plVar6 != (long *)0x0) {
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02c88f5c;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_02c88f5c:
				(*(code *)*puVar7)(plVar6,puVar7[1]);
			}
		}
		return bVar2;
	}

	public static void AddCredits(long amount)
	{
		uint uVar1;
		int iVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		longlong lVar6;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar7;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar8;
		System_Action_o *pSVar9;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;

		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		if (amount < 1) {
			return;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Arsenal_ArsenalStore.credits;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo);
		}
		lVar6 = System_Math.Min(0x7fffffff,iVar2 + amount);
		Wardraft_Arsenal_ArsenalStore.credits = (int)lVar6;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",Wardraft_Arsenal_ArsenalStore.credits);
		pSVar5 = System_String.Join("|",  Wardraft_Arsenal_ArsenalStore.owned);
		UnityEngine_PlayerPrefs.SetString("wd_arsenal_owned",pSVar5);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		__this_00 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_b8,__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
			SStack_90._version = SStack_b8._version;
			SStack_90._index = SStack_b8._index;
			SStack_90._dictionary = SStack_b8._dictionary;
			SStack_90._current.value = SStack_b8._current.value;
			SStack_90._current.key = SStack_b8._current.key;
			SStack_90._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_b8._36_4_;
			while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), bVar4) {
				pSVar5 = System_String.Concat(SStack_90._current.key,"=", SStack_90._current.value);
				pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar7 = this._items;
				this._version = this._version + 1;
				uVar1 = this._size;
				if (uVar1 < (uint)pSVar7.Length) {
					this._size = uVar1 + 1;
					pSVar7[(int)uVar1] = pSVar5;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this != null) {
				System_Collections_Generic_List<object>.Sort(this, System_StringComparer.s_ordinal, Method_System_Collections_Generic_List<string>_Sort__);
				pSVar5 = System_String.Join("|", this);
				UnityEngine_PlayerPrefs.SetString("wd_arsenal_equipped",pSVar5);
				UnityEngine_PlayerPrefs.Save();
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Arsenal_ArsenalStore._Version_k__BackingField + 1;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar1 = (Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished;
					pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar8._Version_k__BackingField = iVar2;
					if (uVar1 == 0) {
						func_0x02600b6c();
						pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					}
				}
				else {
					pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar8._Version_k__BackingField = iVar2;
				}
				pSVar9 = pWVar8.Changed;
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool TrySpendCredits(long amount)
	{
		Wardraft_Arsenal_ArsenalStore_c *pWVar1;
		MethodInfo *extraout_x1;
		int *piVar2;
		int iVar3;

		pWVar1 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar1 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar1);
		if (-1 < amount) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			piVar2 = &Wardraft_Arsenal_ArsenalStore.credits;
			iVar3 = *piVar2;
			if (amount <= iVar3) {
				pWVar1 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					pWVar1 = func_0x02600b6c();
					piVar2 = &Wardraft_Arsenal_ArsenalStore.credits;
					iVar3 = *piVar2;
				}
				*piVar2 = iVar3 - (int)amount;
				Wardraft_Arsenal_ArsenalStore.Save(pWVar1);
				return true;
			}
		}
		return false;
	}

	public static void ReloadForTests()
	{
		int iVar1;
		uint uVar2;
		Wardraft_Arsenal_ArsenalStore_c *pWVar3;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar4;
		System_Action_o *pSVar5;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		Wardraft_Arsenal_ArsenalStore.loaded = false;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		}
		iVar1 = pWVar3.static_fields._Version_k__BackingField + 1;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = (Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished;
			pWVar4 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
			pWVar4._Version_k__BackingField = iVar1;
			if (uVar2 == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
			}
		}
		else {
			pWVar4 = pWVar3.static_fields;
			pWVar4._Version_k__BackingField = iVar1;
		}
		pSVar5 = pWVar4.Changed;
		if (pSVar5 != null) {
			(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
		}
		return;
	}

	public static ArsenalResult Equip(ArsenalCategory category, string id)
	{
		int iVar1;
		System_String_o *slot;
		int iStack_24;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_24 = category;
		slot = System_Int32.ToString((int)&iStack_24);
		iVar1 = Wardraft_Arsenal_ArsenalStore.EquipSlot(slot,id,method);
		return iVar1;
	}

	public static ArsenalResult EquipSlot(string slot, string id)
	{
		bool bVar1;
		Wardraft_Arsenal_ArsenalStore_c *pWVar2;
		System_Collections_Generic_Dictionary_string__string__o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_String_o *pSStack_28;

		pSStack_28 = 0x0;
		pWVar2 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar2);
		bVar1 = System_String.IsNullOrEmpty(slot);
		if (bVar1) {
			return 1;
		}
		bVar1 = System_String.IsNullOrEmpty(id);
		if (!bVar1) {
			method_00 = extraout_x1;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			bVar1 = Wardraft_Arsenal_ArsenalStore.IsOwned(id,method_00);
			if (!bVar1) {
				return 5;
			}
		}
		bVar1 = System_String.IsNullOrEmpty(id);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
		}
		pSVar3 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar3 != null) {
			if (bVar1) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.Remove(pSVar3, slot,  Method_System_Collections_Generic_Dictionary<string,_string>_Remove__);
				if (!bVar1) {
					return 0;
				}
			}
			else {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, slot,(Il2CppObject **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
				if ((bVar1) && (bVar1 = System_String.op_Equality(pSStack_28,id), bVar1)) {
					return 0;
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Arsenal_ArsenalStore.equipped;
				if (pSVar3 == null) goto LAB_02c895dc;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3, slot,id,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			}
			pWVar2 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			Wardraft_Arsenal_ArsenalStore.Save(pWVar2);
			return 0;
		}
		LAB_02c895dc:
		ThrowNullReferenceException();
	}

	public static ArsenalResult Toggle(ArsenalItemDefinition item)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Arsenal_ArsenalStore_c *pWVar3;
		System_Collections_Generic_Dictionary_string__string__o *pSVar4;
		System_String_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_06;
		System_String_o *value_00;
		System_String_o *pSStack_28;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return 1;
		}
		uVar1 = (Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished;
		if (item.category - 1U < 2) {
			pMVar5 = extraout_x1_02;
			if (uVar1 == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_03;
			}
			bVar2 = Wardraft_Arsenal_ArsenalStore.IsEquipped(item,pMVar5);
			if (bVar2) {
				return 0;
			}
			pMVar5 = extraout_x1_04;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_06;
			}
			value = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar5);
			value_00 = item.id;
		}
		else {
			pMVar5 = extraout_x1_02;
			if (uVar1 == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_05;
			}
			value = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar5);
			bVar2 = Wardraft_Arsenal_ArsenalStore.IsEquipped(item,method_00);
			if (bVar2) {
				value_00 = 0x0;
			}
			else {
				value_00 = item.id;
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		pSStack_28 = 0x0;
		pWVar3 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar3);
		bVar2 = System_String.IsNullOrEmpty(value);
		if (bVar2) {
			return 1;
		}
		bVar2 = System_String.IsNullOrEmpty(value_00);
		if (!bVar2) {
			pMVar5 = extraout_x1;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_00;
			}
			bVar2 = Wardraft_Arsenal_ArsenalStore.IsOwned(value_00,pMVar5);
			if (!bVar2) {
				return 5;
			}
		}
		bVar2 = System_String.IsNullOrEmpty(value_00);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
		}
		pSVar4 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar4 != null) {
			if (bVar2) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.Remove(pSVar4, value,  Method_System_Collections_Generic_Dictionary<string,_string>_Remove__);
				if (!bVar2) {
					return 0;
				}
			}
			else {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar4, value,(Il2CppObject **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
				if ((bVar2) && (bVar2 = System_String.op_Equality(pSStack_28,value_00), bVar2)) {
					return 0;
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Arsenal_ArsenalStore.equipped;
				if (pSVar4 == null) goto LAB_02c895dc;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar4, value,value_00,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			}
			pWVar3 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			Wardraft_Arsenal_ArsenalStore.Save(pWVar3);
			return 0;
		}
		LAB_02c895dc:
		ThrowNullReferenceException();
	}

	private static void Load()
	{
		MethodInfo *pMVar1;
		Il2CppObject *key;
		bool bVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		System_String_o *pSVar6;
		System_String_array *pSVar7;
		System_Collections_Generic_Dictionary_string__string__o *pSVar8;
		System_String_o *key_00;
		Wardraft_Arsenal_ArsenalStore_c *pWVar9;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *collection;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar10;
		System_Collections_Generic_List_string__o *pSVar11;
		ulong uVar12;
		System_String_array *pSVar13;
		ulong uVar14;
		uint uVar15;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o aSStack_80 [2];

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
		if (pWVar10.loaded != false) {
			return;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar10 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
		}
		pWVar10.loaded = true;
		iVar4 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_init",0);
		if (iVar4 == 0) {
			UnityEngine_PlayerPrefs.SetInt("wd_arsenal_init",1);
			UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",1000);
			UnityEngine_PlayerPrefs.Save();
		}
		uVar5 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_credits",1000);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
		}
		pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
		Wardraft_Arsenal_ArsenalStore.credits = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
		if (pSVar11 == null) {
		LAB_02c86f24:
			ThrowNullReferenceException();
		}
		iVar4 = pSVar11._size;
		pSVar11._size = 0;
		pSVar11._version = pSVar11._version + 1;
		if (0 < iVar4) {
			System_Array.Clear(pSVar11._items,0,iVar4);
		}
		pSVar6 = UnityEngine_PlayerPrefs.GetString("wd_arsenal_owned","");
		if ((pSVar6 == null) || (pSVar7 = System_String.Split(pSVar6,0x7c,0), pSVar7 == null)) goto LAB_02c86f24;
		if (0 < (int)pSVar7.Length) {
			uVar14 = 0;
			uVar12 = pSVar7.Length & 0xffffffff;
			do {
				if (uVar12 <= uVar14) goto LAB_02c86f28;
				pSVar6 = pSVar7[uVar14];
				bVar2 = System_String.IsNullOrEmpty(pSVar6);
				if (!bVar2) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
					if (pSVar11 == null) goto LAB_02c86f24;
					bVar2 = System_Collections_Generic_List<object>.Contains(pSVar11, pSVar6,  Method_System_Collections_Generic_List<string>_Contains__);
					if (!bVar2) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
						pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
						if (pSVar11 == null) goto LAB_02c86f24;
						pSVar13 = pSVar11._items;
						pSVar11._version = pSVar11._version + 1;
						if (pSVar13 == null) goto LAB_02c86f24;
						uVar5 = pSVar11._size;
						if (uVar5 < (uint)pSVar13.Length) {
							pSVar11._size = uVar5 + 1;
							pSVar13[(int)uVar5] = pSVar6;
							func_0x026009b8(pSVar13.m_Items + (int)uVar5,pSVar6);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar11,pSVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
				uVar5 = (uint)pSVar7.Length;
				uVar12 = (ulong)uVar5;
				uVar14 = uVar14 + 1;
			} while ((long)uVar14 < (long)(int)uVar5);
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar8 == null) goto LAB_02c86f24;
		System_Collections_Generic_Dictionary<object,_object>.Clear(pSVar8,  Method_System_Collections_Generic_Dictionary<string,_string>_Clear__);
		pSVar6 = UnityEngine_PlayerPrefs.GetString("wd_arsenal_equipped","");
		if ((pSVar6 == null) || (pSVar7 = System_String.Split(pSVar6,0x7c,0), pSVar7 == null)) goto LAB_02c86f24;
		uVar5 = (uint)pSVar7.Length;
		if (0 < (int)uVar5) {
			uVar15 = 0;
			do {
				if (uVar5 <= uVar15) {
		LAB_02c86f28:
					ThrowIndexOutOfRangeException();
				}
				pSVar6 = pSVar7[(int)uVar15];
				if (pSVar6 == null) goto LAB_02c86f24;
				iVar4 = System_String.IndexOf(pSVar6,0x3d);
				if ((0 < iVar4) && (iVar4 < pSVar6._stringLength + -1)) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_Arsenal_ArsenalStore.equipped;
					key_00 = System_String.Substring(pSVar6,0,iVar4);
					pSVar6 = System_String.Substring(pSVar6,iVar4 + 1);
					if (pSVar8 == null) goto LAB_02c86f24;
					System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar8, key_00,pSVar6,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
				}
				uVar5 = (uint)pSVar7.Length;
				uVar15 = uVar15 + 1;
			} while ((int)uVar15 < (int)uVar5);
		}
		pWVar9 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.MigrateChristmasOutfit(pWVar9);
		aSStack_80[0]._list = 0x0;
		aSStack_80[0]._index = 0;
		aSStack_80[0]._version = 0;
		aSStack_80[0]._current = 0x0;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
		if (pSVar11 == null) goto LAB_02c89d9c;
		iVar4 = System_Collections_Generic_List<object>.IndexOf(pSVar11, "og_soundboard", Method_System_Collections_Generic_List<string>_IndexOf__);
		if (iVar4 < 0) {
			bVar2 = false;
		}
		else {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar11 == null) goto LAB_02c89d9c;
			System_Collections_Generic_List<object>.RemoveAt(pSVar11,iVar4, Method_System_Collections_Generic_List<string>_RemoveAt__);
			pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar11 == null) goto LAB_02c89d9c;
			bVar2 = System_Collections_Generic_List<object>.Contains(pSVar11, "soundboard",  Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar2) {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = "soundboard";
				pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar11 = Wardraft_Arsenal_ArsenalStore.owned;
				if (pSVar11 == null) goto LAB_02c89d9c;
				pSVar7 = pSVar11._items;
				pSVar11._version = pSVar11._version + 1;
				if (pSVar7 == null) goto LAB_02c89d9c;
				uVar5 = pSVar11._size;
				if (uVar5 < (uint)pSVar7.Length) {
					pSVar11._size = uVar5 + 1;
					pSVar7[(int)uVar5] = pSVar6;
					func_0x026009b8(pSVar7.m_Items + (int)uVar5);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar11,pSVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
				}
			}
			bVar2 = true;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar8 != null) {
			collection = System_Collections_Generic_Dictionary<object,_object>.get_Keys(pSVar8,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Keys__);
			this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(this,collection, Method_System_Collections_Generic_List<string>__ctor__);
			if (this != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				aSStack_80[0]._index = SStack_98._index;
				aSStack_80[0]._version = SStack_98._version;
				aSStack_80[0]._list = SStack_98._list;
				aSStack_80[0]._current = SStack_98._current;
				while( true ) {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
					key = aSStack_80[0]._current;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
						if (bVar2) {
							pWVar9 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								pWVar9 = func_0x02600b6c();
							}
							Wardraft_Arsenal_ArsenalStore.Save(pWVar9);
						}
						return;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_Arsenal_ArsenalStore.equipped;
					if (pSVar8 == null) break;
					pSVar6 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(pSVar8,key,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Item__);
					bVar3 = System_String.op_Equality(pSVar6,"og_soundboard");
					if (bVar3) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Arsenal_ArsenalStore.equipped;
						bVar2 = true;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar8,key, "soundboard",  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02c89d9c:
		ThrowNullReferenceException();
	}

	private static void MigrateSoundboardId()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *key;
		bool bVar3;
		bool bVar4;
		int index;
		System_Collections_Generic_List_string__o *pSVar5;
		System_Collections_Generic_Dictionary_string__string__o *pSVar6;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *collection;
		System_Collections_Generic_List_object__o *this;
		System_String_o *pSVar7;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		System_String_array *pSVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
		if (pSVar5 == null) goto LAB_02c89d9c;
		index = System_Collections_Generic_List<object>.IndexOf(pSVar5, "og_soundboard", Method_System_Collections_Generic_List<string>_IndexOf__);
		if (index < 0) {
			bVar3 = false;
		}
		else {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar5 == null) goto LAB_02c89d9c;
			System_Collections_Generic_List<object>.RemoveAt(pSVar5,index, Method_System_Collections_Generic_List<string>_RemoveAt__);
			pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar5 == null) goto LAB_02c89d9c;
			bVar3 = System_Collections_Generic_List<object>.Contains(pSVar5, "soundboard",  Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar3) {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = "soundboard";
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
				if (pSVar5 == null) goto LAB_02c89d9c;
				pSVar8 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pSVar8 == null) goto LAB_02c89d9c;
				uVar1 = pSVar5._size;
				if (uVar1 < (uint)pSVar8.Length) {
					pSVar5._size = uVar1 + 1;
					pSVar8[(int)uVar1] = pSVar7;
					func_0x026009b8(pSVar8.m_Items + (int)uVar1);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar5,pSVar7, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			bVar3 = true;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar6 != null) {
			collection = System_Collections_Generic_Dictionary<object,_object>.get_Keys(pSVar6,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Keys__);
			this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(this,collection, Method_System_Collections_Generic_List<string>__ctor__);
			if (this != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._list = SStack_98._list;
				SStack_80._current = SStack_98._current;
				while( true ) {
					bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
					key = SStack_80._current;
					if (!bVar4) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
						if (bVar3) {
							method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							Wardraft_Arsenal_ArsenalStore.Save(method_00);
						}
						return;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Arsenal_ArsenalStore.equipped;
					if (pSVar6 == null) break;
					pSVar7 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(pSVar6,key,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Item__);
					bVar4 = System_String.op_Equality(pSVar7,"og_soundboard");
					if (bVar4) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 = Wardraft_Arsenal_ArsenalStore.equipped;
						bVar3 = true;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar6,key, "soundboard",  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02c89d9c:
		ThrowNullReferenceException();
	}

	private static void MigrateChristmasOutfit()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		System_String_o *item;
		System_Collections_Generic_List_string__o *pSVar5;
		System_String_o *key;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		System_String_array *pSVar6;
		System_Collections_Generic_Dictionary_string__string__o *pSVar7;
		System_String_o *pSStack_40;
		undefined4 uStack_34;

		pSStack_40 = 0x0;
		if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		item = Wardraft_Cosmetics_PlayerColors.OutfitId(7);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
		}
		pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
		if (pSVar5 == null) goto LAB_02c899e4;
		bVar3 = System_Collections_Generic_List<object>.Remove(pSVar5, "xmas_outfit", Method_System_Collections_Generic_List<string>_Remove__);
		if (bVar3) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
			if (pSVar5 == null) goto LAB_02c899e4;
			bVar3 = System_Collections_Generic_List<object>.Contains(pSVar5,item,  Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar3) {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar5 = Wardraft_Arsenal_ArsenalStore.owned;
				if (pSVar5 == null) goto LAB_02c899e4;
				pSVar6 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pSVar6 == null) goto LAB_02c899e4;
				uVar1 = pSVar5._size;
				if (uVar1 < (uint)pSVar6.Length) {
					pSVar5._size = uVar1 + 1;
					pSVar6[(int)uVar1] = item;
					func_0x026009b8(pSVar6.m_Items + (int)uVar1,item);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar5,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			bVar3 = true;
		}
		else {
			bVar3 = false;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_34 = 2;
		key = System_Int32.ToString((int)&uStack_34);
		pSVar7 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (pSVar7 != null) {
			bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar7, key,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			if ((bVar4) && (bVar4 = System_String.op_Equality(pSStack_40,"xmas_outfit"), bVar4)) {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Arsenal_ArsenalStore.equipped;
				if (pSVar7 == null) goto LAB_02c899e4;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar7, key,item,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			}
			else if (!bVar3) {
				return;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log("[Arsenal] old CHRISTMAS OUTFIT -> BLOOD RED OUTFIT");
			method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Arsenal_ArsenalStore.Save(method_00);
			return;
		}
		LAB_02c899e4:
		ThrowNullReferenceException();
	}

	private static void Save()
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		System_Object_array *pSVar6;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar7;
		System_Action_o *pSVar8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",Wardraft_Arsenal_ArsenalStore.credits);
		pSVar5 = System_String.Join("|",  Wardraft_Arsenal_ArsenalStore.owned);
		UnityEngine_PlayerPrefs.SetString("wd_arsenal_owned",pSVar5);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		__this_00 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_b8,__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
			SStack_90._version = SStack_b8._version;
			SStack_90._index = SStack_b8._index;
			SStack_90._dictionary = SStack_b8._dictionary;
			SStack_90._current.value = SStack_b8._current.value;
			SStack_90._current.key = SStack_b8._current.key;
			SStack_90._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_b8._36_4_;
			while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), bVar4) {
				pSVar5 = System_String.Concat(SStack_90._current.key,"=", SStack_90._current.value);
				pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar6 = this._items;
				this._version = this._version + 1;
				uVar2 = this._size;
				if (uVar2 < (uint)pSVar6.Length) {
					this._size = uVar2 + 1;
					pSVar6[(int)uVar2] = pSVar5;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this != null) {
				System_Collections_Generic_List<object>.Sort(this, System_StringComparer.s_ordinal, Method_System_Collections_Generic_List<string>_Sort__);
				pSVar5 = System_String.Join("|", this);
				UnityEngine_PlayerPrefs.SetString("wd_arsenal_equipped",pSVar5);
				UnityEngine_PlayerPrefs.Save();
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Arsenal_ArsenalStore._Version_k__BackingField + 1;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar2 = (Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished;
					pWVar7 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar7._Version_k__BackingField = iVar1;
					if (uVar2 == 0) {
						func_0x02600b6c();
						pWVar7 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					}
				}
				else {
					pWVar7 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar7._Version_k__BackingField = iVar1;
				}
				pSVar8 = pWVar7.Changed;
				if (pSVar8 != null) {
					(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_string__o *this;
		System_Collections_Generic_List_string__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<string>__ctor__);
		ppSVar4 = &Wardraft_Arsenal_ArsenalStore.owned;
		*ppSVar4 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

