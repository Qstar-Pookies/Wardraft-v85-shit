// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public static class Entitlements // TypeDefIndex: 1964
{
	// Fields
	private const string KServerSkus = "wd_srv_skus";
	private static HashSet<string> serverSkus; // 0x0
	[CompilerGenerated]
	private static Action ServerSkusChanged; // 0x8
	private static IEntitlements current; // 0x10

	// Properties
	private static HashSet<string> SrvSet { get; }
	public static IEnumerable<string> ServerSkus { get; }
	public static IEntitlements Current { get; set; }

	// Methods

	public static bool Owns(string sku)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		VirtualInvokeData *pVVar8;
		System_Collections_Generic_HashSet_string__o *pSVar9;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		Il2CppClass *pIVar10;
		Wardraft_Arsenal_IEntitlements_c *pWVar11;
		System_Int32_array *pSVar12;
		ulonglong uVar13;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar14;
		ulong uVar15;
		int *piVar16;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar17;
		Il2CppObject *pIVar18;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar19;
		uint uVar20;
		int iVar21;

		bVar5 = System_String.IsNullOrEmpty(sku);
		if (bVar5) {
			bVar5 = false;
		}
		else {
			pWVar7 = Wardraft_Arsenal_Entitlements.get_Current((ulong)bVar5);
			pWVar11 = pWVar7.klass;
			uVar1._0_1_ = (pWVar11._2).rank;
			uVar1._1_1_ = (pWVar11._2).minimumAlignment;
			uVar15 = (ulong)uVar1;
			if (uVar15 != 0) {
				piVar16 = &((pWVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
						pVVar8 = pWVar11.vtable + *piVar16;
						goto LAB_02c89214;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c89214:
			uVar15 = (*pVVar8.methodPtr)(pWVar7,sku,pVVar8.method);
			if ((uVar15 & 1) == 0) {
				bVar5 = System_String.IsNullOrEmpty(sku);
				if (bVar5) {
					return false;
				}
				pSVar9 = Wardraft_Arsenal_Entitlements.get_SrvSet();
				pMVar4 = Method_System_Collections_Generic_HashSet<string>_Contains__;
				if (pSVar9._buckets != null) {
					iVar6 = FUN_0469ccb8(pSVar9,sku, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
					pSVar12 = pSVar9._buckets;
					if (pSVar12 == null) {
		LAB_04698560:
						ThrowNullReferenceException();
					}
					uVar20 = (uint)pSVar12.Length;
					iVar21 = 0;
					if (uVar20 != 0) {
						iVar21 = iVar6 / (int)uVar20;
					}
					uVar3 = iVar6 - iVar21 * uVar20;
					if (uVar20 <= uVar3) {
		LAB_04698520:
						ThrowIndexOutOfRangeException();
					}
					uVar20 = pSVar12[(int)uVar3] - 1;
					if (-1 < (int)uVar20) {
						pSVar19 = pSVar9._slots;
						if (pSVar19 == null) goto LAB_04698560;
						uVar13 = pSVar19.Length;
						iVar21 = 0;
						do {
							if ((uint)uVar13 <= uVar20) goto LAB_04698520;
							if (pSVar19[uVar20].hashCode == iVar6) {
								pSVar17 = pSVar9._comparer;
								if (pSVar17 == null) goto LAB_04698560;
								pIVar10 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
								pIVar18 = pSVar19[uVar20].value;
								if (((pIVar10._2).field_0x6d & 1) == 0) {
									pIVar10 = func_0x025e34b4(pIVar10);
								}
								pSVar14 = pSVar17.klass;
								uVar2._0_1_ = (pSVar14._2).rank;
								uVar2._1_1_ = (pSVar14._2).minimumAlignment;
								uVar15 = (ulong)uVar2;
								if (uVar15 != 0) {
									piVar16 = &((pSVar14._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == pIVar10) {
											pVVar8 = pSVar14.vtable + *piVar16;
											goto LAB_046984bc;
										}
										uVar15 = uVar15 - 1;
										piVar16 = piVar16 + 4;
									} while (uVar15 != 0);
								}
								pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar17,pIVar10,0);
		LAB_046984bc:
								uVar15 = (*pVVar8.methodPtr)(pSVar17,pIVar18,sku,pVVar8.method);
								if ((uVar15 & 1) != 0) {
									return true;
								}
								uVar13 = pSVar19.Length;
							}
							if ((int)(uint)uVar13 <= iVar21) {
								func_0x02600a20(&System_InvalidOperationException_TypeInfo);
								this = func_0x02600c80();
								message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02600b5c(this,pMVar4);
							}
							if ((uint)uVar13 <= uVar20) goto LAB_04698520;
							uVar20 = pSVar19[uVar20].next;
							iVar21 = iVar21 + 1;
						} while (-1 < (int)uVar20);
					}
				}
				return false;
			}
			bVar5 = true;
		}
		return bVar5;
	}

	private static HashSet<string> get_SrvSet()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_HashSet_string__o *pSVar3;
		System_Collections_Generic_HashSet_object__o *pSVar4;
		System_String_o *pSVar5;
		System_String_array *pSVar6;
		System_String_o *pSVar8;
		uint uVar9;
		System_String_array *pSVar7;

		pSVar3 = Wardraft_Arsenal_Entitlements.serverSkus;
		if (pSVar3 == null) {
			pSVar4 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(pSVar4, Method_System_Collections_Generic_HashSet<string>__ctor__);
			Wardraft_Arsenal_Entitlements.serverSkus = pSVar4;
			func_0x026009b8(Wardraft_Arsenal_Entitlements_TypeInfo.static_fields,pSVar4);
			pSVar5 = UnityEngine_PlayerPrefs.GetString("wd_srv_skus","");
			pSVar8 = "";
			if (pSVar5 != null) {
				pSVar8 = pSVar5;
			}
			if ((pSVar8 == null) || (pSVar6 = System_String.Split(pSVar8,0x7c,0), pSVar6 == null)) {
		LAB_02c945d4:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				pSVar7 = pSVar6;
				do {
					if (uVar1 <= uVar9) {
						ThrowIndexOutOfRangeException(pSVar7);
					}
					pSVar8 = pSVar6[(int)uVar9];
					if (pSVar8 == null) goto LAB_02c945d4;
					if (0 < pSVar8._stringLength) {
						pSVar4 =  Wardraft_Arsenal_Entitlements.serverSkus;
						if (pSVar4 == null) goto LAB_02c945d4;
						bVar2 = System_Collections_Generic_HashSet<object>.Add(pSVar4,pSVar8,  Method_System_Collections_Generic_HashSet<string>_Add__);
						pSVar7 = (ulong)bVar2;
					}
					uVar1 = (uint)pSVar6.Length;
					uVar9 = uVar9 + 1;
				} while ((int)uVar9 < (int)uVar1);
			}
			pSVar3 = Wardraft_Arsenal_Entitlements.serverSkus;
		}
		return pSVar3;
	}

	public static bool ServerOwns(string sku)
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

		bVar4 = System_String.IsNullOrEmpty(sku);
		if (bVar4) {
			return false;
		}
		pSVar6 = Wardraft_Arsenal_Entitlements.get_SrvSet();
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_0469ccb8(pSVar6,sku, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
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
						uVar12 = (*pVVar7.methodPtr)(pSVar14,pIVar15,sku,pVVar7.method);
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

	public static IEnumerable<string> get_ServerSkus()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_HashSet_string__o *pSVar3;
		System_Collections_Generic_HashSet_object__o *pSVar4;
		System_String_o *pSVar5;
		System_String_array *pSVar6;
		System_String_o *pSVar8;
		uint uVar9;
		System_String_array *pSVar7;

		pSVar3 = Wardraft_Arsenal_Entitlements.serverSkus;
		if (pSVar3 == null) {
			pSVar4 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(pSVar4, Method_System_Collections_Generic_HashSet<string>__ctor__);
			Wardraft_Arsenal_Entitlements.serverSkus = pSVar4;
			func_0x026009b8(Wardraft_Arsenal_Entitlements_TypeInfo.static_fields,pSVar4);
			pSVar5 = UnityEngine_PlayerPrefs.GetString("wd_srv_skus","");
			pSVar8 = "";
			if (pSVar5 != null) {
				pSVar8 = pSVar5;
			}
			if ((pSVar8 == null) || (pSVar6 = System_String.Split(pSVar8,0x7c,0), pSVar6 == null)) {
		LAB_02c945d4:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				pSVar7 = pSVar6;
				do {
					if (uVar1 <= uVar9) {
						ThrowIndexOutOfRangeException(pSVar7);
					}
					pSVar8 = pSVar6[(int)uVar9];
					if (pSVar8 == null) goto LAB_02c945d4;
					if (0 < pSVar8._stringLength) {
						pSVar4 =  Wardraft_Arsenal_Entitlements.serverSkus;
						if (pSVar4 == null) goto LAB_02c945d4;
						bVar2 = System_Collections_Generic_HashSet<object>.Add(pSVar4,pSVar8,  Method_System_Collections_Generic_HashSet<string>_Add__);
						pSVar7 = (ulong)bVar2;
					}
					uVar1 = (uint)pSVar6.Length;
					uVar9 = uVar9 + 1;
				} while ((int)uVar9 < (int)uVar1);
			}
			pSVar3 = Wardraft_Arsenal_Entitlements.serverSkus;
		}
		return pSVar3;
	}

	[CompilerGenerated]
	public static void add_ServerSkusChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = Wardraft_Arsenal_Entitlements.ServerSkusChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_Entitlements. ServerSkusChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public static void remove_ServerSkusChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = Wardraft_Arsenal_Entitlements.ServerSkusChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_Entitlements. ServerSkusChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public static void SetServerSkus(string[] skus)
	{
		uint uVar1;
		bool bVar2;
		System_String_array *method_00;
		System_Collections_Generic_HashSet_string__o *this;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_String_o *str1;
		MethodInfo *extraout_x0;
		MethodInfo *method_01;
		ulong uVar3;
		System_Action_o *pSVar4;
		System_String_o *pSVar5;
		ulong uVar6;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_78;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_60;

		method_00 = skus;
		SStack_60._set = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		this = Wardraft_Arsenal_Entitlements.get_SrvSet(method_00);
		__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(__this_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
		if ((skus != null) && (0 < (int)skus.Length)) {
			uVar6 = 0;
			uVar3 = skus.Length & 0xffffffff;
			do {
				pSVar5 = skus[uVar6];
				bVar2 = System_String.IsNullOrEmpty(pSVar5);
				if (!bVar2) {
					if (__this_00 == null) goto LAB_02c91270;
					System_Collections_Generic_HashSet<object>.Add(__this_00,pSVar5, Method_System_Collections_Generic_HashSet<string>_Add__);
				}
				uVar1 = (uint)skus.Length;
				uVar3 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		if (__this_00 == null) {
		LAB_02c91270:
			ThrowNullReferenceException();
		}
		bVar2 = System_Collections_Generic_HashSet<object>.SetEquals(__this_00,this,  Method_System_Collections_Generic_HashSet<string>_SetEquals__);
		if (!bVar2) {
			if (this == null) goto LAB_02c91270;
			System_Collections_Generic_HashSet<object>.Clear(this, Method_System_Collections_Generic_HashSet<string>_Clear__);
			System_Collections_Generic_HashSet<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_HashSet<string>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._set = SStack_78._set;
			SStack_60._current = SStack_78._current;
			while (bVar2 = System_Collections_Generic_HashSet_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_HashSet_Enumerator<string>_MoveNext__), bVar2) {
				System_Collections_Generic_HashSet<object>.Add(this,SStack_60._current, Method_System_Collections_Generic_HashSet<string>_Add__);
			}
			System_Collections_Generic_HashSet_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_HashSet_Enumerator<string>_Dispose__);
			pSVar5 = System_String.Join("|", __this_00);
			UnityEngine_PlayerPrefs.SetString("wd_srv_skus",pSVar5);
			UnityEngine_PlayerPrefs.Save();
			pSVar5 = "[Entitlements] server-owned SKUs: ";
			str1 = "none";
			if (__this_00._count != 0) {
				str1 = System_String.Join(", ", __this_00);
			}
			pSVar5 = System_String.Concat(pSVar5,str1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar5);
			pSVar4 = Wardraft_Arsenal_Entitlements.ServerSkusChanged;
			method_01 = extraout_x0;
			if (pSVar4 != null) {
				method_01 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			Wardraft_Arsenal_GorePackEntitlement.RaiseChanged(method_01);
		}
		return;
	}

	public static void ClearServerSkus()
	{
		System_Collections_Generic_HashSet_string__o *this;

		this = Wardraft_Arsenal_Entitlements.get_SrvSet(method);
		if (this != null) {
			System_Collections_Generic_HashSet<object>.Clear(this, Method_System_Collections_Generic_HashSet<string>_Clear__);
			UnityEngine_PlayerPrefs.DeleteKey("wd_srv_skus");
			if (pcRam0000000005e1ac40 == (code *)0x0) {
				pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
			}
			(*pcRam0000000005e1ac40)();
			return;
		}
		ThrowNullReferenceException();
	}

	public static IEntitlements get_Current()
	{
		Wardraft_Arsenal_IEntitlements_o **ppWVar1;
		Wardraft_Arsenal_IEntitlements_o *this;

		this = Wardraft_Arsenal_Entitlements.current;
		if (this == null) {
			this =  func_0x02600c80(Wardraft_Arsenal_StoreNotReady_TypeInfo);
			System_Object.ctor(this);
			ppWVar1 = &Wardraft_Arsenal_Entitlements.current;
			*ppWVar1 = this;
			func_0x026009b8(ppWVar1,this);
		}
		return this;
	}

	public static void set_Current(IEntitlements value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_IEntitlements_o **ppWVar4;

		ppWVar4 = &Wardraft_Arsenal_Entitlements.current;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static string GrantKey(string sku)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		long *plVar4;
		undefined8 *puVar5;
		System_String_o *value;
		System_String_o *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		plVar4 = (long *)func_0x02600b70(Wardraft_Arsenal_Entitlements.current, Wardraft_Arsenal_IPurchaseInfo_TypeInfo);
		if (plVar4 != (long *)0x0) {
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(Wardraft_Arsenal_IPurchaseInfo_c **)(piVar9 + -2) == Wardraft_Arsenal_IPurchaseInfo_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02c8ae9c;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar4,Wardraft_Arsenal_IPurchaseInfo_TypeInfo,0);
		LAB_02c8ae9c:
			value = (*(code *)*puVar5)(plVar4,sku,puVar5[1]);
			bVar3 = System_String.IsNullOrEmpty(value);
			pSVar2 = "meta_";
			sku = 0x0;
			if (!bVar3) {
				if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
					bVar3 = true;
				}
				else {
					bVar3 = false;
				}
				if ((value == null) || (value._stringLength == 0)) {
					value = pSVar2;
					if (bVar3) {
						value = string.Empty;
					}
				}
				else if (!bVar3) {
					iVar1 = pSVar2._stringLength;
					pSVar6 = func_0x026167fc(value._stringLength + iVar1);
					FUN_049b0c54(pSVar6,0,pSVar2);
					FUN_049b0c54(pSVar6,iVar1,value);
					value = pSVar6;
				}
				return value;
			}
		}
		return sku;
	}
}

