// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class HitSoundSelfTest.W // TypeDefIndex: 1108
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeCombatServer.Client client; // 0x28
	public CombatNetwork core; // 0x30
	public Transform root; // 0x38
	public readonly Dictionary<int, PlayerCombatState> models; // 0x40

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>__ctor__);
		this.models = __this_00;
		func_0x026009b8(&this.models,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HitSoundSelfTest.<>c // TypeDefIndex: 1109
{
	// Fields
	public static readonly HitSoundSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__22_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSoundSelfTest___c_o *this;
		Wardraft_Dev_HitSoundSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HitSoundSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HitSoundSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HitSoundSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <MakeWorld>b__22_0(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private struct HitSoundSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 1110
{
	// Fields
	public HitSoundSelfTest.W w; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundSelfTest.<>c__DisplayClass23_0 // TypeDefIndex: 1111
{
	// Fields
	public SoundSet hitSet; // 0x10
	public int ticks; // 0x18
	public int tickFrame; // 0x1C
	public int confirmFrame; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(AudioSource s, SoundSet set)
	{
		int iVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;

		if (set != this.hitSet) {
			pWVar2 = Wardraft_Combat_CombatSettings.Get();
			if (set != pWVar2.headshotHit) {
				return;
			}
		}
		this.ticks = this.ticks + 1;
		if (this.tickFrame < 0) {
			iVar1 = UnityEngine_Time.get_frameCount();
			this.tickFrame = iVar1;
		}
		return;
	}

	internal void <Test>b__1(Vector3 p, HitZone z, Gun g)
	{
		int iVar1;

		if (this.confirmFrame < 0) {
			iVar1 = UnityEngine_Time.get_frameCount();
			this.confirmFrame = iVar1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundSelfTest.<Test>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1112
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSoundSelfTest <>4__this; // 0x20
	private HitSoundSelfTest.<>c__DisplayClass23_0 <>8__1; // 0x28
	private Func<bool> <oldBlock>5__2; // 0x30
	private GunData <pistol>5__3; // 0x38
	private Action<AudioSource, SoundSet> <onPlayed>5__4; // 0x40
	private HitSoundSelfTest.W <A>5__5; // 0x48
	private HitSoundSelfTest.W <B>5__6; // 0x50
	private string[] <names>5__7; // 0x58
	private int <c>5__8; // 0x60
	private int <landedBefore>5__9; // 0x64
	private int <landed>5__10; // 0x68
	private float <t0>5__11; // 0x6C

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
		bool ok;
		bool bVar2;
		System_Func_bool__o **ppSVar3;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Collider_o *__this_02;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		System_Action_AudioSource__SoundSet__o *__this_03;
		Wardraft_Dev_FakeCombatServer_o *__this_04;
		System_Int32_array *all;
		System_Action_T1__T2__T3__o *__this_05;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		System_Object_array *args;
		long lVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		int iVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		System_String_o **ppSVar12;
		System_String_array *pSVar13;
		System_Collections_Generic_List_HitSoundSelfTest_W__o *pSVar14;
		Wardraft_Dev_HitSoundSelfTest___c__DisplayClass23_0_o *pWVar15;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar16;
		Wardraft_Dev_HitSoundSelfTest_W_o *pWVar17;
		System_Func_bool__o *pSVar18;
		Wardraft_Dev_HitSoundSelfTest_o *__this_06;
		Wardraft_Dev_HitSoundSelfTest___c__DisplayClass23_0_o **ppWVar19;
		System_Action_AudioSource__SoundSet__o **ppSVar20;
		Wardraft_Combat_CombatNetwork_o *__this_07;
		Wardraft_Weapons_GunData_o *data;
		System_Text_StringBuilder_o *pSVar21;
		Wardraft_Audio_SoundSet_o **ppWVar22;
		Wardraft_Dev_HitSoundSelfTest_W_o **ppWVar23;
		UnityEngine_Object_o *pUVar24;
		System_String_o *pSVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o direction;
		int iStack_ac;
		undefined1 auStack_a8 [8];
		float fStack_a0;
		float fStack_9c;
		Il2CppObject *pIStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		undefined1 auStack_48 [4];
		int iStack_44;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_06 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HitSoundSelfTest._Running_k__BackingField = true;
			if (__this_06 == null) goto code_r0x029e23e4;
			__this_06.fails = 0;
			auStack_a8._0_4_ = 300.0;
			pIVar6 = func_0x02600b74(float_TypeInfo,auStack_a8);
			pSVar7 = System_String.Format("=== Hit sounds (shooter tick) self-test, {0:F0} ms per leg ===\n",pIVar6);
			pSVar21 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar21,pSVar7);
			__this_06.r = pSVar21;
			func_0x026009b8(&__this_06.r,pSVar21);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._oldBlock_5__2 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
			func_0x026009b8();
			ppSVar3 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
			*ppSVar3 = 0x0;
			func_0x026009b8(ppSVar3,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar24 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<CombatFeedback>__);
			bVar2 = UnityEngine_Object.op_Equality(pUVar24,null);
			if (!bVar2) {
				pWVar15 =  func_0x02600c80(Wardraft_Dev_HitSoundSelfTest_<>c__DisplayClass23_0_TypeInfo);
				System_Object.ctor(pWVar15);
				ppWVar19 = &this.__8__1;
				*ppWVar19 = pWVar15;
				func_0x026009b8(ppWVar19,pWVar15);
				this._pistol_5__3 = 0x0;
				func_0x026009b8(&this._pistol_5__3,0);
				pWVar15 = *ppWVar19;
				pWVar5 = Wardraft_Combat_CombatSettings.Get();
				if ((pWVar5 != null) && (pWVar15 != null)) {
					ppWVar22 = &pWVar15.hitSet;
					*ppWVar22 = pWVar5.hitmarker;
					func_0x026009b8(ppWVar22);
					pWVar15 = *ppWVar19;
					if (pWVar15 != null) {
						pWVar15.ticks = 0;
						pWVar15.tickFrame = -1;
						__this_03 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
						System_Action<object,_object>.ctor(__this_03,pWVar15, (longlong) Method_Wardraft_Dev_HitSoundSelfTest_<>c__DisplayClass23_0_<Test>b__0__, 0x0);
						ppSVar20 = &this._onPlayed_5__4;
						*ppSVar20 = __this_03;
						func_0x026009b8(ppSVar20,__this_03);
						Wardraft_Audio_SfxPool.add_Played(*ppSVar20);
						__this_04 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
						Wardraft_Dev_FakeCombatServer.ctor(__this_04);
						if (__this_04 != null) {
							__this_04.OneWayLatency = 0.3;
							__this_06.server = __this_04;
							func_0x026009b8(&__this_06.server,__this_04);
							all = func_0x02600adc(int___TypeInfo,2);
							if (all != null) {
								iVar10 = (int)all.Length;
								if ((iVar10 == 0) || (all[0] = 1, iVar10 == 1)) goto code_r0x029e23ec;
								all[1] = 2;
								origin.z = 6000.0;
								origin.x = 6000.0;
								origin.y = 300.0;
								pWVar17 = Wardraft_Dev_HitSoundSelfTest.MakeWorld(__this_06,"A",1,origin,all);
								ppWVar23 = &this._A_5__5;
								*ppWVar23 = pWVar17;
								func_0x026009b8(ppWVar23,pWVar17);
								origin_00.z = 6000.0;
								origin_00.x = 6100.0;
								origin_00.y = 300.0;
								pWVar17 = Wardraft_Dev_HitSoundSelfTest.MakeWorld(__this_06,"B",2,origin_00,all);
								this._B_5__6 = pWVar17;
								func_0x026009b8(&this._B_5__6,pWVar17);
								pWVar15 = this.__8__1;
								if (pWVar15 != null) {
									pWVar15.confirmFrame = -1;
									if (*ppWVar23 != null) {
										__this_07 = (*ppWVar23).core;
										__this_05 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
										System_Action<Vector3,_ByteEnum,_object>.ctor(__this_05,pWVar15, (longlong) Method_Wardraft_Dev_HitSoundSelfTest_<>c__DisplayClass23_0_<Test>b__1__,null);
										if (__this_07 != null) {
											Wardraft_Combat_CombatNetwork.add_HitConfirmed(__this_07,__this_05);
											pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
											this.__2__current = pIVar6;
											func_0x026009b8(&this.__2__current,pIVar6);
											this.__1__state = 1;
											return true;
										}
									}
								}
							}
						}
					}
				}
				goto code_r0x029e23e4;
			}
			Wardraft_Dev_HitSoundSelfTest.Check(__this_06,false,"no CombatFeedback in the scene (play the core scene)");
			goto code_r0x029e213c;
		case 1:
			this.__1__state = -1;
			pSVar13 = func_0x02600adc(string___TypeInfo,3);
			if (pSVar13 == null) goto code_r0x029e23e4;
			if ((int)pSVar13.Length == 0) goto code_r0x029e23ec;
			pSVar13[0] = "ONLINE (both connected)";
			func_0x026009b8(pSVar13.m_Items);
			if ((uint)pSVar13.Length < 2) goto code_r0x029e23ec;
			pSVar13[1] = "LOBBY CODE SWITCH (victim unreachable, no confirmation)";
			func_0x026009b8(pSVar13.m_Items + 1);
			if ((uint)pSVar13.Length < 3) goto code_r0x029e23ec;
			pSVar13[2] = "OFFLINE (no session)";
			func_0x026009b8();
			this._names_5__7 = pSVar13;
			func_0x026009b8(&this._names_5__7,pSVar13);
			iVar10 = 0;
			this._c_5__8 = 0;
			goto code_r0x029e1f30;
		case 2:
			pWVar15 = this.__8__1;
			this.__1__state = -1;
			if (pWVar15 == null) goto code_r0x029e23e4;
			pWVar15.confirmFrame = -1;
			pWVar15.ticks = 0;
			pWVar15.tickFrame = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			this._landedBefore_5__9 = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
			if ((((this._A_5__5 == null) || (__this_00 = this._A_5__5.models, __this_00 == null)) || (__this_01 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_00,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), __this_01 == null)) || (__this_01[1].m_CachedPtr == null)) goto code_r0x029e23e4;
			Wardraft_Combat_PlayerHitboxes.Sync(__this_01[1].m_CachedPtr);
			if ((__this_01[1].m_CachedPtr == null) || (pUVar4 = UnityEngine_Component.get_transform(__this_01[1].m_CachedPtr), pUVar4 == null)) goto code_r0x029e23e4;
			pUVar4 = UnityEngine_Transform.Find(pUVar4,"Hitboxes/HB_3");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar2) {
				if ((pUVar4 == null) || (__this_02 =  UnityEngine_Component.GetComponent<object>(pUVar4,  Method_UnityEngine_Component_GetComponent<Collider>__), __this_02 == null)) goto code_r0x029e23e4;
				UnityEngine_Collider.get_bounds(auStack_a8,__this_02);
				fVar26 = fStack_a0;
				fVar29 = (float)auStack_a8._0_4_;
				fVar30 = (float)auStack_a8._4_4_;
			}
			else {
				pUVar4 = UnityEngine_Component.get_transform(__this_01);
				if (pUVar4 == null) goto code_r0x029e23e4;
				UVar31 = UnityEngine_Transform.get_position(pUVar4);
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar27 = (pUVar11.upVector).x;
				uVar28 = (pUVar11.upVector).y;
				fVar29 = UVar31.x + (float)uVar27 * 0.2;
				fVar30 = UVar31.y + (float)uVar28 * 0.2;
				fVar26 = UVar31.z + (pUVar11.upVector).z * 0.2;
			}
			UVar31.x = fVar29 + 0.0;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			data = this._pistol_5__3;
			direction.x = fVar29 - UVar31.x;
			direction.y = fVar30 - (fVar30 + 0.05);
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar31.y = fVar30 + 0.05;
			UVar31.z = fVar26 + -2.5;
			direction.z = fVar26 - (fVar26 + -2.5);
			Wardraft_Weapons_Gun.FireTestBullet(data,UVar31,direction,0);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._landed_5__10 = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
			fVar26 = UnityEngine_Time.get_time();
			this._t0_5__11 = fVar26;
			break;
		case 3:
			this.__1__state = -1;
		}
		fVar26 = UnityEngine_Time.get_time();
		if (fVar26 - this._t0_5__11 < 1.1) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 3;
			goto code_r0x029e1fc0;
		}
		iVar10 = this._landed_5__10;
		pWVar15 = this.__8__1;
		if (iVar10 == this._landedBefore_5__9) {
			bVar2 = false;
		}
		else {
			if (pWVar15 == null) goto code_r0x029e23e4;
			bVar2 = pWVar15.tickFrame == iVar10;
		}
		if (this._c_5__8 == 0) {
			if (pWVar15 == null) goto code_r0x029e23e4;
			if (pWVar15.confirmFrame < 1) {
				ppSVar12 = &"old rule: no confirmation";
				goto code_r0x029e1cf4;
			}
			auStack_a8._0_4_ = pWVar15.confirmFrame - iVar10;
			pIVar6 = func_0x02600b74(int_TypeInfo,auStack_a8);
			ppSVar12 = &"old rule: at the confirmation, {0} frames later";
			goto code_r0x029e1ca0;
		}
		if (pWVar15 == null) goto code_r0x029e23e4;
		iVar1 = pWVar15.confirmFrame;
		if (this._c_5__8 == 1) {
			if (0 < iVar1) {
				auStack_a8._0_4_ = iVar1 - iVar10;
				pIVar6 = func_0x02600b74(int_TypeInfo,auStack_a8);
				ppSVar12 = &"confirmation came after {0} frames";
				goto code_r0x029e1ca0;
			}
			ppSVar12 = &"old rule: NEVER (no confirmation)";
		code_r0x029e1cf4:
			pSVar7 = *ppSVar12;
			if (!bVar2) goto code_r0x029e1cfc;
		code_r0x029e1cbc:
			if (this.__8__1 == null) goto code_r0x029e23e4;
			ok = this.__8__1.ticks == 1;
		}
		else {
			if (iVar1 < 1) {
				ppSVar12 = &"-";
				goto code_r0x029e1cf4;
			}
			auStack_a8._0_4_ = iVar1 - iVar10;
			pIVar6 = func_0x02600b74(int_TypeInfo,auStack_a8);
			ppSVar12 = &"offline confirmation on frame +{0} (old rule)";
		code_r0x029e1ca0:
			pSVar7 = System_String.Format(*ppSVar12,pIVar6);
			if (bVar2) goto code_r0x029e1cbc;
		code_r0x029e1cfc:
			ok = false;
		}
		args = func_0x02600adc(object___TypeInfo,6);
		pSVar13 = this._names_5__7;
		if (pSVar13 != null) {
			if ((uint)pSVar13.Length <= (uint)this._c_5__8) goto code_r0x029e23ec;
			if (args != null) {
				pSVar25 = pSVar13[this._c_5__8];
				if ((pSVar25 != null) && (lVar8 = func_0x02600b70(pSVar25,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		code_r0x029e23f4:
					uVar9 = func_0x02600cac();
					FUN_02600b5c(uVar9,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pSVar25;
					func_0x026009b8(args.m_Items,pSVar25);
					auStack_a8._0_4_ = this._landed_5__10;
					pIVar6 = func_0x02600b74(int_TypeInfo,auStack_a8);
					if ((pIVar6 != null) && (lVar8 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029e23f4;
					if (1 < (uint)args.Length) {
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						if (this.__8__1 == null) goto code_r0x029e23e4;
						iStack_44 = this.__8__1.tickFrame;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_44);
						if ((pIVar6 != null) && (lVar8 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029e23f4;
						if (2 < (uint)args.Length) {
							args[2] = pIVar6;
							func_0x026009b8(args.m_Items + 2,pIVar6);
							auStack_48[0] = bVar2;
							pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_48);
							if ((pIVar6 != null) && (lVar8 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029e23f4;
							if (3 < (uint)args.Length) {
								args[3] = pIVar6;
								func_0x026009b8(args.m_Items + 3,pIVar6);
								if (this.__8__1 == null) goto code_r0x029e23e4;
								iStack_ac = this.__8__1.ticks;
								pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_ac);
								if ((pIVar6 != null) && (lVar8 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029e23f4;
								if (4 < (uint)args.Length) {
									args[4] = pIVar6;
									func_0x026009b8(args.m_Items + 4,pIVar6);
									if ((pSVar7 != null) && (lVar8 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029e23f4;
									if (5 < (uint)args.Length) {
										args[5] = pSVar7;
										func_0x026009b8(args.m_Items + 5,pSVar7);
										pSVar7 = System_String.Format("{0}: hit landed frame {1}, tick frame {2} (same frame: {3}), ticks {4}; {5}",args);
										if (__this_06 != null) {
											Wardraft_Dev_HitSoundSelfTest.Check(__this_06,ok,pSVar7);
											iVar10 = this._c_5__8 + 1;
											this._c_5__8 = iVar10;
											if (iVar10 < 3) {
		code_r0x029e1f30:
												if ((this._A_5__5 != null) && (pWVar16 = this._A_5__5.client, pWVar16 != null)) {
													pWVar16.Connected = iVar10 != 2;
													pWVar17 = this._B_5__6;
													if ((pWVar17 != null) && (pWVar17.client != null)) {
														pWVar17.client.Connected = iVar10 == 0;
														if (pWVar17.core != null) {
															Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar17.core,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
															pIVar6 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
															UnityEngine_WaitForSeconds.ctor(pIVar6,0.2);
															this.__2__current = pIVar6;
															func_0x026009b8(&this.__2__current,pIVar6);
															iVar10 = 2;
		code_r0x029e1fc0:
															this.__1__state = iVar10;
															return true;
														}
													}
												}
											}
											else {
												Wardraft_Audio_SfxPool.remove_Played(this._onPlayed_5__4);
												if (__this_06.worlds != null) {
													System_Collections_Generic_List<object>.GetEnumerator(auStack_a8, __this_06.worlds,  Method_System_Collections_Generic_List<HitSoundSelfTest_W>_GetEnumerator__);
													SStack_90._version = (int)fStack_9c;
													SStack_90._index = (int)fStack_a0;
													SStack_90._list =  CONCAT44(auStack_a8._4_4_,auStack_a8._0_4_);
													SStack_90._current = pIStack_98;
													while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<HitSoundSelfTest_W>_MoveNext__), pIVar6 = SStack_90._current, bVar2) {
														pUVar24 = SStack_90._current[3].monitor;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar24,null);
														if (bVar2) {
															pUVar24 =  UnityEngine_Component.get_gameObject(pIVar6[3].monitor);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UnityEngine_Object.Destroy(pUVar24);
														}
													}
													System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<HitSoundSelfTest_W>_Dispose__);
													pSVar14 = __this_06.worlds;
													if (pSVar14 != null)
													{
														iVar10 = pSVar14._size;
														pSVar14._size = 0;
														pSVar14._version = pSVar14._version + 1;
														if (0 < iVar10) {
															System_Array.Clear(pSVar14._items,0,iVar10);
														}
														__this_06.server = 0x0;
														func_0x026009b8(&__this_06.server,0);
														this.__8__1 = 0x0;
														func_0x026009b8(&this.__8__1,0);
														this._pistol_5__3 = 0x0;
														func_0x026009b8(&this._pistol_5__3,0);
														this._onPlayed_5__4 = 0x0;
														func_0x026009b8(&this._onPlayed_5__4,0);
														this._A_5__5 = 0x0;
														func_0x026009b8(&this._A_5__5,0);
														this._B_5__6 = 0x0;
														func_0x026009b8(&this._B_5__6,0);
														this._names_5__7 = 0x0;
														func_0x026009b8(&this._names_5__7,0);
		code_r0x029e213c:
														pSVar18 = this._oldBlock_5__2;
														if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														ppSVar3 = &Wardraft_Combat_CombatNetwork. LocalDamageBlocked;
														*ppSVar3 = pSVar18;
														func_0x026009b8(ppSVar3,pSVar18);
														iVar10 = __this_06.fails;
														if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														Wardraft_Dev_HitSoundSelfTest. _Failures_k__BackingField = iVar10;
														pSVar21 = __this_06.r;
														pSVar7 = "ALL PASSED";
														if (__this_06.fails != 0) {
															pSVar7 = System_Int32.ToString((int)&__this_06.fails);
															pSVar7 = System_String.Concat(pSVar7," FAILED");
														}
														if (pSVar21 != null) {
															System_Text_StringBuilder.AppendLine(pSVar21,pSVar7);
															pSVar21 = __this_06.r;
															if (pSVar21 != null) {
																pSVar7 =  (*(pSVar21.klass.vtable)._3_ToString.methodPtr) (pSVar21,(pSVar21.klass.vtable)._3_ToString. method);
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo);
																}
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																Wardraft_Dev_HitSoundSelfTest. _LastReport_k__BackingField = pSVar7;
																func_0x026009b8(Wardraft_Dev_HitSoundSelfTest_TypeInfo.static_fields, pSVar7);
																System_IO_Directory.CreateDirectory("Logs");
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																System_IO_File.WriteAllText("Logs/hit_sounds.txt", Wardraft_Dev_HitSoundSelfTest. _LastReport_k__BackingField);
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																pSVar7 = Wardraft_Dev_HitSoundSelfTest. _LastReport_k__BackingField;
																if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																}
																UnityEngine_Debug.Log(pSVar7);
																if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo);
																}
																Wardraft_Dev_HitSoundSelfTest. _Running_k__BackingField = false;
																return false;
															}
														}
													}
												}
											}
										}
										goto code_r0x029e23e4;
									}
								}
							}
						}
					}
				}
		code_r0x029e23ec:
				ThrowIndexOutOfRangeException();
			}
		}
		code_r0x029e23e4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSoundSelfTest_<Test>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HitSoundSelfTest : MonoBehaviour // TypeDefIndex: 1113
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
	private const float OneWay = 0.3;
	private FakeCombatServer server; // 0x30
	private readonly List<HitSoundSelfTest.W> worlds; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSoundSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HitSoundSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HitSoundSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HitSoundSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HitSoundSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HitSoundSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HitSoundSelfTest.Test(this,method);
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

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.server);
		}
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<HitSoundSelfTest_W>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HitSoundSelfTest_W>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<HitSoundSelfTest_W>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[3].klass);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private PlayerCombatState MakeModel(HitSoundSelfTest.W w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		System_Object_array *pSVar6;
		System_Type_o *pSVar7;
		Il2CppClass *pIVar8;
		void *pvVar9;
		System_Reflection_FieldInfo_o *__this_00;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		ulong uVar10;
		System_String_o *pSVar11;
		UnityEngine_Object_o *pUVar12;
		ulong uVar13;
		UnityEngine_Vector3_o value_00;
		int iStack_74;
		Wardraft_Dev_HitSoundSelfTest_W_o *pWStack_70;
		UnityEngine_Object_o *pUStack_68;
		int iStack_58;
		int iStack_54;

		iStack_54 = actor;
		pUStack_68 = 0x0;
		pWStack_70 = w;
		func_0x026009b8(&pWStack_70,w);
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (pWStack_70 != null) {
			pSVar11 = pWStack_70.name;
			iStack_58 = actor;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
			pSVar11 = System_String.Format("{0}_holder{1}",pSVar11,pIVar4);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,pSVar11);
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar5 = UnityEngine_GameObject.get_transform(obj);
				if ((((pWStack_70 != null) && (pUVar5 != null)) && (UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,false), pUVar3 != null)) && ((pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != 0x0 && (pUVar5 = UnityEngine_Transform.Find(pUVar5,"PlayerModel"), pUVar5 != null)))) {
					pUVar3 = UnityEngine_Component.get_gameObject(pUVar5);
					pUVar5 = UnityEngine_GameObject.get_transform(obj);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUStack_68 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					func_0x026009b8(&pUStack_68,pUStack_68);
					pUVar12 = pUStack_68;
					if (pWStack_70 != null) {
						pSVar11 = pWStack_70.name;
						iStack_74 = iStack_54;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_74);
						pSVar11 = System_String.Format("{0}_Player{1}",pSVar11,pIVar4);
						if (pUVar12 != null) {
							UnityEngine_Object.set_name(pUVar12,pSVar11);
							if ((pUStack_68 != null) && (pSVar6 = UnityEngine_GameObject.GetComponents<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar6 != null)) {
								if (0 < (int)pSVar6.Length) {
									uVar13 = 0;
									uVar10 = pSVar6.Length & 0xffffffff;
									do {
										pUVar12 = pSVar6[uVar13];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
										if (bVar2) {
											if ((pUVar12 == null) || (pSVar7 = System_Object.GetType(pUVar12), pSVar7 == null)) goto LAB_029e0a94;
											pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
											bVar2 = System_String.op_Equality(pSVar11,"PlayerModelNetwork");
											if (!bVar2) {
												pSVar7 = System_Object.GetType(pUVar12);
												if (pSVar7 == null) goto LAB_029e0a94;
												pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
												bVar2 = System_String.op_Equality(pSVar11,"LocalHandInput");
												if (!bVar2) goto LAB_029e0778;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar12);
										}
		LAB_029e0778:
										uVar1 = (uint)pSVar6.Length;
										uVar10 = (ulong)uVar1;
										uVar13 = uVar13 + 1;
									} while ((long)uVar13 < (long)(int)uVar1);
								}
								if (pUStack_68 != null) {
									pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
									if ((pWStack_70 != null) && (pUVar5 != null)) {
										value_00.z = (pWStack_70.origin).z + 0.0;
										value_00.y = (pWStack_70.origin).y + 0.0;
										value_00.x = (pWStack_70.origin).x + (float)iStack_54 * 15.0;
										UnityEngine_Transform.set_position(pUVar5,value_00);
										if (pUStack_68 != null) {
											pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
											if ((pWStack_70 != null) && (pUVar5 != null)) {
												UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,true);
												if (pUStack_68 != null) {
													pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
													pSVar11 = System_Int32.ToString((int)&iStack_54);
													pSVar11 = System_String.Concat("Head",pSVar11);
													if ((Wardraft_Dev_HitSoundSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_HitSoundSelfTest_TypeInfo);
													}
													pIVar8 =  Wardraft_Dev_HitSoundSelfTest.<MakeModel>g__T_21_0(0,0x3ee66666,0,pSVar11,&pWStack_70);
													if (pIVar4 != null) {
														pIVar4[2].klass = pIVar8;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("LHand",pSVar11);
														pvVar9 = (void *)Wardraft_Dev_HitSoundSelfTest.<MakeModel>g__T_21_0(0xbe99999a,0xbd4ccccd,0x3e800000,pSVar11, &pWStack_70);
														pIVar4[2].monitor = pvVar9;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("RHand",pSVar11);
														pIVar8 =  Wardraft_Dev_HitSoundSelfTest.<MakeModel>g__T_21_0(0x3e99999a,0xbd4ccccd,0x3e800000,pSVar11,&pWStack_70);
														pIVar4[3].klass = pIVar8;
														func_0x026009b8(pIVar4 + 3,pIVar8);
														handle = Wardraft_Combat_PlayerCombatState_var;
														if ((System_Type_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
														if (pSVar7 != null) {
															__this_00 =  (*(pSVar7.klass.vtable)._87_unknown.methodPtr) (pSVar7,"hideWhenDead",0x24, (pSVar7.klass.vtable)._87_unknown.method);
															if (pUStack_68 != null) {
																pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																if (__this_00 != null) {
																	System_Reflection_FieldInfo.SetValue(__this_00,pIVar4,value);
																	UnityEngine_GameObject.SetActive(obj,true);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.Destroy(obj);
																	if (pUStack_68 != null) {
																		__this_01 =  UnityEngine_GameObject.GetComponent<object>(pUStack_68, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																		if ((pWStack_70 != null) && (__this_01 != null)) {
																			Wardraft_Combat_PlayerCombatState.Init(__this_01,pWStack_70.core,iStack_54,local);
																			if ((pWStack_70 != null) && (pWStack_70.models != null)) {
																				System_Collections_Generic_Dictionary<int,_object>.set_Item(pWStack_70.models,iStack_54, __this_01,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
																				return __this_01;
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
		LAB_029e0a94:
		ThrowNullReferenceException();
	}

	private HitSoundSelfTest.W MakeWorld(string name, int actor, Vector3 origin, int[] all)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_HitSoundSelfTest_W_o *__this_00;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Func_int__GunData__o **ppSVar6;
		Wardraft_Combat_PlayerCombatState_o *__this_03;
		System_Collections_Generic_List_HitSoundSelfTest_W__o *__this_04;
		ulong uVar7;
		Wardraft_Dev_HitSoundSelfTest_W_array *pWVar8;
		Wardraft_Dev_FakeCombatServer_Client_o **ppWVar9;
		ulong uVar10;
		System_Func_int__GunData__o *__this_05;
		Wardraft_Combat_CombatNetwork_o **ppWVar11;
		Wardraft_Dev_HitSoundSelfTest___c_o *object;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSoundSelfTest_W_TypeInfo);
		Wardraft_Dev_HitSoundSelfTest_W.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.name = name;
			func_0x026009b8(&__this_00.name,name);
			(__this_00.origin).x = origin.x;
			(__this_00.origin).y = origin.y;
			(__this_00.origin).z = origin.z;
			pSVar3 = System_String.Concat("__HitSound_",name);
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,pSVar3);
			if (__this_01 != null) {
				pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
				__this_00.root = pUVar4;
				func_0x026009b8();
				if (this.server != null) {
					pWVar5 = Wardraft_Dev_FakeCombatServer.AddClient(this.server,actor);
					ppWVar9 = &__this_00.client;
					*ppWVar9 = pWVar5;
					func_0x026009b8(ppWVar9,pWVar5);
					pWVar5 = *ppWVar9;
					pSVar3 = System_String.Concat("Combat-",name);
					__this_02 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					Wardraft_Combat_CombatNetwork.ctor(__this_02,pWVar5,pSVar3);
					if (__this_02 != null) {
						(__this_02._WorldOrigin_k__BackingField).x = origin.x;
						(__this_02._WorldOrigin_k__BackingField).y = origin.y;
						(__this_02._WorldOrigin_k__BackingField).z = origin.z;
						if ((Wardraft_Dev_HitSoundSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_05 = Wardraft_Dev_HitSoundSelfTest_<>c.__9__22_0;
						if (__this_05 == null) {
							if ((Wardraft_Dev_HitSoundSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							object = Wardraft_Dev_HitSoundSelfTest_<>c.__9;
							__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
							System_Func<int,_object>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_HitSoundSelfTest_<>c_<MakeWorld>b__22_0__, 0x0);
							ppSVar6 = &Wardraft_Dev_HitSoundSelfTest_<>c.__9__22_0;
							*ppSVar6 = __this_05;
							func_0x026009b8(ppSVar6,__this_05);
						}
						__this_02.GunLookup = __this_05;
						func_0x026009b8(&__this_02.GunLookup,__this_05);
						ppWVar11 = &__this_00.core;
						*ppWVar11 = __this_02;
						func_0x026009b8(ppWVar11,__this_02);
						if (__this_00.client != null) {
							__this_00.client.Core = *ppWVar11;
							__this_03 = func_0x026009b8();
							if (all != null) {
								if (0 < (int)all.Length) {
									uVar10 = 0;
									uVar7 = all.Length & 0xffffffff;
									do {
										__this_03 = Wardraft_Dev_HitSoundSelfTest.MakeModel(__this_03,__this_00, all[uVar10],all[uVar10] == actor,method);
										uVar1 = (uint)all.Length;
										uVar7 = (ulong)uVar1;
										uVar10 = uVar10 + 1;
									} while ((long)uVar10 < (long)(int)uVar1);
								}
								pMVar2 = Method_System_Collections_Generic_List<HitSoundSelfTest_W>_Add__;
								__this_04 = this.worlds;
								if (__this_04 != null) {
									pWVar8 = __this_04._items;
									__this_04._version = __this_04._version + 1;
									if (pWVar8 != null) {
										uVar1 = __this_04._size;
										if (uVar1 < (uint)pWVar8.Length) {
											__this_04._size = uVar1 + 1;
											pWVar8[(int)uVar1] = __this_00;
											func_0x026009b8(pWVar8.m_Items + (int)uVar1,__this_00);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_04, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										if (*ppWVar9 != null) {
											(*ppWVar9).Connected = true;
											return __this_00;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HitSoundSelfTest.<Test>d__23))]
	private IEnumerator Test()
	{
		Wardraft_Dev_HitSoundSelfTest__Test_d__23_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSoundSelfTest_<Test>d__23_TypeInfo,method);
		Wardraft_Dev_HitSoundSelfTest_<Test>d__23.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HitSoundSelfTest_W__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HitSoundSelfTest_W>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<HitSoundSelfTest_W>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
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
		Wardraft_Dev_HitSoundSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HitSoundSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HitSoundSelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeModel>g__T|21_0(string n, Vector3 l, ref HitSoundSelfTest.<>c__DisplayClass21_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != 0) && (__this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,*(UnityEngine_Transform_o **)(*param_5 + 0x38),false);
				if ((param_5[1] != null) && (__this_01 = UnityEngine_GameObject.get_transform(param_5[1]), __this_01 != null)) {
					UVar1 = UnityEngine_Transform.get_position(__this_01);
					value.x = param_1 + UVar1.x;
					value.y = param_2 + UVar1.y;
					value.z = param_3 + UVar1.z;
					UnityEngine_Transform.set_position(__this_00,value);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

