// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class ButtonLabelSelfTest.<>c // TypeDefIndex: 817
{
	// Fields
	public static readonly ButtonLabelSelfTest.<>c <>9; // 0x0
	public static Action<Nullable<Vector3>> <>9__25_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ButtonLabelSelfTest___c_o *this;
		Wardraft_Dev_ButtonLabelSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_ButtonLabelSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_ButtonLabelSelfTest_<>c_TypeInfo.static_fields;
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

	internal void <HoloOpen>b__25_0(Nullable<Vector3> tip)
	{
		undefined8 uVar1;
		Wardraft_CargoPlane_HoloPoke_StaticFields *pWVar2;

		uVar1 = tip._0_8_;
		pWVar2 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
		(pWVar2.TestTip).hasValue = (bool)(char)uVar1;
		*(int3 *)&(pWVar2.TestTip).field_0x1 = (int3)((ulong)uVar1 >> 8);
		(pWVar2.TestTip).value.x = (float)(int)((ulong)uVar1 >> 0x20);
		(pWVar2.TestTip).value.y = (float)(int)tip.value._4_8_;
		(pWVar2.TestTip).value.z = (float)(int)((ulong)tip.value._4_8_ >> 0x20);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ButtonLabelSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 818
{
	// Fields
	public ConsoleButton bb; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(Nullable<Vector3> t)
	{
		undefined8 uVar1;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar2;

		uVar1 = t._0_8_;
		pWVar2 = this.bb;
		if (pWVar2 != null) {
			(pWVar2.TestTip).hasValue = (bool)(char)uVar1;
			*(int3 *)&(pWVar2.TestTip).field_0x1 = (int3)((ulong)uVar1 >> 8);
			(pWVar2.TestTip).value.x = (float)(int)((ulong)uVar1 >> 0x20);
			(pWVar2.TestTip).value.y = (float)(int)t.value._4_8_;
			(pWVar2.TestTip).value.z = (float)(int)((ulong)t.value._4_8_ >> 0x20);
			return;
		}
		ThrowNullReferenceException();
	}

	internal int <Test>b__1()
	{
		if (this.bb != null) {
			return this.bb._Presses_k__BackingField;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ButtonLabelSelfTest.<>c__DisplayClass24_1 // TypeDefIndex: 819
{
	// Fields
	public PlaneButton bb; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__2(Nullable<Vector3> t)
	{
		undefined8 uVar1;
		Wardraft_CargoPlane_PlaneButton_o *pWVar2;

		uVar1 = t._0_8_;
		pWVar2 = this.bb;
		if (pWVar2 != null) {
			(pWVar2.TestTip).hasValue = (bool)(char)uVar1;
			*(int3 *)&(pWVar2.TestTip).field_0x1 = (int3)((ulong)uVar1 >> 8);
			(pWVar2.TestTip).value.x = (float)(int)((ulong)uVar1 >> 0x20);
			(pWVar2.TestTip).value.y = (float)(int)t.value._4_8_;
			(pWVar2.TestTip).value.z = (float)(int)((ulong)t.value._4_8_ >> 0x20);
			return;
		}
		ThrowNullReferenceException();
	}

	internal int <Test>b__3()
	{
		if (this.bb != null) {
			return this.bb._Presses_k__BackingField;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ButtonLabelSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 820
{
	// Fields
	public HoloPoke.Button b; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal int <HoloOpen>b__1()
	{
		if (this.b != null) {
			return this.b.presses;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct ButtonLabelSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 821
{
	// Fields
	public TabletUi ui; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class ButtonLabelSelfTest.<HoloOpen>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 822
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ButtonLabelSelfTest <>4__this; // 0x20
	private ButtonLabelSelfTest.<>c__DisplayClass25_0 <>8__1; // 0x28
	private AttachmentStation <st>5__2; // 0x30
	private StationUi <ui>5__3; // 0x38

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
		byte bVar1;
		uint uVar2;
		Il2CppType *handle;
		undefined8 uVar3;
		bool bVar4;
		System_Type_o *pSVar5;
		System_Reflection_FieldInfo_o *left;
		System_Reflection_FieldInfo_o *left_00;
		Il2CppObject *pIVar6;
		System_Collections_Generic_List_Renderer__o *labels;
		UnityEngine_Renderer_o *item;
		System_Action_Nullable_Vector3___o **ppSVar7;
		System_Func_int__o *__this_00;
		System_Collections_IEnumerator_o *pSVar8;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_StationUi_o *pWVar9;
		MethodInfo *in_x3;
		MethodInfo *pMVar10;
		MethodInfo *in_x5;
		int iVar11;
		Wardraft_CargoPlane_StationSequence_o *pWVar12;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar13;
		Wardraft_CargoPlane_HoloPoke_StaticFields *pWVar14;
		Wardraft_CargoPlane_StationZone_StaticFields *pWVar15;
		UnityEngine_Renderer_array *pUVar16;
		Wardraft_Dev_ButtonLabelSelfTest_o *__this_01;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar17;
		Wardraft_CargoPlane_StationUi_o **ppWVar18;
		Wardraft_CargoPlane_AttachmentStation_o *x;
		Wardraft_Dev_ButtonLabelSelfTest___c__DisplayClass25_0_o *pWVar19;
		Wardraft_CargoPlane_HoloPoke_Button_o **ppWVar20;
		UnityEngine_Object_o *x_00;
		System_Action_Nullable_Vector3___o *setTip;
		Wardraft_Dev_ButtonLabelSelfTest___c_o *pWVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		System_Nullable_Vector3__o SStack_80;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar19 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass25_0_TypeInfo,method);
			System_Object.ctor(pWVar19);
			this.__8__1 = pWVar19;
			func_0x026009b8(&this.__8__1,pWVar19);
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar17 = &this._st_5__2;
			*ppWVar17 = Wardraft_CargoPlane_AttachmentStation. _Instance_k__BackingField;
			func_0x026009b8(ppWVar17);
			x = *ppWVar17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			pWVar9 = 0x0;
			if (bVar4) {
				if (*ppWVar17 == null) goto code_r0x028f69c0;
				pWVar9 =  UnityEngine_Component.GetComponentInChildren<object>(*ppWVar17,true,  Method_UnityEngine_Component_GetComponentInChildren<StationUi>__);
			}
			ppWVar18 = &this._ui_5__3;
			*ppWVar18 = pWVar9;
			func_0x026009b8(ppWVar18);
			pWVar9 = *ppWVar18;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar9,null);
			if (!bVar4) {
				SStack_80._0_8_ = SStack_80._0_8_ & 0xffffffffffff0000;
				System_Nullable<bool>.ctor(&SStack_80,true, Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar3 = SStack_80._0_8_;
				pWVar15 = Wardraft_CargoPlane_StationZone_TypeInfo.static_fields;
				(pWVar15.TestOn).hasValue = SStack_80.hasValue;
				(pWVar15.TestOn).value = (bool)SStack_80._1_1_;
				SStack_80._0_8_ = uVar3;
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,1.5);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				this.__1__state = 1;
				return true;
			}
			if (__this_01 != null) {
				Wardraft_Dev_ButtonLabelSelfTest.Check(__this_01,false,"holo OPEN key: no attachment station UI",in_x3);
				return false;
			}
			goto code_r0x028f69c0;
		case 1:
			this.__1__state = -1;
			handle = Wardraft_CargoPlane_StationUi_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar5 == null) goto code_r0x028f69c0;
			left =  (*(pSVar5.klass.vtable)._87_unknown.methodPtr) (pSVar5,"openButton",0x34,(pSVar5.klass.vtable)._87_unknown.method);
			pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_CargoPlane_StationUi_var);
			if (pSVar5 == null) goto code_r0x028f69c0;
			pMVar10 = (pSVar5.klass.vtable)._87_unknown.method;
			left_00 =  (*(pSVar5.klass.vtable)._87_unknown.methodPtr)(pSVar5,"openText",0x34);
			pWVar19 = this.__8__1;
			bVar4 = System_Reflection_FieldInfo.op_Inequality(left,null);
			pWVar13 = 0x0;
			if (bVar4) {
				if (left == null) goto code_r0x028f69c0;
				pWVar13 =  (*(left.klass.vtable)._25_unknown.methodPtr) (left,this._ui_5__3,(left.klass.vtable)._25_unknown.method);
				if (pWVar13 == null) {
					pWVar13 = 0x0;
				}
				else if (pWVar13.klass != Wardraft_CargoPlane_HoloPoke_Button_TypeInfo) {
					pWVar13 = 0x0;
				}
			}
			if (pWVar19 == null) goto code_r0x028f69c0;
			ppWVar20 = &pWVar19.b;
			*ppWVar20 = pWVar13;
			func_0x026009b8(ppWVar20);
			bVar4 = System_Reflection_FieldInfo.op_Inequality(left_00,null);
			x_00 = 0x0;
			if (bVar4) {
				if (left_00 == null) goto code_r0x028f69c0;
				x_00 =  (*(left_00.klass.vtable)._25_unknown.methodPtr) (left_00,this._ui_5__3,(left_00.klass.vtable)._25_unknown.method);
				if (x_00 != null) {
					bVar1 = (TMPro_TMP_Text_TypeInfo._2).naturalAligment;
					if (bVar1 <= (x_00.klass._2).naturalAligment) {
						if ((x_00.klass._2).typeHierarchy[(ulong)bVar1 - 1] != TMPro_TMP_Text_TypeInfo) {
							x_00 = 0x0;
						}
						goto code_r0x028f675c;
					}
				}
				x_00 = 0x0;
			}
		code_r0x028f675c:
			if (this.__8__1 == null) goto code_r0x028f69c0;
			if (this.__8__1.b != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar4) {
					labels =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(labels, Method_System_Collections_Generic_List<Renderer>__ctor__);
					if ((x_00 != null) && (item =  UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<Renderer>__), pMVar10 = Method_System_Collections_Generic_List<Renderer>_Add__, labels != null)) {
						pUVar16 = labels._items;
						labels._version = labels._version + 1;
						if (pUVar16 == null) goto code_r0x028f69c0;
						uVar2 = labels._size;
						if (uVar2 < (uint)pUVar16.Length) {
							labels._size = uVar2 + 1;
							pUVar16[(int)uVar2] = item;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(labels,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
						}
						if ((Wardraft_Dev_ButtonLabelSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						setTip = Wardraft_Dev_ButtonLabelSelfTest_<>c.__9__25_0;
						if (setTip == null) {
							if ((Wardraft_Dev_ButtonLabelSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar21 = Wardraft_Dev_ButtonLabelSelfTest_<>c.__9;
							setTip =  func_0x02600c80(System_Action<Nullable<Vector3>>_TypeInfo);
							FUN_043245fc(setTip,pWVar21, Method_Wardraft_Dev_ButtonLabelSelfTest_<>c_<HoloOpen>b__25_0__,0);
							ppSVar7 = &Wardraft_Dev_ButtonLabelSelfTest_<>c.__9__25_0;
							*ppSVar7 = setTip;
							func_0x026009b8(ppSVar7,setTip);
						}
						pWVar19 = this.__8__1;
						if ((pWVar19 == null) || (pWVar13 = pWVar19.b, pWVar13 == null)) goto code_r0x028f69c0;
						UVar31 = pWVar13.center;
						UVar30 = pWVar13.normal;
						__this_00 = func_0x02600c80(System_Func<int>_TypeInfo);
						System_Func<int>.ctor(__this_00,pWVar19, (longlong) Method_Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass25_0_<HoloOpen>b__1__, 0x0);
						if (__this_01 == null) goto code_r0x028f69c0;
						pSVar8 = Wardraft_Dev_ButtonLabelSelfTest.Press(__this_01,setTip,UVar31,UVar30,labels,"holo OPEN / CLOSE key (attachment station)",__this_00, in_x5);
						this.__2__current = pSVar8;
						func_0x026009b8(&this.__2__current,pSVar8);
						iVar11 = 2;
						goto code_r0x028f663c;
					}
					goto code_r0x028f69c0;
				}
			}
			if (__this_01 != null) {
				Wardraft_Dev_ButtonLabelSelfTest.Check(__this_01,false,"holo OPEN key: fields not found",pMVar10);
		code_r0x028f67b4:
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar15 = Wardraft_CargoPlane_StationZone_TypeInfo.static_fields;
				(pWVar15.TestOn).hasValue = false;
				(pWVar15.TestOn).value = false;
				return false;
			}
		code_r0x028f69c0:
			ThrowNullReferenceException();
		case 2:
			this.__1__state = -1;
			pWVar14 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar14.TestTip).hasValue = false;
			*(undefined3 *)&(pWVar14.TestTip).field_0x1 = 0;
			(pWVar14.TestTip).value.x = 0.0;
			(pWVar14.TestTip).value.y = 0.0;
			(pWVar14.TestTip).value.z = 0.0;
			pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar6,0.6);
			this.__2__current = pIVar6;
			func_0x026009b8(&this.__2__current,pIVar6);
			this.__1__state = 3;
			return true;
		case 3:
			this.__1__state = -1;
			if ((this._st_5__2 == null) || (pWVar12 = this._st_5__2._Sequence_k__BackingField, pWVar12 == null)) goto code_r0x028f69c0;
			if (pWVar12._Phase_k__BackingField - 1U < 2) {
				if ((this.__8__1 != null) && (pWVar13 = this.__8__1.b, pWVar13 != null)) {
					uVar26 = (pWVar13.normal).x;
					uVar28 = (pWVar13.normal).y;
					uVar22 = (pWVar13.center).x;
					uVar24 = (pWVar13.center).y;
					SStack_80.hasValue = false;
					SStack_80._1_3_ = 0;
					SStack_80.value.x = 0.0;
					SStack_80.value.y = 0.0;
					SStack_80.value.z = 0.0;
					UVar30.x = (float)uVar22 + (float)uVar26 * 0.05;
					UVar30.z = (pWVar13.center).z + (pWVar13.normal).z * 0.05;
					UVar30.y = (float)uVar24 + (float)uVar28 * 0.05;
					System_Nullable<Vector3>.ctor(&SStack_80,UVar30,Method_System_Nullable<Vector3>__ctor__);
					pWVar14 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
					(pWVar14.TestTip).value.y = SStack_80.value.y;
					(pWVar14.TestTip).value.z = SStack_80.value.z;
					(pWVar14.TestTip).hasValue = SStack_80.hasValue;
					*(undefined3 *)&(pWVar14.TestTip).field_0x1 = SStack_80._1_3_;
					(pWVar14.TestTip).value.x = SStack_80.value.x;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 4;
					goto code_r0x028f663c;
				}
				goto code_r0x028f69c0;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar13 = this.__8__1.b, pWVar13 == null)) goto code_r0x028f69c0;
			uVar27 = (pWVar13.normal).x;
			uVar29 = (pWVar13.normal).y;
			uVar23 = (pWVar13.center).x;
			uVar25 = (pWVar13.center).y;
			SStack_80.hasValue = false;
			SStack_80._1_3_ = 0;
			SStack_80.value.x = 0.0;
			SStack_80.value.y = 0.0;
			SStack_80.value.z = 0.0;
			UVar31.x = (float)uVar23 + (float)uVar27 * -0.02;
			UVar31.z = (pWVar13.center).z - (pWVar13.normal).z * 0.02;
			UVar31.y = (float)uVar25 + (float)uVar29 * -0.02;
			System_Nullable<Vector3>.ctor(&SStack_80,UVar31,Method_System_Nullable<Vector3>__ctor__);
			pWVar14 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar14.TestTip).value.y = SStack_80.value.y;
			(pWVar14.TestTip).value.z = SStack_80.value.z;
			(pWVar14.TestTip).hasValue = SStack_80.hasValue;
			*(undefined3 *)&(pWVar14.TestTip).field_0x1 = SStack_80._1_3_;
			(pWVar14.TestTip).value.x = SStack_80.value.x;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 5;
			goto code_r0x028f663c;
		case 5:
			this.__1__state = -1;
			pWVar14 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar14.TestTip).hasValue = false;
			*(undefined3 *)&(pWVar14.TestTip).field_0x1 = 0;
			(pWVar14.TestTip).value.x = 0.0;
			(pWVar14.TestTip).value.y = 0.0;
			(pWVar14.TestTip).value.z = 0.0;
			break;
		case 6:
			this.__1__state = -1;
			goto code_r0x028f67b4;
		}
		pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
		UnityEngine_WaitForSeconds.ctor(pIVar6,1.2);
		this.__2__current = pIVar6;
		func_0x026009b8(&this.__2__current,pIVar6);
		iVar11 = 6;
		code_r0x028f663c:
		this.__1__state = iVar11;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ButtonLabelSelfTest_<HoloOpen>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class ButtonLabelSelfTest.<Press>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 823
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Func<int> presses; // 0x20
	public List<Renderer> labels; // 0x28
	public ButtonLabelSelfTest <>4__this; // 0x30
	public Vector3 axis; // 0x38
	public Action<Nullable<Vector3>> setTip; // 0x48
	public Vector3 face; // 0x50
	public string what; // 0x60
	private int <p0>5__2; // 0x68
	private int <rest>5__3; // 0x6C
	private int <worst>5__4; // 0x70
	private int <frames>5__5; // 0x74
	private List.Enumerator<float> <>7__wrap5; // 0x78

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
		if ((this.__1__state != 3) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		System_Collections_Generic_List_float__o *__this_00;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Single_array *pSVar13;
		System_Func_int__o *pSVar14;
		Wardraft_Dev_ButtonLabelSelfTest_o *__this_01;
		System_Action_Nullable_Vector3___o *pSVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o labelCentre;
		undefined1 auVar24 [16];
		int iStack_e0;
		int iStack_dc;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		undefined8 uStack_a0;
		Wardraft_Dev_ButtonLabelSelfTest__Press_d__23_o **ppWStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		Wardraft_Dev_ButtonLabelSelfTest__Press_d__23_o *pWStack_68;

		auVar24._8_8_ = method;
		auVar24._0_8_ = this;
		pWStack_68 = this;
		uVar10 = auVar24._8_8_;
		uVar9 = auVar24._0_8_;
		ppWStack_98 = &pWStack_68;
		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		uStack_a0 = 0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			pSVar14 = this.presses;
			this.__1__state = -1;
			if (pSVar14 == null) {
				ThrowNullReferenceException(uVar9,uVar10);
			}
			iVar4 = (*(code *)pSVar14.invoke_impl)(pSVar14.method_code,pSVar14.method);
			pWStack_68._p0_5__2 = iVar4;
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar9._0_4_ = (pUVar12.zeroVector).x;
			uVar9._4_4_ = (pUVar12.zeroVector).y;
			fVar18 = (pUVar12.zeroVector).z;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,pWStack_68.labels,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			SStack_90._index = SStack_c0._index;
			SStack_90._version = SStack_c0._version;
			SStack_90._list = SStack_c0._list;
			SStack_90._current = SStack_c0._current;
			while( true ) {
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__);
				fVar23 = (float)((ulong)uVar9 >> 0x20);
				if (!bVar3) break;
				UnityEngine_Renderer.get_bounds(&SStack_c0,SStack_90._current);
				uVar9 = CONCAT44(fVar23 + (float)((ulong)SStack_c0._list >> 0x20), (float)uVar9 + SUB84(SStack_c0._list,0));
				fVar18 = fVar18 + (float)SStack_c0._index;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			iVar4 = pWStack_68.labels._size;
			if (iVar4 < 2) {
				iVar4 = 1;
			}
			fVar17 = (float)iVar4;
			labelCentre.z = fVar18 / fVar17;
			labelCentre.x = (float)uVar9 / fVar17;
			labelCentre.y = fVar23 / fVar17;
			Wardraft_Dev_ButtonLabelSelfTest.Aim(__this_01,labelCentre,pWStack_68.axis,method_01);
			pSVar15 = pWStack_68.setTip;
			(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,0,0,pSVar15.method);
			pWStack_68.__2__current = 0x0;
			func_0x026009b8(&pWStack_68.__2__current,0);
			pWStack_68.__1__state = 1;
			return true;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
			goto code_r0x028f6fec;
		case 2:
			this.__1__state = -1;
			if (__this_01 == null) {
				ThrowNullReferenceException(uVar9,uVar10);
			}
			iVar4 = Wardraft_Dev_ButtonLabelSelfTest.LabelPixels(__this_01,this.labels,in_x2);
			pWStack_68._rest_5__3 = iVar4;
			pWStack_68._worst_5__4 = 0x7fffffff;
			pWStack_68._frames_5__5 = 0;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(__this_00,Method_System_Collections_Generic_List<float>__ctor__);
			fVar23 = 0.05;
			fVar18 = -0.03;
			do {
				pMVar11 = Method_System_Collections_Generic_List<float>_Add__;
				pSVar13 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar13.Length) {
					__this_00._size = uVar2 + 1;
					pSVar13[(int)uVar2] = fVar23;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(__this_00,fVar23, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
				}
				fVar23 = fVar23 + -0.003;
			} while (-0.03 < fVar23);
			iVar4 = 6;
			do {
				pMVar11 = Method_System_Collections_Generic_List<float>_Add__;
				pSVar13 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar13.Length) {
					__this_00._size = uVar2 + 1;
					pSVar13[(int)uVar2] = -0.03;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(__this_00,-0.03, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
				}
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
			do {
				pMVar11 = Method_System_Collections_Generic_List<float>_Add__;
				pSVar13 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar2 = __this_00._size;
				if (uVar2 < (uint)pSVar13.Length) {
					__this_00._size = uVar2 + 1;
					pSVar13[(int)uVar2] = fVar18;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(__this_00,fVar18, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
				}
				fVar18 = fVar18 + 0.004;
			} while (fVar18 < 0.05);
			System_Collections_Generic_List<float>.GetEnumerator(&SStack_d8,__this_00, Method_System_Collections_Generic_List<float>_GetEnumerator__);
			SStack_c0._index = SStack_d8._index;
			SStack_c0._version = SStack_d8._version;
			SStack_c0._current = SStack_d8._current;
			*(Il2CppObject **)&(pWStack_68.__7__wrap5)._current = SStack_d8._current;
			(pWStack_68.__7__wrap5)._index = SStack_d8._index;
			(pWStack_68.__7__wrap5)._version = SStack_d8._version;
			(pWStack_68.__7__wrap5)._list =  CONCAT44(SStack_d8._list._4_4_,(int)SStack_d8._list);
			func_0x026009b8(&pWStack_68.__7__wrap5,0);
			pWStack_68.__1__state = -3;
			break;
		case 3:
			this.__1__state = -3;
			if (__this_01 == null) {
				ThrowNullReferenceException(uVar9,uVar10);
			}
			iVar5 = Wardraft_Dev_ButtonLabelSelfTest.LabelPixels(__this_01,this.labels,in_x2);
			iVar4 = pWStack_68._worst_5__4;
			if (iVar5 <= pWStack_68._worst_5__4) {
				iVar4 = iVar5;
			}
			pWStack_68._worst_5__4 = iVar4;
			pWStack_68._frames_5__5 = pWStack_68._frames_5__5 + 1;
			break;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 5;
			goto code_r0x028f6fec;
		case 5:
			this.__1__state = -1;
			if (__this_01 == null) {
				ThrowNullReferenceException(uVar9,uVar10);
			}
			iVar5 = Wardraft_Dev_ButtonLabelSelfTest.LabelPixels(__this_01,this.labels,in_x2);
			pSVar14 = pWStack_68.presses;
			iVar4 = pWStack_68._rest_5__3;
			if (iVar5 <= pWStack_68._rest_5__3) {
				iVar4 = iVar5;
			}
			iVar6 = (*(code *)pSVar14.invoke_impl)(pSVar14.method_code,pSVar14.method);
			if (pWStack_68._rest_5__3 < 0x15) {
				bVar3 = false;
			}
			else {
				bVar3 = (float)iVar4 * 0.5 <= (float)pWStack_68._worst_5__4;
			}
			iVar1 = pWStack_68._p0_5__2;
			args = func_0x02600adc(object___TypeInfo,6);
			pSVar16 = pWStack_68.what;
			args[0] = pSVar16;
			func_0x026009b8(args.m_Items,pSVar16);
			SStack_c0._list =  CONCAT44(SStack_c0._list._4_4_,pWStack_68._frames_5__5);
			pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_c0);
			args[1] = pIVar8;
			func_0x026009b8(args.m_Items + 1,pIVar8);
			SStack_d8._list._0_4_ = pWStack_68._rest_5__3;
			pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_d8);
			args[2] = pIVar8;
			func_0x026009b8(args.m_Items + 2,pIVar8);
			iStack_dc = iVar5;
			pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_dc);
			args[3] = pIVar8;
			func_0x026009b8(args.m_Items + 3,pIVar8);
			iStack_e0 = pWStack_68._worst_5__4;
			pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_e0);
			args[4] = pIVar8;
			func_0x026009b8(args.m_Items + 4,pIVar8);
			pSVar16 = "{0}: label visible in every one of {1} press frames (rest {2} px, after {3} px, worst {4} px = {5:F0} % of the smaller)";
			if (iVar4 < 1) {
				fVar18 = 0.0;
			}
			else {
				fVar18 = ((float)pWStack_68._worst_5__4 * 100.0) / (float)iVar4;
			}
			SStack_c0._list = CONCAT44(SStack_c0._list._4_4_,fVar18);
			pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_c0);
			if (5 < (uint)args.Length) {
				args[5] = pIVar8;
				func_0x026009b8(args.m_Items + 5,pIVar8);
				pSVar16 = System_String.Format(pSVar16,args);
				Wardraft_Dev_ButtonLabelSelfTest.Check(__this_01,bVar3,pSVar16,in_x3);
				iVar6 = iVar6 - iVar1;
				pSVar16 = pWStack_68.what;
				SStack_d8._list._0_4_ = iVar6;
				pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_d8);
				pMVar11 = 0x0;
				pSVar16 = System_String.Format("{0}: the press still registers ({1})",pSVar16,pIVar8);
				Wardraft_Dev_ButtonLabelSelfTest.Check(__this_01,0 < iVar6,pSVar16,pMVar11);
				return false;
			}
			ThrowIndexOutOfRangeException();
		}
		bVar3 = System_Collections_Generic_List_Enumerator<float>.MoveNext(&pWStack_68.__7__wrap5,  Method_System_Collections_Generic_List_Enumerator<float>_MoveNext__);
		if (bVar3) {
			fVar18 = (pWStack_68.__7__wrap5)._current;
			pSVar15 = pWStack_68.setTip;
			uVar19 = (pWStack_68.face).x;
			uVar20 = (pWStack_68.face).y;
			uVar21 = (pWStack_68.axis).x;
			uVar22 = (pWStack_68.axis).y;
			SStack_c0._list = 0x0;
			SStack_c0._index = 0;
			SStack_c0._version = 0;
			value.x = (float)uVar19 + (float)uVar21 * fVar18;
			value.z = (pWStack_68.face).z + fVar18 * (pWStack_68.axis).z;
			value.y = (float)uVar20 + (float)uVar22 * fVar18;
			System_Nullable<Vector3>.ctor(&SStack_c0,value, Method_System_Nullable<Vector3>__ctor__);
			(*(code *)pSVar15.invoke_impl) (pSVar15.method_code,SStack_c0._list,SStack_c0._8_8_,pSVar15.method);
			pWStack_68.__2__current = 0x0;
			func_0x026009b8(&pWStack_68.__2__current,0);
			iVar4 = 3;
		}
		else {
			Wardraft_Dev_ButtonLabelSelfTest_<Press>d__23.<>m__Finally1(pWStack_68,method_00);
			pSVar15 = pWStack_68.setTip;
			(pWStack_68.__7__wrap5)._list = 0x0;
			(pWStack_68.__7__wrap5)._index = 0;
			(pWStack_68.__7__wrap5)._version = 0;
			*(undefined8 *)&(pWStack_68.__7__wrap5)._current = 0;
			(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,0,0,pSVar15.method);
			pWStack_68.__2__current = 0x0;
			func_0x026009b8(&pWStack_68.__2__current,0);
			iVar4 = 4;
		}
		code_r0x028f6fec:
		pWStack_68.__1__state = iVar4;
		return true;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ButtonLabelSelfTest_<Press>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class ButtonLabelSelfTest.<TabletTap>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 824
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ButtonLabelSelfTest <>4__this; // 0x20
	private ButtonLabelSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x28
	private int <rest>5__2; // 0x30
	private int <worst>5__3; // 0x34
	private int <f>5__4; // 0x38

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
		Wardraft_CargoPlane_TabletUi_o *pWVar1;
		uint uVar2;
		Il2CppType *pIVar3;
		Wardraft_CargoPlane_TabletUi_c *pWVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		System_Type_o *pSVar8;
		long lVar9;
		System_Type_o *right;
		Wardraft_CargoPlane_TabletUi_o *pWVar10;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *what;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		Wardraft_Dev_ButtonLabelSelfTest_o *__this_00;
		Wardraft_Dev_ButtonLabelSelfTest___c__DisplayClass26_0_o *pWVar11;
		Wardraft_CargoPlane_TabletDevice_o *x;
		UnityEngine_RenderTexture_o *x_00;
		long *plVar12;
		uint uVar13;
		int iStack_68;
		int iStack_64;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletDevice_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletDevice_TypeInfo,method);
			}
			x = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
			pWVar11 = &this.__8__1;
			pWVar11.ui = 0x0;
			func_0x026009b8(pWVar11,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(x,null);
			pIVar3 = Wardraft_CargoPlane_TabletDevice_var;
			if (bVar5) {
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
				if ((pSVar8 == null) || (lVar9 = (*(pSVar8.klass.vtable)._89_unknown.methodPtr) (pSVar8,0x34,(pSVar8.klass.vtable)._89_unknown.method), lVar9 == 0)) goto code_r0x028f7b80;
				uVar2 = *(uint *)(lVar9 + 0x18);
				if (0 < (int)uVar2) {
					uVar13 = 0;
					do {
						plVar12 = *(long **)(lVar9 + (long)(int)uVar13 * 8 + 0x20);
						if (plVar12 == (long *)0x0) goto code_r0x028f7b80;
						pSVar8 =  (**(code **)(*plVar12 + 0x248))(plVar12,*(undefined8 *)(*plVar12 + 0x250));
						pIVar3 = Wardraft_CargoPlane_TabletUi_var;
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(System_Type_TypeInfo);
						}
						right = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
						bVar5 = System_Type.op_Equality(pSVar8,right);
						if (bVar5) {
							pWVar10 =  (**(code **)(*plVar12 + 0x2c8))(plVar12,x,*(undefined8 *)(*plVar12 + 0x2d0));
							pWVar4 = Wardraft_CargoPlane_TabletUi_TypeInfo;
							if (pWVar10 == null) {
								pWVar10 = 0x0;
								pWVar11.ui = 0x0;
							}
							else {
								pWVar1 = pWVar10;
								if (pWVar10.klass != Wardraft_CargoPlane_TabletUi_TypeInfo) {
									pWVar1 = 0x0;
								}
								pWVar11.ui = pWVar1;
								if (pWVar10.klass != pWVar4) {
									pWVar10 = 0x0;
								}
							}
							func_0x026009b8(pWVar11,pWVar10);
						}
						uVar2 = *(uint *)(lVar9 + 0x18);
						uVar13 = uVar13 + 1;
					} while ((int)uVar13 < (int)uVar2);
				}
			}
			if (pWVar11.ui != null) {
				x_00 = pWVar11.ui.Rt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar5) {
					if (pWVar11.ui != null) {
						Wardraft_CargoPlane_TabletUi.MarkDirty(pWVar11.ui);
						if (pWVar11.ui != null) {
							Wardraft_CargoPlane_TabletUi.Tick(pWVar11.ui);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
					}
					goto code_r0x028f7b80;
				}
			}
			if (__this_00 == null) goto code_r0x028f7b80;
			bVar5 = false;
			what = "tablet: no TabletUi / render texture";
		code_r0x028f7b58:
			Wardraft_Dev_ButtonLabelSelfTest.Check(__this_00,bVar5,what,in_x3);
			return false;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
			}
			iVar6 = Wardraft_Dev_ButtonLabelSelfTest.<TabletTap>g__Text_26_0(&this.__8__1);
			pWVar10 = (this.__8__1).ui;
			this._rest_5__2 = iVar6;
			this._worst_5__3 = 0x7fffffff;
			if (pWVar10 == null) goto code_r0x028f7b80;
			Wardraft_CargoPlane_TabletUi.Tap(pWVar10,(UnityEngine_Vector2_o)0x430c000042f00000);
			pWVar10 = (this.__8__1).ui;
			this._f_5__4 = 0;
			if (pWVar10 == null) goto code_r0x028f7b80;
			break;
		case 2:
			this.__1__state = -1;
			iVar6 = this._worst_5__3;
			if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
			}
			iVar7 = Wardraft_Dev_ButtonLabelSelfTest.<TabletTap>g__Text_26_0(&this.__8__1);
			pWVar10 = (this.__8__1).ui;
			if (iVar7 <= iVar6) {
				iVar6 = iVar7;
			}
			iVar7 = this._f_5__4 + 1;
			this._worst_5__3 = iVar6;
			this._f_5__4 = iVar7;
			if (pWVar10 == null) goto code_r0x028f7b80;
			if (7 < iVar7) {
				Wardraft_CargoPlane_TabletUi.Release(pWVar10);
				this._f_5__4 = 0;
				goto code_r0x028f7a70;
			}
			break;
		case 3:
			this.__1__state = -1;
			iVar6 = this._worst_5__3;
			if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
			}
			iVar7 = Wardraft_Dev_ButtonLabelSelfTest.<TabletTap>g__Text_26_0(&this.__8__1);
			if (iVar7 <= iVar6) {
				iVar6 = iVar7;
			}
			iVar7 = this._f_5__4 + 1;
			this._worst_5__3 = iVar6;
			this._f_5__4 = iVar7;
			if (7 < iVar7) {
				iStack_64 = this._rest_5__2;
				if (iStack_64 < 0xc9) {
					bVar5 = false;
				}
				else {
					bVar5 = (float)iStack_64 * 0.5 <= (float)this._worst_5__3;
				}
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_64);
				iStack_68 = this._worst_5__3;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_68);
				in_x3 = 0x0;
				what = System_String.Format("tablet: the page text stays drawn through a tap + release (rest {0} px, worst {1} px)",arg0,arg1);
				if (__this_00 == null) goto code_r0x028f7b80;
				goto code_r0x028f7b58;
			}
		code_r0x028f7a70:
			pWVar10 = (this.__8__1).ui;
			if (pWVar10 == null) {
		code_r0x028f7b80:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_TabletUi.Tick(pWVar10);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 3;
			goto code_r0x028f7a94;
		}
		Wardraft_CargoPlane_TabletUi.Tick(pWVar10);
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar6 = 2;
		code_r0x028f7a94:
		this.__1__state = iVar6;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ButtonLabelSelfTest_<TabletTap>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class ButtonLabelSelfTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 825
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ButtonLabelSelfTest <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private GameObject <go>5__3; // 0x30
	private ConsoleButton[] <>7__wrap3; // 0x38
	private int <>7__wrap4; // 0x40
	private PlaneButton[] <>7__wrap5; // 0x48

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
		System_Object_array *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_RenderTexture_o *__this_01;
		UnityEngine_Texture2D_o *__this_02;
		System_Collections_IEnumerator_o *pSVar4;
		System_Text_StringBuilder_o *pSVar5;
		System_String_o *str0;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		Wardraft_CargoPlane_ConsoleButton_array **ppWVar8;
		Il2CppObject *pIVar9;
		UnityEngine_Transform_o *pUVar10;
		System_Collections_Generic_List_Renderer__o *pSVar11;
		Wardraft_CargoPlane_PlaneButton_array **ppWVar12;
		System_Action_Nullable_Vector3___o *pSVar13;
		System_Func_int__o *pSVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar15;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *in_x5;
		int iVar16;
		uint uVar17;
		Wardraft_CargoPlane_Shop_BundleStation_StaticFields *pWVar18;
		Wardraft_CargoPlane_ConsoleButton_array *pWVar19;
		Wardraft_CargoPlane_PlaneButton_array *pWVar20;
		UnityEngine_Object_o *obj;
		Wardraft_Dev_ButtonLabelSelfTest_o *__this_03;
		int *piVar21;
		UnityEngine_Camera_o **ppUVar22;
		UnityEngine_GameObject_o **ppUVar23;
		Il2CppClass *pIVar24;
		float fVar25;
		UnityEngine_Vector3_o face;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o face_00;
		System_Nullable_bool__o aSStack_84 [2];

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ButtonLabelSelfTest._Running_k__BackingField = true;
			if (__this_03 == null) goto code_r0x028f8948;
			__this_03.fails = 0;
			pSVar5 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar5,"=== Button label self-test (polish_1121) ===\n");
			__this_03.r = pSVar5;
			func_0x026009b8(&__this_03.r,pSVar5);
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar25 + 60.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"__ButtonLabelCam");
			ppUVar23 = &this._go_5__3;
			*ppUVar23 = __this_00;
			func_0x026009b8(ppUVar23,__this_00);
			if ((*ppUVar23 != null) && (pUVar3 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar23,  Method_UnityEngine_GameObject_AddComponent<Camera>__), __this_03 != null)) {
				ppUVar22 = &__this_03.cam;
				*ppUVar22 = pUVar3;
				func_0x026009b8(ppUVar22,pUVar3);
				if (*ppUVar22 != null) {
					UnityEngine_Behaviour.set_enabled(*ppUVar22,false);
					if (*ppUVar22 != null) {
						UnityEngine_Camera.set_fieldOfView(*ppUVar22,28.0);
						if (*ppUVar22 != null) {
							UnityEngine_Camera.set_nearClipPlane(*ppUVar22,0.01);
							if (*ppUVar22 != null) {
								UnityEngine_Camera.set_farClipPlane(*ppUVar22,5.0);
								if (*ppUVar22 != null) {
									UnityEngine_Camera.set_cullingMask(*ppUVar22,-0x48001001);
									__this_01 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
									UnityEngine_RenderTexture.ctor(__this_01,0x100,0x100,0x18,0);
									__this_03.rt = __this_01;
									func_0x026009b8(&__this_03.rt,__this_01);
									if (__this_03.cam != null) {
										UnityEngine_Camera.set_targetTexture(__this_03.cam,__this_03.rt);
										__this_02 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
										in_x5 = 0x0;
										UnityEngine_Texture2D.ctor(__this_02,0x100,0x100,4,false);
										__this_03.tex = __this_02;
										func_0x026009b8(&__this_03.tex,__this_02);
										aSStack_84[0].hasValue = false;
										aSStack_84[0].value = false;
										System_Nullable<bool>.ctor(aSStack_84,true, Method_System_Nullable<bool>__ctor__);
										if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_Shop_BundleStation.ForceNear = aSStack_84[0];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar19 =  UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ConsoleButton>__);
										this.__7__wrap3 = pWVar19;
										func_0x026009b8(&this.__7__wrap3,pWVar19);
										uVar17 = 0;
										this.__7__wrap4 = 0;
										while( true ) {
											ppWVar8 = &this.__7__wrap3;
											pWVar19 = *ppWVar8;
											if (pWVar19 == null) break;
											uVar1 = (uint)pWVar19.Length;
											if ((int)uVar1 <= (int)uVar17) {
												*ppWVar8 = 0x0;
												func_0x026009b8(ppWVar8,0);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar20 =  UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlaneButton>__);
												this.__7__wrap5 = pWVar20;
												func_0x026009b8(&this.__7__wrap5,pWVar20);
												uVar17 = 0;
												this.__7__wrap4 = 0;
												goto code_r0x028f876c;
											}
											if (uVar1 <= uVar17) goto code_r0x028f894c;
											pIVar24 = pWVar19[(int)uVar17];
											pIVar9 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_0_TypeInfo);
											System_Object.ctor(pIVar9);
											if (pIVar24 == null) break;
											pUVar10 = UnityEngine_Component.get_transform(pIVar24);
											pMVar15 = extraout_x1_00;
											if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo);
												pMVar15 = extraout_x1_01;
											}
											pSVar11 = Wardraft_Dev_ButtonLabelSelfTest.LabelsOf(pUVar10,pMVar15);
											if (pSVar11 == null) break;
											if (pSVar11._size != 0) {
												if (pIVar9 != null) {
													pIVar9[1].klass = pIVar24;
													func_0x026009b8(pIVar9 + 1,pIVar24);
													pUVar10 = UnityEngine_Component.get_transform(pIVar24);
													if (pUVar10 != null) {
														UVar26 = UnityEngine_Transform.get_forward(pUVar10);
														pUVar10 = UnityEngine_Component.get_transform(pIVar24);
														if (pUVar10 != null) {
															UVar27 = UnityEngine_Transform.get_position(pUVar10);
															fVar25 = *(float *)((long)&(pIVar24._1).byval_arg.data + 4);
															pSVar13 =  func_0x02600c80(System_Action<Nullable<Vector3>>_TypeInfo);
															FUN_043245fc(pSVar13,pIVar9, Method_Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_0_<Test>b__0__,0);
															pUVar10 = UnityEngine_Component.get_transform(pIVar24);
															if ((pUVar10 != null) && (pUVar10 = UnityEngine_Transform.get_parent(pUVar10), pUVar10 != null)) {
																pSVar7 = UnityEngine_Object.get_name(pUVar10);
																pSVar6 = UnityEngine_Object.get_name(pIVar24);
																pSVar7 = System_String.Concat("ConsoleButton ",pSVar7,"/",pSVar6);
																pSVar14 =  func_0x02600c80(System_Func<int>_TypeInfo);
																System_Func<int>.ctor(pSVar14,pIVar9, (longlong) Method_Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_0_<Test>b__1__,null);
																if (__this_03 != null) {
																	face.x = UVar27.x + UVar26.x * fVar25;
																	face.y = UVar27.y + UVar26.y * fVar25;
																	face.z = UVar27.z + UVar26.z * fVar25;
																	pSVar4 = Wardraft_Dev_ButtonLabelSelfTest.Press(__this_03,pSVar13,face,UVar26,pSVar11,pSVar7, pSVar14,in_x5);
																	this.__2__current = pSVar4;
																	func_0x026009b8(&this.__2__current,pSVar4);
																	iVar16 = 3;
																	goto code_r0x028f8914;
																}
															}
														}
													}
												}
												break;
											}
											if (__this_03 == null) break;
											pSVar5 = __this_03.r;
											pSVar7 = UnityEngine_Object.get_name(pIVar24);
											pSVar7 = System_String.Concat("  (skip ",pSVar7,": no label / icon)");
											if (pSVar5 == null) break;
											System_Text_StringBuilder.AppendLine(pSVar5,pSVar7);
		code_r0x028f84c8:
											uVar17 = this.__7__wrap4 + 1;
											this.__7__wrap4 = uVar17;
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x028f8948;
		case 3:
			this.__1__state = -1;
			goto code_r0x028f84c8;
		case 4:
			this.__1__state = -1;
			goto code_r0x028f8760;
		case 5:
			this.__1__state = -1;
			if (__this_03 == null) goto code_r0x028f8948;
			pSVar4 = Wardraft_Dev_ButtonLabelSelfTest.TabletTap(__this_03,method);
			this.__2__current = pSVar4;
			func_0x026009b8(&this.__2__current,pSVar4);
			iVar16 = 6;
			goto code_r0x028f8914;
		case 6:
			this.__1__state = -1;
			obj = this._go_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(obj);
			if ((__this_03 != null) && (__this_03.rt != null)) {
				UnityEngine_RenderTexture.Release(__this_03.rt);
				UnityEngine_Object.Destroy(__this_03.rt);
				UnityEngine_Object.Destroy(__this_03.tex);
				pSVar5 = __this_03.r;
				if (pSVar5 != null) {
					str0 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
					pSVar7 = "=== ";
					piVar21 = &__this_03.fails;
					pSVar6 = "PASS";
					if (*piVar21 != 0) {
						pSVar6 = System_Int32.ToString((int)piVar21);
						pSVar6 = System_String.Concat(pSVar6," FAIL");
					}
					pSVar7 = System_String.Concat(str0,pSVar7,pSVar6," ===\n");
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_ButtonLabelSelfTest._LastReport_k__BackingField = pSVar7;
					func_0x026009b8(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo.static_fields,pSVar7);
					iVar16 = *piVar21;
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_ButtonLabelSelfTest._Failures_k__BackingField = iVar16;
					System_IO_Directory.CreateDirectory("Logs");
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_IO_File.WriteAllText("Logs/button_label_selftest.txt", Wardraft_Dev_ButtonLabelSelfTest. _LastReport_k__BackingField);
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Dev_ButtonLabelSelfTest. _LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar7);
					if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo);
					}
					Wardraft_Dev_ButtonLabelSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
			goto code_r0x028f8948;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ConsoleButton>__);
		if (pSVar2 != null) {
			if ((pSVar2.Length != 0) || (fVar25 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar25)) {
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,2.0);
				this.__2__current = pIVar9;
				func_0x026009b8(&this.__2__current,pIVar9);
				iVar16 = 2;
		code_r0x028f8914:
				this.__1__state = iVar16;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
			}
			return true;
		}
		code_r0x028f8948:
		ThrowNullReferenceException();
		code_r0x028f876c:
		ppWVar12 = &this.__7__wrap5;
		pWVar20 = *ppWVar12;
		if (pWVar20 == null) goto code_r0x028f8948;
		uVar1 = (uint)pWVar20.Length;
		if ((int)uVar1 <= (int)uVar17) {
			*ppWVar12 = 0x0;
			func_0x026009b8(ppWVar12,0);
			pMVar15 = extraout_x1_04;
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_05;
			}
			pWVar18 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
			(pWVar18.ForceNear).hasValue = false;
			(pWVar18.ForceNear).value = false;
			if (__this_03 != null) {
				pSVar4 = Wardraft_Dev_ButtonLabelSelfTest.HoloOpen(__this_03,pMVar15);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar16 = 5;
				goto code_r0x028f8914;
			}
			goto code_r0x028f8948;
		}
		if (uVar1 <= uVar17) {
		code_r0x028f894c:
			ThrowIndexOutOfRangeException();
		}
		pIVar24 = pWVar20[(int)uVar17];
		pIVar9 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_1_TypeInfo);
		System_Object.ctor(pIVar9);
		if (pIVar24 == null) goto code_r0x028f8948;
		pUVar10 = UnityEngine_Component.get_transform(pIVar24);
		pMVar15 = extraout_x1_02;
		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo);
			pMVar15 = extraout_x1_03;
		}
		pSVar11 = Wardraft_Dev_ButtonLabelSelfTest.LabelsOf(pUVar10,pMVar15);
		if (pSVar11 == null) goto code_r0x028f8948;
		if (pSVar11._size != 0) {
			if (pIVar9 != null) {
				pIVar9[1].klass = pIVar24;
				func_0x026009b8(pIVar9 + 1,pIVar24);
				pUVar10 = UnityEngine_Component.get_transform(pIVar24);
				if (pUVar10 != null) {
					UVar26 = UnityEngine_Transform.get_forward(pUVar10);
					pUVar10 = UnityEngine_Component.get_transform(pIVar24);
					if (pUVar10 != null) {
						UVar27 = UnityEngine_Transform.get_position(pUVar10);
						fVar25 = *(float *)((long)&(pIVar24._1).byval_arg.data + 4);
						pSVar13 =  func_0x02600c80(System_Action<Nullable<Vector3>>_TypeInfo);
						FUN_043245fc(pSVar13,pIVar9, Method_Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_1_<Test>b__2__,0);
						pSVar7 = UnityEngine_Object.get_name(pIVar24);
						pSVar7 = System_String.Concat("PlaneButton ",pSVar7);
						pSVar14 = func_0x02600c80(System_Func<int>_TypeInfo);
						System_Func<int>.ctor(pSVar14,pIVar9, (longlong) Method_Wardraft_Dev_ButtonLabelSelfTest_<>c__DisplayClass24_1_<Test>b__3__, 0x0);
						if (__this_03 != null) {
							face_00.z = UVar27.z + UVar26.z * fVar25;
							face_00.y = UVar27.y + UVar26.y * fVar25;
							face_00.x = UVar27.x + UVar26.x * fVar25;
							pSVar4 = Wardraft_Dev_ButtonLabelSelfTest.Press(__this_03,pSVar13,face_00,UVar26,pSVar11,pSVar7,pSVar14,in_x5);
							this.__2__current = pSVar4;
							func_0x026009b8(&this.__2__current,pSVar4);
							iVar16 = 4;
							goto code_r0x028f8914;
						}
					}
				}
			}
			goto code_r0x028f8948;
		}
		if (__this_03 == null) goto code_r0x028f8948;
		pSVar5 = __this_03.r;
		pSVar7 = UnityEngine_Object.get_name(pIVar24);
		pSVar7 = System_String.Concat("  (skip ",pSVar7,": no label / icon)");
		if (pSVar5 == null) goto code_r0x028f8948;
		System_Text_StringBuilder.AppendLine(pSVar5,pSVar7);
		code_r0x028f8760:
		uVar17 = this.__7__wrap4 + 1;
		this.__7__wrap4 = uVar17;
		goto code_r0x028f876c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ButtonLabelSelfTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ButtonLabelSelfTest : MonoBehaviour // TypeDefIndex: 826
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
	private Camera cam; // 0x30
	private RenderTexture rt; // 0x38
	private Texture2D tex; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ButtonLabelSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ButtonLabelSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ButtonLabelSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ButtonLabelSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ButtonLabelSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ButtonLabelSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ButtonLabelSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ButtonLabelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ButtonLabelSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ButtonLabelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ButtonLabelSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ButtonLabelSelfTest.Test(this,method);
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

	private int LabelPixels(List<Renderer> labels)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		byte bVar5;
		byte bVar6;
		int iVar7;
		bool bVar8;
		UnityEngine_Color32_array *pUVar9;
		UnityEngine_Color32_array *pUVar10;
		System_Collections_Generic_List_Renderer__o *extraout_x1;
		System_Collections_Generic_List_Renderer__o *method_00;
		MethodInfo *method_01;
		ulong uVar11;
		int iVar12;
		ulong uVar13;
		byte *pbVar14;
		byte *pbVar15;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		method_00 = labels;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pUVar9 = Wardraft_Dev_ButtonLabelSelfTest.Grab(this,method_00);
		if (labels != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,labels,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), bVar8) {
				UnityEngine_Renderer.set_forceRenderingOff(SStack_80._current,true);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			pUVar10 = Wardraft_Dev_ButtonLabelSelfTest.Grab(this,method_01);
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,labels,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), bVar8) {
				UnityEngine_Renderer.set_forceRenderingOff(SStack_80._current,false);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			if (pUVar9 != null) {
				if ((int)pUVar9.Length < 1) {
					iVar12 = 0;
				}
				else {
					iVar12 = 0;
					uVar13 = 0;
					uVar11 = pUVar9.Length & 0xffffffff;
					pbVar14 = (byte *)((long)&pUVar10[0].rgba + 2);
					pbVar15 = (byte *)((long)&pUVar9[0].rgba + 2);
					do {
						if (uVar11 <= uVar13) {
		LAB_028f5398:
							ThrowIndexOutOfRangeException();
						}
						if (pUVar10 == null) goto LAB_028f53a4;
						if ((uint)pUVar10.Length <= uVar13) goto LAB_028f5398;
						bVar5 = pbVar15[-2];
						bVar6 = pbVar14[-2];
						iVar7 = (uint)bVar5 - (uint)bVar6;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = -iVar7;
						if (-1 < iVar7) {
							iVar1 = iVar7;
						}
						if (((uint)pUVar9.Length <= uVar13) || ((uint)pUVar10.Length <= uVar13)) goto LAB_028f5398;
						bVar5 = pbVar15[-1];
						bVar6 = pbVar14[-1];
						iVar7 = (uint)bVar5 - (uint)bVar6;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = -iVar7;
						if (-1 < iVar7) {
							iVar2 = iVar7;
						}
						if (((uint)pUVar9.Length <= uVar13) || ((uint)pUVar10.Length <= uVar13)) goto LAB_028f5398;
						bVar5 = *pbVar15;
						bVar6 = *pbVar14;
						iVar7 = (uint)bVar5 - (uint)bVar6;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar3 = -iVar7;
						if (-1 < iVar7) {
							iVar3 = iVar7;
						}
						uVar4 = (uint)pUVar9.Length;
						uVar11 = (ulong)uVar4;
						uVar13 = uVar13 + 1;
						pbVar14 = pbVar14 + 4;
						if (0x18 < (uint)(iVar2 + iVar1 + iVar3)) {
							iVar12 = iVar12 + 1;
						}
						pbVar15 = pbVar15 + 4;
					} while ((long)uVar13 < (long)(int)uVar4);
				}
				return iVar12;
			}
		}
		LAB_028f53a4:
		ThrowNullReferenceException();
	}

	private Color32[] Grab()
	{
		undefined1 auVar1 [16];
		int iVar2;
		int iVar3;
		UnityEngine_RenderTexture_o *pUVar4;
		UnityEngine_Color32_array *pUVar5;
		UnityEngine_Texture2D_o *pUVar6;

		if (this.cam != null) {
			UnityEngine_Camera.Render(this.cam);
			UnityEngine_RenderTexture.set_active(this.rt);
			pUVar4 = this.rt;
			if (pUVar4 != null) {
				pUVar6 = this.tex;
				iVar2 = (*(pUVar4.klass.vtable)._4_get_width.methodPtr) (pUVar4,(pUVar4.klass.vtable)._4_get_width.method);
				pUVar4 = this.rt;
				if (pUVar4 != null) {
					iVar3 = (*(pUVar4.klass.vtable)._6_get_height.methodPtr) (pUVar4,(pUVar4.klass.vtable)._6_get_height.method);
					if (pUVar6 != null) {
						auVar1._4_4_ = (float)iVar3;
						auVar1._0_4_ = (float)iVar2;
						auVar1._8_8_ = 0;
						UnityEngine_Texture2D.ReadPixels(pUVar6,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
						if (this.tex != null) {
							UnityEngine_Texture2D.Apply(this.tex,false);
							UnityEngine_RenderTexture.set_active(null);
							pUVar6 = this.tex;
							if (pUVar6 != null) {
								if (pcRam0000000005e1a858 == (code *)0x0) {
									pcRam0000000005e1a858 = (code *)func_0x026009d0(&UNK_011613ff /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */,0);
								}
								pUVar5 = (*pcRam0000000005e1a858)(pUVar6,0);
								return pUVar5;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Aim(Vector3 labelCentre, Vector3 axis)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Vector3_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o value;

		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		if (ABS(axis.z * (pUVar4.upVector).z + axis.x * (pUVar4.upVector).x + axis.y * (pUVar4.upVector).y) <= 0.9) {
			pUVar5 = &pUVar4.upVector;
			pUVar1 = &pUVar4.upVector;
			pUVar2 = &pUVar4.upVector;
		}
		else {
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e09133 = '\x01';
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			pUVar5 = &pUVar4.forwardVector;
			pUVar1 = &pUVar4.forwardVector;
			pUVar2 = &pUVar4.forwardVector;
		}
		if (this.cam != null) {
			fVar8 = pUVar2.z;
			fVar7 = pUVar1.y;
			fVar9 = pUVar5.x;
			pUVar3 = UnityEngine_Component.get_transform(this.cam);
			fVar9 = axis.x + fVar9 * 0.15;
			fVar7 = axis.y + fVar7 * 0.15;
			fVar8 = axis.z + fVar8 * 0.15;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = SQRT(fVar8 * fVar8 + fVar7 * fVar7 + fVar9 * fVar9);
			if (fVar6 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar4.zeroVector).x;
				fVar7 = (pUVar4.zeroVector).y;
				fVar8 = (pUVar4.zeroVector).z;
			}
			else {
				fVar9 = fVar9 / fVar6;
				fVar7 = fVar7 / fVar6;
				fVar8 = fVar8 / fVar6;
			}
			if (pUVar3 != null) {
				value.z = labelCentre.z + fVar8 * 0.32;
				value.y = labelCentre.y + fVar7 * 0.32;
				value.x = labelCentre.x + fVar9 * 0.32;
				UnityEngine_Transform.set_position(pUVar3,value);
				if ((this.cam != null) && (pUVar3 = UnityEngine_Component.get_transform(this.cam), pUVar3 != null)) {
					if (pcRam0000000005e1b398 == (code *)0x0) {
						pcRam0000000005e1b398 = (code *)func_0x026009d0(&UNK_0118ef60 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b398)(pUVar3,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static List<Renderer> LabelsOf(Transform button)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_Renderer__o *this;
		System_Object_array *pSVar4;
		System_String_o *pSVar5;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *x_00;
		MethodInfo *extraout_x1;
		UnityEngine_Renderer_array *pUVar6;
		UnityEngine_Object_o *__this_00;
		uint uVar7;

		this =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<Renderer>__ctor__);
		if ((button != null) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(button,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					__this_00 = pSVar4[(int)uVar7];
					if ((__this_00 == null) || (pSVar5 = UnityEngine_Object.get_name(__this_00), pSVar5 == null)) goto LAB_028f59ec;
					pSVar5 = System_String.ToLowerInvariant(pSVar5);
					x = UnityEngine_Component.get_transform(__this_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,button);
					if (bVar3) {
						if (pSVar5 == null) goto LAB_028f59ec;
						bVar3 = System_String.Contains(pSVar5,"label");
						if ((!bVar3) && (bVar3 = System_String.Contains(pSVar5,"icon"), !bVar3)) {
							x_00 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
							if (!bVar3) goto LAB_028f59bc;
						}
						pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
						if (this == null) goto LAB_028f59ec;
						pUVar6 = this._items;
						this._version = this._version + 1;
						if (pUVar6 == null) goto LAB_028f59ec;
						uVar1 = this._size;
						if (uVar1 < (uint)pUVar6.Length) {
							this._size = uVar1 + 1;
							pUVar6[(int)uVar1] = __this_00;
							func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_00);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(this,__this_00,*(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
		LAB_028f59bc:
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			return this;
		}
		LAB_028f59ec:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ButtonLabelSelfTest.<Press>d__23))]
	private IEnumerator Press(Action<Nullable<Vector3>> setTip, Vector3 face, Vector3 axis, List<Renderer> labels, string what, Func<int> presses)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<Press>d__23_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[3].klass = setTip;
		func_0x026009b8(__this_00 + 3,setTip);
		*(float *)&__this_00[3].monitor = face.x;
		*(float *)((long)&__this_00[3].monitor + 4) = face.y;
		*(float *)&__this_00[3].field_0x10 = face.z;
		*(float *)&__this_00[2].monitor = axis.x;
		*(float *)((long)&__this_00[2].monitor + 4) = axis.y;
		*(float *)&__this_00[2].field_0x10 = axis.z;
		*(System_Collections_Generic_List_Renderer__o **)&__this_00[1].field_0x10 = labels;
		func_0x026009b8(&__this_00[1].field_0x10,labels);
		__this_00[4].klass = what;
		func_0x026009b8(__this_00 + 4,what);
		__this_00[1].monitor = presses;
		func_0x026009b8(&__this_00[1].monitor,presses);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ButtonLabelSelfTest.<Test>d__24))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<Test>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ButtonLabelSelfTest.<HoloOpen>d__25))]
	private IEnumerator HoloOpen()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<HoloOpen>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ButtonLabelSelfTest.<TabletTap>d__26))]
	private IEnumerator TabletTap()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ButtonLabelSelfTest_<TabletTap>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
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
		Wardraft_Dev_ButtonLabelSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_ButtonLabelSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_ButtonLabelSelfTest_TypeInfo.static_fields;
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
	internal static int <TabletTap>g__Text|26_0(ref ButtonLabelSelfTest.<>c__DisplayClass26_0 )
	{
		uint uVar1;
		undefined1 auVar2 [16];
		int iVar3;
		int iVar4;
		UnityEngine_RenderTexture_o *value;
		long *plVar5;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color32_array *pUVar6;
		ulong uVar7;
		long lVar8;
		UnityEngine_Color32_o *pUVar9;

		value = UnityEngine_RenderTexture.get_active();
		if (*param_1 != 0) {
			UnityEngine_RenderTexture.set_active(*(UnityEngine_RenderTexture_o **)(*param_1 + 0x10));
			if ((*param_1 != 0) && (plVar5 = *(long **)(*param_1 + 0x10), plVar5 != (long *)0x0)) {
				iVar3 = (**(code **)(*plVar5 + 0x178))(plVar5,*(undefined8 *)(*plVar5 + 0x180));
				if ((*param_1 != 0) && (plVar5 = *(long **)(*param_1 + 0x10), plVar5 != (long *)0x0)) {
					iVar4 = (**(code **)(*plVar5 + 0x198))(plVar5,*(undefined8 *)(*plVar5 + 0x1a0));
					this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(this,iVar3,iVar4,4,false);
					if ((*param_1 != 0) && (plVar5 = *(long **)(*param_1 + 0x10), plVar5 != (long *)0x0)) {
						iVar3 = (**(code **)(*plVar5 + 0x178))(plVar5,*(undefined8 *)(*plVar5 + 0x180));
						if ((*param_1 != 0) && ((plVar5 = *(long **)(*param_1 + 0x10), plVar5 != (long *)0x0 && (iVar4 = (**(code **)(*plVar5 + 0x198))(plVar5,*(undefined8 *)(*plVar5 + 0x1a0)), this != null)))) {
							auVar2._4_4_ = (float)iVar4;
							auVar2._0_4_ = (float)iVar3;
							auVar2._8_8_ = 0;
							UnityEngine_Texture2D.ReadPixels(this,(UnityEngine_Rect_o)(auVar2 << 0x40),0,0);
							UnityEngine_Texture2D.Apply(this,false);
							UnityEngine_RenderTexture.set_active(value);
							pUVar6 = UnityEngine_Texture2D.GetPixels32(this);
							if (pUVar6 != null) {
								uVar1 = (uint)pUVar6.Length;
								uVar7 = (ulong)uVar1;
								if ((long)(uVar7 << 0x20) < 1) {
									iVar3 = 0;
								}
								else {
									iVar3 = 0;
									lVar8 = (long)(int)uVar1;
									pUVar9 = pUVar6.m_Items;
									do {
										uVar1 = pUVar9.rgba;
										lVar8 = lVar8 + -1;
										uVar7 = uVar7 - 1;
										iVar3 = iVar3 + (uint)(0xaa < (uVar1 >> 0x10 & 0xff) && (0xaa < (uVar1 & 0xff) && 0xaa < (uVar1 >> 8 & 0xff)));
										pUVar9 = &pUVar9.r;
									} while (lVar8 != 0);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(this);
								return iVar3;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

