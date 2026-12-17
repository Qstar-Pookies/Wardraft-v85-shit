// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class ImpactMarksSelfTest.<>c // TypeDefIndex: 1142
{
	// Fields
	public static readonly ImpactMarksSelfTest.<>c <>9; // 0x0
	public static Func<GameObject, IEnumerable<Collider>> <>9__21_0; // 0x8
	public static Func<Collider, bool> <>9__21_1; // 0x10
	public static Func<RaycastHit, float> <>9__21_4; // 0x18
	public static Func<RaycastHit, string> <>9__21_5; // 0x20
	public static Func<Collider, bool> <>9__21_6; // 0x28
	public static Func<Collider, bool> <>9__21_7; // 0x30

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ImpactMarksSelfTest___c_o *this;
		Wardraft_Dev_ImpactMarksSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_ImpactMarksSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo.static_fields;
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

	internal IEnumerable<Collider> <Test>b__21_0(GameObject r)
	{
		MethodInfo *pMVar1;
		System_Type_o *pSVar2;
		long lVar3;
		System_Collections_Generic_IEnumerable_Collider__o *pSVar4;
		long lVar5;
		long *plVar6;
		longlong *plVar7;
		System_RuntimeTypeHandle_o handle;
		undefined8 unaff_x30;

		pMVar1 = Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__;
		if (r != null) {
			plVar6 = *(long **)(Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__ + 0x38);
			if (plVar6 == (long *)0x0) {
				func_0x025e3510(Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
				plVar6 = *(long **)(pMVar1 + 0x38);
			}
			lVar5 = *plVar6;
			plVar7 = *(longlong **)(lVar5 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				plVar7 = *(longlong **)(lVar5 + 0x38);
				if (plVar7 == (longlong *)0x0) {
					func_0x025e3510(lVar5);
					plVar7 = *(longlong **)(lVar5 + 0x38);
				}
			}
			handle.value = *plVar7;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = System_Type.GetTypeFromHandle(handle);
			lVar3 = FUN_054635b0(r,pSVar2,1,1,0,0,0,0,unaff_x30);
			lVar5 = *(long *)(*(long *)(lVar5 + 0x38) + 8);
			if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
				lVar5 = func_0x025e34b4(lVar5);
			}
			if (lVar3 == 0) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 = func_0x02600b70(lVar3,lVar5);
				if (pSVar4 == null) {
					ThrowInvalidCastException(lVar3,lVar5);
				}
			}
			return pSVar4;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Test>b__21_1(Collider c)
	{
		bool bVar1;

		if (c != null) {
			bVar1 = UnityEngine_Collider.get_enabled(c);
			if (bVar1) {
				bVar1 = UnityEngine_Collider.get_isTrigger(c);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal float <Test>b__21_4(RaycastHit hh)
	{
		return hh.m_Distance;
	}

	internal string <Test>b__21_5(RaycastHit hh)
	{
		int layer;
		UnityEngine_Object_o *__this_00;
		System_String_o *pSVar1;
		UnityEngine_Collider_o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		System_String_o *arg1;
		Il2CppObject *arg2;
		float fStack_34;

		__this_00 = UnityEngine_RaycastHit.get_collider(hh);
		if (__this_00 != null) {
			pSVar1 = UnityEngine_Object.get_name(__this_00);
			__this_01 = UnityEngine_RaycastHit.get_collider(hh);
			if ((__this_01 != null) && (__this_02 = UnityEngine_Component.get_gameObject(__this_01), __this_02 != null)) {
				layer = UnityEngine_GameObject.get_layer(__this_02);
				arg1 = UnityEngine_LayerMask.LayerToName(layer);
				fStack_34 = UnityEngine_RaycastHit.get_distance(hh);
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_34);
				pSVar1 = System_String.Format("{0}@{1} {2:F2}m",pSVar1,arg1,arg2);
				return pSVar1;
			}
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__21_6(Collider c)
	{
		bool bVar1;

		if (c != null) {
			bVar1 = UnityEngine_Collider.get_enabled(c);
			if (bVar1) {
				bVar1 = UnityEngine_Collider.get_isTrigger(c);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__21_7(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		long lVar9;

		if (c == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		method_00 = extraout_x1;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo);
			method_00 = extraout_x1_00;
		}
		pSVar4 = Wardraft_Dev_ImpactMarksSelfTest.Key(pSVar4,method_00);
		if (pSVar4 != "Wall") {
			if (pSVar4 == null) {
				return false;
			}
			if ("Wall" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Wall"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Wall"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private struct ImpactMarksSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 1143
{
	// Fields
	public Camera cam; // 0x0
	public RenderTexture rt; // 0x8
	public Texture2D tex; // 0x10
}

// Namespace: 
[CompilerGenerated]
private sealed class ImpactMarksSelfTest.<>c__DisplayClass21_1 // TypeDefIndex: 1144
{
	// Fields
	public string name; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__3(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_String_o *pSVar9;
		long lVar10;

		pSVar4 = UnityEngine_Object.get_name(c);
		method_00 = extraout_x1;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo);
			method_00 = extraout_x1_00;
		}
		pSVar4 = Wardraft_Dev_ImpactMarksSelfTest.Key(pSVar4,method_00);
		pSVar9 = this.name;
		if (pSVar4 != pSVar9) {
			if (pSVar4 == null) {
				return false;
			}
			if (pSVar9 == null) {
				return false;
			}
			if (pSVar4._stringLength != pSVar9._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &pSVar9._firstChar;
			lVar10 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar10,0);
				uVar6 = FUN_04b9ca60(lVar10,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar10 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar10,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ImpactMarksSelfTest.<Finish>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1145
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ImpactMarksSelfTest <>4__this; // 0x20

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
		int iVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *arg1;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Text_StringBuilder_o *pSVar4;
		Wardraft_Dev_ImpactMarksSelfTest_o *pWVar5;
		int iStack_3c;
		int iStack_38;
		int iStack_34;

		if (this.__1__state != 0) {
			return false;
		}
		pWVar5 = this.__4__this;
		this.__1__state = -1;
		if (pWVar5 != null) {
			iVar1 = pWVar5.failures;
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_ImpactMarksSelfTest._Failures_k__BackingField = iVar1;
			pSVar4 = pWVar5.report;
			if (pWVar5.failures == 0) {
				iStack_3c = pWVar5.checks;
				pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_3c);
				pSVar3 = System_String.Format("ALL PASSED ({0} checks)",pIVar2);
			}
			else {
				iStack_34 = pWVar5.failures;
				pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_34);
				iStack_38 = pWVar5.checks;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
				pSVar3 = System_String.Format("{0} FAILED of {1} checks",pIVar2,arg1);
			}
			if (pSVar4 != null) {
				System_Text_StringBuilder.AppendLine(pSVar4,pSVar3);
				pSVar4 = pWVar5.report;
				if (pSVar4 != null) {
					pSVar3 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_ImpactMarksSelfTest._LastReport_k__BackingField = pSVar3;
					func_0x026009b8(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo.static_fields,pSVar3);
					System_IO_Directory.CreateDirectory("Logs");
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_IO_File.WriteAllText("Logs/impact_marks.txt", Wardraft_Dev_ImpactMarksSelfTest. _LastReport_k__BackingField);
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ImpactMarksSelfTest. _LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ImpactMarksSelfTest_<Finish>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class ImpactMarksSelfTest.<Guarded>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1146
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ImpactMarksSelfTest <>4__this; // 0x20
	private IEnumerator <e>5__2; // 0x28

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
		int iVar1;
		ushort uVar2;
		ushort uVar3;
		System_Text_StringBuilder_o *__this_00;
		System_Collections_IEnumerator_o *pSVar4;
		VirtualInvokeData *pVVar5;
		Il2CppObject *pIVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Dev_ImpactMarksSelfTest_o *__this_01;

		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
				return false;
			}
			if (iVar1 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField = true;
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00);
			__this_01.report = __this_00;
			func_0x026009b8(&__this_01.report,__this_00);
			pSVar4 = Wardraft_Dev_ImpactMarksSelfTest.Test(__this_01,method_00);
			this._e_5__2 = pSVar4;
			func_0x026009b8();
		}
		pSVar4 = this._e_5__2;
		pSVar7 = pSVar4.klass;
		uVar2._0_1_ = (pSVar7._2).rank;
		uVar2._1_1_ = (pSVar7._2).minimumAlignment;
		uVar8 = (ulong)uVar2;
		if (uVar8 != 0) {
			piVar9 = &((pSVar7._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar5 = pSVar7.vtable + *piVar9;
					goto LAB_029fb1b4;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029fb1b4:
		uVar8 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
		if ((uVar8 & 1) == 0) {
			return false;
		}
		pSVar4 = this._e_5__2;
		pSVar7 = pSVar4.klass;
		uVar3._0_1_ = (pSVar7._2).rank;
		uVar3._1_1_ = (pSVar7._2).minimumAlignment;
		uVar8 = (ulong)uVar3;
		if (uVar8 != 0) {
			piVar9 = &((pSVar7._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar5 = pSVar7.vtable + (*piVar9 + 1);
					goto LAB_029fb224;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4,System_Collections_IEnumerator_TypeInfo,1);
		LAB_029fb224:
		pIVar6 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
		this.__2__current = pIVar6;
		func_0x026009b8(&this.__2__current);
		this.__1__state = 2;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ImpactMarksSelfTest_<Guarded>d__19_System_Collections_IEnumerator_Reset__);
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
private sealed class ImpactMarksSelfTest.<Test>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1147
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ImpactMarksSelfTest <>4__this; // 0x20
	private ImpactMarksSelfTest.<>c__DisplayClass21_0 <>8__1; // 0x28
	private ImpactMarksSelfTest.<>c__DisplayClass21_1 <>8__2; // 0x40
	private float <wait>5__2; // 0x48
	private ImpactManager <im>5__3; // 0x50
	private BulletHoleRenderer <marks>5__4; // 0x58
	private GunData <data>5__5; // 0x60
	private Renderer <marksR>5__6; // 0x68
	private List<Collider> <colliders>5__7; // 0x70
	private GameObject <camGo>5__8; // 0x78
	private HashSet<SurfaceType> <covered>5__9; // 0x80
	private int <idx>5__10; // 0x88
	[TupleElementNames(new[] { "name", "label" })]
	private ValueTuple<string, string>[] <>7__wrap10; // 0x90
	private int <>7__wrap11; // 0x98
	private string <label>5__13; // 0xA0
	private bool <remote>5__14; // 0xA8
	private Collider <target>5__15; // 0xB0
	private Vector3 <origin>5__16; // 0xB8
	private Vector3 <dir>5__17; // 0xC4
	private int <added>5__18; // 0xD0
	private int <slot>5__19; // 0xD4
	private float <until>5__20; // 0xD8
	private int <live>5__21; // 0xDC
	private float <settle>5__22; // 0xE0
	private GameObject <box>5__23; // 0xE8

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
		float *pfVar1;
		float *pfVar2;
		System_String_o **ppSVar3;
		int iVar4;
		char cVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o *pUVar8;
		UnityEngine_Vector3_o *pUVar9;
		System_Collections_Generic_List_T__o *pSVar10;
		undefined8 uVar11;
		bool bVar12;
		bool bVar13;
		int iVar14;
		int extraout_w0;
		int iVar15;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *pUVar16;
		UnityEngine_Transform_o *pUVar17;
		System_Type_o *pSVar18;
		UnityEngine_Collider_o *pUVar19;
		System_Func_Collider__bool__o **ppSVar20;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar21;
		undefined8 *puVar22;
		Wardraft_Dev_ImpactMarksSelfTest_c *method_00;
		System_Diagnostics_Stopwatch_o *pSVar23;
		System_Object_array *pSVar24;
		Il2CppObject *pIVar25;
		long lVar26;
		System_String_o *pSVar27;
		Il2CppObject *pIVar28;
		Il2CppObject *arg2;
		UnityEngine_RenderTexture_o *pUVar29;
		System_Collections_IEnumerator_o *pSVar30;
		long *plVar31;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Material_o *pUVar32;
		System_Collections_Generic_List_object__o *__this_02;
		System_String_o *pSVar33;
		long lVar34;
		UnityEngine_RaycastHit_array *source;
		System_Func_RaycastHit__float__o **ppSVar35;
		System_Linq_IOrderedEnumerable_TSource__o *pSVar36;
		System_Func_RaycastHit__string__o **ppSVar37;
		System_Collections_Generic_IEnumerable_string__o *values;
		UnityEngine_Shader_o *__this_03;
		UnityEngine_GameObject_array *pUVar38;
		System_Func_GameObject__IEnumerable_Collider___o **ppSVar39;
		UnityEngine_RenderTexture_o **ppUVar40;
		System_Collections_Generic_HashSet_SurfaceType__o *__this_04;
		Wardraft_Effects_ImpactManager_c *pWVar41;
		undefined8 uVar42;
		System_ValueTuple_string__string__array **ppSVar43;
		Wardraft_Dev_ImpactMarksSelfTest___c__DisplayClass21_1_o *pWVar44;
		System_Func_object__bool__o *__this_05;
		System_Collections_Generic_List_TSource__o *source_00;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		MethodInfo *pMVar45;
		System_String_o *method_05;
		MethodInfo *pMVar46;
		UnityEngine_Vector3_o *pUVar47;
		UnityEngine_Vector3_StaticFields *pUVar48;
		Wardraft_Effects_ImpactManager_Look_o *__return_storage_ptr__;
		System_String_o **ppSVar49;
		UnityEngine_Vector3_o *pUVar50;
		System_Object_array *pSVar51;
		System_Object_array *pSVar52;
		Wardraft_Effects_ImpactManager_StaticFields *pWVar53;
		Wardraft_Effects_BulletHoleRenderer_o *pWVar54;
		System_ValueTuple_string__string__array *pSVar55;
		uint uVar56;
		ulong uVar57;
		long lVar58;
		UnityEngine_Color32_o UVar59;
		int *piVar60;
		long lVar61;
		long lVar62;
		long lVar63;
		ulong uVar64;
		Wardraft_Dev_ImpactMarksSelfTest___c__DisplayClass21_1_o **ppWVar65;
		UnityEngine_Collider_o **ppUVar66;
		System_Collections_Generic_List_Collider__o *pSVar67;
		Wardraft_Weapons_GunData_o *pWVar68;
		uint uVar69;
		Wardraft_Effects_ImpactManager_o **ppWVar70;
		Wardraft_Effects_BulletHoleRenderer_o **ppWVar71;
		UnityEngine_Object_o *pUVar72;
		UnityEngine_GameObject_o **ppUVar73;
		Wardraft_Effects_ImpactManager_o *x;
		Wardraft_Weapons_GunData_o **ppWVar74;
		System_Text_StringBuilder_o *pSVar75;
		System_Func_GameObject__IEnumerable_Collider___o *__this_06;
		UnityEngine_Camera_o *__this_07;
		UnityEngine_Texture2D_o **ppUVar76;
		UnityEngine_Texture2D_o *pUVar77;
		System_Func_RaycastHit__float__o *__this_08;
		System_Func_RaycastHit__string__o *pSVar78;
		UnityEngine_Renderer_o **ppUVar79;
		UnityEngine_Object_o *pUVar80;
		UnityEngine_Rigidbody_o *__this_09;
		System_Func_Collider__bool__o *pSVar81;
		Wardraft_Dev_ImpactMarksSelfTest___c__DisplayClass21_0_o *pWVar82;
		Wardraft_Dev_ImpactMarksSelfTest_o *__this_10;
		Wardraft_Dev_ImpactMarksSelfTest___c_o *pWVar83;
		UnityEngine_Camera_o *pUVar84;
		UnityEngine_Renderer_o *pUVar85;
		float fVar86;
		float fVar87;
		float fVar88;
		double dVar89;
		undefined4 uVar90;
		float fVar91;
		undefined4 uVar92;
		undefined4 uVar93;
		undefined4 uVar94;
		float fVar95;
		float fVar96;
		float fVar97;
		float fVar98;
		undefined4 uVar99;
		float fVar100;
		undefined4 uVar101;
		float fVar102;
		float fVar103;
		float fVar104;
		undefined4 uVar105;
		undefined4 uVar106;
		undefined4 uVar107;
		undefined4 uVar108;
		float fVar109;
		float fVar110;
		UnityEngine_Quaternion_o UVar111;
		UnityEngine_Vector3_o UVar112;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar113;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o bulletDirection;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o origin_02;
		undefined1 auVar114 [16];
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o dir;
		int iStack_2d4;
		int iStack_2d0;
		int iStack_2cc;
		float fStack_2c8;
		undefined1 auStack_2c4 [4];
		System_Collections_Generic_List_T__o *apSStack_2c0 [2];
		UnityEngine_Object_o *pUStack_2b0;
		uint uStack_2a8;
		float fStack_2a4;
		float fStack_2a0;
		float fStack_29c;
		int iStack_298;
		System_Collections_Generic_List_T__o *apSStack_290 [2];
		UnityEngine_Object_o *pUStack_280;
		uint uStack_278;
		float fStack_274;
		float fStack_270;
		float fStack_26c;
		int iStack_268;
		System_Collections_Generic_List_Enumerator_T__o SStack_260;
		uint uStack_248;
		float fStack_244;
		float fStack_240;
		float fStack_23c;
		int iStack_238;
		undefined8 uStack_228;
		float fStack_220;
		undefined8 uStack_218;
		float fStack_210;
		undefined8 uStack_208;
		float fStack_200;
		ulong uStack_1f8;
		float fStack_1f0;
		System_TimeSpan_o SStack_1e8;
		System_Collections_Generic_List_T__o *pSStack_1e0;
		undefined8 uStack_1d8;
		UnityEngine_Object_o *pUStack_1d0;
		uint uStack_1c8;
		float fStack_1c4;
		float fStack_1c0;
		undefined8 uStack_1bc;
		UnityEngine_Vector3_o UStack_1b0;
		UnityEngine_Vector3_o UStack_1a0;
		UnityEngine_Vector3_o UStack_190;
		System_Collections_Generic_List_T__o *pSStack_180;
		undefined8 uStack_178;
		UnityEngine_Object_o *pUStack_170;
		uint uStack_168;
		float fStack_164;
		float fStack_160;
		undefined8 uStack_15c;
		undefined1 auStack_150 [12];
		float fStack_144;
		UnityEngine_Vector3_o UStack_140;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Vector3_o UStack_120;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		UnityEngine_Object_o *pUStack_e0;
		uint uStack_d4;
		float afStack_d0 [2];
		UnityEngine_Vector3_o UStack_c8;
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_SceneManagement_Scene_o aUStack_a8 [2];

		aUStack_a8[0].m_Handle = 0;
		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		UStack_c8.z = 0.0;
		UStack_c8.x = 0.0;
		UStack_c8.y = 0.0;
		afStack_d0[0] = 0.0;
		afStack_d0[1] = 0.0;
		uStack_d4 = 0;
		uStack_f0 = 0x0;
		uStack_e8._0_4_ = 0.0;
		uStack_e8._4_4_ = 0.0;
		pUStack_e0 = 0x0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_130.z = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		UStack_140.z = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		stack0xfffffffffffffeb8 = 0;
		auStack_150._0_4_ = 0.0;
		auStack_150._4_4_ = 0.0;
		UStack_190.z = 0.0;
		UStack_190.x = 0.0;
		UStack_190.y = 0.0;
		UStack_1a0.z = 0.0;
		UStack_1a0.x = 0.0;
		UStack_1a0.y = 0.0;
		UStack_1b0.z = 0.0;
		UStack_1b0.x = 0.0;
		UStack_1b0.y = 0.0;
		uStack_15c._0_4_ = 0.0;
		uStack_15c._4_4_ = 0;
		fStack_160 = 0.0;
		uStack_178._0_4_ = 0.0;
		uStack_178._4_4_ = 0.0;
		pSStack_180 = 0x0;
		uStack_168 = 0;
		fStack_164 = 0.0;
		pUStack_170 = 0x0;
		uStack_1bc._0_4_ = 0.0;
		uStack_1bc._4_4_ = 0;
		fStack_1c0 = 0.0;
		uStack_1d8._0_4_ = 0.0;
		uStack_1d8._4_4_ = 0.0;
		pSStack_1e0 = 0x0;
		uStack_1c8 = 0;
		fStack_1c4 = 0.0;
		pUStack_1d0 = 0x0;
		SStack_1e8._ticks = 0;
		if (0xe < (uint)this.__1__state) {
			return false;
		}
		__this_10 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField = true;
			if (__this_10 == null) goto code_r0x029ff748;
			__this_10.failures = 0;
			__this_10.checks = 0;
			pSVar75 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar75,"=== Impact marks test (2026-11-18 visuals_1118): marks on every surface, visible, by material, moving, cap ===\n");
			__this_10.report = pSVar75;
			func_0x026009b8(&__this_10.report,pSVar75);
			fVar104 = UnityEngine_Time.get_realtimeSinceStartup();
			this._wait_5__2 = fVar104 + 5.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		default:
			this.__1__state = -1;
			return false;
		case 5:
			this.__1__state = -1;
		code_r0x029ffff4:
			if (this._marks_5__4 == null) goto code_r0x029ff748;
			if ((this._marks_5__4._Added_k__BackingField != this._added_5__18) || (fVar104 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__20 <= fVar104)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar15 = 6;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar15 = 5;
			}
			goto code_r0x02a0004c;
		case 6:
			this.__1__state = -1;
			this._live_5__21 = 0;
			fVar104 = UnityEngine_Time.get_realtimeSinceStartup();
			this._settle_5__22 = fVar104 + 1.1;
			goto code_r0x029fc268;
		case 7:
			this.__1__state = -1;
		code_r0x029fc268:
			fVar104 = UnityEngine_Time.get_realtimeSinceStartup();
			if (this._settle_5__22 <= fVar104) {
				ppUVar66 = &this._target_5__15;
				pUVar19 = *ppUVar66;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar15 = Wardraft_Effects_ImpactSurface.At(pUVar19,* &Wardraft_Effects_ImpactManager. TintMetal,0);
				Wardraft_Effects_ImpactManager.LookOf(__return_storage_ptr__,iVar15);
				pWVar54 = this._marks_5__4;
				if (pWVar54 != null) {
					if (pWVar54._Added_k__BackingField == this._added_5__18 + 1) {
						bVar12 = Wardraft_Effects_BulletHoleRenderer.TryGet(pWVar54,this._slot_5__19,&UStack_b8,&UStack_c8, (int *)(afStack_d0 + 1),afStack_d0);
						pWVar54 = this._marks_5__4;
						if (pWVar54 == null) goto code_r0x029ff748;
					}
					else {
						bVar12 = false;
					}
					Wardraft_Effects_BulletHoleRenderer.TryGet(pWVar54,this._slot_5__19,&UStack_b8,&UStack_c8,(int *)(afStack_d0 + 1), afStack_d0);
					if (bVar12 == false) {
						pSVar24 = func_0x02600adc(object___TypeInfo,4);
						if (pSVar24 != null) {
							pSVar27 = this._label_5__13;
							if ((pSVar27 != null) && (lVar26 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) {
		code_r0x029ff488:
								uVar42 = func_0x02600cac();
								FUN_02600b5c(uVar42,0);
							}
							if ((int)pSVar24.Length != 0) {
								pSVar24[0] = pSVar27;
								func_0x026009b8(pSVar24.m_Items,pSVar27);
								SStack_260._list = CONCAT44(SStack_260._list._4_4_,iVar15);
								pIVar25 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_260);
								if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
								if (1 < (uint)pSVar24.Length) {
									pSVar24[1] = pIVar25;
									func_0x026009b8(pSVar24.m_Items + 1,pIVar25);
									pSVar27 = "{0} ({1}, {2} bullet): no mark (LastMarked {3})";
									ppSVar49 = &"own";
									if (this._remote_5__14 != false) {
										ppSVar49 = &"remote";
									}
									pSVar33 = *ppSVar49;
									if ((pSVar33 != null) && (lVar26 = func_0x02600b70(pSVar33,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
									if (2 < (uint)pSVar24.Length) {
										pSVar24[2] = pSVar33;
										func_0x026009b8(pSVar24.m_Items + 2,pSVar33);
										if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										SStack_260._list =  CONCAT71(SStack_260._list._1_7_, *(undefined1 *) &(Wardraft_Effects_ImpactManager. LastNormal).x);
										pIVar25 = func_0x02600b74(bool_TypeInfo,&SStack_260);
										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
										if (3 < (uint)pSVar24.Length) {
											pSVar24[3] = pIVar25;
											func_0x026009b8(pSVar24.m_Items + 3,pIVar25);
											pIVar25 = 0x0;
											pSVar27 = System_String.Format(pSVar27,pSVar24);
											if (__this_10 != null) goto code_r0x029fff58;
											goto code_r0x029ff748;
										}
									}
								}
							}
		code_r0x029ffe2c:
							ThrowIndexOutOfRangeException();
						}
					}
					else if (this._covered_5__9 != null)
					{
						System_Collections_Generic_HashSet<Int32Enum>.Add(this._covered_5__9,iVar15,  Method_System_Collections_Generic_HashSet<SurfaceType>_Add__);
						fVar104 = afStack_d0[1];
						pSVar24 = func_0x02600adc(object___TypeInfo,4);
						ppSVar49 = &this._label_5__13;
						pSVar27 = *ppSVar49;
						if (pSVar24 != null) {
							if ((pSVar27 == null) || (lVar26 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar26 != 0)) {
								if ((int)pSVar24.Length != 0) {
									pSVar24[0] = pSVar27;
									func_0x026009b8(pSVar24.m_Items,pSVar27);
									SStack_260._list =  CONCAT44(SStack_260._list._4_4_,afStack_d0[1]);
									pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_260);
									if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
									if (1 < (uint)pSVar24.Length) {
										pSVar24[1] = pIVar25;
										func_0x026009b8(pSVar24.m_Items + 1,pIVar25);
										uStack_1f8 = CONCAT44(uStack_1f8._4_4_,extraout_w0);
										pIVar25 = func_0x02600b74(int_TypeInfo,&uStack_1f8);
										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
										if (2 < (uint)pSVar24.Length) {
											pSVar24[2] = pIVar25;
											func_0x026009b8(pSVar24.m_Items + 2,pIVar25);
											uStack_208 = CONCAT44(uStack_208._4_4_,iVar15);
											pIVar25 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&uStack_208);
											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
											if (3 < (uint)pSVar24.Length) {
												pSVar24[3] = pIVar25;
												func_0x026009b8(pSVar24.m_Items + 3,pIVar25);
												pMVar46 = 0x0;
												pSVar27 = System_String.Format("{0}: mark cell {1}, want {2} for {3}",pSVar24);
												if (__this_10 != null) {
													__this_10.checks = __this_10.checks + 1;
													if (fVar104 != (float)extraout_w0) {
														Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pMVar46);
													}
													fVar98 = UStack_b8.z;
													fVar100 = UStack_b8.y;
													fVar104 = UStack_b8.x;
													fVar103 = (this._origin_5__16).x;
													uVar99 = (this._origin_5__16).y;
													uVar101 = (this._origin_5__16).z;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar86 = UStack_b8.z;
													fVar102 = UStack_b8.y;
													fVar97 = UStack_b8.x;
													pWVar82 = &this.__8__1;
													pUVar84 = pWVar82.cam;
													if (pUVar84 != null) {
														fVar103 = fVar103 - fVar104;
														uVar107 = (this._dir_5__17).x;
														uVar108 = (this._dir_5__17).y;
														fVar91 = (this._dir_5__17).z;
														fVar104 = SQRT(((float)uVar101 - fVar98) * ((float)uVar101 - fVar98) + fVar103 * fVar103 + ((float)uVar99 - fVar100) * ((float)uVar99 - fVar100)) * 0.9;
														fVar100 = (float)func_0x05699be0((afStack_d0[0] * 1.6) / fVar104);
														UnityEngine_Camera.set_fieldOfView(pUVar84,fVar100 * 114.59156);
														if (pWVar82.cam != null) {
															pUVar17 = UnityEngine_Component.get_transform(pWVar82.cam);
															pUVar47 = &this._dir_5__17;
															UVar113 = *pUVar47;
															if (ABS((this._dir_5__17).y) <= 0.9) {
																pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
																pUVar50 = &pUVar48.upVector;
																pUVar8 = &pUVar48.upVector;
																pUVar9 = &pUVar48.upVector;
															}
															else {
																pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
																pUVar50 = &pUVar48.forwardVector;
																pUVar8 = &pUVar48.forwardVector;
																pUVar9 = &pUVar48.forwardVector;
															}
															upwards.z = pUVar9.z;
															upwards.y = pUVar8.y;
															upwards.x = pUVar50.x;
															UVar111 = UnityEngine_Quaternion.LookRotation(UVar113,upwards);
															if (pUVar17 != null) {
																position_00.x = fVar97 - (float)uVar107 * fVar104;
																fVar102 = fVar102 - (float)uVar108 * fVar104;
																fVar86 = fVar86 - fVar104 * fVar91;
																position_00.y = fVar102;
																position_00.z = fVar86;
																UnityEngine_Transform.SetPositionAndRotation(pUVar17,position_00,UVar111);
																__this_01 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
																System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<Renderer>__ctor__);
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar24 = UnityEngine_Object.FindObjectsOfType<object>(

																										Method_UnityEngine_Object_FindObjectsOfType<Renderer>__);
																uStack_d4 = 0;
																if (pSVar24 != null) {
																	uVar56 = (uint)pSVar24.Length;
																	if (0 < (int)uVar56) {
																		do {
																			if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
																			pUVar80 =  pSVar24[(int)uStack_d4];
																			pUVar72 = this._marksR_5__6;
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			bVar12 = UnityEngine_Object.op_Inequality(pUVar80,pUVar72);
																			if (bVar12) {
																				if (pUVar80 == null) goto code_r0x029ff748;
																				bVar12 = UnityEngine_Renderer.get_enabled(pUVar80);
																				if (bVar12) {
																					pUVar72 =  UnityEngine_Renderer.get_sharedMaterial(pUVar80);
																					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c(UnityEngine_Object_TypeInfo);
																					}
																					bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
																					if (bVar12) {
																						pUVar32 = UnityEngine_Renderer.get_sharedMaterial(pUVar80);
																						if (pUVar32 == null) goto code_r0x029ff748;
																						iVar14 = UnityEngine_Material.get_renderQueue(pUVar32);
																						if (0xb53 < iVar14) {
																							UnityEngine_Renderer.get_bounds(&SStack_260, pUVar80);
																							point.y = UStack_b8.y;
																							point.x = UStack_b8.x;
																							point.z = UStack_b8.z;
																							uStack_e8._0_4_ = (float)SStack_260._index;
																							uStack_e8._4_4_ = (float)SStack_260._version;
																							uStack_f0 = SStack_260._list;
																							pUStack_e0 = SStack_260._current;
																							fVar104 = UnityEngine_Bounds.SqrDistance(&uStack_f0, point);
																							if (fVar104 < 1.0) {
																								UnityEngine_Renderer.set_enabled(pUVar80,false);
																								pMVar46 = Method_System_Collections_Generic_List<Renderer>_Add__;
																								if (__this_01 == null) goto code_r0x029ff748;
																								pSVar51 = __this_01._items;
																								__this_01._version = __this_01._version + 1;
																								if (pSVar51 == null) goto code_r0x029ff748;
																								uVar56 = __this_01._size;
																								if (uVar56 < (uint)pSVar51.Length) {
																									__this_01._size = uVar56 + 1;
																									pSVar51[(int)uVar56] = pUVar80;
																									func_0x026009b8(pSVar51.m_Items + (int)uVar56, pUVar80);
																								}
																								else {
																									System_Collections_Generic_List<object>.AddWithResize(__this_01,pUVar80, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar46 + 0x20) + 0xc0) + 0x70));
																								}
																							}
																						}
																					}
																				}
																			}
																			uStack_d4 = uStack_d4 + 1;
																			uVar56 = (uint)pSVar24.Length;
																		} while ((int)uStack_d4 < (int)uVar56);
																	}
																	__this_02 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
																	System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<Renderer>__ctor__);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar24 = UnityEngine_Object.FindObjectsOfType<object>(

																										Method_UnityEngine_Object_FindObjectsOfType<PlayerCombatState>__);
																	uStack_d4 = 0;
																	if (pSVar24 != null) {
																		uVar56 = (uint)pSVar24.Length;
																		if (0 < (int)uVar56) {
																			do {
																				if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
																				if (( pSVar24[(int)uStack_d4] == null) || (pSVar51 = UnityEngine_Component.GetComponentsInChildren<object>( pSVar24[(int)uStack_d4], 

																										Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar51 == null)) goto code_r0x029ff748;
																				uVar56 = (uint)pSVar51.Length;
																				if (0 < (int)uVar56) {
																					uVar69 = 0;
																					do {
																						if (uVar56 <= uVar69) goto code_r0x029ffe2c;
																						pUVar85 =  pSVar51[(int)uVar69];
																						if (pUVar85 == null) goto code_r0x029ff748;
																						bVar12 = UnityEngine_Renderer.get_enabled(pUVar85);
																						if (bVar12) {
																							UnityEngine_Renderer.set_enabled(pUVar85,false);
																							pMVar46 = Method_System_Collections_Generic_List<Renderer>_Add__;
																							if (__this_02 == null) goto code_r0x029ff748;
																							pSVar52 = __this_02._items;
																							__this_02._version = __this_02._version + 1;
																							if (pSVar52 == null) goto code_r0x029ff748;
																							uVar56 = __this_02._size;
																							if (uVar56 < (uint)pSVar52.Length) {
																								__this_02._size = uVar56 + 1;
																								pSVar52[(int)uVar56] = pUVar85;
																								func_0x026009b8(pSVar52.m_Items + (int)uVar56,pUVar85);
																							}
																							else {
																								System_Collections_Generic_List<object>.AddWithResize(__this_02,pUVar85, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar46 + 0x20) + 0xc0) + 0x70));
																							}
																						}
																						uVar56 = (uint)pSVar51.Length;
																						uVar69 = uVar69 + 1;
																					} while ((int)uVar69 < (int)uVar56);
																				}
																				uStack_d4 = uStack_d4 + 1;
																				uVar56 = (uint)pSVar24.Length;
																			} while ((int)uStack_d4 < (int)uVar56);
																		}
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		pSVar24 = UnityEngine_Object.FindObjectsOfType<object>(

																										Method_UnityEngine_Object_FindObjectsOfType<LocalAvatar>__);
																		uStack_d4 = 0;
																		if (pSVar24 != null) {
																			uVar56 = (uint)pSVar24.Length;
																			if (0 < (int)uVar56) {
																				do {
																					if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
																					if (( pSVar24[(int)uStack_d4] == null) || (pSVar51 = UnityEngine_Component.GetComponentsInChildren<object>( pSVar24[(int)uStack_d4], 

																										Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar51 == null)) goto code_r0x029ff748;
																					uVar56 = (uint)pSVar51.Length;
																					if (0 < (int)uVar56) {
																						uVar69 = 0;
																						do {
																							if (uVar56 <= uVar69) goto code_r0x029ffe2c;
																							pUVar85 =  pSVar51[(int)uVar69];
																							if (pUVar85 == null) goto code_r0x029ff748;
																							bVar12 = UnityEngine_Renderer.get_enabled(pUVar85);
																							if (bVar12) {
																								UnityEngine_Renderer.set_enabled(pUVar85,false);
																								pMVar46 = Method_System_Collections_Generic_List<Renderer>_Add__;
																								if (__this_02 == null) goto code_r0x029ff748;
																								pSVar52 = __this_02._items;
																								__this_02._version = __this_02._version + 1;
																								if (pSVar52 == null) goto code_r0x029ff748;
																								uVar56 = __this_02._size;
																								if (uVar56 < (uint)pSVar52.Length) {
																									__this_02._size = uVar56 + 1;
																									pSVar52[(int)uVar56] = pUVar85;
																									func_0x026009b8(pSVar52.m_Items + (int)uVar56, pUVar85);
																								}
																								else {
																									System_Collections_Generic_List<object>.AddWithResize(__this_02,pUVar85, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar46 + 0x20) + 0xc0) + 0x70));
																								}
																							}
																							uVar56 = (uint)pSVar51.Length;
																							uVar69 = uVar69 + 1;
																						} while ((int)uVar69 < (int)uVar56);
																					}
																					uStack_d4 = uStack_d4 + 1;
																					uVar56 = (uint)pSVar24.Length;
																				} while ((int)uStack_d4 < (int)uVar56);
																			}
																			if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			lVar26 = Wardraft_Dev_ImpactMarksSelfTest.<Test>g__Grab_21_2(pWVar82);
																			pUVar77 = (this.__8__1).tex;
																			pSVar27 = ".png";
																			pSVar33 = System_String.Concat("marks_",this._label_5__13, ".png");
																			Wardraft_Dev_ImpactMarksSelfTest.SavePng(pUVar77,pSVar33,pSVar27);
																			if (this._marksR_5__6 != null) {
																				UnityEngine_Renderer.set_enabled(this._marksR_5__6,false);
																				lVar34 = Wardraft_Dev_ImpactMarksSelfTest.<Test>g__Grab_21_2(pWVar82);
																				if ((this._marksR_5__6 != null) && (UnityEngine_Renderer.set_enabled(this._marksR_5__6,true), __this_01 != null)) {
																					System_Collections_Generic_List<object>.GetEnumerator(&SStack_260,__this_01, 

																										Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
																					SStack_110._index = SStack_260._index;
																					SStack_110._version = SStack_260._version;
																					SStack_110._list = SStack_260._list;
																					SStack_110._current = SStack_260._current;
																					while (bVar12 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), bVar12) {
																						UnityEngine_Renderer.set_enabled(SStack_110._current, true);
																					}
																					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
																					if (__this_02 != null) {
																						System_Collections_Generic_List<object>.GetEnumerator(&SStack_260,__this_02, 

																										Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
																						SStack_110._index = SStack_260._index;
																						SStack_110._version = SStack_260._version;
																						SStack_110._list = SStack_260._list;
																						SStack_110._current = SStack_260._current;
																						while (bVar12 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar25 = SStack_110._current, bVar12) {
																							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c();
																							}
																							bVar12 = UnityEngine_Object.op_Inequality(pIVar25, 0x0);
																							if (bVar12) {
																								UnityEngine_Renderer.set_enabled(pIVar25,true);
																							}
																						}
																						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
																						if (lVar26 != 0) {
																							iVar14 = 0;
																							lVar58 = lVar34 + 0x91a8;
																							lVar61 = lVar26 + 0x91a8;
																							lVar62 = 0x18;
																							uVar57 = 0x918;
																							do {
																								lVar63 = 0;
																								uVar64 = uVar57;
																								do {
																									if (*(uint *)(lVar26 + 0x18) <= uVar64) goto code_r0x029ffe2c;
																									if (lVar34 == 0) goto code_r0x029ff748;
																									if (*(uint *)(lVar34 + 0x18) <= uVar64) goto code_r0x029ffe2c;
																									pfVar1 = (float *)(lVar61 + lVar63);
																									pfVar2 = (float *)(lVar58 + lVar63);
																									fVar104 = pfVar2[-2] + pfVar2[-1] + *pfVar2;
																									fVar100 = ABS((pfVar1[-2] + pfVar1[-1] + *pfVar1) - fVar104);
																									if (fVar104 <= 0.03) {
																										fVar104 = 0.03;
																									}
																									lVar63 = lVar63 + 0x10;
																									iVar14 = iVar14 + (uint)(0.08 < fVar100 || 0.12 < fVar100 / fVar104);
																									uVar64 = uVar64 + 1;
																								} while (lVar63 != 0x300);
																								lVar62 = lVar62 + 1;
																								uVar57 = uVar57 + 0x60;
																								lVar58 = lVar58 + 0x600;
																								lVar61 = lVar61 + 0x600;
																							} while (lVar62 != 0x48);
																							uVar42 = extraout_x1_02;
																							if ((Wardraft_Effects_ImpactManager_TypeInfo._2). cctor_finished == 0) {
																								func_0x02600b6c();
																								uVar42 = extraout_x1_03;
																							}
																							auVar114._8_8_ = uVar42;
																							auVar114._0_8_ = Wardraft_Dev_ImpactMarksSelfTest_TypeInfo;
																							pWVar53 = Wardraft_Effects_ImpactManager_TypeInfo. static_fields;
																							UVar113 = this._origin_5__16;
																							fVar100 = (float)(pWVar53.TintMetal).rgba;
																							fVar98 = *(float *)&(pWVar53.TintMetal).r;
																							fVar104 = *(float *)&pWVar53._Instance_k__BackingField;
																							UVar112 = this._dir_5__17;
																							if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2). cctor_finished == 0) {
																								auVar114 = func_0x02600b6c();
																							}
																							UVar113 = Wardraft_Dev_ImpactMarksSelfTest.HitPointOnCollider(auVar114._0_8_,UVar113,UVar112, auVar114._8_8_);
																							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c();
																							}
																							pSVar75 = __this_10.report;
																							pSVar24 =  func_0x02600adc(object___TypeInfo,9);
																							if (pSVar24 != null) {
																								pSVar27 = *ppSVar49;
																								if ((pSVar27 != null) && (lVar26 = func_0x02600b70(pSVar27,(((pSVar24.obj). klass)._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																								if ((int)pSVar24.Length == 0) goto code_r0x029ffe2c;
																								pSVar24[0] = pSVar27;
																								func_0x026009b8(pSVar24.m_Items,pSVar27);
																								ppWVar65 = &this.__8__2;
																								if (*ppWVar65 == null) goto code_r0x029ff748;
																								pSVar27 = (*ppWVar65).name;
																								if ((pSVar27 != null) && (lVar26 = func_0x02600b70(pSVar27,(((pSVar24.obj). klass)._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																								if (1 < (uint)pSVar24.Length) {
																									pSVar24[1] = pSVar27;
																									func_0x026009b8(pSVar24.m_Items + 1,pSVar27);
																									SStack_260._list =  CONCAT44(SStack_260._list._4_4_,iVar15);
																									pIVar25 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_260);
																									if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1) .element_class), lVar26 == 0)) goto code_r0x029ff488;
																									if (2 < (uint)pSVar24.Length) {
																										pSVar24[2] = pIVar25;
																										func_0x026009b8(pSVar24.m_Items + 2,pIVar25);
																										pSVar27 = "    {0} ({1}, {2}, {3} bullet): mark cell {4}, {5:F1} cm, {6} px changed by it (visible), visible point {7:F0} mm in front of the collider, burst particles {8}";
																										ppSVar3 = &"own";
																										if (this._remote_5__14 != false) {
																											ppSVar3 = &"remote copy";
																										}
																										pSVar33 = *ppSVar3;
																										if ((pSVar33 != null) && (lVar26 = func_0x02600b70(pSVar33,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (3 < (uint)pSVar24.Length) {
																											pSVar24[3] = pSVar33;
																											func_0x026009b8(pSVar24.m_Items + 3,pSVar33);
																											SStack_260._list =  CONCAT44(SStack_260._list._4_4_, afStack_d0[1]);
																											pIVar25 =  func_0x02600b74(int_TypeInfo, &SStack_260);
																											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (4 < (uint)pSVar24.Length) {
																											pSVar24[4] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 4,pIVar25);
																											uStack_1f8 = CONCAT44(uStack_1f8._4_4_, afStack_d0[0] * 100.0);
																											pIVar25 =  func_0x02600b74(float_TypeInfo, &uStack_1f8);
																											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (5 < (uint)pSVar24.Length) {
																											pSVar24[5] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 5,pIVar25);
																											uStack_208 = CONCAT44(uStack_208._4_4_,iVar14);
																											pIVar25 =  func_0x02600b74(int_TypeInfo, &uStack_208);
																											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (6 < (uint)pSVar24.Length) {
																											fVar100 = fVar100 - UVar113.x;
																											fVar98 = fVar98 - UVar113.y;
																											fVar104 = fVar104 - UVar113.z;
																											pSVar24[6] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 6,pIVar25);
																											uStack_218 = CONCAT44(uStack_218._4_4_, SQRT(fVar104 * fVar104 + fVar100 * fVar100 + fVar98 * fVar98) * 1000.0);
																											pIVar25 =  func_0x02600b74(float_TypeInfo, &uStack_218);
																											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (7 < (uint)pSVar24.Length) {
																											pSVar24[7] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 7,pIVar25);
																											uStack_228 = CONCAT44(uStack_228._4_4_, this._live_5__21);
																											pIVar25 =  func_0x02600b74(int_TypeInfo, &uStack_228);
																											if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (8 < (uint)pSVar24.Length) {
																											pSVar24[8] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 8,pIVar25);
																											pSVar27 = System_String.Format(pSVar27,pSVar24);
																											if (pSVar75 != null) {
																												System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
																												pSVar75 = __this_10.report;
																												pSVar24 =  func_0x02600adc(object___TypeInfo,7);
																												if ((*ppUVar66 != null) && (pUVar17 = UnityEngine_Component.get_transform(*ppUVar66), pUVar17 != null)) {
																											pUVar17 = UnityEngine_Transform.get_parent(pUVar17);
																											pSVar27 = "      target {0}/{1} at {2:F2}, mark {3:F3}, shot from {4:F2} dir {5:F2}, eye {6:F2}";
																											if (pUVar17 == null) {
																												if (pSVar24 == null) goto code_r0x029ff748;
																												pSVar33 = 0x0;
																											}
																											else {
																												pSVar33 = UnityEngine_Object.get_name( pUVar17);
																												if (pSVar24 == null) goto code_r0x029ff748;
																												if ((pSVar33 != null) && (lVar26 = func_0x02600b70(pSVar33,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										}
																										if ((int)pSVar24.Length == 0) goto code_r0x029ffe2c;
																										pSVar24[0] = pSVar33;
																										func_0x026009b8(pSVar24.m_Items,pSVar33);
																										if (*ppUVar66 != null) {
																											pSVar33 = UnityEngine_Object.get_name( *ppUVar66);
																											if ((pSVar33 != null) && (lVar26 = func_0x02600b70(pSVar33,(((pSVar24 .obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if ((uint)pSVar24.Length < 2) goto code_r0x029ffe2c;
																										pSVar24[1] = pSVar33;
																										func_0x026009b8(pSVar24.m_Items + 1,pSVar33);
																										if (*ppUVar66 == null) goto code_r0x029ff748;
																										UnityEngine_Collider.get_bounds(&SStack_260, *ppUVar66);
																										uStack_e8._0_4_ = (float)SStack_260._index;
																										uStack_e8._4_4_ = (float)SStack_260._version;
																										uStack_f0 = SStack_260._list;
																										pUStack_e0 =  SStack_260._current;
																										pIVar25 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_260);
																										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (2 < (uint)pSVar24.Length) {
																											pSVar24[2] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 2,pIVar25);
																											uStack_1f8 = CONCAT44(UStack_b8.y,UStack_b8.x);
																											fStack_1f0 = UStack_b8.z;
																											pIVar25 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_1f8);
																										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (3 < (uint)pSVar24.Length) {
																											pSVar24[3] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 3,pIVar25);
																											pUVar50 = &this._origin_5__16;
																											uStack_208._0_4_ = pUVar50.x;
																											uStack_208._4_4_ = pUVar50.y;
																											fStack_200 = (this._origin_5__16).z;
																											pIVar25 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_208);
																										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (4 < (uint)pSVar24.Length) {
																											pSVar24[4] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 4,pIVar25);
																											fStack_210 = (this._dir_5__17).z;
																											uStack_218._0_4_ = pUVar47.x;
																											uStack_218._4_4_ = pUVar47.y;
																											pIVar25 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_218);
																										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (5 < (uint)pSVar24.Length) {
																											pSVar24[5] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 5,pIVar25);
																											uStack_228 = CONCAT44(fVar102,position_00.x);
																											fStack_220 = fVar86;
																											pIVar25 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_228);
																										if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24. obj).klass) ._1). element_class), lVar26 == 0)) goto code_r0x029ff488;
																										if (6 < (uint)pSVar24.Length) {
																											pSVar24[6] = pIVar25;
																											func_0x026009b8(pSVar24.m_Items + 6,pIVar25);
																											pSVar27 = System_String.Format(pSVar27,pSVar24);
																											if (pSVar75 != null) {
																												System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
																												if (5 < iVar14) {
		code_r0x029fe8d0:
																													pSVar27 = *ppSVar49;
																													SStack_260._list = CONCAT44(SStack_260._list._4_4_,iVar14);
																													pIVar25 =  func_0x02600b74(int_TypeInfo, &SStack_260);
																													pSVar27 = System_String.Format("{0}: the mark is not visible from the shooter's side ({1} px changed)", pSVar27,pIVar25, 0x0);
																													__this_10.checks = __this_10.checks + 1;
																													if (iVar14 < 6) {
																														Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27, pIVar25);
																													}
																													iVar14 = this._live_5__21;
																													pSVar27 = this._label_5__13;
																													uStack_1f8 = CONCAT44(uStack_1f8._4_4_, iVar15);
																													pIVar25 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&uStack_1f8);
																										pSVar27 = System_String.Format("{0}: impact particles still spawned ({1})", pSVar27, pIVar25);
																										__this_10.checks = __this_10.checks + 1;
																										if (iVar14 != 0) {
																											Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27, pIVar25);
																										}
																										*ppUVar66 = 0x0;
																										func_0x026009b8(ppUVar66,0);
																										*ppWVar65 = 0x0;
																										pUVar50.x = 0.0;
																										pUVar50.y = 0.0;
																										*(undefined8 *)&(this._origin_5__16).z = 0;
																										(this._dir_5__17).y = 0.0;
																										(this._dir_5__17).z = 0.0;
																										func_0x026009b8(ppWVar65,0);
																										*ppSVar49 = 0x0;
																										func_0x026009b8(ppSVar49,0);
																										goto code_r0x029fff64;
																										}
																										if (pWVar82.cam != null) {
																											fVar104 = UnityEngine_Camera.get_fieldOfView(pWVar82.cam);
																											if (pWVar82.cam != null)
																											{
																												UnityEngine_Camera.set_fieldOfView(pWVar82.cam,40.0);

																										System_Collections_Generic_List<object>.GetEnumerator(&SStack_260,__this_02, 

																										Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
																										SStack_110._index = SStack_260._index;
																										SStack_110._version = SStack_260._version;
																										SStack_110._list = SStack_260._list;
																										SStack_110._current = SStack_260._current;
																										while (bVar12 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar25 = SStack_110._current, bVar12) {
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											bVar12 = UnityEngine_Object.op_Inequality( pIVar25,null);
																										if (bVar12) {
																											UnityEngine_Renderer.set_enabled(pIVar25, false);
																										}
																										}
																										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
																										if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Dev_ImpactMarksSelfTest.<Test>g__Grab_21_2(pWVar82);
																										pUVar77 = (this.__8__1).tex;
																										pSVar27 = "_wide.png";
																										pSVar33 = System_String.Concat("marks_", this._label_5__13, "_wide.png");
																										Wardraft_Dev_ImpactMarksSelfTest.SavePng(pUVar77,pSVar33,pSVar27);
																										System_Collections_Generic_List<object>.GetEnumerator(&SStack_260,__this_02, 

																										Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
																										SStack_110._index = SStack_260._index;
																										SStack_110._version = SStack_260._version;
																										SStack_110._list = SStack_260._list;
																										SStack_110._current = SStack_260._current;
																										while (bVar12 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar25 = SStack_110._current, bVar12) {
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											bVar12 = UnityEngine_Object.op_Inequality( pIVar25,null);
																										if (bVar12) {
																											UnityEngine_Renderer.set_enabled(pIVar25, true);
																										}
																										}
																										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
																										if (pWVar82.cam != null) {
																											UnityEngine_Camera.set_fieldOfView(pWVar82.cam,fVar104);
																											UVar113 = this._dir_5__17;
																											if ((UnityEngine_Physics_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											origin.y = fVar102;
																											origin.x = position_00.x;
																											origin.z = fVar86;
																											source = UnityEngine_Physics.RaycastAll(origin,UVar113,1.5,-1,2);
																											pSVar75 = __this_10.report;
																											if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2) .cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
																										}
																										pSVar33 = ", ";
																										pSVar27 = "      on the camera line (all layers): ";
																										__this_08 = Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9__21_4;
																										if (__this_08 == null) {
																											if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2) .cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
																										}
																										pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9;
																										__this_08 =  func_0x02600c80(System_Func<RaycastHit,_float>_TypeInfo);
																										System_Func<RaycastHit,_float>.ctor(__this_08,pWVar83, (longlong)

																										Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_4__,null);
																										ppSVar35 = & Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9__21_4;
																										*ppSVar35 = __this_08;
																										func_0x026009b8(ppSVar35,__this_08);
																										}
																										pSVar36 = System_Linq_Enumerable.OrderBy<RaycastHit,_float>(source,__this_08,

																										Method_System_Linq_Enumerable_OrderBy<RaycastHit,_float>__);
																										if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo ._2).cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
																										}
																										pSVar78 = Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9__21_5;
																										if (pSVar78 == null) {
																											if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2) .cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
																										}
																										pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9;
																										pSVar78 =  func_0x02600c80(System_Func<RaycastHit,_string>_TypeInfo);
																										FUN_04639ef0(pSVar78,pWVar83,

																										Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_5__,0);
																										ppSVar37 = & Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo. static_fields.__9__21_5;
																										*ppSVar37 = pSVar78;
																										func_0x026009b8(ppSVar37,pSVar78);
																										}
																										values = FUN_03178ca4(pSVar36,pSVar78,

																										Method_System_Linq_Enumerable_Select<RaycastHit,_string>__);
																										pSVar33 = System_String.Join(pSVar33,values);
																										pSVar27 = System_String.Concat(pSVar27,pSVar33);
																										if (pSVar75 != null)
																										{
																											System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
																											goto code_r0x029fe8d0;
																										}
																										}
																										}
																										}
																										}
																										goto code_r0x029ff748;
																										}
																										}
																										}
																										}
																										}
																										goto code_r0x029ffe2c;
																										}
																										}
																										}
																										goto code_r0x029ff748;
																										}
																										}
																										}
																										}
																										}
																										}
																									}
																								}
																								goto code_r0x029ffe2c;
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
												goto code_r0x029ff748;
											}
										}
									}
								}
								goto code_r0x029ffe2c;
							}
							goto code_r0x029ff488;
						}
					}
				}
				goto code_r0x029ff748;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 7;
			goto code_r0x02a0004c;
		case 8:
			this.__1__state = -1;
			goto code_r0x029ffdd0;
		case 9:
			this.__1__state = -1;
			if (this._marks_5__4 != null) {
				bVar12 = Wardraft_Effects_BulletHoleRenderer.TryGet(this._marks_5__4,this.__7__wrap11,&UStack_120,&UStack_140, (int *)&uStack_d4,&fStack_144);
				this._remote_5__14 = bVar12;
				if ((this._box_5__23 != null) && (pUVar17 = UnityEngine_GameObject.get_transform(this._box_5__23), pUVar17 != null)) {
					position.z = UStack_120.z;
					position.x = UStack_120.x;
					position.y = UStack_120.y;
					UVar113 = UnityEngine_Transform.InverseTransformPoint(pUVar17,position);
					pUVar16 = this._box_5__23;
					(this._dir_5__17).x = UVar113.x;
					(this._dir_5__17).y = UVar113.y;
					(this._dir_5__17).z = UVar113.z;
					if ((pUVar16 != null) && (pUVar17 = UnityEngine_GameObject.get_transform(pUVar16), pUVar17 != null)) {
						UVar113 = UnityEngine_Transform.get_position(pUVar17);
						value.x = UVar113.x + 1.0;
						value.y = UVar113.y + 0.3;
						value.z = UVar113.z + -0.5;
						UnityEngine_Transform.set_position(pUVar17,value);
						if (this._box_5__23 != null) {
							pUVar17 = UnityEngine_GameObject.get_transform(this._box_5__23);
							UVar111 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT812(0x3e32b8c23f32b8c2) << 0x20));
							if (pUVar17 != null) {
								UnityEngine_Transform.set_rotation(pUVar17,UVar111);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar15 = 10;
								goto code_r0x02a0004c;
							}
						}
					}
				}
			}
			goto code_r0x029ff748;
		case 10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 0xb;
			goto code_r0x02a0004c;
		case 0xb:
			this.__1__state = -1;
			if (this._marks_5__4 != null) {
				Wardraft_Effects_BulletHoleRenderer.TryGet(this._marks_5__4,this.__7__wrap11,&UStack_130,&UStack_140,(int *)&uStack_d4, &fStack_144);
				fVar104 = UStack_130.z;
				if (this._box_5__23 != null) {
					fVar100 = UStack_130.x;
					fVar98 = UStack_130.y;
					pUVar17 = UnityEngine_GameObject.get_transform(this._box_5__23);
					if (pUVar17 != null) {
						UVar113 = UnityEngine_Transform.TransformPoint(pUVar17,(this._dir_5__17).x,(this._dir_5__17).y, (this._dir_5__17).z);
						fVar100 = fVar100 - UVar113.x;
						fVar98 = fVar98 - UVar113.y;
						fVar104 = fVar104 - UVar113.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this._until_5__20 = SQRT(fVar104 * fVar104 + fVar100 * fVar100 + fVar98 * fVar98);
						if (this._box_5__23 != null) {
							UnityEngine_GameObject.SetActive(this._box_5__23,false);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar15 = 0xc;
							goto code_r0x02a0004c;
						}
					}
				}
			}
			goto code_r0x029ff748;
		case 0xc:
			this.__1__state = -1;
			if ((this._marks_5__4 == null) || (bVar12 = Wardraft_Effects_BulletHoleRenderer.TryGet(this._marks_5__4,this.__7__wrap11,&UStack_140, auStack_150,(int *)&uStack_d4,&fStack_144), __this_10 == null)) goto code_r0x029ff748;
			pSVar75 = __this_10.report;
			SStack_260._list =  CONCAT44(SStack_260._list._4_4_,this._until_5__20 * 1000.0);
			pIVar25 = func_0x02600b74(float_TypeInfo,&SStack_260);
			uStack_1f8 = CONCAT71(uStack_1f8._1_7_,~bVar12) & 0xffffffffffffff01;
			pIVar28 = func_0x02600b74(bool_TypeInfo,&uStack_1f8);
			pMVar46 = 0x0;
			pSVar27 = System_String.Format("    moving target: mark followed within {0:F2} mm; switched off -> mark gone {1}",pIVar25,pIVar28);
			if (pSVar75 == null) goto code_r0x029ff748;
			System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
			fVar104 = this._until_5__20;
			bVar13 = this._remote_5__14;
			SStack_260._list = CONCAT44(SStack_260._list._4_4_,fVar104 * 1000.0);
			pIVar25 = func_0x02600b74(float_TypeInfo,&SStack_260);
			pMVar45 = 0x0;
			pSVar27 = System_String.Format("moving object: the mark did not follow ({0:F1} mm)",pIVar25);
			iVar15 = __this_10.checks + 1;
			__this_10.checks = iVar15;
			if ((bVar13 == false) || (0.002 <= fVar104)) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pMVar45);
				iVar15 = __this_10.checks;
			}
			pSVar27 = "switched-off object: its mark stays";
			__this_10.checks = iVar15 + 1;
			if (bVar12) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pMVar45);
			}
			pUVar72 = this._box_5__23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar72);
			this._box_5__23 = 0x0;
			func_0x026009b8(&this._box_5__23,0);
			pUVar47 = &this._dir_5__17;
			pUVar47.x = 0.0;
			pUVar47.y = 0.0;
			(this._dir_5__17).z = 0.0;
			__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if (__this_00 == null) goto code_r0x029ff748;
			iVar15 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,"Glock");
			pUVar16 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar15);
			pUVar72 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar72,"__ItemTarget");
			if (pUVar72 == null) goto code_r0x029ff748;
			UnityEngine_GameObject.SetActive(pUVar72,false);
			pUVar17 = UnityEngine_GameObject.get_transform(pUVar72);
			pUVar16 =  UnityEngine_Object.Instantiate<object>(pUVar16,pUVar17, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (pUVar16 == null) goto code_r0x029ff748;
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar16,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
			uStack_d4 = 0;
			if (pSVar24 == null) goto code_r0x029ff748;
			uVar56 = (uint)pSVar24.Length;
			if (0 < (int)uVar56) {
				do {
					if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
					pUVar80 = pSVar24[(int)uStack_d4];
					if ((pUVar80 == null) || (pSVar18 = System_Object.GetType(pUVar80), pSVar18 == null)) goto code_r0x029ff748;
					lVar26 = (*(pSVar18.klass.vtable)._24_unknown.methodPtr) (pSVar18,(pSVar18.klass.vtable)._24_unknown.method);
					if (lVar26 != 0) {
						pSVar18 = System_Object.GetType(pUVar80);
						if ((pSVar18 == null) || (pSVar27 =  (*(pSVar18.klass.vtable)._24_unknown.methodPtr) (pSVar18,(pSVar18.klass.vtable)._24_unknown.method), pSVar27 == null)) goto code_r0x029ff748;
						bVar12 = System_String.StartsWith(pSVar27,"Wardraft.Network");
						if (bVar12) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar80);
						}
					}
					uStack_d4 = uStack_d4 + 1;
					uVar56 = (uint)pSVar24.Length;
				} while ((int)uStack_d4 < (int)uVar56);
			}
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar16,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
			uStack_d4 = 0;
			if (pSVar24 == null) goto code_r0x029ff748;
			uVar56 = (uint)pSVar24.Length;
			if (0 < (int)uVar56) {
				do {
					if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
					__this_09 = pSVar24[(int)uStack_d4];
					if (__this_09 == null) goto code_r0x029ff748;
					UnityEngine_Rigidbody.set_isKinematic(__this_09,true);
					UnityEngine_Rigidbody.set_useGravity(__this_09,false);
					uStack_d4 = uStack_d4 + 1;
					uVar56 = (uint)pSVar24.Length;
				} while ((int)uStack_d4 < (int)uVar56);
			}
			UnityEngine_GameObject.SetActive(pUVar72,true);
			pUVar17 = UnityEngine_GameObject.get_transform(pUVar16);
			if ((this._colliders_5__7 == null) || (pUVar19 =  System_Collections_Generic_List<object>.get_Item(this._colliders_5__7,0,  Method_System_Collections_Generic_List<Collider>_get_Item__), pUVar19 == null)) goto code_r0x029ff748;
			UnityEngine_Collider.get_bounds(&SStack_260,pUVar19);
			pSVar10 = SStack_260._list;
			uStack_e8._0_4_ = (float)SStack_260._index;
			uStack_e8._4_4_ = (float)SStack_260._version;
			uVar42 = uStack_e8;
			uStack_f0 = SStack_260._list;
			pUStack_e0 = SStack_260._current;
			uStack_e8._0_4_ = SStack_260._index;
			fVar104 = (float)uStack_e8;
			uStack_e8 = uVar42;
			if (pUVar17 == null) goto code_r0x029ff748;
			pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar90 = (pUVar48.upVector).x;
			uVar93 = (pUVar48.upVector).y;
			UVar113.z = fVar104 + (pUVar48.upVector).z * 70.0;
			UVar113.x = SUB84(pSVar10,0) + (float)uVar90 * 70.0;
			UVar113.y = (float)((ulong)pSVar10 >> 0x20) + (float)uVar93 * 70.0;
			UnityEngine_Transform.set_position(pUVar17,UVar113);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar16, Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
			if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
			}
			pSVar81 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_6;
			if (pSVar81 == null) {
				if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
				}
				pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9;
				pSVar81 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				pMVar46 = 0x0;
				System_Func<object,_bool>.ctor(pSVar81,pWVar83, (longlong)Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_6__, 0x0);
				ppSVar20 = &Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_6;
				*ppSVar20 = pSVar81;
				func_0x026009b8(ppSVar20,pSVar81);
			}
			pUVar80 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar24, pSVar81,  Method_System_Linq_Enumerable_FirstOrDefault<Collider>__);
			if (this._marks_5__4 == null) goto code_r0x029ff748;
			iVar15 = this._marks_5__4._Added_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar80,null);
			if (!bVar12) goto code_r0x029fc8a0;
			if (pUVar80 == null) goto code_r0x029ff748;
			UnityEngine_Collider.get_bounds(&SStack_260,pUVar80);
			uStack_e8._0_4_ = (float)SStack_260._index;
			uStack_e8._4_4_ = (float)SStack_260._version;
			uVar42 = uStack_e8;
			uStack_f0 = SStack_260._list;
			pSVar10 = uStack_f0;
			pUStack_e0 = SStack_260._current;
			uStack_f0._0_4_ = SUB84(SStack_260._list,0);
			fVar104 = (float)uStack_f0;
			uStack_f0._4_4_ = (float)((ulong)SStack_260._list >> 0x20);
			fVar100 = uStack_f0._4_4_;
			uStack_e8._0_4_ = SStack_260._index;
			fVar98 = (float)uStack_e8;
			uStack_f0 = pSVar10;
			uStack_e8 = uVar42;
			if (this._data_5__5 == null) goto code_r0x029ff748;
			pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar103 = (pUVar48.forwardVector).x;
			fVar97 = (pUVar48.forwardVector).y;
			fVar102 = (pUVar48.forwardVector).z;
			UVar113 = pUVar48.forwardVector;
			iVar14 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(this._data_5__5.bulletHitMask).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			pMVar46 = 0x0;
			UVar112.y = fVar100 - (fVar97 + fVar97);
			UVar112.x = fVar104 - (fVar103 + fVar103);
			UVar112.z = fVar98 - (fVar102 + fVar102);
			bVar12 = UnityEngine_Physics.Raycast(UVar112,UVar113,&pSStack_180,4.0,iVar14,1);
			if (bVar12) {
				pUVar19 = UnityEngine_RaycastHit.get_collider(&pSStack_180);
				if (pUVar19 == null) goto code_r0x029ff748;
				pUVar80 =  UnityEngine_Component.GetComponentInParent<object>(pUVar19,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar45 = 0x0;
				bVar12 = UnityEngine_Object.op_Inequality(pUVar80,null);
				if (!bVar12) goto code_r0x029fc8a0;
				SStack_260._index = (int)(float)uStack_178;
				SStack_260._version = (int)uStack_178._4_4_;
				SStack_260._list = pSStack_180;
				uStack_248 = uStack_168;
				SStack_260._current = pUStack_170;
				fStack_23c = (float)uStack_15c;
				iStack_238 = uStack_15c._4_4_;
				fStack_244 = fStack_164;
				fStack_240 = fStack_160;
				UVar113 = UnityEngine_Vector3.forwardVector;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				apSStack_290[1] = SStack_260._8_8_;
				apSStack_290[0] = SStack_260._list;
				uStack_278 = uStack_248;
				pUStack_280 = SStack_260._current;
				fStack_26c = fStack_23c;
				iStack_268 = iStack_238;
				fStack_274 = fStack_244;
				fStack_270 = fStack_240;
				Wardraft_Effects_ImpactManager.Spawn(apSStack_290,UVar113);
				pSVar27 = "an item (loose gun) got a bullet mark";
				if (this._marks_5__4 == null) goto code_r0x029ff748;
				if (this._marks_5__4._Added_k__BackingField == iVar15) {
					if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar27 = "an item (loose gun) got a bullet mark";
					pWVar41 = Wardraft_Effects_ImpactManager_TypeInfo;
					cVar5 = *(char *)&(Wardraft_Effects_ImpactManager.LastNormal).x;
					__this_10.checks = __this_10.checks + 1;
					if (cVar5 != '\0') goto code_r0x029ff40c;
				}
				else {
					__this_10.checks = __this_10.checks + 1;
		code_r0x029ff40c:
					Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pMVar45);
					pWVar41 = Wardraft_Effects_ImpactManager_TypeInfo;
				}
				pSVar75 = __this_10.report;
				if ((pWVar41._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar41 = Wardraft_Effects_ImpactManager_TypeInfo;
				}
				SStack_260._list =  CONCAT71(SStack_260._list._1_7_,*(undefined1 *)&(pWVar41.static_fields.LastNormal).x);
				pIVar25 = func_0x02600b74(bool_TypeInfo,&SStack_260);
				pSVar27 = System_String.Format("    item hit: mark placed {0}",pIVar25);
				if (pSVar75 == null) goto code_r0x029ff748;
				System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
			}
			else {
		code_r0x029fc8a0:
				if (__this_10.report == null) goto code_r0x029ff748;
				System_Text_StringBuilder.AppendLine(__this_10.report,"    item hit: could not line up a ray on the test gun (skipped)");
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar72);
			UStack_190.z = 0.0;
			UStack_190.x = 0.0;
			UStack_190.y = 0.0;
			UStack_1a0.x = 0.0;
			UStack_1a0.y = 0.0;
			UStack_1a0.z = 0.0;
			pSVar67 = this._colliders_5__7;
			if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar81 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_7;
			if (pSVar81 == null) {
				if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9;
				pSVar81 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				pMVar46 = 0x0;
				System_Func<object,_bool>.ctor(pSVar81,pWVar83, (longlong)Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_7__, 0x0);
				ppSVar20 = &Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_7;
				*ppSVar20 = pSVar81;
				func_0x026009b8(ppSVar20,pSVar81);
			}
			pSVar21 = System_Linq_Enumerable.Where<object>(pSVar67, pSVar81, Method_System_Linq_Enumerable_Where<Collider>__);
			pSVar21 = System_Linq_Enumerable.Take<object>(pSVar21,0x14, Method_System_Linq_Enumerable_Take<Collider>__);
			if (pSVar21 == null) goto code_r0x029ff748;
			lVar26 = *(long *)pSVar21;
			uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
			if (uVar57 != 0) {
				piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_Collider__c **)(piVar60 + -2) == System_Collections_Generic_IEnumerable<Collider>_TypeInfo) {
						puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
						goto code_r0x029fd52c;
					}
					uVar57 = uVar57 - 1;
					piVar60 = piVar60 + 4;
				} while (uVar57 != 0);
			}
			puVar22 = (undefined8 *) func_0x025e35b8(pSVar21,System_Collections_Generic_IEnumerable<Collider>_TypeInfo,0);
		code_r0x029fd52c:
			plVar31 = (long *)(*(code *)*puVar22)(pSVar21,puVar22[1]);
			do {
				lVar26 = *plVar31;
				uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
				if (uVar57 != 0) {
					piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar60 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
							goto code_r0x029fd5a4;
						}
						uVar57 = uVar57 - 1;
						piVar60 = piVar60 + 4;
					} while (uVar57 != 0);
				}
				puVar22 = (undefined8 *)func_0x025e35b8(plVar31,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x029fd5a4:
				uVar57 = (*(code *)*puVar22)(plVar31,puVar22[1]);
				if ((uVar57 & 1) == 0) break;
				lVar26 = *plVar31;
				uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
				if (uVar57 != 0) {
					piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_Collider__c **)(piVar60 + -2) == System_Collections_Generic_IEnumerator<Collider>_TypeInfo) {
							puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
							goto code_r0x029fd600;
						}
						uVar57 = uVar57 - 1;
						piVar60 = piVar60 + 4;
					} while (uVar57 != 0);
				}
				puVar22 = (undefined8 *) func_0x025e35b8(plVar31,System_Collections_Generic_IEnumerator<Collider>_TypeInfo,0);
		code_r0x029fd600:
				pUVar19 = (*(code *)*puVar22)(plVar31,puVar22[1]);
				if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = Wardraft_Dev_ImpactMarksSelfTest.FindShot(pUVar19,&UStack_190,&UStack_1a0,pMVar46);
			} while (!bVar12);
			if (plVar31 != (long *)0x0) {
				lVar26 = *plVar31;
				uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
				if (uVar57 != 0) {
					piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar60 + -2) == System_IDisposable_TypeInfo) {
							puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
							goto code_r0x029fe9e4;
						}
						uVar57 = uVar57 - 1;
						piVar60 = piVar60 + 4;
					} while (uVar57 != 0);
				}
				puVar22 = (undefined8 *)func_0x025e35b8(plVar31,System_IDisposable_TypeInfo,0);
		code_r0x029fe9e4:
				(*(code *)*puVar22)(plVar31,puVar22[1]);
			}
			pWVar54 = this._marks_5__4;
			if (pWVar54 == null) goto code_r0x029ff748;
			this._live_5__21 = pWVar54.maxHoles;
			this.__7__wrap11 = pWVar54.next;
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar23 = System_Diagnostics_Stopwatch.StartNew();
			fVar102 = UStack_190.z;
			fVar98 = UStack_1a0.z;
			uVar42 = UStack_1a0._0_8_;
			this._slot_5__19 = 0;
			pUVar47.x = 0.0;
			pUVar47.y = 0.0;
			(this._dir_5__17).z = 0.0;
			fVar103 = UStack_190.x;
			fVar97 = UStack_190.y;
			fVar104 = UStack_1a0.x;
			fVar100 = UStack_1a0.y;
			uVar56 = 0;
			do {
				pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar91 = (pUVar48.upVector).y;
				fVar86 = (pUVar48.upVector).z;
				fVar95 = (pUVar48.upVector).x;
				fVar96 = fVar100 * fVar86 - fVar98 * fVar91;
				fVar86 = fVar98 * fVar95 - fVar104 * fVar86;
				fVar91 = fVar104 * fVar91 - fVar100 * fVar95;
				auStack_150._4_4_ = fVar86;
				auStack_150._0_4_ = fVar96;
				stack0xfffffffffffffeb8 = CONCAT44(fStack_144,fVar91);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar95 = SQRT(fVar91 * fVar91 + fVar96 * fVar96 + fVar86 * fVar86);
				if (fVar95 <= 1e-05) {
					pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar96 = (pUVar48.zeroVector).x;
					fVar86 = (pUVar48.zeroVector).y;
					fVar91 = (pUVar48.zeroVector).z;
				}
				else {
					fVar96 = fVar96 / fVar95;
					fVar86 = fVar86 / fVar95;
					fVar91 = fVar91 / fVar95;
				}
				if (this._data_5__5 == null) goto code_r0x029ff748;
				pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar109 = (pUVar48.upVector).x;
				fVar110 = (pUVar48.upVector).y;
				fVar95 = (pUVar48.upVector).z;
				iVar15 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(this._data_5__5.bulletHitMask).m_Mask);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				uVar11 = UStack_1a0._0_8_;
				fVar87 = (float)(uVar56 / 0x14) * 0.05 + -0.25;
				fVar88 = (float)(uVar56 % 0x14) * 0.05 + -0.5;
				origin_00.x = fVar88 * fVar96 + fVar103 + fVar87 * fVar109;
				origin_00.y = fVar88 * fVar86 + fVar97 + fVar87 * fVar110;
				origin_00.z = fVar88 * fVar91 + fVar102 + fVar87 * fVar95;
				direction.z = fVar98;
				UStack_1a0.x = (float)uVar42;
				UStack_1a0.y = SUB84(uVar42,4);
				direction.x = UStack_1a0.x;
				direction.y = UStack_1a0.y;
				UStack_1a0._0_8_ = uVar11;
				bVar12 = UnityEngine_Physics.Raycast(origin_00,direction,&pSStack_1e0,30.0,iVar15,1);
				if (bVar12) {
					SStack_260._index = (int)(float)uStack_1d8;
					SStack_260._version = (int)uStack_1d8._4_4_;
					SStack_260._list = pSStack_1e0;
					uStack_248 = uStack_1c8;
					SStack_260._current = pUStack_1d0;
					fStack_23c = (float)uStack_1bc;
					iStack_238 = uStack_1bc._4_4_;
					fStack_244 = fStack_1c4;
					fStack_240 = fStack_1c0;
					if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar11 = UStack_1a0._0_8_;
					apSStack_2c0[1] = SStack_260._8_8_;
					apSStack_2c0[0] = SStack_260._list;
					uStack_2a8 = uStack_248;
					pUStack_2b0 = SStack_260._current;
					fStack_29c = fStack_23c;
					iStack_298 = iStack_238;
					fStack_2a4 = fStack_244;
					fStack_2a0 = fStack_240;
					bulletDirection.z = fVar98;
					UStack_1a0.x = (float)uVar42;
					UStack_1a0.y = SUB84(uVar42,4);
					bulletDirection.x = UStack_1a0.x;
					bulletDirection.y = UStack_1a0.y;
					UStack_1a0._0_8_ = uVar11;
					Wardraft_Effects_ImpactManager.Spawn(apSStack_2c0,bulletDirection);
					uVar69 = this._slot_5__19;
					if (uVar69 == this._live_5__21) {
						if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							uVar69 = this._slot_5__19;
						}
						UVar59 = Wardraft_Effects_ImpactManager.TintMetal;
						(this._dir_5__17).z = *(float *)&Wardraft_Effects_ImpactManager. _Instance_k__BackingField;
						*pUVar47 = UVar59;
					}
					this._slot_5__19 = uVar69 + 1;
					uStack_d4 = uVar69;
				}
				uVar56 = uVar56 + 1;
			} while (uVar56 != 200);
			if (pSVar23 == null) goto code_r0x029ff748;
			System_Diagnostics_Stopwatch.Stop(pSVar23);
			SStack_1e8 = System_Diagnostics_Stopwatch.get_Elapsed(pSVar23);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar89 = System_TimeSpan.get_TotalMilliseconds(&SStack_1e8);
			this.__2__current = 0x0;
			iVar15 = this._slot_5__19;
			if (iVar15 < 2) {
				iVar15 = 1;
			}
			this._until_5__20 = (float)dVar89 / (float)iVar15;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 0xd;
			goto code_r0x029fedbc;
		case 0xd:
			this.__1__state = -1;
			if (this._marks_5__4 == null) goto code_r0x029ff748;
			iVar15 = Wardraft_Effects_BulletHoleRenderer.get_Count(this._marks_5__4);
			if (this._marks_5__4 == null) goto code_r0x029ff748;
			Wardraft_Effects_BulletHoleRenderer.TryGet(this._marks_5__4,this.__7__wrap11,&UStack_1b0, auStack_150,(int *)&uStack_d4,&fStack_144);
			fVar98 = UStack_1b0.z;
			fVar100 = UStack_1b0.y;
			fVar104 = UStack_1b0.x;
			if (this._live_5__21 < this._slot_5__19) {
				fVar103 = (this._dir_5__17).x;
				uVar105 = (this._dir_5__17).y;
				uVar106 = (this._dir_5__17).z;
				fVar104 = fVar104 - fVar103;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = SQRT((fVar98 - (float)uVar106) * (fVar98 - (float)uVar106) + fVar104 * fVar104 + (fVar100 - (float)uVar105) * (fVar100 - (float)uVar105)) < 0.02;
			}
			else {
				bVar12 = false;
			}
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar23 = System_Diagnostics_Stopwatch.StartNew();
			iVar14 = 200;
			do {
				if (this._marks_5__4 == null) goto code_r0x029ff748;
				FUN_0546149c(this._marks_5__4,"LateUpdate",0);
				iVar14 = iVar14 + -1;
			} while (iVar14 != 0);
			if (pSVar23 == null) goto code_r0x029ff748;
			System_Diagnostics_Stopwatch.Stop(pSVar23);
			SStack_1e8 = System_Diagnostics_Stopwatch.get_Elapsed(pSVar23);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar89 = System_TimeSpan.get_TotalMilliseconds(&SStack_1e8);
			if (__this_10 == null) goto code_r0x029ff748;
			pSVar75 = __this_10.report;
			pSVar24 = func_0x02600adc(object___TypeInfo,7);
			SStack_260._list =  CONCAT44(SStack_260._list._4_4_,this._slot_5__19);
			pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_260);
			if (pSVar24 == null) goto code_r0x029ff748;
			if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
			if ((int)pSVar24.Length != 0) {
				pSVar24[0] = pIVar25;
				func_0x026009b8(pSVar24.m_Items,pIVar25);
				uStack_1f8 = CONCAT44(uStack_1f8._4_4_,iVar15);
				pIVar25 = func_0x02600b74(int_TypeInfo,&uStack_1f8);
				if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
				if (1 < (uint)pSVar24.Length) {
					pSVar24[1] = pIVar25;
					func_0x026009b8(pSVar24.m_Items + 1,pIVar25);
					uStack_208 = CONCAT44(uStack_208._4_4_,this._live_5__21);
					pIVar25 = func_0x02600b74(int_TypeInfo,&uStack_208);
					if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
					if (2 < (uint)pSVar24.Length) {
						pSVar24[2] = pIVar25;
						func_0x026009b8(pSVar24.m_Items + 2,pIVar25);
						uStack_218 = CONCAT44(uStack_218._4_4_,this._live_5__21 + 1);
						pIVar25 = func_0x02600b74(int_TypeInfo,&uStack_218);
						if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
						if (3 < (uint)pSVar24.Length) {
							pSVar24[3] = pIVar25;
							func_0x026009b8(pSVar24.m_Items + 3,pIVar25);
							auStack_2c4[0] = bVar12;
							pIVar25 = func_0x02600b74(bool_TypeInfo,auStack_2c4);
							if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
							if (4 < (uint)pSVar24.Length) {
								pSVar24[4] = pIVar25;
								func_0x026009b8(pSVar24.m_Items + 4,pIVar25);
								uStack_228 = CONCAT44(uStack_228._4_4_,this._until_5__20);
								pIVar25 = func_0x02600b74(float_TypeInfo,&uStack_228);
								if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
								if (5 < (uint)pSVar24.Length) {
									pSVar24[5] = pIVar25;
									fVar104 = (float)dVar89 / 200.0;
									func_0x026009b8(pSVar24.m_Items + 5,pIVar25);
									fStack_2c8 = fVar104;
									pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_2c8);
									if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar24.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x029ff488;
									if (6 < (uint)pSVar24.Length) {
										pSVar24[6] = pIVar25;
										func_0x026009b8(pSVar24.m_Items + 6,pIVar25);
										pSVar27 = System_String.Format("    cap: {0} impacts -> {1} marks shown (cap {2}), oldest slot reused by impact #{3}: {4}; one impact {5:F3} ms, marks update {6:F3} ms/frame (editor)",pSVar24);
										if (pSVar75 != null) {
											System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
											iVar4 = this._live_5__21;
											iStack_2cc = iVar15;
											pIVar25 = func_0x02600b74(int_TypeInfo,&iStack_2cc);
											iStack_2d0 = this._slot_5__19;
											pIVar28 = func_0x02600b74(int_TypeInfo,&iStack_2d0);
											iStack_2d4 = this._live_5__21;
											arg2 = func_0x02600b74(int_TypeInfo,&iStack_2d4);
											pSVar27 = System_String.Format("cap: {0} marks shown after {1} impacts (want {2})",pIVar25,pIVar28,arg2);
											iVar14 = __this_10.checks + 1;
											__this_10.checks = iVar14;
											if (iVar15 != iVar4) {
												Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pIVar28);
												iVar14 = __this_10.checks;
											}
											pSVar27 = "cap: the oldest mark was not the one reused";
											__this_10.checks = iVar14 + 1;
											if (!bVar12) {
												Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pIVar28);
											}
											fVar100 = this._until_5__20;
											SStack_260._list =  CONCAT44(SStack_260._list._4_4_,fVar100);
											pIVar25 = func_0x02600b74(float_TypeInfo,&SStack_260);
											uStack_1f8 = CONCAT44(uStack_1f8._4_4_,fVar104);
											pIVar28 = func_0x02600b74(float_TypeInfo,&uStack_1f8);
											pSVar27 = System_String.Format("cost: {0:F3} ms per impact, {1:F3} ms per frame for the marks (editor)",pIVar25,pIVar28);
											__this_10.checks = __this_10.checks + 1;
											if ((0.2 <= fVar104) || (0.5 <= fVar100)) {
												Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pIVar28);
											}
											if (this._im_5__3 != null) {
												pSVar24 = UnityEngine_Component.GetComponentsInChildren<object>(this._im_5__3,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
												uStack_d4 = 0;
												if (pSVar24 != null) {
													uVar56 = (uint)pSVar24.Length;
													if ((int)uVar56 < 1) {
														iVar15 = 0;
													}
													else {
														iVar15 = 0;
														do {
															if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
															if (pSVar24[(int)uStack_d4] == null) goto code_r0x029ff748;
															bVar12 = UnityEngine_Renderer.get_enabled( pSVar24[(int)uStack_d4]);
															iVar15 = iVar15 + (uint)bVar12;
															uStack_d4 = uStack_d4 + 1;
															uVar56 = (uint)pSVar24.Length;
														} while ((int)uStack_d4 < (int)uVar56);
													}
													pSVar75 = __this_10.report;
													SStack_260._list =  CONCAT44(SStack_260._list._4_4_,iVar15);
													pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_260);
													pSVar27 = System_String.Format("    renderers of the impact system: {0} (marks: 1 mesh = 1 draw call; bursts: 3 particle systems, a draw call each only while alive)",pIVar25);
													if (pSVar75 != null) {
														System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
														(this._dir_5__17).x = 0.0;
														(this._dir_5__17).y = 0.0;
														(this._dir_5__17).z = 0.0;
														pUVar72 = this._camGo_5__8;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														UnityEngine_Object.Destroy(pUVar72);
														pUVar29 = (this.__8__1).rt;
														if (pUVar29 != null) {
															UnityEngine_RenderTexture.Release(pUVar29);
															UnityEngine_Object.Destroy((this.__8__1).tex);
															if (this._marks_5__4 != null)
															{
																Wardraft_Effects_BulletHoleRenderer.Clear(this._marks_5__4);
																pSVar30 = Wardraft_Dev_ImpactMarksSelfTest.Finish(__this_10,method_04);
																this.__2__current = pSVar30;
																func_0x026009b8(&this.__2__current,pSVar30);
																this.__1__state = 0xe;
																return true;
															}
														}
													}
												}
											}
										}
										goto code_r0x029ff748;
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x029ffe2c;
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar59 = Wardraft_Effects_ImpactManager.TintWood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar12 = UnityEngine_Object.op_Equality(UVar59,null);
		if ((bVar12) && (fVar104 = UnityEngine_Time.get_realtimeSinceStartup(), fVar104 < this._wait_5__2)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar70 = &this._im_5__3;
		*ppWVar70 =  Wardraft_Effects_ImpactManager.TintWood;
		func_0x026009b8(ppWVar70);
		x = *ppWVar70;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(x,null);
		pWVar54 = 0x0;
		if (bVar12) {
			if (*ppWVar70 == null) goto code_r0x029ff748;
			pWVar54 = (*ppWVar70).bulletHoles;
		}
		ppWVar71 = &this._marks_5__4;
		*ppWVar71 = pWVar54;
		func_0x026009b8(ppWVar71);
		pWVar54 = *ppWVar71;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar46 = 0x0;
		bVar12 = UnityEngine_Object.op_Equality(pWVar54,null);
		if (bVar12) {
			if (__this_10 != null) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,"no ImpactManager / marks renderer",pMVar46);
				pSVar30 = Wardraft_Dev_ImpactMarksSelfTest.Finish(__this_10,method_01);
				this.__2__current = pSVar30;
				func_0x026009b8(&this.__2__current,pSVar30);
				iVar15 = 2;
		code_r0x02a0004c:
				this.__1__state = iVar15;
				return true;
			}
			goto code_r0x029ff748;
		}
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aUStack_a8[0].m_Handle = FUN_05473524("Map_Winter",0);
		bVar12 = UnityEngine_SceneManagement_Scene.get_isLoaded(aUStack_a8);
		if (!bVar12) {
			if (__this_10 != null) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,"Map_Winter not loaded (run in the winter group)",pMVar46);
				pSVar30 = Wardraft_Dev_ImpactMarksSelfTest.Finish(__this_10,method_03);
				this.__2__current = pSVar30;
				func_0x026009b8(&this.__2__current,pSVar30);
				iVar15 = 3;
				goto code_r0x02a0004c;
			}
			goto code_r0x029ff748;
		}
		method_00 = Wardraft_Dev_ImpactMarksSelfTest_TypeInfo;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar68 = Wardraft_Dev_ImpactMarksSelfTest.UnityEditorLoad(method_00);
		ppWVar74 = &this._data_5__5;
		*ppWVar74 = pWVar68;
		func_0x026009b8(ppWVar74,pWVar68);
		pWVar68 = *ppWVar74;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar46 = 0x0;
		bVar12 = UnityEngine_Object.op_Equality(pWVar68,null);
		if (bVar12) {
			if (__this_10 != null) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,"no GunData",pMVar46);
				pSVar30 = Wardraft_Dev_ImpactMarksSelfTest.Finish(__this_10,method_02);
				this.__2__current = pSVar30;
				func_0x026009b8(&this.__2__current,pSVar30);
				iVar15 = 4;
		code_r0x029fedbc:
				this.__1__state = iVar15;
				return true;
			}
			goto code_r0x029ff748;
		}
		if (*ppWVar74 == null) goto code_r0x029ff748;
		iVar15 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)((*ppWVar74).bulletHitMask).m_Mask);
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo);
		}
		Wardraft_Dev_ImpactMarksSelfTest.shotMask = iVar15;
		if (*ppWVar71 == null) goto code_r0x029ff748;
		pUVar85 =  UnityEngine_Component.GetComponent<object>(*ppWVar71, Method_UnityEngine_Component_GetComponent<Renderer>__);
		ppUVar79 = &this._marksR_5__6;
		*ppUVar79 = pUVar85;
		func_0x026009b8(ppUVar79,pUVar85);
		pUVar72 = *ppUVar79;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
		if (bVar12) {
			if (*ppUVar79 == null) goto code_r0x029ff748;
			pUVar72 =  UnityEngine_Renderer.get_sharedMaterial(*ppUVar79);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
			if (!bVar12) goto code_r0x029fef14;
			if (((*ppUVar79 == null) || (pUVar32 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar79), pUVar32 == null)) || (pUVar72 =  UnityEngine_Material.get_shader(pUVar32), pUVar72 == null)) goto code_r0x029ff748;
			pSVar27 = UnityEngine_Object.get_name(pUVar72);
			bVar12 = System_String.op_Equality(pSVar27,"Mobile/Particles/Alpha Blended");
			if (bVar12) {
				if (((*ppUVar79 == null) || (pUVar32 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar79), pUVar32 == null)) || (__this_03 = UnityEngine_Material.get_shader(pUVar32), __this_03 == null)) goto code_r0x029ff748;
				bVar12 = UnityEngine_Shader.get_isSupported(__this_03);
			}
			else {
				bVar12 = false;
			}
		}
		else {
		code_r0x029fef14:
			bVar12 = false;
		}
		pUVar72 = *ppUVar79;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar13 = UnityEngine_Object.op_Inequality(pUVar72,null);
		pSVar27 = "marks material ";
		pSVar33 = "none";
		if (bVar13) {
			if (*ppUVar79 == null) goto code_r0x029ff748;
			pUVar72 =  UnityEngine_Renderer.get_sharedMaterial(*ppUVar79);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar13 = UnityEngine_Object.op_Inequality(pUVar72,null);
			pSVar33 = "none";
			if (bVar13) {
				if (((*ppUVar79 == null) || (pUVar32 = UnityEngine_Renderer.get_sharedMaterial(*ppUVar79), pUVar32 == null)) || (pUVar72 =  UnityEngine_Material.get_shader(pUVar32), pUVar72 == null)) goto code_r0x029ff748;
				pSVar33 = UnityEngine_Object.get_name(pUVar72);
			}
		}
		method_05 = " (want the original BulletHole.mat, Mobile/Particles/Alpha Blended)";
		pSVar27 = System_String.Concat(pSVar27,pSVar33," (want the original BulletHole.mat, Mobile/Particles/Alpha Blended)");
		if (__this_10 != null) {
			__this_10.checks = __this_10.checks + 1;
			if (bVar12 == false) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,method_05);
			}
			if (*ppWVar71 != null) {
				Wardraft_Effects_BulletHoleRenderer.Clear(*ppWVar71);
				pUVar38 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(aUStack_a8);
				if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
				}
				__this_06 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_0;
				if (__this_06 == null) {
					if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
					}
					pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9;
					__this_06 =  func_0x02600c80(System_Func<GameObject,_IEnumerable<Collider>>_TypeInfo);
					System_Func<object,_object>.ctor(__this_06,pWVar83, (longlong)Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_0__, 0x0);
					ppSVar39 = &Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_0;
					*ppSVar39 = __this_06;
					func_0x026009b8(ppSVar39,__this_06);
				}
				pSVar21 =  FUN_0317ac7c(pUVar38,__this_06, Method_System_Linq_Enumerable_SelectMany<GameObject,_Collider>__);
				if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
				}
				pSVar81 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_1;
				if (pSVar81 == null) {
					if ((Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_<>c_TypeInfo);
					}
					pWVar83 = Wardraft_Dev_ImpactMarksSelfTest_<>c.__9;
					pSVar81 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar81,pWVar83, (longlong)Method_Wardraft_Dev_ImpactMarksSelfTest_<>c_<Test>b__21_1__, 0x0);
					ppSVar20 = &Wardraft_Dev_ImpactMarksSelfTest_<>c.__9__21_1;
					*ppSVar20 = pSVar81;
					func_0x026009b8(ppSVar20,pSVar81);
				}
				pSVar21 = System_Linq_Enumerable.Where<object>(pSVar21,pSVar81, Method_System_Linq_Enumerable_Where<Collider>__);
				pSVar67 =  System_Linq_Enumerable.ToList<object>(pSVar21, Method_System_Linq_Enumerable_ToList<Collider>__);
				this._colliders_5__7 = pSVar67;
				func_0x026009b8();
				pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar16,"__MarkCam");
				ppUVar73 = &this._camGo_5__8;
				*ppUVar73 = pUVar16;
				func_0x026009b8(ppUVar73,pUVar16);
				if (*ppUVar73 != null) {
					pUVar84 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar73,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
					pWVar82 = &this.__8__1;
					pWVar82.cam = pUVar84;
					func_0x026009b8(pWVar82,pUVar84);
					if (pWVar82.cam != null) {
						UnityEngine_Behaviour.set_enabled(pWVar82.cam,false);
						pUVar84 = UnityEngine_Camera.get_main();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar12 = UnityEngine_Object.op_Inequality(pUVar84,null);
						if (bVar12) {
							__this_07 = pWVar82.cam;
							pUVar84 = UnityEngine_Camera.get_main();
							if (__this_07 == null) goto code_r0x029ff748;
							UnityEngine_Camera.CopyFrom(__this_07,pUVar84);
							if (pWVar82.cam == null) goto code_r0x029ff748;
							UnityEngine_Camera.set_stereoTargetEye(pWVar82.cam,0);
						}
						if (pWVar82.cam != null) {
							UnityEngine_Camera.set_allowMSAA(pWVar82.cam,false);
							if (pWVar82.cam != null) {
								UnityEngine_Camera.set_allowHDR(pWVar82.cam,false);
								if (pWVar82.cam != null) {
									UnityEngine_Camera.set_nearClipPlane(pWVar82.cam,0.02);
									if (pWVar82.cam != null) {
										UnityEngine_Camera.set_farClipPlane(pWVar82.cam,60.0);
										pUVar29 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
										UnityEngine_RenderTexture.ctor(pUVar29,0x60,0x60,0x18);
										ppUVar40 = &(this.__8__1).rt;
										*ppUVar40 = pUVar29;
										func_0x026009b8(ppUVar40,pUVar29);
										pUVar77 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
										UnityEngine_Texture2D.ctor(pUVar77,0x60,0x60,3,false);
										ppUVar76 = &(this.__8__1).tex;
										*ppUVar76 = pUVar77;
										func_0x026009b8(ppUVar76,pUVar77);
										pUVar84 = (this.__8__1).cam;
										if (pUVar84 != null) {
											UnityEngine_Camera.set_targetTexture(pUVar84,(this.__8__1).rt);
											__this_04 =  func_0x02600c80(System_Collections_Generic_HashSet<SurfaceType>_TypeInfo);
											System_Collections_Generic_HashSet<Int32Enum>.ctor(__this_04,  Method_System_Collections_Generic_HashSet<SurfaceType>__ctor__);
											this._covered_5__9 = __this_04;
											func_0x026009b8(&this._covered_5__9,__this_04);
											this._idx_5__10 = 0;
											if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											this.__7__wrap10 = Wardraft_Dev_ImpactMarksSelfTest.Targets;
											func_0x026009b8(&this.__7__wrap10);
											iVar15 = 0;
											this.__7__wrap11 = 0;
											while( true ) {
												ppSVar43 = &this.__7__wrap10;
												if (*ppSVar43 == null) break;
												if ((int)(*ppSVar43).Length <= iVar15) {
													*ppSVar43 = 0x0;
													func_0x026009b8(ppSVar43,0);
													array =  func_0x02600adc(Wardraft_Effects_SurfaceType___TypeInfo,4);
													System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_5FA412DD50C31912F2F67671EE8F34782A25D3EDD67A3498C620B92BAD56F3B3);
													uStack_d4 = 0;
													if (array != null) {
														uVar56 = *(uint *)(array + 0x18);
														if ((int)uVar56 < 1) goto code_r0x029ffb4c;
														goto code_r0x029ffac8;
													}
													break;
												}
												pWVar44 =  func_0x02600c80(Wardraft_Dev_ImpactMarksSelfTest_<>c__DisplayClass21_1_TypeInfo);
												System_Object.ctor(pWVar44);
												ppWVar65 = &this.__8__2;
												*ppWVar65 = pWVar44;
												func_0x026009b8(ppWVar65,pWVar44);
												pSVar55 = this.__7__wrap10;
												if (pSVar55 == null) break;
												uVar56 = this.__7__wrap11;
												if ((uint)pSVar55.Length <= uVar56) goto code_r0x029ffe2c;
												if (*ppWVar65 == null) break;
												pSVar27 = pSVar55[(int)uVar56].Item2;
												(*ppWVar65).name = pSVar55[(int)uVar56].Item1;
												func_0x026009b8();
												ppSVar49 = &this._label_5__13;
												*ppSVar49 = pSVar27;
												func_0x026009b8(ppSVar49,pSVar27);
												pSVar67 = this._colliders_5__7;
												pWVar44 = this.__8__2;
												__this_05 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
												pMVar46 = 0x0;
												System_Func<object,_bool>.ctor(__this_05,pWVar44, (longlong) Method_Wardraft_Dev_ImpactMarksSelfTest_<>c__DisplayClass21_1_<Test>b__3__,null);
												pSVar21 = System_Linq_Enumerable.Where<object>( pSVar67,__this_05,  Method_System_Linq_Enumerable_Where<Collider>__);
												source_00 = System_Linq_Enumerable.ToList<object>(pSVar21,

																										Method_System_Linq_Enumerable_ToList<Collider>__);
												if (source_00 == null) break;
												if (*(int *)(source_00 + 0x18) == 0) {
													if (__this_10 == null) break;
													pSVar75 = __this_10.report;
													pSVar27 = System_String.Concat("    ",*ppSVar49,": none on the map");
													if (pSVar75 == null) break;
													System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
												}
												else {
													uStack_d4 = this._idx_5__10;
													this._idx_5__10 = uStack_d4 + 1;
													this._remote_5__14 = (bool)((byte)uStack_d4 & 1);
													ppUVar66 = &this._target_5__15;
													*ppUVar66 = 0x0;
													func_0x026009b8(ppUVar66,0);
													pUVar47 = &this._origin_5__16;
													pUVar47.x = 0.0;
													pUVar47.y = 0.0;
													*(undefined8 *)&(this._origin_5__16).z = 0;
													(this._dir_5__17).y = 0.0;
													(this._dir_5__17).z = 0.0;
													pSVar21 = System_Linq_Enumerable.Take<object>( source_00,0x28,  Method_System_Linq_Enumerable_Take<Collider>__);
													if (pSVar21 == null) break;
													lVar26 = *(long *)pSVar21;
													uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
													if (uVar57 != 0) {
														piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
														do {
															if (*(System_Collections_Generic_IEnumerable_Collider__c **) (piVar60 + -2) == System_Collections_Generic_IEnumerable<Collider>_TypeInfo) {
																puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
																goto code_r0x029ff934;
															}
															uVar57 = uVar57 - 1;
															piVar60 = piVar60 + 4;
														} while (uVar57 != 0);
													}
													puVar22 = (undefined8 *) func_0x025e35b8(pSVar21, System_Collections_Generic_IEnumerable<Collider>_TypeInfo,0);
		code_r0x029ff934:
													plVar31 = (long *)(*(code *)*puVar22)(pSVar21,puVar22[1]);
													do {
														lVar26 = *plVar31;
														uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
														if (uVar57 != 0) {
															piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
															do {
																if (*(System_Collections_IEnumerator_c **)(piVar60 + -2) == System_Collections_IEnumerator_TypeInfo) {
																	puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
																	goto code_r0x029ff9b0;
																}
																uVar57 = uVar57 - 1;
																piVar60 = piVar60 + 4;
															} while (uVar57 != 0);
														}
														puVar22 = (undefined8 *) func_0x025e35b8(plVar31,System_Collections_IEnumerator_TypeInfo, 0);
		code_r0x029ff9b0:
														uVar57 = (*(code *)*puVar22)(plVar31,puVar22[1]);
														if ((uVar57 & 1) == 0) goto code_r0x029ffa50;
														lVar26 = *plVar31;
														uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
														if (uVar57 != 0) {
															piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
															do {
																if (*(System_Collections_Generic_IEnumerator_Collider__c **) (piVar60 + -2) == System_Collections_Generic_IEnumerator<Collider>_TypeInfo) {
																	puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
																	goto code_r0x029ffa0c;
																}
																uVar57 = uVar57 - 1;
																piVar60 = piVar60 + 4;
															} while (uVar57 != 0);
														}
														puVar22 = (undefined8 *) func_0x025e35b8(plVar31, System_Collections_Generic_IEnumerator<Collider>_TypeInfo,0);
		code_r0x029ffa0c:
														pUVar19 =  (*(code *)*puVar22)(plVar31,puVar22[1]);
														if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar12 = Wardraft_Dev_ImpactMarksSelfTest.FindShot(pUVar19,pUVar47,&this._dir_5__17,pMVar46);
													} while (!bVar12);
													*ppUVar66 = pUVar19;
													func_0x026009b8(ppUVar66,pUVar19);
		code_r0x029ffa50:
													if (plVar31 != (long *)0x0) {
														lVar26 = *plVar31;
														uVar57 = (ulong)*(ushort *)(lVar26 + 0x12e);
														if (uVar57 != 0) {
															piVar60 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
															do {
																if (*(System_IDisposable_c **)(piVar60 + -2) == System_IDisposable_TypeInfo) {
																	puVar22 = (undefined8 *)(lVar26 + (long)*piVar60 * 0x10 + 0x138);
																	goto code_r0x029ffeb8;
																}
																uVar57 = uVar57 - 1;
																piVar60 = piVar60 + 4;
															} while (uVar57 != 0);
														}
														puVar22 = (undefined8 *) func_0x025e35b8(plVar31,System_IDisposable_TypeInfo,0);
		code_r0x029ffeb8:
														(*(code *)*puVar22)(plVar31,puVar22[1]);
													}
													pUVar72 = *ppUVar66;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar46 = 0x0;
													bVar12 = UnityEngine_Object.op_Equality(pUVar72,null);
													if (!bVar12) {
														pWVar54 = this._marks_5__4;
														if (pWVar54 != null) {
															pWVar68 = this._data_5__5;
															uVar6 = (this._origin_5__16).x;
															uVar7 = (this._origin_5__16).y;
															origin_02.y = (float)uVar7;
															origin_02.x = (float)uVar6;
															this._added_5__18 = pWVar54._Added_k__BackingField;
															fVar103 = (this._origin_5__16).z;
															fVar98 = (this._dir_5__17).x;
															this._slot_5__19 = pWVar54.next;
															fVar100 = (this._dir_5__17).y;
															fVar104 = (this._dir_5__17).z;
															bVar12 = this._remote_5__14;
															if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															origin_02.z = fVar103;
															dir.y = fVar100;
															dir.x = fVar98;
															dir.z = fVar104;
															Wardraft_Dev_ImpactMarksSelfTest.Fire(pWVar68,origin_02,dir,bVar12 != false,pMVar46);
															fVar104 = UnityEngine_Time.get_realtimeSinceStartup();
															this._until_5__20 = fVar104 + 2.0;
															goto code_r0x029ffff4;
														}
														break;
													}
													pSVar27 = *ppSVar49;
													SStack_260._list =  CONCAT44(SStack_260._list._4_4_,*(undefined4 *)(source_00 + 0x18));
													pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_260);
													if ((*ppWVar65 == null) || (pSVar27 = System_String.Format("{0}: no clear line of fire to any of {1} '{2}'",pSVar27, pIVar25,(*ppWVar65).name), __this_10 == null)) break;
		code_r0x029fff58:
													Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pIVar25);
												}
		code_r0x029fff64:
												iVar15 = this.__7__wrap11 + 1;
												this.__7__wrap11 = iVar15;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		code_r0x029ff748:
		ThrowNullReferenceException();
		while( true ) {
			if (this._covered_5__9 == null) goto code_r0x029ff748;
			iVar15 = *(int *)(array + (long)(int)uStack_d4 * 4 + 0x20);
			bVar12 = System_Collections_Generic_HashSet<Int32Enum>.Contains(this._covered_5__9,iVar15,  Method_System_Collections_Generic_HashSet<SurfaceType>_Contains__);
			SStack_260._list = CONCAT44(SStack_260._list._4_4_,iVar15);
			pIVar25 = func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_260);
			pMVar46 = 0x0;
			pSVar27 = System_String.Format("material {0}: no mark tested on it",pIVar25);
			if (__this_10 == null) goto code_r0x029ff748;
			__this_10.checks = __this_10.checks + 1;
			if (!bVar12) {
				Wardraft_Dev_ImpactMarksSelfTest.Fail(__this_10,pSVar27,pMVar46);
			}
			uStack_d4 = uStack_d4 + 1;
			uVar56 = *(uint *)(array + 0x18);
			if ((int)uVar56 <= (int)uStack_d4) break;
		code_r0x029ffac8:
			if (uVar56 <= uStack_d4) goto code_r0x029ffe2c;
		}
		code_r0x029ffb4c:
		if (__this_10 == null) goto code_r0x029ff748;
		pSVar75 = __this_10.report;
		pSVar27 = System_String.Join<Int32Enum>(", ", this._covered_5__9, Method_System_String_Join<SurfaceType>__);
		pSVar27 = System_String.Concat("    materials marked: ",pSVar27);
		if (pSVar75 == null) goto code_r0x029ff748;
		System_Text_StringBuilder.AppendLine(pSVar75,pSVar27);
		pUVar16 = UnityEngine_GameObject.CreatePrimitive(3);
		ppUVar73 = &this._box_5__23;
		*ppUVar73 = pUVar16;
		func_0x026009b8(ppUVar73,pUVar16);
		if (*ppUVar73 == null) goto code_r0x029ff748;
		UnityEngine_Object.set_name(*ppUVar73,"__MovingTarget");
		if (*ppUVar73 == null) goto code_r0x029ff748;
		pUVar17 = UnityEngine_GameObject.get_transform(*ppUVar73);
		if ((this._colliders_5__7 == null) || (pMVar46 = Method_System_Collections_Generic_List<Collider>_get_Item__, pUVar19 =  System_Collections_Generic_List<object>.get_Item(this._colliders_5__7,0,  Method_System_Collections_Generic_List<Collider>_get_Item__), pUVar19 == null)) goto code_r0x029ff748;
		UnityEngine_Collider.get_bounds(&SStack_260,pUVar19);
		pSVar10 = SStack_260._list;
		uStack_e8._0_4_ = (float)SStack_260._index;
		uStack_e8._4_4_ = (float)SStack_260._version;
		uVar42 = uStack_e8;
		uStack_f0 = SStack_260._list;
		pUStack_e0 = SStack_260._current;
		uStack_e8._0_4_ = SStack_260._index;
		fVar104 = (float)uStack_e8;
		uStack_e8 = uVar42;
		if (pUVar17 == null) goto code_r0x029ff748;
		pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar92 = (pUVar48.upVector).x;
		uVar94 = (pUVar48.upVector).y;
		value_00.z = fVar104 + (pUVar48.upVector).z * 60.0;
		value_00.x = SUB84(pSVar10,0) + (float)uVar92 * 60.0;
		value_00.y = (float)((ulong)pSVar10 >> 0x20) + (float)uVar94 * 60.0;
		UnityEngine_Transform.set_position(pUVar17,value_00);
		if ((*ppUVar73 == null) || (pIVar25 = UnityEngine_GameObject.AddComponent<object>(*ppUVar73,  Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__), pIVar25 == null)) goto code_r0x029ff748;
		*(undefined4 *)&pIVar25[2].klass = 3;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		pWVar54 = this._marks_5__4;
		if (pWVar54 == null) goto code_r0x029ff748;
		this.__7__wrap11 = pWVar54.next;
		this._live_5__21 = pWVar54._Added_k__BackingField;
		if ((this._box_5__23 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._box_5__23), pUVar17 == null)) goto code_r0x029ff748;
		UVar113 = UnityEngine_Transform.get_position(pUVar17);
		pWVar68 = this._data_5__5;
		pUVar48 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar104 = (pUVar48.forwardVector).x;
		fVar100 = (pUVar48.forwardVector).y;
		fVar98 = (pUVar48.forwardVector).z;
		UVar112 = pUVar48.forwardVector;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		origin_01.y = UVar113.y - fVar100 * 3.0;
		origin_01.x = UVar113.x - fVar104 * 3.0;
		origin_01.z = UVar113.z - fVar98 * 3.0;
		Wardraft_Dev_ImpactMarksSelfTest.Fire(pWVar68,origin_01,UVar112,true,pMVar46);
		fVar104 = UnityEngine_Time.get_realtimeSinceStartup();
		this._settle_5__22 = fVar104 + 2.0;
		code_r0x029ffdd0:
		if (this._marks_5__4 == null) goto code_r0x029ff748;
		if ((this._marks_5__4._Added_k__BackingField != this._live_5__21) || (fVar104 = UnityEngine_Time.get_realtimeSinceStartup(), this._settle_5__22 <= fVar104)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 9;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 8;
		}
		goto code_r0x02a0004c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ImpactMarksSelfTest_<Test>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ImpactMarksSelfTest : MonoBehaviour // TypeDefIndex: 1148
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private int checks; // 0x2C
	[TupleElementNames(new[] { "name", "label" })]
	private static readonly ValueTuple<string, string>[] Targets; // 0x10
	public static int shotMask; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ImpactMarksSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ImpactMarksSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ImpactMarksSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ImpactMarksSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ImpactMarksSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ImpactMarksSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Fail(string s)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",s);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.checks = this.checks + 1;
		if (ok) {
			return;
		}
		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",what);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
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

		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ImpactMarksSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ImpactMarksSelfTest.Guarded(this,method);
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

	[IteratorStateMachine(typeof(ImpactMarksSelfTest.<Guarded>d__19))]
	private IEnumerator Guarded()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ImpactMarksSelfTest_<Guarded>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public static string Key(string n)
	{
		int iVar1;
		int iVar2;
		System_Char_array *anyOf;
		undefined8 uVar3;
		undefined8 uVar4;
		System_String_o **ppSVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;

		if (("_0123456789 (" != null) && (anyOf = System_String.ToCharArray("_0123456789 ("), n != null)) {
			iVar2 = System_String.IndexOfAny(n,anyOf,1);
			if (iVar2 < 1) {
				return n;
			}
			iVar1 = n._stringLength;
			if (iVar1 < 0) {
				func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
				uVar3 = func_0x02600c80();
				uVar4 = func_0x02600a20(&"startIndex");
				ppSVar5 = &"startIndex cannot be larger than length of string.";
			}
			else if (iVar2 < 0) {
				func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
				uVar3 = func_0x02600c80();
				uVar4 = func_0x02600a20(&"length");
				ppSVar5 = &"Length cannot be less than zero.";
			}
			else {
				if (-1 < iVar1 - iVar2) {
					if (iVar2 == 0) {
						n = string.Empty;
					}
					else if (iVar1 != iVar2) {
						pSVar7 = func_0x026167fc(iVar2);
						FUN_04b7d82c(&pSVar7._firstChar,&n._firstChar,iVar2 << 1,0);
						return pSVar7;
					}
					return n;
				}
				func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
				uVar3 = func_0x02600c80();
				uVar4 = func_0x02600a20(&"length");
				ppSVar5 = &"Index and length must refer to a location within the string.";
			}
			uVar6 = func_0x02600a20(ppSVar5);
			FUN_04aa2428(uVar3,uVar4,uVar6,0);
			uVar4 = func_0x02600a20(&Method_System_String_Substring__);
			FUN_02600b5c(uVar3,uVar4);
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ImpactMarksSelfTest.<Test>d__21))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ImpactMarksSelfTest_<Test>d__21_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ImpactMarksSelfTest.<Finish>d__22))]
	private IEnumerator Finish()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ImpactMarksSelfTest_<Finish>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static GunData UnityEditorLoad()
	{
		bool bVar1;
		int index;
		Wardraft_Network_Items_ItemPrefabLibrary_o *this;
		Il2CppClass *pIVar2;
		Il2CppObject *pIVar3;
		UnityEngine_Object_o *x;

		this = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		x = 0x0;
		if (bVar1) {
			if (this == null) goto LAB_029f8ab0;
			index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(this,"MartenC5");
			x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(this,index);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pIVar2 = 0x0;
		if (bVar1) {
			if ((x == null) || (pIVar3 = UnityEngine_GameObject.GetComponent<object>(x, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar3 == null)) {
		LAB_029f8ab0:
				ThrowNullReferenceException();
			}
			pIVar2 = pIVar3[2].klass;
		}
		return pIVar2;
	}

	public static void Fire(GunData data, Vector3 origin, Vector3 dir, bool remoteCopy)
	{
		UnityEngine_LayerMask_o mask;
		UnityEngine_Vector3_StaticFields *pUVar1;
		Wardraft_Weapons_Bullet_o *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float lifetime;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Weapons_ShotContext_o WStack_90;

		fVar6 = dir.z;
		fVar4 = dir.y;
		fVar3 = dir.x;
		WStack_90._32_8_ = 0;
		WStack_90.gun = 0x0;
		WStack_90.data = 0x0;
		WStack_90.origin.y = 0.0;
		WStack_90.origin.z = 0.0;
		WStack_90.sequence = 0;
		WStack_90._18_2_ = 0;
		WStack_90.origin.x = 0.0;
		if (!remoteCopy) {
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Gun.FireTestBullet(data,origin,dir,0);
			return;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar5 = SQRT(fVar6 * fVar6 + fVar3 * fVar3 + fVar4 * fVar4);
		if (fVar5 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar3 = (pUVar1.zeroVector).x;
			fVar4 = (pUVar1.zeroVector).y;
			fVar6 = (pUVar1.zeroVector).z;
		}
		else {
			fVar3 = fVar3 / fVar5;
			fVar4 = fVar4 / fVar5;
			fVar6 = fVar6 / fVar5;
		}
		if (data != null) {
			pWVar2 = data.bulletPrefab;
			forward.y = fVar4;
			forward.x = fVar3;
			forward.z = fVar6;
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar2,origin,rotation,0x40, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
			fVar5 = data.bulletSpeed;
			lifetime = data.bulletLifetime;
			mask.m_Mask = (data.bulletHitMask).m_Mask;
			WStack_90.sequence = 0;
			WStack_90._18_2_ = 0;
			WStack_90.origin.x = 0.0;
			WStack_90.gun = 0x0;
			WStack_90._32_8_ = 0;
			WStack_90.origin.y = 0.0;
			WStack_90.origin.z = 0.0;
			WStack_90.data = data;
			func_0x026009b8(&WStack_90,data);
			WStack_90.origin.x = origin.x;
			WStack_90.origin._4_8_ = origin._4_8_;
			WStack_90._32_8_ = WStack_90._32_8_ & 0xffffffffffffff00;
			if (pWVar2 != null) {
				initialVelocity.z = fVar6 * fVar5;
				initialVelocity.y = fVar4 * fVar5;
				initialVelocity.x = fVar3 * fVar5;
				Wardraft_Weapons_Bullet.Launch(pWVar2,initialVelocity,lifetime,mask,&WStack_90);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool FindShot(Collider c, out Vector3 origin, out Vector3 dir)
	{
		int layerMask;
		UnityEngine_Vector3_o direction;
		float fVar1;
		float fVar2;
		bool bVar3;
		System_String_o *pSVar4;
		UnityEngine_Collider_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		System_Collections_Generic_List_Vector3__o *this;
		System_Array_o *array;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar8;
		ulong uVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		uint uVar12;
		int iVar13;
		Wardraft_Maps_MapDefinition_o *pWVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o UVar24;
		float fStack_19c;
		float fStack_178;
		float fStack_170;
		float fStack_16c;
		float fStack_168;
		float fStack_164;
		float fStack_160;
		float fStack_15c;
		float fStack_158;
		float fStack_154;
		float fStack_150;
		float fStack_14c;
		undefined8 uStack_148;
		UnityEngine_RaycastHit_o UStack_140;
		undefined1 auStack_110 [16];
		undefined4 uStack_100;
		float fStack_fc;
		float fStack_f8;
		undefined4 uStack_f4;
		UnityEngine_RaycastHit_o UStack_f0;
		Wardraft_Maps_PlayableArea_o WStack_c0;

		WStack_c0.center.z = 0.0;
		WStack_c0.size.x = 0.0;
		WStack_c0.center.x = 0.0;
		WStack_c0.center.y = 0.0;
		WStack_c0.ceiling = 0.0;
		WStack_c0.tolerance = 0.0;
		WStack_c0.size.y = 0.0;
		WStack_c0.groundY = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		auStack_110._8_4_ = 0;
		auStack_110._12_4_ = 0;
		auStack_110._0_8_ = 0x0;
		fStack_f8 = 0.0;
		uStack_f4 = 0;
		uStack_100 = 0.0;
		fStack_fc = 0.0;
		UStack_140.m_UV.y = 0.0;
		UStack_140.m_Collider = 0;
		UStack_140.m_UV.x = 0.0;
		UStack_140.m_Point.z = 0.0;
		UStack_140.m_Normal.x = 0.0;
		UStack_140.m_Point.x = 0.0;
		UStack_140.m_Point.y = 0.0;
		UStack_140.m_FaceID = 0;
		UStack_140.m_Distance = 0.0;
		UStack_140.m_Normal.y = 0.0;
		UStack_140.m_Normal.z = 0.0;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (c != null) {
			layerMask = Wardraft_Dev_ImpactMarksSelfTest.shotMask;
			UnityEngine_Collider.get_bounds(&fStack_160,c);
			fVar18 = fStack_14c;
			fVar2 = fStack_150;
			pSVar4 = UnityEngine_Object.get_name(c);
			pSVar4 = Wardraft_Dev_ImpactMarksSelfTest.Key(pSVar4,method_00);
			bVar3 = System_String.op_Equality(pSVar4,"Ground");
			if (bVar3) {
				pWVar14 = Wardraft_Maps_MapState._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar14,null);
				if (bVar3) {
					pWVar14 = Wardraft_Maps_MapState._Current_k__BackingField;
					if (pWVar14 == null) goto LAB_029f9b1c;
					WStack_c0._8_8_ = *(undefined8 *)&(pWVar14.area).center.z;
					WStack_c0.center.x = (pWVar14.area).center.x;
					WStack_c0.center.y = (pWVar14.area).center.y;
					WStack_c0.ceiling = (pWVar14.area).ceiling;
					WStack_c0.tolerance = (pWVar14.area).tolerance;
					WStack_c0._16_8_ = *(undefined8 *)&(pWVar14.area).size.y;
					uVar12 = 0;
					do {
						fVar16 = Wardraft_Maps_PlayableArea.get_MinX(&WStack_c0);
						fVar22 = WStack_c0.size.x;
						fVar17 = Wardraft_Maps_PlayableArea.get_MinZ(&WStack_c0);
						fVar20 = WStack_c0.size.y;
						fVar21 = WStack_c0.groundY;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar20 = fVar17 + 3.0 + ((fVar20 + -6.0) * (float)(uVar12 / 0x14)) / 19.0;
						fVar22 = fVar16 + 3.0 + ((fVar22 + -6.0) * (float)(uVar12 % 0x14)) / 19.0;
						fVar21 = fVar21 + 3.0;
						UVar24.y = fVar21;
						UVar24.x = fVar22;
						UVar24.z = fVar20;
						bVar3 = UnityEngine_Physics.CheckSphere(UVar24,0.05,layerMask,1);
						if (!bVar3) {
							UVar24 = UnityEngine_Vector3.downVector;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							origin_00.y = fVar21;
							origin_00.x = fVar22;
							origin_00.z = fVar20;
							bVar3 = UnityEngine_Physics.Raycast(origin_00,UVar24,&UStack_f0,10.0,layerMask,1);
							if (bVar3) {
								pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_f0);
								if (pUVar5 == null) goto LAB_029f9b1c;
								pUVar6 = UnityEngine_Component.get_transform(pUVar5);
								pUVar7 = UnityEngine_Component.get_transform(c);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar6,pUVar7);
								if (bVar3) {
									origin.x = fVar22;
									origin.y = fVar21;
									origin.z = fVar20;
									pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar2 = (pUVar11.downVector).y;
									fVar18 = (pUVar11.downVector).z;
									dir.x = (pUVar11.downVector).x;
									dir.y = fVar2;
									dir.z = fVar18;
									return true;
								}
							}
						}
						uVar12 = uVar12 + 1;
					} while (uVar12 != 400);
				}
			}
			this =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(this,Method_System_Collections_Generic_List<Vector3>__ctor__);
			iVar13 = 0;
			do {
				func_0x05699b70((float)iVar13 * 3.1415927 * 0.25 + 0.3,&fStack_164,&fStack_168);
				fVar20 = fStack_164;
				fVar22 = fStack_168;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar21 = SQRT(fVar20 * fVar20 + fVar22 * fVar22 + 0.0625);
				if (fVar21 <= 1e-05) {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar22 = (pUVar11.zeroVector).x;
					fVar16 = (pUVar11.zeroVector).y;
					fVar20 = (pUVar11.zeroVector).z;
				}
				else {
					fVar22 = fVar22 / fVar21;
					fVar16 = -0.25 / fVar21;
					fVar20 = fVar20 / fVar21;
				}
				pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (this == null) goto LAB_029f9b1c;
				pUVar10 = this._items;
				this._version = this._version + 1;
				if (pUVar10 == null) goto LAB_029f9b1c;
				uVar12 = this._size;
				if (uVar12 < (uint)pUVar10.Length) {
					this._size = uVar12 + 1;
					pUVar10[(int)uVar12].x = fVar22;
					pUVar10[(int)uVar12].y = fVar16;
					pUVar10[(int)uVar12].z = fVar20;
				}
				else {
					item.y = fVar16;
					item.x = fVar22;
					item.z = fVar20;
					System_Collections_Generic_List<Vector3>.AddWithResize(this,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
				}
				iVar13 = iVar13 + 1;
			} while (iVar13 != 8);
			iVar13 = 0;
			do {
				func_0x05699b70((float)iVar13 * 3.1415927 * 0.25 + 0.1,&fStack_16c,&fStack_170);
				fVar20 = fStack_16c;
				fVar22 = fStack_170;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar21 = SQRT(fVar20 * fVar20 + fVar22 * fVar22 + 0.0036);
				if (fVar21 <= 1e-05) {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar22 = (pUVar11.zeroVector).x;
					fVar16 = (pUVar11.zeroVector).y;
					fVar20 = (pUVar11.zeroVector).z;
				}
				else {
					fVar22 = fVar22 / fVar21;
					fVar16 = -0.06 / fVar21;
					fVar20 = fVar20 / fVar21;
				}
				pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar10 = this._items;
				this._version = this._version + 1;
				if (pUVar10 == null) goto LAB_029f9b1c;
				uVar12 = this._size;
				if (uVar12 < (uint)pUVar10.Length) {
					this._size = uVar12 + 1;
					pUVar10[(int)uVar12].x = fVar22;
					pUVar10[(int)uVar12].y = fVar16;
					pUVar10[(int)uVar12].z = fVar20;
				}
				else {
					item_00.y = fVar16;
					item_00.x = fVar22;
					item_00.z = fVar20;
					System_Collections_Generic_List<Vector3>.AddWithResize(this,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
				}
				iVar13 = iVar13 + 1;
			} while (iVar13 != 8);
			pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar10 = this._items;
			fVar22 = (pUVar11.downVector).x;
			fVar20 = (pUVar11.downVector).y;
			fVar21 = (pUVar11.downVector).z;
			UVar24 = pUVar11.downVector;
			this._version = this._version + 1;
			if (pUVar10 != null) {
				uVar12 = this._size;
				if (uVar12 < (uint)pUVar10.Length) {
					this._size = uVar12 + 1;
					pUVar10[(int)uVar12].x = fVar22;
					pUVar10[(int)uVar12].y = fVar20;
					pUVar10[(int)uVar12].z = fVar21;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar24, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar10 = this._items;
				this._version = this._version + 1;
				if (pUVar10 != null) {
					uVar12 = this._size;
					if (uVar12 < (uint)pUVar10.Length) {
						this._size = uVar12 + 1;
						pUVar10[(int)uVar12].x = 0.28221625;
						pUVar10[(int)uVar12].y = -0.94072086;
						pUVar10[(int)uVar12].z = 0.18814416;
					}
					else {
						item_01.z = 0.18814416;
						item_01.x = 0.28221625;
						item_01.y = -0.94072086;
						System_Collections_Generic_List<Vector3>.AddWithResize(this,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
					}
					pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar10 = this._items;
					fVar22 = (pUVar11.upVector).x;
					fVar20 = (pUVar11.upVector).y;
					fVar21 = (pUVar11.upVector).z;
					UVar24 = pUVar11.upVector;
					this._version = this._version + 1;
					if (pUVar10 != null) {
						uVar12 = this._size;
						if (uVar12 < (uint)pUVar10.Length) {
							this._size = uVar12 + 1;
							pUVar10[(int)uVar12].x = fVar22;
							pUVar10[(int)uVar12].y = fVar20;
							pUVar10[(int)uVar12].z = fVar21;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(this,UVar24, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar8 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pUVar10 = this._items;
						this._version = this._version + 1;
						if (pUVar10 != null) {
							uVar12 = this._size;
							if (uVar12 < (uint)pUVar10.Length) {
								this._size = uVar12 + 1;
								pUVar10[(int)uVar12].x = 0.18814416;
								pUVar10[(int)uVar12].y = 0.94072086;
								pUVar10[(int)uVar12].z = 0.28221625;
							}
							else {
								item_02.z = 0.28221625;
								item_02.x = 0.18814416;
								item_02.y = 0.94072086;
								System_Collections_Generic_List<Vector3>.AddWithResize(this,item_02, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
							}
							pSVar4 = UnityEngine_Object.get_name(c);
							pMVar8 = extraout_x1;
							if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo);
								pMVar8 = extraout_x1_00;
							}
							fStack_19c = 0.1;
							pSVar4 = Wardraft_Dev_ImpactMarksSelfTest.Key(pSVar4,pMVar8);
							if (pSVar4 != null) {
								bVar3 = System_String.Contains(pSVar4,"Ceiling");
								if (bVar3) {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									item_03.z = 0.28221625;
									item_03.x = 0.18814416;
									item_03.y = 0.94072086;
									System_Collections_Generic_List<Vector3>.Insert(this,0,item_03,  Method_System_Collections_Generic_List<Vector3>_Insert__);
									System_Collections_Generic_List<Vector3>.Insert(this,0,UnityEngine_Vector3.upVector,  Method_System_Collections_Generic_List<Vector3>_Insert__);
								}
								System_Collections_Generic_List<Vector3>.GetEnumerator(&fStack_160,this,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
								fStack_f8 = (float)uStack_148;
								uStack_f4 = (undefined4)((ulong)uStack_148 >> 0x20);
								uStack_100 = fStack_150;
								fStack_fc = fStack_14c;
								fStack_178 = 0.05;
								fVar18 = SQRT(fStack_154 * fStack_154 + fVar2 * fVar2 + fVar18 * fVar18);
								do {
									do {
										bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__);
										fVar21 = fStack_f8;
										fVar20 = fStack_fc;
										fVar22 = uStack_100;
										if (!bVar3) {
											System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
											dir.z = 0.0;
											dir.x = 0.0;
											dir.y = 0.0;
											origin.x = 0.0;
											origin.y = 0.0;
											origin.z = 0.0;
											return false;
										}
										direction.y = fStack_fc;
										direction.x = uStack_100;
										direction.z = fStack_f8;
										array = func_0x02600adc(float___TypeInfo,5);
										System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_4CC020E9C22C9A2AA8E58D50FF89EEB450FAFC109BAAAEAD08F473B4EDDE7BFF);
										fVar17 = fVar2;
										fVar16 = fStack_19c;
										if (-0.9 <= fVar20) {
											fVar16 = 0.0;
											fVar17 = fVar2 * 0.2;
										}
										fVar19 = -fVar2;
										fVar1 = fStack_178;
										if (fVar20 <= 0.9) {
											fVar19 = fVar17;
											fVar1 = fVar16;
										}
									} while ((int)*(ulong *)(array + 0x18) < 1);
									uVar15 = 0;
									uVar9 = *(ulong *)(array + 0x18) & 0xffffffff;
									do {
										fVar17 = *(float *)(array + uVar15 * 4 + 0x20);
										fVar16 = 0.0;
										if (ABS(fVar20) <= 0.9) {
											fVar16 = fVar18;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
										}
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar17 = fVar17 + fVar16;
										fVar16 = (fStack_160 + fVar1) - fVar22 * fVar17;
										fVar23 = (fStack_158 + fVar1) - fVar21 * fVar17;
										fVar17 = (fStack_15c + fVar19) - fVar20 * fVar17;
										position.y = fVar17;
										position.x = fVar16;
										position.z = fVar23;
										bVar3 = UnityEngine_Physics.CheckSphere(position,0.05,layerMask,1);
										if (!bVar3) {
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											origin_01.y = fVar17;
											origin_01.x = fVar16;
											origin_01.z = fVar23;
											bVar3 = UnityEngine_Physics.Raycast(origin_01,direction,&UStack_140,40.0,layerMask,1);
											if (bVar3) {
												pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_140);
												pUVar6 = UnityEngine_Component.get_transform(pUVar5);
												pUVar7 = UnityEngine_Component.get_transform(c);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = UnityEngine_Object.op_Inequality(pUVar6, pUVar7);
												if ((!bVar3) && (UVar24 = UnityEngine_RaycastHit.get_normal(&UStack_140), 0.5 <= (UVar24.y * -fVar20 - fVar22 * UVar24.x) - fVar21 * UVar24.z)) {
													pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_140);
													x =  UnityEngine_Component.GetComponentInParent<object>(pUVar5,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar3 = UnityEngine_Object.op_Inequality(x,null);
													if (!bVar3) {
														origin.x = fVar16;
														origin.y = fVar17;
														origin.z = fVar23;
														dir.x = fVar22;
														dir.y = fVar20;
														dir.z = fVar21;
														System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
														return true;
													}
												}
											}
										}
										uVar9 = (ulong)*(uint *)(array + 0x18);
										uVar15 = uVar15 + 1;
									} while ((long)uVar15 < (long)(int)*(uint *)(array + 0x18));
								} while( true );
							}
						}
					}
				}
			}
		}
		LAB_029f9b1c:
		ThrowNullReferenceException();
	}

	private static Vector3 HitPointOnCollider(Collider c, Vector3 origin, Vector3 dir)
	{
		int layerMask;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Effects_ImpactManager_StaticFields *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_RaycastHit_o UStack_80;

		UStack_80.m_UV.y = 0.0;
		UStack_80.m_Collider = 0;
		UStack_80.m_UV.x = 0.0;
		UStack_80.m_Point.z = 0.0;
		UStack_80.m_Normal.x = 0.0;
		UStack_80.m_Point.x = 0.0;
		UStack_80.m_Point.y = 0.0;
		UStack_80.m_FaceID = 0;
		UStack_80.m_Distance = 0.0;
		UStack_80.m_Normal.y = 0.0;
		UStack_80.m_Normal.z = 0.0;
		if ((Wardraft_Dev_ImpactMarksSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		layerMask = Wardraft_Dev_ImpactMarksSelfTest.shotMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		bVar1 = UnityEngine_Physics.Raycast(origin,dir,&UStack_80,60.0,layerMask,1);
		if (bVar1) {
			UVar6 = UnityEngine_RaycastHit.get_point(&UStack_80);
			fVar5 = UVar6.z;
			fVar4 = UVar6.y;
			fVar3 = UVar6.x;
		}
		else {
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Effects_ImpactManager_TypeInfo.static_fields;
			fVar3 = (float)(pWVar2.TintMetal).rgba;
			fVar4 = *(float *)&(pWVar2.TintMetal).r;
			fVar5 = *(float *)&pWVar2._Instance_k__BackingField;
		}
		UVar6.y = fVar4;
		UVar6.x = fVar3;
		UVar6.z = fVar5;
		return UVar6;
	}

	private static void SavePng(Texture2D tex, string name)
	{
		System_String_o *pSVar1;
		System_Byte_array *bytes;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = UnityEngine_Application.get_dataPath();
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = System_IO_Path.GetDirectoryName(pSVar1);
		pSVar1 = System_IO_Path.Combine(pSVar1,"References","visuals_1118");
		System_IO_Directory.CreateDirectory(pSVar1);
		pSVar1 = System_IO_Path.Combine(pSVar1,name);
		bytes = UnityEngine_ImageConversion.EncodeToPNG(tex);
		System_IO_File.WriteAllBytes(pSVar1,bytes);
		return;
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
		System_ValueTuple_string__string__array *pSVar1;
		System_ValueTuple_string__string__array **ppSVar2;
		System_ValueTuple_object__object__o SStack_1b0;
		System_ValueTuple_object__object__o SStack_1a0;
		System_ValueTuple_object__object__o SStack_190;
		System_ValueTuple_object__object__o SStack_180;
		System_ValueTuple_object__object__o SStack_170;
		System_ValueTuple_object__object__o SStack_160;
		System_ValueTuple_object__object__o SStack_150;
		System_ValueTuple_object__object__o SStack_140;
		System_ValueTuple_object__object__o SStack_130;
		System_ValueTuple_object__object__o SStack_120;
		System_ValueTuple_object__object__o SStack_110;
		System_ValueTuple_object__object__o SStack_100;
		System_ValueTuple_object__object__o SStack_f0;
		System_ValueTuple_object__object__o SStack_e0;
		System_ValueTuple_object__object__o SStack_d0;
		System_ValueTuple_object__object__o SStack_c0;
		System_ValueTuple_object__object__o SStack_b0;
		System_ValueTuple_object__object__o SStack_a0;
		System_ValueTuple_object__object__o SStack_90;
		System_ValueTuple_object__object__o SStack_80;
		System_ValueTuple_object__object__o SStack_70;
		System_ValueTuple_object__object__o SStack_60;

		Wardraft_Dev_ImpactMarksSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_ImpactMarksSelfTest_TypeInfo.static_fields,"");
		pSVar1 =  func_0x02600adc(System_ValueTuple<string,_string>___TypeInfo,0x16);
		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_60,"Drum","barrel", Method_System_ValueTuple<string,_string>__ctor__);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0].Item2 = SStack_60.Item2;
				pSVar1[0].Item1 = SStack_60.Item1;
				func_0x026009b8(pSVar1.m_Items,0);
				SStack_70.Item1 = 0x0;
				SStack_70.Item2 = 0x0;
				System_ValueTuple<object,_object>.ctor(&SStack_70,"Tank", "fuel_tank", Method_System_ValueTuple<string,_string>__ctor__);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1].Item2 = SStack_70.Item2;
					pSVar1[1].Item1 = SStack_70.Item1;
					func_0x026009b8(pSVar1.m_Items + 1,0);
					SStack_80.Item1 = 0x0;
					SStack_80.Item2 = 0x0;
					System_ValueTuple<object,_object>.ctor(&SStack_80,"Body", "forklift_body", Method_System_ValueTuple<string,_string>__ctor__);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2].Item2 = SStack_80.Item2;
						pSVar1[2].Item1 = SStack_80.Item1;
						func_0x026009b8(pSVar1.m_Items + 2,0);
						SStack_90.Item1 = 0x0;
						SStack_90.Item2 = 0x0;
						System_ValueTuple<object,_object>.ctor(&SStack_90,"Wheel", "forklift_wheel", Method_System_ValueTuple<string,_string>__ctor__);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3].Item2 = SStack_90.Item2;
							pSVar1[3].Item1 = SStack_90.Item1;
							func_0x026009b8(pSVar1.m_Items + 3,0);
							SStack_a0.Item1 = 0x0;
							SStack_a0.Item2 = 0x0;
							System_ValueTuple<object,_object>.ctor(&SStack_a0,"Engine", "generator", Method_System_ValueTuple<string,_string>__ctor__);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4].Item2 = SStack_a0.Item2;
								pSVar1[4].Item1 = SStack_a0.Item1;
								func_0x026009b8(pSVar1.m_Items + 4,0);
								SStack_b0.Item1 = 0x0;
								SStack_b0.Item2 = 0x0;
								System_ValueTuple<object,_object>.ctor(&SStack_b0,"Crate", "crate", Method_System_ValueTuple<string,_string>__ctor__);
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5].Item2 = SStack_b0.Item2;
									pSVar1[5].Item1 = SStack_b0.Item1;
									func_0x026009b8(pSVar1.m_Items + 5,0);
									SStack_c0.Item1 = 0x0;
									SStack_c0.Item2 = 0x0;
									System_ValueTuple<object,_object>.ctor(&SStack_c0,"AmmoCrate", "ammo_crate", Method_System_ValueTuple<string,_string>__ctor__);
									if (6 < (uint)pSVar1.Length) {
										pSVar1[6].Item2 = SStack_c0.Item2;
										pSVar1[6].Item1 = SStack_c0.Item1;
										func_0x026009b8(pSVar1.m_Items + 6,0);
										SStack_d0.Item1 = 0x0;
										SStack_d0.Item2 = 0x0;
										System_ValueTuple<object,_object>.ctor(&SStack_d0,"Pallet", "pallet", Method_System_ValueTuple<string,_string>__ctor__);
										if (7 < (uint)pSVar1.Length) {
											pSVar1[7].Item2 = SStack_d0.Item2;
											pSVar1[7].Item1 = SStack_d0.Item1;
											func_0x026009b8(pSVar1.m_Items + 7,0);
											SStack_e0.Item1 = 0x0;
											SStack_e0.Item2 = 0x0;
											System_ValueTuple<object,_object>.ctor(&SStack_e0,"Locker", "locker",  Method_System_ValueTuple<string,_string>__ctor__);
											if (8 < (uint)pSVar1.Length) {
												pSVar1[8].Item2 = SStack_e0.Item2;
												pSVar1[8].Item1 = SStack_e0.Item1;
												func_0x026009b8(pSVar1.m_Items + 8,0);
												SStack_f0.Item1 = 0x0;
												SStack_f0.Item2 = 0x0;
												System_ValueTuple<object,_object>.ctor(&SStack_f0,"Cabinet", "cabinet",  Method_System_ValueTuple<string,_string>__ctor__);
												if (9 < (uint)pSVar1.Length) {
													pSVar1[9].Item2 = SStack_f0.Item2;
													pSVar1[9].Item1 = SStack_f0.Item1;
													func_0x026009b8(pSVar1.m_Items + 9,0);
													SStack_100.Item1 = 0x0;
													SStack_100.Item2 = 0x0;
													System_ValueTuple<object,_object>.ctor(&SStack_100,"Sign", "sign",  Method_System_ValueTuple<string,_string>__ctor__);
													if (10 < (uint)pSVar1.Length) {
														pSVar1[10].Item2 = SStack_100.Item2;
														pSVar1[10].Item1 = SStack_100.Item1;
														func_0x026009b8(pSVar1.m_Items + 10,0);
														SStack_110.Item1 = 0x0;
														SStack_110.Item2 = 0x0;
														System_ValueTuple<object,_object>.ctor(&SStack_110,"Pole", "pole",  Method_System_ValueTuple<string,_string>__ctor__);
														if (0xb < (uint)pSVar1.Length) {
															pSVar1[0xb].Item2 = SStack_110.Item2;
															pSVar1[0xb].Item1 = SStack_110.Item1;
															func_0x026009b8(pSVar1.m_Items + 0xb,0);
															SStack_120.Item1 = 0x0;
															SStack_120.Item2 = 0x0;
															System_ValueTuple<object,_object>.ctor(&SStack_120,"Post", "post",  Method_System_ValueTuple<string,_string>__ctor__);
															if (0xc < (uint)pSVar1.Length) {
																pSVar1[0xc].Item2 = SStack_120.Item2;
																pSVar1[0xc].Item1 = SStack_120.Item1;
																func_0x026009b8(pSVar1.m_Items + 0xc,0);
																SStack_130.Item1 = 0x0;
																SStack_130.Item2 = 0x0;
																System_ValueTuple<object,_object>.ctor(&SStack_130,"Wall", "wall",  Method_System_ValueTuple<string,_string>__ctor__);
																if (0xd < (uint)pSVar1.Length) {
																	pSVar1[0xd].Item2 = SStack_130.Item2;
																	pSVar1[0xd].Item1 = SStack_130.Item1;
																	func_0x026009b8(pSVar1.m_Items + 0xd,0);
																	SStack_140.Item1 = 0x0;
																	SStack_140.Item2 = 0x0;
																	System_ValueTuple<object,_object>.ctor(&SStack_140,"ConcreteWall", "concrete_wall",  Method_System_ValueTuple<string,_string>__ctor__);
																	if (0xe < (uint)pSVar1.Length) {
																		pSVar1[0xe].Item2 = SStack_140.Item2;
																		pSVar1[0xe].Item1 = SStack_140.Item1;
																		func_0x026009b8(pSVar1.m_Items + 0xe,0);
																		SStack_150.Item1 = 0x0;
																		SStack_150.Item2 = 0x0;
																		System_ValueTuple<object,_object>.ctor(&SStack_150,"IWall", "inner_wall",  Method_System_ValueTuple<string,_string>__ctor__);
																		if (0xf < (uint)pSVar1.Length) {
																			pSVar1[0xf].Item2 = SStack_150.Item2;
																			pSVar1[0xf].Item1 = SStack_150.Item1;
																			func_0x026009b8(pSVar1.m_Items + 0xf,0);
																			SStack_160.Item1 = 0x0;
																			SStack_160.Item2 = 0x0;
																			System_ValueTuple<object,_object>.ctor(&SStack_160,"RoomFloor", "tile_floor",  Method_System_ValueTuple<string,_string>__ctor__);
																			if (0x10 < (uint)pSVar1.Length) {
																				pSVar1[0x10].Item2 = SStack_160.Item2;
																				pSVar1[0x10].Item1 = SStack_160.Item1;
																				func_0x026009b8(pSVar1.m_Items + 0x10,0);
																				SStack_170.Item1 = 0x0;
																				SStack_170.Item2 = 0x0;
																				System_ValueTuple<object,_object>.ctor(&SStack_170,"Ground", "snow_ground",  Method_System_ValueTuple<string,_string>__ctor__);
																				if (0x11 < (uint)pSVar1.Length) {
																					pSVar1[0x11].Item2 = SStack_170.Item2;
																					pSVar1[0x11].Item1 = SStack_170.Item1;
																					func_0x026009b8(pSVar1.m_Items + 0x11,0);
																					SStack_180.Item1 = 0x0;
																					SStack_180.Item2 = 0x0;
																					System_ValueTuple<object,_object>.ctor(&SStack_180,"Mattress","mattress",  Method_System_ValueTuple<string,_string>__ctor__);
																					if (0x12 < (uint)pSVar1.Length) {
																						pSVar1[0x12].Item2 = SStack_180.Item2;
																						pSVar1[0x12].Item1 = SStack_180.Item1;
																						func_0x026009b8(pSVar1.m_Items + 0x12,0);
																						SStack_190.Item1 = 0x0;
																						SStack_190.Item2 = 0x0;
																						System_ValueTuple<object,_object>.ctor(&SStack_190, "CeilingLight", "lamp_cover", 

																										Method_System_ValueTuple<string,_string>__ctor__);
																						if (0x13 < (uint)pSVar1.Length) {
																							pSVar1[0x13].Item2 = SStack_190.Item2;
																							pSVar1[0x13].Item1 = SStack_190.Item1;
																							func_0x026009b8(pSVar1.m_Items + 0x13,0);
																							SStack_1a0.Item1 = 0x0;
																							SStack_1a0.Item2 = 0x0;
																							System_ValueTuple<object,_object>.ctor(&SStack_1a0, "Beam", "wood_beam", 

																										Method_System_ValueTuple<string,_string>__ctor__);
																							if (0x14 < (uint)pSVar1.Length) {
																								pSVar1[0x14].Item2 = SStack_1a0.Item2;
																								pSVar1[0x14].Item1 = SStack_1a0.Item1;
																								func_0x026009b8(pSVar1.m_Items + 0x14,0);
																								SStack_1b0.Item1 = 0x0;
																								SStack_1b0.Item2 = 0x0;
																								System_ValueTuple<object,_object>.ctor(&SStack_1b0, "Pipe", "pipe", 

																										Method_System_ValueTuple<string,_string>__ctor__);
																								if (0x15 < (uint)pSVar1.Length) {
																									pSVar1[0x15].Item2 = SStack_1b0.Item2;
																									pSVar1[0x15].Item1 = SStack_1b0.Item1;
																									func_0x026009b8(pSVar1.m_Items + 0x15,0);
																									ppSVar2 = &Wardraft_Dev_ImpactMarksSelfTest_TypeInfo .static_fields.Targets;
																									*ppSVar2 = pSVar1;
																									func_0x026009b8(ppSVar2,pSVar1);
																									Wardraft_Dev_ImpactMarksSelfTest_TypeInfo. static_fields.shotMask = -5;
																									return;
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Color[] <Test>g__Grab|21_2(ref ImpactMarksSelfTest.<>c__DisplayClass21_0 )
	{
		int iVar1;
		int iVar2;
		long *plVar3;

		if (*param_1 != null) {
			UnityEngine_Camera.Render(*param_1);
			UnityEngine_RenderTexture.set_active(param_1[1]);
			if (param_1[2] != null) {
				UnityEngine_Texture2D.ReadPixels(param_1[2], (UnityEngine_Rect_o)(ZEXT816(0x42c0000042c00000) << 0x40),0,0);
				if (param_1[2] != null) {
					UnityEngine_Texture2D.Apply(param_1[2]);
					UnityEngine_RenderTexture.set_active(null);
					plVar3 = (long *)param_1[2];
					if (plVar3 != (long *)0x0) {
						iVar1 = (**(code **)(*plVar3 + 0x178))(plVar3,*(undefined8 *)(*plVar3 + 0x180));
						iVar2 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
						if (pcRam0000000005e1a850 == (code *)0x0) {
							pcRam0000000005e1a850 = (code *)func_0x026009d0(&UNK_0116b2b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */);
						}
						if (iVar2 < 2) {
							iVar2 = 1;
						}
						if (iVar1 < 2) {
							iVar1 = 1;
						}
						(*pcRam0000000005e1a850)(plVar3,0,0,iVar1,iVar2,0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

