// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SelfKillSelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1450
{
	// Fields
	public Random rnd; // 0x10
	public int damagedEvents; // 0x18
	public CombatNetwork core; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <Test>g__R|0()
	{
		double dVar1;
		System_Random_o *pSVar2;

		pSVar2 = this.rnd;
		if (pSVar2 != null) {
			dVar1 = (double)(*(pSVar2.klass.vtable)._8_NextDouble.methodPtr) (pSVar2,(pSVar2.klass.vtable)._8_NextDouble.method);
			return (float)dVar1;
		}
		ThrowNullReferenceException();
	}

	internal void <Test>b__1(LocalDamage _)
	{
		this.damagedEvents = this.damagedEvents + 1;
		return;
	}

	internal string <Test>b__2(int a)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_PlayerNames_c *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_int__object__o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_PlayerNames_StaticFields *pWVar6;
		System_Func_int__string__o *pSVar7;
		System_String_o *pSStack_40;
		System_String_o *apSStack_38 [2];
		int iStack_24;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		iStack_24 = a;
		pSStack_40 = 0x0;
		apSStack_38[0] = 0x0;
		if (a < 1) {
			return "PLAYER";
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Combat_PlayerNames.IsLocal(a,method_00);
		if (bVar2) {
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
			if (pSVar4 != null) {
				pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
				return pSVar4;
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames.cacheVersion;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
		pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		if (iVar1 != pWVar6._Version_k__BackingField) {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
			}
			if (pWVar6.cache == null) goto LAB_02c1b568;
			System_Collections_Generic_Dictionary<int,_object>.Clear(pWVar6.cache,  Method_System_Collections_Generic_Dictionary<int,_string>_Clear__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			Wardraft_Combat_PlayerNames.cacheVersion = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		}
		pSVar5 = pWVar3.static_fields.cache;
		if (pSVar5 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,a,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
			if (bVar2) {
				return apSStack_38[0];
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_PlayerNames.Custom;
			if (pSVar7 == null) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,iStack_24,pSVar7.method);
			}
			apSStack_38[0] = Wardraft_Player_NameRules.Display(pSVar4);
			if (apSStack_38[0] == null) {
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Combat_PlayerNames.departed;
				if (pSVar5 == null) goto LAB_02c1b568;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
				if (bVar2) {
					apSStack_38[0] = Wardraft_Player_NameRules.Display(pSStack_40);
				}
				if (apSStack_38[0] == null) {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
					if (pSVar5 == null) goto LAB_02c1b568;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
					if (!bVar2) {
						pSVar4 = System_Int32.ToString((int)&iStack_24);
						apSStack_38[0] = System_String.Concat("PLAYER ",pSVar4);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
						if (pSVar5 == null) goto LAB_02c1b568;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
					}
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Combat_PlayerNames.cache;
			if (pSVar5 != null) {
				System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
				return apSStack_38[0];
			}
		}
		LAB_02c1b568:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SelfKillSelfTest.<Aim>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1451
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Nullable<Vector3> target; // 0x20
	public Gun gun; // 0x30
	public Vector3 dir; // 0x38
	public HandGrabber hand; // 0x48
	public Vector3 muzzleAt; // 0x50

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
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Il2CppObject *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar16;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar5 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			iVar5 = 4;
			do {
				if ((this.target).hasValue == false) {
					fVar6 = (this.dir).x;
					fVar8 = (this.dir).y;
					fVar10 = (this.dir).z;
				}
				else {
					UVar14 = System_Nullable<Vector3>.get_Value(&this.target, Method_System_Nullable<Vector3>_get_Value__);
					if ((this.gun == null) || (pUVar2 = this.gun.muzzle, pUVar2 == null)) goto LAB_02b068c4;
					UVar15 = UnityEngine_Transform.get_position(pUVar2);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = UVar14.x - UVar15.x;
					fVar8 = UVar14.y - UVar15.y;
					fVar10 = UVar14.z - UVar15.z;
					fVar12 = SQRT(fVar10 * fVar10 + fVar6 * fVar6 + fVar8 * fVar8);
					if (fVar12 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar6 = (pUVar4.zeroVector).x;
						fVar8 = (pUVar4.zeroVector).y;
						fVar10 = (pUVar4.zeroVector).z;
					}
					else {
						fVar6 = fVar6 / fVar12;
						fVar8 = fVar8 / fVar12;
						fVar10 = fVar10 / fVar12;
					}
				}
				if (this.hand == null) {
		LAB_02b068c4:
					ThrowNullReferenceException();
				}
				pUVar2 = UnityEngine_Component.get_transform(this.hand);
				if ((this.gun == null) || (pUVar3 = this.gun.muzzle, pUVar3 == null)) goto LAB_02b068c4;
				UVar14 = UnityEngine_Transform.get_forward(pUVar3);
				UVar15.y = fVar8;
				UVar15.x = fVar6;
				UVar15.z = fVar10;
				UVar16 = UnityEngine_Quaternion.FromToRotation(UVar14,UVar15);
				fVar12 = UVar16.w;
				fVar10 = UVar16.z;
				fVar8 = UVar16.y;
				fVar6 = UVar16.x;
				if ((this.hand == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hand), pUVar3 == null)) goto LAB_02b068c4;
				UVar16 = UnityEngine_Transform.get_rotation(pUVar3);
				fVar13 = UVar16.w;
				fVar11 = UVar16.z;
				fVar9 = UVar16.y;
				fVar7 = UVar16.x;
				if (pUVar2 == null) goto LAB_02b068c4;
				UVar16.w = ((fVar12 * fVar13 - fVar6 * fVar7) - fVar8 * fVar9) - fVar10 * fVar11;
				UVar16.z = (fVar6 * fVar9 + fVar12 * fVar11 + fVar10 * fVar13) - fVar8 * fVar7;
				UVar16.y = (fVar10 * fVar7 + fVar12 * fVar9 + fVar8 * fVar13) - fVar6 * fVar11;
				UVar16.x = (fVar8 * fVar11 + fVar12 * fVar7 + fVar6 * fVar13) - fVar10 * fVar9;
				UnityEngine_Transform.set_rotation(pUVar2,UVar16);
				if ((this.hand == null) || (pUVar2 = UnityEngine_Component.get_transform(this.hand), pUVar2 == null)) goto LAB_02b068c4;
				UVar14 = UnityEngine_Transform.get_position(pUVar2);
				if ((this.gun == null) || (pUVar3 = this.gun.muzzle, pUVar3 == null)) goto LAB_02b068c4;
				fVar6 = (this.muzzleAt).x;
				fVar8 = (this.muzzleAt).y;
				fVar10 = (this.muzzleAt).z;
				UVar15 = UnityEngine_Transform.get_position(pUVar3);
				value.x = UVar14.x + (fVar6 - UVar15.x);
				value.y = UVar14.y + (fVar8 - UVar15.y);
				value.z = UVar14.z + (fVar10 - UVar15.z);
				UnityEngine_Transform.set_position(pUVar2,value);
				iVar5 = iVar5 + -1;
			} while (iVar5 != 0);
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.35);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar5 = 1;
			bVar1 = true;
		}
		this.__1__state = iVar5;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfKillSelfTest_<Aim>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class SelfKillSelfTest.<Fire>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1452
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20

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
		bool bVar1;
		Il2CppObject *__this_00;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		undefined8 uVar4;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_50;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_38;

		switch(this.__1__state) {
		case 0:
			pWVar3 = this.hand;
			this.__1__state = -1;
			uVar4 = NEON_fmov(0x3f800000,4);
			SStack_50.hasValue = false;
			SStack_50._1_3_ = 0;
			SStack_50.value.grip = 0.0;
			SStack_50.value.trigger = 0.0;
			SStack_50.value.primary = false;
			SStack_50.value.secondary = false;
			SStack_50.value._10_2_ = 0;
			SStack_50.value.stick.x = 0.0;
			SStack_50.value.stick.y = 0.0;
			WStack_38.grip = (float)uVar4;
			WStack_38.trigger = (float)((ulong)uVar4 >> 0x20);
			WStack_38.primary = false;
			WStack_38.secondary = false;
			WStack_38._10_2_ = 0;
			WStack_38.stick.x = 0.0;
			WStack_38.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 == null) {
		code_r0x02b06ab4:
				ThrowNullReferenceException();
			}
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
			this.__1__state = 1;
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar2 = 2;
			goto code_r0x02b06a8c;
		case 2:
			pWVar3 = this.hand;
			this.__1__state = -1;
			SStack_50.hasValue = false;
			SStack_50._1_3_ = 0;
			SStack_50.value.grip = 0.0;
			SStack_50.value.trigger = 0.0;
			SStack_50.value.primary = false;
			SStack_50.value.secondary = false;
			SStack_50.value._10_2_ = 0;
			SStack_50.value.stick.x = 0.0;
			SStack_50.value.stick.y = 0.0;
			WStack_38.grip = 1.0;
			WStack_38.stick.x = 0.0;
			WStack_38.stick.y = 0.0;
			WStack_38.trigger = 0.0;
			WStack_38.primary = false;
			WStack_38.secondary = false;
			WStack_38._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 == null) goto code_r0x02b06ab4;
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.25);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar2 = 3;
		code_r0x02b06a8c:
			this.__1__state = iVar2;
			bVar1 = true;
			break;
		case 3:
			bVar1 = false;
			this.__1__state = -1;
			break;
		default:
			bVar1 = false;
		}
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfKillSelfTest_<Fire>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class SelfKillSelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1453
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SelfKillSelfTest <>4__this; // 0x20
	private SelfKillSelfTest.<>c__DisplayClass18_0 <>8__1; // 0x28
	private PlayerCombatState <me>5__2; // 0x30
	private Transform <head>5__3; // 0x38
	private HandGrabber <left>5__4; // 0x40
	private HandGrabber <right>5__5; // 0x48
	private ItemNetwork <net>5__6; // 0x50
	private Vector3 <headC>5__7; // 0x58
	private Vector3 <chest>5__8; // 0x64
	private NetworkedGrabbable <glock>5__9; // 0x70
	private Gun <gun>5__10; // 0x78
	private int <selfHits0>5__11; // 0x80
	private Transform <cam>5__12; // 0x88
	private Vector3 <fwd>5__13; // 0x90
	private Vector3 <rt>5__14; // 0x9C
	private float <clear>5__15; // 0xA8
	private int <res0>5__16; // 0xAC
	private bool <pre>5__17; // 0xB0
	private MuzzleBodyHit.Result <preR>5__18; // 0xB8
	private int <hp1>5__19; // 0xE0
	private int <shRemote>5__20; // 0xE4
	private GunData <data>5__21; // 0xE8
	private Action<LocalDamage> <onDamaged>5__22; // 0xF0
	private bool <lineOk>5__23; // 0xF8
	private int <firstPart>5__24; // 0xFC
	private int <wounds0>5__25; // 0x100
	private int <flesh0>5__26; // 0x104
	private int <ev0>5__27; // 0x108
	private int <sh0>5__28; // 0x10C
	private int <suicides>5__29; // 0x110
	private int <sh>5__30; // 0x114
	private int <gore0>5__31; // 0x118
	private string <ammo>5__32; // 0x120
	private LocalPlayerLife <life>5__33; // 0x128
	private float <until>5__34; // 0x130
	private float <w>5__35; // 0x134
	[TupleElementNames(new[] { "pos", "aim", "what" })]
	private ValueTuple<Vector3, Vector3, string>[] <>7__wrap35; // 0x138
	private int <>7__wrap36; // 0x140
	[TupleElementNames(new[] { "pos", "aim", "what" })]
	private ValueTuple<Vector3, Vector3, string> <p>5__38; // 0x148
	private int <hp>5__39; // 0x168
	private Vector3 <start>5__40; // 0x16C
	private Vector3 <dir>5__41; // 0x178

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
		UnityEngine_Vector3_o *pUVar1;
		float *pfVar2;
		UnityEngine_LayerMask_o UVar3;
		uint uVar4;
		UnityEngine_Vector3_o p2;
		System_Nullable_Vector3__o target;
		System_Nullable_Vector3__o target_00;
		undefined1 *puVar5;
		UnityEngine_Vector3_c *pUVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		int iVar13;
		UnityEngine_Object_o *x;
		Wardraft_Dev_SelfKillSelfTest_c *pWVar14;
		Wardraft_Combat_PlayerCombatState_o *pWVar15;
		UnityEngine_Transform_o *__this_00;
		System_Action_LocalDamage__o *__this_01;
		System_Object_array *pSVar16;
		long lVar17;
		UnityEngine_Transform_o *pUVar18;
		System_Func_int__string__o *nameOf;
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *pSVar19;
		System_Collections_IEnumerator_o *pSVar20;
		Wardraft_Combat_CombatSettings_o *pWVar21;
		Il2CppObject *pIVar22;
		System_String_o *pSVar23;
		System_Random_o *pSVar24;
		Wardraft_Combat_MatchStats_Line_o *pWVar25;
		Il2CppObject *pIVar26;
		Il2CppObject *arg2;
		undefined8 uVar27;
		Wardraft_Combat_PlayerHitboxes_o *pWVar28;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		Wardraft_Weapons_GunData_o *pWVar29;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar30;
		UnityEngine_Vector3_o *pUVar31;
		MethodInfo *in_x4;
		undefined4 uVar32;
		System_Single_array *pSVar33;
		Wardraft_Weapons_MagazineWell_o *pWVar34;
		Wardraft_Combat_CombatNetwork_o *pWVar35;
		Wardraft_Interaction_HandGrabber_o *pWVar36;
		Wardraft_Network_Items_NetworkedGun_o *pWVar37;
		undefined8 uVar38;
		UnityEngine_Vector3_StaticFields *pUVar39;
		undefined4 uVar40;
		System_ValueTuple_Vector3__Vector3__string__array *pSVar41;
		long lVar42;
		System_Text_StringBuilder_o *pSVar43;
		Wardraft_Dev_SelfKillSelfTest_o *__this_02;
		Wardraft_Weapons_GunData_o **ppWVar44;
		Wardraft_Combat_CorpseView_o *pWVar45;
		Wardraft_Network_Items_ItemNetwork_o *pWVar46;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar47;
		Wardraft_Weapons_Bullet_o *pWVar48;
		Wardraft_Combat_CombatNetwork_o **ppWVar49;
		Wardraft_Weapons_Magazine_o *pWVar50;
		Wardraft_Combat_LocalPlayerLife_o *pWVar51;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar52;
		System_Random_o **ppSVar53;
		System_String_o **ppSVar54;
		Wardraft_Weapons_Gun_o *pWVar55;
		char cVar56;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar57;
		Wardraft_Dev_SelfKillSelfTest___c__DisplayClass18_0_o *pWVar58;
		Wardraft_Combat_MatchStats_o *pWVar59;
		uint uVar60;
		UnityEngine_Transform_o **ppUVar61;
		Wardraft_Combat_WoundMarks_o *pWVar62;
		Wardraft_Combat_PlayerCombatState_o **ppWVar63;
		undefined4 uVar64;
		float fVar65;
		undefined4 uVar66;
		float fVar67;
		undefined4 uVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		undefined4 uVar71;
		undefined4 uVar72;
		undefined4 uVar81;
		double dVar73;
		undefined4 uVar82;
		undefined4 uVar83;
		undefined4 uVar84;
		undefined4 uVar85;
		undefined8 uVar74;
		double dVar75;
		undefined8 uVar76;
		undefined8 uVar77;
		undefined8 uVar78;
		undefined4 uVar86;
		undefined8 uVar79;
		undefined4 uVar87;
		undefined8 uVar80;
		float fVar88;
		float fVar89;
		undefined4 uVar90;
		undefined4 uVar91;
		undefined4 uVar92;
		undefined4 uVar93;
		undefined4 uVar94;
		undefined4 uVar95;
		undefined4 uVar96;
		undefined4 uVar99;
		undefined4 uVar100;
		undefined4 uVar101;
		undefined8 uVar97;
		undefined4 uVar102;
		undefined8 uVar98;
		undefined4 uVar103;
		undefined4 uVar104;
		undefined4 uVar105;
		undefined4 uVar106;
		undefined4 uVar107;
		undefined4 uVar108;
		float fVar109;
		undefined4 uVar110;
		undefined4 uVar111;
		float fVar112;
		undefined4 uVar113;
		undefined4 uVar114;
		undefined4 uVar115;
		undefined4 uVar116;
		undefined4 uVar117;
		undefined4 uVar118;
		undefined4 uVar119;
		undefined4 uVar120;
		undefined4 uVar121;
		undefined4 uVar122;
		undefined4 uVar123;
		undefined4 uVar124;
		undefined4 uVar125;
		undefined4 uVar126;
		undefined4 uVar127;
		undefined4 uVar128;
		undefined4 uVar129;
		undefined4 uVar130;
		undefined4 uVar131;
		undefined4 uVar132;
		undefined4 uVar133;
		undefined4 uVar134;
		undefined4 uVar135;
		undefined4 uVar136;
		undefined4 uVar145;
		undefined8 uVar137;
		ulong uVar138;
		ulong uVar139;
		ulong uVar140;
		undefined8 uVar141;
		undefined8 uVar142;
		undefined8 uVar143;
		ulong uVar144;
		undefined4 uVar146;
		undefined4 uVar149;
		undefined8 uVar147;
		undefined8 uVar148;
		undefined4 uVar150;
		undefined4 uVar151;
		undefined4 uVar152;
		undefined4 uVar153;
		undefined4 uVar154;
		undefined4 uVar155;
		undefined4 uVar156;
		undefined4 uVar159;
		undefined8 uVar157;
		undefined8 uVar158;
		undefined4 uVar160;
		undefined4 uVar162;
		undefined8 uVar161;
		float fVar163;
		float fVar164;
		undefined4 uVar165;
		undefined4 uVar166;
		float fVar167;
		float fVar168;
		undefined4 uVar169;
		undefined4 uVar170;
		undefined4 uVar171;
		undefined4 uVar173;
		undefined8 uVar172;
		undefined4 uVar174;
		undefined4 uVar175;
		undefined4 uVar176;
		undefined8 uVar177;
		undefined4 uVar178;
		float fVar179;
		undefined4 uVar180;
		float fVar181;
		undefined4 uVar186;
		undefined8 uVar182;
		undefined8 uVar183;
		undefined8 uVar184;
		undefined8 uVar185;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o p1;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar187;
		UnityEngine_Vector3_o UVar188;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Vector3_o UVar189;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o muzzleAt;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o muzzleAt_00;
		UnityEngine_Vector3_o muzzleAt_01;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o a_02;
		UnityEngine_Vector3_o a_03;
		UnityEngine_Vector3_o a_04;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o muzzleAt_02;
		UnityEngine_Quaternion_o UVar190;
		UnityEngine_Vector3_o q1;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o b_03;
		UnityEngine_Vector3_o b_04;
		UnityEngine_Vector3_o dir_01;
		float fStack_518;
		float fStack_504;
		undefined8 uStack_4d0;
		Wardraft_Combat_KillInfo_o WStack_4b0;
		undefined8 uStack_490;
		undefined8 uStack_488;
		undefined8 uStack_480;
		System_String_o *pSStack_478;
		undefined8 uStack_470;
		undefined8 uStack_468;
		undefined8 uStack_460;
		System_String_o *pSStack_458;
		undefined8 uStack_450;
		undefined8 uStack_448;
		undefined8 uStack_440;
		System_String_o *pSStack_438;
		undefined8 uStack_430;
		undefined8 uStack_428;
		undefined8 uStack_420;
		System_String_o *pSStack_418;
		undefined8 uStack_410;
		undefined8 uStack_408;
		undefined8 uStack_400;
		System_String_o *pSStack_3f8;
		undefined8 uStack_3f0;
		undefined8 uStack_3e8;
		undefined8 uStack_3e0;
		System_String_o *pSStack_3d8;
		undefined8 uStack_3d0;
		undefined8 uStack_3c8;
		undefined8 uStack_3c0;
		System_String_o *pSStack_3b8;
		undefined8 uStack_3b0;
		undefined8 uStack_3a8;
		undefined8 uStack_3a0;
		System_String_o *pSStack_398;
		undefined8 uStack_390;
		undefined8 uStack_388;
		undefined8 uStack_380;
		System_String_o *pSStack_378;
		undefined8 uStack_370;
		undefined8 uStack_368;
		undefined8 uStack_360;
		System_String_o *pSStack_358;
		undefined8 uStack_350;
		undefined8 uStack_348;
		undefined8 uStack_340;
		System_String_o *pSStack_338;
		undefined8 uStack_330;
		undefined8 uStack_328;
		undefined8 uStack_320;
		System_String_o *pSStack_318;
		undefined8 uStack_310;
		undefined8 uStack_308;
		undefined8 uStack_300;
		System_String_o *pSStack_2f8;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_2f0;
		undefined4 uStack_2dc;
		System_String_o *pSStack_2d8;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_2d0;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_2b8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_2a0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_270;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_240;
		System_Nullable_Vector3__o SStack_210;
		System_String_o *pSStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		int iStack_1d4;
		undefined1 auStack_1d0 [12];
		int iStack_1c4;
		UnityEngine_Vector3_o UStack_1c0;
		UnityEngine_Vector3_o UStack_1b0;
		Wardraft_Weapons_ShotContext_o WStack_1a0;
		float fStack_174;
		UnityEngine_Vector3_o UStack_170;
		UnityEngine_Vector3_o UStack_160;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_150;
		undefined8 uStack_120;
		UnityEngine_Vector3_o UStack_118;
		int iStack_108;
		undefined1 auStack_104 [4];
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		undefined1 auStack_e0 [12];
		int iStack_d4;
		undefined1 auStack_d0 [12];
		float fStack_c4;
		undefined1 auStack_c0 [12];
		float fStack_b4;
		undefined1 auStack_b0 [12];
		float fStack_a4;

		stack0xffffffffffffff58 = 0;
		auStack_b0._0_4_ = 0.0;
		auStack_b0._4_4_ = 0.0;
		stack0xffffffffffffff48 = 0;
		auStack_c0._0_4_ = 0.0;
		auStack_c0._4_4_ = 0.0;
		stack0xffffffffffffff38 = 0;
		auStack_d0._0_4_ = 0.0;
		auStack_d0._4_4_ = 0.0;
		stack0xffffffffffffff28 = 0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		_iStack_108 = 0;
		UStack_118.z = 0.0;
		UStack_118.x = 0.0;
		UStack_118.y = 0.0;
		uStack_120 = 0;
		UStack_160.z = 0.0;
		UStack_160.x = 0.0;
		UStack_160.y = 0.0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		fStack_174 = 0.0;
		WStack_1a0._32_8_ = 0;
		UStack_1b0.z = 0.0;
		UStack_1b0.x = 0.0;
		UStack_1b0.y = 0.0;
		UStack_1c0.z = 0.0;
		UStack_1c0.x = 0.0;
		UStack_1c0.y = 0.0;
		stack0xfffffffffffffe38 = 0;
		auStack_1d0._0_4_ = 0.0;
		auStack_1d0._4_4_ = 0.0;
		WStack_150.reserve = 0;
		WStack_150._44_4_ = 0;
		WStack_150.grabWith = 0x0;
		WStack_150.exactPose = false;
		WStack_150._25_7_ = 0;
		WStack_150.chambered = false;
		WStack_150._17_3_ = 0;
		WStack_150.rounds = 0;
		WStack_150.insertMag = 0x0;
		WStack_150.holdStill = false;
		WStack_150._1_3_ = 0;
		WStack_150.tag = 0;
		WStack_1a0.gun = 0x0;
		WStack_1a0.data = 0x0;
		WStack_1a0.origin.y = 0.0;
		WStack_1a0.origin.z = 0.0;
		WStack_1a0.sequence = 0;
		WStack_1a0._18_2_ = 0;
		WStack_1a0.origin.x = 0.0;
		iStack_1d4 = 0;
		if (0x18 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar58 =  func_0x02600c80(Wardraft_Dev_SelfKillSelfTest_<>c__DisplayClass18_0_TypeInfo);
			System_Object.ctor(pWVar58);
			this.__8__1 = pWVar58;
			func_0x026009b8(&this.__8__1,pWVar58);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest._Running_k__BackingField = true;
			if (__this_02 != null) {
				__this_02.failures = 0;
				pSVar43 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar43,"=== Self-kill self-test ===\n");
				__this_02.report = pSVar43;
				func_0x026009b8(&__this_02.report,pSVar43);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar11 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar11) {
					if (x == null) break;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				pWVar14 = Wardraft_Dev_SelfKillSelfTest_TypeInfo;
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar14 = func_0x02600b6c();
				}
				Wardraft_Dev_SelfKillSelfTest.StopXR(pWVar14);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			pWVar58 = this.__8__1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar58 == null) break;
			ppWVar49 = &pWVar58.core;
			*ppWVar49 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar49);
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar15 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar63 = &this._me_5__2;
			*ppWVar63 = pWVar15;
			func_0x026009b8(ppWVar63,pWVar15);
			pUVar18 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
			ppUVar61 = &this._head_5__3;
			*ppUVar61 = pUVar18;
			func_0x026009b8(ppUVar61,pUVar18);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__4,&this._right_5__5,in_x2);
			ppWVar57 = &this._net_5__6;
			*ppWVar57 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar57);
			if (this.__8__1 == null) break;
			if (this.__8__1.core != null) {
				pWVar15 = *ppWVar63;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pWVar15,null);
				if (!bVar11) {
					pUVar18 = *ppUVar61;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pUVar18,null);
					if (!bVar11) {
						pWVar36 = this._left_5__4;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pWVar36,null);
						if (!bVar11) {
							pWVar36 = this._right_5__5;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Equality(pWVar36,null);
							if ((!bVar11) && (*ppWVar57 != null)) goto code_r0x02b0727c;
						}
					}
				}
			}
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,false,"needs the spawned local player (+ hands)",in_x3);
			goto code_r0x02b095bc;
		case 2:
			this.__1__state = -1;
		code_r0x02b0727c:
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			if ((pWVar35._LocalDead_k__BackingField != false) || (bVar11 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar35), bVar11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar13 = 2;
				goto code_r0x02b0b87c;
			}
			pWVar36 = this._left_5__4;
			if (pWVar36 == null) break;
			if (pWVar36._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar36);
			}
			pWVar36 = this._right_5__5;
			if (pWVar36 == null) break;
			if (pWVar36._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar36);
			}
			if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) break;
			Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,0,&this._headC_5__7,&UStack_100,&fStack_a4);
			if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) break;
			Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,1,auStack_b0,&this._chest_5__8,&fStack_b4);
			if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) break;
			Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,7,auStack_c0,&UStack_100,&fStack_c4);
			if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) break;
			Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,4,auStack_d0,&UStack_100,(float *)auStack_104);
			pWVar58 = this.__8__1;
			pSVar24 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(pSVar24,5);
			if (pWVar58 == null) break;
			ppSVar53 = &pWVar58.rnd;
			*ppSVar53 = pSVar24;
			func_0x026009b8(ppSVar53,pSVar24);
			iVar13 = 0;
			iVar12 = 3000;
			do {
				UVar189 = UnityEngine_Random.get_onUnitSphere();
				fVar163 = UVar189.z;
				fVar167 = UVar189.y;
				fVar67 = UVar189.x;
				UVar189 = UnityEngine_Random.get_onUnitSphere();
				fVar164 = fVar167 * UVar189.z - fVar163 * UVar189.y;
				fVar168 = fVar163 * UVar189.x - fVar67 * UVar189.z;
				fVar179 = fVar67 * UVar189.y - fVar167 * UVar189.x;
				UStack_100.y = fVar168;
				UStack_100.x = fVar164;
				UStack_100.z = fVar179;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar65 = SQRT(fVar179 * fVar179 + fVar164 * fVar164 + fVar168 * fVar168);
				if (fVar65 <= 1e-05) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar164 = (pUVar39.zeroVector).x;
					fVar168 = (pUVar39.zeroVector).y;
					fVar179 = (pUVar39.zeroVector).z;
				}
				else {
					fVar164 = fVar164 / fVar65;
					fVar168 = fVar168 / fVar65;
					fVar179 = fVar179 / fVar65;
				}
				fVar65 = fStack_a4;
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((this.__8__1 == null) || (pSVar24 = this.__8__1.rnd, pSVar24 == null)) goto code_r0x02b0c54c;
				fVar89 = Wardraft_Combat_SelfHit.Shrink;
				dVar73 = (double)(*(pSVar24.klass.vtable)._8_NextDouble.methodPtr) (pSVar24,(pSVar24.klass.vtable)._8_NextDouble.method);
				if ((this.__8__1 == null) || (pSVar24 = this.__8__1.rnd, pSVar24 == null)) goto code_r0x02b0c54c;
				fVar109 = (this._headC_5__7).x;
				fVar88 = (this._headC_5__7).y;
				fVar181 = (this._headC_5__7).z;
				dVar75 = (double)(*(pSVar24.klass.vtable)._8_NextDouble.methodPtr) (pSVar24,(pSVar24.klass.vtable)._8_NextDouble.method);
				if (this._me_5__2 == null) goto code_r0x02b0c54c;
				fVar89 = fVar65 * (fVar89 + 0.02) + (float)dVar73 * 0.05;
				fVar65 = (float)dVar75 * 0.3 + 0.12;
				a_00.x = (fVar109 + fVar164 * fVar89) - fVar67 * fVar65;
				a_00.y = (fVar88 + fVar168 * fVar89) - fVar167 * fVar65;
				a_00.z = (fVar181 + fVar179 * fVar89) - fVar163 * fVar65;
				b_00.z = fVar163 * 3.0 + a_00.z;
				b_00.y = fVar167 * 3.0 + a_00.y;
				b_00.x = fVar67 * 3.0 + a_00.x;
				bVar11 = Wardraft_Combat_SelfHit.TryHit(this._me_5__2.hitboxes,a_00,b_00,&iStack_108,&UStack_100,&UStack_118, -1,0);
				iVar12 = iVar12 + -1;
				iVar13 = iVar13 + (uint)(bVar11 && iStack_108 == 0);
			} while (iVar12 != 0);
			fStack_518 = 4.2039e-42;
			uVar60 = 0;
			do {
				bVar11 = (uVar60 & 1) != 0;
				pfVar2 = (float *)auStack_c0;
				if (bVar11) {
					pfVar2 = (float *)auStack_d0;
				}
				fVar67 = *pfVar2;
				pfVar2 = (float *)auStack_c0;
				if (bVar11) {
					pfVar2 = (float *)auStack_d0;
				}
				fVar167 = *(float *)((ulong)pfVar2 | 4);
				puVar5 = auStack_c0;
				if (bVar11) {
					puVar5 = auStack_d0;
				}
				fVar179 = *(float *)(puVar5 + 8);
				UVar189 = UnityEngine_Random.get_insideUnitSphere();
				fVar163 = fStack_c4;
				fStack_504 = (this._chest_5__8).x;
				fVar164 = (this._chest_5__8).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_504 = fVar67 - fStack_504;
				fVar164 = fVar179 - fVar164;
				fVar168 = SQRT(fVar164 * fVar164 + fStack_504 * fStack_504 + 0.0);
				if (fVar168 <= 1e-05) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_504 = (pUVar39.zeroVector).x;
					fVar65 = (pUVar39.zeroVector).y;
					fVar164 = (pUVar39.zeroVector).z;
				}
				else {
					fStack_504 = fStack_504 / fVar168;
					fVar65 = 0.0 / fVar168;
					fVar164 = fVar164 / fVar168;
				}
				UVar188 = UnityEngine_Random.get_insideUnitSphere();
				fStack_504 = fStack_504 + UVar188.x * 0.4;
				fVar65 = fVar65 + UVar188.y * 0.4;
				fVar164 = fVar164 + UVar188.z * 0.4;
				UStack_118.y = fVar65;
				UStack_118.x = fStack_504;
				UStack_118.z = fVar164;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar168 = SQRT(fVar164 * fVar164 + fStack_504 * fStack_504 + fVar65 * fVar65);
				if (fVar168 <= 1e-05) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_504 = (pUVar39.zeroVector).x;
					fVar65 = (pUVar39.zeroVector).y;
					fVar164 = (pUVar39.zeroVector).z;
				}
				else {
					fStack_504 = fStack_504 / fVar168;
					fVar65 = fVar65 / fVar168;
					fVar164 = fVar164 / fVar168;
				}
				fVar109 = fVar67 + UVar189.x * fVar163 * 0.9;
				fVar168 = (this._chest_5__8).x - fVar109;
				fVar88 = fVar167 + UVar189.y * fVar163 * 0.9;
				fVar89 = (this._chest_5__8).y - fVar88;
				UStack_118.y = fVar89;
				UStack_118.x = fVar168;
				fVar181 = fVar179 + UVar189.z * fVar163 * 0.9;
				fVar163 = (this._chest_5__8).z - fVar181;
				UStack_118.z = fVar163;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar112 = SQRT(fVar163 * fVar163 + fVar168 * fVar168 + fVar89 * fVar89);
				if (fVar112 <= 1e-05) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar168 = (pUVar39.zeroVector).x;
					fVar89 = (pUVar39.zeroVector).y;
					fVar163 = (pUVar39.zeroVector).z;
				}
				else {
					fVar168 = fVar168 / fVar112;
					fVar89 = fVar89 / fVar112;
					fVar163 = fVar163 / fVar112;
				}
				if ((fVar164 * fVar163 + fStack_504 * fVar168 + fVar65 * fVar89 <= 0.2) && (0.0 <= (fVar181 - fVar179) * fVar164 + (fVar109 - fVar67) * fStack_504 + (fVar88 - fVar167) * fVar65)) {
					if (this._me_5__2 == null) goto code_r0x02b0c54c;
					pWVar28 = this._me_5__2.hitboxes;
					if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					b_01.x = fVar109 + fStack_504 * 3.0;
					b_01.y = fVar88 + fVar65 * 3.0;
					b_01.z = fVar181 + fVar164 * 3.0;
					fStack_518 = (float)((int)fStack_518 + 1);
					a_01.y = fVar88;
					a_01.x = fVar109;
					a_01.z = fVar181;
					bVar11 = Wardraft_Combat_SelfHit.TryHit(pWVar28,a_01,b_01,(int *)((long)&uStack_120 + 4),&UStack_118,&UStack_100,-1,0);
					if (bVar11) {
						iVar12 = 7;
						if ((uVar60 & 1) != 0) {
							iVar12 = 4;
						}
						if (uStack_120._4_4_ == iVar12) {
							iVar13 = iVar13 + 1;
						}
					}
				}
				uVar60 = uVar60 + 1;
			} while (uVar60 != 2000);
			SStack_210._0_4_ = fStack_518;
			pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
			WStack_270._0_4_ = iVar13;
			pIVar26 = func_0x02600b74(int_TypeInfo,&WStack_270);
			pMVar30 = 0x0;
			pSVar23 = System_String.Format("{0} analytic near-misses (grazing the head, muzzle in / next to your own hands): {1} false self-hits",pIVar22,pIVar26);
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,iVar13 == 0,pSVar23,pMVar30);
			if (this._me_5__2 == null) break;
			uVar158._0_4_ = (this._headC_5__7).x;
			uVar158._4_4_ = (this._headC_5__7).y;
			fVar167 = (this._headC_5__7).z;
			pWVar28 = this._me_5__2.hitboxes;
			uVar98 = uVar158;
			fVar67 = fVar167;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				uVar98._0_4_ = (this._headC_5__7).x;
				uVar98._4_4_ = (this._headC_5__7).y;
				fVar67 = (this._headC_5__7).z;
			}
			pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar113 = (pUVar39.rightVector).x;
			uVar127 = (pUVar39.rightVector).y;
			fVar163 = (pUVar39.rightVector).z * 0.02;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			uVar114 = (pUVar39.forwardVector).x;
			uVar128 = (pUVar39.forwardVector).y;
			fVar164 = (pUVar39.forwardVector).z;
			a_02.x = (float)(undefined4)uVar158 + (float)uVar113 * 0.02;
			a_02.y = (float)uVar158._4_4_ + (float)uVar127 * 0.02;
			b_02.x = (float)uVar98 + (float)uVar113 * 0.02 + (float)uVar114 + (float)uVar114;
			b_02.y = (float)((ulong)uVar98 >> 0x20) + (float)uVar127 * 0.02 + (float)uVar128 + (float)uVar128;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar31 = &UStack_118;
			a_02.z = fVar167 + fVar163;
			b_02.z = fVar67 + fVar163 + fVar164 + fVar164;
			bVar11 = Wardraft_Combat_SelfHit.TryHit(pWVar28,a_02,b_02,&iStack_d4,&UStack_100,pUVar31,-1,0);
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11 && iStack_d4 == 0,"contact shot (muzzle in your head): a headshot",pUVar31);
			if (this._me_5__2 == null) break;
			pWVar28 = this._me_5__2.hitboxes;
			uVar153 = (this._chest_5__8).x;
			uVar155 = (this._chest_5__8).y;
			fVar167 = (this._chest_5__8).z;
			uVar160 = (this._headC_5__7).x;
			uVar162 = (this._headC_5__7).y;
			fVar67 = (this._headC_5__7).z;
			fVar163 = (float)uVar153 - (float)uVar160;
			fVar164 = (float)uVar155 - (float)uVar162;
			fVar67 = fVar167 - fVar67;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar179 = SQRT(fVar67 * fVar67 + fVar163 * fVar163 + fVar164 * fVar164);
			if (fVar179 <= 1e-05) {
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar76._0_4_ = (pUVar39.zeroVector).x;
				uVar76._4_4_ = (pUVar39.zeroVector).y;
				fVar67 = (pUVar39.zeroVector).z;
			}
			else {
				uVar76 = CONCAT44(fVar164 / fVar179,fVar163 / fVar179);
				fVar67 = fVar67 / fVar179;
			}
			pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar115 = (pUVar39.forwardVector).x;
			uVar129 = (pUVar39.forwardVector).y;
			fVar164 = (pUVar39.forwardVector).z;
			fVar163 = fVar164 * fStack_b4;
			a_03.x = (float)uVar153 + (float)uVar76 * 0.0 + (float)uVar115 * fStack_b4 * 0.8;
			a_03.y = (float)uVar155 + (float)((ulong)uVar76 >> 0x20) * 0.0 + (float)uVar129 * fStack_b4 * 0.8;
			fVar168 = (this._chest_5__8).x;
			fVar179 = (this._chest_5__8).y;
			fVar65 = (this._chest_5__8).z;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar31 = &UStack_100;
			in_x4 = 0xffffffff;
			a_03.z = fVar167 + fVar67 * 0.0 + fVar163 * 0.8;
			b_03.y = fVar179 + (float)uVar129 * 3.0;
			b_03.x = fVar168 + (float)uVar115 * 3.0;
			b_03.z = fVar65 + fVar164 * 3.0;
			bVar11 = Wardraft_Combat_SelfHit.TryHit(pWVar28,a_03,b_03,(int *)&uStack_120,&UStack_118,pUVar31,-1,0);
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,(bool)(~bVar11 & 1),"muzzle touching the chest, pointing away: nothing",pUVar31);
			fVar67 = UnityEngine_Time.get_time();
			this._w_5__35 = fVar67 + 15.0;
			goto code_r0x02b072c0;
		case 3:
			this.__1__state = -1;
		code_r0x02b072c0:
			pWVar58 = this.__8__1;
			if ((pWVar58 != null) && (pWVar58.core != null)) {
				if (pWVar58.core._LocalDead_k__BackingField != false) {
					fVar67 = UnityEngine_Time.get_time();
					if (fVar67 < this._w_5__35) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar13 = 3;
						goto code_r0x02b0b87c;
					}
					pWVar58 = this.__8__1;
					if (pWVar58 == null) break;
				}
				if (pWVar58.core != null) {
					iVar13 = pWVar58.core._LocalHealth_k__BackingField;
					pWVar21 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar21 != null) {
						if (iVar13 < pWVar21.maxHealth) {
							if (this.__8__1 != null) {
								pWVar35 = this.__8__1.core;
								UStack_100.z = 0.0;
								UStack_100.x = 0.0;
								UStack_100.y = 0.0;
								if (pWVar35 != null) {
									Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar35,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar13 = 4;
									goto code_r0x02b0b87c;
								}
							}
						}
						else {
		code_r0x02b09800:
							if (this._right_5__5 != null) {
								pWVar46 = this._net_5__6;
								pUVar18 = UnityEngine_Component.get_transform(this._right_5__5);
								if (pUVar18 != null) {
									UVar189 = UnityEngine_Transform.get_position(pUVar18);
									if ((this._right_5__5 != null) && (pUVar18 = UnityEngine_Component.get_transform(this._right_5__5), pUVar18 != null)) {
										UVar190 = UnityEngine_Transform.get_rotation(pUVar18);
										WStack_150.exactPose = true;
										WStack_150._25_7_ = 0;
										WStack_150.reserve = 0;
										WStack_150._44_4_ = 0;
										WStack_150.grabWith = 0x0;
										WStack_150.insertMag = 0x0;
										WStack_150.holdStill = false;
										WStack_150._1_3_ = 0;
										WStack_150.tag = 0;
										WStack_150.chambered = false;
										WStack_150._17_3_ = 0;
										WStack_150.rounds = -1;
										SStack_210.value.y = 0.0;
										SStack_210.value.z = 0.0;
										SStack_210._0_4_ = 0.0;
										SStack_210.value.x = 0.0;
										uStack_1f8._0_1_ = true;
										uStack_1f8._1_7_ = 0;
										pSStack_200 = 0xffffffff00000000;
										uStack_1e8 = 0;
										uStack_1f0 = 0;
										if (pWVar46 != null) {
											WStack_240.holdStill = false;
											WStack_240._1_3_ = 0;
											WStack_240.tag = 0;
											WStack_240.insertMag = 0x0;
											WStack_240.exactPose = true;
											WStack_240._25_7_ = 0;
											WStack_240.chambered = false;
											WStack_240._17_3_ = 0;
											WStack_240.rounds = -1;
											WStack_240.reserve = 0;
											WStack_240._44_4_ = 0;
											WStack_240.grabWith = 0x0;
											pWVar52 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar46,"GlockMag",UVar189,UVar190,&WStack_240);
											if (this._right_5__5 != null) {
												pWVar46 = this._net_5__6;
												pUVar18 = UnityEngine_Component.get_transform(this._right_5__5);
												if (pUVar18 != null) {
													UVar189 = UnityEngine_Transform.get_position(pUVar18);
													if ((this._right_5__5 != null) && (pUVar18 = UnityEngine_Component.get_transform(this._right_5__5), pUVar18 != null)) {
														UVar190 = UnityEngine_Transform.get_rotation(pUVar18);
														WStack_150.chambered = false;
														WStack_150._17_3_ = 0;
														WStack_150.rounds = 0;
														WStack_150.holdStill = false;
														WStack_150._1_3_ = 0;
														WStack_150.tag = 0;
														WStack_150.reserve = 0;
														WStack_150._44_4_ = 0;
														WStack_150.grabWith = 0x0;
														WStack_150.exactPose = true;
														WStack_150._25_7_ = 0;
														WStack_150.insertMag = pWVar52;
														func_0x026009b8((ulong)&WStack_150 | 8,pWVar52);
														WStack_150.chambered = true;
														uVar27 = WStack_150._16_8_;
														WStack_270.insertMag = WStack_150.insertMag;
														WStack_270.holdStill = WStack_150.holdStill;
														WStack_270._1_3_ = WStack_150._1_3_;
														WStack_270.tag = WStack_150.tag;
														WStack_270.exactPose = WStack_150.exactPose;
														WStack_270._25_7_ = WStack_150._25_7_;
														WStack_270.chambered = true;
														WStack_270._17_3_ = WStack_150._17_3_;
														WStack_270.rounds = WStack_150.rounds;
														WStack_270.reserve = WStack_150.reserve;
														WStack_270._44_4_ = WStack_150._44_4_;
														WStack_270.grabWith = WStack_150.grabWith;
														WStack_150._16_8_ = uVar27;
														if (pWVar46 != null) {
															WStack_2a0.insertMag = WStack_150.insertMag;
															WStack_2a0.holdStill = WStack_150.holdStill;
															WStack_2a0._1_3_ = WStack_150._1_3_;
															WStack_2a0.tag = WStack_150.tag;
															WStack_2a0.exactPose = WStack_150.exactPose;
															WStack_2a0._25_7_ = WStack_150._25_7_;
															WStack_2a0.chambered = true;
															WStack_2a0._17_3_ = WStack_150._17_3_;
															WStack_2a0.rounds = WStack_150.rounds;
															WStack_2a0.reserve = WStack_150.reserve;
															WStack_2a0._44_4_ = WStack_150._44_4_;
															WStack_2a0.grabWith = WStack_150.grabWith;
															pWVar52 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar46,"Glock",UVar189,UVar190, &WStack_2a0);
															ppWVar47 = &this._glock_5__9;
															*ppWVar47 = pWVar52;
															func_0x026009b8(ppWVar47,pWVar52);
															if ((*ppWVar47 != null) && (this._right_5__5 != null)) {
																Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__5,  (*ppWVar47)._Grabbable_k__BackingField);
																pWVar36 = this._right_5__5;
																SStack_2b8.value.trigger = 0.0;
																SStack_2b8.value.primary = false;
																SStack_2b8.value.secondary = false;
																SStack_2b8.value._10_2_ = 0;
																SStack_2b8.hasValue = false;
																SStack_2b8._1_3_ = 0;
																SStack_2b8.value.grip = 0.0;
																SStack_2b8.value.stick.x = 0.0;
																SStack_2b8.value.stick.y = 0.0;
																WStack_2f0.grip = 1.0;
																WStack_2f0.stick.x = 0.0;
																WStack_2f0.stick.y = 0.0;
																WStack_2f0.trigger = 0.0;
																WStack_2f0.primary = false;
																WStack_2f0.secondary = false;
																WStack_2f0._10_2_ = 0;
																System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_2b8,&WStack_2f0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																if (pWVar36 != null) {
																	(pWVar36._Simulated_k__BackingField).value.stick = SStack_2b8.value.stick;
																	(pWVar36._Simulated_k__BackingField).value.trigger = SStack_2b8.value.trigger;
																	(pWVar36._Simulated_k__BackingField).value.primary = SStack_2b8.value.primary;
																	(pWVar36._Simulated_k__BackingField).value.secondary = SStack_2b8.value.secondary;
																	*(undefined2 *) &(pWVar36._Simulated_k__BackingField).value.field_0xa = SStack_2b8.value._10_2_;
																	(pWVar36._Simulated_k__BackingField).hasValue = SStack_2b8.hasValue;
																	*(undefined3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = SStack_2b8._1_3_;
																	(pWVar36._Simulated_k__BackingField).value.grip = SStack_2b8.value.grip;
																	pWVar36 = this._left_5__4;
																	SStack_2d0.value.trigger = 0.0;
																	SStack_2d0.value.primary = false;
																	SStack_2d0.value.secondary = false;
																	SStack_2d0.value._10_2_ = 0;
																	SStack_2d0.hasValue = false;
																	SStack_2d0._1_3_ = 0;
																	SStack_2d0.value.grip = 0.0;
																	SStack_2d0.value.stick.x = 0.0;
																	SStack_2d0.value.stick.y = 0.0;
																	WStack_2f0.primary = false;
																	WStack_2f0.secondary = false;
																	WStack_2f0._10_2_ = 0;
																	WStack_2f0.stick.x = 0.0;
																	WStack_2f0.grip = 0.0;
																	WStack_2f0.trigger = 0.0;
																	WStack_2f0.stick.y = 0.0;
																	System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_2d0,&WStack_2f0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																	if (pWVar36 != null) {
																		(pWVar36._Simulated_k__BackingField).value.stick = SStack_2d0.value.stick;
																		(pWVar36._Simulated_k__BackingField).value.trigger = SStack_2d0.value.trigger;
																		(pWVar36._Simulated_k__BackingField).value.primary = SStack_2d0.value.primary;
																		(pWVar36._Simulated_k__BackingField).value.secondary = SStack_2d0.value.secondary;
																		*(undefined2 *) &(pWVar36._Simulated_k__BackingField).value.field_0xa = SStack_2d0.value._10_2_;
																		(pWVar36._Simulated_k__BackingField).hasValue = SStack_2d0.hasValue;
																		*(undefined3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = SStack_2d0._1_3_;
																		(pWVar36._Simulated_k__BackingField).value.grip = SStack_2d0.value.grip;
																		if ((*ppWVar47 != null) && (pWVar37 = (*ppWVar47)._Gun_k__BackingField, pWVar37 != null)) {
																			this._gun_5__10 = pWVar37.gun;
																			func_0x026009b8(&this._gun_5__10);
																			if ((this.__8__1 !=  0x0) && (pWVar35 = this.__8__1.core, pWVar35 != null))
																			{
																				iVar13 = pWVar35._SelfHits_k__BackingField;
																				ppUVar61 = &this._cam_5__12;
																				*ppUVar61 = this._head_5__3;
																				this._selfHits0_5__11 = iVar13;
																				func_0x026009b8(ppUVar61);
																				if (*ppUVar61 != null) {
																					UVar189 = UnityEngine_Transform.get_forward(*ppUVar61);
																					fVar163 = UVar189.z;
																					fVar167 = UVar189.y;
																					fVar67 = UVar189.x;
																					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																					fVar168 = (pUVar39.upVector).x;
																					fVar179 = (pUVar39.upVector).y;
																					fVar164 = (pUVar39.upVector).z;
																					fVar65 = fVar164 * fVar164 + fVar168 * fVar168 + fVar179 * fVar179;
																					if (UnityEngine_Mathf.Epsilon <= fVar65) {
																						fVar89 = fVar163 * fVar164 + fVar67 * fVar168 + fVar167 * fVar179;
																						fVar67 = fVar67 - (fVar168 * fVar89) / fVar65;
																						fVar167 = fVar167 - (fVar179 * fVar89) / fVar65;
																						fVar163 = fVar163 - (fVar164 * fVar89) / fVar65;
																					}
																					UStack_100.y = fVar167;
																					UStack_100.x = fVar67;
																					UStack_100.z = fVar163;
																					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					fVar164 = SQRT(fVar163 * fVar163 + fVar67 * fVar67 + fVar167 * fVar167);
																					if (fVar164 <= 1e-05) {
																						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																						fVar67 = (pUVar39.zeroVector).x;
																						fVar167 = (pUVar39.zeroVector).y;
																						fVar163 = (pUVar39.zeroVector).z;
																					}
																					else {
																						fVar67 = fVar67 / fVar164;
																						fVar167 = fVar167 / fVar164;
																						fVar163 = fVar163 / fVar164;
																					}
																					(this._fwd_5__13).x = fVar67;
																					(this._fwd_5__13).y = fVar167;
																					(this._fwd_5__13).z = fVar163;
																					if (cRam0000000005e09137 == '\0') {
																						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																						cRam0000000005e09137 = '\x01';
																						fVar67 = (this._fwd_5__13).x;
																						fVar167 = (this._fwd_5__13).y;
																						fVar163 = (this._fwd_5__13).z;
																					}
																					pWVar36 = this._left_5__4;
																					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																					fVar164 = (pUVar39.upVector).y;
																					fVar179 = (pUVar39.upVector).z;
																					fVar168 = (pUVar39.upVector).x;
																					(this._rt_5__14).x = fVar164 * fVar163 - fVar179 * fVar167;
																					(this._rt_5__14).y = fVar179 * fVar67 - fVar168 * fVar163;
																					(this._rt_5__14).z = fVar168 * fVar167 - fVar164 * fVar67;
																					if (pWVar36 != null) {
																						pUVar18 = UnityEngine_Component.get_transform(pWVar36);
																						if (*ppUVar61 != null) {
																							UVar189 = UnityEngine_Transform.get_position(*ppUVar61);
																							if (pUVar18 != null) {
																								uVar110 = (this._rt_5__14).x;
																								uVar125 = (this._rt_5__14).y;
																								pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																								uVar111 = (pUVar39.upVector).x;
																								uVar126 = (pUVar39.upVector).y;
																								value_04.x = UVar189.x + (float)uVar111 * -0.9 + (float)uVar110 * -0.5;
																								value_04.z = UVar189.z + (pUVar39.upVector).z * -0.9 + (this._rt_5__14).z * -0.5;
																								value_04.y = UVar189.y + (float)uVar126 * -0.9 + (float)uVar125 * -0.5;
																								UnityEngine_Transform.set_position(pUVar18,value_04);
																								pSVar41 = func_0x02600adc(System_ValueTuple<Vector3,_Vector3,_string>___TypeInfo,7);
																								uVar138._0_4_ = (this._fwd_5__13).x;
																								uVar138._4_4_ = (this._fwd_5__13).y;
																								fVar163 = (this._fwd_5__13).z;
																								fVar179 = (float)(undefined4)uVar138 * 0.4;
																								fVar167 = (float)uVar138._4_4_ * 0.4;
																								fVar164 = fVar163 * 0.4;
																								fVar67 = (float)uVar138._4_4_;
																								if (cRam0000000005e09137 == '\0') {
																									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																									cRam0000000005e09137 = '\x01';
																									uVar138 = (ulong)(uint)(this._fwd_5__13).x;
																									fVar163 = (this._fwd_5__13).z;
																									fVar67 = (this._fwd_5__13).y;
																								}
																								pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																								uVar68 = (pUVar39.upVector).x;
																								uVar83 = (pUVar39.upVector).y;
																								fVar167 = fVar167 + (float)uVar83 * -0.05;
																								WStack_2f0.primary = false;
																								WStack_2f0.secondary = false;
																								WStack_2f0._10_2_ = 0;
																								WStack_2f0.stick.x = 0.0;
																								WStack_2f0.grip = 0.0;
																								WStack_2f0.trigger = 0.0;
																								pSStack_2d8 = 0x0;
																								WStack_2f0.stick.y = 0.0;
																								uStack_2dc = 0;
																								FUN_03ced270(CONCAT44(fVar167,fVar179 + (float)uVar68 * -0.05), fVar167,fVar164 - (pUVar39.upVector).z * 0.05,uVar138,fVar67, fVar163,&WStack_2f0,"aiming at eye level", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																								if (pSVar41 != null) {
																									uStack_308 = CONCAT44(WStack_2f0.stick.x, WStack_2f0._8_4_);
																									uStack_310 = CONCAT44(WStack_2f0.trigger, WStack_2f0.grip);
																									uStack_300 = CONCAT44(uStack_2dc,WStack_2f0.stick.y);
																									pSStack_2f8 = pSStack_2d8;
																									if ((int)pSVar41.Length != 0) {
																										*(undefined8 *)&pSVar41[0].Item1.z = uStack_308;
																										pSVar41[0].Item1.x = WStack_2f0.grip;
																										pSVar41[0].Item1.y = WStack_2f0.trigger;
																										pSVar41[0].Item3 = pSStack_2d8;
																										pSVar41[0].Item2.y = WStack_2f0.stick.y;
																										pSVar41[0].Item2.z = (float)uStack_2dc;
																										func_0x026009b8(&pSVar41[0].Item3,0);
																										uVar139._0_4_ = (this._fwd_5__13).x;
																										uVar139._4_4_ = (this._fwd_5__13).y;
																										fVar168 = (this._fwd_5__13).z;
																										uVar90 = (this._rt_5__14).x;
																										uVar99 = (this._rt_5__14).y;
																										fVar164 = (this._rt_5__14).z;
																										uVar27 = NEON_fmov(0x3e800000,4);
																										fVar167 = (float)(undefined4)uVar139 * 0.3;
																										fVar163 = (float)uVar139._4_4_ * 0.3;
																										fVar179 = fVar168 * 0.3;
																										fVar67 = (float)uVar139._4_4_;
																										if (cRam0000000005e09137 == '\0') {
																											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																											cRam0000000005e09137 = '\x01';
																											uVar139 = (ulong)(uint)(this._fwd_5__13).x;
																											fVar168 = (this._fwd_5__13).z;
																											fVar67 = (this._fwd_5__13).y;
																										}
																										pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																										uVar91 = (pUVar39.upVector).x;
																										uVar100 = (pUVar39.upVector).y;
																										fVar163 = fVar163 + (float)uVar99 * (float)((ulong)uVar27 >> 0x20) + (float)uVar100 * -0.65;
																										uStack_328 = 0;
																										uStack_330 = 0;
																										pSStack_318 = 0x0;
																										uStack_320 = 0;
																										FUN_03ced270(CONCAT44(fVar163,fVar167 + (float) uVar90 * (float)uVar27 + (float)uVar91 * -0.65), fVar163,(fVar179 + fVar164 * 0.25) - (pUVar39.upVector).z * 0.65,uVar139, fVar67,fVar168,&uStack_330,"from the hip", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_348 = uStack_328;
																										uStack_350 = uStack_330;
																										pSStack_338 = pSStack_318;
																										uStack_340 = uStack_320;
																										if (1 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[1].Item1.z = uStack_328;
																											pSVar41[1].Item1.x = (float)(undefined4)uStack_330;
																											pSVar41[1].Item1.y = (float)uStack_330._4_4_;
																											pSVar41[1].Item3 = pSStack_318;
																											pSVar41[1].Item2.y = (float)(undefined4)uStack_320;
																											pSVar41[1].Item2.z = (float)uStack_320._4_4_;
																											func_0x026009b8(&pSVar41[1].Item3,0);
																											uVar140._0_4_ = (this._fwd_5__13).x;
																											uVar140._4_4_ = (this._fwd_5__13).y;
																											fVar168 = (this._fwd_5__13).z;
																											uVar92 = (this._rt_5__14).x;
																											uVar101 = (this._rt_5__14).y;
																											fVar164 = (this._rt_5__14).z;
																											fVar167 = (float)(undefined4)uVar140 * 0.18;
																											fVar163 = (float)uVar140._4_4_ * 0.18;
																											fVar179 = fVar168 * 0.18;
																											fVar67 = (float)uVar140._4_4_;
																											if (cRam0000000005e09137 == '\0') {
																												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																												cRam0000000005e09137 = '\x01';
																												uVar140 = (ulong)(uint)(this._fwd_5__13).x;
																												fVar168 = (this._fwd_5__13).z;
																												fVar67 = (this._fwd_5__13).y;
																											}
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											uVar69 = (pUVar39.upVector).x;
																											uVar84 = (pUVar39.upVector).y;
																											fVar163 = fVar163 + (float)uVar101 * 0.05 + (float)uVar84 * -0.35;
																											uStack_368 = 0;
																											uStack_370 = 0;
																											pSStack_358 = 0x0;
																											uStack_360 = 0;
																											FUN_03ced270(CONCAT44(fVar163,fVar167 + (float) uVar92 * 0.05 + (float)uVar69 * -0.35),fVar163, (fVar179 + fVar164 * 0.05) - (pUVar39.upVector).z * 0.35,uVar140,fVar67, fVar168,&uStack_370,"retention, gun close to the chest", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_388 = uStack_368;
																										uStack_390 = uStack_370;
																										pSStack_378 = pSStack_358;
																										uStack_380 = uStack_360;
																										if (2 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[2].Item1.z = uStack_368;
																											pSVar41[2].Item1.x = (float)(undefined4)uStack_370;
																											pSVar41[2].Item1.y = (float)uStack_370._4_4_;
																											pSVar41[2].Item3 = pSStack_358;
																											pSVar41[2].Item2.y = (float)(undefined4)uStack_360;
																											pSVar41[2].Item2.z = (float)uStack_360._4_4_;
																											func_0x026009b8(&pSVar41[2].Item3,0);
																											uVar70 = (this._rt_5__14).x;
																											uVar85 = (this._rt_5__14).y;
																											fVar67 = (this._rt_5__14).z;
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											uVar141._0_4_ = (pUVar39.upVector).x;
																											uVar141._4_4_ = (pUVar39.upVector).y;
																											uStack_3a8 = 0;
																											uStack_3b0 = 0;
																											pSStack_398 = 0x0;
																											uStack_3a0 = 0;
																											fVar167 = (float)uVar85 * 0.16 + (float)uVar141._4_4_ * 0.05;
																											FUN_03ced270(CONCAT44(fVar167,(float)uVar70 * 0.16 + (float)(undefined4)uVar141 * 0.05),fVar167, fVar67 * 0.16 + (pUVar39.upVector).z * 0.05, uVar141,uVar141._4_4_,&uStack_3b0, "muzzle next to the head, pointing up", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_3c8 = uStack_3a8;
																										uStack_3d0 = uStack_3b0;
																										pSStack_3b8 = pSStack_398;
																										uStack_3c0 = uStack_3a0;
																										if (3 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[3].Item1.z = uStack_3a8;
																											pSVar41[3].Item1.x = (float)(undefined4)uStack_3b0;
																											pSVar41[3].Item1.y = (float)uStack_3b0._4_4_;
																											pSVar41[3].Item3 = pSStack_398;
																											pSVar41[3].Item2.y = (float)(undefined4)uStack_3a0;
																											pSVar41[3].Item2.z = (float)uStack_3a0._4_4_;
																											func_0x026009b8(&pSVar41[3].Item3,0);
																											uVar172._0_4_ = (this._fwd_5__13).x;
																											uVar172._4_4_ = (this._fwd_5__13).y;
																											fVar163 = (this._fwd_5__13).z;
																											uVar177._0_4_ = (this._rt_5__14).x;
																											uVar177._4_4_ = (this._rt_5__14).y;
																											fVar164 = (this._rt_5__14).z;
																											uVar74 = uVar172;
																											uVar142 = uVar177;
																											fVar67 = fVar163;
																											fVar167 = fVar164;
																											if (cRam0000000005e09137 == '\0') {
																												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																												cRam0000000005e09137 = '\x01';
																												uVar74._0_4_ = (this._fwd_5__13).x;
																												uVar74._4_4_ = (this._fwd_5__13).y;
																												fVar67 = (this._fwd_5__13).z;
																												uVar142._0_4_ = (this._rt_5__14).x;
																												uVar142._4_4_ = (this._rt_5__14).y;
																												fVar167 = (this._rt_5__14).z;
																											}
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											uVar180 = (pUVar39.upVector).x;
																											uVar186 = (pUVar39.upVector).y;
																											fVar179 = (pUVar39.upVector).z;
																											uVar147._0_4_ = (float)uVar74 + (float)uVar142;
																											uVar147._4_4_ = (float)((ulong)uVar74 >> 0x20) + (float)((ulong)uVar142 >> 0x20);
																											fVar67 = fVar67 + fVar167;
																											UStack_100._0_8_ = uVar147;
																											UStack_100.z = fVar67;
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											fVar168 = SQRT(fVar67 * fVar67 + (float)uVar147 * (float)uVar147 + uVar147._4_4_ * uVar147._4_4_);
																											fVar167 = (float)uVar172._4_4_ * 0.35 + (float)uVar177._4_4_ * 0.1 + (float)uVar186 * -0.2;
																											if (fVar168 <= 1e-05) {
																												if (cRam0000000005e09062 == '\0') {
																													func_0x02600a0c(& UnityEngine_Vector3_TypeInfo);
																										cRam0000000005e09062 = '\x01';
																										}
																										pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																										fVar65 = (pUVar39.zeroVector).x;
																										fVar89 = (pUVar39.zeroVector).y;
																										fVar67 = (pUVar39.zeroVector).z;
																										}
																										else {
																											fVar65 = (float)uVar147 / fVar168;
																											fVar89 = uVar147._4_4_ / fVar168;
																											fVar67 = fVar67 / fVar168;
																										}
																										uStack_3e8 = 0;
																										uStack_3f0 = 0;
																										pSStack_3d8 = 0x0;
																										uStack_3e0 = 0;
																										FUN_03ced270(CONCAT44(fVar167,(float)(undefined4) uVar172 * 0.35 + (float)(undefined4)uVar177 * 0.1 + (float)uVar180 * -0.2), fVar167,fVar163 * 0.35 + fVar164 * 0.1 + fVar179 * -0.2,fVar65,fVar89,fVar67, &uStack_3f0,"aiming to the right", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_408 = uStack_3e8;
																										uStack_410 = uStack_3f0;
																										pSStack_3f8 = pSStack_3d8;
																										uStack_400 = uStack_3e0;
																										if (4 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[4].Item1.z = uStack_3e8;
																											pSVar41[4].Item1.x = (float)(undefined4)uStack_3f0;
																											pSVar41[4].Item1.y = (float)uStack_3f0._4_4_;
																											pSVar41[4].Item3 = pSStack_3d8;
																											pSVar41[4].Item2.y = (float)(undefined4)uStack_3e0;
																											pSVar41[4].Item2.z = (float)uStack_3e0._4_4_;
																											func_0x026009b8(&pSVar41[4].Item3,0);
																											uVar157._0_4_ = (this._fwd_5__13).x;
																											uVar157._4_4_ = (this._fwd_5__13).y;
																											fVar163 = (this._fwd_5__13).z;
																											uVar182._0_4_ = (this._rt_5__14).x;
																											uVar182._4_4_ = (this._rt_5__14).y;
																											fVar164 = (this._rt_5__14).z;
																											uVar97 = uVar157;
																											uVar143 = uVar182;
																											fVar67 = fVar164;
																											fVar167 = fVar163;
																											if (cRam0000000005e09137 == '\0') {
																												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																												cRam0000000005e09137 = '\x01';
																												uVar97._0_4_ = (this._fwd_5__13).x;
																												uVar97._4_4_ = (this._fwd_5__13).y;
																												fVar167 = (this._fwd_5__13).z;
																												uVar143._0_4_ = (this._rt_5__14).x;
																												uVar143._4_4_ = (this._rt_5__14).y;
																												fVar67 = (this._rt_5__14).z;
																											}
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											uVar170 = (pUVar39.upVector).x;
																											uVar174 = (pUVar39.upVector).y;
																											fVar179 = (pUVar39.upVector).z;
																											uVar148._0_4_ = (float)uVar97 + (float)uVar143 * -0.6;
																											uVar148._4_4_ = (float)((ulong)uVar97 >> 0x20) + (float)((ulong)uVar143 >> 0x20) * -0.6;
																											fVar167 = fVar167 + fVar67 * -0.6;
																											UStack_100._0_8_ = uVar148;
																											UStack_100.z = fVar167;
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											fVar168 = SQRT(fVar167 * fVar167 + (float)uVar148 * (float)uVar148 + uVar148._4_4_ * uVar148._4_4_);
																											fVar67 = (float)uVar157._4_4_ * 0.45 + (float)uVar182._4_4_ * -0.2 + (float)uVar174 * -0.2;
																											if (fVar168 <= 1e-05) {
																												if (cRam0000000005e09062 == '\0') {
																													func_0x02600a0c(& UnityEngine_Vector3_TypeInfo);
																										cRam0000000005e09062 = '\x01';
																										}
																										pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																										fVar65 = (pUVar39.zeroVector).x;
																										fVar89 = (pUVar39.zeroVector).y;
																										fVar167 = (pUVar39.zeroVector).z;
																										}
																										else {
																											fVar65 = (float)uVar148 / fVar168;
																											fVar89 = uVar148._4_4_ / fVar168;
																											fVar167 = fVar167 / fVar168;
																										}
																										uStack_428 = 0;
																										uStack_430 = 0;
																										pSStack_418 = 0x0;
																										uStack_420 = 0;
																										FUN_03ced270(CONCAT44(fVar67,(float)(undefined4) uVar157 * 0.45 + (float)(undefined4) uVar182 * -0.2 + (float) uVar170 * -0.2),fVar67, fVar163 * 0.45 + fVar164 * -0.2 + fVar179 * -0.2, fVar65,fVar89,fVar167,&uStack_430, "aiming to the left, across", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_448 = uStack_428;
																										uStack_450 = uStack_430;
																										pSStack_438 = pSStack_418;
																										uStack_440 = uStack_420;
																										if (5 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[5].Item1.z = uStack_428;
																											pSVar41[5].Item1.x = (float)(undefined4)uStack_430;
																											pSVar41[5].Item1.y = (float)uStack_430._4_4_;
																											pSVar41[5].Item3 = pSStack_418;
																											pSVar41[5].Item2.y = (float)(undefined4)uStack_420;
																											pSVar41[5].Item2.z = (float)uStack_420._4_4_;
																											func_0x026009b8(&pSVar41[5].Item3,0);
																											fVar164 = (this._fwd_5__13).x;
																											fVar179 = (this._fwd_5__13).y;
																											fVar168 = (this._fwd_5__13).z;
																											fVar67 = fVar164;
																											fVar167 = fVar179;
																											fVar163 = fVar168;
																											if (cRam0000000005e09137 == '\0') {
																												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																												cRam0000000005e09137 = '\x01';
																												fVar67 = (this._fwd_5__13).x;
																												fVar167 = (this._fwd_5__13).y;
																												fVar163 = (this._fwd_5__13).z;
																											}
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											fVar89 = (pUVar39.upVector).x;
																											fVar109 = (pUVar39.upVector).y;
																											fVar65 = (pUVar39.upVector).z;
																											fVar67 = fVar67 - fVar89;
																											fVar167 = fVar167 - fVar109;
																											fVar163 = fVar163 - fVar65;
																											UStack_100.y = fVar167;
																											UStack_100.x = fVar67;
																											UStack_100.z = fVar163;
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											fVar88 = SQRT(fVar163 * fVar163 + fVar67 * fVar67 + fVar167 * fVar167);
																											if (fVar88 <= 1e-05) {
																												if (cRam0000000005e09062 == '\0') {
																													func_0x02600a0c(& UnityEngine_Vector3_TypeInfo);
																										cRam0000000005e09062 = '\x01';
																										}
																										pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																										fVar67 = (pUVar39.zeroVector).x;
																										fVar167 = (pUVar39.zeroVector).y;
																										fVar163 = (pUVar39.zeroVector).z;
																										}
																										else {
																											fVar67 = fVar67 / fVar88;
																											fVar167 = fVar167 / fVar88;
																											fVar163 = fVar163 / fVar88;
																										}
																										uStack_468 = 0;
																										uStack_470 = 0;
																										pSStack_458 = 0x0;
																										uStack_460 = 0;
																										FUN_03ced270(fVar164 * 0.35 - fVar89 * 0.3, fVar179 * 0.35 - fVar109 * 0.3, fVar168 * 0.35 - fVar65 * 0.3,fVar67, fVar167,fVar163,&uStack_470, "pointing at the ground in front",

																										Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
																										uStack_488 = uStack_468;
																										uStack_490 = uStack_470;
																										pSStack_478 = pSStack_458;
																										uStack_480 = uStack_460;
																										if (6 < (uint)pSVar41.Length) {
																											*(undefined8 *)&pSVar41[6].Item1.z = uStack_468;
																											pSVar41[6].Item1.x = (float)(undefined4)uStack_470;
																											pSVar41[6].Item1.y = (float)uStack_470._4_4_;
																											pSVar41[6].Item3 = pSStack_458;
																											pSVar41[6].Item2.y = (float)(undefined4)uStack_460;
																											pSVar41[6].Item2.z = (float)uStack_460._4_4_;
																											func_0x026009b8(&pSVar41[6].Item3,0);
																											this.__7__wrap35 = pSVar41;
																											func_0x026009b8(&this.__7__wrap35,pSVar41);
																											uVar60 = 0;
																											this.__7__wrap36 = 0;
		code_r0x02b0a668:
																											pSVar41 = this.__7__wrap35;
																											if (pSVar41 != null) {
																											uVar4 = (uint)pSVar41.Length;
																											if ((int)uVar60 < (int)uVar4) {
																												if (uVar4 <= uVar60) goto code_r0x02b0c550;
																												fVar163 = pSVar41[(int)uVar60].Item1. x;
																												fVar164 = pSVar41[(int)uVar60].Item1. y;
																												pSVar23 = pSVar41[(int)uVar60].Item3;
																												fVar67 = pSVar41[(int)uVar60].Item2.y;
																												fVar167 = pSVar41[(int)uVar60].Item2. z;
																												*(undefined8 *)&(this._p_5__38).Item1.z = *(undefined8 *) &pSVar41[(int)uVar60].Item1.z;
																												(this._p_5__38).Item1.x = fVar163;
																												(this._p_5__38).Item1.y = fVar164;
																												(this._p_5__38).Item3 = pSVar23;
																												(this._p_5__38).Item2.y = fVar67;
																												(this._p_5__38).Item2.z = fVar167;
																												func_0x026009b8(&(this._p_5__38).Item3,0);
																												if (this._cam_5__12 != null) {
																													pWVar36 = this._right_5__5;
																													pWVar55 = this._gun_5__10;
																													UVar188 = UnityEngine_Transform.get_position(this._cam_5__12);
																										fVar67 = (this._p_5__38).Item1.x;
																										fVar167 = (this._p_5__38).Item1.y;
																										fVar163 = (this._p_5__38).Item1.z;
																										UVar189 = (this._p_5__38).Item2;
																										if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										muzzleAt_00.y = UVar188.y + fVar167;
																										muzzleAt_00.x = UVar188.x + fVar67;
																										muzzleAt_00.z = UVar188.z + fVar163;
																										pSVar20 = Wardraft_Dev_SelfKillSelfTest.Aim(pWVar36,pWVar55,muzzleAt_00, UVar189,(System_Nullable_Vector3__o)ZEXT816(0),in_x4);
																										this.__2__current = pSVar20;
																										func_0x026009b8(&this.__2__current,pSVar20);
																										iVar13 = 5;
																										goto code_r0x02b0b87c;
																										}
																										}
																										else {
																											this.__7__wrap35 = 0x0;
																										func_0x026009b8(&this.__7__wrap35,0);
																										if (this._cam_5__12 != null) {
																											pWVar36 = this._right_5__5;
																											pWVar55 = this._gun_5__10;
																											UVar189 = UnityEngine_Transform.get_position(this._cam_5__12);
																											uVar144._0_4_ = (this._fwd_5__13).x;
																											uVar144._4_4_ = (this._fwd_5__13).y;
																											fVar179 = (this._fwd_5__13).z;
																											fVar164 = fVar179 * 0.42;
																											fVar167 = (float)(undefined4)uVar144 * 0.42;
																											fVar163 = (float)uVar144._4_4_ * 0.42;
																											fVar67 = (float)uVar144._4_4_;
																											if (cRam0000000005e09137 == '\0') {
																												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																												cRam0000000005e09137 = '\x01';
																												uVar144 = (ulong)(uint)(this._fwd_5__13).x;
																												fVar179 = (this._fwd_5__13).z;
																												fVar67 = (this._fwd_5__13).y;
																											}
																											pUVar39 = UnityEngine_Vector3_TypeInfo. static_fields;
																											uVar93 = (pUVar39.upVector).x;
																											uVar102 = (pUVar39.upVector).y;
																											fVar168 = (pUVar39.upVector).z;
																											muzzleAt_01.x = UVar189.x + fVar167 + (float)uVar93 * -0.1;
																											muzzleAt_01.y = UVar189.y + fVar163 + (float)uVar102 * -0.1;
																											if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2) .cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											muzzleAt_01.z = (UVar189.z + fVar164) - fVar168 * 0.1;
																											dir_00.x = (undefined4)uVar144;
																											dir_00.y = fVar67;
																											dir_00.z = fVar179;
																											pSVar20 = Wardraft_Dev_SelfKillSelfTest.Aim(pWVar36,pWVar55,muzzleAt_01,dir_00,(System_Nullable_Vector3__o)ZEXT816(0),in_x4);
																										this.__2__current = pSVar20;
																										func_0x026009b8(&this.__2__current,pSVar20);
																										iVar13 = 8;
																										goto code_r0x02b0b87c;
																										}
																										}
																										}
																										break;
																										}
																										}
																										}
																										}
																										}
																										}
																									}
		code_r0x02b0c550:
																									ThrowIndexOutOfRangeException();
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
			break;
		case 4:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar35);
			goto code_r0x02b09800;
		case 5:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				this._hp_5__39 = pWVar35._LocalHealth_k__BackingField;
				pWVar36 = this._right_5__5;
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_00;
				}
				pSVar20 = Wardraft_Dev_SelfKillSelfTest.Fire(pWVar36,method);
				this.__2__current = pSVar20;
				func_0x026009b8(&this.__2__current,pSVar20);
				iVar13 = 6;
				goto code_r0x02b0b87c;
			}
			break;
		case 6:
			this.__1__state = -1;
			pWVar36 = this._right_5__5;
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			pSVar20 = Wardraft_Dev_SelfKillSelfTest.Fire(pWVar36,method);
			this.__2__current = pSVar20;
			func_0x026009b8(&this.__2__current,pSVar20);
			iVar13 = 7;
			goto code_r0x02b0b87c;
		case 7:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			SStack_210._0_4_ = pWVar35._LocalHealth_k__BackingField;
			if (pWVar35._SelfHits_k__BackingField == this._selfHits0_5__11) {
				bVar11 = SStack_210._0_4_ == this._hp_5__39;
			}
			else {
				bVar11 = false;
			}
			pSVar23 = (this._p_5__38).Item3;
			pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
			pMVar30 = 0x0;
			pSVar23 = System_String.Format("{0}: 2 shots, no self-hit (HP {1})",pSVar23,pIVar22);
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,pSVar23,pMVar30);
			*(undefined8 *)&(this._p_5__38).Item1.z = 0;
			(this._p_5__38).Item1.x = 0.0;
			(this._p_5__38).Item1.y = 0.0;
			(this._p_5__38).Item3 = 0x0;
			(this._p_5__38).Item2.y = 0.0;
			(this._p_5__38).Item2.z = 0.0;
			uVar60 = this.__7__wrap36 + 1;
			this.__7__wrap36 = uVar60;
			goto code_r0x02b0a668;
		case 8:
			this.__1__state = -1;
			if (this._left_5__4 == null) break;
			pUVar18 = UnityEngine_Component.get_transform(this._left_5__4);
			if ((this._gun_5__10 == null) || (__this_00 = this._gun_5__10.muzzle, __this_00 == null)) break;
			UVar189 = UnityEngine_Transform.get_position(__this_00);
			uVar156 = (this._fwd_5__13).x;
			uVar159 = (this._fwd_5__13).y;
			fVar67 = (this._fwd_5__13).z;
			if (pUVar18 == null) break;
			pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar146 = (pUVar39.upVector).x;
			uVar149 = (pUVar39.upVector).y;
			value.x = UVar189.x + (float)uVar156 * -0.08 + (float)uVar146 * -0.07;
			value.z = UVar189.z + fVar67 * -0.08 + (pUVar39.upVector).z * -0.07;
			value.y = UVar189.y + (float)uVar159 * -0.08 + (float)uVar149 * -0.07;
			UnityEngine_Transform.set_position(pUVar18,value);
			if (this._left_5__4 == null) break;
			pUVar18 = UnityEngine_Component.get_transform(this._left_5__4);
			UVar189 = this._fwd_5__13;
			UVar190 = UnityEngine_Quaternion.LookRotation(UVar189,UnityEngine_Vector3.upVector);
			if (pUVar18 == null) break;
			UnityEngine_Transform.set_rotation(pUVar18,UVar190);
			this._clear_5__15 = -1.0;
			this.__7__wrap36 = 0;
		code_r0x02b0755c:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar13 = 9;
			goto code_r0x02b0b87c;
		case 9:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar13 = 10;
		code_r0x02b0b87c:
			this.__1__state = iVar13;
			return true;
		case 10:
			this.__1__state = -1;
			if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) break;
			bVar11 = Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,4,&UStack_160,&UStack_170,&fStack_174);
			if (bVar11) {
				if ((this._gun_5__10 == null) || (pUVar18 = this._gun_5__10.muzzle, pUVar18 == null)) break;
				UVar189 = UnityEngine_Transform.get_position(pUVar18);
				if ((this._gun_5__10 == null) || (pUVar18 = this._gun_5__10.muzzle, pUVar18 == null)) break;
				UVar188 = UnityEngine_Transform.get_forward(pUVar18);
				fVar164 = UStack_160.z;
				uVar161 = UStack_160._0_8_;
				fVar167 = UStack_170.z;
				uVar27 = UStack_170._0_8_;
				fVar163 = UStack_160.y;
				fVar67 = UStack_170.y;
				uVar138 = UStack_170._0_8_;
				uVar139 = UStack_160._0_8_;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar138 = uVar27 & 0xffffffff;
					uVar139 = uVar161 & 0xffffffff;
				}
				p2.y = UVar189.y - UVar188.y * 0.15;
				p2.x = UVar189.x - UVar188.x * 0.15;
				p2.z = UVar189.z - UVar188.z * 0.15;
				p1.x = (undefined4)uVar139;
				p1.y = fVar163;
				p1.z = fVar164;
				q1.x = (undefined4)uVar138;
				q1.y = fVar67;
				q1.z = fVar167;
				fVar67 = Wardraft_Combat_MuzzleBodyHit.SegSegDistance(p1,q1,p2,UVar189);
				pSVar33 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar33 == null) break;
				if ((uint)pSVar33.Length < 5) goto code_r0x02b0c550;
				fVar67 = fVar67 - fStack_174 * pSVar33[4];
				this._clear_5__15 = fVar67;
				if (fVar67 < 0.03) {
					if ((this._left_5__4 == null) || (pUVar18 = UnityEngine_Component.get_transform(this._left_5__4), pUVar18 == null)) break;
					UVar189 = UnityEngine_Transform.get_position(pUVar18);
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					value_00.x = UVar189.x - (pUVar39.upVector).x * 0.01;
					value_00.y = UVar189.y - (pUVar39.upVector).y * 0.01;
					value_00.z = UVar189.z - (pUVar39.upVector).z * 0.01;
					UnityEngine_Transform.set_position(pUVar18,value_00);
					uStack_120 = CONCAT44(uStack_120._4_4_,this.__7__wrap36);
					iVar13 = this.__7__wrap36 + 1;
					this.__7__wrap36 = iVar13;
					if (iVar13 < 0xf) goto code_r0x02b0755c;
				}
			}
			if (__this_02 != null) {
				pSVar43 = __this_02.report;
				SStack_210._0_4_ = this._clear_5__15 * 100.0;
				pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_210);
				pSVar23 = System_String.Format("    (support hand: visible part {0:F1} cm clear of the bore)",pIVar22);
				if (pSVar43 != null) {
					System_Text_StringBuilder.AppendLine(pSVar43,pSVar23);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar13 = 0xb;
					goto code_r0x02b0b87c;
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._res0_5__16 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
			if ((this._gun_5__10 != null) && (pUVar18 = UnityEngine_Component.get_transform(this._gun_5__10), pUVar18 != null)) {
				UVar189 = UnityEngine_Transform.get_position(pUVar18);
				if ((this._gun_5__10 != null) && (pUVar18 = this._gun_5__10.muzzle, pUVar18 != null)) {
					UVar188 = UnityEngine_Transform.get_position(pUVar18);
					if ((this._gun_5__10 != null) && (pUVar18 = this._gun_5__10.muzzle, pUVar18 != null)) {
						UVar187 = UnityEngine_Transform.get_forward(pUVar18);
						if (this._me_5__2 != null) {
							pWVar28 = this._me_5__2.hitboxes;
							iVar13 = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(this._gun_5__10);
							bVar11 = Wardraft_Combat_MuzzleBodyHit.Find(UVar189,UVar188,UVar187,pWVar28,iVar13,&this._preR_5__18);
							this._pre_5__17 = bVar11;
							pWVar36 = this._right_5__5;
							pMVar30 = extraout_x1_02;
							if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar30 = extraout_x1_03;
							}
							pSVar20 = Wardraft_Dev_SelfKillSelfTest.Fire(pWVar36,pMVar30);
							this.__2__current = pSVar20;
							func_0x026009b8(&this.__2__current,pSVar20);
							iVar13 = 0xc;
							goto code_r0x02b0b87c;
						}
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				iVar13 = pWVar35._SelfHits_k__BackingField;
				iVar12 = this._selfHits0_5__11;
				pSVar16 = func_0x02600adc(object___TypeInfo,6);
				if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
					SStack_210._0_4_ = pWVar35._SelfHits_k__BackingField - this._selfHits0_5__11;
					pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
					if (pSVar16 != null) {
						if ((pIVar22 == null) || (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 != 0)) {
							if ((int)pSVar16.Length != 0) {
								pSVar16[0] = pIVar22;
								func_0x026009b8(pSVar16.m_Items,pIVar22);
								uStack_3b0 = CONCAT71(uStack_3b0._1_7_,this._pre_5__17);
								pIVar22 = func_0x02600b74(bool_TypeInfo,&uStack_3b0);
								if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
								if (1 < (uint)pSVar16.Length) {
									pSVar16[1] = pIVar22;
									func_0x026009b8(pSVar16.m_Items + 1,pIVar22);
									WStack_270._0_4_ = (this._preR_5__18).ownPart;
									pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_270);
									if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
									if (2 < (uint)pSVar16.Length) {
										pSVar16[2] = pIVar22;
										func_0x026009b8(pSVar16.m_Items + 2,pIVar22);
										if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										WStack_2f0.grip = (float)(Wardraft_Combat_MuzzleBodyHit. _Resolved_k__BackingField - this._res0_5__16);
										pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
										if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
										if (3 < (uint)pSVar16.Length) {
											pSVar16[3] = pIVar22;
											func_0x026009b8(pSVar16.m_Items + 3,pIVar22);
											if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uStack_330 = CONCAT44(uStack_330._4_4_, (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).ownPart);
											pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_330);
											if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
											if (4 < (uint)pSVar16.Length) {
												pSVar16[4] = pIVar22;
												func_0x026009b8(pSVar16.m_Items + 4,pIVar22);
												if ((this._left_5__4 != null) && (pUVar18 = UnityEngine_Component.get_transform(this._left_5__4), pUVar18 != null)) {
													UVar189 = UnityEngine_Transform.get_position(pUVar18);
													if ((this._gun_5__10 != null) && (pUVar18 = this._gun_5__10.muzzle, pUVar18 != null)) {
														UVar188 = UnityEngine_Transform.get_position(pUVar18);
														fVar163 = UVar189.x - UVar188.x;
														fVar167 = UVar189.y - UVar188.y;
														fVar67 = UVar189.z - UVar188.z;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														uStack_370 = CONCAT44(uStack_370._4_4_, SQRT(fVar67 * fVar67 + fVar163 * fVar163 + fVar167 * fVar167) * 100.0);
														pIVar22 = func_0x02600b74(float_TypeInfo,&uStack_370);
														if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1). element_class), lVar17 == 0)) goto code_r0x02b0b870;
														if ((uint)pSVar16.Length < 6) goto code_r0x02b0c550;
														pSVar16[5] = pIVar22;
														func_0x026009b8(pSVar16.m_Items + 5,pIVar22);
														pSVar23 = System_String.Format("other hand right behind the muzzle: no self-hit (self-hits +{0}, muzzle-in-body before firing {1} part {2}, resolved +{3} last part {4}, hand {5:F0} cm from the muzzle)",pSVar16);
														if (__this_02 != null) {
															Wardraft_Dev_SelfKillSelfTest.Check(__this_02,iVar13 == iVar12,pSVar23,in_x3);
															if (this._left_5__4 != null) {
																pUVar18 = UnityEngine_Component.get_transform(this._left_5__4);
																if (this._cam_5__12 != null) {
																	UVar189 = UnityEngine_Transform.get_position(this._cam_5__12);
																	if (pUVar18 != null) {
																		uVar106 = (this._rt_5__14).x;
																		uVar122 = (this._rt_5__14).y;
																		pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																		uVar107 = (pUVar39.upVector).x;
																		uVar123 = (pUVar39.upVector).y;
																		value_01.x = UVar189.x + (float)uVar107 * -0.9 + (float)uVar106 * -0.5;
																		value_01.z = UVar189.z + (pUVar39.upVector).z * -0.9 + (this._rt_5__14).z * -0.5;
																		value_01.y = UVar189.y + (float)uVar123 * -0.9 + (float)uVar122 * -0.5;
																		UnityEngine_Transform.set_position(pUVar18,value_01);
																		if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
																			this._hp1_5__19 = pWVar35._LocalHealth_k__BackingField;
																			this._shRemote_5__20 = pWVar35._SelfHits_k__BackingField;
																			if (this._gun_5__10 != null) {
																				ppWVar44 = &this._data_5__21;
																				*ppWVar44 = this._gun_5__10.data;
																				func_0x026009b8(ppWVar44);
																				if (*ppWVar44 != null) {
																					fVar67 = (this._fwd_5__13).x;
																					fVar167 = (this._fwd_5__13).y;
																					fVar163 = (this._chest_5__8).x;
																					fVar164 = (this._chest_5__8).y;
																					fVar179 = (this._fwd_5__13).z;
																					fVar168 = (this._chest_5__8).z;
																					pWVar48 = (*ppWVar44).bulletPrefab;
																					forward.x = -fVar67;
																					forward.y = -fVar167;
																					forward.z = -fVar179;
																					UVar190 = UnityEngine_Quaternion.LookRotation(forward);
																					if ((Wardraft_Effects_PrefabPool_TypeInfo._2). cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					position.y = fVar164 + fVar167 + fVar167;
																					position.x = fVar163 + fVar67 + fVar67;
																					position.z = fVar168 + fVar179 + fVar179;
																					pWVar48 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar48,position, UVar190,8, 

																										Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
																					pWVar29 = *ppWVar44;
																					if (pWVar29 != null) {
																						fVar67 = pWVar29.bulletSpeed;
																						fVar163 = (this._fwd_5__13).z;
																						uVar152 = (this._fwd_5__13).x;
																						uVar154 = (this._fwd_5__13).y;
																						UVar3.m_Mask = (pWVar29.bulletHitMask).m_Mask;
																						WStack_1a0._32_8_ = 0;
																						WStack_1a0.origin.y = 0.0;
																						WStack_1a0.origin.z = 0.0;
																						WStack_1a0.sequence = 0;
																						WStack_1a0._18_2_ = 0;
																						WStack_1a0.origin.x = 0.0;
																						WStack_1a0.gun = 0x0;
																						WStack_1a0.data = pWVar29;
																						func_0x026009b8(&WStack_1a0);
																						uVar64 = (this._fwd_5__13).x;
																						uVar81 = (this._fwd_5__13).y;
																						fVar167 = (this._fwd_5__13).z;
																						uVar108 = (this._chest_5__8).x;
																						uVar124 = (this._chest_5__8).y;
																						WStack_1a0.origin.x = (float)uVar108 + (float)uVar64 + (float)uVar64;
																						WStack_1a0.origin.y = (float)uVar124 + (float)uVar81 + (float)uVar81;
																						WStack_1a0.origin.z = (this._chest_5__8).z + fVar167 + fVar167;
																						WStack_1a0._32_8_ = WStack_1a0._32_8_ & 0xffffffffffffff00;
																						if (pWVar48 != null) {
																							initialVelocity.z = fVar67 * -fVar163;
																							initialVelocity.x = -(float)uVar152 * fVar67;
																							initialVelocity.y = -(float)uVar154 * fVar67;
																							Wardraft_Weapons_Bullet.Launch(pWVar48,initialVelocity,1.0,UVar3,&WStack_1a0);
																							pIVar22 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																							UnityEngine_WaitForSeconds.ctor(pIVar22,0.2);
																							this.__2__current = pIVar22;
																							func_0x026009b8(&this.__2__current,pIVar22);
																							iVar13 = 0xd;
																							goto code_r0x02b0b87c;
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
												break;
											}
										}
									}
								}
							}
							goto code_r0x02b0c550;
						}
						goto code_r0x02b0b870;
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				if (pWVar35._LocalHealth_k__BackingField == this._hp1_5__19) {
					bVar11 = pWVar35._SelfHits_k__BackingField == this._shRemote_5__20;
				}
				else {
					bVar11 = false;
				}
				if (__this_02 != null) {
					Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,"another player's bullet (visual copy) through you: no damage here",in_x3);
					if (__this_02.report != null) {
						System_Text_StringBuilder.AppendLine(__this_02.report,"-- own bullet through each body part (normal damage, wound, flesh sound)");
						if (this._left_5__4 != null) {
							pUVar18 = UnityEngine_Component.get_transform(this._left_5__4);
							if (this._cam_5__12 != null) {
								UVar189 = UnityEngine_Transform.get_position(this._cam_5__12);
								uVar169 = (this._fwd_5__13).x;
								uVar173 = (this._fwd_5__13).y;
								fVar67 = (this._fwd_5__13).z;
								uVar165 = (this._rt_5__14).x;
								uVar166 = (this._rt_5__14).y;
								fVar167 = (this._rt_5__14).z;
								if (pUVar18 != null) {
									pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar150 = (pUVar39.upVector).x;
									uVar151 = (pUVar39.upVector).y;
									value_02.x = UVar189.x + (float)uVar169 * 0.35 + (float)uVar165 * -0.15 + (float)uVar150 * -0.3;
									value_02.z = UVar189.z + fVar67 * 0.35 + fVar167 * -0.15 + (pUVar39.upVector).z * -0.3;
									value_02.y = UVar189.y + (float)uVar173 * 0.35 + (float)uVar166 * -0.15 + (float)uVar151 * -0.3;
									UnityEngine_Transform.set_position(pUVar18,value_02);
									pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar22,0.2);
									this.__2__current = pIVar22;
									func_0x026009b8(&this.__2__current,pIVar22);
									iVar13 = 0xe;
									goto code_r0x02b0b87c;
								}
							}
						}
					}
				}
			}
			break;
		case 0xe:
			pWVar58 = this.__8__1;
			this.__1__state = -1;
			if (pWVar58 != null) {
				pWVar58.damagedEvents = 0;
				__this_01 =  func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
				System_Action<LocalDamage>.ctor(__this_01,pWVar58, (longlong)Method_Wardraft_Dev_SelfKillSelfTest_<>c__DisplayClass18_0_<Test>b__1__, 0x0);
				this._onDamaged_5__22 = __this_01;
				func_0x026009b8(&this._onDamaged_5__22,__this_01);
				if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
					Wardraft_Combat_CombatNetwork.add_LocalDamaged(pWVar35,this._onDamaged_5__22);
					if ((this._me_5__2 != null) && (pWVar28 = this._me_5__2.hitboxes, pWVar28 != null)) {
						Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,3,auStack_e0,&UStack_f0,(float *)auStack_104);
						uVar161 = auStack_e0._0_8_;
						fVar67 = UStack_f0.z;
						uVar27 = UStack_f0._0_8_;
						uVar7 = auStack_e0._8_4_;
						fVar167 = (this._rt_5__14).x;
						fVar163 = (this._rt_5__14).y;
						fVar164 = (this._rt_5__14).z;
						if (this._me_5__2 != null) {
							pWVar28 = this._me_5__2.hitboxes;
							fVar179 = ((float)uVar161 + (float)uVar27) * 0.5;
							fVar168 = (SUB84(uVar161,4) + SUB84(uVar27,4)) * 0.5;
							pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar65 = ((float)uVar7 + fVar67) * 0.5;
							uVar136 = (pUVar39.upVector).x;
							uVar145 = (pUVar39.upVector).y;
							a.x = fVar179 + fVar167 * 0.45 + (float)uVar136 * 0.05;
							fVar67 = fVar163 * 0.45 + fVar168 + (float)uVar145 * 0.05;
							fVar167 = fVar65 + fVar164 * 0.45 + (pUVar39.upVector).z * 0.05;
							fVar163 = fVar179 - a.x;
							fVar164 = fVar168 - fVar67;
							fVar89 = fVar65 - fVar167;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar109 = SQRT(fVar89 * fVar89 + fVar163 * fVar163 + fVar164 * fVar164);
							if (fVar109 <= 1e-05) {
								pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar137._0_4_ = (pUVar39.zeroVector).x;
								uVar137._4_4_ = (pUVar39.zeroVector).y;
								fVar88 = (pUVar39.zeroVector).z;
							}
							else {
								uVar137 = CONCAT44(fVar164 / fVar109,fVar163 / fVar109);
								fVar88 = fVar89 / fVar109;
							}
							uVar27 = NEON_fmov(0x3fc00000,4);
							b.x = a.x + (float)uVar137 * (float)uVar27;
							b.y = fVar67 + (float)((ulong)uVar137 >> 0x20) * (float)((ulong)uVar27 >> 0x20);
							if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar30 = 0xffffffff;
							a.y = fVar67;
							a.z = fVar167;
							b.z = fVar167 + fVar88 * 1.5;
							bVar10 = Wardraft_Combat_SelfHit.TryHit(pWVar28,a,b,&this._firstPart_5__24,&UStack_100,&UStack_118,-1,0);
							bVar11 = false;
							if (bVar10) {
								bVar11 = this._firstPart_5__24 != 0;
							}
							this._lineOk_5__23 = bVar11;
							pWVar36 = this._right_5__5;
							pWVar55 = this._gun_5__10;
							UStack_118.z = fVar89;
							UStack_118.x = fVar163;
							UStack_118.y = fVar164;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar109 <= 1e-05) {
								pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar163 = (pUVar39.zeroVector).x;
								fVar164 = (pUVar39.zeroVector).y;
								fVar89 = (pUVar39.zeroVector).z;
							}
							else {
								fVar163 = fVar163 / fVar109;
								fVar164 = fVar164 / fVar109;
								fVar89 = fVar89 / fVar109;
							}
							SStack_210.value.y = 0.0;
							SStack_210.value.z = 0.0;
							SStack_210._0_4_ = 0.0;
							SStack_210.value.x = 0.0;
							value_03.y = fVar168;
							value_03.x = fVar179;
							value_03.z = fVar65;
							System_Nullable<Vector3>.ctor(&SStack_210,value_03, Method_System_Nullable<Vector3>__ctor__);
							if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							target.value.x = SStack_210.value.x;
							target.hasValue = SStack_210.hasValue;
							target._1_3_ = SStack_210._1_3_;
							target.value.y = SStack_210.value.y;
							target.value.z = SStack_210.value.z;
							muzzleAt.y = fVar67;
							muzzleAt.x = a.x;
							muzzleAt.z = fVar167;
							dir.y = fVar164;
							dir.x = fVar163;
							dir.z = fVar89;
							pSVar20 = Wardraft_Dev_SelfKillSelfTest.Aim(pWVar36,pWVar55,muzzleAt,dir,target,pMVar30);
							this.__2__current = pSVar20;
							func_0x026009b8(&this.__2__current,pSVar20);
							iVar13 = 0xf;
							goto code_r0x02b0b87c;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				this._hp1_5__19 = pWVar35._LocalHealth_k__BackingField;
				if (this._me_5__2 != null) {
					pWVar62 = this._me_5__2.wounds;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pWVar62,null);
					if (bVar11) {
						if ((this._me_5__2 == null) || (pWVar62 = this._me_5__2.wounds, pWVar62 == null)) break;
						iVar13 = pWVar62.count;
					}
					else {
						iVar13 = 0;
					}
					this._wounds0_5__25 = iVar13;
					pMVar30 = extraout_x1_04;
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar30 = extraout_x1_07;
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar30 = extraout_x1_09;
					}
					pWVar58 = this.__8__1;
					this._flesh0_5__26 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
					if (pWVar58 != null) {
						this._ev0_5__27 = pWVar58.damagedEvents;
						if (pWVar58.core != null) {
							this._sh0_5__28 = pWVar58.core._SelfHits_k__BackingField;
							pWVar36 = this._right_5__5;
							if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar30 = extraout_x1_10;
							}
							pSVar20 = Wardraft_Dev_SelfKillSelfTest.Fire(pWVar36,pMVar30);
							this.__2__current = pSVar20;
							func_0x026009b8(&this.__2__current,pSVar20);
							iVar13 = 0x10;
							goto code_r0x02b0b87c;
						}
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this._lineOk_5__23 == false) {
				bVar11 = false;
			}
			else {
				if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
				uVar60 = pWVar35._LocalHealth_k__BackingField;
				iVar13 = this._hp1_5__19;
				in_x3 = 0x0;
				iVar12 = Wardraft_Combat_WeaponDamage.Compute(this._data_5__21,0,this._firstPart_5__24,0.45);
				uVar4 = iVar13 - iVar12;
				bVar11 = false;
				if (uVar60 == (uVar4 & ((int)uVar4 >> 0x1f ^ 0xffffffffU))) {
					pWVar58 = this.__8__1;
					if ((pWVar58 == null) || (pWVar35 = pWVar58.core, pWVar35 == null)) break;
					if (pWVar35._SelfHits_k__BackingField == this._sh0_5__28 + 1) {
						if (pWVar58.damagedEvents == this._ev0_5__27 + 1) {
							if (pWVar35._LocalDead_k__BackingField == false) {
								if (this._me_5__2 == null) break;
								pWVar62 = this._me_5__2.wounds;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = UnityEngine_Object.op_Equality(pWVar62,null);
								if (!bVar11) {
									if ((this._me_5__2 == null) || (pWVar62 = this._me_5__2.wounds, pWVar62 == null)) break;
									if (pWVar62.count != this._wounds0_5__25 + 1) goto code_r0x02b0b6c0;
								}
								if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField == this._flesh0_5__26 + 1;
							}
							else {
								bVar11 = false;
							}
						}
						else {
							bVar11 = false;
						}
					}
					else {
		code_r0x02b0b6c0:
						bVar11 = false;
					}
				}
			}
			pSVar16 = func_0x02600adc(object___TypeInfo,4);
			SStack_210._0_4_ = this._firstPart_5__24;
			pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
			if (pSVar16 == null) break;
			if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
			if ((int)pSVar16.Length == 0) goto code_r0x02b0c550;
			pSVar16[0] = pIVar22;
			func_0x026009b8(pSVar16.m_Items,pIVar22);
			iVar13 = this._firstPart_5__24;
			pMVar30 = extraout_x1_13;
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar30 = extraout_x1_14;
			}
			pSVar23 = Wardraft_Dev_SelfKillSelfTest.PartName(iVar13,pMVar30);
			if ((pSVar23 != null) && (lVar17 = func_0x02600b70(pSVar23,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
			if ((uint)pSVar16.Length < 2) goto code_r0x02b0c550;
			pSVar16[1] = pSVar23;
			func_0x026009b8(pSVar16.m_Items + 1,pSVar23);
			WStack_270._0_4_ = this._hp1_5__19;
			pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_270);
			if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
			if ((uint)pSVar16.Length < 3) goto code_r0x02b0c550;
			pSVar16[2] = pIVar22;
			func_0x026009b8(pSVar16.m_Items + 2,pIVar22);
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			WStack_2f0.grip = (float)pWVar35._LocalHealth_k__BackingField;
			pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
			if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
			if ((uint)pSVar16.Length < 4) goto code_r0x02b0c550;
			pSVar16[3] = pIVar22;
			func_0x026009b8(pSVar16.m_Items + 3,pIVar22);
			pSVar23 = System_String.Format("real Glock shot at your own arm (part {0} = {1}): hurt {2} → {3}, wound + flesh sound + damage event",pSVar16);
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,pSVar23,in_x3);
			iVar13 = 1;
			while (this.__7__wrap36 = iVar13, iVar13 < 8) {
				if ((this._me_5__2 == null) || (pWVar28 = this._me_5__2.hitboxes, pWVar28 == null)) goto code_r0x02b0c54c;
				pUVar31 = &UStack_1c0;
				bVar11 = Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,iVar13,&UStack_1b0,pUVar31,(float *)auStack_104);
				fVar167 = UStack_1b0.z;
				uVar161 = UStack_1b0._0_8_;
				fVar67 = UStack_1c0.z;
				uVar27 = UStack_1c0._0_8_;
				if (bVar11) {
					pUVar6 = UnityEngine_Vector3_TypeInfo;
					pUVar1 = &this._start_5__40;
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar163 = (pUVar39.zeroVector).y;
					fVar164 = (pUVar39.zeroVector).z;
					pUVar1.x = (pUVar39.zeroVector).x;
					pUVar1.y = fVar163;
					(this._start_5__40).z = fVar164;
					pUVar39 = pUVar6.static_fields;
					fVar163 = (pUVar39.zeroVector).y;
					fVar164 = (pUVar39.zeroVector).z;
					(this._dir_5__41).x = (pUVar39.zeroVector).x;
					(this._dir_5__41).y = fVar163;
					(this._dir_5__41).z = fVar164;
					lVar17 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
					if (lVar17 == 0) goto code_r0x02b0c54c;
					uVar60 = *(uint *)(lVar17 + 0x18);
					if (uVar60 == 0) goto code_r0x02b0c550;
					fVar163 = (this._fwd_5__13).z;
					*(undefined8 *)(lVar17 + 0x20) = *(undefined8 *)&this._fwd_5__13;
					*(float *)(lVar17 + 0x28) = fVar163;
					if (uVar60 == 1) goto code_r0x02b0c550;
					fVar163 = (this._fwd_5__13).z;
					uVar94 = (this._fwd_5__13).x;
					uVar103 = (this._fwd_5__13).y;
					*(ulong *)(lVar17 + 0x2c) = CONCAT44(-(float)uVar103,-(float)uVar94);
					*(float *)(lVar17 + 0x34) = -fVar163;
					if (uVar60 < 3) goto code_r0x02b0c550;
					fVar163 = (this._rt_5__14).z;
					*(undefined8 *)(lVar17 + 0x38) = *(undefined8 *)&this._rt_5__14;
					*(float *)(lVar17 + 0x40) = fVar163;
					if (uVar60 == 3) goto code_r0x02b0c550;
					fVar163 = (this._rt_5__14).z;
					uVar95 = (this._rt_5__14).x;
					uVar104 = (this._rt_5__14).y;
					*(ulong *)(lVar17 + 0x44) = CONCAT44(-(float)uVar104,-(float)uVar95);
					*(float *)(lVar17 + 0x4c) = -fVar163;
					uVar171 = (this._fwd_5__13).x;
					uVar175 = (this._fwd_5__13).y;
					fVar163 = (this._fwd_5__13).z;
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar116 = (pUVar39.downVector).x;
					uVar130 = (pUVar39.downVector).y;
					uVar38._0_4_ = (float)uVar171 + (float)uVar116 * 0.5;
					uVar38._4_4_ = (float)uVar175 + (float)uVar130 * 0.5;
					fVar163 = fVar163 + (pUVar39.downVector).z * 0.5;
					UStack_118._0_8_ = uVar38;
					UStack_118.z = fVar163;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar164 = SQRT(fVar163 * fVar163 + (float)uVar38 * (float)uVar38 + uVar38._4_4_ * uVar38._4_4_);
					if (fVar164 <= 1e-05) {
						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar77._0_4_ = (pUVar39.zeroVector).x;
						uVar77._4_4_ = (pUVar39.zeroVector).y;
						fVar163 = (pUVar39.zeroVector).z;
					}
					else {
						uVar77 = CONCAT44(uVar38._4_4_ / fVar164,(float)uVar38 / fVar164);
						fVar163 = fVar163 / fVar164;
					}
					if (*(uint *)(lVar17 + 0x18) < 5) goto code_r0x02b0c550;
					*(undefined8 *)(lVar17 + 0x50) = uVar77;
					*(float *)(lVar17 + 0x58) = fVar163;
					uVar176 = (this._fwd_5__13).x;
					uVar178 = (this._fwd_5__13).y;
					fVar163 = (this._fwd_5__13).z;
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar96 = (pUVar39.downVector).x;
					uVar105 = (pUVar39.downVector).y;
					uVar183._0_4_ = (float)uVar96 * 0.5 - (float)uVar176;
					uVar183._4_4_ = (float)uVar105 * 0.5 - (float)uVar178;
					fVar163 = (pUVar39.downVector).z * 0.5 - fVar163;
					UStack_118._0_8_ = uVar183;
					UStack_118.z = fVar163;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar164 = SQRT(fVar163 * fVar163 + (float)uVar183 * (float)uVar183 + uVar183._4_4_ * uVar183._4_4_);
					if (fVar164 <= 1e-05) {
						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar78._0_4_ = (pUVar39.zeroVector).x;
						uVar78._4_4_ = (pUVar39.zeroVector).y;
						fVar163 = (pUVar39.zeroVector).z;
					}
					else {
						uVar78 = CONCAT44(uVar183._4_4_ / fVar164,(float)uVar183 / fVar164);
						fVar163 = fVar163 / fVar164;
					}
					if (*(uint *)(lVar17 + 0x18) < 6) goto code_r0x02b0c550;
					*(undefined8 *)(lVar17 + 0x5c) = uVar78;
					*(float *)(lVar17 + 100) = fVar163;
					uVar71 = (this._rt_5__14).x;
					uVar86 = (this._rt_5__14).y;
					uVar117 = (this._fwd_5__13).x;
					uVar131 = (this._fwd_5__13).y;
					uVar184._0_4_ = (float)uVar71 + (float)uVar117;
					uVar184._4_4_ = (float)uVar86 + (float)uVar131;
					fVar163 = (this._rt_5__14).z + (this._fwd_5__13).z;
					UStack_118._0_8_ = uVar184;
					UStack_118.z = fVar163;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar164 = SQRT(fVar163 * fVar163 + (float)uVar184 * (float)uVar184 + uVar184._4_4_ * uVar184._4_4_);
					if (fVar164 <= 1e-05) {
						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar79._0_4_ = (pUVar39.zeroVector).x;
						uVar79._4_4_ = (pUVar39.zeroVector).y;
						fVar163 = (pUVar39.zeroVector).z;
					}
					else {
						uVar79 = CONCAT44(uVar184._4_4_ / fVar164,(float)uVar184 / fVar164);
						fVar163 = fVar163 / fVar164;
					}
					if (*(uint *)(lVar17 + 0x18) < 7) goto code_r0x02b0c550;
					*(undefined8 *)(lVar17 + 0x68) = uVar79;
					*(float *)(lVar17 + 0x70) = fVar163;
					uVar72 = (this._rt_5__14).x;
					uVar87 = (this._rt_5__14).y;
					uVar118 = (this._fwd_5__13).x;
					uVar132 = (this._fwd_5__13).y;
					uVar185._0_4_ = (float)uVar118 - (float)uVar72;
					uVar185._4_4_ = (float)uVar132 - (float)uVar87;
					fVar163 = (this._fwd_5__13).z - (this._rt_5__14).z;
					UStack_118._0_8_ = uVar185;
					UStack_118.z = fVar163;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar164 = SQRT(fVar163 * fVar163 + (float)uVar185 * (float)uVar185 + uVar185._4_4_ * uVar185._4_4_);
					if (fVar164 <= 1e-05) {
						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar80._0_4_ = (pUVar39.zeroVector).x;
						uVar80._4_4_ = (pUVar39.zeroVector).y;
						fVar163 = (pUVar39.zeroVector).z;
					}
					else {
						uVar80 = CONCAT44(uVar185._4_4_ / fVar164,(float)uVar185 / fVar164);
						fVar163 = fVar163 / fVar164;
					}
					uVar38 = *(undefined8 *)(lVar17 + 0x18);
					if ((uint)uVar38 < 8) goto code_r0x02b0c550;
					*(undefined8 *)(lVar17 + 0x74) = uVar80;
					*(float *)(lVar17 + 0x7c) = fVar163;
					uStack_120 = uStack_120 & 0xffffffff00000000;
					if (0 < (int)(uint)uVar38) {
						uVar60 = 0;
						do {
							if ((uint)uVar38 <= uVar60) goto code_r0x02b0c550;
							if (this._me_5__2 == null) goto code_r0x02b0c54c;
							lVar42 = lVar17 + (long)(int)uVar60 * 0xc;
							pUVar31 = (lVar42 + 0x20);
							uVar119 = pUVar31.x;
							uVar133 = pUVar31.y;
							fVar163 = *(float *)(lVar42 + 0x28);
							UVar189 = *pUVar31;
							pWVar28 = this._me_5__2.hitboxes;
							if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar188.x = ((float)uVar161 + (float)uVar27) * 0.5 + (float)uVar119 * -0.7;
							fVar164 = (SUB84(uVar161,4) + SUB84(uVar27,4)) * 0.5 + (float)uVar133 * -0.7;
							fVar168 = (fVar167 + fVar67) * 0.5 - fVar163 * 0.7;
							UVar187.x = (float)uVar119 + (float)uVar119 + UVar188.x;
							fVar179 = (float)uVar133 + (float)uVar133 + fVar164;
							fVar65 = fVar163 + fVar163 + fVar168;
							pUVar31 = &UStack_118;
							UVar188.y = fVar164;
							UVar188.z = fVar168;
							UVar187.y = fVar179;
							UVar187.z = fVar65;
							bVar11 = Wardraft_Combat_SelfHit.TryHit(pWVar28,UVar188,UVar187,&iStack_1c4, auStack_1d0,pUVar31,-1,0);
							if ((bVar11) && (iStack_1c4 == this.__7__wrap36)) {
								if (this._me_5__2 == null) goto code_r0x02b0c54c;
								pWVar28 = this._me_5__2.hitboxes;
								if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar31 = &UStack_100;
								a_04.y = fVar164;
								a_04.x = UVar188.x;
								a_04.z = fVar168;
								b_04.y = fVar179;
								b_04.x = UVar187.x;
								b_04.z = fVar65;
								bVar11 = Wardraft_Combat_SelfHit.TryHit(pWVar28,a_04,b_04,&iStack_1d4,&UStack_118,pUVar31,0,0);
								if (!bVar11) {
									uVar7 = auStack_1d0._0_4_;
									uVar8 = auStack_1d0._4_4_;
									uVar9 = auStack_1d0._8_4_;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (this._data_5__21 == null) goto code_r0x02b0c54c;
									iVar13 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o) (this._data_5__21.bulletHitMask).m_Mask);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									origin.y = fVar164;
									origin.x = UVar188.x;
									origin.z = fVar168;
									bVar11 = UnityEngine_Physics.Raycast(origin,UVar189, SQRT((fVar168 - (float)uVar9) * (fVar168 - (float)uVar9) + (UVar188.x - (float)uVar7) * (UVar188.x - (float)uVar7) + (fVar164 - (float)uVar8) * (fVar164 - (float)uVar8)) + 0.02,iVar13,1);
									if (!bVar11) {
										pUVar1.x = UVar188.x;
										pUVar1.y = fVar164;
										pWVar58 = this.__8__1;
										(this._start_5__40).z = fVar168;
										(this._dir_5__41).z = fVar163;
										(this._dir_5__41).x = (float)uVar119;
										(this._dir_5__41).y = (float)uVar133;
										if (((pWVar58 == null) || (pWVar35 = pWVar58.core, pWVar35 == null)) || (this._data_5__21 == null)) goto code_r0x02b0c54c;
										if (this._data_5__21.bodyDamage < pWVar35._LocalHealth_k__BackingField) goto code_r0x02b0c1ec;
										UStack_100.z = 0.0;
										UStack_100.x = 0.0;
										UStack_100.y = 0.0;
										Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar35,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar13 = 0x11;
										goto code_r0x02b0b87c;
									}
								}
							}
							uVar60 = (int)uStack_120 + 1;
							uStack_120 = CONCAT44(uStack_120._4_4_,uVar60);
							uVar38 = *(undefined8 *)(lVar17 + 0x18);
						} while ((int)uVar60 < (int)uVar38);
					}
					SStack_210._0_4_ = this.__7__wrap36;
					ppSVar54 = &"part {0}: no clean test line";
				}
				else {
					SStack_210._0_4_ = this.__7__wrap36;
					ppSVar54 = &"part {0}: no shape";
				}
				pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
				pSVar23 = System_String.Format(*ppSVar54,pIVar22);
				if (__this_02 == null) goto code_r0x02b0c54c;
				Wardraft_Dev_SelfKillSelfTest.Check(__this_02,false,pSVar23,pUVar31);
		code_r0x02b0bfc4:
				uStack_120 = CONCAT44(uStack_120._4_4_,this.__7__wrap36);
				iVar13 = this.__7__wrap36 + 1;
			}
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			Wardraft_Combat_CombatNetwork.remove_LocalDamaged(pWVar35,this._onDamaged_5__22);
			pWVar58 = this.__8__1;
			if ((pWVar58 == null) || ((pWVar35 = pWVar58.core, pWVar35 == 0x0 || (this._data_5__21 == null)))) break;
			if (pWVar35._LocalHealth_k__BackingField <= this._data_5__21.bodyDamage) {
				UStack_100.z = 0.0;
				UStack_100.x = 0.0;
				UStack_100.y = 0.0;
				Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar35,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar13 = 0x13;
				goto code_r0x02b0b87c;
			}
			goto code_r0x02b0c020;
		case 0x11:
			pWVar58 = this.__8__1;
			this.__1__state = -1;
			if (pWVar58 != null) {
		code_r0x02b0c1ec:
				if (pWVar58.core != null) {
					this._hp1_5__19 = pWVar58.core._LocalHealth_k__BackingField;
					if (this._me_5__2 != null) {
						pWVar62 = this._me_5__2.wounds;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(pWVar62,null);
						if (bVar11) {
							if ((this._me_5__2 == null) || (pWVar62 = this._me_5__2.wounds, pWVar62 == null)) break;
							iVar13 = pWVar62.count;
						}
						else {
							iVar13 = 0;
						}
						this._wounds0_5__25 = iVar13;
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar58 = this.__8__1;
						this._flesh0_5__26 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
						if (pWVar58 != null) {
							this._ev0_5__27 = pWVar58.damagedEvents;
							if (pWVar58.core != null) {
								this._sh0_5__28 = pWVar58.core._SelfHits_k__BackingField;
								if (this._data_5__21 != null) {
									pWVar48 = this._data_5__21.bulletPrefab;
									UVar189 = this._start_5__40;
									UVar190 = UnityEngine_Quaternion.LookRotation(this._dir_5__41);
									if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar48 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar48,UVar189,UVar190,8,  Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
									pWVar29 = this._data_5__21;
									if (pWVar29 != null) {
										fVar67 = (this._dir_5__41).z;
										fVar167 = (this._dir_5__41).y;
										fVar163 = (this._dir_5__41).x;
										fVar164 = pWVar29.bulletSpeed;
										UVar3.m_Mask = (pWVar29.bulletHitMask).m_Mask;
										WStack_1a0.canDamage = false;
										WStack_1a0._33_7_ = 0;
										WStack_1a0.origin.y = 0.0;
										WStack_1a0.origin.z = 0.0;
										WStack_1a0.sequence = 0;
										WStack_1a0._18_2_ = 0;
										WStack_1a0.origin.x = 0.0;
										WStack_1a0.gun = 0x0;
										WStack_1a0.data = pWVar29;
										func_0x026009b8(&WStack_1a0);
										WStack_1a0.gun = this._gun_5__10;
										func_0x026009b8((ulong)&WStack_1a0 | 8);
										WStack_1a0.origin.z = (this._start_5__40).z;
										uVar32 = (this._start_5__40).x;
										uVar40 = (this._start_5__40).y;
										WStack_1a0.canDamage = true;
										WStack_1a0.origin.x = (float)uVar32;
										WStack_1a0.origin.y = (float)uVar40;
										if (pWVar48 != null) {
											UVar189.z = fVar67 * fVar164;
											UVar189.y = fVar167 * fVar164;
											UVar189.x = fVar163 * fVar164;
											Wardraft_Weapons_Bullet.Launch(pWVar48,UVar189,1.0,UVar3,&WStack_1a0);
											pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar22,0.15);
											this.__2__current = pIVar22;
											func_0x026009b8(&this.__2__current,pIVar22);
											iVar13 = 0x12;
											goto code_r0x02b0b87c;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			pMVar30 = 0x0;
			iVar13 = Wardraft_Combat_WeaponDamage.Compute(this._data_5__21,0,this.__7__wrap36,0.7);
			pWVar58 = this.__8__1;
			if ((pWVar58 == null) || (pWVar35 = pWVar58.core, pWVar35 == null)) break;
			uVar60 = this._hp1_5__19 - iVar13;
			if ((pWVar35._LocalHealth_k__BackingField == (uVar60 & ((int)uVar60 >> 0x1f ^ 0xffffffffU))) && (pWVar35._SelfHits_k__BackingField == this._sh0_5__28 + 1)) {
				if (pWVar58.damagedEvents == this._ev0_5__27 + 1) {
					if (pWVar35._LocalDead_k__BackingField == false) {
						if (this._me_5__2 == null) break;
						pWVar62 = this._me_5__2.wounds;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pWVar62,null);
						if (!bVar11) {
							if ((this._me_5__2 == null) || (pWVar62 = this._me_5__2.wounds, pWVar62 == null)) break;
							if (pWVar62.count != this._wounds0_5__25 + 1) {
								bVar11 = false;
								goto code_r0x02b08a5c;
							}
						}
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField == this._flesh0_5__26 + 1;
					}
					else {
						bVar11 = false;
					}
				}
				else {
					bVar11 = false;
				}
			}
			else {
				bVar11 = false;
			}
		code_r0x02b08a5c:
			pSVar16 = func_0x02600adc(object___TypeInfo,7);
			SStack_210._0_4_ = this.__7__wrap36;
			pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
			if (pSVar16 == null) break;
			if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0))
			{
		code_r0x02b0b870:
				uVar27 = func_0x02600cac();
				FUN_02600b5c(uVar27,0);
			}
			if ((int)pSVar16.Length != 0) {
				pSVar16[0] = pIVar22;
				func_0x026009b8(pSVar16.m_Items,pIVar22);
				iVar13 = this.__7__wrap36;
				method_00 = extraout_x1_05;
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_06;
				}
				pSVar23 = Wardraft_Dev_SelfKillSelfTest.PartName(iVar13,method_00);
				if ((pSVar23 != null) && (lVar17 = func_0x02600b70(pSVar23,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
				if (1 < (uint)pSVar16.Length) {
					pSVar16[1] = pSVar23;
					func_0x026009b8(pSVar16.m_Items + 1,pSVar23);
					WStack_270._0_4_ = this._hp1_5__19;
					pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_270);
					if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
					if (2 < (uint)pSVar16.Length) {
						pSVar16[2] = pIVar22;
						func_0x026009b8(pSVar16.m_Items + 2,pIVar22);
						if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
						WStack_2f0.grip = (float)pWVar35._LocalHealth_k__BackingField;
						pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
						if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
						if ((uint)pSVar16.Length < 4) goto code_r0x02b0c550;
						pSVar16[3] = pIVar22;
						func_0x026009b8(pSVar16.m_Items + 3,pIVar22);
						if (this._me_5__2 == null) break;
						pWVar62 = this._me_5__2.wounds;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pWVar62,null);
						pSVar23 = "own bullet through part {0} ({1}): HP {2} → {3}, wounds +{4}, flesh sounds +{5}, damage events +{6}";
						if (bVar10) {
							if ((this._me_5__2 == null) || (pWVar62 = this._me_5__2.wounds, pWVar62 == null)) break;
							SStack_210._0_4_ = pWVar62.count - this._wounds0_5__25;
						}
						else {
							SStack_210._0_4_ = 0.0;
						}
						pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
						if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
						if (4 < (uint)pSVar16.Length) {
							pSVar16[4] = pIVar22;
							func_0x026009b8(pSVar16.m_Items + 4,pIVar22);
							if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							WStack_270._0_4_ = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField - this._flesh0_5__26;
							pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_270);
							if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
							if (5 < (uint)pSVar16.Length) {
								pSVar16[5] = pIVar22;
								func_0x026009b8(pSVar16.m_Items + 5,pIVar22);
								if (this.__8__1 != null) {
									WStack_2f0.grip = (float)(this.__8__1.damagedEvents - this._ev0_5__27);
									pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
									if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
									if ((uint)pSVar16.Length < 7) goto code_r0x02b0c550;
									pSVar16[6] = pIVar22;
									func_0x026009b8(pSVar16.m_Items + 6,pIVar22);
									pSVar23 = System_String.Format(pSVar23,pSVar16);
									if (__this_02 != null) {
										Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,pSVar23,pMVar30);
										*(undefined8 *)&(this._start_5__40).z = 0;
										(this._start_5__40).x = 0.0;
										(this._start_5__40).y = 0.0;
										(this._dir_5__41).y = 0.0;
										(this._dir_5__41).z = 0.0;
										goto code_r0x02b0bfc4;
									}
								}
								break;
							}
						}
					}
				}
			}
			goto code_r0x02b0c550;
		case 0x13:
			pWVar58 = this.__8__1;
			this.__1__state = -1;
			if (pWVar58 == null) break;
		code_r0x02b0c020:
			pWVar35 = pWVar58.core;
			if (pWVar35 != null) {
				pWVar59 = pWVar35.Stats;
				iVar13 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar35);
				if ((pWVar59 != null) && (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar59,iVar13), pWVar25 != null)) {
					this._suicides_5__29 = pWVar25.suicides;
					if ((this._me_5__2 != null) && (pWVar28 = this._me_5__2.hitboxes, pWVar28 != null)) {
						pMVar30 = auStack_104;
						Wardraft_Combat_PlayerHitboxes.GetPart(pWVar28,0,&this._headC_5__7,&UStack_100,(float *)pMVar30);
						uVar120 = (this._fwd_5__13).x;
						uVar134 = (this._fwd_5__13).y;
						uVar27._0_4_ = (this._headC_5__7).x;
						uVar27._4_4_ = (this._headC_5__7).y;
						fVar67 = (this._headC_5__7).z;
						fVar167 = (float)(undefined4)uVar27 + (float)uVar120 * 0.45;
						fVar163 = (float)uVar27._4_4_ + (float)uVar134 * 0.45;
						fVar164 = fVar67 + (this._fwd_5__13).z * 0.45;
						if (cRam0000000005e09137 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09137 = '\x01';
							uVar27._0_4_ = (this._headC_5__7).x;
							uVar27._4_4_ = (this._headC_5__7).y;
							fVar67 = (this._headC_5__7).z;
						}
						pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
						pWVar36 = this._right_5__5;
						pWVar55 = this._gun_5__10;
						uVar121 = (pUVar39.upVector).x;
						uVar135 = (pUVar39.upVector).y;
						fVar167 = fVar167 + (float)uVar121 * 0.05;
						fVar163 = fVar163 + (float)uVar135 * 0.05;
						fVar164 = fVar164 + (pUVar39.upVector).z * 0.05;
						uVar161._0_4_ = (float)uVar27 - fVar167;
						uVar161._4_4_ = (float)((ulong)uVar27 >> 0x20) - fVar163;
						fVar67 = fVar67 - fVar164;
						UStack_100._0_8_ = uVar161;
						UStack_100.z = fVar67;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar179 = SQRT(fVar67 * fVar67 + (float)uVar161 * (float)uVar161 + uVar161._4_4_ * uVar161._4_4_);
						if (fVar179 <= 1e-05) {
							pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
							uStack_4d0._0_4_ = (pUVar39.zeroVector).x;
							uStack_4d0._4_4_ = (pUVar39.zeroVector).y;
							fVar67 = (pUVar39.zeroVector).z;
						}
						else {
							uStack_4d0 = CONCAT44(uVar161._4_4_ / fVar179,(float)uVar161 / fVar179);
							fVar67 = fVar67 / fVar179;
						}
						SStack_210.value.y = 0.0;
						SStack_210.value.z = 0.0;
						SStack_210._0_4_ = 0.0;
						SStack_210.value.x = 0.0;
						System_Nullable<Vector3>.ctor(&SStack_210,this._headC_5__7, Method_System_Nullable<Vector3>__ctor__);
						if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						target_00.value.x = SStack_210.value.x;
						target_00.hasValue = SStack_210.hasValue;
						target_00._1_3_ = SStack_210._1_3_;
						target_00.value.y = SStack_210.value.y;
						target_00.value.z = SStack_210.value.z;
						muzzleAt_02.y = fVar163;
						muzzleAt_02.x = fVar167;
						muzzleAt_02.z = fVar164;
						dir_01.z = fVar67;
						dir_01.x = (float)(undefined4)uStack_4d0;
						dir_01.y = (float)uStack_4d0._4_4_;
						pSVar20 = Wardraft_Dev_SelfKillSelfTest.Aim(pWVar36,pWVar55,muzzleAt_02,dir_01,target_00,pMVar30);
						this.__2__current = pSVar20;
						func_0x026009b8(&this.__2__current,pSVar20);
						iVar13 = 0x14;
						goto code_r0x02b0b87c;
					}
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				this._sh_5__30 = pWVar35._SelfHits_k__BackingField;
				this._gore0_5__31 = Wardraft_Audio_GoreAudio.PopsPlayed + Wardraft_Audio_GoreAudio._SelfHeadshotsPlayed_k__BackingField;
				pSVar16 = func_0x02600adc(object___TypeInfo,4);
				if (this._gun_5__10 != null) {
					SStack_210.hasValue = this._gun_5__10._HasRoundChambered_k__BackingField;
					pIVar22 = func_0x02600b74(bool_TypeInfo,&SStack_210);
					if (pSVar16 != null) {
						if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
						if ((int)pSVar16.Length == 0) goto code_r0x02b0c550;
						pSVar16[0] = pIVar22;
						func_0x026009b8(pSVar16.m_Items,pIVar22);
						if ((this._gun_5__10 != null) && (pWVar34 = this._gun_5__10.magazineWell, pWVar34 != null)) {
							pWVar50 = pWVar34._Current_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Inequality(pWVar50,null);
							pSVar23 = "chambered {0}, mag {1}, held {2}, locked {3}";
							if (bVar11) {
								if (((this._gun_5__10 == null) || (pWVar34 = this._gun_5__10.magazineWell, pWVar34 == null)) || (pWVar50 = pWVar34._Current_k__BackingField, pWVar50 == null)) break;
								SStack_210._0_4_ = pWVar50._Rounds_k__BackingField;
							}
							else {
								SStack_210._0_4_ = -NAN;
							}
							pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
							if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
							if (1 < (uint)pSVar16.Length) {
								pSVar16[1] = pIVar22;
								func_0x026009b8(pSVar16.m_Items + 1,pIVar22);
								if (this._gun_5__10 == null) break;
								pWVar36 = Wardraft_Weapons_Gun.get_Holder(this._gun_5__10);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar11 = UnityEngine_Object.op_Inequality(pWVar36,null);
								WStack_270.holdStill = bVar11;
								pIVar22 = func_0x02600b74(bool_TypeInfo,&WStack_270);
								if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
								if (2 < (uint)pSVar16.Length) {
									pSVar16[2] = pIVar22;
									func_0x026009b8(pSVar16.m_Items + 2,pIVar22);
									if (this._gun_5__10 == null) break;
									bVar11 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gun_5__10);
									WStack_2f0.grip = (float)CONCAT31(WStack_2f0.grip._1_3_,bVar11);
									pIVar22 = func_0x02600b74(bool_TypeInfo,&WStack_2f0);
									if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
									if (3 < (uint)pSVar16.Length) {
										pSVar16[3] = pIVar22;
										func_0x026009b8(pSVar16.m_Items + 3,pIVar22);
										pSVar23 = System_String.Format(pSVar23,pSVar16);
										this._ammo_5__32 = pSVar23;
										func_0x026009b8(&this._ammo_5__32);
										pWVar36 = this._right_5__5;
										pMVar30 = extraout_x1_11;
										if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar30 = extraout_x1_12;
										}
										pSVar20 = Wardraft_Dev_SelfKillSelfTest.Fire(pWVar36,pMVar30);
										this.__2__current = pSVar20;
										func_0x026009b8(&this.__2__current,pSVar20);
										iVar13 = 0x15;
										goto code_r0x02b0b87c;
									}
								}
							}
							goto code_r0x02b0c550;
						}
					}
				}
			}
			break;
		case 0x15:
			this.__1__state = -1;
			if (__this_02 == null) break;
			pSVar43 = __this_02.report;
			pSVar16 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar16 == null) break;
			pSVar23 = this._ammo_5__32;
			if ((pSVar23 != null) && (lVar17 = func_0x02600b70(pSVar23,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
			if ((int)pSVar16.Length != 0) {
				pSVar16[0] = pSVar23;
				func_0x026009b8(pSVar16.m_Items,pSVar23);
				SStack_210._0_4_ = this._sh_5__30;
				pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
				if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
				if (1 < (uint)pSVar16.Length) {
					pSVar16[1] = pIVar22;
					func_0x026009b8(pSVar16.m_Items + 1,pIVar22);
					if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
					WStack_270._0_4_ = pWVar35._SelfHits_k__BackingField;
					pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_270);
					if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
					if ((uint)pSVar16.Length < 3) goto code_r0x02b0c550;
					pSVar16[2] = pIVar22;
					func_0x026009b8(pSVar16.m_Items + 2,pIVar22);
					if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
					WStack_2f0.grip = (float)pWVar35._LocalHealth_k__BackingField;
					pIVar22 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
					if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
					if ((uint)pSVar16.Length < 4) goto code_r0x02b0c550;
					pSVar16[3] = pIVar22;
					func_0x026009b8(pSVar16.m_Items + 3,pIVar22);
					if ((this._gun_5__10 == null) || (pUVar18 = this._gun_5__10.muzzle, pUVar18 == null)) break;
					UVar189 = UnityEngine_Transform.get_position(pUVar18);
					fVar163 = (this._headC_5__7).x;
					fVar167 = (this._headC_5__7).y;
					fVar67 = (this._headC_5__7).z;
					fVar163 = UVar189.x - fVar163;
					fVar167 = UVar189.y - fVar167;
					fVar67 = UVar189.z - fVar67;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uStack_330 = CONCAT44(uStack_330._4_4_, SQRT(fVar67 * fVar67 + fVar163 * fVar163 + fVar167 * fVar167));
					pIVar22 = func_0x02600b74(float_TypeInfo,&uStack_330);
					if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
					if ((uint)pSVar16.Length < 5) goto code_r0x02b0c550;
					pSVar16[4] = pIVar22;
					func_0x026009b8(pSVar16.m_Items + 4,pIVar22);
					if ((this._gun_5__10 != null) && (pUVar18 = this._gun_5__10.muzzle, pUVar18 != null)) {
						UVar189 = UnityEngine_Transform.get_forward(pUVar18);
						fVar163 = UVar189.z;
						fVar167 = UVar189.y;
						fVar67 = UVar189.x;
						if ((this._gun_5__10 != null) && (pUVar18 = this._gun_5__10.muzzle, pUVar18 != null)) {
							fVar164 = (this._headC_5__7).x;
							fVar168 = (this._headC_5__7).y;
							fVar179 = (this._headC_5__7).z;
							UVar189 = UnityEngine_Transform.get_position(pUVar18);
							fVar164 = fVar164 - UVar189.x;
							fVar168 = fVar168 - UVar189.y;
							fVar179 = fVar179 - UVar189.z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar65 = SQRT((fVar163 * fVar163 + fVar67 * fVar67 + fVar167 * fVar167) * (fVar179 * fVar179 + fVar164 * fVar164 + fVar168 * fVar168));
							fVar89 = 0.0;
							if (1e-15 <= fVar65) {
								fVar65 = (fVar163 * fVar179 + fVar67 * fVar164 + fVar167 * fVar168) / fVar65;
								if (fVar65 < -1.0) {
									fVar65 = -1.0;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar73 = (double)FUN_05699c10((double)fVar65);
								fVar89 = (float)dVar73 * 57.29578;
							}
							uStack_370 = CONCAT44(uStack_370._4_4_,fVar89);
							pIVar22 = func_0x02600b74(float_TypeInfo,&uStack_370);
							if ((pIVar22 != null) && (lVar17 = func_0x02600b70(pIVar22,(((pSVar16.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b0b870;
							if ((uint)pSVar16.Length < 6) goto code_r0x02b0c550;
							pSVar16[5] = pIVar22;
							func_0x026009b8(pSVar16.m_Items + 5,pIVar22);
							pSVar23 = System_String.Format("    (head shot: {0}; self-hits {1} -> {2}, HP {3}, muzzle->head {4:F2} m, aim error {5:F0} deg)",pSVar16);
							if (pSVar43 != null) {
								System_Text_StringBuilder.AppendLine(pSVar43,pSVar23);
								if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
									if (pWVar35._LocalDead_k__BackingField == false) {
										bVar11 = false;
									}
									else {
										if (pWVar35._LocalKilledSelf_k__BackingField == false) {
											bVar11 = false;
										}
										else if (pWVar35._LocalDeathCause_k__BackingField == 0) {
											pWVar59 = pWVar35.Stats;
											iVar13 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar35);
											if ((pWVar59 == null) || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar59,iVar13), pWVar25 == null)) break;
											bVar11 = pWVar25.suicides == this._suicides_5__29 + 1;
										}
										else {
											bVar11 = false;
										}
										if (__this_02 == null) break;
									}
									Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,"shooting yourself in the head: dead, counted as a suicide",in_x3);
									fVar67 = (float)((Wardraft_Audio_GoreAudio.PopsPlayed + Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField) - this._gore0_5__31);
									SStack_210._0_4_ = fVar67;
									pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
									WStack_270._0_4_ = Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField;
									pIVar26 = func_0x02600b74(int_TypeInfo,&WStack_270);
									WStack_2f0.grip = (float)Wardraft_Audio_GoreAudio.PopsPlayed;
									arg2 = func_0x02600b74(int_TypeInfo,&WStack_2f0);
									pSVar23 = System_String.Format("real self headshot plays ONE gore sound ({0}: impact {1}, head break {2})",pIVar22,pIVar26,arg2);
									Wardraft_Dev_SelfKillSelfTest.Check(__this_02,fVar67 == 1.4013e-45,pSVar23,arg2);
									if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									this._life_5__33 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
									func_0x026009b8(&this._life_5__33);
									pWVar21 = Wardraft_Combat_CombatSettings.Get();
									if (pWVar21 != null) {
										fVar67 = pWVar21.fadeTime;
										pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar22,fVar67 + 0.3);
										this.__2__current = pIVar22;
										func_0x026009b8(&this.__2__current,pIVar22);
										iVar13 = 0x16;
										goto code_r0x02b0b87c;
									}
								}
							}
						}
					}
					break;
				}
			}
			goto code_r0x02b0c550;
		case 0x16:
			this.__1__state = -1;
			pWVar51 = this._life_5__33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar51,null);
			if (bVar11) {
				pWVar51 = this._life_5__33;
				if (pWVar51 == null) break;
				if (pWVar51._Spectating_k__BackingField == false) goto code_r0x02b08c28;
				pSVar23 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(pWVar51);
				pWVar58 = this.__8__1;
				if ((pWVar58 == null) || (pWVar35 = pWVar58.core, pWVar35 == null)) break;
				SStack_210.value._4_8_ = *(undefined8 *)&(pWVar35._LocalLastDeath_k__BackingField).cause;
				uVar66 = (pWVar35._LocalLastDeath_k__BackingField).victim;
				uVar82 = (pWVar35._LocalLastDeath_k__BackingField).killer;
				uStack_1f8._0_1_ = (pWVar35._LocalLastDeath_k__BackingField).thrown;
				uStack_1f8._1_7_ = *(undefined7 *)&(pWVar35._LocalLastDeath_k__BackingField).field_0x19;
				pSStack_200 = (pWVar35._LocalLastDeath_k__BackingField).weapon;
				SStack_210._0_4_ = uVar66;
				SStack_210.value.x = (float)uVar82;
				nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
				System_Func<int,_object>.ctor(nameOf,pWVar58, (longlong)Method_Wardraft_Dev_SelfKillSelfTest_<>c__DisplayClass18_0_<Test>b__2__, 0x0);
				s = Wardraft_Combat_DeathScreenSettings.Get();
				if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
				}
				WStack_4b0.killer = (int)SStack_210.value.x;
				WStack_4b0.victim = SStack_210._0_4_;
				WStack_4b0._8_8_ = SStack_210.value._4_8_;
				WStack_4b0.thrown = uStack_1f8._0_1_;
				WStack_4b0._25_7_ = uStack_1f8._1_7_;
				WStack_4b0.weapon = pSStack_200;
				pSVar19 = Wardraft_Combat_DeathMessages.ForVictim(&WStack_4b0,nameOf,s);
				if (pSVar23 == null) break;
				bVar11 = System_String.Contains(pSVar23,pSVar19);
				if (bVar11) {
					if (this._me_5__2 == null) break;
					pWVar45 = this._me_5__2.corpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pWVar45,null);
					if (bVar11) {
						if ((this._me_5__2 == null) || (pWVar45 = this._me_5__2.corpse, pWVar45 == null)) break;
						cVar56 = pWVar45.active;
					}
					else {
						cVar56 = '\0';
					}
				}
				else {
					cVar56 = '\0';
				}
			}
			else {
		code_r0x02b08c28:
				cVar56 = '\0';
			}
			pWVar51 = this._life_5__33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar51,null);
			pSVar23 = "normal death: own body, countdown + \"";
			pSVar19 = "";
			if (bVar11) {
				if (this._life_5__33 == null) break;
				pSVar19 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(this._life_5__33);
			}
			pMVar30 = 0x0;
			pSVar23 = System_String.Concat(pSVar23,pSVar19,"\"");
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,cVar56 != '\0',pSVar23,pMVar30);
			fVar67 = UnityEngine_Time.get_time();
			pWVar21 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar21 == null) break;
			this._until_5__34 = fVar67 + pWVar21.respawnDelay + 2.0;
			goto code_r0x02b08ebc;
		case 0x17:
			this.__1__state = -1;
		code_r0x02b08ebc:
			if ((this.__8__1 != null) && (pWVar35 = this.__8__1.core, pWVar35 != null)) {
				if ((pWVar35._LocalDead_k__BackingField == false) || (fVar67 = UnityEngine_Time.get_time(), this._until_5__34 <= fVar67)) {
					pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar22,0.3);
					this.__2__current = pIVar22;
					func_0x026009b8(&this.__2__current,pIVar22);
					iVar13 = 0x18;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar13 = 0x17;
				}
				goto code_r0x02b0b87c;
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar35 = this.__8__1.core, pWVar35 == null)) break;
			if (pWVar35._LocalDead_k__BackingField == false) {
				iVar13 = pWVar35._LocalHealth_k__BackingField;
				pWVar21 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar21 == null) break;
				bVar11 = iVar13 == pWVar21.maxHealth;
			}
			else {
				bVar11 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_SelfKillSelfTest.Check(__this_02,bVar11,"respawned with full health",in_x3);
			pWVar36 = this._right_5__5;
			SStack_210.value.y = 0.0;
			SStack_210.value.z = 0.0;
			SStack_210._0_4_ = 0.0;
			SStack_210.value.x = 0.0;
			pSStack_200 = 0x0;
			if (pWVar36 == null) break;
			(pWVar36._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar36._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar36._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar36._Simulated_k__BackingField).value.primary = false;
			(pWVar36._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar36._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar36._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar36._Simulated_k__BackingField).value.grip = 0.0;
			pWVar36 = this._left_5__4;
			WStack_270.insertMag = 0x0;
			WStack_270.holdStill = false;
			WStack_270._1_3_ = 0;
			WStack_270.tag = 0;
			WStack_270.chambered = false;
			WStack_270._17_3_ = 0;
			WStack_270.rounds = 0;
			if (pWVar36 == null) break;
			(pWVar36._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar36._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar36._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar36._Simulated_k__BackingField).value.primary = false;
			(pWVar36._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar36._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar36._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar36._Simulated_k__BackingField).value.grip = 0.0;
			pWVar52 = this._glock_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar52,null);
			if (bVar11) {
				if (this._net_5__6 == null) break;
				Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__6,this._glock_5__9);
			}
		code_r0x02b095bc:
			pSVar43 = __this_02.report;
			pSVar23 = "ALL PASSED";
			if ((float)__this_02.failures != 0.0) {
				SStack_210._0_4_ = __this_02.failures;
				pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_210);
				pSVar23 = System_String.Format("{0} FAILED",pIVar22);
			}
			if (pSVar43 != null) {
				System_Text_StringBuilder.AppendLine(pSVar43,pSVar23);
				pSVar43 = __this_02.report;
				if (pSVar43 != null) {
					pSVar23 =  (*(pSVar43.klass.vtable)._3_ToString.methodPtr) (pSVar43,(pSVar43.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_SelfKillSelfTest._LastReport_k__BackingField = pSVar23;
					func_0x026009b8(Wardraft_Dev_SelfKillSelfTest_TypeInfo.static_fields,pSVar23);
					iVar13 = __this_02.failures;
					if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 = Wardraft_Dev_SelfKillSelfTest_TypeInfo;
					Wardraft_Dev_SelfKillSelfTest._Failures_k__BackingField = iVar13;
					if ((pWVar14._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar14 = Wardraft_Dev_SelfKillSelfTest_TypeInfo;
					}
					pSVar23 = pWVar14.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar23);
					if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo);
					}
					Wardraft_Dev_SelfKillSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
		}
		code_r0x02b0c54c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfKillSelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SelfKillSelfTest : MonoBehaviour // TypeDefIndex: 1454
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

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfKillSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SelfKillSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfKillSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SelfKillSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfKillSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfKillSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfKillSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfKillSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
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

		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SelfKillSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SelfKillSelfTest.Test(this,method);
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

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_SelfKillSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SelfKillSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SelfKillSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_SelfKillSelfTest_TypeInfo.static_fields;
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

	public static void StopXR()
	{
		System_String_o *pSVar1;
		bool bVar2;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Object_c *pUVar10;
		Il2CppType *pIVar11;
		UnityEngine_ILogger_o *pUVar12;

		if ((UnityEngine_XR_Management_XRGeneralSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_XR_Management_XRGeneralSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 =  UnityEngine_XR_Management_XRGeneralSettings.s_Instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (!bVar2) {
			return;
		}
		if (pUVar9 != null) {
			pUVar10 = pUVar9[1].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (!bVar2) {
				return;
			}
			pUVar10 = pUVar9[1].klass;
			if (pUVar10 != null) {
				if (*(char *)&(pUVar10._1).namespaze == '\0') {
					return;
				}
				UnityEngine_XR_Management_XRManagerSettings.StopSubsystems(pUVar10);
				pUVar10 = pUVar9[1].klass;
				if (pUVar10 != null) {
					method_00 = 0x0;
					if (*(char *)&(pUVar10._1).namespaze != '\0') {
						UnityEngine_XR_Management_XRManagerSettings.StopSubsystems(pUVar10,method_00);
						pIVar11 = &(pUVar10._1).this_arg;
						pUVar9 = pIVar11.data;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
						if (bVar2) {
							plVar3 = pIVar11.data;
							(**(code **)(*plVar3 + 0x1a8))(plVar3,*(undefined8 *)(*plVar3 + 0x1b0));
							pIVar11.data = (void *)0x0;
							func_0x026009b8(pIVar11,0);
						}
						*(undefined1 *)&(pUVar10._1).namespaze = 0;
						return;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar1 = "Call to DeinitializeLoader without an initialized manager.Please make sure wait for initialization to complete before calling this API.";
					uVar5 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar5 = extraout_x1_01;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar12 = UnityEngine_Debug.s_Logger;
					lVar6 = *(long *)pUVar12;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
								goto LAB_05439808;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar4 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
					(*(code *)*puVar4)(pUVar12,2,pSVar1,puVar4[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void LocalHands(out HandGrabber left, out HandGrabber right)
	{
		Il2CppObject *this;
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		UnityEngine_Transform_o *__this_02;
		Wardraft_Interaction_HandGrabber_o *__;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		*right = 0x0;
		func_0x026009b8(right,0);
		*left = 0x0;
		func_0x026009b8(left,0);
		__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method);
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
		}
		__this_01 = Wardraft_Interaction_HandGrabber.All;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
		SStack_b0._index = SStack_c8._index;
		SStack_b0._version = SStack_c8._version;
		SStack_b0._list = SStack_c8._list;
		SStack_b0._current = SStack_c8._current;
		while( true ) {
			do {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
				this = SStack_b0._current;
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					return;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			} while (bVar1);
			__this_02 = UnityEngine_Component.get_transform(this);
			UVar5 = UnityEngine_Transform.get_position(__this_02);
			if (__this_00 == null) break;
			UVar6 = UnityEngine_Transform.get_position(__this_00);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar2 = UVar5.x - UVar6.x;
			fVar3 = UVar5.y - UVar6.y;
			fVar4 = UVar5.z - UVar6.z;
			if (SQRT(fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3) <= 3.0) {
				if (*(int *)((long)this + 0x20) == 4) {
					*left = this;
					func_0x026009b8(left,this);
				}
				else {
					*right = this;
					func_0x026009b8(right,this);
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SelfKillSelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SelfKillSelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static string PartName(int i)
	{
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		int iStack_14;

		iStack_14 = i;
		switch(i) {
		case 0:
			ppSVar2 = &"head";
			break;
		case 1:
			ppSVar2 = &"torso";
			break;
		case 2:
			ppSVar2 = &"left upper arm";
			break;
		case 3:
			ppSVar2 = &"left forearm";
			break;
		case 4:
			ppSVar2 = &"left hand";
			break;
		case 5:
			ppSVar2 = &"right upper arm";
			break;
		case 6:
			ppSVar2 = &"right forearm";
			break;
		case 7:
			ppSVar2 = &"right hand";
			break;
		default:
			pSVar1 = System_Int32.ToString((int)&iStack_14);
			pSVar1 = System_String.Concat("part ",pSVar1);
			return pSVar1;
		}
		return *ppSVar2;
	}

	[IteratorStateMachine(typeof(SelfKillSelfTest.<Aim>d__20))]
	private static IEnumerator Aim(HandGrabber hand, Gun gun, Vector3 muzzleAt, Vector3 dir, Nullable<Vector3> target)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_SelfKillSelfTest_<Aim>d__20_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[3].klass = hand;
		func_0x026009b8(this + 3,hand);
		this[2].klass = gun;
		func_0x026009b8(this + 2,gun);
		*(float *)&this[3].monitor = muzzleAt.x;
		*(float *)((long)&this[3].monitor + 4) = muzzleAt.y;
		*(float *)&this[3].field_0x10 = muzzleAt.z;
		*(float *)&this[2].monitor = dir.x;
		*(float *)((long)&this[2].monitor + 4) = dir.y;
		*(float *)&this[2].field_0x10 = dir.z;
		this[1].monitor = target._0_8_;
		*(long *)&this[1].field_0x10 = target.value._4_8_;
		return this;
	}

	[IteratorStateMachine(typeof(SelfKillSelfTest.<Fire>d__21))]
	private static IEnumerator Fire(HandGrabber hand)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_SelfKillSelfTest_<Fire>d__21_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		return this;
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
		Wardraft_Dev_SelfKillSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_SelfKillSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_SelfKillSelfTest_TypeInfo.static_fields;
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

