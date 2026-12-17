// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HandRelease1130SelfTest.<>c // TypeDefIndex: 1048
{
	// Fields
	public static readonly HandRelease1130SelfTest.<>c <>9; // 0x0
	public static Func<Zipline, bool> <>9__17_0; // 0x8
	public static Func<ItemPrefabLibrary.Entry, bool> <>9__22_0; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandRelease1130SelfTest___c_o *this;
		Wardraft_Dev_HandRelease1130SelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HandRelease1130SelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__17_0(Zipline z)
	{
		bool bVar1;
		float fVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(z,null);
		if (bVar1) {
			fVar2 = Wardraft_Maps_Zipline.get_Length(z);
			bVar1 = 10.0 < fVar2;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	internal bool <SpawnGun>b__22_0(ItemPrefabLibrary.Entry e)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (e == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = e.key;
		if (pSVar4 == "Glock") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Glock" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Glock"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Glock"._firstChar;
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
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HandRelease1130SelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 1049
{
	// Fields
	public Grabbable gun; // 0x10
	public Rigidbody rb; // 0x18
	public Vector3 snapTo; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__1()
	{
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Object_o *x;
		bool bVar1;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;

		__this_00 = this.gun;
		x = this.rb;
		fVar5 = (this.snapTo).x;
		fVar3 = (this.snapTo).y;
		fVar4 = (this.snapTo).z;
		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (__this_00 == null) goto LAB_029a4490;
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
				if (!bVar1) {
					if (x == null) goto LAB_029a4490;
					UnityEngine_Rigidbody.set_isKinematic(x,true);
					UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
				}
			}
			else if (__this_00 == null) goto LAB_029a4490;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
			if (!bVar1) {
				pUVar2 = __this_00.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					pUVar2 = __this_00.snapPoint;
				}
				else {
					pUVar2 = UnityEngine_Component.get_transform(__this_00);
				}
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				if (__this_01 != null) {
					UVar6 = UnityEngine_Transform.get_position(__this_01);
					if (pUVar2 != null) {
						UVar7 = UnityEngine_Transform.get_position(pUVar2);
						value.x = UVar6.x + (fVar5 - UVar7.x);
						value.y = UVar6.y + (fVar3 - UVar7.y);
						value.z = UVar6.z + (fVar4 - UVar7.z);
						UnityEngine_Transform.set_position(__this_01,value);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pcRam0000000005e1c340 == (code *)0x0) {
							pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
						}
						(*pcRam0000000005e1c340)();
						return;
					}
				}
		LAB_029a4490:
				ThrowNullReferenceException();
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HandRelease1130SelfTest.<Finish>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1050
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandRelease1130SelfTest <>4__this; // 0x20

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
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Text_StringBuilder_o *pSVar3;
		Wardraft_Dev_HandRelease1130SelfTest_o *pWVar4;

		if (this.__1__state == 0) {
			pWVar4 = this.__4__this;
			this.__1__state = -1;
			if (pWVar4 != null) {
				iVar1 = pWVar4.fails;
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
				}
				Wardraft_Dev_HandRelease1130SelfTest._Failures_k__BackingField = iVar1;
				pSVar3 = pWVar4.r;
				pSVar2 = "ALL PASSED";
				if (pWVar4.fails != 0) {
					pSVar2 = System_Int32.ToString((int)&pWVar4.fails);
					pSVar2 = System_String.Concat(pSVar2," FAILED");
				}
				if (pSVar3 != null) {
					System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
					pSVar3 = pWVar4.r;
					if (pSVar3 != null) {
						pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HandRelease1130SelfTest._LastReport_k__BackingField = pSVar2;
						func_0x026009b8(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo.static_fields,pSVar2);
						System_IO_Directory.CreateDirectory("Logs");
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText("Logs/hand_release_1130.txt", Wardraft_Dev_HandRelease1130SelfTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = Wardraft_Dev_HandRelease1130SelfTest. _LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar2);
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HandRelease1130SelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandRelease1130SelfTest_<Finish>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class HandRelease1130SelfTest.<Press>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1051
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public Player loco; // 0x28
	public Vector3 palm; // 0x30
	public Action each; // 0x40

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
		GorillaLocomotion_Player_o *pGVar1;
		UnityEngine_Vector3_o UVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		System_Action_o *pSVar4;
		int iVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;

		bVar3 = false;
		iVar5 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar6 = this.h;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar6,0.0,method);
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(this.loco,this.h,this.palm,in_x2);
			pSVar4 = this.each;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			iVar5 = 1;
			break;
		case 1:
			this.__1__state = -1;
			pWVar6 = this.h;
			pGVar1 = this.loco;
			UVar2 = this.palm;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar1,pWVar6,UVar2,in_x2);
			pSVar4 = this.each;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			iVar5 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar6 = this.h;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar6,1.0,method);
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(this.loco,this.h,this.palm,in_x2);
			pSVar4 = this.each;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			iVar5 = 3;
			break;
		case 3:
			this.__1__state = -1;
			pWVar6 = this.h;
			pGVar1 = this.loco;
			UVar2 = this.palm;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar1,pWVar6,UVar2,in_x2);
			pSVar4 = this.each;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			iVar5 = 4;
			break;
		case 4:
			goto code_r0x029a51c0;
		default:
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		bVar3 = true;
		code_r0x029a51c0:
		this.__1__state = iVar5;
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandRelease1130SelfTest_<Press>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class HandRelease1130SelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1052
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandRelease1130SelfTest <>4__this; // 0x20
	private HandRelease1130SelfTest.<>c__DisplayClass17_0 <>8__1; // 0x28
	private Player <loco>5__2; // 0x30
	private HandGrabber <hr>5__3; // 0x38
	private HandGrabber <hl>5__4; // 0x40
	private Nullable<HandGrabber.SimulatedInput> <keepR>5__5; // 0x48
	private Nullable<HandGrabber.SimulatedInput> <keepL>5__6; // 0x60
	private Transform <ctrl>5__7; // 0x78
	private Behaviour[] <tracking>5__8; // 0x80
	private bool[] <was>5__9; // 0x88
	private Vector3 <ctrlLocal>5__10; // 0x90
	private Quaternion <ctrlRot>5__11; // 0x9C
	private Vector3 <headStart>5__12; // 0xAC
	private float <yawStart>5__13; // 0xB8
	private NetworkDemoDriver[] <demo>5__14; // 0xC0
	private bool[] <demoWas>5__15; // 0xC8
	private Grabbable <g>5__16; // 0xD0
	private ZiplineRider <rider>5__17; // 0xD8
	private int <bad>5__18; // 0xE0
	private int <total>5__19; // 0xE4
	private string <firstBad>5__20; // 0xE8
	private Vector3 <floorAt>5__21; // 0xF0
	private bool <touching>5__22; // 0xFC
	private int[] <>7__wrap22; // 0x100
	private int <>7__wrap23; // 0x108
	private int <hold>5__25; // 0x10C
	private int[] <>7__wrap25; // 0x110
	private int <>7__wrap26; // 0x118
	private int <open>5__28; // 0x11C
	private int <rep>5__29; // 0x120
	private bool <held>5__30; // 0x124
	private int <i>5__31; // 0x128
	private float <gv>5__32; // 0x12C
	private ZiplineSettings <st>5__33; // 0x130
	private Vector3 <n>5__34; // 0x138
	private Vector3 <palm>5__35; // 0x144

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
		undefined2 uVar1;
		bool bVar2;
		undefined3 uVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Dev_HandRelease1130SelfTest_o *__this_00;
		System_Text_StringBuilder_o *__this_01;
		MethodInfo *method_00;
		Wardraft_Dev_HandRelease1130SelfTest_c *method_01;
		Il2CppObject *pIVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		UnityEngine_Rigidbody_o *pUVar9;
		System_Action_o *__this_02;
		Wardraft_Dev_HandRelease1130SelfTest_o *__this_03;
		System_Object_array *args;
		long lVar10;
		System_Func_Zipline__bool__o **ppSVar11;
		Wardraft_Maps_Zipline_o *__this_04;
		System_Collections_IEnumerator_o *pSVar12;
		Wardraft_Maps_ZiplineSettings_o *pWVar13;
		UnityEngine_Behaviour_o *pUVar14;
		UnityEngine_SphereCollider_o *pUVar15;
		UnityEngine_Component_o *pUVar16;
		undefined8 uVar17;
		System_String_o *arg2;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *extraout_x1_35;
		MethodInfo *extraout_x1_36;
		MethodInfo *extraout_x1_37;
		MethodInfo *extraout_x1_38;
		MethodInfo *extraout_x1_39;
		MethodInfo *extraout_x1_40;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_41;
		MethodInfo *extraout_x1_42;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_43;
		MethodInfo *extraout_x1_44;
		MethodInfo *method_05;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		MethodInfo *in_x4;
		undefined1 uVar19;
		int iVar20;
		uint uVar21;
		Wardraft_Dev_HandRelease1130SelfTest___c__DisplayClass17_0_o *pWVar22;
		UnityEngine_Behaviour_array *pUVar23;
		Wardraft_Interaction_HandGrabber_o *pWVar24;
		Wardraft_Dev_NetworkDemoDriver_array *pWVar25;
		UnityEngine_Vector3_StaticFields *pUVar26;
		Wardraft_Interaction_HandGrabber_o *pWVar27;
		System_Boolean_array *pSVar28;
		UnityEngine_Vector2_o UVar29;
		System_Int32_array *pSVar30;
		Wardraft_Dev_HandRelease1130SelfTest_o *__this_05;
		Wardraft_Interaction_Grabbable_o **ppWVar31;
		Wardraft_Interaction_Grabbable_o *pWVar32;
		UnityEngine_Transform_o **ppUVar33;
		Wardraft_Dev_NetworkDemoDriver_array **ppWVar34;
		GorillaLocomotion_Player_o **ppGVar35;
		GorillaLocomotion_Player_o *pGVar36;
		System_String_o **ppSVar37;
		Wardraft_Maps_ZiplineRider_o **ppWVar38;
		UnityEngine_Object_o *pUVar39;
		Wardraft_Dev_NetworkDemoDriver_o *x;
		UnityEngine_Behaviour_array **ppUVar40;
		uint uVar41;
		Wardraft_Network_FusionSession_o *x_00;
		System_Collections_Generic_List_Zipline__o *pSVar42;
		System_Boolean_array **ppSVar43;
		UnityEngine_Transform_o *pUVar44;
		System_Func_Zipline__bool__o *__this_06;
		Wardraft_Maps_ZiplineRider_o *pWVar45;
		ulong uVar46;
		byte bVar47;
		Wardraft_Interaction_Grabbable_o *pWVar48;
		Wardraft_Dev_HandRelease1130SelfTest___c_o *object;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined8 in_d1;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		float fVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined8 in_d2;
		undefined4 uVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		undefined4 uVar66;
		undefined4 uVar67;
		float fVar68;
		undefined4 uVar69;
		float fVar70;
		undefined4 uVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		undefined8 uVar71;
		undefined4 uVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		float fVar80;
		undefined4 uVar81;
		float fVar82;
		undefined4 uVar83;
		undefined4 uVar84;
		UnityEngine_Vector3_o palm;
		UnityEngine_Vector3_o palm_00;
		UnityEngine_Vector3_o palm_01;
		UnityEngine_Vector3_o palm_02;
		UnityEngine_Vector3_o UVar85;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Quaternion_o UVar86;
		undefined1 auVar87 [16];
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		UnityEngine_Vector2_o UStack_c0;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		UnityEngine_Vector2_o UStack_a0;
		byte abStack_98 [4];
		undefined1 auStack_94 [4];

		auVar87._8_8_ = method;
		auVar87._0_8_ = this;
		pMVar18 = auVar87._8_8_;
		__this_00 = auVar87._0_8_;
		if (0x26 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandRelease1130SelfTest._Running_k__BackingField = true;
			if (__this_05 == null) goto code_r0x029a6fa0;
			__this_05.fails = 0;
			__this_01 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_01,"=== v39 hands: grip release always frees the hand; zipline grab only near the cable ===\n");
			__this_05.r = __this_01;
			func_0x026009b8(&__this_05.r,__this_01);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
			ppGVar35 = &this._loco_5__2;
			*ppGVar35 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar35);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
			pWVar24 = 0x0;
			if (bVar5) {
				if (x_00 == null) goto code_r0x029a6fa0;
				pUVar44 = x_00.RightHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar44,null);
				pWVar24 = 0x0;
				if (bVar5) {
					if (x_00.RightHand == null) goto code_r0x029a6fa0;
					pWVar24 =  UnityEngine_Component.GetComponent<object>(x_00.RightHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
				}
			}
			this._hr_5__3 = pWVar24;
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
			pWVar24 = 0x0;
			if (bVar5) {
				if (x_00 == null) goto code_r0x029a6fa0;
				pUVar44 = x_00.LeftHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar44,null);
				pWVar24 = 0x0;
				if (bVar5) {
					if (x_00.LeftHand == null) goto code_r0x029a6fa0;
					pWVar24 =  UnityEngine_Component.GetComponent<object>(x_00.LeftHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
				}
			}
			this._hl_5__4 = pWVar24;
			func_0x026009b8(&this._hl_5__4);
			pGVar36 = this._loco_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pGVar36,null);
			if (bVar5) {
		code_r0x029a57a0:
				Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,false,"needs the gtag rig + both HandGrabbers",in_x3);
				pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Finish(__this_05,method_02);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				this.__1__state = 1;
				return true;
			}
			pWVar24 = this._hr_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar24,null);
			if (bVar5) goto code_r0x029a57a0;
			pWVar24 = this._hl_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar24,null);
			if (bVar5) goto code_r0x029a57a0;
			pWVar24 = this._hr_5__3;
			if (pWVar24 == null) goto code_r0x029a6fa0;
			bVar5 = (pWVar24._Simulated_k__BackingField).value.primary;
			bVar4 = (pWVar24._Simulated_k__BackingField).value.secondary;
			uVar1 = *(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa;
			bVar2 = (pWVar24._Simulated_k__BackingField).hasValue;
			uVar3 = *(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1;
			fVar80 = (pWVar24._Simulated_k__BackingField).value.grip;
			UVar29 = (pWVar24._Simulated_k__BackingField).value.stick;
			pWVar27 = this._hl_5__4;
			(this._keepR_5__5).value.trigger = (pWVar24._Simulated_k__BackingField).value.trigger;
			(this._keepR_5__5).value.primary = bVar5;
			(this._keepR_5__5).value.secondary = bVar4;
			*(undefined2 *)&(this._keepR_5__5).value.field_0xa = uVar1;
			(this._keepR_5__5).hasValue = bVar2;
			*(undefined3 *)&(this._keepR_5__5).field_0x1 = uVar3;
			(this._keepR_5__5).value.grip = fVar80;
			(this._keepR_5__5).value.stick = UVar29;
			if (pWVar27 == null) goto code_r0x029a6fa0;
			bVar5 = (pWVar27._Simulated_k__BackingField).value.primary;
			bVar4 = (pWVar27._Simulated_k__BackingField).value.secondary;
			uVar1 = *(undefined2 *)&(pWVar27._Simulated_k__BackingField).value.field_0xa;
			bVar2 = (pWVar27._Simulated_k__BackingField).hasValue;
			uVar3 = *(undefined3 *)&(pWVar27._Simulated_k__BackingField).field_0x1;
			fVar80 = (pWVar27._Simulated_k__BackingField).value.grip;
			UVar29 = (pWVar27._Simulated_k__BackingField).value.stick;
			pGVar36 = this._loco_5__2;
			(this._keepL_5__6).value.trigger = (pWVar27._Simulated_k__BackingField).value.trigger;
			(this._keepL_5__6).value.primary = bVar5;
			(this._keepL_5__6).value.secondary = bVar4;
			*(undefined2 *)&(this._keepL_5__6).value.field_0xa = uVar1;
			(this._keepL_5__6).hasValue = bVar2;
			*(undefined3 *)&(this._keepL_5__6).field_0x1 = uVar3;
			(this._keepL_5__6).value.grip = fVar80;
			(this._keepL_5__6).value.stick = UVar29;
			if (pGVar36 == null) goto code_r0x029a6fa0;
			ppUVar33 = &this._ctrl_5__7;
			*ppUVar33 = pGVar36.rightHandTransform;
			func_0x026009b8(ppUVar33);
			pUVar23 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,4);
			if ((*ppUVar33 == null) || (pUVar14 = FUN_05461088(*ppUVar33,"XRController",0), pUVar23 == null)) goto code_r0x029a6fa0;
			if (pUVar14 == null) {
		code_r0x029a73d0:
				pUVar14 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar14.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar14,(((pUVar23.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
				if ((byte)pUVar14.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029a73d0;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar14 = 0x0;
				}
			}
			if ((int)pUVar23.Length == 0) goto code_r0x029a7b24;
			pUVar23[0] = pUVar14;
			func_0x026009b8();
			if (*ppUVar33 == null) goto code_r0x029a6fa0;
			pUVar14 = FUN_05461088(*ppUVar33,"ActionBasedController",0);
			if (pUVar14 == null) {
		code_r0x029a747c:
				pUVar14 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar14.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar14,(((pUVar23.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
				if ((byte)pUVar14.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029a747c;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar14 = 0x0;
				}
			}
			if ((uint)pUVar23.Length < 2) goto code_r0x029a7b24;
			pUVar23[1] = pUVar14;
			func_0x026009b8();
			if (*ppUVar33 == null) goto code_r0x029a6fa0;
			pUVar14 = FUN_05461088(*ppUVar33,"TrackedPoseDriver",0);
			if (pUVar14 == null) {
		code_r0x029a752c:
				pUVar14 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar14.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar14,(((pUVar23.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
				if ((byte)pUVar14.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029a752c;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar14 = 0x0;
				}
			}
			if ((uint)pUVar23.Length < 3) goto code_r0x029a7b24;
			pUVar23[2] = pUVar14;
			func_0x026009b8();
			if ((*ppGVar35 == null) || (pUVar15 = (*ppGVar35).headCollider, pUVar15 == null)) goto code_r0x029a6fa0;
			pUVar14 = FUN_05461088(pUVar15,"TrackedPoseDriver",0);
			if (pUVar14 == null) {
		code_r0x029a75dc:
				pUVar14 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar14.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar14,(((pUVar23.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
				if ((byte)pUVar14.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029a75dc;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar14.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar14 = 0x0;
				}
			}
			if (3 < (uint)pUVar23.Length) {
				pUVar23[3] = pUVar14;
				func_0x026009b8();
				ppUVar40 = &this._tracking_5__8;
				*ppUVar40 = pUVar23;
				func_0x026009b8(ppUVar40,pUVar23);
				if (*ppUVar40 != null) {
					pSVar28 =  func_0x02600adc(bool_.TypeInfo,(int)(*ppUVar40).Length);
					ppSVar43 = &this._was_5__9;
					*ppSVar43 = pSVar28;
					func_0x026009b8(ppSVar43,pSVar28);
					pUVar23 = this._tracking_5__8;
					if (pUVar23 != null) {
						uVar46 = 0;
						do {
							uVar65 = (undefined4)((ulong)in_d2 >> 0x20);
							uVar55 = (undefined4)((ulong)in_d1 >> 0x20);
							uVar21 = (uint)pUVar23.Length;
							if ((long)(int)uVar21 <= (long)uVar46) {
								if (*ppUVar33 != null) {
									UVar85 = UnityEngine_Transform.get_localPosition(*ppUVar33);
									pUVar44 = this._ctrl_5__7;
									(this._ctrlLocal_5__10).x = UVar85.x;
									(this._ctrlLocal_5__10).y = UVar85.y;
									(this._ctrlLocal_5__10).z = UVar85.z;
									if (pUVar44 != null) {
										UVar86 = UnityEngine_Transform.get_localRotation(pUVar44);
										pGVar36 = this._loco_5__2;
										(this._ctrlRot_5__11).x = UVar86.x;
										(this._ctrlRot_5__11).y = UVar86.y;
										(this._ctrlRot_5__11).z = UVar86.z;
										(this._ctrlRot_5__11).w = UVar86.w;
										if (((pGVar36 != null) && (pUVar16 = pGVar36.headCollider, pUVar16 != null)) && (pUVar44 = UnityEngine_Component.get_transform(pUVar16), pUVar44 != null)) {
											UVar85 = UnityEngine_Transform.get_position(pUVar44);
											pGVar36 = this._loco_5__2;
											(this._headStart_5__12).x = UVar85.x;
											(this._headStart_5__12).y = UVar85.y;
											(this._headStart_5__12).z = UVar85.z;
											if (((pGVar36 != null) && (pUVar16 = pGVar36.headCollider, pUVar16 != null)) && (pUVar44 = UnityEngine_Component.get_transform(pUVar16), pUVar44 != null)) {
												UVar85 = UnityEngine_Transform.get_eulerAngles(pUVar44);
												this._yawStart_5__13 = UVar85.y;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UVar85.x,CONCAT44(uVar55,UVar85.y),CONCAT44(uVar65,UVar85.z));
												}
												pWVar25 =  UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<NetworkDemoDriver>__);
												ppWVar34 = &this._demo_5__14;
												*ppWVar34 = pWVar25;
												func_0x026009b8(ppWVar34,pWVar25);
												if (*ppWVar34 != null) {
													pSVar28 =  func_0x02600adc(bool_.TypeInfo,(int)(*ppWVar34).Length);
													ppSVar43 = &this._demoWas_5__15;
													*ppSVar43 = pSVar28;
													func_0x026009b8(ppSVar43,pSVar28);
													pWVar25 = this._demo_5__14;
													if (pWVar25 != null) {
														lVar10 = 0;
														pMVar18 = extraout_x1_38;
														goto code_r0x029a7810;
													}
												}
											}
										}
									}
								}
								break;
							}
							if (uVar21 <= uVar46) goto code_r0x029a7b24;
							pUVar39 = pUVar23[uVar46];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar39,null);
							if (bVar5) {
								pUVar23 = *ppUVar40;
								if (pUVar23 == null) break;
								if ((uint)pUVar23.Length <= uVar46) goto code_r0x029a7b24;
								if (pUVar23[uVar46] == null) break;
								pSVar28 = *ppSVar43;
								bVar5 = UnityEngine_Behaviour.get_enabled(pUVar23[uVar46]);
								if (pSVar28 == null) break;
								if ((uint)pSVar28.Length <= uVar46) goto code_r0x029a7b24;
								pSVar28[uVar46] = bVar5;
								pUVar23 = *ppUVar40;
								if (pUVar23 == null) break;
								if ((uint)pUVar23.Length <= uVar46) goto code_r0x029a7b24;
								if (pUVar23[uVar46] == null) break;
								UnityEngine_Behaviour.set_enabled(pUVar23[uVar46],false);
							}
							pUVar23 = *ppUVar40;
							uVar46 = uVar46 + 1;
						} while (pUVar23 != null);
					}
				}
				goto code_r0x029a6fa0;
			}
			goto code_r0x029a7b24;
		default:
			this.__1__state = -1;
			return false;
		case 2:
			this.__1__state = -1;
			pGVar36 = this._loco_5__2;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1;
			}
			UVar85 = Wardraft_Dev_HandRelease1130SelfTest.PalmFront(pGVar36,pMVar18);
			pWVar32 = Wardraft_Dev_HandRelease1130SelfTest.SpawnGun(UVar85,method_00);
			this._g_5__16 = pWVar32;
			func_0x026009b8();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 3;
			break;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 4;
			break;
		case 4:
			this.__1__state = -1;
			pWVar32 = this._g_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar32,null);
			if (!bVar5) {
				this._bad_5__18 = 0;
				this._total_5__19 = 0;
				this._firstBad_5__20 = "";
				func_0x026009b8(&this._firstBad_5__20);
				pSVar30 = func_0x02600adc(int___TypeInfo,4);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar30, _Field_<PrivateImplementationDetails>_58B6F54D4C78DE87CAB8D4524573E4AE7E095DB4C75B0A5C047F2CD50CBECAD9);
				this.__7__wrap22 = pSVar30;
				func_0x026009b8(&this.__7__wrap22,pSVar30);
				uVar21 = 0;
				this.__7__wrap23 = 0;
				while (pSVar30 = this.__7__wrap22, pSVar30 != null) {
					uVar41 = (uint)pSVar30.Length;
					if ((int)uVar41 <= (int)uVar21) {
						this.__7__wrap22 = 0x0;
						func_0x026009b8(&this.__7__wrap22,0);
						iVar20 = this._bad_5__18;
						uStack_b0 = CONCAT44(uStack_b0._4_4_,this._total_5__19 - iVar20);
						pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_b0);
						uStack_d0 = CONCAT44(uStack_d0._4_4_,this._total_5__19);
						pIVar7 = func_0x02600b74(int_TypeInfo,&uStack_d0);
						pSVar8 = "A: grip opened = hand free, every hold / open timing ({0}/{1}{2})";
						arg2 = "";
						if (0 < this._bad_5__18) {
							arg2 = System_String.Concat(", first bad: ",this._firstBad_5__20);
						}
						pSVar8 = System_String.Format(pSVar8,pIVar6,pIVar7,arg2);
						if (__this_05 != null) {
							Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,iVar20 == 0,pSVar8,arg2);
							pGVar36 = this._loco_5__2;
							pWVar24 = this._hr_5__3;
							pMVar18 = extraout_x1_43;
							if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar18 = extraout_x1_44;
							}
							UVar85 = Wardraft_Dev_HandRelease1130SelfTest.PalmFront(pGVar36,pMVar18);
							Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar36,pWVar24,UVar85,pSVar8);
							Wardraft_Dev_HandRelease1130SelfTest.Sim(this._hr_5__3,0.0,method_05);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar20 = 8;
							goto code_r0x029a7af0;
						}
						break;
					}
					if (uVar41 <= uVar21) goto code_r0x029a7b24;
					this._hold_5__25 = pSVar30[(int)uVar21];
					pSVar30 = func_0x02600adc(int___TypeInfo,3);
					in_x2 = 0x0;
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar30, _Field_<PrivateImplementationDetails>_8871E42B242AB4294A61F8C2EBF73549B2FE6C034B86D618F41F1A62287AF4A5);
					this.__7__wrap25 = pSVar30;
					func_0x026009b8(&this.__7__wrap25,pSVar30);
					uVar21 = 0;
					this.__7__wrap26 = 0;
					pMVar18 = extraout_x1_41;
		code_r0x029a7938:
					pSVar30 = this.__7__wrap25;
					if (pSVar30 == null) break;
					uVar41 = (uint)pSVar30.Length;
					if ((int)uVar21 < (int)uVar41) {
						if (uVar41 <= uVar21) goto code_r0x029a7b24;
						iVar20 = pSVar30[(int)uVar21];
						this._rep_5__29 = 0;
						this._open_5__28 = iVar20;
						goto code_r0x029a7a14;
					}
					this.__7__wrap25 = 0x0;
					func_0x026009b8(&this.__7__wrap25,0);
					uVar21 = this.__7__wrap23 + 1;
					this.__7__wrap23 = uVar21;
				}
				goto code_r0x029a6fa0;
			}
			if (__this_05 == null) goto code_r0x029a6fa0;
			Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,false,"A: could not spawn a test Glock",in_x3);
			goto code_r0x029a6bc0;
		case 5:
			pWVar24 = this._hr_5__3;
			this.__1__state = -1;
			if (pWVar24 == null) goto code_r0x029a6fa0;
			if (pWVar24._Held_k__BackingField == null) {
				in_x2 = 0x0;
				Wardraft_Interaction_HandGrabber.ForceGrab(pWVar24,this._g_5__16);
				pWVar24 = this._hr_5__3;
				pMVar18 = extraout_x1_00;
			}
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_01;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,1.0,pMVar18);
			iVar20 = 0;
			this._i_5__31 = 0;
			pMVar18 = extraout_x1_02;
			goto code_r0x029a591c;
		case 6:
			this.__1__state = -1;
			iVar20 = this._i_5__31 + 1;
			this._i_5__31 = iVar20;
		code_r0x029a591c:
			if (iVar20 < this._hold_5__25) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 6;
				break;
			}
			if (this._hr_5__3 == null) goto code_r0x029a6fa0;
			pWVar32 = this._g_5__16;
			if (this._hr_5__3._Held_k__BackingField == pWVar32) {
				if (pWVar32 == null) goto code_r0x029a6fa0;
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar32);
				pMVar18 = extraout_x1_26;
			}
			else {
				bVar5 = false;
			}
			this._held_5__30 = bVar5;
			pWVar24 = this._hr_5__3;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_27;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
			iVar20 = 0;
			this._i_5__31 = 0;
			pMVar18 = extraout_x1_28;
		code_r0x029a68c0:
			if (iVar20 < this._open_5__28) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 7;
				break;
			}
			this._total_5__19 = this._total_5__19 + 1;
			if (this._hr_5__3 == null) goto code_r0x029a6fa0;
			if (this._hr_5__3._Held_k__BackingField == null)
			{
				if (this._g_5__16 == null) goto code_r0x029a6fa0;
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(this._g_5__16);
				bVar47 = ~bVar5 & 1;
				pMVar18 = extraout_x1_30;
				if ((bVar5) || (this._held_5__30 == false)) goto code_r0x029a6908;
			}
			else {
				bVar47 = 0;
		code_r0x029a6908:
				ppSVar37 = &this._firstBad_5__20;
				this._bad_5__18 = this._bad_5__18 + 1;
				if (*ppSVar37 == null) goto code_r0x029a6fa0;
				if ((*ppSVar37)._stringLength == 0) {
					args = func_0x02600adc(object___TypeInfo,4);
					uStack_b0 = CONCAT44(uStack_b0._4_4_,this._hold_5__25);
					pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_b0);
					if (args == null) goto code_r0x029a6fa0;
					if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
		code_r0x029a78d8:
						uVar17 = func_0x02600cac();
						FUN_02600b5c(uVar17,0);
					}
					if ((int)args.Length == 0) {
		code_r0x029a7b24:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pIVar6;
					func_0x026009b8(args.m_Items,pIVar6);
					uStack_d0 = CONCAT44(uStack_d0._4_4_,this._open_5__28);
					pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_d0);
					if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
					if ((uint)args.Length < 2) goto code_r0x029a7b24;
					args[1] = pIVar6;
					func_0x026009b8(args.m_Items + 1,pIVar6);
					auStack_94[0] = this._held_5__30;
					pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_94);
					if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
					if ((uint)args.Length < 3) goto code_r0x029a7b24;
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					abStack_98[0] = bVar47;
					pIVar6 = func_0x02600b74(bool_TypeInfo,abStack_98);
					if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x029a78d8;
					if ((uint)args.Length < 4) goto code_r0x029a7b24;
					args[3] = pIVar6;
					func_0x026009b8(args.m_Items + 3,pIVar6);
					in_x2 = 0x0;
					pSVar8 = System_String.Format("hold {0} open {1}: held={2} freed={3}",args);
					*ppSVar37 = pSVar8;
					func_0x026009b8(ppSVar37,pSVar8);
					pMVar18 = extraout_x1_29;
				}
			}
			iVar20 = this._rep_5__29 + 1;
			this._rep_5__29 = iVar20;
			if (2 < iVar20) {
				uVar21 = this.__7__wrap26 + 1;
				this.__7__wrap26 = uVar21;
				goto code_r0x029a7938;
			}
		code_r0x029a7a14:
			pGVar36 = this._loco_5__2;
			pWVar24 = this._hr_5__3;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_42;
			}
			UVar85 = Wardraft_Dev_HandRelease1130SelfTest.PalmFront(pGVar36,pMVar18);
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar36,pWVar24,UVar85,in_x2);
			Wardraft_Dev_HandRelease1130SelfTest.Sim(this._hr_5__3,0.0,method_04);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 5;
			break;
		case 7:
			this.__1__state = -1;
			iVar20 = this._i_5__31 + 1;
			this._i_5__31 = iVar20;
			goto code_r0x029a68c0;
		case 8:
			pWVar24 = this._hr_5__3;
			this.__1__state = -1;
			if (pWVar24 != null) {
				if (pWVar24._Held_k__BackingField == null) {
					Wardraft_Interaction_HandGrabber.ForceGrab(pWVar24,this._g_5__16);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_03;
				}
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_04;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,1.0,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 9;
				break;
			}
			goto code_r0x029a6fa0;
		case 9:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 10;
			break;
		case 10:
			this.__1__state = -1;
			this._gv_5__32 = 1.0;
			fVar80 = 1.0;
			goto code_r0x029a5a14;
		case 0xb:
			this.__1__state = -1;
			fVar80 = this._gv_5__32 + -0.05;
			this._gv_5__32 = fVar80;
		code_r0x029a5a14:
			pWVar24 = this._hr_5__3;
			uVar21 = (Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished;
			if (0.3 <= fVar80) {
				if (uVar21 == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_23;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,fVar80,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 0xb;
			}
			else {
				if (uVar21 == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_05;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.3,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 0xc;
			}
			break;
		case 0xc:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0xd;
			break;
		case 0xd:
			pWVar24 = this._hr_5__3;
			this.__1__state = -1;
			if (pWVar24 != null) {
				if (pWVar24._Held_k__BackingField == null) {
					if (this._g_5__16 == null) goto code_r0x029a6fa0;
					bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(this._g_5__16);
					pWVar24 = this._hr_5__3;
					if (pWVar24 == null) goto code_r0x029a6fa0;
					bVar5 = !bVar5;
				}
				else {
					bVar5 = false;
				}
				uStack_b0 = CONCAT71(uStack_b0._1_7_, pWVar24._Held_k__BackingField != null);
				pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
				pSVar8 = System_String.Format("A: a slow grip drift down to 0.30 lets go (held now {0})",pIVar6);
				if (__this_05 != null) {
					Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,in_x3);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_24;
					if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar18 = extraout_x1_25;
					}
					Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar20 = 0xe;
					break;
				}
			}
			goto code_r0x029a6fa0;
		case 0xe:
			pWVar24 = this._hr_5__3;
			this.__1__state = -1;
			if (pWVar24 != null) {
				if (pWVar24._Held_k__BackingField == null) {
					Wardraft_Interaction_HandGrabber.ForceGrab(pWVar24,this._g_5__16);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_06;
				}
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_07;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,1.0,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 0xf;
				break;
			}
			goto code_r0x029a6fa0;
		case 0xf:
			this.__1__state = -1;
			pGVar36 = this._loco_5__2;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_08;
			}
			UVar85 = Wardraft_Dev_HandRelease1130SelfTest.PalmFront(pGVar36,pMVar18);
			(this._floorAt_5__21).x = UVar85.x;
			(this._floorAt_5__21).y = UVar85.y;
			(this._floorAt_5__21).z = UVar85.z;
			this._touching_5__22 = false;
			this.__7__wrap23 = 0;
			goto code_r0x029a5b7c;
		case 0x10:
			this.__1__state = -1;
			if (this._loco_5__2 == null) goto code_r0x029a6fa0;
			bVar5 = this._loco_5__2.wasRightHandTouching;
			iVar20 = this.__7__wrap23 + 1;
			this._touching_5__22 = bVar5;
			this.__7__wrap23 = iVar20;
			if ((0xef < iVar20) || (bVar5 != false)) {
				this.__7__wrap23 = 0;
				goto code_r0x029a6618;
			}
		code_r0x029a5b7c:
			uVar79 = (this._floorAt_5__21).x;
			uVar81 = (this._floorAt_5__21).y;
			fVar80 = (this._floorAt_5__21).z;
			pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar83 = (pUVar26.downVector).x;
			uVar84 = (pUVar26.downVector).y;
			fVar68 = (pUVar26.downVector).z;
			fVar70 = UnityEngine_Time.get_deltaTime();
			pGVar36 = this._loco_5__2;
			pWVar24 = this._hr_5__3;
			fVar70 = fVar70 * 1.2;
			palm.x = (float)uVar79 + (float)uVar83 * fVar70;
			fVar58 = (float)uVar81 + (float)uVar84 * fVar70;
			palm.y = fVar58;
			fVar80 = fVar80 + fVar68 * fVar70;
			(this._floorAt_5__21).x = palm.x;
			(this._floorAt_5__21).y = fVar58;
			(this._floorAt_5__21).z = fVar80;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			palm.z = fVar80;
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar36,pWVar24,palm,in_x2);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x10;
			break;
		case 0x11:
			this.__1__state = -1;
			iVar20 = this.__7__wrap23 + 1;
			this.__7__wrap23 = iVar20;
			if (4 < iVar20) {
				pWVar24 = this._hr_5__3;
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_09;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 0x12;
				break;
			}
		code_r0x029a6618:
			pGVar36 = this._loco_5__2;
			pWVar24 = this._hr_5__3;
			UVar85 = this._floorAt_5__21;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandRelease1130SelfTest.PlaceHand(pGVar36,pWVar24,UVar85,in_x2);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x11;
			break;
		case 0x12:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x13;
			break;
		case 0x13:
			this.__1__state = -1;
			if (this._touching_5__22 == false) {
				bVar5 = false;
				uVar19 = 0;
			}
			else {
				if (this._hr_5__3 == null) goto code_r0x029a6fa0;
				if (this._hr_5__3._Held_k__BackingField == null) {
					if (this._g_5__16 == null) goto code_r0x029a6fa0;
					bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(this._g_5__16);
					uVar19 = this._touching_5__22;
					bVar5 = !bVar5;
				}
				else {
					bVar5 = false;
					uVar19 = 1;
				}
			}
			uStack_b0 = CONCAT71(uStack_b0._1_7_,uVar19);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
			if (this._hr_5__3 == null) goto code_r0x029a6fa0;
			uStack_d0 = CONCAT71(uStack_d0._1_7_, this._hr_5__3._Held_k__BackingField != null);
			pIVar7 = func_0x02600b74(bool_TypeInfo,&uStack_d0);
			pMVar18 = 0x0;
			pSVar8 = System_String.Format("A: released while the hand rests on the floor (touching {0}, held now {1})",pIVar6,pIVar7);
			if (__this_05 == null) goto code_r0x029a6fa0;
			Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,pMVar18);
			pWVar32 = this._g_5__16;
			pMVar18 = extraout_x1_31;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_32;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Despawn(pWVar32,pMVar18);
			this._firstBad_5__20 = 0x0;
			func_0x026009b8(&this._firstBad_5__20,0);
			(this._floorAt_5__21).z = 0.0;
			(this._floorAt_5__21).x = 0.0;
			(this._floorAt_5__21).y = 0.0;
		code_r0x029a6bc0:
			ppWVar38 = &this._rider_5__17;
			*ppWVar38 = Wardraft_Maps_ZiplineRider._Local_k__BackingField;
			func_0x026009b8(ppWVar38);
			if ((Wardraft_Maps_Zipline_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_Zipline_TypeInfo);
			}
			pSVar42 = Wardraft_Maps_Zipline.All;
			if ((Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_06 = Wardraft_Dev_HandRelease1130SelfTest_<>c.__9__17_0;
			if (__this_06 == null) {
				if ((Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_HandRelease1130SelfTest_<>c.__9;
				__this_06 =  func_0x02600c80(System_Func<Zipline,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(__this_06,object, (longlong)Method_Wardraft_Dev_HandRelease1130SelfTest_<>c_<Test>b__17_0__, 0x0);
				ppSVar11 = &Wardraft_Dev_HandRelease1130SelfTest_<>c.__9__17_0;
				*ppSVar11 = __this_06;
				func_0x026009b8(ppSVar11,__this_06);
			}
			__this_04 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar42, __this_06,  Method_System_Linq_Enumerable_FirstOrDefault<Zipline>__);
			pWVar45 = *ppWVar38;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar45,null);
			if (!bVar5) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(__this_04,null);
				if (!bVar5) {
					pWVar22 =  func_0x02600c80(Wardraft_Dev_HandRelease1130SelfTest_<>c__DisplayClass17_0_TypeInfo);
					System_Object.ctor(pWVar22);
					this.__8__1 = pWVar22;
					func_0x026009b8(&this.__8__1,pWVar22);
					pWVar13 = Wardraft_Maps_ZiplineSettings.Get();
					this._st_5__33 = pWVar13;
					func_0x026009b8(&this._st_5__33);
					if (__this_04 != null) {
						fVar80 = Wardraft_Maps_Zipline.get_Length(__this_04);
						UVar85 = Wardraft_Maps_Zipline.PointAt(__this_04,fVar80 * 0.5);
						(this._floorAt_5__21).x = UVar85.x;
						(this._floorAt_5__21).y = UVar85.y;
						(this._floorAt_5__21).z = UVar85.z;
						UVar85 = Wardraft_Maps_Zipline.TangentAt(__this_04,fVar80 * 0.5);
						pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar58 = (pUVar26.upVector).y;
						fVar80 = (pUVar26.upVector).z;
						fVar70 = (pUVar26.upVector).x;
						fVar68 = UVar85.y * fVar80 - UVar85.z * fVar58;
						fVar82 = UVar85.z * fVar70 - UVar85.x * fVar80;
						fVar80 = UVar85.x * fVar58 - UVar85.y * fVar70;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar70 = SQRT(fVar80 * fVar80 + fVar68 * fVar68 + fVar82 * fVar82);
						if (fVar70 <= 1e-05) {
							pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar68 = (pUVar26.zeroVector).x;
							fVar82 = (pUVar26.zeroVector).y;
							fVar80 = (pUVar26.zeroVector).z;
						}
						else {
							fVar68 = fVar68 / fVar70;
							fVar82 = fVar82 / fVar70;
							fVar80 = fVar80 / fVar70;
						}
						(this._n_5__34).x = fVar68;
						(this._n_5__34).y = fVar82;
						(this._n_5__34).z = fVar80;
						if (fVar68 * fVar68 + fVar82 * fVar82 + fVar80 * fVar80 < 0.5) {
							pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar80 = (pUVar26.rightVector).y;
							fVar70 = (pUVar26.rightVector).z;
							(this._n_5__34).x = (pUVar26.rightVector).x;
							(this._n_5__34).y = fVar80;
							(this._n_5__34).z = fVar70;
						}
						pGVar36 = this._loco_5__2;
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar36,true);
						uVar17._0_4_ = (this._n_5__34).x;
						uVar17._4_4_ = (this._n_5__34).y;
						fVar80 = (this._n_5__34).z;
						uVar60 = (this._floorAt_5__21).x;
						uVar64 = (this._floorAt_5__21).y;
						fVar70 = (this._floorAt_5__21).z;
						pGVar36 = this._loco_5__2;
						fVar68 = (float)(undefined4)uVar17 * 0.45;
						fVar82 = (float)uVar17._4_4_ * 0.45;
						fVar58 = fVar80 * 0.45;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							uVar17._0_4_ = (this._n_5__34).x;
							uVar17._4_4_ = (this._n_5__34).y;
							fVar80 = (this._n_5__34).z;
						}
						uVar71 = NEON_fmov(0x3e800000,4);
						forward.z = -fVar80;
						pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
						forward.x = -(float)uVar17;
						uVar77 = (pUVar26.downVector).x;
						uVar78 = (pUVar26.downVector).y;
						fVar80 = (pUVar26.downVector).z;
						headPosition.y = (float)uVar64 + fVar82 + (float)uVar78 * (float)((ulong)uVar71 >> 0x20);
						headPosition.x = (float)uVar60 + fVar68 + (float)uVar77 * (float)uVar71;
						forward.y = -(float)((ulong)uVar17 >> 0x20);
						UVar86 = UnityEngine_Quaternion.LookRotation(forward);
						UVar85 = UnityEngine_Quaternion.Internal_ToEulerRad(UVar86);
						euler.x = UVar85.x * 57.29578;
						euler.y = UVar85.y * 57.29578;
						euler.z = UVar85.z * 57.29578;
						UVar85 = UnityEngine_Quaternion.Internal_MakePositive(euler);
						headPosition.z = fVar70 + fVar58 + fVar80 * 0.25;
						Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar36,headPosition,UVar85.y);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar20 = 0x14;
						break;
					}
					goto code_r0x029a6fa0;
				}
			}
			pWVar45 = *ppWVar38;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar45,null);
			uStack_d0 = CONCAT71(uStack_d0._1_7_,bVar5);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_d0);
			if ((Wardraft_Maps_Zipline_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_Zipline_TypeInfo);
			}
			pSVar42 = Wardraft_Maps_Zipline.All;
			if (pSVar42 != null) {
				uStack_b0 = CONCAT44(uStack_b0._4_4_,pSVar42._size);
				pIVar7 = func_0x02600b74(int_TypeInfo,&uStack_b0);
				pMVar18 = 0x0;
				pSVar8 = System_String.Format("B: a zipline + the local ZiplineRider (Map_Winter) (rider {0}, lines {1})",pIVar6,pIVar7);
				if (__this_05 != null) {
					Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,false,pSVar8,pMVar18);
		code_r0x029a6ddc:
					if (this._ctrl_5__7 != null) {
						UnityEngine_Transform.set_localPosition(this._ctrl_5__7,this._ctrlLocal_5__10);
						if (this._ctrl_5__7 != null) {
							UnityEngine_Transform.set_localRotation(this._ctrl_5__7,this._ctrlRot_5__11);
							pUVar23 = this._tracking_5__8;
							if (pUVar23 != null) {
								uVar46 = 0;
								pMVar18 = extraout_x1_33;
								do {
									uVar21 = (uint)pUVar23.Length;
									if ((long)(int)uVar21 <= (long)uVar46) {
										pWVar24 = this._hr_5__3;
										UStack_a0 = (this._keepR_5__5).value.stick;
										uStack_a8._0_4_ = (this._keepR_5__5).value.trigger;
										uStack_a8._4_1_ = (this._keepR_5__5).value.primary;
										uStack_a8._5_1_ = (this._keepR_5__5).value.secondary;
										uStack_a8._6_2_ = *(undefined2 *)&(this._keepR_5__5).value.field_0xa;
										uStack_b0._0_1_ = (this._keepR_5__5).hasValue;
										uStack_b0._1_3_ = *(undefined3 *)&(this._keepR_5__5).field_0x1;
										uStack_b0._4_4_ = (this._keepR_5__5).value.grip;
										if (pWVar24 != null) {
											(pWVar24._Simulated_k__BackingField).value.stick = UStack_a0;
											(pWVar24._Simulated_k__BackingField).value.trigger = (float)(undefined4)uStack_a8;
											(pWVar24._Simulated_k__BackingField).value.primary = (bool)uStack_a8._4_1_;
											(pWVar24._Simulated_k__BackingField).value.secondary = (bool)uStack_a8._5_1_;
											*(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa = uStack_a8._6_2_;
											(pWVar24._Simulated_k__BackingField).hasValue = (bool)(undefined1)uStack_b0;
											*(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1 = uStack_b0._1_3_;
											(pWVar24._Simulated_k__BackingField).value.grip = (float)uStack_b0._4_4_;
											pWVar24 = this._hl_5__4;
											UStack_c0 = (this._keepL_5__6).value.stick;
											uStack_c8._0_4_ = (this._keepL_5__6).value.trigger;
											uStack_c8._4_1_ = (this._keepL_5__6).value.primary;
											uStack_c8._5_1_ = (this._keepL_5__6).value.secondary;
											uStack_c8._6_2_ = *(undefined2 *)&(this._keepL_5__6).value.field_0xa;
											uStack_d0._0_1_ = (this._keepL_5__6).hasValue;
											uStack_d0._1_3_ = *(undefined3 *)&(this._keepL_5__6).field_0x1;
											uStack_d0._4_4_ = (this._keepL_5__6).value.grip;
											if (pWVar24 != null) {
												(pWVar24._Simulated_k__BackingField).value.stick = UStack_c0;
												(pWVar24._Simulated_k__BackingField).value.trigger = (float)(undefined4)uStack_c8;
												(pWVar24._Simulated_k__BackingField).value.primary = (bool)uStack_c8._4_1_;
												(pWVar24._Simulated_k__BackingField).value.secondary = (bool)uStack_c8._5_1_;
												*(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa = uStack_c8._6_2_;
												(pWVar24._Simulated_k__BackingField).hasValue = (bool)(undefined1)uStack_d0;
												*(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1 = uStack_d0._1_3_;
												(pWVar24._Simulated_k__BackingField).value.grip = (float)uStack_d0._4_4_;
												pWVar25 = this._demo_5__14;
												if (pWVar25 != null) {
													uVar46 = 0;
													goto code_r0x029a6f10;
												}
											}
										}
										break;
									}
									if (uVar21 <= uVar46) goto code_r0x029a7b24;
									pUVar39 = pUVar23[uVar46];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Inequality(pUVar39,null);
									pMVar18 = extraout_x1_34;
									if (bVar5) {
										pUVar23 = this._tracking_5__8;
										if (pUVar23 == null) break;
										if ((uint)pUVar23.Length <= uVar46) goto code_r0x029a7b24;
										pSVar28 = this._was_5__9;
										if (pSVar28 == null) break;
										if ((uint)pSVar28.Length <= uVar46) goto code_r0x029a7b24;
										if (pUVar23[uVar46] == null) break;
										UnityEngine_Behaviour.set_enabled(pUVar23[uVar46],pSVar28[uVar46]);
										pMVar18 = extraout_x1_35;
									}
									pUVar23 = this._tracking_5__8;
									uVar46 = uVar46 + 1;
								} while (pUVar23 != null);
							}
						}
					}
				}
			}
			goto code_r0x029a6fa0;
		case 0x14:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x15;
			break;
		case 0x15:
			this.__1__state = -1;
			if (__this_05 != null) {
				uVar66 = (this._n_5__34).x;
				uVar72 = (this._n_5__34).y;
				uVar56 = (this._floorAt_5__21).x;
				uVar61 = (this._floorAt_5__21).y;
				palm_00.x = (float)uVar56 + (float)uVar66 * 0.3;
				palm_00.z = (this._floorAt_5__21).z + (this._n_5__34).z * 0.3;
				palm_00.y = (float)uVar61 + (float)uVar72 * 0.3;
				pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Press(__this_00,this._loco_5__2,this._hr_5__3,palm_00, 0x0,in_x4);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar20 = 0x16;
				break;
			}
			goto code_r0x029a6fa0;
		case 0x16:
			this.__1__state = -1;
			if (this._rider_5__17 != null) {
				bVar4 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
				bVar5 = false;
				if (!bVar4) {
					if (this._loco_5__2 == null) goto code_r0x029a6fa0;
					bVar5 = (this._loco_5__2.rightGripAnchor).hasValue == false;
				}
				if (this._st_5__33 != null) {
					uStack_b0 = CONCAT44(uStack_b0._4_4_,this._st_5__33.grabRadius);
					pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_b0);
					uStack_d0 = CONCAT71(uStack_d0._1_7_,bVar4);
					pIVar7 = func_0x02600b74(bool_TypeInfo,&uStack_d0);
					pMVar18 = 0x0;
					pSVar8 = System_String.Format("B: grip pressed 0.30 m from the cable (radius {0:F2}): the hand is NOT anchored (anchored {1})",pIVar6,pIVar7);
					if (__this_05 != null) {
						Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,pMVar18);
						pWVar24 = this._hr_5__3;
						pMVar18 = extraout_x1_10;
						if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar18 = extraout_x1_11;
						}
						Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar20 = 0x17;
						break;
					}
				}
			}
			goto code_r0x029a6fa0;
		case 0x17:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x18;
			break;
		case 0x18:
			this.__1__state = -1;
			if (__this_05 != null) {
				uVar67 = (this._n_5__34).x;
				uVar73 = (this._n_5__34).y;
				uVar57 = (this._floorAt_5__21).x;
				uVar62 = (this._floorAt_5__21).y;
				palm_01.x = (float)uVar57 + (float)uVar67 * 0.12;
				palm_01.z = (this._floorAt_5__21).z + (this._n_5__34).z * 0.12;
				palm_01.y = (float)uVar62 + (float)uVar73 * 0.12;
				pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Press(__this_00,this._loco_5__2,this._hr_5__3,palm_01, 0x0,in_x4);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar20 = 0x19;
				break;
			}
			goto code_r0x029a6fa0;
		case 0x19:
			this.__1__state = -1;
			if (this._rider_5__17 != null) {
				bVar4 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
				bVar5 = false;
				if (!bVar4) {
					if (this._loco_5__2 == null) goto code_r0x029a6fa0;
					bVar5 = (this._loco_5__2.rightGripAnchor).hasValue == false;
				}
				uStack_b0 = CONCAT71(uStack_b0._1_7_,bVar4);
				pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
				pSVar8 = System_String.Format("B: grip pressed 0.12 m from the cable (v39 bare-hand reach 0.09 m): the hand is NOT anchored (anchored {0})",pIVar6);
				if (__this_05 != null) {
					Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,in_x3);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_12;
					if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar18 = extraout_x1_13;
					}
					Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar20 = 0x1a;
					break;
				}
			}
			goto code_r0x029a6fa0;
		case 0x1a:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x1b;
			break;
		case 0x1b:
			this.__1__state = -1;
			if (__this_05 != null) {
				uVar69 = (this._n_5__34).x;
				uVar74 = (this._n_5__34).y;
				uVar59 = (this._floorAt_5__21).x;
				uVar63 = (this._floorAt_5__21).y;
				palm_02.x = (float)uVar59 + (float)uVar69 * 0.06;
				palm_02.z = (this._floorAt_5__21).z + (this._n_5__34).z * 0.06;
				palm_02.y = (float)uVar63 + (float)uVar74 * 0.06;
				pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Press(__this_00,this._loco_5__2,this._hr_5__3,palm_02, 0x0,in_x4);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar20 = 0x1c;
				break;
			}
			goto code_r0x029a6fa0;
		case 0x1c:
			this.__1__state = -1;
			if (this._rider_5__17 != null) {
				bVar5 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
				uStack_b0 = CONCAT71(uStack_b0._1_7_,bVar5);
				pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
				pSVar8 = System_String.Format("B: grip pressed 0.06 m from the cable: the bare hand holds the cable (anchored {0})",pIVar6);
				if (__this_05 != null) {
					Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,in_x3);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_14;
					if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar18 = extraout_x1_15;
					}
					Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar20 = 0x1d;
					break;
				}
			}
			goto code_r0x029a6fa0;
		case 0x1d:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x1e;
			break;
		case 0x1e:
			this.__1__state = -1;
			if (this._rider_5__17 != null) {
				bVar4 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
				bVar5 = false;
				if (!bVar4) {
					if (this._loco_5__2 == null) goto code_r0x029a6fa0;
					bVar5 = (this._loco_5__2.rightGripAnchor).hasValue == false;
				}
				if (this._rider_5__17 != null) {
					bVar4 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
					uStack_b0 = CONCAT71(uStack_b0._1_7_,bVar4);
					pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
					if (this._loco_5__2 != null) {
						uStack_d0 = CONCAT71(uStack_d0._1_7_,(this._loco_5__2.rightGripAnchor).hasValue);
						pIVar7 = func_0x02600b74(bool_TypeInfo,&uStack_d0);
						pMVar18 = 0x0;
						pSVar8 = System_String.Format("B: grip opened = the cable lets go (anchored {0}, anchor left {1})",pIVar6,pIVar7);
						if (__this_05 != null) {
							Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,pSVar8,pMVar18);
							uVar51 = (this._n_5__34).x;
							uVar53 = (this._n_5__34).y;
							uVar49 = (this._floorAt_5__21).x;
							uVar50 = (this._floorAt_5__21).y;
							fVar58 = (this._n_5__34).z * 0.06;
							fVar80 = (float)uVar49 + (float)uVar51 * 0.06;
							fVar70 = (float)uVar50 + (float)uVar53 * 0.06;
							fVar68 = (this._floorAt_5__21).z + fVar58;
							(this._palm_5__35).x = fVar80;
							(this._palm_5__35).y = fVar70;
							(this._palm_5__35).z = fVar68;
							pWVar22 = this.__8__1;
							UVar85.x = (float)uVar51 * 0.06 + fVar80;
							UVar85.y = (float)uVar53 * 0.06 + fVar70;
							method_01 = Wardraft_Dev_HandRelease1130SelfTest_TypeInfo;
							if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							UVar85.z = fVar58 + fVar68;
							pWVar32 = Wardraft_Dev_HandRelease1130SelfTest.SpawnGun(UVar85,method_01);
							if (pWVar22 != null) {
								ppWVar31 = &pWVar22.gun;
								*ppWVar31 = pWVar32;
								func_0x026009b8(ppWVar31,pWVar32);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar20 = 0x1f;
								break;
							}
						}
					}
				}
			}
			goto code_r0x029a6fa0;
		case 0x1f:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x20;
			break;
		case 0x20:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x029a6fa0;
			pWVar32 = this.__8__1.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar5 = UnityEngine_Object.op_Equality(pWVar32,null);
			if (!bVar5) {
				pWVar22 = this.__8__1;
				if ((pWVar22 == null) || (pWVar22.gun == null)) goto code_r0x029a6fa0;
				pUVar9 =  UnityEngine_Component.GetComponent<object>(pWVar22.gun,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				pWVar22.rb = pUVar9;
				func_0x026009b8(&pWVar22.rb,pUVar9);
				pWVar22 = this.__8__1;
				if (pWVar22 == null) goto code_r0x029a6fa0;
				fVar80 = (this._n_5__34).z;
				uVar52 = (this._n_5__34).x;
				uVar54 = (this._n_5__34).y;
				fVar70 = (this._palm_5__35).z;
				uVar75 = (this._palm_5__35).x;
				uVar76 = (this._palm_5__35).y;
				(pWVar22.snapTo).x = (float)uVar75 + (float)uVar52 * 0.06;
				(pWVar22.snapTo).y = (float)uVar76 + (float)uVar54 * 0.06;
				(pWVar22.snapTo).z = fVar70 + fVar80 * 0.06;
				this._total_5__19 = 0;
				bVar5 = true;
				goto code_r0x029a66ec;
			}
			if (__this_05 == null) goto code_r0x029a6fa0;
			Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,false,"C: could not spawn the test Glock",in_x3);
			pMVar18 = extraout_x1_16;
			goto code_r0x029a6428;
		case 0x21:
			this.__1__state = -1;
			iVar20 = this._total_5__19 + 1;
			bVar5 = iVar20 < 3;
			this._total_5__19 = iVar20;
		code_r0x029a66ec:
			pWVar22 = this.__8__1;
			if (pWVar22 != null) {
				pWVar32 = pWVar22.gun;
				pUVar9 = pWVar22.rb;
				UVar85 = pWVar22.snapTo;
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandRelease1130SelfTest.Pin(pWVar32,pUVar9,UVar85,in_x2);
				if (bVar5) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar20 = 0x21;
				}
				else {
					pGVar36 = this._loco_5__2;
					pWVar24 = this._hr_5__3;
					UVar85 = this._palm_5__35;
					pWVar22 = this.__8__1;
					__this_02 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(__this_02,pWVar22, (longlong) Method_Wardraft_Dev_HandRelease1130SelfTest_<>c__DisplayClass17_0_<Test>b__1__);
					if (__this_05 == null) goto code_r0x029a6fa0;
					pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Press(__this_03,pGVar36,pWVar24,UVar85,__this_02,in_x4);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					iVar20 = 0x22;
				}
				break;
			}
			goto code_r0x029a6fa0;
		case 0x22:
			this.__1__state = -1;
			if (((this._hr_5__3 != null) && (this.__8__1 != null)) && (this._rider_5__17 != null)) {
				pWVar32 = this._hr_5__3._Held_k__BackingField;
				pWVar48 = this.__8__1.gun;
				bVar5 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
				uStack_b0 = CONCAT71(uStack_b0._1_7_,pWVar32 == pWVar48);
				pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
				uStack_d0 = CONCAT71(uStack_d0._1_7_,bVar5);
				pIVar7 = func_0x02600b74(bool_TypeInfo,&uStack_d0);
				pMVar18 = 0x0;
				pSVar8 = System_String.Format("C (D2 repro, FAILS before a zipline fix): palm 0.06 m from a cable, a gun 6 cm from the hand: the GUN is grabbed (held {0}) and the hand is NOT glued to the cable (anchored {1})",pIVar6,pIVar7);
				if (__this_05 != null) {
					Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,pWVar32 == pWVar48 && !bVar5,pSVar8,pMVar18);
					pWVar24 = this._hr_5__3;
					pMVar18 = extraout_x1_17;
					if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar18 = extraout_x1_18;
					}
					Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar20 = 0x23;
					break;
				}
			}
		code_r0x029a6fa0:
			ThrowNullReferenceException();
		case 0x23:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x24;
			break;
		case 0x24:
			this.__1__state = -1;
			if (this._rider_5__17 == null) goto code_r0x029a6fa0;
			bVar4 = Wardraft_Maps_ZiplineRider.BareGripping(this._rider_5__17,false);
			bVar5 = false;
			if (!bVar4) {
				if (this._loco_5__2 == null) goto code_r0x029a6fa0;
				bVar5 = (this._loco_5__2.rightGripAnchor).hasValue == false;
			}
			if (__this_05 == null) goto code_r0x029a6fa0;
			Wardraft_Dev_HandRelease1130SelfTest.Check(__this_05,bVar5,"C: after opening the grip nothing holds the hand",in_x3);
			if (this.__8__1 == null) goto code_r0x029a6fa0;
			pWVar32 = this.__8__1.gun;
			pMVar18 = extraout_x1_19;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_20;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Despawn(pWVar32,pMVar18);
			pMVar18 = extraout_x1_21;
		code_r0x029a6428:
			pWVar24 = this._hr_5__3;
			if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_22;
			}
			Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 0x25;
			break;
		case 0x25:
			this.__1__state = -1;
			pGVar36 = this._loco_5__2;
			UVar85 = this._headStart_5__12;
			fVar80 = this._yawStart_5__13;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar36,UVar85,fVar80);
			Wardraft_Player_LocomotionTeleport.SetFrozen(this._loco_5__2,false);
			this.__8__1 = 0x0;
			func_0x026009b8(&this.__8__1,0);
			this._st_5__33 = 0x0;
			func_0x026009b8(&this._st_5__33,0);
			(this._floorAt_5__21).z = 0.0;
			(this._floorAt_5__21).x = 0.0;
			(this._floorAt_5__21).y = 0.0;
			*(undefined8 *)&(this._n_5__34).z = 0;
			(this._palm_5__35).y = 0.0;
			(this._palm_5__35).z = 0.0;
			(this._n_5__34).x = 0.0;
			(this._n_5__34).y = 0.0;
			goto code_r0x029a6ddc;
		}
		code_r0x029a7af0:
		this.__1__state = iVar20;
		return true;
		while( true ) {
			if (uVar21 <= uVar46) goto code_r0x029a7b24;
			x = pWVar25[uVar46];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(x,null);
			pMVar18 = extraout_x1_36;
			if (bVar5) {
				pWVar25 = this._demo_5__14;
				if (pWVar25 == null) break;
				if ((uint)pWVar25.Length <= uVar46) goto code_r0x029a7b24;
				pSVar28 = this._demoWas_5__15;
				if (pSVar28 == null) break;
				if ((uint)pSVar28.Length <= uVar46) goto code_r0x029a7b24;
				if (pWVar25[uVar46] == null) break;
				UnityEngine_Behaviour.set_enabled(pWVar25[uVar46],pSVar28[uVar46]);
				pMVar18 = extraout_x1_37;
			}
			pWVar25 = this._demo_5__14;
			uVar46 = uVar46 + 1;
			if (pWVar25 == null) break;
		code_r0x029a6f10:
			uVar21 = (uint)pWVar25.Length;
			if ((long)(int)uVar21 <= (long)uVar46) {
				if (__this_05 != null) {
					pSVar12 = Wardraft_Dev_HandRelease1130SelfTest.Finish(__this_05,pMVar18);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					iVar20 = 0x26;
					goto code_r0x029a7af0;
				}
				break;
			}
		}
		goto code_r0x029a6fa0;
		while( true ) {
			pSVar28 = *ppSVar43;
			bVar5 = UnityEngine_Behaviour.get_enabled(pWVar25[lVar10]);
			if (pSVar28 == null) break;
			if ((uint)pSVar28.Length <= uVar41) goto code_r0x029a7b24;
			pSVar28[lVar10] = bVar5;
			pWVar25 = *ppWVar34;
			if (pWVar25 == null) break;
			if ((uint)pWVar25.Length <= uVar41) goto code_r0x029a7b24;
			if (pWVar25[lVar10] == null) break;
			UnityEngine_Behaviour.set_enabled(pWVar25[lVar10],false);
			pWVar25 = *ppWVar34;
			lVar10 = lVar10 + 1;
			pMVar18 = extraout_x1_39;
			if (pWVar25 == null) break;
		code_r0x029a7810:
			uVar21 = (uint)pWVar25.Length;
			uVar41 = (uint)lVar10;
			if ((int)uVar21 <= (int)uVar41) {
				pWVar24 = this._hl_5__4;
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_40;
				}
				Wardraft_Dev_HandRelease1130SelfTest.Sim(pWVar24,0.0,pMVar18);
				Wardraft_Dev_HandRelease1130SelfTest.Sim(this._hr_5__3,0.0,method_03);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 2;
				goto code_r0x029a7af0;
			}
			if (uVar21 <= uVar41) goto code_r0x029a7b24;
			if (pWVar25[lVar10] == null) break;
		}
		goto code_r0x029a6fa0;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandRelease1130SelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HandRelease1130SelfTest : MonoBehaviour // TypeDefIndex: 1053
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
		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandRelease1130SelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandRelease1130SelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandRelease1130SelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HandRelease1130SelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandRelease1130SelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandRelease1130SelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandRelease1130SelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandRelease1130SelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HandRelease1130SelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandRelease1130SelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandRelease1130SelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HandRelease1130SelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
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

		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HandRelease1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HandRelease1130SelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HandRelease1130SelfTest.Test(this,method);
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

	private static void Sim(HandGrabber h, float grip)
	{
		System_Nullable_HandGrabber_SimulatedInput__o SStack_60;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_48;

		SStack_60.hasValue = false;
		SStack_60._1_3_ = 0;
		SStack_60.value.grip = 0.0;
		SStack_60.value.trigger = 0.0;
		SStack_60.value.primary = false;
		SStack_60.value.secondary = false;
		SStack_60.value._10_2_ = 0;
		SStack_60.value.stick.x = 0.0;
		SStack_60.value.stick.y = 0.0;
		WStack_48.stick.x = 0.0;
		WStack_48.stick.y = 0.0;
		WStack_48.trigger = 0.0;
		WStack_48.primary = false;
		WStack_48.secondary = false;
		WStack_48._10_2_ = 0;
		WStack_48.grip = grip;
		System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_60,&WStack_48, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
		if (h != null) {
			(h._Simulated_k__BackingField).value.stick = SStack_60.value.stick;
			(h._Simulated_k__BackingField).value.trigger = SStack_60.value.trigger;
			(h._Simulated_k__BackingField).value.primary = SStack_60.value.primary;
			(h._Simulated_k__BackingField).value.secondary = SStack_60.value.secondary;
			*(undefined2 *)&(h._Simulated_k__BackingField).value.field_0xa = SStack_60.value._10_2_;
			(h._Simulated_k__BackingField).hasValue = SStack_60.hasValue;
			*(undefined3 *)&(h._Simulated_k__BackingField).field_0x1 = SStack_60._1_3_;
			(h._Simulated_k__BackingField).value.grip = SStack_60.value.grip;
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HandRelease1130SelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandRelease1130SelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static Vector3 PalmFront(Player loco)
	{
		undefined1 auVar1 [12];
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o rotation;

		if (((loco != null) && (loco.headCollider != null)) && (this = UnityEngine_Component.get_transform(loco.headCollider), this != null)) {
			UVar2 = UnityEngine_Transform.get_eulerAngles(this);
			auVar1._4_8_ = 0;
			auVar1._0_4_ = UVar2.y * 0.017453292;
			rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
			UVar2 = UnityEngine_Transform.get_position(this);
			UVar3.z = 0.4;
			UVar3.x = 0.18;
			UVar3.y = -0.25;
			UVar3 = UnityEngine_Quaternion.op_Multiply(rotation,UVar3);
			UVar4.x = UVar2.x + UVar3.x;
			UVar4.y = UVar2.y + UVar3.y;
			UVar4.z = UVar2.z + UVar3.z;
			return UVar4;
		}
		ThrowNullReferenceException();
	}

	private static void PlaceHand(Player loco, HandGrabber h, Vector3 palm)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o rotation;

		if ((loco != null) && (this = loco.rightHandTransform, this != null)) {
			rotation = UnityEngine_Transform.get_rotation(this);
			UVar3 = UnityEngine_Quaternion.op_Multiply(rotation,loco.rightHandOffset);
			value.x = palm.x - UVar3.x;
			value.y = palm.y - UVar3.y;
			value.z = palm.z - UVar3.z;
			UnityEngine_Transform.set_position(this,value);
			if (h != null) {
				pUVar2 = UnityEngine_Component.get_transform(h);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,this);
				if (!bVar1) {
					return;
				}
				pUVar2 = UnityEngine_Component.get_transform(h);
				if (pUVar2 != null) {
					bVar1 = UnityEngine_Transform.IsChildOf(pUVar2,this);
					if (bVar1) {
						return;
					}
					pUVar2 = UnityEngine_Component.get_transform(h);
					UnityEngine_Transform.get_position(this);
					if (pUVar2 != null) {
						if (pcRam0000000005e1b328 == (code *)0x0) {
							pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b328)(pUVar2,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HandRelease1130SelfTest.<Press>d__20))]
	private IEnumerator Press(Player loco, HandGrabber h, Vector3 palm, Action each)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandRelease1130SelfTest_<Press>d__20_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(GorillaLocomotion_Player_o **)&__this_00[1].field_0x10 = loco;
		func_0x026009b8(&__this_00[1].field_0x10,loco);
		__this_00[1].monitor = h;
		func_0x026009b8(&__this_00[1].monitor,h);
		*(float *)&__this_00[2].klass = palm.x;
		*(float *)((long)&__this_00[2].klass + 4) = palm.y;
		*(float *)&__this_00[2].monitor = palm.z;
		*(System_Action_o **)&__this_00[2].field_0x10 = each;
		func_0x026009b8(&__this_00[2].field_0x10,each);
		return __this_00;
	}

	private static void Pin(Grabbable g, Rigidbody rb, Vector3 snapAt)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o value;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(g,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(rb,null);
			if (bVar1) {
				if (g == null) goto LAB_029a4490;
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(g);
				if (!bVar1) {
					if (rb == null) goto LAB_029a4490;
					UnityEngine_Rigidbody.set_isKinematic(rb,true);
					UnityEngine_Rigidbody.set_velocity(rb,UnityEngine_Vector3.zeroVector);
				}
			}
			else if (g == null) goto LAB_029a4490;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(g);
			if (!bVar1) {
				pUVar2 = g.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					pUVar2 = g.snapPoint;
				}
				else {
					pUVar2 = UnityEngine_Component.get_transform(g);
				}
				this = UnityEngine_Component.get_transform(g);
				if (this != null) {
					UVar3 = UnityEngine_Transform.get_position(this);
					if (pUVar2 != null) {
						UVar4 = UnityEngine_Transform.get_position(pUVar2);
						value.x = UVar3.x + (snapAt.x - UVar4.x);
						value.y = UVar3.y + (snapAt.y - UVar4.y);
						value.z = UVar3.z + (snapAt.z - UVar4.z);
						UnityEngine_Transform.set_position(this,value);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pcRam0000000005e1c340 == (code *)0x0) {
							pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
						}
						(*pcRam0000000005e1c340)();
						return;
					}
				}
		LAB_029a4490:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static Grabbable SpawnGun(Vector3 at)
	{
		UnityEngine_Quaternion_o rotation;
		bool bVar1;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar2;
		System_Func_ItemPrefabLibrary_Entry__bool__o **ppSVar3;
		Il2CppObject *pIVar4;
		Wardraft_Interaction_Grabbable_o *pWVar5;
		UnityEngine_GameObject_o *this;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *source;
		UnityEngine_Object_o *x_00;
		System_Func_ItemPrefabLibrary_Entry__bool__o *__this_01;
		Wardraft_Dev_HandRelease1130SelfTest___c_o *object;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_a0;

		__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if ((__this_00 != null) && (__this_00._Active_k__BackingField != false)) {
			WStack_a0.insertMag = 0x0;
			WStack_a0.chambered = false;
			WStack_a0._17_3_ = 0;
			WStack_a0.rounds = -1;
			WStack_a0.holdStill = false;
			WStack_a0._1_3_ = 0;
			WStack_a0.tag = 0;
			WStack_a0.exactPose = true;
			WStack_a0.grabWith._1_7_ = 0;
			WStack_a0._25_8_ = 0;
			WStack_a0.reserve._0_1_ = 0;
			WStack_a0._41_7_ = 0;
			x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_00,"Glock",at, UnityEngine_Quaternion.identityQuaternion,&WStack_a0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x != null) {
					return x._Grabbable_k__BackingField;
				}
				goto LAB_029a47d4;
			}
		}
		pWVar2 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if (pWVar2 == null) {
		LAB_029a47d4:
			ThrowNullReferenceException();
		}
		source = pWVar2.items;
		if ((Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Dev_HandRelease1130SelfTest_<>c.__9__22_0;
		if (__this_01 == null) {
			if ((Wardraft_Dev_HandRelease1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Dev_HandRelease1130SelfTest_<>c.__9;
			__this_01 =  func_0x02600c80(System_Func<ItemPrefabLibrary_Entry,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_HandRelease1130SelfTest_<>c_<SpawnGun>b__22_0__, 0x0);
			ppSVar3 = &Wardraft_Dev_HandRelease1130SelfTest_<>c.__9__22_0;
			*ppSVar3 = __this_01;
			func_0x026009b8(ppSVar3,__this_01);
		}
		pIVar4 = System_Linq_Enumerable.FirstOrDefault<object>(source, __this_01,  Method_System_Linq_Enumerable_FirstOrDefault<ItemPrefabLibrary_Entry>__);
		if (pIVar4 == null) {
			x_00 = 0x0;
		}
		else {
			x_00 = pIVar4[1].monitor;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		pWVar5 = 0x0;
		if (!bVar1) {
			rotation = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  UnityEngine_Object.Instantiate<object>(x_00,at,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (this == null) goto LAB_029a47d4;
			pWVar5 =  UnityEngine_GameObject.GetComponent<object>(this, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
		}
		return pWVar5;
	}

	private static void Despawn(Grabbable g)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Network_Items_ItemNetwork_o *this;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar4;
		MethodInfo *pMVar5;
		Wardraft_Weapons_Gun_o *pWVar6;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o *item_00;
		Wardraft_Weapons_Magazine_o *x_00;
		int iVar7;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Il2CppObject *pIStack_40;
		long lStack_38;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(g,null);
		if (bVar2) {
			return;
		}
		if (g == null) {
		LAB_029a4938:
			ThrowNullReferenceException();
		}
		item =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(item,null);
		if (bVar2) {
			this = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if ((this != null) && (this._Active_k__BackingField != false)) {
				if (item == null) goto LAB_029a4938;
				if (0 < item.itemId) {
					pMVar4 = &pIStack_40;
					pIStack_40 = 0x0;
					lStack_38 = 0;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(item,null);
					if (bVar2) {
						return;
					}
					if ((item != null) && (this.runtime != null)) {
						bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.runtime,item.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
						if (!bVar2) {
							return;
						}
						x = item._Gun_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							if ((item._Gun_k__BackingField == null) || (pWVar6 = item._Gun_k__BackingField.gun, pWVar6 == null)) goto LAB_02796464;
							x_01 = pWVar6.magazineWell;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
							item_00 = 0x0;
							if (bVar2) {
								if (x_01 == null) goto LAB_02796464;
								x_00 = x_01._Current_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
								item_00 = 0x0;
								if (bVar2) {
									if (x_01._Current_k__BackingField == null) goto LAB_02796464;
									item_00 =  UnityEngine_Component.GetComponent<object>(x_01._Current_k__BackingField,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(item_00,null);
							if (bVar2) {
								if ((item_00 == null) || (this.runtime == null)) goto LAB_02796464;
								pMVar5 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
								bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this.runtime,item_00.itemId,&pIStack_40,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
								if (bVar2) {
									if (pIStack_40 == null) goto LAB_02796464;
									iVar1 = item_00.itemId;
									iVar7 = *(int *)((long)&pIStack_40[1].klass + 4);
									Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item_00,pMVar4);
									Wardraft_Network_Items_ItemNetwork.SendDespawn(this,iVar1,iVar7,pMVar5);
								}
							}
						}
						if (this.runtime != null) {
							iVar1 = item.itemId;
							pMVar4 = &lStack_38;
							pMVar5 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
							bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this.runtime,iVar1,(Il2CppObject **)pMVar4,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
							if (bVar2) {
								if (lStack_38 == 0) goto LAB_02796464;
								iVar7 = *(int *)(lStack_38 + 0x14);
							}
							else {
								iVar7 = -1;
							}
							Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item,pMVar4);
							Wardraft_Network_Items_ItemNetwork.SendDespawn(this,iVar1,iVar7,pMVar5);
							return;
						}
					}
		LAB_02796464:
					ThrowNullReferenceException();
				}
			}
		}
		pUVar3 = UnityEngine_Component.get_gameObject(g);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pcRam0000000005e1af70 == (code *)0x0) {
			pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1af70)(0,pUVar3);
		return;
	}

	[IteratorStateMachine(typeof(HandRelease1130SelfTest.<Finish>d__24))]
	private IEnumerator Finish()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandRelease1130SelfTest_<Finish>d__24_TypeInfo,method);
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
		Wardraft_Dev_HandRelease1130SelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HandRelease1130SelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HandRelease1130SelfTest_TypeInfo.static_fields;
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

