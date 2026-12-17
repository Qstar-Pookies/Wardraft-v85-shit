// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class BundleGrants.<>c__DisplayClass1_0 // TypeDefIndex: 1940
{
	// Fields
	public BundleDefinition b; // 0x10
	public HashSet<string> before; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Apply>b__0(EconomyAnswer a)
	{
		bool bVar1;
		uint uVar2;
		System_Collections_Generic_HashSet_object__o *__this_00;
		MethodInfo *method_00;
		System_String_array *__this_01;
		System_String_array *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar5;
		MethodInfo *pMVar6;
		ulong uVar7;
		System_String_array *pSVar8;
		System_String_o *id;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		ulong uVar9;
		Wardraft_Arsenal_EconomyAnswer_o WStack_120;
		undefined1 auStack_c0 [96];

		if (((a.ok & 1U) != 0) && ((a.hasInventory & 1U) != 0)) {
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.b == null) || (__this_00 =  Wardraft_Arsenal_BundleGrants.verifiedThisRun, __this_00 == null)) goto LAB_02c8bc58;
			System_Collections_Generic_HashSet<object>.Add(__this_00,this.b.sku, Method_System_Collections_Generic_HashSet<string>_Add__);
		}
		func_0x05699ae0(auStack_c0,a,0x60);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		func_0x05699ae0(&WStack_120,auStack_c0,0x60);
		Wardraft_Arsenal_Economy.Apply(&WStack_120,method_01);
		__this_01 = Wardraft_Arsenal_ArsenalCatalog.Get(method_00);
		if ((this.b != null) && ((pSVar8 = this.b.onByDefault, pSVar3 = __this_01, pSVar8 != 0x0 || (pSVar3 = func_0x02600adc(string___TypeInfo,0), pSVar8 = pSVar3, pSVar3 != null)))) {
			if (0 < (int)pSVar8.Length) {
				uVar9 = 0;
				uVar7 = pSVar8.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar9) {
						ThrowIndexOutOfRangeException(pSVar3);
					}
					if (this.before == null) goto LAB_02c8bc58;
					id = pSVar8[uVar9];
					bVar1 = System_Collections_Generic_HashSet<object>.Contains(this.before, id,  Method_System_Collections_Generic_HashSet<string>_Contains__);
					pSVar3 = (ulong)bVar1;
					if (!bVar1) {
						pMVar6 = extraout_x1;
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar6 = extraout_x1_00;
						}
						bVar1 = Wardraft_Arsenal_ArsenalStore.IsOwned(id,pMVar6);
						pSVar3 = (ulong)bVar1;
						if (bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar6 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
							item = 0x0;
							if (bVar1) {
								if (__this_01 == null) goto LAB_02c8bc58;
								item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_01,id,pMVar6);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar6 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(item,null);
							pSVar3 = (ulong)bVar1;
							if (bVar1) {
								pMVar5 = extraout_x1_01;
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar5 = extraout_x1_02;
								}
								pSVar4 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar5);
								pSVar3 =  Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar4,method_02);
								if (pSVar3 == null) {
									pMVar5 = extraout_x1_03;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar5 = extraout_x1_04;
									}
									pSVar4 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar5);
									uVar2 = Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar4,id,pMVar6);
									pSVar3 = (ulong)uVar2;
								}
							}
						}
					}
					uVar2 = (uint)pSVar8.Length;
					uVar7 = (ulong)uVar2;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar2);
			}
			return;
		}
		LAB_02c8bc58:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Arsenal
public static class BundleGrants // TypeDefIndex: 1941
{
	// Fields
	public static bool SuppressForTests; // 0x0
	private static readonly HashSet<string> verifiedThisRun; // 0x8
	[CompilerGenerated]
	private static int <ServerCalls>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <SkippedVerified>k__BackingField; // 0x14

	// Properties
	public static int ServerCalls { get; set; }
	public static int SkippedVerified { get; set; }

	// Methods

	public static void Apply(BundleDefinition b)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *pIVar5;
		Wardraft_Arsenal_IEntitlements_o *pWVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *this;
		System_Action_EconomyAnswer__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_02;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar8;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar9;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar10;
		Wardraft_Arsenal_IEntitlements_c *pWVar11;
		Wardraft_Arsenal_IEconomyServer_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_IEnumerable_string__o *ids;
		Wardraft_Arsenal_IEconomyServer_o *pWVar16;
		Il2CppClass *pIVar17;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		iStack_54 = 0;
		pIVar5 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo,method);
		System_Object.ctor(pIVar5);
		if (pIVar5 == null) goto LAB_02c8ac88;
		pIVar15 = pIVar5 + 1;
		pIVar15.klass = b;
		func_0x026009b8(pIVar15,b);
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
			pIVar17 = pIVar15.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pIVar17,null);
			if (!bVar3) {
				pIVar17 = pIVar15.klass;
				if (pIVar17 != null) {
					if (*(char *)&(pIVar17._1).element_class != '\0') {
						return;
					}
					bVar3 = System_String.IsNullOrEmpty((pIVar17._1).parent);
					if (bVar3) {
						return;
					}
					pWVar6 = Wardraft_Arsenal_Entitlements.get_Current();
					if ((pIVar15.klass != null) && (pWVar6 != null)) {
						pWVar11 = pWVar6.klass;
						pIVar17 = (pIVar15.klass._1).parent;
						uVar1._0_1_ = (pWVar11._2).rank;
						uVar1._1_1_ = (pWVar11._2).minimumAlignment;
						uVar13 = (ulong)uVar1;
						if (uVar13 != 0) {
							piVar14 = &((pWVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
									pVVar7 = pWVar11.vtable + *piVar14;
									goto LAB_02c8a790;
								}
								uVar13 = uVar13 - 1;
								piVar14 = piVar14 + 4;
							} while (uVar13 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar6,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
						pMVar10 = pVVar7.method;
						uVar13 = (*pVVar7.methodPtr)(pWVar6,pIVar17);
						if ((uVar13 & 1) == 0) {
							return;
						}
						method_00 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Arsenal_Economy.get_Active(method_00);
						if (bVar3) {
							method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
							this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(this,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
							pIVar5[1].monitor = this;
							func_0x026009b8(&pIVar5[1].monitor,this);
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar4 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar4 + 1;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pIVar15.klass != null) {
								pIVar17 = (pIVar15.klass._1).parent;
								pWVar16 = Wardraft_Arsenal_Economy._Server_k__BackingField;
								__this_00 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
								System_Action<EconomyAnswer>.ctor(__this_00,pIVar5, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
								if (pWVar16 != null) {
									pWVar12 = pWVar16.klass;
									uVar2._0_1_ = (pWVar12._2).rank;
									uVar2._1_1_ = (pWVar12._2).minimumAlignment;
									uVar13 = (ulong)uVar2;
									if (uVar13 != 0) {
										piVar14 = &((pWVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar7 = pWVar12.vtable + (*piVar14 + 1);
												goto LAB_02c8ac54;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
									(*pVVar7.methodPtr)(pWVar16,pIVar17,__this_00,pVVar7.method);
									return;
								}
							}
						}
						else if (pIVar15.klass != null) {
							ids = (pIVar15.klass._1).interopData;
							pMVar9 = extraout_x1_00;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar9 = extraout_x1_01;
							}
							__this_01 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar9);
							if (__this_01 != null) {
								pMVar9 = extraout_x1_02;
								if (0 < __this_01._size) {
									__this_02 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_01);
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
									SStack_80._index = SStack_98._index;
									SStack_80._version = SStack_98._version;
									SStack_80._list = SStack_98._list;
									SStack_80._current = SStack_98._current;
									while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar5 = SStack_80._current, bVar3) {
										array = (pIVar15.klass._1).klass;
										if (array == null) {
											array = func_0x02600adc(string___TypeInfo,0);
										}
										pMVar10 = Method_System_Array_IndexOf<string>__;
										iVar4 = System_Array.IndexOf<object>(array,pIVar5, Method_System_Array_IndexOf<string>__);
										if (-1 < iVar4) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(__this_02,null);
											if (bVar3) {
												item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_02,pIVar5,pMVar10);
											}
											else {
												item = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(item,null);
											if (bVar3) {
												pMVar9 = extraout_x1_03;
												if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar9 = extraout_x1_04;
												}
												pSVar8 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
												pSVar8 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar8,method_02);
												if (pSVar8 == null) {
													pMVar9 = extraout_x1_05;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar9 = extraout_x1_06;
													}
													pSVar8 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
													Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar8,pIVar5,pMVar10);
												}
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02c8ac88;
									if ((int)values.Length == 0) goto LAB_02c8ac94;
									values[0] = "[Bundles] '";
									func_0x026009b8();
									if (pIVar15.klass == null) goto LAB_02c8ac88;
									if ((uint)values.Length < 2) {
		LAB_02c8ac94:
										ThrowIndexOutOfRangeException();
									}
									values[1] = (pIVar15.klass._1).parent;
									func_0x026009b8(values.m_Items + 1);
									if ((uint)values.Length < 3) goto LAB_02c8ac94;
									values[2] = "': ";
									func_0x026009b8(values.m_Items + 2);
									iStack_54 = __this_01._size;
									pSVar8 = System_Int32.ToString((int)&iStack_54);
									if ((uint)values.Length < 4) goto LAB_02c8ac94;
									values[3] = pSVar8;
									func_0x026009b8(values.m_Items + 3,pSVar8);
									if ((uint)values.Length < 5) goto LAB_02c8ac94;
									values[4] = " item(s) into the locker.";
									func_0x026009b8();
									pSVar8 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar8);
									pMVar9 = extraout_x1_07;
								}
								pIVar17 = pIVar15.klass;
								if (pIVar17 != null) {
									if ((long)(pIVar17._1).generic_class < 1) {
										return;
									}
									pSVar8 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar17._1).parent,pMVar9);
									if (pSVar8 == null) {
										return;
									}
									if (pIVar15.klass != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar8,(longlong)(pIVar15.klass._1).generic_class,pMVar10);
										return;
									}
								}
							}
						}
					}
				}
		LAB_02c8ac88:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static IEnumerable<BundleDefinition> All()
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;
		long lVar3;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar4;
		void *pvVar5;
		System_Type_o *pSVar6;
		long lVar7;
		long lVar8;
		longlong *plVar9;
		System_RuntimeTypeHandle_o handle;
		void **ppvVar10;
		long lVar11;
		ulong uVar12;

		pSVar2 = "Bundles";
		pMVar1 = Method_UnityEngine_Resources_LoadAll<BundleDefinition>__;
		plVar9 = *(longlong **)(Method_UnityEngine_Resources_LoadAll<BundleDefinition>__ + 0x38);
		if (plVar9 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar9 = *(longlong **)(pMVar1 + 0x38);
			if (plVar9 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar9 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar9;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = System_Type.GetTypeFromHandle(handle);
		lVar7 = FUN_0545f124(pSVar2,pSVar6,0);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if (*(long *)(lVar8 + 0x38) == 0) {
			func_0x025e3510(lVar8);
		}
		if (lVar7 == 0) {
			pSVar4 = 0x0;
		}
		else {
			lVar3 = **(long **)(lVar8 + 0x38);
			if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
				lVar3 = func_0x025e34b4();
			}
			pSVar4 =  func_0x02600adc(lVar3,*(undefined4 *)(lVar7 + 0x18));
			if (0 < *(int *)&pSVar4[1].klass) {
				uVar12 = 0;
				ppvVar10 = &pSVar4[1].monitor;
				do {
					if (*(uint *)(lVar7 + 0x18) <= uVar12) {
		LAB_03262534:
						ThrowIndexOutOfRangeException();
					}
					lVar11 = *(long *)(lVar7 + 0x20 + uVar12 * 8);
					lVar3 = *(long *)(*(long *)(lVar8 + 0x38) + 8);
					if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
						lVar3 = func_0x025e34b4(lVar3);
					}
					if (lVar11 == 0) {
						pvVar5 = (void *)0x0;
					}
					else {
						pvVar5 = (void *)func_0x02600b70(lVar11,lVar3);
						if (pvVar5 == (void *)0x0) {
							ThrowInvalidCastException(lVar11,lVar3);
						}
					}
					if (*(uint *)&pSVar4[1].klass <= uVar12) goto LAB_03262534;
					*ppvVar10 = pvVar5;
					func_0x026009b8(ppvVar10);
					uVar12 = uVar12 + 1;
					ppvVar10 = ppvVar10 + 1;
				} while ((long)uVar12 < (long)*(int *)&pSVar4[1].klass);
			}
		}
		return pSVar4;
	}

	public static void ApplyAllOwned()
	{
		ushort uVar1;
		Wardraft_Arsenal_BundleGrants_c *method_00;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar2;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Collections_Generic_IEnumerable_BundleDefinition__c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		undefined1 auVar10 [16];

		method_00 = Wardraft_Arsenal_BundleGrants_TypeInfo;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar2 = Wardraft_Arsenal_BundleGrants.All(method_00);
		pSVar6 = pSVar2.klass;
		uVar1._0_1_ = (pSVar6._2).rank;
		uVar1._1_1_ = (pSVar6._2).minimumAlignment;
		uVar8 = (ulong)uVar1;
		if (uVar8 != 0) {
			piVar9 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo) {
					pVVar3 = pSVar6.vtable + *piVar9;
					goto LAB_02c8b2a8;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pSVar2,System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo, 0);
		LAB_02c8b2a8:
		plVar4 = (long *)(*pVVar3.methodPtr)(pSVar2,pVVar3.method);
		do {
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02c8b320;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c8b320:
			uVar8 = (*(code *)*puVar5)(plVar4,puVar5[1]);
			if ((uVar8 & 1) == 0) break;
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_BundleDefinition__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02c8b37c;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *) func_0x025e35b8(plVar4, System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo,0);
		LAB_02c8b37c:
			auVar10 = (*(code *)*puVar5)(plVar4,puVar5[1]);
			method_01 = auVar10._8_8_;
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1;
			}
			Wardraft_Arsenal_BundleGrants.Apply(auVar10._0_8_,method_01);
		} while( true );
		if (plVar4 != (long *)0x0) {
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02c8b3fc;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_IDisposable_TypeInfo,0);
		LAB_02c8b3fc:
			(*(code *)*puVar5)(plVar4,puVar5[1]);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_ServerCalls()
	{
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ServerCalls(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_BundleGrants_TypeInfo,method);
		}
		Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_SkippedVerified()
	{
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_BundleGrants._SkippedVerified_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SkippedVerified(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_BundleGrants_TypeInfo,method);
		}
		Wardraft_Arsenal_BundleGrants._SkippedVerified_k__BackingField = value;
		return;
	}

	public static bool VerifiedThisRun(string sku)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		int iVar4;
		System_Collections_Generic_HashSet_string__o *pSVar5;
		VirtualInvokeData *pVVar6;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar7;
		System_Int32_array *pSVar8;
		ulonglong uVar9;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar10;
		ulong uVar11;
		int *piVar12;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar13;
		Il2CppObject *pIVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		uint uVar16;
		int iVar17;

		if (sku == null) {
			return false;
		}
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_BundleGrants_TypeInfo,method);
		}
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar5 = Wardraft_Arsenal_BundleGrants.verifiedThisRun;
		if (pSVar5._buckets != null) {
			iVar4 = FUN_0469ccb8(pSVar5,sku, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar8 = pSVar5._buckets;
			if (pSVar8 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar16 = (uint)pSVar8.Length;
			iVar17 = 0;
			if (uVar16 != 0) {
				iVar17 = iVar4 / (int)uVar16;
			}
			uVar2 = iVar4 - iVar17 * uVar16;
			if (uVar16 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar16 = pSVar8[(int)uVar2] - 1;
			if (-1 < (int)uVar16) {
				pSVar15 = pSVar5._slots;
				if (pSVar15 == null) goto LAB_04698560;
				uVar9 = pSVar15.Length;
				iVar17 = 0;
				do {
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					if (pSVar15[uVar16].hashCode == iVar4) {
						pSVar13 = pSVar5._comparer;
						if (pSVar13 == null) goto LAB_04698560;
						pIVar7 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar14 = pSVar15[uVar16].value;
						if (((pIVar7._2).field_0x6d & 1) == 0) {
							pIVar7 = func_0x025e34b4(pIVar7);
						}
						pSVar10 = pSVar13.klass;
						uVar1._0_1_ = (pSVar10._2).rank;
						uVar1._1_1_ = (pSVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar1;
						if (uVar11 != 0) {
							piVar12 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == pIVar7) {
									pVVar6 = pSVar10.vtable + *piVar12;
									goto LAB_046984bc;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar13,pIVar7,0);
		LAB_046984bc:
						uVar11 = (*pVVar6.methodPtr)(pSVar13,pIVar14,sku,pVVar6.method);
						if ((uVar11 & 1) != 0) {
							return true;
						}
						uVar9 = pSVar15.Length;
					}
					if ((int)(uint)uVar9 <= iVar17) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar3);
					}
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					uVar16 = pSVar15[uVar16].next;
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar16);
			}
		}
		return false;
	}

	public static void TestForget()
	{
		System_Collections_Generic_HashSet_object__o *this;
		Wardraft_Arsenal_BundleGrants_c *pWVar1;

		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Arsenal_BundleGrants.verifiedThisRun;
		if (this != null) {
			System_Collections_Generic_HashSet<object>.Clear(this, Method_System_Collections_Generic_HashSet<string>_Clear__);
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Arsenal_BundleGrants_TypeInfo;
			Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = 0;
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Arsenal_BundleGrants_TypeInfo;
			}
			pWVar1.static_fields._SkippedVerified_k__BackingField = 0;
			return;
		}
		ThrowNullReferenceException();
	}

	public static void ApplyUnlessVerified(BundleDefinition b)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *pIVar5;
		Wardraft_Arsenal_IEntitlements_o *pWVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *this;
		System_Action_EconomyAnswer__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_02;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_array *values;
		Wardraft_Arsenal_Economy_c *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar9;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *pMVar10;
		Wardraft_Arsenal_IEntitlements_c *pWVar11;
		Wardraft_Arsenal_IEconomyServer_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_IEnumerable_string__o *ids;
		Wardraft_Arsenal_IEconomyServer_o *pWVar16;
		System_String_o *pSVar17;
		Il2CppClass *pIVar18;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(b,null);
		if (bVar3) {
			pWVar8 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				pWVar8 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Arsenal_Economy.get_Active(pWVar8);
			if (bVar3) {
				pSVar17 = b.sku;
				pMVar10 = extraout_x1_08;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_09;
				}
				bVar3 = Wardraft_Arsenal_BundleGrants.VerifiedThisRun(pSVar17,pMVar10);
				if (bVar3) {
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = Wardraft_Arsenal_BundleGrants. _SkippedVerified_k__BackingField;
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_BundleGrants._SkippedVerified_k__BackingField = iVar4 + 1;
					return;
				}
			}
		}
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		iStack_54 = 0;
		pIVar5 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
		System_Object.ctor(pIVar5);
		if (pIVar5 == null) goto LAB_02c8ac88;
		pIVar15 = pIVar5 + 1;
		pIVar15.klass = b;
		func_0x026009b8(pIVar15,b);
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
			pIVar18 = pIVar15.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pIVar18,null);
			if (!bVar3) {
				pIVar18 = pIVar15.klass;
				if (pIVar18 != null) {
					if (*(char *)&(pIVar18._1).element_class != '\0') {
						return;
					}
					bVar3 = System_String.IsNullOrEmpty((pIVar18._1).parent);
					if (bVar3) {
						return;
					}
					pWVar6 = Wardraft_Arsenal_Entitlements.get_Current();
					if ((pIVar15.klass != null) && (pWVar6 != null)) {
						pWVar11 = pWVar6.klass;
						pIVar18 = (pIVar15.klass._1).parent;
						uVar1._0_1_ = (pWVar11._2).rank;
						uVar1._1_1_ = (pWVar11._2).minimumAlignment;
						uVar13 = (ulong)uVar1;
						if (uVar13 != 0) {
							piVar14 = &((pWVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
									pVVar7 = pWVar11.vtable + *piVar14;
									goto LAB_02c8a790;
								}
								uVar13 = uVar13 - 1;
								piVar14 = piVar14 + 4;
							} while (uVar13 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar6,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
						pMVar10 = pVVar7.method;
						uVar13 = (*pVVar7.methodPtr)(pWVar6,pIVar18);
						if ((uVar13 & 1) == 0) {
							return;
						}
						pWVar8 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							pWVar8 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Arsenal_Economy.get_Active(pWVar8);
						if (bVar3) {
							method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_00);
							this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(this,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
							pIVar5[1].monitor = this;
							func_0x026009b8(&pIVar5[1].monitor,this);
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar4 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar4 + 1;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pIVar15.klass != null) {
								pIVar18 = (pIVar15.klass._1).parent;
								pWVar16 = Wardraft_Arsenal_Economy._Server_k__BackingField;
								__this_00 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
								System_Action<EconomyAnswer>.ctor(__this_00,pIVar5, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
								if (pWVar16 != null) {
									pWVar12 = pWVar16.klass;
									uVar2._0_1_ = (pWVar12._2).rank;
									uVar2._1_1_ = (pWVar12._2).minimumAlignment;
									uVar13 = (ulong)uVar2;
									if (uVar13 != 0) {
										piVar14 = &((pWVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar7 = pWVar12.vtable + (*piVar14 + 1);
												goto LAB_02c8ac54;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
									(*pVVar7.methodPtr)(pWVar16,pIVar18,__this_00,pVVar7.method);
									return;
								}
							}
						}
						else if (pIVar15.klass != null) {
							ids = (pIVar15.klass._1).interopData;
							pMVar9 = extraout_x1;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar9 = extraout_x1_00;
							}
							__this_01 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar9);
							if (__this_01 != null) {
								pMVar9 = extraout_x1_01;
								if (0 < __this_01._size) {
									__this_02 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_01);
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
									SStack_80._index = SStack_98._index;
									SStack_80._version = SStack_98._version;
									SStack_80._list = SStack_98._list;
									SStack_80._current = SStack_98._current;
									while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar5 = SStack_80._current, bVar3) {
										array = (pIVar15.klass._1).klass;
										if (array == null) {
											array = func_0x02600adc(string___TypeInfo,0);
										}
										pMVar10 = Method_System_Array_IndexOf<string>__;
										iVar4 = System_Array.IndexOf<object>(array,pIVar5, Method_System_Array_IndexOf<string>__);
										if (-1 < iVar4) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(__this_02,null);
											if (bVar3) {
												item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_02,pIVar5,pMVar10);
											}
											else {
												item = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(item,null);
											if (bVar3) {
												pMVar9 = extraout_x1_02;
												if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar9 = extraout_x1_03;
												}
												pSVar17 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
												pSVar17 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar17,method_01);
												if (pSVar17 == null) {
													pMVar9 = extraout_x1_04;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar9 = extraout_x1_05;
													}
													pSVar17 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
													Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar17,pIVar5,pMVar10);
												}
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02c8ac88;
									if ((int)values.Length == 0) goto LAB_02c8ac94;
									values[0] = "[Bundles] '";
									func_0x026009b8();
									if (pIVar15.klass == null) goto LAB_02c8ac88;
									if ((uint)values.Length < 2) {
		LAB_02c8ac94:
										ThrowIndexOutOfRangeException();
									}
									values[1] = (pIVar15.klass._1).parent;
									func_0x026009b8(values.m_Items + 1);
									if ((uint)values.Length < 3) goto LAB_02c8ac94;
									values[2] = "': ";
									func_0x026009b8(values.m_Items + 2);
									iStack_54 = __this_01._size;
									pSVar17 = System_Int32.ToString((int)&iStack_54);
									if ((uint)values.Length < 4) goto LAB_02c8ac94;
									values[3] = pSVar17;
									func_0x026009b8(values.m_Items + 3,pSVar17);
									if ((uint)values.Length < 5) goto LAB_02c8ac94;
									values[4] = " item(s) into the locker.";
									func_0x026009b8();
									pSVar17 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar17);
									pMVar9 = extraout_x1_06;
								}
								pIVar18 = pIVar15.klass;
								if (pIVar18 != null) {
									if ((long)(pIVar18._1).generic_class < 1) {
										return;
									}
									pSVar17 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar18._1).parent,pMVar9);
									if (pSVar17 == null) {
										return;
									}
									if (pIVar15.klass != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar17,(longlong)(pIVar15.klass._1).generic_class,pMVar10);
										return;
									}
								}
							}
						}
					}
				}
		LAB_02c8ac88:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_HashSet_object__o *this;
		System_Collections_Generic_HashSet_string__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(this,Method_System_Collections_Generic_HashSet<string>__ctor__);
		ppSVar4 = &Wardraft_Arsenal_BundleGrants.verifiedThisRun;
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

