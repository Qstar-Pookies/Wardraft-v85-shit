// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class GorePackEntitlement.<>c__DisplayClass14_0 // TypeDefIndex: 1965
{
	// Fields
	public Action<bool> done; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Buy>b__0(bool ok)
	{
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Action_o *pSVar1;
		System_Action_bool__o *pSVar2;

		method_00 = (ulong)ok;
		if (ok) {
			Wardraft_Arsenal_GorePackEntitlement.set_SwitchOn(true,method_00);
		}
		pSVar1 = Wardraft_Arsenal_GorePackEntitlement.Changed;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
		}
		pSVar2 = this.done;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,ok,pSVar2.method);
			return;
		}
		return;
	}
}

// Namespace: Wardraft.Arsenal
public static class GorePackEntitlement // TypeDefIndex: 1966
{
	// Fields
	private const string OnKey = "wd_gore_on";
	public static Nullable<bool> ForceActive; // 0x0
	[CompilerGenerated]
	private static Action Changed; // 0x8

	// Properties
	public static GorePackSku Sku { get; }
	public static bool Owned { get; }
	public static bool SwitchOn { get; set; }
	public static bool Active { get; }

	// Methods

	public static GorePackSku get_Sku()
	{
		bool bVar1;
		Wardraft_Arsenal_GorePackSku_o *pWVar2;

		pWVar2 = Wardraft_Arsenal_GorePackSku.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("GorePackSku", Method_UnityEngine_Resources_Load<GorePackSku>__);
			Wardraft_Arsenal_GorePackSku.cached = pWVar2;
			func_0x026009b8(Wardraft_Arsenal_GorePackSku_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Arsenal_GorePackSku.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<GorePackSku>__);
				Wardraft_Arsenal_GorePackSku.cached = pWVar2;
				func_0x026009b8(Wardraft_Arsenal_GorePackSku_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Arsenal_GorePackSku.cached;
	}

	public static bool get_Owned()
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
		Wardraft_Arsenal_GorePackSku_o *pWVar10;
		System_String_o *pSVar11;
		System_InvalidOperationException_o *this;
		Il2CppClass *pIVar12;
		Wardraft_Arsenal_IEntitlements_c *pWVar13;
		System_Int32_array *pSVar14;
		ulonglong uVar15;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar16;
		ulong uVar17;
		int *piVar18;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar19;
		Il2CppObject *pIVar20;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar21;
		uint uVar22;
		int iVar23;

		pWVar10 = Wardraft_Arsenal_GorePackSku.Get(method);
		pSVar11 = pWVar10.sku;
		bVar5 = System_String.IsNullOrEmpty(pSVar11);
		if (bVar5) {
			bVar5 = false;
		}
		else {
			pWVar7 = Wardraft_Arsenal_Entitlements.get_Current((ulong)bVar5);
			pWVar13 = pWVar7.klass;
			uVar1._0_1_ = (pWVar13._2).rank;
			uVar1._1_1_ = (pWVar13._2).minimumAlignment;
			uVar17 = (ulong)uVar1;
			if (uVar17 != 0) {
				piVar18 = &((pWVar13._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
						pVVar8 = pWVar13.vtable + *piVar18;
						goto LAB_02c89214;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c89214:
			uVar17 = (*pVVar8.methodPtr)(pWVar7,pSVar11,pVVar8.method);
			if ((uVar17 & 1) == 0) {
				bVar5 = System_String.IsNullOrEmpty(pSVar11);
				if (bVar5) {
					return false;
				}
				pSVar9 = Wardraft_Arsenal_Entitlements.get_SrvSet();
				pMVar4 = Method_System_Collections_Generic_HashSet<string>_Contains__;
				if (pSVar9._buckets != null) {
					iVar6 = FUN_0469ccb8(pSVar9,pSVar11, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
					pSVar14 = pSVar9._buckets;
					if (pSVar14 == null) {
		LAB_04698560:
						ThrowNullReferenceException();
					}
					uVar22 = (uint)pSVar14.Length;
					iVar23 = 0;
					if (uVar22 != 0) {
						iVar23 = iVar6 / (int)uVar22;
					}
					uVar3 = iVar6 - iVar23 * uVar22;
					if (uVar22 <= uVar3) {
		LAB_04698520:
						ThrowIndexOutOfRangeException();
					}
					uVar22 = pSVar14[(int)uVar3] - 1;
					if (-1 < (int)uVar22) {
						pSVar21 = pSVar9._slots;
						if (pSVar21 == null) goto LAB_04698560;
						uVar15 = pSVar21.Length;
						iVar23 = 0;
						do {
							if ((uint)uVar15 <= uVar22) goto LAB_04698520;
							if (pSVar21[uVar22].hashCode == iVar6) {
								pSVar19 = pSVar9._comparer;
								if (pSVar19 == null) goto LAB_04698560;
								pIVar12 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
								pIVar20 = pSVar21[uVar22].value;
								if (((pIVar12._2).field_0x6d & 1) == 0) {
									pIVar12 = func_0x025e34b4(pIVar12);
								}
								pSVar16 = pSVar19.klass;
								uVar2._0_1_ = (pSVar16._2).rank;
								uVar2._1_1_ = (pSVar16._2).minimumAlignment;
								uVar17 = (ulong)uVar2;
								if (uVar17 != 0) {
									piVar18 = &((pSVar16._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar12) {
											pVVar8 = pSVar16.vtable + *piVar18;
											goto LAB_046984bc;
										}
										uVar17 = uVar17 - 1;
										piVar18 = piVar18 + 4;
									} while (uVar17 != 0);
								}
								pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar19,pIVar12,0);
		LAB_046984bc:
								uVar17 = (*pVVar8.methodPtr)(pSVar19,pIVar20,pSVar11,pVVar8.method);
								if ((uVar17 & 1) != 0) {
									return true;
								}
								uVar15 = pSVar21.Length;
							}
							if ((int)(uint)uVar15 <= iVar23) {
								func_0x02600a20(&System_InvalidOperationException_TypeInfo);
								this = func_0x02600c80();
								pSVar11 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,pSVar11);
								FUN_02600b5c(this,pMVar4);
							}
							if ((uint)uVar15 <= uVar22) goto LAB_04698520;
							uVar22 = pSVar21[uVar22].next;
							iVar23 = iVar23 + 1;
						} while (-1 < (int)uVar22);
					}
				}
				return false;
			}
			bVar5 = true;
		}
		return bVar5;
	}

	public static bool get_SwitchOn()
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_gore_on",1);
		return iVar1 == 1;
	}

	public static void set_SwitchOn(bool value)
	{
		System_Action_o *pSVar1;

		UnityEngine_PlayerPrefs.SetInt("wd_gore_on",(uint)value);
		UnityEngine_PlayerPrefs.Save();
		pSVar1 = Wardraft_Arsenal_GorePackEntitlement.Changed;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}

	public static bool get_Active()
	{
		System_Nullable_bool__o SVar1;
		bool bVar2;
		int iVar3;

		SVar1 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
		if (((ushort)SVar1 & 0xff) == 0) {
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Owned(method);
			if (bVar2) {
				iVar3 = UnityEngine_PlayerPrefs.GetInt("wd_gore_on",1);
				return iVar3 == 1;
			}
			bVar2 = false;
		}
		else {
			bVar2 = 0xff < (ushort)SVar1;
		}
		return bVar2;
	}

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = Wardraft_Arsenal_GorePackEntitlement.Changed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_GorePackEntitlement.Changed, pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public static void remove_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = Wardraft_Arsenal_GorePackEntitlement.Changed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_GorePackEntitlement.Changed, pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public static void Buy(Action<bool> done)
	{
		ushort uVar1;
		Il2CppObject *this;
		MethodInfo *method_00;
		Wardraft_Arsenal_IEntitlements_o *method_01;
		Wardraft_Arsenal_GorePackSku_o *pWVar2;
		System_Action_bool__o *__this_00;
		VirtualInvokeData *pVVar3;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_IEntitlements_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		System_String_o *pSVar7;

		this =  func_0x02600c80(Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_TypeInfo, method);
		System_Object.ctor(this);
		if (this != null) {
			this[1].klass = done;
			method_00 = func_0x026009b8(this + 1,done);
			method_01 = Wardraft_Arsenal_Entitlements.get_Current(method_00);
			pWVar2 = Wardraft_Arsenal_GorePackSku.Get(method_01);
			if (pWVar2 != null) {
				pSVar7 = pWVar2.sku;
				__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_<Buy>b__0__, 0x0);
				if (method_01 != null) {
					pWVar4 = method_01.klass;
					uVar1._0_1_ = (pWVar4._2).rank;
					uVar1._1_1_ = (pWVar4._2).minimumAlignment;
					uVar5 = (ulong)uVar1;
					if (uVar5 != 0) {
						piVar6 = &((pWVar4._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
								pVVar3 = pWVar4.vtable + (*piVar6 + 1);
								goto LAB_02c94df0;
							}
							uVar5 = uVar5 - 1;
							piVar6 = piVar6 + 4;
						} while (uVar5 != 0);
					}
					pVVar3 = (VirtualInvokeData *) func_0x025e35b8(method_01,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_02c94df0:
					(*pVVar3.methodPtr)(method_01,pSVar7,__this_00,pVVar3.method);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void RaiseChanged()
	{
		System_Action_o *pSVar1;

		pSVar1 = Wardraft_Arsenal_GorePackEntitlement.Changed;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}
}

