// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class MagCapacitySelfTest.<F>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1255
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int n; // 0x20
	private int <i>5__2; // 0x24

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

		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__2 + 1;
			this._i_5__2 = iVar1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			this._i_5__2 = 0;
			iVar1 = 0;
		}
		if (this.n <= iVar1) {
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MagCapacitySelfTest_<F>d__17_System_Collections_IEnumerator_Reset__);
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
private sealed class MagCapacitySelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1256
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MagCapacitySelfTest <>4__this; // 0x20
	private NetworkDemoDriver <demo>5__2; // 0x28
	private HealthWatch <watch>5__3; // 0x30
	private CombatNetwork <core>5__4; // 0x38
	private ItemNetwork <net>5__5; // 0x40
	private HandGrabber <left>5__6; // 0x48
	private HandGrabber <right>5__7; // 0x50
	private ItemPrefabLibrary <lib>5__8; // 0x58
	[TupleElementNames(new[] { "gun", "mag", "rounds" })]
	private ValueTuple<string, string, int>[] <>7__wrap8; // 0x60
	private int <>7__wrap9; // 0x68
	[TupleElementNames(new[] { "gun", "mag", "rounds" })]
	private ValueTuple<string, string, int> <e>5__11; // 0x70
	private NetworkedGrabbable <mag>5__12; // 0x88
	private NetworkedGrabbable <g>5__13; // 0x90
	private Gun <gun>5__14; // 0x98
	private Magazine <seated>5__15; // 0xA0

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
		System_ValueTuple_string__string__int__o *pSVar1;
		uint uVar2;
		undefined4 uVar3;
		undefined8 uVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Combat_HealthWatch_o *pWVar8;
		System_String_array *values;
		UnityEngine_Object_o *pUVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *arg2;
		System_String_o *pSVar11;
		UnityEngine_Transform_o *pUVar12;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar13;
		System_String_o *str2;
		Wardraft_Weapons_Magazine_o *pWVar14;
		System_Collections_IEnumerator_o *pSVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		Wardraft_Weapons_Gun_o *pWVar16;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *in_x3;
		MethodInfo *pMVar17;
		uint uVar18;
		Wardraft_Weapons_MagazineWell_o *pWVar19;
		Wardraft_Network_Items_NetworkedGun_o *pWVar20;
		System_ValueTuple_string__string__int__array *pSVar21;
		System_Text_StringBuilder_o *pSVar22;
		int iVar23;
		Wardraft_Dev_MagCapacitySelfTest_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *pWVar24;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar25;
		Wardraft_Combat_CombatNetwork_o **ppWVar26;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar27;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar28;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar29;
		Wardraft_Network_Items_ItemNetwork_o *pWVar30;
		Wardraft_Weapons_Gun_o **ppWVar31;
		System_String_o *pSVar32;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar33;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar34;
		UnityEngine_Object_o *pUVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Quaternion_o UVar37;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1c0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_190;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_160;
		int iStack_14c;
		bool bStack_148;
		undefined7 uStack_147;
		Wardraft_Interaction_HandGrabber_o *pWStack_140;
		int iStack_138;
		undefined4 uStack_134;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_130;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_100;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		int iStack_cc;
		System_Nullable_int__o SStack_c8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_c0;

		WStack_c0.exactPose = false;
		WStack_c0._25_7_ = 0;
		WStack_c0.chambered = false;
		WStack_c0._17_3_ = 0;
		WStack_c0.rounds = 0;
		WStack_c0.reserve = 0;
		WStack_c0._44_4_ = 0;
		WStack_c0.grabWith = 0x0;
		WStack_c0.insertMag = 0x0;
		WStack_c0.holdStill = false;
		WStack_c0._1_3_ = 0;
		WStack_c0.tag = 0;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MagCapacitySelfTest._Running_k__BackingField = true;
			if (__this_00 == null) goto code_r0x02a5a0bc;
			__this_00.failures = 0;
			pSVar22 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar22,"=== Mag capacity self-test (real-life sizes) ===\n");
			__this_00.report = pSVar22;
			func_0x026009b8(&__this_00.report,pSVar22);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar27 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar25 = &this._demo_5__2;
			*ppWVar25 = pWVar27;
			func_0x026009b8(ppWVar25,pWVar27);
			bVar5 = UnityEngine_Object.op_Inequality(*ppWVar25,null);
			if (bVar5) {
				if (*ppWVar25 == null) goto code_r0x02a5a0bc;
				UnityEngine_Behaviour.set_enabled(*ppWVar25,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<HealthWatch>__);
			this._watch_5__3 = pWVar8;
			func_0x026009b8();
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar26 = &this._core_5__4;
			*ppWVar26 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar26);
			ppWVar33 = &this._net_5__5;
			*ppWVar33 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar33);
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__6,&this._right_5__7);
			pWVar29 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			ppWVar28 = &this._lib_5__8;
			*ppWVar28 = pWVar29;
			func_0x026009b8(ppWVar28,pWVar29);
			bVar5 = UnityEngine_Object.op_Equality(this._watch_5__3,null);
			if (((!bVar5) && (*ppWVar26 != null)) && (*ppWVar33 != null)) {
				pWVar24 = this._right_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar24,null);
				if (!bVar5) {
					pWVar29 = *ppWVar28;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(pWVar29,null);
					method = extraout_x1_00;
					if (!bVar5) goto code_r0x02a58f00;
				}
			}
			bVar5 = false;
			pSVar11 = "needs the HealthWatch + spawned local player";
			goto code_r0x02a59a84;
		case 1:
			this.__1__state = -1;
		code_r0x02a58f00:
			if (this._core_5__4 != null) {
				if (this._core_5__4._LocalDead_k__BackingField != false) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pWVar24 = this._right_5__7;
				if (pWVar24 == null) goto code_r0x02a5a0bc;
				if (pWVar24._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar24);
					method = extraout_x1_10;
				}
				pWVar24 = this._left_5__6;
				if (pWVar24 == null) goto code_r0x02a5a0bc;
				if (pWVar24._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar24);
					method = extraout_x1_11;
				}
				if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_12;
				}
				iVar7 = 2;
				iVar23 = 2;
				goto code_r0x02a5a054;
			}
			goto code_r0x02a5a0bc;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap8 = Wardraft_Dev_MagCapacitySelfTest.Expected;
			func_0x026009b8(&this.__7__wrap8);
			uVar18 = 0;
			this.__7__wrap9 = 0;
			break;
		case 3:
			this.__1__state = -1;
			pSVar11 = System_Int32.ToString((int)this + 0x80);
			pSVar11 = System_String.Concat(pSVar11,"+1");
			if (this._watch_5__3 == null) goto code_r0x02a5a0bc;
			pSVar32 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__3);
			bVar5 = System_String.op_Equality(pSVar32,pSVar11);
			values = func_0x02600adc(string___TypeInfo,6);
			if (values == null) goto code_r0x02a5a0bc;
			if ((int)values.Length != 0) {
				values[0] = (this._e_5__11).Item1;
				func_0x026009b8(values.m_Items);
				if ((uint)values.Length < 2) goto code_r0x02a5a0c0;
				values[1] = ": watch shows \"";
				func_0x026009b8();
				if (this._watch_5__3 == null) goto code_r0x02a5a0bc;
				pSVar32 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__3);
				if ((uint)values.Length < 3) goto code_r0x02a5a0c0;
				values[2] = pSVar32;
				func_0x026009b8(values.m_Items + 2,pSVar32);
				if ((uint)values.Length < 4) goto code_r0x02a5a0c0;
				values[3] = "\" (want ";
				func_0x026009b8(values.m_Items + 3);
				if ((uint)values.Length < 5) goto code_r0x02a5a0c0;
				values[4] = pSVar11;
				func_0x026009b8(values.m_Items + 4,pSVar11);
				if ((uint)values.Length < 6) goto code_r0x02a5a0c0;
				values[5] = ")";
				func_0x026009b8();
				pSVar11 = System_String.Concat(values);
				if (__this_00 == null) goto code_r0x02a5a0bc;
				Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,in_x3);
				if ((this._gun_5__14 == null) || (pWVar19 = this._gun_5__14.magazineWell, pWVar19 == null)) goto code_r0x02a5a0bc;
				this._seated_5__15 = pWVar19._Current_k__BackingField;
				func_0x026009b8(&this._seated_5__15);
				if (this._gun_5__14 == null) goto code_r0x02a5a0bc;
				pWVar19 = this._gun_5__14.magazineWell;
				if (pWVar19 == null) goto code_r0x02a5a0bc;
				Wardraft_Weapons_MagazineWell.Eject(pWVar19,UnityEngine_Vector3.zeroVector);
				pMVar17 = extraout_x1_01;
				if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar17 = extraout_x1_02;
				}
				pSVar15 = Wardraft_Dev_MagCapacitySelfTest.F(2,pMVar17);
				this.__2__current = pSVar15;
				func_0x026009b8(&this.__2__current,pSVar15);
				iVar7 = 4;
				goto code_r0x02a59600;
			}
			goto code_r0x02a5a0c0;
		case 4:
			this.__1__state = -1;
			pWVar14 = this._seated_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar5) {
				if ((this._gun_5__14 == null) || (pWVar19 = this._gun_5__14.magazineWell, pWVar19 == null)) goto code_r0x02a5a0bc;
				pWVar14 = pWVar19._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar14,null);
				if (!bVar5) goto code_r0x02a59500;
				if (this._seated_5__15 == null) goto code_r0x02a5a0bc;
				bVar5 = this._seated_5__15._Rounds_k__BackingField == (this._e_5__11).Item3;
			}
			else {
		code_r0x02a59500:
				bVar5 = false;
			}
			pSVar11 = "{0}: ejected / dropped mag still has {1} rounds";
			pSVar32 = (this._e_5__11).Item1;
			SStack_c8.hasValue = false;
			SStack_c8._1_3_ = 0;
			SStack_c8.value = 0;
			if (this._seated_5__15 != null) {
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				System_Nullable<int>.ctor(&SStack_100, this._seated_5__15._Rounds_k__BackingField, Method_System_Nullable<int>__ctor__);
				SStack_c8 = (System_Nullable_int__o)SStack_100._0_8_;
			}
			pIVar10 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_c8);
			pMVar17 = 0x0;
			pSVar11 = System_String.Format(pSVar11,pSVar32,pIVar10);
			if (__this_00 != null) {
				Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,pMVar17);
				pWVar24 = this._right_5__7;
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				SStack_100.value.trigger = 0.0;
				SStack_100.value.primary = false;
				SStack_100.value.secondary = false;
				SStack_100.value._10_2_ = 0;
				SStack_100.value.stick.x = 0.0;
				SStack_100.value.stick.y = 0.0;
				WStack_160.grip = 0.0;
				WStack_160.trigger = 0.0;
				WStack_160.primary = false;
				WStack_160.secondary = false;
				WStack_160._10_2_ = 0;
				WStack_160.stick.x = 0.0;
				WStack_160.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_100,&WStack_160, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar24 != null) {
					(pWVar24._Simulated_k__BackingField).value.stick = SStack_100.value.stick;
					(pWVar24._Simulated_k__BackingField).value.trigger = SStack_100.value.trigger;
					(pWVar24._Simulated_k__BackingField).value.primary = SStack_100.value.primary;
					(pWVar24._Simulated_k__BackingField).value.secondary = SStack_100.value.secondary;
					*(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa = SStack_100.value._10_2_;
					(pWVar24._Simulated_k__BackingField).hasValue = SStack_100.hasValue;
					*(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1 = SStack_100._1_3_;
					(pWVar24._Simulated_k__BackingField).value.grip = SStack_100.value.grip;
					if (this._right_5__7 != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(this._right_5__7);
						pMVar17 = extraout_x1_06;
						if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar17 = extraout_x1_07;
						}
						pSVar15 = Wardraft_Dev_MagCapacitySelfTest.F(2,pMVar17);
						this.__2__current = pSVar15;
						func_0x026009b8(&this.__2__current,pSVar15);
						iVar7 = 5;
		code_r0x02a59600:
						this.__1__state = iVar7;
						return true;
					}
				}
			}
			goto code_r0x02a5a0bc;
		case 5:
			this.__1__state = -1;
			if (this._net_5__5 != null) {
				Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__5,this._g_5__13);
				pWVar13 = this._mag_5__12;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar13,null);
				pMVar17 = extraout_x1_03;
				if (bVar5) {
					if (this._net_5__5 == null) goto code_r0x02a5a0bc;
					Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__5,this._mag_5__12);
					pMVar17 = extraout_x1_04;
				}
				if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar17 = extraout_x1_05;
				}
				pSVar15 = Wardraft_Dev_MagCapacitySelfTest.F(1,pMVar17);
				this.__2__current = pSVar15;
				func_0x026009b8(&this.__2__current,pSVar15);
				this.__1__state = 6;
				return true;
			}
			goto code_r0x02a5a0bc;
		case 6:
			this.__1__state = -1;
			this._mag_5__12 = 0x0;
			func_0x026009b8(&this._mag_5__12,0);
			this._g_5__13 = 0x0;
			func_0x026009b8(&this._g_5__13,0);
			this._gun_5__14 = 0x0;
			func_0x026009b8(&this._gun_5__14,0);
			this._seated_5__15 = 0x0;
			func_0x026009b8(&this._seated_5__15,0);
			iVar7 = this.__7__wrap9;
			(this._e_5__11).Item1 = 0x0;
			(this._e_5__11).Item2 = 0x0;
			*(undefined8 *)&(this._e_5__11).Item3 = 0;
			uVar18 = iVar7 + 1;
			this.__7__wrap9 = uVar18;
		}
		pSVar21 = this.__7__wrap8;
		if (pSVar21 == null) goto code_r0x02a5a0bc;
		uVar2 = (uint)pSVar21.Length;
		if ((int)uVar18 < (int)uVar2) {
			if (uVar2 <= uVar18) {
		code_r0x02a5a0c0:
				ThrowIndexOutOfRangeException();
			}
			uVar3 = *(undefined4 *)&pSVar21[(int)uVar18].field_0x14;
			pSVar32 = pSVar21[(int)uVar18].Item2;
			pSVar11 = pSVar21[(int)uVar18].Item1;
			pSVar1 = &this._e_5__11;
			(this._e_5__11).Item3 = pSVar21[(int)uVar18].Item3;
			*(undefined4 *)&(this._e_5__11).field_0x14 = uVar3;
			(this._e_5__11).Item2 = pSVar32;
			(this._e_5__11).Item1 = pSVar11;
			func_0x026009b8(pSVar1,0);
			pWVar29 = this._lib_5__8;
			if (pWVar29 == null) goto code_r0x02a5a0bc;
			iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar29,(this._e_5__11).Item2);
			pUVar9 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar29,iVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
			pUVar35 = 0x0;
			if (bVar5) {
				if (pUVar9 == null) goto code_r0x02a5a0bc;
				pUVar35 =  UnityEngine_GameObject.GetComponent<object>(pUVar9,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar35,null);
			pSVar11 = "{0} prefab: capacity {1} (want {2})";
			if (bVar5) {
				if (pUVar35 == null) goto code_r0x02a5a0bc;
				pSVar32 = (this._e_5__11).Item2;
				bVar5 = (int)pUVar35[1].m_CachedPtr == (this._e_5__11).Item3;
		code_r0x02a59738:
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				System_Nullable<int>.ctor(&SStack_100,(int)pUVar35[1].m_CachedPtr, Method_System_Nullable<int>__ctor__);
				SStack_c8 = (System_Nullable_int__o)SStack_100._0_8_;
			}
			else {
				pSVar32 = (this._e_5__11).Item2;
				bVar5 = false;
				if (pUVar35 != null) goto code_r0x02a59738;
				SStack_c8.hasValue = false;
				SStack_c8._1_3_ = 0;
				SStack_c8.value = 0;
			}
			pIVar10 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_c8);
			iStack_cc = (this._e_5__11).Item3;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_cc);
			pSVar11 = System_String.Format(pSVar11,pSVar32,pIVar10,arg2);
			if (__this_00 == null) goto code_r0x02a5a0bc;
			Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,arg2);
			if (this._right_5__7 == null) goto code_r0x02a5a0bc;
			pWVar30 = this._net_5__5;
			pSVar11 = (this._e_5__11).Item2;
			pUVar12 = UnityEngine_Component.get_transform(this._right_5__7);
			if (pUVar12 == null) goto code_r0x02a5a0bc;
			UVar36 = UnityEngine_Transform.get_position(pUVar12);
			if ((this._right_5__7 == null) || (pUVar12 = UnityEngine_Component.get_transform(this._right_5__7), pUVar12 == null)) goto code_r0x02a5a0bc;
			UVar37 = UnityEngine_Transform.get_rotation(pUVar12);
			WStack_c0.reserve = 0;
			WStack_c0._44_4_ = 0;
			WStack_c0.grabWith = 0x0;
			WStack_c0.exactPose = true;
			WStack_c0._25_7_ = 0;
			WStack_c0.insertMag = 0x0;
			WStack_c0.holdStill = false;
			WStack_c0._1_3_ = 0;
			WStack_c0.tag = 0;
			WStack_c0.chambered = false;
			WStack_c0._17_3_ = 0;
			WStack_c0.rounds = -1;
			SStack_100.value.trigger = 0.0;
			SStack_100.value.primary = false;
			SStack_100.value.secondary = false;
			SStack_100.value._10_2_ = 0;
			SStack_100.hasValue = false;
			SStack_100._1_3_ = 0;
			SStack_100.value.grip = 0.0;
			uStack_e8 = 1;
			SStack_100.value.stick.x = 0.0;
			SStack_100.value.stick.y = -NAN;
			uStack_d8 = 0;
			uStack_e0 = 0;
			if (pWVar30 == null) goto code_r0x02a5a0bc;
			WStack_130.insertMag = 0x0;
			WStack_130.holdStill = false;
			WStack_130._1_3_ = 0;
			WStack_130.tag = 0;
			WStack_130.exactPose = true;
			WStack_130._25_7_ = 0;
			WStack_130.chambered = false;
			WStack_130._17_3_ = 0;
			WStack_130.rounds = -1;
			WStack_130.reserve = 0;
			WStack_130._44_4_ = 0;
			WStack_130.grabWith = 0x0;
			pWVar13 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar11,UVar36,UVar37,&WStack_130);
			ppWVar34 = &this._mag_5__12;
			*ppWVar34 = pWVar13;
			func_0x026009b8(ppWVar34,pWVar13);
			if (this._right_5__7 == null) goto code_r0x02a5a0bc;
			pWVar30 = this._net_5__5;
			pSVar11 = (this._e_5__11).Item1;
			pUVar12 = UnityEngine_Component.get_transform(this._right_5__7);
			if (pUVar12 == null) goto code_r0x02a5a0bc;
			UVar36 = UnityEngine_Transform.get_position(pUVar12);
			if ((this._right_5__7 == null) || (pUVar12 = UnityEngine_Component.get_transform(this._right_5__7), pUVar12 == null)) goto code_r0x02a5a0bc;
			UVar37 = UnityEngine_Transform.get_rotation(pUVar12);
			WStack_c0.holdStill = false;
			WStack_c0._1_3_ = 0;
			WStack_c0.tag = 0;
			WStack_c0.chambered = false;
			WStack_c0._17_3_ = 0;
			WStack_c0.rounds = 0;
			WStack_c0.reserve = 0;
			WStack_c0._44_4_ = 0;
			WStack_c0.grabWith = 0x0;
			WStack_c0.exactPose = true;
			WStack_c0._25_7_ = 0;
			WStack_c0.insertMag = *ppWVar34;
			func_0x026009b8((ulong)&WStack_c0 | 8);
			uVar4 = WStack_c0._16_8_;
			WStack_c0.chambered = true;
			WStack_160._8_4_ = SUB84(WStack_c0.insertMag,0);
			WStack_160.stick.x = (float)((ulong)WStack_c0.insertMag >> 0x20);
			WStack_160.grip = WStack_c0._0_4_;
			WStack_160.trigger = WStack_c0.tag;
			bStack_148 = WStack_c0.exactPose;
			uStack_147 = WStack_c0._25_7_;
			WStack_160.stick.y = WStack_c0._16_4_;
			iStack_14c = SUB84(uVar4,4);
			iStack_138 = WStack_c0.reserve;
			uStack_134 = WStack_c0._44_4_;
			pWStack_140 = WStack_c0.grabWith;
			if (pWVar30 == null) goto code_r0x02a5a0bc;
			WStack_190.insertMag = WStack_c0.insertMag;
			WStack_190.holdStill = WStack_c0.holdStill;
			WStack_190._1_3_ = WStack_c0._1_3_;
			WStack_190.tag = WStack_c0.tag;
			WStack_190.rounds = iStack_14c;
			WStack_190._16_4_ = WStack_160.stick.y;
			WStack_190.exactPose = WStack_c0.exactPose;
			WStack_190._25_7_ = WStack_c0._25_7_;
			WStack_190.reserve = WStack_c0.reserve;
			WStack_190._44_4_ = WStack_c0._44_4_;
			WStack_190.grabWith = WStack_c0.grabWith;
			pWVar13 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar11,UVar36,UVar37,&WStack_190);
			ppWVar34 = &this._g_5__13;
			*ppWVar34 = pWVar13;
			func_0x026009b8(ppWVar34,pWVar13);
			pWVar13 = *ppWVar34;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar13,null);
			pWVar16 = 0x0;
			if (bVar5) {
				if ((*ppWVar34 == null) || (pWVar20 = (*ppWVar34)._Gun_k__BackingField, pWVar20 == null)) goto code_r0x02a5a0bc;
				pWVar16 = pWVar20.gun;
			}
			ppWVar31 = &this._gun_5__14;
			*ppWVar31 = pWVar16;
			func_0x026009b8(ppWVar31);
			pWVar16 = *ppWVar31;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
			if (bVar5) {
				pWVar16 = *ppWVar31;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar16);
				bVar5 = System_String.op_Equality(pSVar11,(this._e_5__11).Item2);
			}
			else {
				bVar5 = false;
			}
			pSVar11 = pSVar1.Item1;
			pWVar16 = *ppWVar31;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar16,null);
			pSVar32 = ": the pouch hands out ";
			str2 = "?";
			if (bVar6) {
				pWVar16 = *ppWVar31;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				str2 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar16);
			}
			pMVar17 = 0x0;
			pSVar11 = System_String.Concat(pSVar11,pSVar32,str2);
			Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,pMVar17);
			pWVar30 = this._net_5__5;
			pWVar16 = this._gun_5__14;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar16);
			if ((this._left_5__6 == null) || (pUVar12 = UnityEngine_Component.get_transform(this._left_5__6), pUVar12 == null)) goto code_r0x02a5a0bc;
			UVar36 = UnityEngine_Transform.get_position(pUVar12);
			if ((this._left_5__6 == null) || (pUVar12 = UnityEngine_Component.get_transform(this._left_5__6), pUVar12 == null)) goto code_r0x02a5a0bc;
			UVar37 = UnityEngine_Transform.get_rotation(pUVar12);
			WStack_c0.reserve = 0;
			WStack_c0._44_4_ = 0;
			WStack_c0.grabWith = 0x0;
			WStack_c0.exactPose = true;
			WStack_c0._25_7_ = 0;
			WStack_c0.insertMag = 0x0;
			WStack_c0.holdStill = false;
			WStack_c0._1_3_ = 0;
			WStack_c0.tag = 0;
			WStack_c0.chambered = false;
			WStack_c0._17_3_ = 0;
			WStack_c0.rounds = -1;
			SStack_100.value.trigger = 0.0;
			SStack_100.value.primary = false;
			SStack_100.value.secondary = false;
			SStack_100.value._10_2_ = 0;
			SStack_100.hasValue = false;
			SStack_100._1_3_ = 0;
			SStack_100.value.grip = 0.0;
			uStack_e8 = 1;
			SStack_100.value.stick.x = 0.0;
			SStack_100.value.stick.y = -NAN;
			uStack_d8 = 0;
			uStack_e0 = 0;
			if (pWVar30 == null) goto code_r0x02a5a0bc;
			WStack_1c0.insertMag = 0x0;
			WStack_1c0.holdStill = false;
			WStack_1c0._1_3_ = 0;
			WStack_1c0.tag = 0;
			WStack_1c0.exactPose = true;
			WStack_1c0._25_7_ = 0;
			WStack_1c0.chambered = false;
			WStack_1c0._17_3_ = 0;
			WStack_1c0.rounds = -1;
			WStack_1c0.reserve = 0;
			WStack_1c0._44_4_ = 0;
			WStack_1c0.grabWith = 0x0;
			pWVar13 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar11,UVar36,UVar37,&WStack_1c0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar5) {
				if (((pWVar13 == null) || (pWVar13._Mag_k__BackingField == null)) || (pWVar14 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar13._Mag_k__BackingField), pWVar14 == null)) goto code_r0x02a5a0bc;
				pSVar11 = (this._e_5__11).Item1;
				bVar5 = pWVar14._Rounds_k__BackingField == (this._e_5__11).Item3;
		code_r0x02a59edc:
				pSVar32 = "{0}: pouch mag spawns with {1} rounds";
				if ((pWVar13._Mag_k__BackingField == null) || (pWVar14 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar13._Mag_k__BackingField), pWVar14 == null)) goto code_r0x02a5a0bc;
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				System_Nullable<int>.ctor(&SStack_100,pWVar14._Rounds_k__BackingField, Method_System_Nullable<int>__ctor__);
			}
			else {
				pSVar11 = pSVar1.Item1;
				bVar5 = false;
				if (pWVar13 != null) goto code_r0x02a59edc;
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				pSVar32 = "{0}: pouch mag spawns with {1} rounds";
			}
			pIVar10 =  func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_100);
			pMVar17 = 0x0;
			pSVar11 = System_String.Format(pSVar32,pSVar11,pIVar10);
			Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,pMVar17);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar5) {
				if (this._net_5__5 == null) goto code_r0x02a5a0bc;
				Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__5,pWVar13);
			}
			if ((this._g_5__13 != null) && (this._right_5__7 != null)) {
				Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__7,  this._g_5__13._Grabbable_k__BackingField);
				pWVar24 = this._right_5__7;
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				SStack_100.value.trigger = 0.0;
				SStack_100.value.primary = false;
				SStack_100.value.secondary = false;
				SStack_100.value._10_2_ = 0;
				SStack_100.value.stick.x = 0.0;
				SStack_100.value.stick.y = 0.0;
				WStack_160.stick.x = 0.0;
				WStack_160.stick.y = 0.0;
				WStack_160.grip = 1.0;
				WStack_160.trigger = 0.0;
				WStack_160.primary = false;
				WStack_160.secondary = false;
				WStack_160._10_2_ = 0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_100,&WStack_160, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar24 != null) {
					(pWVar24._Simulated_k__BackingField).value.stick = SStack_100.value.stick;
					(pWVar24._Simulated_k__BackingField).value.trigger = SStack_100.value.trigger;
					(pWVar24._Simulated_k__BackingField).value.primary = SStack_100.value.primary;
					(pWVar24._Simulated_k__BackingField).value.secondary = SStack_100.value.secondary;
					*(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa = SStack_100.value._10_2_;
					(pWVar24._Simulated_k__BackingField).hasValue = SStack_100.hasValue;
					*(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1 = SStack_100._1_3_;
					(pWVar24._Simulated_k__BackingField).value.grip = SStack_100.value.grip;
					method = extraout_x1_08;
					if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_09;
					}
					iVar7 = 3;
					iVar23 = 3;
		code_r0x02a5a054:
					pSVar15 = Wardraft_Dev_MagCapacitySelfTest.F(iVar7,method);
					this.__2__current = pSVar15;
					func_0x026009b8(&this.__2__current,pSVar15);
					this.__1__state = iVar23;
					return true;
				}
			}
			goto code_r0x02a5a0bc;
		}
		this.__7__wrap8 = 0x0;
		func_0x026009b8(&this.__7__wrap8,0);
		pWVar29 = this._lib_5__8;
		if (pWVar29 == null) goto code_r0x02a5a0bc;
		iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar29,"Harrow12");
		pUVar9 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar29,iVar7);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
		pUVar35 = 0x0;
		if (bVar5) {
			if (pUVar9 == null) goto code_r0x02a5a0bc;
			pUVar35 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar9,true,  Method_UnityEngine_GameObject_GetComponentInChildren<TubeMagazine>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar35,null);
		pSVar11 = "Harrow 12 (shotgun): tube holds {0} (want 11)";
		if (bVar5) {
			if (pUVar35 == null) goto code_r0x02a5a0bc;
			bVar5 = *(int *)&pUVar35[1].monitor == 0xb;
		code_r0x02a5961c:
			SStack_100.hasValue = false;
			SStack_100._1_3_ = 0;
			SStack_100.value.grip = 0.0;
			System_Nullable<int>.ctor(&SStack_100,*(int *)&pUVar35[1].monitor, Method_System_Nullable<int>__ctor__);
		}
		else {
			bVar5 = false;
			if (pUVar35 != null) goto code_r0x02a5961c;
			SStack_100.hasValue = false;
			SStack_100._1_3_ = 0;
			SStack_100.value.grip = 0.0;
		}
		pIVar10 =  func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_100);
		pSVar11 = System_String.Format(pSVar11,pIVar10);
		if (__this_00 != null) {
			Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,in_x3);
			pWVar29 = this._lib_5__8;
			if (pWVar29 != null) {
				iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar29,"Badger");
				pUVar9 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar29,iVar7);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar5) {
					if (pUVar9 == null) goto code_r0x02a5a0bc;
					pUVar9 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar9,true,  Method_UnityEngine_GameObject_GetComponentInChildren<Revolver>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
				}
				else {
					bVar5 = false;
				}
				SStack_100._0_4_ = 6;
				pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_100);
				pSVar11 = System_String.Format("Badger (revolver): {0} chambers (want 6)",pIVar10);
		code_r0x02a59a84:
				Wardraft_Dev_MagCapacitySelfTest.Check(__this_00,bVar5,pSVar11,in_x3);
				pWVar24 = this._right_5__7;
				SStack_100.hasValue = false;
				SStack_100._1_3_ = 0;
				SStack_100.value.grip = 0.0;
				SStack_100.value.trigger = 0.0;
				SStack_100.value.primary = false;
				SStack_100.value.secondary = false;
				SStack_100.value._10_2_ = 0;
				SStack_100.value.stick.x = 0.0;
				SStack_100.value.stick.y = 0.0;
				if (pWVar24 != null) {
					(pWVar24._Simulated_k__BackingField).value.stick.x = 0.0;
					(pWVar24._Simulated_k__BackingField).value.stick.y = 0.0;
					(pWVar24._Simulated_k__BackingField).value.trigger = 0.0;
					(pWVar24._Simulated_k__BackingField).value.primary = false;
					(pWVar24._Simulated_k__BackingField).value.secondary = false;
					*(undefined2 *)&(pWVar24._Simulated_k__BackingField).value.field_0xa = 0;
					(pWVar24._Simulated_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar24._Simulated_k__BackingField).field_0x1 = 0;
					(pWVar24._Simulated_k__BackingField).value.grip = 0.0;
					pWVar27 = this._demo_5__2;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar27,null);
					if (bVar5) {
						if (this._demo_5__2 == null) goto code_r0x02a5a0bc;
						UnityEngine_Behaviour.set_enabled(this._demo_5__2,true);
					}
					iVar7 = __this_00.failures;
					if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_MagCapacitySelfTest._Failures_k__BackingField = iVar7;
					pSVar22 = __this_00.report;
					pSVar11 = "ALL PASSED";
					if (__this_00.failures != 0) {
						SStack_100._0_4_ = __this_00.failures;
						pIVar10 =  func_0x02600b74(int_TypeInfo,&SStack_100);
						pSVar11 = System_String.Format("{0} FAILED",pIVar10);
					}
					if (pSVar22 != null) {
						System_Text_StringBuilder.AppendLine(pSVar22,pSVar11);
						pSVar22 = __this_00.report;
						if (pSVar22 != null) {
							pSVar11 =  (*(pSVar22.klass.vtable)._3_ToString.methodPtr) (pSVar22,(pSVar22.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_MagCapacitySelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_MagCapacitySelfTest._LastReport_k__BackingField = pSVar11;
							func_0x026009b8(Wardraft_Dev_MagCapacitySelfTest_TypeInfo.static_fields,pSVar11);
							if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 = Wardraft_Dev_MagCapacitySelfTest. _LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar11);
							if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_MagCapacitySelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
		}
		code_r0x02a5a0bc:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MagCapacitySelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MagCapacitySelfTest : MonoBehaviour // TypeDefIndex: 1257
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
	[TupleElementNames(new[] { "gun", "mag", "rounds" })]
	private static readonly ValueTuple<string, string, int>[] Expected; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MagCapacitySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MagCapacitySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MagCapacitySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MagCapacitySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MagCapacitySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MagCapacitySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MagCapacitySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MagCapacitySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MagCapacitySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MagCapacitySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MagCapacitySelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MagCapacitySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MagCapacitySelfTest.Test(this,method);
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
		Wardraft_Dev_MagCapacitySelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MagCapacitySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_MagCapacitySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MagCapacitySelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_MagCapacitySelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(MagCapacitySelfTest.<F>d__17))]
	private static IEnumerator F(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_MagCapacitySelfTest_<F>d__17_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	[IteratorStateMachine(typeof(MagCapacitySelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MagCapacitySelfTest_<Test>d__18_TypeInfo,method);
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
		System_ValueTuple_string__string__int__array *pSVar1;
		System_ValueTuple_string__string__int__array **ppSVar2;
		System_ValueTuple_object__object__int__o SStack_1b8;
		System_String_o *pSStack_1a0;
		System_String_o *pSStack_198;
		int iStack_190;
		undefined4 uStack_18c;
		System_ValueTuple_object__object__int__o SStack_188;
		System_String_o *pSStack_170;
		System_String_o *pSStack_168;
		int iStack_160;
		undefined4 uStack_15c;
		System_ValueTuple_object__object__int__o SStack_158;
		System_String_o *pSStack_140;
		System_String_o *pSStack_138;
		int iStack_130;
		undefined4 uStack_12c;
		System_ValueTuple_object__object__int__o SStack_128;
		System_String_o *pSStack_110;
		System_String_o *pSStack_108;
		int iStack_100;
		undefined4 uStack_fc;
		System_ValueTuple_object__object__int__o SStack_f8;
		System_String_o *pSStack_e0;
		System_String_o *pSStack_d8;
		int iStack_d0;
		undefined4 uStack_cc;
		System_ValueTuple_object__object__int__o SStack_c8;
		System_String_o *pSStack_b0;
		System_String_o *pSStack_a8;
		int iStack_a0;
		undefined4 uStack_9c;
		System_ValueTuple_object__object__int__o SStack_98;
		System_String_o *pSStack_80;
		System_String_o *pSStack_78;
		int iStack_70;
		undefined4 uStack_6c;
		System_ValueTuple_object__object__int__o SStack_68;

		Wardraft_Dev_MagCapacitySelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_MagCapacitySelfTest_TypeInfo.static_fields,"");
		pSVar1 =  func_0x02600adc(System_ValueTuple<string,_string,_int>___TypeInfo,8);
		SStack_68.Item1 = 0x0;
		SStack_68.Item2 = 0x0;
		SStack_68.Item3 = 0;
		SStack_68._20_4_ = 0;
		System_ValueTuple<object,_object,_int>.ctor(&SStack_68,"Glock","GlockMag", 0x1a,Method_System_ValueTuple<string,_string,_int>__ctor__);
		if (pSVar1 != null) {
			pSStack_78 = SStack_68.Item2;
			pSStack_80 = SStack_68.Item1;
			iStack_70 = SStack_68.Item3;
			uStack_6c = SStack_68._20_4_;
			if ((int)pSVar1.Length != 0) {
				pSVar1[0].Item3 = SStack_68.Item3;
				*(undefined4 *)&pSVar1[0].field_0x14 = SStack_68._20_4_;
				pSVar1[0].Item2 = SStack_68.Item2;
				pSVar1[0].Item1 = SStack_68.Item1;
				func_0x026009b8(pSVar1.m_Items,0);
				SStack_98.Item1 = 0x0;
				SStack_98.Item2 = 0x0;
				SStack_98.Item3 = 0;
				SStack_98._20_4_ = 0;
				System_ValueTuple<object,_object,_int>.ctor(&SStack_98,"TEC9", "TEC9Mag",0x30, Method_System_ValueTuple<string,_string,_int>__ctor__);
				iStack_a0 = SStack_98.Item3;
				uStack_9c = SStack_98._20_4_;
				pSStack_a8 = SStack_98.Item2;
				pSStack_b0 = SStack_98.Item1;
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1].Item3 = SStack_98.Item3;
					*(undefined4 *)&pSVar1[1].field_0x14 = SStack_98._20_4_;
					pSVar1[1].Item2 = SStack_98.Item2;
					pSVar1[1].Item1 = SStack_98.Item1;
					func_0x026009b8(pSVar1.m_Items + 1,0);
					SStack_c8.Item1 = 0x0;
					SStack_c8.Item2 = 0x0;
					SStack_c8.Item3 = 0;
					SStack_c8._20_4_ = 0;
					System_ValueTuple<object,_object,_int>.ctor(&SStack_c8,"StoatA2", "StoatA2Mag",0x32, Method_System_ValueTuple<string,_string,_int>__ctor__);
					iStack_d0 = SStack_c8.Item3;
					uStack_cc = SStack_c8._20_4_;
					pSStack_d8 = SStack_c8.Item2;
					pSStack_e0 = SStack_c8.Item1;
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2].Item3 = SStack_c8.Item3;
						*(undefined4 *)&pSVar1[2].field_0x14 = SStack_c8._20_4_;
						pSVar1[2].Item2 = SStack_c8.Item2;
						pSVar1[2].Item1 = SStack_c8.Item1;
						func_0x026009b8(pSVar1.m_Items + 2,0);
						SStack_f8.Item1 = 0x0;
						SStack_f8.Item2 = 0x0;
						SStack_f8.Item3 = 0;
						SStack_f8._20_4_ = 0;
						System_ValueTuple<object,_object,_int>.ctor(&SStack_f8,"WrenPDW", "WrenPDWMag",0x3c, Method_System_ValueTuple<string,_string,_int>__ctor__);
						iStack_100 = SStack_f8.Item3;
						uStack_fc = SStack_f8._20_4_;
						pSStack_108 = SStack_f8.Item2;
						pSStack_110 = SStack_f8.Item1;
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3].Item3 = SStack_f8.Item3;
							*(undefined4 *)&pSVar1[3].field_0x14 = SStack_f8._20_4_;
							pSVar1[3].Item2 = SStack_f8.Item2;
							pSVar1[3].Item1 = SStack_f8.Item1;
							func_0x026009b8(pSVar1.m_Items + 3,0);
							SStack_128.Item1 = 0x0;
							SStack_128.Item2 = 0x0;
							SStack_128.Item3 = 0;
							SStack_128._20_4_ = 0;
							System_ValueTuple<object,_object,_int>.ctor(&SStack_128,"Hornet50", "Hornet50Mag",0x4b, Method_System_ValueTuple<string,_string,_int>__ctor__);
							iStack_130 = SStack_128.Item3;
							uStack_12c = SStack_128._20_4_;
							pSStack_138 = SStack_128.Item2;
							pSStack_140 = SStack_128.Item1;
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4].Item3 = SStack_128.Item3;
								*(undefined4 *)&pSVar1[4].field_0x14 = SStack_128._20_4_;
								pSVar1[4].Item2 = SStack_128.Item2;
								pSVar1[4].Item1 = SStack_128.Item1;
								func_0x026009b8(pSVar1.m_Items + 4,0);
								SStack_158.Item1 = 0x0;
								SStack_158.Item2 = 0x0;
								SStack_158.Item3 = 0;
								SStack_158._20_4_ = 0;
								System_ValueTuple<object,_object,_int>.ctor(&SStack_158,"MartenC5", "MartenC5Mag",0x1e, Method_System_ValueTuple<string,_string,_int>__ctor__);
								iStack_160 = SStack_158.Item3;
								uStack_15c = SStack_158._20_4_;
								pSStack_168 = SStack_158.Item2;
								pSStack_170 = SStack_158.Item1;
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5].Item3 = SStack_158.Item3;
									*(undefined4 *)&pSVar1[5].field_0x14 = SStack_158._20_4_;
									pSVar1[5].Item2 = SStack_158.Item2;
									pSVar1[5].Item1 = SStack_158.Item1;
									func_0x026009b8(pSVar1.m_Items + 5,0);
									SStack_188.Item1 = 0x0;
									SStack_188.Item2 = 0x0;
									SStack_188.Item3 = 0;
									SStack_188._20_4_ = 0;
									System_ValueTuple<object,_object,_int>.ctor(&SStack_188,"Taiga39", "Taiga39Mag",0x1e,  Method_System_ValueTuple<string,_string,_int>__ctor__);
									iStack_190 = SStack_188.Item3;
									uStack_18c = SStack_188._20_4_;
									pSStack_198 = SStack_188.Item2;
									pSStack_1a0 = SStack_188.Item1;
									if (6 < (uint)pSVar1.Length) {
										pSVar1[6].Item3 = SStack_188.Item3;
										*(undefined4 *)&pSVar1[6].field_0x14 = SStack_188._20_4_;
										pSVar1[6].Item2 = SStack_188.Item2;
										pSVar1[6].Item1 = SStack_188.Item1;
										func_0x026009b8(pSVar1.m_Items + 6,0);
										SStack_1b8.Item1 = 0x0;
										SStack_1b8.Item2 = 0x0;
										SStack_1b8.Item3 = 0;
										SStack_1b8._20_4_ = 0;
										System_ValueTuple<object,_object,_int>.ctor(&SStack_1b8,"Osprey50", "Osprey50Mag",8,  Method_System_ValueTuple<string,_string,_int>__ctor__);
										if (7 < (uint)pSVar1.Length) {
											pSVar1[7].Item3 = SStack_1b8.Item3;
											*(undefined4 *)&pSVar1[7].field_0x14 = SStack_1b8._20_4_;
											pSVar1[7].Item2 = SStack_1b8.Item2;
											pSVar1[7].Item1 = SStack_1b8.Item1;
											func_0x026009b8(pSVar1.m_Items + 7,0);
											ppSVar2 = &Wardraft_Dev_MagCapacitySelfTest.Expected;
											*ppSVar2 = pSVar1;
											func_0x026009b8(ppSVar2,pSVar1);
											return;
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
}

