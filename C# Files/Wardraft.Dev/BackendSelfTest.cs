// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class BackendSelfTest.FakeStore : IEntitlements, IPurchaseInfo, IStorePrices // TypeDefIndex: 794
{
	// Fields
	public readonly HashSet<string> owned; // 0x10
	public string next; // 0x18
	public string purchaseId; // 0x20
	[CompilerGenerated]
	private Action<string> Changed; // 0x28
	[CompilerGenerated]
	private Action PricesChanged; // 0x30
	[CompilerGenerated]
	private string <LastError>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <LastCancelled>k__BackingField; // 0x40

	// Properties
	public string LastError { get; set; }
	public bool LastCancelled { get; set; }

	// Methods

	[CompilerGenerated]
	public void add_Changed(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		System_Action_string__o *a;

		a = this.Changed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Changed(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		System_Action_string__o *source;

		source = this.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_PricesChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.PricesChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.PricesChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_PricesChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.PricesChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.PricesChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public bool Owns(string sku)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		int iVar4;
		System_Collections_Generic_HashSet_string__o *pSVar5;
		VirtualInvokeData *pVVar6;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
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

		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar5 = this.owned;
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
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02600b5c(__this_00,pMVar3);
					}
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					uVar16 = pSVar15[uVar16].next;
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar16);
			}
		}
		return false;
	}

	public string PurchaseIdOf(string sku)
	{
		bool bVar1;
		System_String_o *pSVar2;

		if (this.owned != null) {
			bVar1 = System_Collections_Generic_HashSet<object>.Contains(this.owned, sku,  Method_System_Collections_Generic_HashSet<string>_Contains__);
			if (bVar1) {
				pSVar2 = this.purchaseId;
			}
			else {
				pSVar2 = 0x0;
			}
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public string get_LastError()
	{
		return this._LastError_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastError(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._LastError_k__BackingField;
		*ppSVar4 = value;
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

	[CompilerGenerated]
	public bool get_LastCancelled()
	{
		return this._LastCancelled_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastCancelled(bool value)
	{
		this._LastCancelled_k__BackingField = value;
		return;
	}

	public string PriceOf(string sku)
	{
		return "2,49 €";
	}

	public void Purchase(string sku, Action<bool> done)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		ulong uVar3;
		longlong lVar4;
		undefined8 uVar5;
		longlong lVar6;
		code *UNRECOVERED_JUMPTABLE;
		System_Action_string__o *pSVar7;
		System_String_o **ppSVar8;

		ppSVar8 = &this.next;
		bVar2 = System_String.op_Equality(*ppSVar8,"cancel");
		this._LastCancelled_k__BackingField = bVar2;
		bVar2 = System_String.op_Equality(*ppSVar8,"ok");
		ppSVar1 = &"";
		if (!bVar2) {
			ppSVar1 = ppSVar8;
		}
		this._LastError_k__BackingField = *ppSVar1;
		func_0x026009b8();
		bVar2 = System_String.op_Equality(*ppSVar8,"ok");
		uVar3 = (ulong)bVar2;
		if (bVar2) {
			uVar3 = 0;
			if (this.owned != null) {
				bVar2 = System_Collections_Generic_HashSet<object>.Add(this.owned, sku,  Method_System_Collections_Generic_HashSet<string>_Add__);
				uVar3 = (ulong)bVar2;
				pSVar7 = this.Changed;
				if (pSVar7 != null) {
					uVar3 = (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,sku,pSVar7.method);
				}
				if (done != null) {
					UNRECOVERED_JUMPTABLE = (code *)done.invoke_impl;
					lVar4 = done.method_code;
					lVar6 = done.method;
					uVar5 = 1;
					goto LAB_028e8410;
				}
			}
		}
		else if (done != null) {
			UNRECOVERED_JUMPTABLE = (code *)done.invoke_impl;
			lVar4 = done.method_code;
			lVar6 = done.method;
			uVar5 = 0;
		LAB_028e8410:
			(*UNRECOVERED_JUMPTABLE)(lVar4,uVar5,lVar6);
			return;
		}
		ThrowNullReferenceException(uVar3);
	}

	public void Raise()
	{
		System_Action_o *pSVar1;

		pSVar1 = this.PricesChanged;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_HashSet_object__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo,method);
		System_Collections_Generic_HashSet<object>.ctor(__this_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.owned = __this_00;
		func_0x026009b8(&this.owned,__this_00);
		this.next = "ok";
		func_0x026009b8();
		this.purchaseId = "TEST123";
		func_0x026009b8();
		this._LastError_k__BackingField = "";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BackendSelfTest.<>c // TypeDefIndex: 795
{
	// Fields
	public static readonly BackendSelfTest.<>c <>9; // 0x0
	public static Action<bool> <>9__21_5; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BackendSelfTest___c_o *this;
		Wardraft_Dev_BackendSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_BackendSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_BackendSelfTest_<>c_TypeInfo.static_fields;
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

	internal void <RunC>b__21_5(bool x)
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 796
{
	// Fields
	public bool ok; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunB>b__0(bool x)
	{
		this.ok = x;
		return;
	}

	internal void <RunB>b__1(bool x)
	{
		this.ok = x;
		return;
	}

	internal void <RunB>b__2(bool x)
	{
		this.ok = x;
		return;
	}

	internal void <RunB>b__3(bool x)
	{
		this.ok = x;
		return;
	}

	internal void <RunB>b__4(bool x)
	{
		this.ok = x;
		return;
	}

	internal void <RunB>b__5(bool x)
	{
		this.ok = x;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 797
{
	// Fields
	public LoginOutcome outc; // 0x10
	public string pid; // 0x18
	public string err; // 0x20
	public bool done; // 0x28
	public bool loadOffline; // 0x29

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunC>b__0(LoginOutcome o, string id, string e)
	{
		this.outc = o;
		this.pid = id;
		func_0x026009b8(&this.pid,id);
		this.err = e;
		func_0x026009b8(&this.err,e);
		this.done = true;
		return;
	}

	internal void <RunC>b__1(LoginOutcome o, string id, string e)
	{
		this.outc = o;
		this.done = true;
		return;
	}

	internal void <RunC>b__2(SaveLoadOutcome o, string j)
	{
		this.loadOffline = o == 2;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<>c__DisplayClass21_1 // TypeDefIndex: 798
{
	// Fields
	public bool sOk; // 0x10
	public SaveLoadOutcome lo; // 0x14
	public string back; // 0x18
	public BackendSelfTest.<>c__DisplayClass21_0 CS$<>8__locals1; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunC>b__3(bool x)
	{
		this.sOk = x;
		if (this.CS___8__locals1 != null) {
			this.CS___8__locals1.done = true;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <RunC>b__4(SaveLoadOutcome o, string j)
	{
		this.back = j;
		this.lo = o;
		func_0x026009b8(&this.back,j);
		if (this.CS___8__locals1 != null) {
			this.CS___8__locals1.done = true;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 799
{
	// Fields
	public Nullable<bool> res; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunF>b__0(bool ok)
	{
		System_Nullable_bool__o aSStack_24 [2];

		aSStack_24[0].hasValue = false;
		aSStack_24[0].value = false;
		System_Nullable<bool>.ctor(aSStack_24,ok,Method_System_Nullable<bool>__ctor__);
		this.res = aSStack_24[0];
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<RunC>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 800
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BackendSelfTest <>4__this; // 0x20
	private BackendSelfTest.<>c__DisplayClass21_0 <>8__1; // 0x28
	private BackendSelfTest.<>c__DisplayClass21_1 <>8__2; // 0x30
	private PlayFabAccount <acc>5__2; // 0x38
	private string <testId>5__3; // 0x40
	private float <until>5__4; // 0x48
	private PlayFabSave <save>5__5; // 0x50
	private CloudSave <c>5__6; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Backend_PlayFabAccount_o *pWVar5;
		System_String_o *pSVar6;
		System_String_array *owned;
		Wardraft_Backend_CloudSave_o *pWVar7;
		Il2CppObject *pIVar8;
		Il2CppObject *arg1;
		System_String_o *pSVar9;
		System_String_o *b;
		Il2CppObject *arg2;
		System_Action_bool__o **ppSVar10;
		System_Action_T1__T2__T3__o *pSVar11;
		System_Action_T1__T2__o *pSVar12;
		PlayFab_PlayFabError_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar13;
		MethodInfo *in_x4;
		Wardraft_Dev_BackendSelfTest___c__DisplayClass21_1_o *pWVar14;
		Wardraft_Dev_BackendSelfTest_o *__this_00;
		Wardraft_Dev_BackendSelfTest___c__DisplayClass21_0_o **ppWVar15;
		Wardraft_Dev_BackendSelfTest___c__DisplayClass21_1_o **ppWVar16;
		Wardraft_Dev_BackendSelfTest___c__DisplayClass21_0_o *pWVar17;
		Wardraft_Backend_PlayFabSave_o **ppWVar18;
		Wardraft_Backend_CloudSave_o **ppWVar19;
		Wardraft_Backend_PlayFabSave_o *pWVar20;
		System_Action_bool__o *pSVar21;
		Wardraft_Dev_BackendSelfTest___c_o *object;
		float fVar22;
		undefined1 auStack_6c [4];
		System_DateTime_o SStack_68;
		int iStack_58;
		undefined4 uStack_54;

		uStack_54 = 0;
		SStack_68._dateData = 0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar17 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_0_TypeInfo);
			System_Object.ctor(pWVar17);
			ppWVar15 = &this.__8__1;
			*ppWVar15 = pWVar17;
			func_0x026009b8(ppWVar15,pWVar17);
			if ((__this_00 == null) || (__this_00.r == null)) goto code_r0x028e9544;
			System_Text_StringBuilder.AppendLine(__this_00.r,"-- C real PlayFab (title 18F10D)");
			pWVar5 =  func_0x02600c80(Wardraft_Backend_PlayFabAccount_TypeInfo);
			Wardraft_Backend_PlayFabAccount.ctor(pWVar5);
			this._acc_5__2 = pWVar5;
			func_0x026009b8(&this._acc_5__2,pWVar5);
			pWVar17 = this.__8__1;
			if (pWVar17 == null) goto code_r0x028e9544;
			pWVar17.done = false;
			pWVar17.outc = 3;
			pWVar17.pid = "";
			func_0x026009b8();
			if (*ppWVar15 == null) goto code_r0x028e9544;
			(*ppWVar15).err = "";
			func_0x026009b8();
			pSVar6 = UnityEngine_SystemInfo.get_deviceUniqueIdentifier();
			if (pSVar6 == null) goto code_r0x028e9544;
			uStack_54 = (*(pSVar6.klass.vtable)._2_GetHashCode.methodPtr) (pSVar6,(pSVar6.klass.vtable)._2_GetHashCode.method);
			pSVar6 = System_Int32.ToString((int)&uStack_54,"x");
			pSVar6 = System_String.Concat("wd_bst_",pSVar6);
			this._testId_5__3 = pSVar6;
			func_0x026009b8(&this._testId_5__3,pSVar6);
			pWVar5 = this._acc_5__2;
			pSVar6 = this._testId_5__3;
			pWVar17 = this.__8__1;
			pSVar11 =  func_0x02600c80(System_Action<LoginOutcome,_string,_string>_TypeInfo);
			System_Action<Int32Enum,_object,_object>.ctor(pSVar11,pWVar17, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_0_<RunC>b__0__, 0x0);
			if (pWVar5 == null) goto code_r0x028e9544;
			Wardraft_Backend_PlayFabAccount.Login(pWVar5,pSVar6,pSVar11);
			fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__4 = fVar22 + 20.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x028e8fb4;
		case 3:
			this.__1__state = -1;
			goto code_r0x028e9080;
		case 4:
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			}
			if ((Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) || (bVar2 = Wardraft_Backend_BackendNotice.get_Showing(), !bVar2)) {
		joined_r0x028e9540:
				bVar2 = false;
			}
			else {
				pSVar6 = Wardraft_Backend_BackendNotice.get_Message();
				if (pSVar6 == null) goto code_r0x028e9544;
				bVar2 = System_String.Contains(pSVar6,"banned");
				if (!bVar2) goto joined_r0x028e9540;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Destinations.ForceOffline != false;
			}
			if (__this_00 != null) {
				Wardraft_Dev_BackendSelfTest.Check(__this_00,bVar2,"C banned: \"This account is banned\" screen + no multiplayer (sessions forced offline)",in_x3);
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot.TestReset();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 5;
				goto code_r0x028e94bc;
			}
			goto code_r0x028e9544;
		case 5:
			this.__1__state = -1;
			bVar2 = Wardraft_Backend_BackendNotice.get_Showing();
			if (bVar2) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_BackendBoot._Banned_k__BackingField == false;
			}
			if (__this_00 != null) {
				Wardraft_Dev_BackendSelfTest.Check(__this_00,bVar2,"C (test reset)",in_x3);
				return false;
			}
			goto code_r0x028e9544;
		}
		pWVar17 = this.__8__1;
		if (pWVar17 == null) goto code_r0x028e9544;
		if (pWVar17.done == false) {
			fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar22 < this._until_5__4) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pWVar17 = this.__8__1;
			if (pWVar17 == null) goto code_r0x028e9544;
		}
		iVar4 = pWVar17.outc;
		bVar2 = false;
		if ((pWVar17.done != false) && (iVar4 == 0)) {
			if (pWVar17.pid == null) goto code_r0x028e9544;
			bVar2 = 0 < pWVar17.pid._stringLength;
			iVar4 = 0;
		}
		iStack_58 = iVar4;
		pIVar8 = func_0x02600b74(Wardraft_Backend_LoginOutcome_TypeInfo,&iStack_58);
		pWVar17 = this.__8__1;
		if (pWVar17 == null) goto code_r0x028e9544;
		pMVar13 = 0x0;
		ppSVar1 = &"";
		if (pWVar17.outc != 0) {
			ppSVar1 = &pWVar17.err;
		}
		pSVar6 = System_String.Format("C login with a test custom id: {0} {1}",pIVar8,*ppSVar1);
		if (__this_00 == null) goto code_r0x028e9544;
		Wardraft_Dev_BackendSelfTest.Check(__this_00,bVar2,pSVar6,pMVar13);
		pWVar17 = this.__8__1;
		if (pWVar17 == null) goto code_r0x028e9544;
		if (pWVar17.outc == 0) {
			pWVar14 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_1_TypeInfo);
			System_Object.ctor(pWVar14);
			ppWVar16 = &this.__8__2;
			*ppWVar16 = pWVar14;
			func_0x026009b8(ppWVar16,pWVar14);
			if (*ppWVar16 == null) goto code_r0x028e9544;
			(*ppWVar16).CS___8__locals1 = this.__8__1;
			func_0x026009b8();
			pWVar20 =  func_0x02600c80(Wardraft_Backend_PlayFabSave_TypeInfo);
			Wardraft_Backend_PlayFabSave.ctor(pWVar20);
			ppWVar18 = &this._save_5__5;
			*ppWVar18 = pWVar20;
			func_0x026009b8(ppWVar18,pWVar20);
			owned = func_0x02600adc(string___TypeInfo,1);
			if (owned == null) goto code_r0x028e9544;
			owned[0] = "x";
			func_0x026009b8();
			if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Dev_BackendSelfTest.S(0x10e1,7,"SELFTEST",owned,in_x4);
			ppWVar19 = &this._c_5__6;
			*ppWVar19 = pWVar7;
			func_0x026009b8(ppWVar19,pWVar7);
			pWVar7 = *ppWVar19;
			if (pWVar7 == null) goto code_r0x028e9544;
			pWVar7.rev = 99;
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_68 = System_DateTime.get_UtcNow();
			pSVar6 = System_DateTime.ToString(&SStack_68,"o");
			pWVar7.savedAt = pSVar6;
			func_0x026009b8(&pWVar7.savedAt,pSVar6);
			pWVar14 = *ppWVar16;
			if (pWVar14 == null) goto code_r0x028e9544;
			pWVar14.sOk = false;
			if (pWVar14.CS___8__locals1 == null) goto code_r0x028e9544;
			pWVar14.CS___8__locals1.done = false;
			if (*ppWVar19 == null) goto code_r0x028e9544;
			pWVar20 = *ppWVar18;
			pSVar6 = Wardraft_Backend_CloudSave.ToJson(*ppWVar19);
			pWVar14 = *ppWVar16;
			pSVar21 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar21,pWVar14, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_1_<RunC>b__3__, 0x0);
			if (pWVar20 == null) goto code_r0x028e9544;
			Wardraft_Backend_PlayFabSave.Save(pWVar20,pSVar6,pSVar21);
			fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__4 = fVar22 + 20.0;
		code_r0x028e8fb4:
			pWVar14 = this.__8__2;
			if ((pWVar14 == null) || (pWVar14.CS___8__locals1 == null)) goto code_r0x028e9544;
			if (pWVar14.CS___8__locals1.done == false) {
				fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar22 < this._until_5__4) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar4 = 2;
					goto code_r0x028e94bc;
				}
				pWVar14 = this.__8__2;
				if (pWVar14 == null) goto code_r0x028e9544;
			}
			pWVar14.back = 0x0;
			func_0x026009b8(&pWVar14.back,0);
			pWVar14 = this.__8__2;
			if (pWVar14 == null) goto code_r0x028e9544;
			pWVar14.lo = 3;
			if (pWVar14.CS___8__locals1 == null) goto code_r0x028e9544;
			pWVar14.CS___8__locals1.done = false;
			pWVar20 = this._save_5__5;
			pSVar12 =  func_0x02600c80(System_Action<SaveLoadOutcome,_string>_TypeInfo);
			System_Action<Int32Enum,_object>.ctor(pSVar12,pWVar14, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_1_<RunC>b__4__, 0x0);
			if (pWVar20 == null) goto code_r0x028e9544;
			Wardraft_Backend_PlayFabSave.Load(pWVar20,pSVar12);
			fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__4 = fVar22 + 20.0;
		code_r0x028e9080:
			ppWVar16 = &this.__8__2;
			pWVar14 = *ppWVar16;
			if ((pWVar14 == null) || (pWVar14.CS___8__locals1 == null)) goto code_r0x028e9544;
			if (pWVar14.CS___8__locals1.done == false) {
				fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar22 < this._until_5__4) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar4 = 3;
					goto code_r0x028e94bc;
				}
				pWVar14 = *ppWVar16;
				if (pWVar14 == null) goto code_r0x028e9544;
			}
			pSVar6 = pWVar14.back;
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Backend_CloudSave.FromJson(pSVar6);
			pWVar14 = *ppWVar16;
			if (pWVar14 == null) goto code_r0x028e9544;
			if ((pWVar14.sOk == false) || (pWVar14.lo != 0)) {
				bVar2 = false;
			}
			else if (pWVar7 == null) {
				bVar2 = false;
			}
			else {
				pSVar6 = Wardraft_Backend_CloudSave.ContentJson(pWVar7);
				if (this._c_5__6 == null) goto code_r0x028e9544;
				pSVar9 = Wardraft_Backend_CloudSave.ContentJson(this._c_5__6);
				bVar2 = System_String.op_Equality(pSVar6,pSVar9);
				if (bVar2) {
					bVar2 = pWVar7.rev == 99;
				}
				else {
					bVar2 = false;
				}
			}
			if (*ppWVar16 == null) goto code_r0x028e9544;
			auStack_6c[0] = (*ppWVar16).sOk;
			pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_6c);
			if (*ppWVar16 == null) goto code_r0x028e9544;
			iStack_58 = (*ppWVar16).lo;
			arg1 = func_0x02600b74(Wardraft_Backend_SaveLoadOutcome_TypeInfo,&iStack_58);
			pSVar6 = "C save -> load round trip (save {0}, load {1}, equal {2})";
			if (pWVar7 == null) {
				bVar3 = false;
			}
			else {
				pSVar9 = Wardraft_Backend_CloudSave.ContentJson(pWVar7);
				if (this._c_5__6 == null) goto code_r0x028e9544;
				b = Wardraft_Backend_CloudSave.ContentJson(this._c_5__6);
				bVar3 = System_String.op_Equality(pSVar9,b);
			}
			iStack_58 = CONCAT31(iStack_58._1_3_,bVar3);
			arg2 = func_0x02600b74(bool_TypeInfo,&iStack_58);
			pSVar6 = System_String.Format(pSVar6,pIVar8,arg1,arg2);
			if (__this_00 == null) goto code_r0x028e9544;
			Wardraft_Dev_BackendSelfTest.Check(__this_00,bVar2,pSVar6,arg2);
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_SaveSync.ResetLocalSyncState();
			pWVar20 = this._save_5__5;
			if ((Wardraft_Dev_BackendSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = "";
			pSVar21 = Wardraft_Dev_BackendSelfTest_<>c.__9__21_5;
			if (pSVar21 == null) {
				if ((Wardraft_Dev_BackendSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_BackendSelfTest_<>c.__9;
				pSVar21 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar21,object, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c_<RunC>b__21_5__, 0x0);
				ppSVar10 = &Wardraft_Dev_BackendSelfTest_<>c.__9__21_5;
				*ppSVar10 = pSVar21;
				func_0x026009b8(ppSVar10,pSVar21);
			}
			if (pWVar20 == null) goto code_r0x028e9544;
			Wardraft_Backend_PlayFabSave.Save(pWVar20,pSVar6,pSVar21);
			this.__8__2 = 0x0;
			func_0x026009b8(ppWVar16,0);
			this._save_5__5 = 0x0;
			func_0x026009b8(&this._save_5__5,0);
			this._c_5__6 = 0x0;
			func_0x026009b8(&this._c_5__6,0);
			pWVar17 = this.__8__1;
			Wardraft_Backend_PlayFabAccount.SimulateOffline = true;
			if (pWVar17 == null) goto code_r0x028e9544;
		}
		else {
			Wardraft_Backend_PlayFabAccount.SimulateOffline = true;
		}
		pWVar17.done = false;
		pWVar5 = this._acc_5__2;
		pSVar6 = this._testId_5__3;
		pSVar11 =  func_0x02600c80(System_Action<LoginOutcome,_string,_string>_TypeInfo);
		System_Action<Int32Enum,_object,_object>.ctor(pSVar11,pWVar17, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_0_<RunC>b__1__, 0x0);
		if (pWVar5 != null) {
			Wardraft_Backend_PlayFabAccount.Login(pWVar5,pSVar6,pSVar11);
			if (this.__8__1 != null) {
				this.__8__1.loadOffline = false;
				pWVar20 =  func_0x02600c80(Wardraft_Backend_PlayFabSave_TypeInfo);
				Wardraft_Backend_PlayFabSave.ctor(pWVar20);
				pWVar17 = this.__8__1;
				pSVar12 =  func_0x02600c80(System_Action<SaveLoadOutcome,_string>_TypeInfo);
				pMVar13 = 0x0;
				System_Action<Int32Enum,_object>.ctor(pSVar12,pWVar17, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass21_0_<RunC>b__2__, 0x0);
				if (pWVar20 != null) {
					Wardraft_Backend_PlayFabSave.Load(pWVar20,pSVar12);
					Wardraft_Backend_PlayFabAccount.SimulateOffline = false;
					pWVar17 = this.__8__1;
					if ((pWVar17 != null) && (__this_00 != null)) {
						Wardraft_Dev_BackendSelfTest.Check(__this_00,(bool)(pWVar17.outc == 2 & pWVar17.loadOffline), "C simulated no network: login + load = Offline (the game keeps the local save)",pMVar13);
						e = func_0x02600c80(PlayFab_PlayFabError_TypeInfo);
						FUN_04d29510(e,0);
						if (e != null) {
							e.Error = 0x3ea;
							e.HttpCode = 0x193;
							iVar4 = Wardraft_Backend_PlayFabAccount.Classify(e);
							Wardraft_Dev_BackendSelfTest.Check(__this_00,iVar4 == 1,"C banned-login mock classified as Banned",pMVar13);
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Backend_BackendBoot.SetBanned(null);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar4 = 4;
		code_r0x028e94bc:
							this.__1__state = iVar4;
							return true;
						}
					}
				}
			}
		}
		code_r0x028e9544:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BackendSelfTest_<RunC>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<RunD>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 801
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BackendSelfTest <>4__this; // 0x20
	private BackendSelfTest.FakeStore <store>5__2; // 0x28
	private BundleDefinition <bundle>5__3; // 0x30
	private long <before>5__4; // 0x38
	private GameObject <go>5__5; // 0x40
	private BundleStation <st>5__6; // 0x48
	private GameObject <go2>5__7; // 0x50
	private BundleStation <st2>5__8; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Il2CppType *handle;
		bool bVar1;
		Wardraft_Arsenal_IEntitlements_o **ppWVar2;
		System_Type_o *__this_00;
		System_Reflection_MethodInfo_o *left;
		System_String_o *pSVar3;
		longlong lVar4;
		System_String_array *values;
		System_String_o *str1;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		UnityEngine_GameObject_o *pUVar5;
		Wardraft_CargoPlane_Shop_BundleStation_o *pWVar6;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_BundleDefinition_o *pWVar7;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar8;
		Wardraft_CargoPlane_Shop_BundleStation_StaticFields *pWVar9;
		Wardraft_Arsenal_BundleDefinition_o *pWVar10;
		Wardraft_Dev_BackendSelfTest_o *__this_01;
		UnityEngine_Object_o *obj;
		Wardraft_Arsenal_BundleDefinition_o **ppWVar11;
		UnityEngine_GameObject_o **ppUVar12;
		Wardraft_Dev_BackendSelfTest_FakeStore_o *pWVar13;
		long lVar14;
		Wardraft_CargoPlane_Shop_BundleStation_o **ppWVar15;
		Wardraft_Dev_BackendSelfTest_FakeStore_o **ppWVar16;
		undefined1 auVar17 [16];
		longlong lStack_48;
		ulong uStack_38;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 1:
			this.__1__state = -1;
			handle = Wardraft_CargoPlane_Shop_BundleStation_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo,method);
			}
			__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (__this_00 == null) goto code_r0x028ea2f4;
			pMVar8 = 0x0;
			left = System_Type.GetMethod(__this_00,"PriceText",0x24);
			bVar1 = System_Reflection_MethodInfo.op_Inequality(left,null);
			pSVar3 = "?";
			if (bVar1) {
				if (left == null) goto code_r0x028ea2f4;
				pMVar8 = 0x0;
				pSVar3 =  System_Reflection_MethodBase.Invoke(left,this._st_5__6, 0x0);
				if ((pSVar3 != null) && (pSVar3.klass != string_TypeInfo)) {
					ThrowInvalidCastException(pSVar3);
				}
			}
			bVar1 = System_String.op_Equality(pSVar3,"2,49 €");
			if (bVar1) {
				pWVar10 = this._bundle_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
				if (!bVar1) goto code_r0x028e9af4;
				if (this._bundle_5__3 == null) goto code_r0x028ea2f4;
				bVar1 = System_String.op_Equality(this._bundle_5__3.sku,"gore_bundle");
			}
			else {
		code_r0x028e9af4:
				bVar1 = false;
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values == null) goto code_r0x028ea2f4;
			if ((int)values.Length == 0) {
		code_r0x028ea2f8:
				ThrowIndexOutOfRangeException();
			}
			values[0] = "D the key shows the store's localised price ('";
			func_0x026009b8(values.m_Items);
			if ((uint)values.Length < 2) goto code_r0x028ea2f8;
			values[1] = pSVar3;
			func_0x026009b8(values.m_Items + 1,pSVar3);
			if ((uint)values.Length < 3) goto code_r0x028ea2f8;
			values[2] = "', fallback '";
			func_0x026009b8();
			if (this._bundle_5__3 == null) {
				pSVar3 = 0x0;
			}
			else {
				pSVar3 = this._bundle_5__3.priceText;
			}
			if ((uint)values.Length < 4) goto code_r0x028ea2f8;
			values[3] = pSVar3;
			func_0x026009b8(values.m_Items + 3);
			if ((uint)values.Length < 5) goto code_r0x028ea2f8;
			values[4] = "'), SKU from data '";
			func_0x026009b8();
			if (this._bundle_5__3 == null) {
				pSVar3 = 0x0;
			}
			else {
				pSVar3 = this._bundle_5__3.sku;
			}
			if ((uint)values.Length < 6) goto code_r0x028ea2f8;
			values[5] = pSVar3;
			func_0x026009b8(values.m_Items + 5);
			if ((uint)values.Length < 7) goto code_r0x028ea2f8;
			values[6] = "'";
			func_0x026009b8();
			pSVar3 = System_String.Concat(values);
			if (__this_01 != null) {
				Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,pSVar3,pMVar8);
				if (this._store_5__2 != null) {
					this._store_5__2.next = "cancel";
					func_0x026009b8();
					if (this._st_5__6 != null) {
						Wardraft_CargoPlane_Shop_BundleStation.PressBuy(this._st_5__6);
						if ((this._bundle_5__3 != null) && (this._store_5__2 != null)) {
							bVar1 = Wardraft_Dev_BackendSelfTest_FakeStore.Owns(this._store_5__2,this._bundle_5__3.sku,pSVar3);
							if ((bVar1) || (lVar4 = Wardraft_Arsenal_Wallet.get_Balance(), lVar4 != this._before_5__4)) {
								bVar1 = false;
							}
							else {
								if (this._st_5__6 == null) goto code_r0x028ea2f4;
								pSVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_KeyText(this._st_5__6);
								bVar1 = System_String.op_Inequality(pSVar3,"Owned");
							}
							pSVar3 = "D cancel: nothing changes (not owned, no coins)";
							Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,"D cancel: nothing changes (not owned, no coins)",pMVar8);
							if (this._store_5__2 != null) {
								this._store_5__2.next = "error";
								func_0x026009b8();
								if (this._st_5__6 != null) {
									Wardraft_CargoPlane_Shop_BundleStation.PressBuy(this._st_5__6);
									if ((this._bundle_5__3 != null) && (this._store_5__2 != null)) {
										bVar1 = Wardraft_Dev_BackendSelfTest_FakeStore.Owns(this._store_5__2,this._bundle_5__3.sku, pSVar3);
										if (bVar1) {
											bVar1 = false;
										}
										else {
											lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
											bVar1 = lVar4 == this._before_5__4;
										}
										Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,"D error: nothing changes, no crash",pMVar8);
										if (this._store_5__2 != null) {
											this._store_5__2.next = "ok";
											func_0x026009b8();
											if (this._st_5__6 != null) {
												Wardraft_CargoPlane_Shop_BundleStation.PressBuy(this._st_5__6);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 2;
												return true;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x028ea2f4;
		case 2:
			this.__1__state = -1;
			if ((this._bundle_5__3 == null) || (this._store_5__2 == null)) goto code_r0x028ea2f4;
			bVar1 = Wardraft_Dev_BackendSelfTest_FakeStore.Owns(this._store_5__2,this._bundle_5__3.sku,in_x2);
			if (bVar1) {
				if (this._st_5__6 == null) goto code_r0x028ea2f4;
				pSVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_KeyText(this._st_5__6);
				bVar1 = System_String.op_Equality(pSVar3,"Owned");
				if (!bVar1) goto code_r0x028e9a6c;
				lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
				if (this._bundle_5__3 == null) goto code_r0x028ea2f4;
				if (lVar4 - this._before_5__4 == this._bundle_5__3.coins) {
					bVar1 = Wardraft_Arsenal_Wallet.WasGranted("meta_TEST123");
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x028e9a6c:
				bVar1 = false;
			}
			lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
			uStack_38 = lVar4 - this._before_5__4;
			arg0 = func_0x02600b74(long_TypeInfo,&uStack_38);
			if (this._bundle_5__3 != null) {
				lStack_48 = this._bundle_5__3.coins;
				arg1 = func_0x02600b74(long_TypeInfo,&lStack_48);
				pMVar8 = 0x0;
				pSVar3 = System_String.Format("D success: OWNED + {0} coins (want {1}) keyed by the purchase id",arg0,arg1);
				if (__this_01 != null) {
					Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,pSVar3,pMVar8);
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_ArsenalStore.ReloadForTests();
					pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar5,"BackendStationTest2");
					ppUVar12 = &this._go2_5__7;
					*ppUVar12 = pUVar5;
					func_0x026009b8(ppUVar12,pUVar5);
					if (*ppUVar12 != null) {
						UnityEngine_GameObject.SetActive(*ppUVar12,false);
						if (*ppUVar12 != null) {
							pWVar6 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar12,  Method_UnityEngine_GameObject_AddComponent<BundleStation>__);
							ppWVar15 = &this._st2_5__8;
							*ppWVar15 = pWVar6;
							func_0x026009b8(ppWVar15,pWVar6);
							if (*ppWVar15 != null) {
								(*ppWVar15).bundle = this._bundle_5__3;
								func_0x026009b8();
								if (*ppUVar12 != null) {
									UnityEngine_GameObject.SetActive(*ppUVar12,true);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									this.__1__state = 3;
									return true;
								}
							}
						}
					}
				}
			}
			goto code_r0x028ea2f4;
		case 3:
			this.__1__state = -1;
			if (this._st2_5__8 != null) {
				Wardraft_CargoPlane_Shop_BundleStation.PressBuy(this._st2_5__8);
				if (this._st2_5__8 != null) {
					Wardraft_CargoPlane_Shop_BundleStation.PressBuy(this._st2_5__8);
					if (this._st2_5__8 != null) {
						pSVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_KeyText(this._st2_5__8);
						bVar1 = System_String.op_Equality(pSVar3,"Owned");
						if (bVar1) {
							lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
							if (this._bundle_5__3 == null) goto code_r0x028ea2f4;
							bVar1 = lVar4 - this._before_5__4 == this._bundle_5__3.coins;
						}
						else {
							bVar1 = false;
						}
						if (__this_01 != null) {
							Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,"D restart / restore: still OWNED, coins NOT granted twice",in_x3);
							if (this._store_5__2 != null) {
								this._store_5__2.purchaseId = "TEST123";
								func_0x026009b8();
								if (this._bundle_5__3 != null) {
									pSVar3 = Wardraft_Arsenal_Entitlements.GrantKey(this._bundle_5__3.sku);
									if (this._bundle_5__3 != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar3,this._bundle_5__3.coins);
										lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
										if (this._bundle_5__3 != null) {
											Wardraft_Dev_BackendSelfTest.Check(__this_01,lVar4 - this._before_5__4 == this._bundle_5__3.coins,"D a repeated grant of the same purchase id adds nothing",in_x3);
											lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
											lVar14 = this._before_5__4;
											if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
											}
											Wardraft_Arsenal_ArsenalStore.TrySpendCredits(lVar4 - lVar14);
											if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar9 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
											(pWVar9.ForceNear).hasValue = false;
											(pWVar9.ForceNear).value = false;
											obj = this._go_5__5;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(obj);
											UnityEngine_Object.Destroy(this._go2_5__7);
											bVar1 = UnityEngine_Object.op_Inequality(this._bundle_5__3, 0x0);
											if (!bVar1) {
												return false;
											}
											pWVar10 = this._bundle_5__3;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(pWVar10);
											return false;
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x028ea2f4;
		}
		this.__1__state = -1;
		if ((__this_01 == null) || (__this_01.r == null)) goto code_r0x028ea2f4;
		System_Text_StringBuilder.AppendLine(__this_01.r,"-- D store (fake Meta store)");
		auVar17 = func_0x02600c80(Wardraft_Dev_BackendSelfTest_FakeStore_TypeInfo);
		pWVar13 = auVar17._0_8_;
		Wardraft_Dev_BackendSelfTest_FakeStore.ctor(pWVar13,auVar17._8_8_);
		ppWVar16 = &this._store_5__2;
		*ppWVar16 = pWVar13;
		func_0x026009b8(ppWVar16,pWVar13);
		pWVar13 = *ppWVar16;
		ppWVar2 = &Wardraft_Arsenal_Entitlements.current;
		*ppWVar2 = pWVar13;
		func_0x026009b8(ppWVar2,pWVar13);
		pWVar10 = Wardraft_Arsenal_BundleDefinition.Load("GoreBundle");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			if (pWVar10 == null) goto code_r0x028ea2f4;
			if (pWVar10.coins == 0) {
				pSVar3 = Wardraft_Arsenal_BundleDefinition.get_CoinLine(pWVar10);
				bVar1 = System_String.op_Equality(pSVar3,"");
			}
			else {
				bVar1 = false;
			}
		code_r0x028e9f7c:
			pSVar3 = "D the GORE bundle grants 0 DRAFTS (its station shows no DRAFTS line: '";
			str1 = Wardraft_Arsenal_BundleDefinition.get_CoinLine(pWVar10);
			pMVar8 = 0x0;
			pSVar3 = System_String.Concat(pSVar3,str1,"')");
		}
		else {
			if (pWVar10 != null) {
				bVar1 = false;
				goto code_r0x028e9f7c;
			}
			pMVar8 = 0x0;
			pSVar3 = System_String.Concat("D the GORE bundle grants 0 DRAFTS (its station shows no DRAFTS line: '",0x0,"')");
			bVar1 = false;
		}
		Wardraft_Dev_BackendSelfTest.Check(__this_01,bVar1,pSVar3,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		pWVar7 = 0x0;
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 =  UnityEngine_Object.Instantiate<object>(pWVar10,  Method_UnityEngine_Object_Instantiate<BundleDefinition>__);
		}
		ppWVar11 = &this._bundle_5__3;
		*ppWVar11 = pWVar7;
		func_0x026009b8(ppWVar11);
		pWVar10 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			if (*ppWVar11 == null) goto code_r0x028ea2f4;
			(*ppWVar11).coins = 1000;
		}
		Wardraft_Arsenal_Wallet.DevReset("meta_TEST123");
		lVar4 = Wardraft_Arsenal_Wallet.get_Balance();
		this._before_5__4 = lVar4;
		pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"BackendStationTest");
		ppUVar12 = &this._go_5__5;
		*ppUVar12 = pUVar5;
		func_0x026009b8(ppUVar12,pUVar5);
		if (*ppUVar12 != null) {
			UnityEngine_GameObject.SetActive(*ppUVar12,false);
			if (*ppUVar12 != null) {
				pWVar6 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar12,  Method_UnityEngine_GameObject_AddComponent<BundleStation>__);
				ppWVar15 = &this._st_5__6;
				*ppWVar15 = pWVar6;
				func_0x026009b8(ppWVar15,pWVar6);
				if (*ppWVar15 != null) {
					(*ppWVar15).bundle = this._bundle_5__3;
					func_0x026009b8();
					uStack_38 = uStack_38 & 0xffffffffffff0000;
					System_Nullable<bool>.ctor(&uStack_38,false, Method_System_Nullable<bool>__ctor__);
					if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Shop_BundleStation.ForceNear = uStack_38._0_2_;
					if (*ppUVar12 != null) {
						UnityEngine_GameObject.SetActive(*ppUVar12,true);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 1;
						return true;
					}
				}
			}
		}
		code_r0x028ea2f4:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BackendSelfTest_<RunD>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 802
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BackendSelfTest <>4__this; // 0x20
	private CloudSave <snap>5__2; // 0x28
	private string[] <rawKeys>5__3; // 0x30
	private string[] <raw>5__4; // 0x38
	private bool[] <has>5__5; // 0x40
	private bool[] <isInt>5__6; // 0x48
	private IEntitlements <oldStore>5__7; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Text_StringBuilder_o *pSVar4;
		Wardraft_Backend_CloudSave_o *pWVar5;
		System_String_array *pSVar6;
		System_Boolean_array *pSVar7;
		System_String_o *pSVar8;
		Wardraft_Arsenal_IEntitlements_o **ppWVar9;
		System_String_o *b;
		Il2CppObject *arg0;
		Wardraft_Arsenal_IEntitlements_o *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *in_x3;
		ulong uVar12;
		System_String_array **ppSVar13;
		System_String_array **ppSVar14;
		Wardraft_Dev_BackendSelfTest_o *__this_00;
		System_Boolean_array **ppSVar15;
		System_Boolean_array **ppSVar16;
		long lVar17;
		uint uVar18;
		long lVar19;
		System_String_array *pSVar20;
		int iStack_68;
		int iStack_64;

		iStack_64 = 0;
		iVar3 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar3 == 2) {
			this.__1__state = -1;
			Wardraft_Dev_BackendSelfTest.RunE(__this_00,method);
			Wardraft_Dev_BackendSelfTest.RunF(__this_00,method_00);
			Wardraft_Dev_BackendSelfTest.RunG(__this_00,method_01);
			pWVar10 = this._oldStore_5__7;
			ppWVar9 = &Wardraft_Arsenal_Entitlements.current;
			*ppWVar9 = pWVar10;
			func_0x026009b8(ppWVar9,pWVar10);
			Wardraft_Arsenal_Wallet.DevReset("meta_TEST123");
			if (this._snap_5__2 != null) {
				Wardraft_Backend_CloudSave.ApplyToLocal(this._snap_5__2);
				pSVar6 = this._rawKeys_5__3;
				if (pSVar6 != null) {
					uVar12 = 0;
					do {
						uVar1 = (uint)pSVar6.Length;
						if ((long)(int)uVar1 <= (long)uVar12) {
							UnityEngine_PlayerPrefs.Save();
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Backend_BackendBoot.ReloadCaches();
							if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar5 = Wardraft_Backend_CloudSave.Capture();
							if (pWVar5 != null) {
								pSVar8 = Wardraft_Backend_CloudSave.ContentJson(pWVar5);
								if (this._snap_5__2 != null) {
									b = Wardraft_Backend_CloudSave.ContentJson(this._snap_5__2);
									bVar2 = System_String.op_Equality(pSVar8,b);
									if (__this_00 != null) {
										Wardraft_Dev_BackendSelfTest.Check(__this_00,bVar2,"the developer's data restored exactly",in_x3);
										iVar3 = __this_00.fails;
										if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Dev_BackendSelfTest._Failures_k__BackingField = iVar3;
										pSVar4 = __this_00.r;
										pSVar8 = "RESULT: ALL PASS";
										if (__this_00.fails != 0) {
											iStack_68 = __this_00.fails;
											arg0 = func_0x02600b74(int_TypeInfo,&iStack_68);
											pSVar8 = System_String.Format("RESULT: {0} FAIL",arg0);
										}
										if (pSVar4 != null) {
											System_Text_StringBuilder.AppendLine(pSVar4,pSVar8);
											pSVar4 = __this_00.r;
											if (pSVar4 != null) {
												pSVar8 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo);
												}
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Dev_BackendSelfTest. _LastReport_k__BackingField = pSVar8;
												func_0x026009b8(Wardraft_Dev_BackendSelfTest_TypeInfo.static_fields,pSVar8);
												System_IO_Directory.CreateDirectory("Logs");
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												System_IO_File.WriteAllText("Logs/backend_selftest.txt", Wardraft_Dev_BackendSelfTest. _LastReport_k__BackingField);
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar8 = Wardraft_Dev_BackendSelfTest. _LastReport_k__BackingField;
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar8);
												if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo);
												}
												Wardraft_Dev_BackendSelfTest._Running_k__BackingField = false;
												return false;
											}
										}
									}
								}
							}
							break;
						}
						pSVar7 = this._has_5__5;
						if (pSVar7 == null) break;
						if ((uint)pSVar7.Length <= uVar12) goto LAB_028eaec0;
						if (pSVar7[uVar12] == false) {
							if (uVar1 <= uVar12) goto LAB_028eaec0;
							UnityEngine_PlayerPrefs.DeleteKey(pSVar6[uVar12]);
						}
						else {
							pSVar7 = this._isInt_5__6;
							if (pSVar7 == null) break;
							if (((uint)pSVar7.Length <= uVar12) || (uVar1 <= uVar12)) goto LAB_028eaec0;
							pSVar20 = this._raw_5__4;
							if (pSVar20 == null) break;
							if ((uint)pSVar20.Length <= uVar12) goto LAB_028eaec0;
							pSVar8 = pSVar6[uVar12];
							if (pSVar7[uVar12] == false) {
								UnityEngine_PlayerPrefs.SetString(pSVar8,pSVar20[uVar12]);
							}
							else {
								iVar3 = System_Int32.Parse(pSVar20[uVar12]);
								UnityEngine_PlayerPrefs.SetInt(pSVar8,iVar3);
							}
						}
						pSVar6 = this._rawKeys_5__3;
						uVar12 = uVar12 + 1;
					} while (pSVar6 != null);
				}
			}
		}
		else if (iVar3 == 1) {
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar11 = Wardraft_Dev_BackendSelfTest.RunD(__this_00,method);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				this.__1__state = 2;
				return true;
			}
		}
		else {
			if (iVar3 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_BackendSelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.fails = 0;
				pSVar4 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar4,"=== Backend self-test (backend_1120) ===\n");
				__this_00.r = pSVar4;
				func_0x026009b8(&__this_00.r,pSVar4);
				if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Backend_CloudSave.Capture();
				this._snap_5__2 = pWVar5;
				func_0x026009b8();
				pSVar6 = func_0x02600adc(string___TypeInfo,8);
				if (pSVar6 != null) {
					if ((int)pSVar6.Length != 0) {
						pSVar6[0] = "wd_save_base";
						func_0x026009b8(pSVar6.m_Items);
						if (1 < (uint)pSVar6.Length) {
							pSVar6[1] = "wd_save_dirty";
							func_0x026009b8(pSVar6.m_Items + 1);
							if (2 < (uint)pSVar6.Length) {
								pSVar6[2] = "wd_save_migrated";
								func_0x026009b8(pSVar6.m_Items + 2);
								if (3 < (uint)pSVar6.Length) {
									pSVar6[3] = "wd_ent_gore_bundle";
									func_0x026009b8(pSVar6.m_Items + 3);
									if (4 < (uint)pSVar6.Length) {
										pSVar6[4] = "wd_ent_gore_pack";
										func_0x026009b8(pSVar6.m_Items + 4);
										if (5 < (uint)pSVar6.Length) {
											pSVar6[5] = "wd_grant_gore_bundle";
											func_0x026009b8(pSVar6.m_Items + 5);
											if (6 < (uint)pSVar6.Length) {
												pSVar6[6] = "wd_grant_gore_pack";
												func_0x026009b8(pSVar6.m_Items + 6);
												if (7 < (uint)pSVar6.Length) {
													pSVar6[7] = "wd_owned_skus";
													func_0x026009b8();
													ppSVar13 = &this._rawKeys_5__3;
													*ppSVar13 = pSVar6;
													func_0x026009b8(ppSVar13,pSVar6);
													if (*ppSVar13 != null) {
														pSVar6 =  func_0x02600adc(string_.TypeInfo,(int)(*ppSVar13).Length);
														ppSVar14 = &this._raw_5__4;
														*ppSVar14 = pSVar6;
														func_0x026009b8(ppSVar14,pSVar6);
														if (this._rawKeys_5__3 != null) {
															pSVar7 =  func_0x02600adc(bool___TypeInfo, (int)this._rawKeys_5__3.Length);
															ppSVar15 = &this._has_5__5;
															*ppSVar15 = pSVar7;
															func_0x026009b8(ppSVar15,pSVar7);
															if (this._rawKeys_5__3 != null) {
																pSVar7 =  func_0x02600adc(bool___TypeInfo, (int)this._rawKeys_5__3.Length);
																ppSVar16 = &this._isInt_5__6;
																*ppSVar16 = pSVar7;
																func_0x026009b8(ppSVar16,pSVar7);
																pSVar6 = this._rawKeys_5__3;
																if (pSVar6 != null) {
																	lVar19 = 0;
																	lVar17 = 0x20;
																	do {
																		uVar1 = (uint)pSVar6.Length;
																		uVar18 = (uint)lVar19;
																		if ((int)uVar1 <= (int)uVar18) {
																			pWVar10 = Wardraft_Arsenal_Entitlements.get_Current();
																			this._oldStore_5__7 = pWVar10;
																			func_0x026009b8();
																			Wardraft_Dev_BackendSelfTest.RunA(__this_00,method_02);
																			Wardraft_Dev_BackendSelfTest.RunB(__this_00,method_03);
																			pSVar11 = Wardraft_Dev_BackendSelfTest.RunC(__this_00,method_04);
																			this.__2__current = pSVar11;
																			func_0x026009b8(&this.__2__current,pSVar11);
																			this.__1__state = 1;
																			return true;
																		}
																		if (uVar1 <= uVar18) goto LAB_028eaec0;
																		pSVar7 = *ppSVar15;
																		bVar2 = UnityEngine_PlayerPrefs.HasKey(pSVar6[lVar19]);
																		if (pSVar7 == null) break;
																		if ((uint)pSVar7.Length <= uVar18) goto LAB_028eaec0;
																		pSVar7[lVar19] = bVar2;
																		pSVar6 = *ppSVar13;
																		if (pSVar6 == null) break;
																		if ((uint)pSVar6.Length <= uVar18) goto LAB_028eaec0;
																		if (pSVar6[lVar19] == null) break;
																		pSVar7 = *ppSVar16;
																		bVar2 = System_String.StartsWith(pSVar6[lVar19],"wd_ent_");
																		if (bVar2) {
		LAB_028ea870:
																			bVar2 = true;
																		}
																		else {
																			pSVar6 = *ppSVar13;
																			if (pSVar6 == null) break;
																			if ((uint)pSVar6.Length <= uVar18) goto LAB_028eaec0;
																			if (pSVar6[lVar19] == null) break;
																			bVar2 = System_String.StartsWith(pSVar6[lVar19],"wd_grant_");
																			if (bVar2) goto LAB_028ea870;
																			pSVar6 = *ppSVar13;
																			if (pSVar6 == null) break;
																			if ((uint)pSVar6.Length <= uVar18) goto LAB_028eaec0;
																			bVar2 = System_String.op_Equality(pSVar6[lVar19],"wd_save_dirty");
																			if (bVar2) {
																				bVar2 = true;
																			}
																			else {
																				pSVar6 = *ppSVar13;
																				if (pSVar6 == null) break;
																				if ((uint)pSVar6.Length <= uVar18) goto LAB_028eaec0;
																				bVar2 = System_String.op_Equality(pSVar6[lVar19], "wd_save_migrated");
																			}
																		}
																		if (pSVar7 == null) break;
																		if ((uint)pSVar7.Length <= uVar18) goto LAB_028eaec0;
																		pSVar7[(int)uVar18] = bVar2;
																		pSVar7 = *ppSVar16;
																		if (pSVar7 == null) break;
																		if ((uint)pSVar7.Length <= uVar18) goto LAB_028eaec0;
																		pSVar6 = *ppSVar13;
																		if (pSVar6 == null) break;
																		if ((uint)pSVar6.Length <= uVar18) goto LAB_028eaec0;
																		pSVar20 = *ppSVar14;
																		if (pSVar7[lVar19] == false) {
																			pSVar8 = UnityEngine_PlayerPrefs.GetString(pSVar6[lVar19], "");
																		}
																		else {
																			iStack_64 = UnityEngine_PlayerPrefs.GetInt(pSVar6[lVar19],0);
																			pSVar8 = System_Int32.ToString((int)&iStack_64);
																		}
																		if (pSVar20 == null) break;
																		if ((uint)pSVar20.Length <= uVar18) goto LAB_028eaec0;
																		pSVar20[lVar19] = pSVar8;
																		func_0x026009b8((long)pSVar20.m_Items + lVar17 + -0x20);
																		pSVar6 = *ppSVar13;
																		lVar19 = lVar19 + 1;
																		lVar17 = lVar17 + 8;
																	} while (pSVar6 != null);
																}
															}
														}
													}
													goto LAB_028eab50;
												}
											}
										}
									}
								}
							}
						}
					}
		LAB_028eaec0:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_028eab50:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_BackendSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class BackendSelfTest : MonoBehaviour // TypeDefIndex: 803
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BackendSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BackendSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BackendSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_BackendSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BackendSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BackendSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_BackendSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_BackendSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_BackendSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_BackendSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(BackendSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static CloudSave S(int coins, int kills, string name, string[] owned)
	{
		Wardraft_Backend_CloudSave_o *this;
		System_String_array *pSVar1;

		this = func_0x02600c80(Wardraft_Backend_CloudSave_TypeInfo);
		Wardraft_Backend_CloudSave.ctor(this);
		if (this != null) {
			this.coins = coins;
			this.kills = kills;
			this.name = name;
			func_0x026009b8(&this.name,name);
			this.owned = owned;
			func_0x026009b8(&this.owned,owned);
			pSVar1 = func_0x02600adc(string___TypeInfo,0);
			this.grants = pSVar1;
			func_0x026009b8();
			pSVar1 = func_0x02600adc(string___TypeInfo,0);
			this.skus = pSVar1;
			func_0x026009b8();
			return this;
		}
		ThrowNullReferenceException();
	}

	private void RunA()
	{
		bool bVar1;
		System_String_array *pSVar2;
		Wardraft_Backend_CloudSave_o *pWVar3;
		Wardraft_Backend_CloudSave_o *pWVar4;
		System_Object_array *args;
		Il2CppObject *pIVar5;
		long lVar6;
		Wardraft_Backend_CloudSave_o *cloud;
		Wardraft_Backend_CloudSave_o *pWVar7;
		Il2CppObject *arg1;
		System_String_o *b;
		undefined8 uVar8;
		MethodInfo *pMVar9;
		MethodInfo *in_x4;
		System_String_o *pSVar10;
		undefined4 uStack_6c;
		int iStack_68;
		int iStack_64;

		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"-- A merge rules");
			pSVar2 = func_0x02600adc(string___TypeInfo,1);
			if (pSVar2 != null) {
				if ((int)pSVar2.Length == 0) goto LAB_028e6acc;
				pSVar2[0] = "a";
				func_0x026009b8();
				if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_BackendSelfTest.S(1000,3,"LOCAL",pSVar2,in_x4);
				if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo);
				}
				pMVar9 = 0x0;
				pWVar3 = Wardraft_Backend_CloudSave.Merge(pWVar3,0x0, 0x0);
				if (pWVar3 != null) {
					if ((pWVar3.coins == 1000) && (pWVar3.kills == 3)) {
						bVar1 = System_String.op_Equality(pWVar3.name,"LOCAL");
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_BackendSelfTest.Check(this,bVar1,"A migration: no cloud save = the local data uploaded",pMVar9);
					pSVar2 = func_0x02600adc(string___TypeInfo,1);
					if (pSVar2 != null) {
						if ((int)pSVar2.Length == 0) {
		LAB_028e6acc:
							ThrowIndexOutOfRangeException();
						}
						pSVar2[0] = "b";
						func_0x026009b8();
						if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Dev_BackendSelfTest.S(0xfa,0x28,"MAIN",pSVar2,in_x4);
						pSVar2 = func_0x02600adc(string___TypeInfo,1);
						if (pSVar2 != null) {
							if ((int)pSVar2.Length == 0) goto LAB_028e6acc;
							pSVar2[0] = "meta_1";
							func_0x026009b8();
							if (pWVar3 != null) {
								pWVar3.grants = pSVar2;
								func_0x026009b8(&pWVar3.grants,pSVar2);
								pSVar2 = func_0x02600adc(string___TypeInfo,1);
								if (pSVar2 != null) {
									if ((int)pSVar2.Length == 0) goto LAB_028e6acc;
									pSVar2[0] = "a";
									func_0x026009b8();
									pWVar4 = Wardraft_Dev_BackendSelfTest.S(1000,0,"",pSVar2,in_x4);
									if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo);
									}
									pMVar9 = 0x0;
									pWVar3 = Wardraft_Backend_CloudSave.Merge(pWVar4,pWVar3,null);
									if (pWVar3 != null) {
										if ((pWVar3.coins == 0xfa) && (pWVar3.kills == 0x28)) {
											bVar1 = System_String.op_Equality(pWVar3.name,"MAIN");
											if (bVar1) {
												if (pWVar3.owned == null) goto LAB_028e6ac8;
												if ((int)pWVar3.owned.Length == 2) {
													if (pWVar3.grants == null) goto LAB_028e6ac8;
													bVar1 = (int)pWVar3.grants.Length == 1;
												}
												else {
													bVar1 = false;
												}
											}
											else {
												bVar1 = false;
											}
										}
										else {
											bVar1 = false;
										}
										args = func_0x02600adc(object___TypeInfo,4);
										iStack_64 = pWVar3.coins;
										pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
										if (args != null) {
											if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_028e6ad0:
												uVar8 = func_0x02600cac();
												FUN_02600b5c(uVar8,0);
											}
											if ((int)args.Length != 0) {
												args[0] = pIVar5;
												func_0x026009b8(args.m_Items,pIVar5);
												iStack_68 = pWVar3.kills;
												pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
												if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_028e6ad0;
												if (1 < (uint)args.Length) {
													args[1] = pIVar5;
													func_0x026009b8(args.m_Items + 1,pIVar5);
													pSVar10 = pWVar3.name;
													if ((pSVar10 != null) && (lVar6 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_028e6ad0;
													if (2 < (uint)args.Length) {
														args[2] = pSVar10;
														func_0x026009b8(args.m_Items + 2,pSVar10);
														if (pWVar3.owned == null) goto LAB_028e6ac8;
														uStack_6c = (undefined4)pWVar3.owned.Length;
														pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_6c);
														if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_028e6ad0;
														if ((uint)args.Length < 4) goto LAB_028e6acc;
														args[3] = pIVar5;
														func_0x026009b8(args.m_Items + 3,pIVar5);
														pSVar10 = System_String.Format("A fresh install (no base) never overwrites real progress: coins {0} (cloud 250), kills {1}, name {2}, owned {3}",args);
														if (this != null) {
															Wardraft_Dev_BackendSelfTest.Check(this,bVar1,pSVar10,pMVar9);
															pMVar9 = Method_System_Array_Empty<string>__;
															lVar6 = *(long *)(Method_System_Array_Empty<string>__ + 0x38);
															if (lVar6 == 0) {
																func_0x025e3510(Method_System_Array_Empty<string>__);
																lVar6 = *(long *)(pMVar9 + 0x38);
															}
															lVar6 = *(long *)(lVar6 + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															if (*(int *)(lVar6 + 0xe0) == 0) {
																func_0x02600b6c();
															}
															lVar6 = *(long *)(*(long *)(pMVar9 + 0x38) + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															pSVar2 = **(undefined8 **)(lVar6 + 0xb8);
															if ((Wardraft_Dev_BackendSelfTest_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(Wardraft_Dev_BackendSelfTest_TypeInfo);
															}
															pWVar3 = Wardraft_Dev_BackendSelfTest.S(500,10,"X",pSVar2,in_x4);
															pMVar9 = Method_System_Array_Empty<string>__;
															lVar6 = *(long *)(Method_System_Array_Empty<string>__ + 0x38);
															if (lVar6 == 0) {
																func_0x025e3510(Method_System_Array_Empty<string>__);
																lVar6 = *(long *)(pMVar9 + 0x38);
															}
															lVar6 = *(long *)(lVar6 + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															if (*(int *)(lVar6 + 0xe0) == 0) {
																func_0x02600b6c();
															}
															lVar6 = *(long *)(*(long *)(pMVar9 + 0x38) + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															pWVar4 = Wardraft_Dev_BackendSelfTest.S(0x9c4,0xc,"X",  **(undefined8 **)(lVar6 + 0xb8),in_x4);
															pMVar9 = Method_System_Array_Empty<string>__;
															lVar6 = *(long *)(Method_System_Array_Empty<string>__ + 0x38);
															if (lVar6 == 0) {
																func_0x025e3510(Method_System_Array_Empty<string>__);
																lVar6 = *(long *)(pMVar9 + 0x38);
															}
															lVar6 = *(long *)(lVar6 + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															if (*(int *)(lVar6 + 0xe0) == 0) {
																func_0x02600b6c();
															}
															lVar6 = *(long *)(*(long *)(pMVar9 + 0x38) + 0x10);
															if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
																lVar6 = func_0x025e34b4();
															}
															cloud = Wardraft_Dev_BackendSelfTest.S(400,0xf,"X",  **(undefined8 **)(lVar6 + 0xb8),in_x4);
															if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo);
															}
															pWVar7 = Wardraft_Backend_CloudSave.Merge(pWVar4,cloud,pWVar3);
															if (pWVar7 != null) {
																iStack_64 = pWVar7.coins;
																if (iStack_64 == 0x960) {
																	bVar1 = pWVar7.kills == 0x11;
																}
																else {
																	bVar1 = false;
																}
																pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
																iStack_68 = pWVar7.kills;
																arg1 = func_0x02600b74(int_TypeInfo,&iStack_68);
																pMVar9 = 0x0;
																pSVar10 = System_String.Format("A three-way: coins 400 + (2500-500) = {0} (want 2400), kills 15 + 2 = {1}",pIVar5,arg1);
																Wardraft_Dev_BackendSelfTest.Check(this,bVar1,pSVar10,pMVar9);
																if (pWVar4 != null) {
																	pWVar4.name = "NEWNAME";
																	func_0x026009b8();
																	pSVar2 = func_0x02600adc(string___TypeInfo,1);
																	if (pSVar2 != null) {
																		if ((int)pSVar2.Length == 0) goto LAB_028e6acc;
																		pSVar2[0] = "MartenC5=5";
																		func_0x026009b8();
																		pWVar4.loadouts = pSVar2;
																		func_0x026009b8(&pWVar4.loadouts,pSVar2);
																		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0)
																		{
																			func_0x02600b6c();
																		}
																		pMVar9 = 0x0;
																		pWVar4 = Wardraft_Backend_CloudSave.Merge(pWVar4,cloud,pWVar3);
																		if (pWVar4 != null) {
																			bVar1 = System_String.op_Equality(pWVar4.name,"NEWNAME");
																			if (bVar1) {
																				if (pWVar4.loadouts == null) goto LAB_028e6ac8;
																				bVar1 = (int)pWVar4.loadouts.Length == 1;
																			}
																			else {
																				bVar1 = false;
																			}
																			Wardraft_Dev_BackendSelfTest.Check(this,bVar1,"A choices: this device's changed name / loadouts win",pMVar9);
																			if (pWVar3 != null) {
																				pWVar4 = Wardraft_Backend_CloudSave.Clone(pWVar3);
																				if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo);
																				}
																				pMVar9 = 0x0;
																				pWVar3 = Wardraft_Backend_CloudSave.Merge(pWVar4,cloud,pWVar3);
																				if ((pWVar3 != null) && (pSVar10 = Wardraft_Backend_CloudSave.ContentJson(pWVar3), cloud != null)) {
																					b = Wardraft_Backend_CloudSave.ContentJson(cloud);
																					bVar1 = System_String.op_Equality(pSVar10,b);
																					Wardraft_Dev_BackendSelfTest.Check(this,bVar1,"A nothing changed here = exactly the cloud save",pMVar9);
																					return;
																				}
																			}
																		}
																	}
																}
															}
														}
														goto LAB_028e6ac8;
													}
												}
											}
											goto LAB_028e6acc;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_028e6ac8:
		ThrowNullReferenceException();
	}

	private void RunB()
	{
		Wardraft_Backend_SaveSync_o *pWVar1;
		Wardraft_Dev_BackendSelfTest_o *pWVar2;
		char cVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		Il2CppObject *__this_00;
		Wardraft_Backend_LocalSaveService_o *__this_01;
		Wardraft_Backend_SaveSync_o *pWVar8;
		System_Action_bool__o *pSVar9;
		Wardraft_Backend_CloudSave_o *pWVar10;
		Il2CppObject *pIVar11;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar12;
		System_String_o **ppSVar13;
		System_String_o *pSVar14;
		Wardraft_Dev_BackendSelfTest_o *pWVar15;
		System_Nullable_int__o SStack_68;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_TypeInfo,method);
		System_Object.ctor(__this_00);
		if (this.r == null) goto LAB_028e72f0;
		System_Text_StringBuilder.AppendLine(this.r,"-- B SaveSync (local fake service)");
		if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Backend_SaveSync.ResetLocalSyncState();
		__this_01 =  func_0x02600c80(Wardraft_Backend_LocalSaveService_TypeInfo);
		Wardraft_Backend_LocalSaveService.ctor(__this_01);
		pWVar8 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
		Wardraft_Backend_SaveSync.ctor(pWVar8,__this_01);
		UnityEngine_PlayerPrefs.SetInt("wd_arsenal_init",1);
		UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",0x4d2);
		if (__this_00 == null) goto LAB_028e72f0;
		*(undefined1 *)&__this_00[1].klass = 0;
		pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
		pMVar12 = 0x0;
		System_Action<bool>.ctor(pSVar9,__this_00, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__0__, 0x0);
		if ((pWVar8 == null) || (Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9), __this_01 == null)) goto LAB_028e72f0;
		ppSVar13 = &__this_01.Stored;
		pSVar14 = *ppSVar13;
		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Backend_CloudSave.FromJson(pSVar14);
		if (*(char *)&__this_00[1].klass == '\0') {
			bVar4 = false;
			if (pWVar10 == null) goto LAB_028e6e48;
		LAB_028e6e20:
			pSVar14 = "B first login, empty cloud = one-time MIGRATION (uploaded coins {0})";
			SStack_68.hasValue = false;
			SStack_68._1_3_ = 0;
			SStack_68.value = 0;
			System_Nullable<int>.ctor(&SStack_68,pWVar10.coins,Method_System_Nullable<int>__ctor__);
		}
		else {
			if (pWVar10 != null) {
				if (pWVar10.coins == 0x4d2) {
					if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Backend_SaveSync.get_Migrated();
				}
				else {
					bVar4 = false;
				}
				goto LAB_028e6e20;
			}
		LAB_028e6e48:
			bVar4 = false;
			SStack_68.hasValue = false;
			SStack_68._1_3_ = 0;
			SStack_68.value = 0;
			pSVar14 = "B first login, empty cloud = one-time MIGRATION (uploaded coins {0})";
		}
		pIVar11 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_68);
		pSVar14 = System_String.Format(pSVar14,pIVar11);
		if (this != null) {
			Wardraft_Dev_BackendSelfTest.Check(this,bVar4,pSVar14,pMVar12);
			UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",0x5dc);
			*(undefined1 *)&__this_00[1].klass = 0;
			pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
			pMVar12 = 0x0;
			System_Action<bool>.ctor(pSVar9,__this_00, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__1__, 0x0);
			if (pWVar8 != null) {
				Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9);
				if (*(char *)&__this_00[1].klass == '\0') {
					bVar4 = false;
				}
				else {
					pSVar14 = *ppSVar13;
					if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar10 = Wardraft_Backend_CloudSave.FromJson(pSVar14);
					if (pWVar10 == null) goto LAB_028e72f0;
					bVar4 = pWVar10.coins == 0x5dc;
				}
				Wardraft_Dev_BackendSelfTest.Check(this,bVar4,"B a local change syncs",pMVar12);
				__this_01.ForceLoad = 2;
				UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",0x640);
				*(undefined1 *)&__this_00[1].klass = 1;
				pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
				pMVar12 = 0x0;
				System_Action<bool>.ctor(pSVar9,__this_00, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__2__, 0x0);
				Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9);
				if ((*(char *)&__this_00[1].klass == '\0') && (iVar5 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_credits"), iVar5 == 0x640)) {
					pSVar14 = *ppSVar13;
					if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar10 = Wardraft_Backend_CloudSave.FromJson(pSVar14);
					if (pWVar10 == null) goto LAB_028e72f0;
					bVar4 = pWVar10.coins == 0x5dc;
				}
				else {
					bVar4 = false;
				}
				Wardraft_Dev_BackendSelfTest.Check(this,bVar4,"B offline: the load fails, local data untouched (1600), cloud not overwritten",pMVar12);
				__this_01.ForceLoad = 3;
				*(undefined1 *)&__this_00[1].klass = 1;
				pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
				pMVar12 = 0x0;
				System_Action<bool>.ctor(pSVar9,__this_00, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__3__, 0x0);
				Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9);
				if (*(char *)&__this_00[1].klass == '\0') {
					iVar5 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_credits");
					bVar4 = iVar5 == 0x640;
				}
				else {
					bVar4 = false;
				}
				Wardraft_Dev_BackendSelfTest.Check(this,bVar4,"B a FAILED load never wipes progress",pMVar12);
				pSVar14 = *ppSVar13;
				if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar10 = Wardraft_Backend_CloudSave.FromJson(pSVar14);
				if (pWVar10 != null) {
					pWVar10.coins = pWVar10.coins + -100;
					pWVar10.kills = pWVar10.kills + 2;
					pWVar10.rev = pWVar10.rev + 1;
					pSVar14 = Wardraft_Backend_CloudSave.ToJson(pWVar10);
					__this_01.Stored = pSVar14;
					func_0x026009b8(ppSVar13,pSVar14);
					iVar5 = UnityEngine_PlayerPrefs.GetInt("wd_stat_kills",0);
					__this_01.ForceLoad = 0;
					*(undefined1 *)&__this_00[1].klass = 0;
					pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
					pMVar12 = 0x0;
					System_Action<bool>.ctor(pSVar9,__this_00, (longlong)Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__4__, 0x0);
					Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9);
					iVar6 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_credits");
					cVar3 = *(char *)&__this_00[1].klass;
					bVar4 = false;
					pWVar1 = 0x0;
					if (cVar3 != '\0') {
						pWVar1 = pWVar8;
					}
					pWVar2 = 0x0;
					if (cVar3 != '\0') {
						pWVar2 = this;
					}
					pWVar15 = this;
					if ((iVar6 == 0x5dc) && (cVar3 != '\0')) {
						pSVar14 = *ppSVar13;
						if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Backend_CloudSave.FromJson(pSVar14);
						if (pWVar10 == null) goto LAB_028e72f0;
						pWVar8 = pWVar1;
						pWVar15 = pWVar2;
						if (pWVar10.coins == 0x5dc) {
							iVar7 = UnityEngine_PlayerPrefs.GetInt("wd_stat_kills");
							bVar4 = iVar7 == iVar5 + 2;
						}
						else {
							bVar4 = false;
						}
					}
					SStack_68._0_4_ = iVar6;
					pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_68);
					pSVar14 = System_String.Format("B back online: both devices' changes merged (1500 - 100 + 100 = {0}, kills +2)",pIVar11);
					if (pWVar15 != null) {
						Wardraft_Dev_BackendSelfTest.Check(pWVar15,bVar4,pSVar14,pMVar12);
						*ppSVar13 = "{not json";
						func_0x026009b8(ppSVar13);
						UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",0x6a4);
						*(undefined1 *)&__this_00[1].klass = 1;
						pSVar9 = func_0x02600c80(System_Action<bool>_TypeInfo);
						pMVar12 = 0x0;
						System_Action<bool>.ctor(pSVar9,__this_00, (longlong) Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass20_0_<RunB>b__5__, 0x0);
						if (pWVar8 != null) {
							Wardraft_Backend_SaveSync.SyncNow(pWVar8,pSVar9);
							if ((*(char *)&__this_00[1].klass == '\0') && (iVar5 = UnityEngine_PlayerPrefs.GetInt("wd_arsenal_credits"), iVar5 == 0x6a4)) {
								bVar4 = System_String.op_Equality(*ppSVar13,"{not json");
							}
							else {
								bVar4 = false;
							}
							Wardraft_Dev_BackendSelfTest.Check(this,bVar4,"B unreadable cloud save: local kept, cloud NOT overwritten",pMVar12);
							return;
						}
					}
				}
			}
		}
		LAB_028e72f0:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BackendSelfTest.<RunC>d__21))]
	private IEnumerator RunC()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<RunC>d__21_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(BackendSelfTest.<RunD>d__22))]
	private IEnumerator RunD()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<RunD>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void RunE()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		MethodInfo *in_x3;
		System_Text_StringBuilder_o *__this_00;

		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"-- E entitlement rule");
			bVar2 = Wardraft_Backend_EntitlementGate.ShouldQuit(1,false);
			bVar3 = false;
			if (!bVar2) {
				bVar3 = Wardraft_Backend_EntitlementGate.ShouldQuit(1,true);
				if (bVar3) {
					bVar3 = Wardraft_Backend_EntitlementGate.ShouldQuit(0,true);
					if (bVar3) {
						bVar3 = false;
					}
					else {
						bVar3 = Wardraft_Backend_EntitlementGate.ShouldQuit(0,false);
						bVar3 = (bool)(~bVar3 & 1);
					}
				}
				else {
					bVar3 = false;
				}
				if (this == null) goto LAB_028e77b0;
			}
			Wardraft_Dev_BackendSelfTest.Check(this,bVar3,"E Quest Release keeps running on 'not entitled'; the Store Upload build quits on it; entitled never quits",in_x3);
			bVar3 = Wardraft_Backend_EntitlementGate.ShouldQuit(2,true);
			if (bVar3) {
				bVar3 = false;
			}
			else {
				in_x3 = 0x0;
				iVar4 = Wardraft_Backend_EntitlementGate.Classify(false,false,false);
				bVar3 = false;
				if (iVar4 == 2) {
					in_x3 = 0x0;
					iVar4 = Wardraft_Backend_EntitlementGate.Classify(true,false,false);
					if (iVar4 == 2) {
						in_x3 = 0x0;
						iVar4 = Wardraft_Backend_EntitlementGate.Classify(true,false,true);
						if (iVar4 == 1) {
							in_x3 = 0x0;
							iVar4 = Wardraft_Backend_EntitlementGate.Classify(true,true,false);
							bVar3 = iVar4 == 0;
						}
						else {
							bVar3 = false;
						}
					}
					else {
						bVar3 = false;
					}
				}
				if (this == null) goto LAB_028e77b0;
			}
			Wardraft_Dev_BackendSelfTest.Check(this,bVar3,"E store build: timeout / error / no internet = UNKNOWN = keeps running; only an explicit 'not entitled' quits",in_x3);
			bVar3 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("User is not entitled to this app");
			if (bVar3) {
				bVar3 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("Network error");
				if (bVar3) {
					bVar3 = false;
				}
				else {
					bVar3 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("Request timed out");
					if (bVar3) {
						bVar3 = false;
					}
					else {
						bVar3 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("");
						if (bVar3) {
							bVar3 = false;
						}
						else {
							bVar3 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("no answer");
							bVar3 = !bVar3;
						}
					}
				}
				if (this == null) goto LAB_028e77b0;
			}
			else {
				bVar3 = false;
			}
			Wardraft_Dev_BackendSelfTest.Check(this,bVar3,"E the 'not entitled' text rule (network / timeout / empty = not explicit)",in_x3);
			bVar3 = Wardraft_Backend_BackendConfig.get_QuitOnEntitlementFail();
			if (bVar3) {
				bVar3 = false;
			}
			else {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = (Wardraft_Backend_BackendBoot._Entitled_k__BackingField). hasValue == false;
			}
			pSVar5 = "E the editor skips the check (not a store build, check not run)";
			ppSVar1 = &"  PASS  ";
			if (!bVar3) {
				ppSVar1 = &"  FAIL  ";
			}
			__this_00 = this.r;
			pSVar5 = System_String.Concat(*ppSVar1,pSVar5);
			if (__this_00 != null) {
				System_Text_StringBuilder.AppendLine(__this_00,pSVar5);
				if (!bVar3) {
					this.fails = this.fails + 1;
				}
				return;
			}
			ThrowNullReferenceException();
		}
		LAB_028e77b0:
		ThrowNullReferenceException();
	}

	private void RunF()
	{
		System_String_o **ppSVar1;
		int iVar2;
		Il2CppType *handle;
		bool bVar3;
		Il2CppObject *__this_00;
		Wardraft_Backend_CloudSave_o *pWVar4;
		System_String_o *pSVar5;
		System_Type_o *pSVar6;
		System_Reflection_FieldInfo_o *left;
		System_Action_bool__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		System_Text_StringBuilder_o *__this_02;

		__this_00 =  func_0x02600c80(Wardraft_Dev_BackendSelfTest_<>c__DisplayClass24_0_TypeInfo,method);
		System_Object.ctor(__this_00);
		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"-- F (overnight_1123) BLOCK removed / report kept");
			UnityEngine_PlayerPrefs.SetString("wd_blocked","uid_test_77");
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Backend_CloudSave.FromJson("{\"v\":2,\"name\":\"OLDSAVE\",\"coins\":5,\"blocked\":[\"uid_test_77\"],\"owned\":[\"x\"]}");
			if (pWVar4 == null) {
				bVar3 = false;
			}
			else {
				bVar3 = System_String.op_Equality(pWVar4.name,"OLDSAVE");
				if (bVar3) {
					if (pWVar4.coins == 5) {
						if (pWVar4.owned == null) goto LAB_028e7cd4;
						bVar3 = (int)pWVar4.owned.Length == 1;
					}
					else {
						bVar3 = false;
					}
				}
				else {
					bVar3 = false;
				}
				if (this == null) goto LAB_028e7cd4;
			}
			Wardraft_Dev_BackendSelfTest.Check(this,bVar3,"F an old save with a block list still loads (name / coins / owned kept)",in_x3);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.DropLegacyHiddenList();
			bVar3 = UnityEngine_PlayerPrefs.HasKey("wd_blocked");
			Wardraft_Dev_BackendSelfTest.Check(this,(bool)(~bVar3 & 1),"F the old local block list is dropped at boot",in_x3);
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Backend_CloudSave.Capture();
			if ((pWVar4 != null) && (pSVar5 = Wardraft_Backend_CloudSave.ToJson(pWVar4), pSVar5 != null)) {
				bVar3 = System_String.Contains(pSVar5,"blocked");
				Wardraft_Dev_BackendSelfTest.Check(this,(bool)(~bVar3 & 1),"F the save never writes a block list again",in_x3);
				handle = Wardraft_Match_Leaderboard_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (pSVar6 != null) {
					method_00 = (pSVar6.klass.vtable)._87_unknown.method;
					left =  (*(pSVar6.klass.vtable)._87_unknown.methodPtr)(pSVar6,"block",0x24);
					bVar3 = System_Reflection_FieldInfo.op_Equality(left,null);
					if (bVar3) {
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 =  func_0x02600e64("Wardraft.Backend.BlockList, Assembly-CSharp",Method_System_Type_GetType__, Method_Wardraft_Dev_BackendSelfTest_RunF__);
						bVar3 = System_Type.op_Equality(pSVar6,null);
					}
					else {
						bVar3 = false;
					}
					Wardraft_Dev_BackendSelfTest.Check(this,bVar3,"F no BLOCK button / BlockList left in the code",method_00);
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = Wardraft_Match_Leaderboard.IsMuted(0x4d);
					Wardraft_Dev_BackendSelfTest.Check(this,(bool)(~bVar3 & 1),"F nobody muted by an old block list",method_00);
					if (__this_00 != null) {
						iVar2 = Wardraft_Backend_PlayerReports._Reports_k__BackingField;
						*(undefined2 *)&__this_00[1].klass = 0;
						__this_01 = func_0x02600c80(System_Action<bool>_TypeInfo);
						System_Action<bool>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_BackendSelfTest_<>c__DisplayClass24_0_<RunF>b__0__, 0x0);
						Wardraft_Backend_PlayerReports.Report(0x4d,__this_01,"player_report");
						pSVar5 = "F report: started (editor = log only, no Meta here)";
						if (Wardraft_Backend_PlayerReports._Reports_k__BackingField == iVar2 + 1) {
							bVar3 = *(ushort *)&__this_00[1].klass < 0x100 && (*(ushort *)&__this_00[1].klass & 0xff) != 0;
						}
						else {
							bVar3 = false;
						}
						ppSVar1 = &"  PASS  ";
						if (!bVar3) {
							ppSVar1 = &"  FAIL  ";
						}
						__this_02 = this.r;
						pSVar5 = System_String.Concat(*ppSVar1,pSVar5);
						System_Text_StringBuilder.AppendLine(__this_02,pSVar5);
						if (!bVar3) {
							this.fails = this.fails + 1;
						}
						return;
					}
				}
			}
		}
		LAB_028e7cd4:
		ThrowNullReferenceException();
	}

	private void RunG()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *a;
		MethodInfo *extraout_x1;
		System_Text_StringBuilder_o *__this_00;

		if (this.r == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Text_StringBuilder.AppendLine(this.r,"-- G Meta name");
		pSVar3 = UnityEngine_PlayerPrefs.GetString("Username","");
		bVar2 = System_String.IsNullOrEmpty(pSVar3);
		if (bVar2) {
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_PlayerProfile.TrySetName("KEEPME");
		}
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Player_PlayerProfile.get_Name();
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
		}
		bVar2 = Wardraft_Backend_BackendBoot.ApplyMetaName("MetaPerson");
		if (bVar2) {
			bVar2 = false;
		}
		else {
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			a = Wardraft_Player_PlayerProfile.get_Name();
			bVar2 = System_String.op_Equality(a,pSVar3);
		}
		pSVar3 = System_String.Concat("G a name the player set is kept ('",pSVar3,"')");
		ppSVar1 = &"  PASS  ";
		if (bVar2 == false) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		pSVar3 = System_String.Concat(*ppSVar1,pSVar3);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,pSVar3);
			if (bVar2 == false) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_BackendSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_BackendSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_BackendSelfTest_TypeInfo.static_fields;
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
}

