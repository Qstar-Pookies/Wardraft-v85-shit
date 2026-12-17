// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum DraftsStore.Outcome // TypeDefIndex: 1945
{
	// Fields
	public int value__; // 0x0
	public const DraftsStore.Outcome Granted = 0;
	public const DraftsStore.Outcome Cancelled = 1;
	public const DraftsStore.Outcome Failed = 2;
	public const DraftsStore.Outcome Unknown = 3;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class DraftsStore.<>c // TypeDefIndex: 1946
{
	// Fields
	public static readonly DraftsStore.<>c <>9; // 0x0
	public static Comparison<ArsenalItemDefinition> <>9__6_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_DraftsStore___c_o *this;
		Wardraft_Arsenal_DraftsStore___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Arsenal_DraftsStore_<>c.__9 = this;
		pWVar4 = Wardraft_Arsenal_DraftsStore_<>c_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal int <Packs>b__6_0(ArsenalItemDefinition a, ArsenalItemDefinition b)
	{
		if ((a != null) && (b != null)) {
			if (a.creditsGranted < b.creditsGranted) {
				return -1;
			}
			return (int)(b.creditsGranted < a.creditsGranted);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DraftsStore.<>c__DisplayClass14_0 // TypeDefIndex: 1947
{
	// Fields
	public ArsenalItemDefinition pack; // 0x10
	public Action<DraftsStore.Outcome, long> done; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Buy>b__0(bool ok, string id, bool cancelled, string err)
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		longlong lVar6;
		Wardraft_Arsenal_Economy_c *method_00;
		Il2CppObject *__this_00;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		System_Action_EconomyAnswer__o *__this_01;
		VirtualInvokeData *pVVar7;
		MethodInfo *method_01;
		longlong lVar8;
		longlong lVar9;
		code *UNRECOVERED_JUMPTABLE;
		undefined4 uVar10;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar11;
		System_String_o **ppSVar12;
		System_Action_DraftsStore_Outcome__long__o *pSVar13;
		Il2CppClass *pIVar14;
		Wardraft_Arsenal_IEconomyServer_c *pWVar15;
		ulong uVar16;
		int *piVar17;
		System_String_o *pSVar18;
		Wardraft_Arsenal_IEconomyServer_o *pWVar19;

		pSVar5 = id;
		pWVar11 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
		iVar1 = pWVar11._Busy_k__BackingField;
		if (cRam0000000005e0b631 == '\0') {
			func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
			cRam0000000005e0b631 = '\x01';
			pWVar11 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
		}
		pWVar11._Busy_k__BackingField = iVar1 + -1;
		if ((!ok) || (bVar4 = System_String.IsNullOrEmpty(id), bVar4)) {
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = System_String.IsNullOrEmpty(Wardraft_Arsenal_PurchaseErrors. _Last_k__BackingField);
			if ((bVar4) && (!cancelled)) {
				if (this.pack == null) goto LAB_02c8e478;
				pSVar18 = this.pack.realMoneySku;
				bVar4 = System_String.IsNullOrEmpty(err);
				pSVar3 = "checkout";
				pSVar5 = "no purchase id";
				if (!bVar4) {
					pSVar5 = err;
				}
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo);
				}
				Wardraft_Arsenal_PurchaseErrors.Set(pSVar3,pSVar18,0,0,pSVar5,method);
			}
			pSVar3 = "[Drafts] checkout '";
			pSVar5 = "' not completed: ";
			if (this.pack != null) {
				pSVar18 = this.pack.realMoneySku;
				if (cancelled) {
					ppSVar12 = &"cancelled";
				}
				else {
					if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar12 = &Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField;
				}
				pSVar5 = System_String.Concat(pSVar3,pSVar18,pSVar5, ((Wardraft_Arsenal_PurchaseErrors_StaticFields *)ppSVar12). _Last_k__BackingField);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar5);
				pSVar13 = this.done;
				if (pSVar13 == null) {
					return;
				}
				UNRECOVERED_JUMPTABLE = (code *)pSVar13.invoke_impl;
				lVar6 = pSVar13.method_code;
				lVar9 = pSVar13.method;
				uVar10 = 1;
				if (!cancelled) {
					uVar10 = 2;
				}
				lVar8 = 0;
		LAB_02c8e214:
				(*UNRECOVERED_JUMPTABLE)(lVar6,uVar10,lVar8,lVar9);
				return;
			}
		}
		else {
			method_00 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
			if (bVar4) {
				__this_00 =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_1_TypeInfo);
				System_Object.ctor(__this_00);
				if (__this_00 != null) {
					__this_00[1].monitor = this;
					func_0x026009b8(&__this_00[1].monitor,this);
					if (this.pack != null) {
						x = Wardraft_Arsenal_DraftsStore.PackOf(this.pack.realMoneySku,method_01);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						pIVar14 = 0x0;
						if (bVar4) {
							if (x == null) goto LAB_02c8e478;
							pIVar14 = (long)x.creditsGranted;
						}
						__this_00[1].klass = pIVar14;
						pWVar11 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
						iVar1 = pWVar11._Busy_k__BackingField;
						if (cRam0000000005e0b631 == '\0') {
							func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
							cRam0000000005e0b631 = '\x01';
							pWVar11 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
						}
						pWVar11._Busy_k__BackingField = iVar1 + 1;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (this.pack != null) {
							pSVar5 = this.pack.realMoneySku;
							pWVar19 = Wardraft_Arsenal_Economy._Server_k__BackingField;
							__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
							System_Action<EconomyAnswer>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_1_<Buy>b__1__, 0x0);
							if (pWVar19 != null) {
								pWVar15 = pWVar19.klass;
								uVar2._0_1_ = (pWVar15._2).rank;
								uVar2._1_1_ = (pWVar15._2).minimumAlignment;
								uVar16 = (ulong)uVar2;
								if (uVar16 != 0) {
									piVar17 = &((pWVar15._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
											pVVar7 = pWVar15.vtable + (*piVar17 + 2);
											goto LAB_02c8e44c;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar19,Wardraft_Arsenal_IEconomyServer_TypeInfo,2);
		LAB_02c8e44c:
								(*pVVar7.methodPtr)(pWVar19,pSVar5,id,__this_01,pVVar7.method);
								return;
							}
						}
					}
				}
			}
			else if (this.pack != null) {
				lVar8 = Wardraft_Arsenal_DraftsStore.Deliver(this.pack.realMoneySku,id,pSVar5);
				pSVar13 = this.done;
				if (pSVar13 == null) {
					return;
				}
				UNRECOVERED_JUMPTABLE = (code *)pSVar13.invoke_impl;
				lVar6 = pSVar13.method_code;
				lVar9 = pSVar13.method;
				uVar10 = 0;
				goto LAB_02c8e214;
			}
		}
		LAB_02c8e478:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DraftsStore.<>c__DisplayClass14_1 // TypeDefIndex: 1948
{
	// Fields
	public long want; // 0x10
	public DraftsStore.<>c__DisplayClass14_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Buy>b__1(EconomyAnswer a)
	{
		int iVar1;
		System_String_o *what;
		bool bVar2;
		System_String_o *pSVar3;
		longlong lVar4;
		MethodInfo *method_00;
		undefined8 uVar5;
		longlong lVar6;
		longlong lVar7;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar8;
		Wardraft_Arsenal_DraftsStore___c__DisplayClass14_0_o *pWVar9;
		System_Action_DraftsStore_Outcome__long__o *pSVar10;
		System_String_o *sku;
		Wardraft_Arsenal_EconomyAnswer_o WStack_100;
		undefined1 auStack_a0 [96];

		pWVar8 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
		iVar1 = pWVar8._Busy_k__BackingField;
		if (cRam0000000005e0b631 == '\0') {
			func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
			cRam0000000005e0b631 = '\x01';
			pWVar8 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
		}
		pWVar8._Busy_k__BackingField = iVar1 + -1;
		func_0x05699ae0(auStack_a0,a,0x60);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		func_0x05699ae0(&WStack_100,auStack_a0,0x60);
		Wardraft_Arsenal_Economy.Apply(&WStack_100,method_00);
		what = "server delivery";
		pWVar9 = this.CS___8__locals1;
		if (pWVar9 != null) {
			if ((a.ok & 1U) != 0) {
				pSVar10 = pWVar9.done;
				if (pSVar10 == null) {
					return;
				}
				bVar2 = System_String.op_Equality(a.code,"AlreadyGranted");
				lVar6 = 0;
				if (!bVar2) {
					lVar6 = this.want;
				}
				UNRECOVERED_JUMPTABLE = (code *)pSVar10.invoke_impl;
				lVar4 = pSVar10.method_code;
				lVar7 = pSVar10.method;
				uVar5 = 0;
		LAB_02c8e6a4:
				(*UNRECOVERED_JUMPTABLE)(lVar4,uVar5,lVar6,lVar7);
				return;
			}
			if (pWVar9.pack != null) {
				sku = pWVar9.pack.realMoneySku;
				pSVar3 = "?";
				if (a.code != null) {
					pSVar3 = a.code;
				}
				pSVar3 = System_String.Concat("paid, but the DRAFTS server said ",pSVar3,": they arrive on the next start");
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo);
				}
				Wardraft_Arsenal_PurchaseErrors.Set(what,sku,0,0,pSVar3,in_x5);
				if (this.CS___8__locals1 != null) {
					pSVar10 = this.CS___8__locals1.done;
					if (pSVar10 == null) {
						return;
					}
					UNRECOVERED_JUMPTABLE = (code *)pSVar10.invoke_impl;
					lVar4 = pSVar10.method_code;
					lVar7 = pSVar10.method;
					uVar5 = 2;
					lVar6 = 0;
					goto LAB_02c8e6a4;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DraftsStore.<>c__DisplayClass15_0 // TypeDefIndex: 1949
{
	// Fields
	public string sku; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Deliver>b__0(bool ok)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		ppSVar1 = &"OK";
		if (!ok) {
			ppSVar1 = &"failed (retried on the next start)";
		}
		pSVar2 = System_String.Concat("[Drafts] consume '",this.sku,"': ",*ppSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DraftsStore.<>c__DisplayClass16_0 // TypeDefIndex: 1950
{
	// Fields
	public Action<int> done; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Recover>b__0(List<PendingPurchase> list)
	{
		Il2CppObject *sku;
		bool bVar1;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		longlong lVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_int__o *pSVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		System_String_o *pSStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		System_String_o *pSStack_58;
		int iStack_44;

		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._list = 0x0;
		pSStack_58 = 0x0;
		SStack_70._current = 0x0;
		iStack_44 = 0;
		if (list != null) {
			System_Collections_Generic_List<PendingPurchase>.GetEnumerator(&SStack_90,list,  Method_System_Collections_Generic_List<PendingPurchase>_GetEnumerator__);
			SStack_70._index = SStack_90._index;
			SStack_70._version = SStack_90._version;
			SStack_70._list = SStack_90._list;
			pSStack_58 = pSStack_78;
			SStack_70._current = SStack_90._current;
			while (bVar1 = System_Collections_Generic_List_Enumerator<PendingPurchase>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<PendingPurchase>_MoveNext__), pSVar3 = pSStack_58, sku = SStack_70._current, bVar1) {
				x = Wardraft_Arsenal_DraftsStore.PackOf(SStack_70._current,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (((!bVar1) && (bVar1 = System_String.IsNullOrEmpty(pSVar3), !bVar1)) && (lVar2 = Wardraft_Arsenal_DraftsStore.Deliver(sku,pSVar3,method_01), 0 < lVar2)) {
					iStack_44 = iStack_44 + 1;
				}
			}
			System_Collections_Generic_List_Enumerator<PendingPurchase>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<PendingPurchase>_Dispose__);
			if (0 < iStack_44) {
				pSVar3 = System_Int32.ToString((int)&iStack_44);
				pSVar3 = System_String.Concat("[Drafts] recovered ",pSVar3," unconsumed purchase(s).");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
		}
		pSVar4 = this.done;
		if (pSVar4 != null) {
			(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,iStack_44,pSVar4.method);
		}
		return;
	}
}

// Namespace: Wardraft.Arsenal
public static class DraftsStore // TypeDefIndex: 1951
{
	// Fields
	private static IConsumableStore current; // 0x0
	[CompilerGenerated]
	private static int <Busy>k__BackingField; // 0x8

	// Properties
	public static IConsumableStore Current { get; set; }
	public static int Busy { get; set; }

	// Methods

	public static IConsumableStore get_Current()
	{
		Wardraft_Arsenal_IConsumableStore_o *this;

		this = Wardraft_Arsenal_DraftsStore.current;
		if (this == null) {
			this =  func_0x02600c80(Wardraft_Arsenal_ConsumablesNotReady_TypeInfo);
			System_Object.ctor(this);
			Wardraft_Arsenal_DraftsStore.current = this;
			func_0x026009b8(Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields,this);
		}
		return this;
	}

	public static void set_Current(IConsumableStore value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar4;

		Wardraft_Arsenal_DraftsStore.current = value;
		pWVar4 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static string GrantKeyOf(string purchaseId)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;

		pSVar2 = "draft_";
		if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((purchaseId == null) || (purchaseId._stringLength == 0)) {
			purchaseId = pSVar2;
			if (bVar4) {
				purchaseId = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar2._stringLength;
			pSVar3 = func_0x026167fc(purchaseId._stringLength + iVar1);
			FUN_049b0c54(pSVar3,0,pSVar2);
			FUN_049b0c54(pSVar3,iVar1,purchaseId);
			purchaseId = pSVar3;
		}
		return purchaseId;
	}

	public static List<ArsenalItemDefinition> Packs()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_ArsenalItemDefinition__o *this;
		MethodInfo *method_00;
		Wardraft_Arsenal_ArsenalCatalog_o *x_00;
		System_Comparison_ArsenalItemDefinition__o **ppSVar4;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar5;
		System_Comparison_ArsenalItemDefinition__o *__this_00;
		Wardraft_Arsenal_DraftsStore___c_o *object;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		this =  func_0x02600c80(System_Collections_Generic_List<ArsenalItemDefinition>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,  Method_System_Collections_Generic_List<ArsenalItemDefinition>__ctor__);
		x_00 = Wardraft_Arsenal_ArsenalCatalog.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			return this;
		}
		if ((x_00 != null) && (x_00.items != null)) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,x_00.items,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._list = SStack_68._list;
			SStack_50._current = SStack_68._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__), x = SStack_50._current, bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					if ((*(int *)((long)x + 0x28) == 6) && (bVar3 = System_String.IsNullOrEmpty(*(System_String_o **)((long)x + 0x38)), pMVar2 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__, !bVar3)) {
						pWVar5 = this._items;
						this._version = this._version + 1;
						uVar1 = this._size;
						if (uVar1 < (uint)pWVar5.Length) {
							this._size = uVar1 + 1;
							pWVar5[(int)uVar1] = x;
							func_0x026009b8(pWVar5.m_Items + (int)uVar1,x);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(this,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
			if ((Wardraft_Arsenal_DraftsStore_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Arsenal_DraftsStore_<>c.__9__6_0;
			if (__this_00 == null) {
				if ((Wardraft_Arsenal_DraftsStore_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Arsenal_DraftsStore_<>c.__9;
				__this_00 =  func_0x02600c80(System_Comparison<ArsenalItemDefinition>_TypeInfo);
				System_Comparison<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Arsenal_DraftsStore_<>c_<Packs>b__6_0__, 0x0);
				ppSVar4 = &Wardraft_Arsenal_DraftsStore_<>c.__9__6_0;
				*ppSVar4 = __this_00;
				func_0x026009b8(ppSVar4,__this_00);
			}
			if (this != null) {
				System_Collections_Generic_List<object>.Sort(this, __this_00,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_Sort__);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	public static string PackLabel(string sku)
	{
		bool bVar1;
		System_String_o **ppSVar2;

		bVar1 = System_String.op_Equality(sku,"drafts_2500");
		if (bVar1) {
			ppSVar2 = &"+56% MORE";
		}
		else {
			bVar1 = System_String.op_Equality(sku,"drafts_5000");
			if (bVar1) {
				ppSVar2 = &"+92% MORE";
			}
			else {
				bVar1 = System_String.op_Equality(sku,"drafts_10000");
				ppSVar2 = &"BEST VALUE";
				if (!bVar1) {
					ppSVar2 = &"";
				}
			}
		}
		return *ppSVar2;
	}

	public static ArsenalItemDefinition PackOf(string sku)
	{
		bool bVar1;
		System_String_o *method_00;
		System_Collections_Generic_List_ArsenalItemDefinition__o *this;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		method_00 = sku;
		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		this = Wardraft_Arsenal_DraftsStore.Packs(method_00);
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__);
			pWVar2 = SStack_48._current;
			if (!bVar1) {
				pWVar2 = 0x0;
				break;
			}
			bVar1 = System_String.op_Equality(*(System_String_o **)((long)SStack_48._current + 0x38),sku);
		} while (!bVar1);
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
		return pWVar2;
	}

	public static string PriceText(ArsenalItemDefinition pack)
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Arsenal_IConsumableStore_o *pWVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar5;
		Wardraft_Arsenal_IConsumableStore_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pack,null);
		if (bVar2) {
			ppSVar5 = &"";
		}
		else {
			pWVar3 = Wardraft_Arsenal_DraftsStore.get_Current((ulong)bVar2);
			pWVar6 = pWVar3.klass;
			pSVar9 = pack.realMoneySku;
			uVar1._0_1_ = (pWVar6._2).rank;
			uVar1._1_1_ = (pWVar6._2).minimumAlignment;
			uVar7 = (ulong)uVar1;
			if (uVar7 != 0) {
				piVar8 = &((pWVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
						pVVar4 = pWVar6.vtable + (*piVar8 + 3);
						goto LAB_02c8cd50;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar3,Wardraft_Arsenal_IConsumableStore_TypeInfo,3);
		LAB_02c8cd50:
			pSVar9 = (*pVVar4.methodPtr)(pWVar3,pSVar9,pVVar4.method);
			bVar2 = System_String.IsNullOrEmpty(pSVar9);
			if (!bVar2) {
				return pSVar9;
			}
			ppSVar5 = &pack.fallbackPrice;
		}
		return *ppSVar5;
	}

	[CompilerGenerated]
	public static int get_Busy()
	{
		return Wardraft_Arsenal_DraftsStore._Busy_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Busy(int value)
	{
		Wardraft_Arsenal_DraftsStore._Busy_k__BackingField = value;
		return;
	}

	public static void Buy(ArsenalItemDefinition pack, Action<DraftsStore.Outcome, long> done)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		bool bVar4;
		Il2CppObject *this;
		undefined8 uVar5;
		Wardraft_Arsenal_PurchaseErrors_c *method_00;
		Wardraft_Arsenal_Economy_c *pWVar6;
		MethodInfo *method_01;
		Wardraft_Arsenal_IConsumableStore_o *pWVar7;
		System_Action_T1__T2__T3__T4__o *__this_00;
		VirtualInvokeData *pVVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		void *pvVar11;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar12;
		Wardraft_Arsenal_IConsumableStore_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		System_String_o *sku;
		Il2CppObject *pIVar16;
		void **ppvVar17;
		Il2CppClass *x;

		this =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_TypeInfo);
		System_Object.ctor(this);
		if (this == null) {
		LAB_02c8d1dc:
			ThrowNullReferenceException();
		}
		pIVar16 = this + 1;
		pIVar16.klass = pack;
		func_0x026009b8(pIVar16,pack);
		ppvVar17 = &this[1].monitor;
		*ppvVar17 = done;
		func_0x026009b8(ppvVar17,done);
		x = pIVar16.klass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			if (pIVar16.klass == null) goto LAB_02c8d1dc;
			bVar3 = System_String.IsNullOrEmpty(*(System_String_o **)&(pIVar16.klass._1).this_arg.bits);
			if (!bVar3) {
				method_00 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_Arsenal_PurchaseErrors.Clear(method_00);
				pWVar6 = Wardraft_Arsenal_Economy_TypeInfo;
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					pWVar6 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Arsenal_Economy.get_Active(pWVar6);
				if (!bVar3) {
					pWVar6 = Wardraft_Arsenal_Economy_TypeInfo;
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					bVar4 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar6);
					bVar3 = false;
					if (bVar4) {
						if (pIVar16.klass == null) goto LAB_02c8d1dc;
						sku = *(System_String_o **)&(pIVar16.klass._1).this_arg.bits;
						if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Arsenal_PurchaseErrors.Set("checkout",sku,0,0,"the DRAFTS server is unreachable, try again in a minute",in_x5);
						pvVar11 = *ppvVar17;
						if (pvVar11 == (void *)0x0) {
							return;
						}
						UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar11 + 0x18);
						uVar5 = *(undefined8 *)((long)pvVar11 + 0x40);
						uVar10 = *(undefined8 *)((long)pvVar11 + 0x28);
						uVar9 = 2;
						goto LAB_02c8cfec;
					}
				}
				method_01 = (ulong)bVar3;
				pWVar12 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
				iVar1 = pWVar12._Busy_k__BackingField;
				if (cRam0000000005e0b631 == '\0') {
					method_01 = func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
					cRam0000000005e0b631 = '\x01';
					pWVar12 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
				}
				pWVar12._Busy_k__BackingField = iVar1 + 1;
				pWVar7 = Wardraft_Arsenal_DraftsStore.get_Current(method_01);
				if (pIVar16.klass != null) {
					uVar5 = *(undefined8 *)&(pIVar16.klass._1).this_arg.bits;
					__this_00 =  func_0x02600c80(System_Action<bool,_string,_bool,_string>_TypeInfo);
					System_Action<bool,_object,_bool,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_<Buy>b__0__, 0x0);
					if (pWVar7 != null) {
						pWVar13 = pWVar7.klass;
						uVar2._0_1_ = (pWVar13._2).rank;
						uVar2._1_1_ = (pWVar13._2).minimumAlignment;
						uVar14 = (ulong)uVar2;
						if (uVar14 != 0) {
							piVar15 = &((pWVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
									pVVar8 = pWVar13.vtable + *piVar15;
									goto LAB_02c8d1bc;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IConsumableStore_TypeInfo,0);
		LAB_02c8d1bc:
						(*pVVar8.methodPtr)(pWVar7,uVar5,__this_00,pVVar8.method);
						return;
					}
				}
				goto LAB_02c8d1dc;
			}
		}
		pvVar11 = *ppvVar17;
		if (pvVar11 == (void *)0x0) {
			return;
		}
		UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar11 + 0x18);
		uVar5 = *(undefined8 *)((long)pvVar11 + 0x40);
		uVar10 = *(undefined8 *)((long)pvVar11 + 0x28);
		uVar9 = 3;
		LAB_02c8cfec:
		(*UNRECOVERED_JUMPTABLE)(uVar5,uVar9,0,uVar10);
		return;
	}

	private static long Deliver(string sku, string purchaseId)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		bool bVar4;
		Il2CppObject *this;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		Wardraft_Arsenal_Economy_c *method_00;
		System_Action_EconomyAnswer__o *__this_00;
		VirtualInvokeData *pVVar5;
		MethodInfo *method_01;
		System_String_o *pSVar6;
		Wardraft_Arsenal_IConsumableStore_o *pWVar7;
		System_Action_bool__o *__this_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Wardraft_Arsenal_IEconomyServer_c *pWVar8;
		Wardraft_Arsenal_IConsumableStore_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		longlong amount;
		Il2CppClass *pIVar12;
		Il2CppObject *pIVar13;
		Wardraft_Arsenal_IEconomyServer_o *pWVar14;

		this =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass15_0_TypeInfo);
		System_Object.ctor(this);
		if (this == null) {
		LAB_02c8dd3c:
			ThrowNullReferenceException();
		}
		pIVar13 = this + 1;
		pIVar13.klass = sku;
		func_0x026009b8(pIVar13,sku);
		x = Wardraft_Arsenal_DraftsStore.PackOf(pIVar13.klass,method_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_04 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		amount = 0;
		if (bVar4) {
			if (x == null) goto LAB_02c8dd3c;
			amount = (longlong)x.creditsGranted;
		}
		method_00 = Wardraft_Arsenal_Economy_TypeInfo;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
		method_01 = (ulong)bVar4;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
		}
		if (bVar4) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pIVar12 = pIVar13.klass;
			pWVar14 = Wardraft_Arsenal_Economy._Server_k__BackingField;
			__this_00 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
			System_Action<EconomyAnswer>.ctor(__this_00,0x0,(longlong)Method_Wardraft_Arsenal_Economy_Apply__, 0x0);
			if (pWVar14 == null) goto LAB_02c8dd3c;
			pWVar8 = pWVar14.klass;
			uVar1._0_1_ = (pWVar8._2).rank;
			uVar1._1_1_ = (pWVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar11 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
						pVVar5 = pWVar8.vtable + (*piVar11 + 2);
						goto LAB_02c8dc4c;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Arsenal_IEconomyServer_TypeInfo,2);
		LAB_02c8dc4c:
			(*pVVar5.methodPtr)(pWVar14,pIVar12,purchaseId,__this_00,pVVar5.method);
		}
		else {
			bVar4 = Wardraft_Arsenal_Economy.get_ServerBacked(method_01);
			if (bVar4) {
				pSVar6 = System_String.Concat("[Drafts] '",pIVar13.klass, "' waits for the server (pending on the store).");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar6);
				amount = 0;
			}
			else {
				if (amount < 1) {
					bVar3 = false;
				}
				else {
					pSVar6 = Wardraft_Arsenal_DraftsStore.GrantKeyOf(purchaseId,method_03);
					bVar4 = Wardraft_Arsenal_Wallet.GrantOnce(pSVar6,amount,method_04);
					bVar3 = bVar4;
				}
				pWVar7 = Wardraft_Arsenal_DraftsStore.get_Current((ulong)bVar4);
				pIVar12 = this[1].klass;
				__this_01 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(__this_01,this, (longlong)Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass15_0_<Deliver>b__0__,null);
				if (pWVar7 == null) goto LAB_02c8dd3c;
				pWVar9 = pWVar7.klass;
				uVar2._0_1_ = (pWVar9._2).rank;
				uVar2._1_1_ = (pWVar9._2).minimumAlignment;
				uVar10 = (ulong)uVar2;
				if (uVar10 != 0) {
					piVar11 = &((pWVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
							pVVar5 = pWVar9.vtable + (*piVar11 + 1);
							goto LAB_02c8dd08;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IConsumableStore_TypeInfo,1);
		LAB_02c8dd08:
				(*pVVar5.methodPtr)(pWVar7,pIVar12,purchaseId,__this_01,pVVar5.method);
				if (!bVar3) {
					amount = 0;
				}
			}
		}
		return amount;
	}

	public static void Recover(Action<int> done)
	{
		ushort uVar1;
		Il2CppObject *this;
		MethodInfo *method_00;
		Wardraft_Arsenal_IConsumableStore_o *pWVar2;
		System_Action_object__o *__this_00;
		VirtualInvokeData *pVVar3;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_IConsumableStore_c *pWVar4;
		ulong uVar5;
		int *piVar6;

		this =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass16_0_TypeInfo,method);
		System_Object.ctor(this);
		if (this != null) {
			this[1].klass = done;
			method_00 = func_0x026009b8(this + 1,done);
			pWVar2 = Wardraft_Arsenal_DraftsStore.get_Current(method_00);
			__this_00 =  func_0x02600c80(System_Action<List<PendingPurchase>>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass16_0_<Recover>b__0__, 0x0);
			if (pWVar2 != null) {
				pWVar4 = pWVar2.klass;
				uVar1._0_1_ = (pWVar4._2).rank;
				uVar1._1_1_ = (pWVar4._2).minimumAlignment;
				uVar5 = (ulong)uVar1;
				if (uVar5 != 0) {
					piVar6 = &((pWVar4._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
							pVVar3 = pWVar4.vtable + (*piVar6 + 2);
							goto LAB_02c8de60;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar2,Wardraft_Arsenal_IConsumableStore_TypeInfo,2);
		LAB_02c8de60:
				(*pVVar3.methodPtr)(pWVar2,__this_00,pVVar3.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

