// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class WatchHudSelfTest.<>c // TypeDefIndex: 1538
{
	// Fields
	public static readonly WatchHudSelfTest.<>c <>9; // 0x0
	public static Func<int> <>9__17_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WatchHudSelfTest___c_o *this;
		Wardraft_Dev_WatchHudSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_WatchHudSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_WatchHudSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_WatchHudSelfTest_<>c_TypeInfo.static_fields;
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

	internal int <Test>b__17_0()
	{
		return 7;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WatchHudSelfTest.<F>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1539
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WatchHudSelfTest_<F>d__16_System_Collections_IEnumerator_Reset__);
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
private sealed class WatchHudSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1540
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WatchHudSelfTest <>4__this; // 0x20
	private HealthWatch <watch>5__2; // 0x28
	private CombatNetwork <core>5__3; // 0x30
	private ItemNetwork <net>5__4; // 0x38
	private HandGrabber <left>5__5; // 0x40
	private HandGrabber <right>5__6; // 0x48
	private GrenadeBelt <belt>5__7; // 0x50
	private CombatSettings <s>5__8; // 0x58
	private NetworkedGrabbable <mag>5__9; // 0x60
	private NetworkedGrabbable <glock>5__10; // 0x68
	private int <cap>5__11; // 0x70
	private Grenade <g>5__12; // 0x78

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
		undefined8 uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		UnityEngine_Object_o *x;
		Wardraft_Combat_HealthWatch_o *pWVar6;
		Wardraft_Weapons_GrenadeBelt_o *pWVar7;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		TMPro_TMP_FontAsset_o *pTVar8;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar9;
		Wardraft_Network_Items_NetworkedMagazine_o *__this_01;
		Wardraft_Weapons_Magazine_o *pWVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		System_Collections_IEnumerator_o *pSVar13;
		System_String_o *pSVar14;
		System_Type_o *pSVar15;
		System_Reflection_MethodInfo_o *pSVar16;
		undefined8 *puVar17;
		longlong lVar18;
		longlong lVar19;
		Il2CppObject *pIVar20;
		Wardraft_Dev_WatchHudSelfTest_c *pWVar21;
		UnityEngine_Transform_o *__this_02;
		System_String_o *pSVar22;
		System_Func_int__o **ppSVar23;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		Wardraft_Interaction_HandGrabber_o *__;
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
		MethodInfo *extraout_x1_41;
		MethodInfo *extraout_x1_42;
		MethodInfo *extraout_x1_43;
		MethodInfo *in_x3;
		MethodInfo *pMVar24;
		Wardraft_Combat_CombatSettings_o *pWVar25;
		UnityEngine_Vector3_StaticFields *pUVar26;
		System_Collections_Generic_List_object__o *__this_03;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar27;
		Wardraft_Interaction_HandGrabber_o *pWVar28;
		Wardraft_Network_Items_NetworkedGun_o *pWVar29;
		Wardraft_Weapons_Gun_o *pWVar30;
		System_Text_StringBuilder_o *pSVar31;
		Wardraft_Dev_WatchHudSelfTest_o *__this_04;
		Wardraft_Network_Items_ItemNetwork_o *pWVar32;
		Wardraft_Weapons_Grenade_o **ppWVar33;
		System_Func_int__o *__this_05;
		Wardraft_Combat_CombatNetwork_o **ppWVar34;
		Wardraft_Combat_CombatSettings_o **ppWVar35;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar36;
		int *piVar37;
		Wardraft_Dev_WatchHudSelfTest___c_o *object;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar38;
		Wardraft_Weapons_GrenadeBelt_o **ppWVar39;
		float fVar40;
		undefined8 uVar41;
		float fVar42;
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Color_o UVar58;
		UnityEngine_Quaternion_o UVar59;
		UnityEngine_Vector3_o toDirection;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_1d8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1c0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_190;
		int iStack_17c;
		bool bStack_178;
		undefined7 uStack_177;
		Wardraft_Interaction_HandGrabber_o *pWStack_170;
		int iStack_168;
		undefined4 uStack_164;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_160;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_130;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		int iStack_f4;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		undefined4 uStack_bc;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_b8;

		uStack_bc = 0;
		WStack_f0.exactPose = false;
		WStack_f0._25_7_ = 0;
		WStack_f0.chambered = false;
		WStack_f0._17_3_ = 0;
		WStack_f0.rounds = 0;
		WStack_f0.reserve = 0;
		WStack_f0._44_4_ = 0;
		WStack_f0.grabWith = 0x0;
		WStack_f0.insertMag = 0x0;
		WStack_f0.holdStill = false;
		WStack_f0._1_3_ = 0;
		WStack_f0.tag = 0;
		iStack_f4 = 0;
		if (0x13 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_WatchHudSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) break;
			__this_04.failures = 0;
			pSVar31 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar31,"=== Watch HUD self-test ===\n");
			__this_04.report = pSVar31;
			func_0x026009b8(&__this_04.report,pSVar31);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) break;
				UnityEngine_Behaviour.set_enabled(x,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<HealthWatch>__);
			this._watch_5__2 = pWVar6;
			func_0x026009b8();
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar34 = &this._core_5__3;
			*ppWVar34 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar34);
			ppWVar38 = &this._net_5__4;
			*ppWVar38 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar38);
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__5,&this._right_5__6);
			if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Weapons_GrenadeBelt.get_Main();
			ppWVar39 = &this._belt_5__7;
			*ppWVar39 = pWVar7;
			func_0x026009b8(ppWVar39,pWVar7);
			bVar2 = UnityEngine_Object.op_Equality(this._watch_5__2,null);
			if (((!bVar2) && (*ppWVar34 != null)) && (*ppWVar38 != null)) {
				pWVar28 = this._right_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (!bVar2) {
					pWVar7 = *ppWVar39;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
					if (!bVar2) goto code_r0x02b62630;
				}
			}
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,false,"needs the HealthWatch + spawned local player",in_x3);
			goto code_r0x02b63974;
		case 1:
			this.__1__state = -1;
		code_r0x02b62630:
			__this_00 = this._core_5__3;
			if (__this_00 == null) break;
			if (__this_00._LocalDead_k__BackingField != false) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			Wardraft_Combat_CombatNetwork.LocalRespawn(__this_00,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pWVar28 = this._right_5__6;
			if (pWVar28 == null) break;
			pMVar24 = extraout_x1_36;
			if (pWVar28._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar28);
				pMVar24 = extraout_x1_37;
			}
			pWVar28 = this._left_5__5;
			if (pWVar28 == null) break;
			if (pWVar28._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar28);
				pMVar24 = extraout_x1_38;
			}
			if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_39;
			}
			pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(3,pMVar24);
			this.__2__current = pSVar13;
			func_0x026009b8(&this.__2__current,pSVar13);
			iVar4 = 2;
			goto code_r0x02b64558;
		case 2:
			this.__1__state = -1;
			pWVar25 = Wardraft_Combat_CombatSettings.Get();
			ppWVar35 = &this._s_5__8;
			*ppWVar35 = pWVar25;
			func_0x026009b8(ppWVar35,pWVar25);
			if (this._watch_5__2 == null) break;
			iVar4 = Wardraft_Combat_HealthWatch.get_CanvasCount(this._watch_5__2);
			if (this._watch_5__2 == null) break;
			iVar5 = Wardraft_Combat_HealthWatch.get_CanvasCount(this._watch_5__2);
			SStack_130._0_4_ = iVar5;
			pIVar20 =  func_0x02600b74(int_TypeInfo,&SStack_130);
			pSVar14 = System_String.Format("one canvas ({0})",pIVar20);
			if (__this_04 == null) break;
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,iVar4 == 1,pSVar14,in_x3);
			if (this._watch_5__2 == null) break;
			pTVar8 = Wardraft_Combat_HealthWatch.get_Font(this._watch_5__2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pTVar8,null);
			if (bVar2) {
				if (((this._watch_5__2 == null) || (pTVar8 = Wardraft_Combat_HealthWatch.get_Font(this._watch_5__2), pTVar8 == null)) || (pSVar14 = UnityEngine_Object.get_name(pTVar8), pSVar14 == null)) break;
				bVar2 = System_String.Contains(pSVar14,"BarlowCondensed-SemiBold");
			}
			else {
				bVar2 = false;
			}
			if (this._watch_5__2 == null) break;
			pTVar8 = Wardraft_Combat_HealthWatch.get_Font(this._watch_5__2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pTVar8,null);
			pSVar14 = "bold watch font: ";
			pSVar22 = "none";
			if (bVar3) {
				if ((this._watch_5__2 == null) || (pTVar8 = Wardraft_Combat_HealthWatch.get_Font(this._watch_5__2), pTVar8 == null)) break;
				pSVar22 = UnityEngine_Object.get_name(pTVar8);
			}
			pSVar14 = System_String.Concat(pSVar14,pSVar22);
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,in_x3);
			if (this._watch_5__2 == null) break;
			pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__2);
			bVar2 = System_String.op_Equality(pSVar14,"100");
			if (bVar2) {
				if (this._watch_5__2 == null) break;
				fVar48 = Wardraft_Combat_HealthWatch.get_BarFill(this._watch_5__2);
				fVar49 = ABS(fVar48);
				if (fVar49 <= 1.0) {
					fVar49 = 1.0;
				}
				fVar42 = UnityEngine_Mathf.Epsilon * 8.0;
				fVar46 = fVar49 * 1e-06;
				if (fVar49 * 1e-06 <= fVar42) {
					fVar46 = fVar42;
				}
				if (fVar46 <= ABS(1.0 - fVar48)) goto code_r0x02b63e38;
				if (this._watch_5__2 == null) break;
				UVar58 = Wardraft_Combat_HealthWatch.get_BarColor(this._watch_5__2);
				pWVar25 = *ppWVar35;
				if (pWVar25 == null) break;
				fVar48 = UVar58.r - (pWVar25.watchGood).r;
				fVar49 = UVar58.g - (pWVar25.watchGood).g;
				fVar46 = UVar58.b - (pWVar25.watchGood).b;
				fVar42 = UVar58.a - (pWVar25.watchGood).a;
				bVar2 = fVar42 * fVar42 + fVar46 * fVar46 + fVar48 * fVar48 + fVar49 * fVar49 < 9.9999994e-11;
			}
			else {
		code_r0x02b63e38:
				bVar2 = false;
			}
			if (this._watch_5__2 == null) break;
			pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__2);
			if (this._watch_5__2 == null) break;
			fVar48 = Wardraft_Combat_HealthWatch.get_BarFill(this._watch_5__2);
			SStack_130._0_4_ = fVar48;
			pIVar20 =  func_0x02600b74(float_TypeInfo,&SStack_130);
			pMVar24 = 0x0;
			pSVar14 = System_String.Format("full health: \"{0}\", bar {1:F2}, green",pSVar14,pIVar20);
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
			if (this._core_5__3 == null) break;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(this._core_5__3,0x2d);
			pMVar24 = extraout_x1_32;
			if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_33;
			}
			pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
			this.__2__current = pSVar13;
			func_0x026009b8(&this.__2__current,pSVar13);
			iVar4 = 3;
			goto code_r0x02b64558;
		case 3:
			this.__1__state = -1;
			if (this._watch_5__2 == null) break;
			UVar58 = Wardraft_Combat_HealthWatch.get_BarColor(this._watch_5__2);
			if (this._watch_5__2 == null) break;
			pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__2);
			bVar2 = System_String.op_Equality(pSVar14,"55");
			if (bVar2) {
				if (this._watch_5__2 == null) break;
				fVar48 = Wardraft_Combat_HealthWatch.get_BarFill(this._watch_5__2);
				if (0.01 <= ABS(fVar48 + -0.55)) goto code_r0x02b639c0;
				if (UVar58.g <= UVar58.b) {
					bVar2 = false;
				}
				else {
					if (this._s_5__8 == null) break;
					bVar2 = (this._s_5__8.watchGood).r < UVar58.r;
				}
			}
			else {
		code_r0x02b639c0:
				bVar2 = false;
			}
			if (this._watch_5__2 != null) {
				fVar48 = Wardraft_Combat_HealthWatch.get_BarFill(this._watch_5__2);
				SStack_130._0_4_ = fVar48;
				pIVar20 =  func_0x02600b74(float_TypeInfo,&SStack_130);
				pSVar14 = System_String.Format("55 HP: bar {0:F2}, shifting to yellow",pIVar20);
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,in_x3);
					if (this._core_5__3 != null) {
						Wardraft_Combat_CombatNetwork.DebugDamageLocal(this._core_5__3,0x1e);
						pMVar24 = extraout_x1_42;
						if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_43;
						}
						pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
						this.__2__current = pSVar13;
						func_0x026009b8(&this.__2__current,pSVar13);
						iVar4 = 4;
		code_r0x02b64558:
						this.__1__state = iVar4;
						return true;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"25");
				if (bVar2) {
					if (this._watch_5__2 == null) break;
					UVar58 = Wardraft_Combat_HealthWatch.get_BarColor(this._watch_5__2);
					pWVar25 = this._s_5__8;
					if (pWVar25 == null) break;
					fVar48 = UVar58.r - (pWVar25.watchBad).r;
					fVar49 = UVar58.g - (pWVar25.watchBad).g;
					fVar46 = UVar58.b - (pWVar25.watchBad).b;
					fVar42 = UVar58.a - (pWVar25.watchBad).a;
					bVar2 = fVar42 * fVar42 + fVar46 * fVar46 + fVar48 * fVar48 + fVar49 * fVar49 < 9.9999994e-11;
				}
				else {
					bVar2 = false;
				}
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"25 HP: red",in_x3);
					if (this._core_5__3 != null) {
						Wardraft_Combat_CombatNetwork.LocalRespawn(this._core_5__3,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
						pMVar24 = extraout_x1_28;
						if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_29;
						}
						pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
						this.__2__current = pSVar13;
						func_0x026009b8(&this.__2__current,pSVar13);
						iVar4 = 5;
						goto code_r0x02b64558;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"100");
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"respawn: back to 100",in_x3);
					if (this._watch_5__2 != null) {
						pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
						bVar2 = System_String.op_Equality(pSVar14,"--");
						if (this._watch_5__2 != null) {
							pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
							pMVar24 = 0x0;
							pSVar14 = System_String.Concat("no gun in hand: \"",pSVar14,"\"");
							Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
							if (this._right_5__6 != null) {
								pWVar32 = this._net_5__4;
								pUVar11 = UnityEngine_Component.get_transform(this._right_5__6);
								if (pUVar11 != null) {
									UVar56 = UnityEngine_Transform.get_position(pUVar11);
									if ((this._right_5__6 != null) && (pUVar11 = UnityEngine_Component.get_transform(this._right_5__6), pUVar11 != null)) {
										UVar59 = UnityEngine_Transform.get_rotation(pUVar11);
										WStack_f0.reserve = 0;
										WStack_f0._44_4_ = 0;
										WStack_f0.grabWith = 0x0;
										WStack_f0.insertMag = 0x0;
										WStack_f0.holdStill = false;
										WStack_f0._1_3_ = 0;
										WStack_f0.tag = 0;
										WStack_f0.exactPose = true;
										WStack_f0._25_7_ = 0;
										WStack_f0.chambered = false;
										WStack_f0._17_3_ = 0;
										WStack_f0.rounds = -1;
										SStack_130.value.trigger = 0.0;
										SStack_130.value.primary = false;
										SStack_130.value.secondary = false;
										SStack_130.value._10_2_ = 0;
										SStack_130.hasValue = false;
										SStack_130._1_3_ = 0;
										SStack_130.value.grip = 0.0;
										uStack_118 = 1;
										SStack_130.value.stick.x = 0.0;
										SStack_130.value.stick.y = -NAN;
										uStack_108 = 0;
										uStack_110 = 0;
										if (pWVar32 != null) {
											WStack_160.insertMag = 0x0;
											WStack_160.holdStill = false;
											WStack_160._1_3_ = 0;
											WStack_160.tag = 0;
											WStack_160.exactPose = true;
											WStack_160._25_7_ = 0;
											WStack_160.chambered = false;
											WStack_160._17_3_ = 0;
											WStack_160.rounds = -1;
											WStack_160.reserve = 0;
											WStack_160._44_4_ = 0;
											WStack_160.grabWith = 0x0;
											pWVar9 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar32,"GlockMag",UVar56,UVar59,&WStack_160);
											ppWVar36 = &this._mag_5__9;
											*ppWVar36 = pWVar9;
											func_0x026009b8(ppWVar36,pWVar9);
											if (this._right_5__6 != null) {
												pWVar32 = this._net_5__4;
												pUVar11 = UnityEngine_Component.get_transform(this._right_5__6);
												if (pUVar11 != null) {
													UVar56 = UnityEngine_Transform.get_position(pUVar11);
													if ((this._right_5__6 != null) && (pUVar11 = UnityEngine_Component.get_transform(this._right_5__6), pUVar11 != null)) {
														UVar59 = UnityEngine_Transform.get_rotation(pUVar11);
														WStack_f0.holdStill = false;
														WStack_f0._1_3_ = 0;
														WStack_f0.tag = 0;
														WStack_f0.chambered = false;
														WStack_f0._17_3_ = 0;
														WStack_f0.rounds = 0;
														WStack_f0.reserve = 0;
														WStack_f0._44_4_ = 0;
														WStack_f0.grabWith = 0x0;
														WStack_f0.exactPose = true;
														WStack_f0._25_7_ = 0;
														WStack_f0.insertMag = *ppWVar36;
														func_0x026009b8((ulong)&WStack_f0 | 8);
														uVar41 = WStack_f0._16_8_;
														WStack_f0.chambered = true;
														WStack_190._8_4_ = SUB84(WStack_f0.insertMag,0);
														WStack_190.stick.x = (float)((ulong)WStack_f0.insertMag >> 0x20);
														WStack_190.grip = WStack_f0._0_4_;
														WStack_190.trigger = WStack_f0.tag;
														bStack_178 = WStack_f0.exactPose;
														uStack_177 = WStack_f0._25_7_;
														WStack_190.stick.y = WStack_f0._16_4_;
														iStack_17c = SUB84(uVar41,4);
														iStack_168 = WStack_f0.reserve;
														uStack_164 = WStack_f0._44_4_;
														pWStack_170 = WStack_f0.grabWith;
														if (pWVar32 != null) {
															WStack_1c0.insertMag = WStack_f0.insertMag;
															WStack_1c0.holdStill = WStack_f0.holdStill;
															WStack_1c0._1_3_ = WStack_f0._1_3_;
															WStack_1c0.tag = WStack_f0.tag;
															WStack_1c0.rounds = iStack_17c;
															WStack_1c0._16_4_ = WStack_190.stick.y;
															WStack_1c0.exactPose = WStack_f0.exactPose;
															WStack_1c0._25_7_ = WStack_f0._25_7_;
															WStack_1c0.reserve = WStack_f0.reserve;
															WStack_1c0._44_4_ = WStack_f0._44_4_;
															WStack_1c0.grabWith = WStack_f0.grabWith;
															pWVar9 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar32,"Glock",UVar56,UVar59, &WStack_1c0);
															ppWVar36 = &this._glock_5__10;
															*ppWVar36 = pWVar9;
															func_0x026009b8(ppWVar36,pWVar9);
															if ((*ppWVar36 != null) && (this._right_5__6 != null)) {
																Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__6,  (*ppWVar36)._Grabbable_k__BackingField);
																pWVar28 = this._right_5__6;
																SStack_1d8.hasValue = false;
																SStack_1d8._1_3_ = 0;
																SStack_1d8.value.grip = 0.0;
																SStack_1d8.value.trigger = 0.0;
																SStack_1d8.value.primary = false;
																SStack_1d8.value.secondary = false;
																SStack_1d8.value._10_2_ = 0;
																SStack_1d8.value.stick.x = 0.0;
																SStack_1d8.value.stick.y = 0.0;
																WStack_b8.grip = 1.0;
																WStack_b8.stick.x = 0.0;
																WStack_b8.stick.y = 0.0;
																WStack_b8.trigger = 0.0;
																WStack_b8.primary = false;
																WStack_b8.secondary = false;
																WStack_b8._10_2_ = 0;
																System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1d8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																if (pWVar28 != null) {
																	(pWVar28._Simulated_k__BackingField).value.stick = SStack_1d8.value.stick;
																	(pWVar28._Simulated_k__BackingField).value.trigger = SStack_1d8.value.trigger;
																	(pWVar28._Simulated_k__BackingField).value.primary = SStack_1d8.value.primary;
																	(pWVar28._Simulated_k__BackingField).value.secondary = SStack_1d8.value.secondary;
																	*(undefined2 *) &(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_1d8.value._10_2_;
																	(pWVar28._Simulated_k__BackingField).hasValue = SStack_1d8.hasValue;
																	*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_1d8._1_3_;
																	(pWVar28._Simulated_k__BackingField).value.grip = SStack_1d8.value.grip;
																	pMVar24 = extraout_x1_02;
																	if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																		pMVar24 = extraout_x1_03;
																	}
																	pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
																	this.__2__current = pSVar13;
																	func_0x026009b8(&this.__2__current,pSVar13);
																	iVar4 = 6;
																	goto code_r0x02b64558;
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
		case 6:
			this.__1__state = -1;
			if (((this._mag_5__9 != null) && (__this_01 = this._mag_5__9._Mag_k__BackingField, __this_01 != null)) && (pWVar10 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(__this_01), pWVar10 != null)) {
				piVar37 = &this._cap_5__11;
				*piVar37 = pWVar10.capacity;
				if (this._watch_5__2 != null) {
					pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
					pSVar22 = System_Int32.ToString((int)piVar37);
					pSVar22 = System_String.Concat(pSVar22,"+1");
					bVar2 = System_String.op_Equality(pSVar14,pSVar22);
					if (this._watch_5__2 != null) {
						pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
						SStack_130._0_4_ = *piVar37;
						pIVar20 =  func_0x02600b74(int_TypeInfo,&SStack_130);
						pMVar24 = 0x0;
						pSVar14 = System_String.Format("Glock, full mag + chambered: \"{0}\" (want {1}+1)",pSVar14,pIVar20);
						if (__this_04 != null) {
							Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
							pUVar11 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pSVar14);
							if ((this._right_5__6 != null) && (pUVar12 = UnityEngine_Component.get_transform(this._right_5__6), pUVar11 != null))
							{
								UVar56 = UnityEngine_Transform.get_position(pUVar11);
								UVar57 = UnityEngine_Transform.get_forward(pUVar11);
								fVar48 = UVar57.z;
								pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar54 = (pUVar26.upVector).x;
								uVar55 = (pUVar26.upVector).y;
								fVar49 = (pUVar26.upVector).z;
								fVar46 = fVar49 * fVar49 + (float)uVar54 * (float)uVar54 + (float)uVar55 * (float)uVar55;
								uVar41 = UVar57._0_8_;
								if (UnityEngine_Mathf.Epsilon <= fVar46) {
									fVar42 = fVar48 * fVar49 + UVar57.x * (float)uVar54 + UVar57.y * (float)uVar55;
									uVar41 = CONCAT44(UVar57.y - ((float)uVar55 * fVar42) / fVar46, UVar57.x - ((float)uVar54 * fVar42) / fVar46);
									fVar48 = fVar48 - (fVar49 * fVar42) / fVar46;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar46 = (float)uVar41;
								fVar42 = (float)((ulong)uVar41 >> 0x20);
								fVar49 = SQRT(fVar48 * fVar48 + fVar46 * fVar46 + fVar42 * fVar42);
								if (fVar49 <= 1e-05) {
									pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar41._0_4_ = (pUVar26.zeroVector).x;
									uVar41._4_4_ = (pUVar26.zeroVector).y;
									fVar48 = (pUVar26.zeroVector).z;
								}
								else {
									uVar41 = CONCAT44(fVar42 / fVar49,fVar46 / fVar49);
									fVar48 = fVar48 / fVar49;
								}
								if (pUVar12 != null) {
									pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar44 = (pUVar26.upVector).x;
									uVar45 = (pUVar26.upVector).y;
									UVar57.x = UVar56.x + (float)uVar41 * 0.4 + (float)uVar44 * -0.4;
									UVar57.z = UVar56.z + fVar48 * 0.4 + (pUVar26.upVector).z * -0.4;
									UVar57.y = UVar56.y + (float)((ulong)uVar41 >> 0x20) * 0.4 + (float)uVar45 * -0.4;
									UnityEngine_Transform.set_position(pUVar12,UVar57);
									if (this._right_5__6 != null) {
										pUVar12 = UnityEngine_Component.get_transform(this._right_5__6);
										if (((this._glock_5__10 != null) && (pWVar29 = this._glock_5__10._Gun_k__BackingField, pWVar29 != null)) && ((pWVar30 = pWVar29.gun, pWVar30 != 0x0 && (__this_02 = pWVar30.muzzle, __this_02 != null))))
										{
											UVar56 = UnityEngine_Transform.get_forward(__this_02);
											pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar48 = (pUVar26.downVector).x;
											fVar49 = (pUVar26.downVector).y;
											fVar46 = (pUVar26.downVector).z;
											UVar57 = UnityEngine_Transform.get_forward(pUVar11);
											fVar52 = UVar57.z;
											fVar51 = UVar57.y;
											fVar42 = UVar57.x;
											pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar47 = (pUVar26.upVector).x;
											fVar53 = (pUVar26.upVector).y;
											fVar50 = (pUVar26.upVector).z;
											fVar40 = fVar50 * fVar50 + fVar47 * fVar47 + fVar53 * fVar53;
											if (UnityEngine_Mathf.Epsilon <= fVar40) {
												fVar43 = fVar52 * fVar50 + fVar42 * fVar47 + fVar51 * fVar53;
												fVar42 = fVar42 - (fVar47 * fVar43) / fVar40;
												fVar51 = fVar51 - (fVar53 * fVar43) / fVar40;
												fVar52 = fVar52 - (fVar50 * fVar43) / fVar40;
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar47 = SQRT(fVar52 * fVar52 + fVar42 * fVar42 + fVar51 * fVar51);
											if (fVar47 <= 1e-05) {
												pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar42 = (pUVar26.zeroVector).x;
												fVar51 = (pUVar26.zeroVector).y;
												fVar52 = (pUVar26.zeroVector).z;
											}
											else {
												fVar42 = fVar42 / fVar47;
												fVar51 = fVar51 / fVar47;
												fVar52 = fVar52 / fVar47;
											}
											toDirection.x = fVar48 + fVar42;
											toDirection.y = fVar49 + fVar51;
											toDirection.z = fVar46 + fVar52;
											UVar59 = UnityEngine_Quaternion.FromToRotation(UVar56,toDirection);
											fVar42 = UVar59.w;
											fVar46 = UVar59.z;
											fVar49 = UVar59.y;
											fVar48 = UVar59.x;
											if ((this._right_5__6 != null) && (pUVar11 = UnityEngine_Component.get_transform(this._right_5__6), pUVar11 != null)) {
												UVar59 = UnityEngine_Transform.get_rotation(pUVar11);
												fVar50 = UVar59.w;
												fVar47 = UVar59.z;
												fVar52 = UVar59.y;
												fVar51 = UVar59.x;
												if (pUVar12 != null) {
													UVar59.w = ((fVar42 * fVar50 - fVar48 * fVar51) - fVar49 * fVar52) - fVar46 * fVar47;
													UVar59.z = (fVar48 * fVar52 + fVar42 * fVar47 + fVar46 * fVar50) - fVar49 * fVar51;
													UVar59.y = (fVar46 * fVar51 + fVar42 * fVar52 + fVar49 * fVar50) - fVar48 * fVar47;
													UVar59.x = (fVar49 * fVar47 + fVar42 * fVar51 + fVar48 * fVar50) - fVar46 * fVar52;
													UnityEngine_Transform.set_rotation(pUVar12,UVar59);
													pMVar24 = extraout_x1_34;
													if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar24 = extraout_x1_35;
													}
													pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
													this.__2__current = pSVar13;
													func_0x026009b8(&this.__2__current,pSVar13);
													iVar4 = 7;
													goto code_r0x02b64558;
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
		case 7:
			pWVar28 = this._right_5__6;
			this.__1__state = -1;
			uVar41 = NEON_fmov(0x3f800000,4);
			SStack_130.hasValue = false;
			SStack_130._1_3_ = 0;
			SStack_130.value.grip = 0.0;
			SStack_130.value.trigger = 0.0;
			SStack_130.value.primary = false;
			SStack_130.value.secondary = false;
			SStack_130.value._10_2_ = 0;
			SStack_130.value.stick.x = 0.0;
			SStack_130.value.stick.y = 0.0;
			WStack_190.grip = (float)uVar41;
			WStack_190.trigger = (float)((ulong)uVar41 >> 0x20);
			WStack_190.primary = false;
			WStack_190.secondary = false;
			WStack_190._10_2_ = 0;
			WStack_190.stick.x = 0.0;
			WStack_190.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar28 != null) {
				(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
				(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
				(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
				(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
				*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
				(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
				*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
				(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
				pMVar24 = extraout_x1_04;
				if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar24 = extraout_x1_05;
				}
				pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
				this.__2__current = pSVar13;
				func_0x026009b8(&this.__2__current,pSVar13);
				iVar4 = 8;
				goto code_r0x02b64558;
			}
			break;
		case 8:
			pWVar28 = this._right_5__6;
			this.__1__state = -1;
			SStack_130.hasValue = false;
			SStack_130._1_3_ = 0;
			SStack_130.value.grip = 0.0;
			SStack_130.value.trigger = 0.0;
			SStack_130.value.primary = false;
			SStack_130.value.secondary = false;
			SStack_130.value._10_2_ = 0;
			SStack_130.value.stick.x = 0.0;
			SStack_130.value.stick.y = 0.0;
			WStack_190.grip = 1.0;
			WStack_190.stick.x = 0.0;
			WStack_190.stick.y = 0.0;
			WStack_190.trigger = 0.0;
			WStack_190.primary = false;
			WStack_190.secondary = false;
			WStack_190._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar28 != null) {
				(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
				(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
				(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
				(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
				*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
				(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
				*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
				(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
				pMVar24 = extraout_x1_06;
				if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar24 = extraout_x1_07;
				}
				pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(3,pMVar24);
				this.__2__current = pSVar13;
				func_0x026009b8(&this.__2__current,pSVar13);
				iVar4 = 9;
				goto code_r0x02b64558;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
				iStack_f4 = this._cap_5__11 + -1;
				pSVar22 = System_Int32.ToString((int)&iStack_f4);
				pSVar22 = System_String.Concat(pSVar22,"+1");
				bVar2 = System_String.op_Equality(pSVar14,pSVar22);
				if (this._watch_5__2 != null) {
					pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
					pMVar24 = 0x0;
					pSVar14 = System_String.Concat("after a shot: \"",pSVar14,"\"");
					if (__this_04 != null) {
						Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
						pWVar28 = this._right_5__6;
						SStack_130.hasValue = false;
						SStack_130._1_3_ = 0;
						SStack_130.value.grip = 0.0;
						SStack_130.value.trigger = 0.0;
						SStack_130.value.primary = false;
						SStack_130.value.secondary = false;
						SStack_130.value._10_2_ = 0;
						SStack_130.value.stick.x = 0.0;
						SStack_130.value.stick.y = 0.0;
						WStack_190.grip = 0.0;
						WStack_190.trigger = 0.0;
						WStack_190.primary = false;
						WStack_190.secondary = false;
						WStack_190._10_2_ = 0;
						WStack_190.stick.x = 0.0;
						WStack_190.stick.y = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar28 != null) {
							(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
							(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
							(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
							(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
							*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
							(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
							*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
							(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
							pMVar24 = extraout_x1_08;
							if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar24 = extraout_x1_09;
							}
							pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
							this.__2__current = pSVar13;
							func_0x026009b8(&this.__2__current,pSVar13);
							iVar4 = 10;
							goto code_r0x02b64558;
						}
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if ((this._glock_5__10 != null) && (this._left_5__5 != null)) {
				Wardraft_Interaction_HandGrabber.ForceGrab(this._left_5__5,  this._glock_5__10._Grabbable_k__BackingField);
				pWVar28 = this._left_5__5;
				SStack_130.hasValue = false;
				SStack_130._1_3_ = 0;
				SStack_130.value.grip = 0.0;
				SStack_130.value.trigger = 0.0;
				SStack_130.value.primary = false;
				SStack_130.value.secondary = false;
				SStack_130.value._10_2_ = 0;
				SStack_130.value.stick.x = 0.0;
				SStack_130.value.stick.y = 0.0;
				WStack_190.stick.x = 0.0;
				WStack_190.stick.y = 0.0;
				WStack_190.grip = 1.0;
				WStack_190.trigger = 0.0;
				WStack_190.primary = false;
				WStack_190.secondary = false;
				WStack_190._10_2_ = 0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar28 != null) {
					(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
					(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
					(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
					(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
					*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
					(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
					*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
					(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
					pMVar24 = extraout_x1_10;
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar24 = extraout_x1_11;
					}
					pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
					this.__2__current = pSVar13;
					func_0x026009b8(&this.__2__current,pSVar13);
					iVar4 = 0xb;
					goto code_r0x02b64558;
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
				iStack_f4 = this._cap_5__11 + -1;
				pSVar22 = System_Int32.ToString((int)&iStack_f4);
				pSVar22 = System_String.Concat(pSVar22,"+1");
				bVar2 = System_String.op_Equality(pSVar14,pSVar22);
				if (this._watch_5__2 != null) {
					pSVar14 = Wardraft_Combat_HealthWatch.get_AmmoShown(this._watch_5__2);
					pMVar24 = 0x0;
					pSVar14 = System_String.Concat("gun in the LEFT hand: shown too (\"",pSVar14,"\")");
					if (__this_04 != null) {
						Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
						pWVar28 = this._left_5__5;
						SStack_130.hasValue = false;
						SStack_130._1_3_ = 0;
						SStack_130.value.grip = 0.0;
						SStack_130.value.trigger = 0.0;
						SStack_130.value.primary = false;
						SStack_130.value.secondary = false;
						SStack_130.value._10_2_ = 0;
						SStack_130.value.stick.x = 0.0;
						SStack_130.value.stick.y = 0.0;
						WStack_190.grip = 0.0;
						WStack_190.trigger = 0.0;
						WStack_190.primary = false;
						WStack_190.secondary = false;
						WStack_190._10_2_ = 0;
						WStack_190.stick.x = 0.0;
						WStack_190.stick.y = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar28 != null) {
							(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
							(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
							(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
							(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
							*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
							(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
							*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
							(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
							if (this._left_5__5 != null) {
								Wardraft_Interaction_HandGrabber.DropHeld(this._left_5__5);
								if (this._net_5__4 != null) {
									Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._glock_5__10);
									pMVar24 = extraout_x1_12;
									if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar24 = extraout_x1_13;
									}
									pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
									this.__2__current = pSVar13;
									func_0x026009b8(&this.__2__current,pSVar13);
									iVar4 = 0xc;
									goto code_r0x02b64558;
								}
							}
						}
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			SStack_130.hasValue = false;
			SStack_130._1_3_ = 0;
			SStack_130.value.grip = 0.0;
			System_Nullable<Int32Enum>.ctor(&SStack_130,0, Method_System_Nullable<PouchMode>__ctor__);
			pMVar24 = extraout_x1_14;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_15;
			}
			uVar41 = SStack_130._0_8_;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_17;
			}
			uVar1 = SStack_130._0_8_;
			pWVar27 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			SStack_130.hasValue = SUB81(uVar41,0);
			SStack_130._1_3_ = SUB83(uVar41,1);
			SStack_130.value.grip = SUB84(uVar41,4);
			(pWVar27._ModeOverride_k__BackingField).hasValue = SStack_130.hasValue;
			*(undefined3 *)&(pWVar27._ModeOverride_k__BackingField).field_0x1 = SStack_130._1_3_;
			(pWVar27._ModeOverride_k__BackingField).value = (int)SStack_130.value.grip;
			SStack_130._0_8_ = uVar1;
			if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_18;
			}
			pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
			this.__2__current = pSVar13;
			func_0x026009b8(&this.__2__current,pSVar13);
			iVar4 = 0xd;
			goto code_r0x02b64558;
		case 0xd:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				bVar2 = Wardraft_Combat_HealthWatch.get_InfinityShown(this._watch_5__2);
				if (bVar2) {
					if (this._watch_5__2 == null) break;
					pSVar14 = Wardraft_Combat_HealthWatch.get_SpareShown(this._watch_5__2);
					bVar2 = System_String.op_Equality(pSVar14,"");
				}
				else {
					bVar2 = false;
				}
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"unlimited pouch (this deathmatch): ∞ spare mags",in_x3);
					SStack_130.hasValue = false;
					SStack_130._1_3_ = 0;
					SStack_130.value.grip = 0.0;
					System_Nullable<Int32Enum>.ctor(&SStack_130,1, Method_System_Nullable<PouchMode>__ctor__);
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar41 = SStack_130._0_8_;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar1 = SStack_130._0_8_;
					pWVar27 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
					SStack_130.hasValue = SUB81(uVar41,0);
					SStack_130._1_3_ = SUB83(uVar41,1);
					SStack_130.value.grip = SUB84(uVar41,4);
					(pWVar27._ModeOverride_k__BackingField).hasValue = SStack_130.hasValue;
					*(undefined3 *)&(pWVar27._ModeOverride_k__BackingField).field_0x1 = SStack_130._1_3_;
					(pWVar27._ModeOverride_k__BackingField).value = (int)SStack_130.value.grip;
					SStack_130._0_8_ = uVar1;
					Wardraft_Holster_AmmoPouch.RefillLocal();
					pMVar24 = extraout_x1_30;
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar24 = extraout_x1_31;
					}
					pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
					this.__2__current = pSVar13;
					func_0x026009b8(&this.__2__current,pSVar13);
					iVar4 = 0xe;
					goto code_r0x02b64558;
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
				method = extraout_x1_19;
			}
			__this_03 =  Wardraft_Holster_AmmoPouch.Local;
			if (__this_03 != null) {
				if (__this_03._size < 1) {
					uStack_bc = 0xffffffff;
				}
				else {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
						__this_03 =  Wardraft_Holster_AmmoPouch.Local;
						if (__this_03 == null) break;
					}
					pIVar20 = System_Collections_Generic_List<object>.get_Item(__this_03,0,  Method_System_Collections_Generic_List<AmmoPouch>_get_Item__);
					if (pIVar20 == null) break;
					uStack_bc = *(undefined4 *)((long)&pIVar20[2].monitor + 4);
				}
				if (this._watch_5__2 != null) {
					bVar2 = Wardraft_Combat_HealthWatch.get_InfinityShown(this._watch_5__2);
					if (bVar2) {
						bVar2 = false;
					}
					else {
						if (this._watch_5__2 == null) break;
						pSVar14 = Wardraft_Combat_HealthWatch.get_SpareShown(this._watch_5__2);
						pSVar22 = System_Int32.ToString((int)&uStack_bc);
						bVar2 = System_String.op_Equality(pSVar14,pSVar22);
					}
					if (this._watch_5__2 != null) {
						pSVar14 = Wardraft_Combat_HealthWatch.get_SpareShown(this._watch_5__2);
						pMVar24 = 0x0;
						pSVar14 = System_String.Concat("limited mode: a real number (",pSVar14,")");
						if (__this_04 != null) {
							Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
							if ((Wardraft_Dev_WatchHudSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_05 = Wardraft_Dev_WatchHudSelfTest_<>c.__9__17_0;
							if (__this_05 == null) {
								if ((Wardraft_Dev_WatchHudSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								object = Wardraft_Dev_WatchHudSelfTest_<>c.__9;
								__this_05 = func_0x02600c80(System_Func<int>_TypeInfo);
								System_Func<int>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_WatchHudSelfTest_<>c_<Test>b__17_0__, 0x0);
								ppSVar23 = &Wardraft_Dev_WatchHudSelfTest_<>c.__9__17_0;
								*ppSVar23 = __this_05;
								func_0x026009b8(ppSVar23,__this_05);
							}
							Wardraft_Holster_GameModeRules.SpareMagsOverride = __this_05;
							func_0x026009b8(Wardraft_Holster_GameModeRules_TypeInfo.static_fields,__this_05);
							pMVar24 = extraout_x1_40;
							if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar24 = extraout_x1_41;
							}
							pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
							this.__2__current = pSVar13;
							func_0x026009b8(&this.__2__current,pSVar13);
							iVar4 = 0xf;
							goto code_r0x02b64558;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_SpareShown(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"7");
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"a game mode's own count (setting)",in_x3);
					Wardraft_Holster_GameModeRules.SpareMagsOverride = 0x0;
					func_0x026009b8(Wardraft_Holster_GameModeRules_TypeInfo.static_fields,0);
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar27 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
					(pWVar27._ModeOverride_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar27._ModeOverride_k__BackingField).field_0x1 = 0;
					(pWVar27._ModeOverride_k__BackingField).value = 0;
					if (this._belt_5__7 != null) {
						Wardraft_Weapons_GrenadeBelt.Refill(this._belt_5__7);
						pMVar24 = extraout_x1_20;
						if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar24 = extraout_x1_21;
						}
						pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
						this.__2__current = pSVar13;
						func_0x026009b8(&this.__2__current,pSVar13);
						iVar4 = 0x10;
						goto code_r0x02b64558;
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_GrenadesShown(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"1");
				if (this._watch_5__2 != null) {
					pSVar14 = Wardraft_Combat_HealthWatch.get_GrenadesShown(this._watch_5__2);
					pMVar24 = 0x0;
					pSVar14 = System_String.Concat("grenade: \"",pSVar14,"\"");
					if (__this_04 != null) {
						Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,pSVar14,pMVar24);
						pWVar28 = this._right_5__6;
						SStack_130.hasValue = false;
						SStack_130._1_3_ = 0;
						SStack_130.value.grip = 0.0;
						SStack_130.value.trigger = 0.0;
						SStack_130.value.primary = false;
						SStack_130.value.secondary = false;
						SStack_130.value._10_2_ = 0;
						SStack_130.value.stick.x = 0.0;
						SStack_130.value.stick.y = 0.0;
						WStack_190.stick.x = 0.0;
						WStack_190.stick.y = 0.0;
						WStack_190.grip = 1.0;
						WStack_190.trigger = 0.0;
						WStack_190.primary = false;
						WStack_190.secondary = false;
						WStack_190._10_2_ = 0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_130,&WStack_190,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar28 != null) {
							(pWVar28._Simulated_k__BackingField).value.stick = SStack_130.value.stick;
							(pWVar28._Simulated_k__BackingField).value.trigger = SStack_130.value.trigger;
							(pWVar28._Simulated_k__BackingField).value.primary = SStack_130.value.primary;
							(pWVar28._Simulated_k__BackingField).value.secondary = SStack_130.value.secondary;
							*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = SStack_130.value._10_2_;
							(pWVar28._Simulated_k__BackingField).hasValue = SStack_130.hasValue;
							*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = SStack_130._1_3_;
							(pWVar28._Simulated_k__BackingField).value.grip = SStack_130.value.grip;
							if (this._belt_5__7 != null) {
								Wardraft_Weapons_GrenadeBelt.TakeOut(this._belt_5__7,this._right_5__6);
								pMVar24 = extraout_x1_22;
								if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar24 = extraout_x1_23;
								}
								pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
								this.__2__current = pSVar13;
								func_0x026009b8(&this.__2__current,pSVar13);
								iVar4 = 0x11;
								goto code_r0x02b64558;
							}
						}
					}
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_GrenadesShown(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"1");
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"safe grenade in hand: still 1",in_x3);
					if (this._belt_5__7 != null) {
						ppWVar33 = &this._g_5__12;
						*ppWVar33 = this._belt_5__7._Current_k__BackingField;
						func_0x026009b8(ppWVar33);
						if (*ppWVar33 != null) {
							Wardraft_Weapons_Grenade.PullPin(*ppWVar33,true);
							pMVar24 = extraout_x1_24;
							if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar24 = extraout_x1_25;
							}
							pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
							this.__2__current = pSVar13;
							func_0x026009b8(&this.__2__current,pSVar13);
							iVar4 = 0x12;
							goto code_r0x02b64558;
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (this._watch_5__2 != null) {
				pSVar14 = Wardraft_Combat_HealthWatch.get_GrenadesShown(this._watch_5__2);
				bVar2 = System_String.op_Equality(pSVar14,"0");
				if (__this_04 != null) {
					Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"pin pulled: 0",in_x3);
					if ((this._g_5__12 != null) && (this._net_5__4 != null)) {
						Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._g_5__12._Item_k__BackingField);
						pWVar28 = this._right_5__6;
						SStack_130.hasValue = false;
						SStack_130._1_3_ = 0;
						SStack_130.value.grip = 0.0;
						SStack_130.value.trigger = 0.0;
						SStack_130.value.primary = false;
						SStack_130.value.secondary = false;
						SStack_130.value._10_2_ = 0;
						SStack_130.value.stick.x = 0.0;
						SStack_130.value.stick.y = 0.0;
						if (pWVar28 != null) {
							(pWVar28._Simulated_k__BackingField).value.stick.x = 0.0;
							(pWVar28._Simulated_k__BackingField).value.stick.y = 0.0;
							(pWVar28._Simulated_k__BackingField).value.trigger = 0.0;
							(pWVar28._Simulated_k__BackingField).value.primary = false;
							(pWVar28._Simulated_k__BackingField).value.secondary = false;
							*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = 0;
							(pWVar28._Simulated_k__BackingField).hasValue = false;
							*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = 0;
							(pWVar28._Simulated_k__BackingField).value.grip = 0.0;
							if (this._belt_5__7 != null) {
								Wardraft_Weapons_GrenadeBelt.Refill(this._belt_5__7);
								pMVar24 = extraout_x1_26;
								if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar24 = extraout_x1_27;
								}
								pSVar13 = Wardraft_Dev_WatchHudSelfTest.F(2,pMVar24);
								this.__2__current = pSVar13;
								func_0x026009b8(&this.__2__current,pSVar13);
								iVar4 = 0x13;
								goto code_r0x02b64558;
							}
						}
					}
				}
			}
			break;
		case 0x13:
			this.__1__state = -1;
			if (this._watch_5__2 == null) break;
			pSVar14 = Wardraft_Combat_HealthWatch.get_GrenadesShown(this._watch_5__2);
			bVar2 = System_String.op_Equality(pSVar14,"1");
			if (__this_04 == null) break;
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,bVar2,"next life: 1",in_x3);
			handle = Wardraft_Combat_HealthWatch_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar15 == null) break;
			pSVar16 = System_Type.GetMethod(pSVar15,"LateUpdate",0x24);
			pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)System_Action_var);
			pMVar24 = 0x0;
			puVar17 = (undefined8 *)FUN_04b9b3d4(pSVar15,this._watch_5__2,pSVar16);
			if (puVar17 == (undefined8 *)0x0) break;
			if (*puVar17 != System_Action_TypeInfo) {
				ThrowInvalidCastException(puVar17);
			}
			iVar4 = 5;
			do {
				(*(code *)puVar17[3])(puVar17[8],puVar17[5]);
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar18 = System_GC.GetAllocatedBytesForCurrentThread();
			iVar4 = 200;
			do {
				(*(code *)puVar17[3])(puVar17[8],puVar17[5]);
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar19 = System_GC.GetAllocatedBytesForCurrentThread();
			SStack_1d8._0_8_ = lVar19 - lVar18;
			pIVar20 = func_0x02600b74(long_TypeInfo,&SStack_1d8);
			pSVar14 = System_String.Format("200 updates: {0} bytes allocated",pIVar20);
			Wardraft_Dev_WatchHudSelfTest.Check(__this_04,lVar19 - lVar18 == 0,pSVar14,pMVar24);
			pWVar28 = this._right_5__6;
			SStack_130.hasValue = false;
			SStack_130._1_3_ = 0;
			SStack_130.value.grip = 0.0;
			SStack_130.value.trigger = 0.0;
			SStack_130.value.primary = false;
			SStack_130.value.secondary = false;
			SStack_130.value._10_2_ = 0;
			SStack_130.value.stick.x = 0.0;
			SStack_130.value.stick.y = 0.0;
			if (pWVar28 == null) break;
			(pWVar28._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar28._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar28._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar28._Simulated_k__BackingField).value.primary = false;
			(pWVar28._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar28._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar28._Simulated_k__BackingField).value.grip = 0.0;
			pWVar28 = this._left_5__5;
			WStack_190.grip = 0.0;
			WStack_190.trigger = 0.0;
			WStack_190.primary = false;
			WStack_190.secondary = false;
			WStack_190._10_2_ = 0;
			WStack_190.stick.x = 0.0;
			WStack_190.stick.y = 0.0;
			iStack_17c = 0;
			if (pWVar28 == null) break;
			(pWVar28._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar28._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar28._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar28._Simulated_k__BackingField).value.primary = false;
			(pWVar28._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar28._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar28._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar28._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar28._Simulated_k__BackingField).value.grip = 0.0;
		code_r0x02b63974:
			pSVar31 = __this_04.report;
			pSVar14 = "ALL PASSED";
			if (__this_04.failures != 0) {
				SStack_130._0_4_ = __this_04.failures;
				pIVar20 =  func_0x02600b74(int_TypeInfo,&SStack_130);
				pSVar14 = System_String.Format("{0} FAILED",pIVar20);
			}
			if (pSVar31 != null) {
				System_Text_StringBuilder.AppendLine(pSVar31,pSVar14);
				pSVar31 = __this_04.report;
				if (pSVar31 != null) {
					pSVar14 =  (*(pSVar31.klass.vtable)._3_ToString.methodPtr) (pSVar31,(pSVar31.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_WatchHudSelfTest._LastReport_k__BackingField = pSVar14;
					func_0x026009b8(Wardraft_Dev_WatchHudSelfTest_TypeInfo.static_fields,pSVar14);
					iVar4 = __this_04.failures;
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar21 = Wardraft_Dev_WatchHudSelfTest_TypeInfo;
					Wardraft_Dev_WatchHudSelfTest._Failures_k__BackingField = iVar4;
					if ((pWVar21._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar21 = Wardraft_Dev_WatchHudSelfTest_TypeInfo;
					}
					pSVar14 = pWVar21.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar14);
					if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo);
					}
					Wardraft_Dev_WatchHudSelfTest._Running_k__BackingField = false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WatchHudSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WatchHudSelfTest : MonoBehaviour // TypeDefIndex: 1541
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
		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WatchHudSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WatchHudSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WatchHudSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_WatchHudSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WatchHudSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WatchHudSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WatchHudSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WatchHudSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WatchHudSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_WatchHudSelfTest.Test(this,method);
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
		Wardraft_Dev_WatchHudSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WatchHudSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_WatchHudSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WatchHudSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_WatchHudSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(WatchHudSelfTest.<F>d__16))]
	private static IEnumerator F(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_WatchHudSelfTest_<F>d__16_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	[IteratorStateMachine(typeof(WatchHudSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WatchHudSelfTest_<Test>d__17_TypeInfo,method);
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
		Wardraft_Dev_WatchHudSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_WatchHudSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_WatchHudSelfTest_TypeInfo.static_fields;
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

