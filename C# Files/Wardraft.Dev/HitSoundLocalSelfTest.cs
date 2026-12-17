// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class HitSoundLocalSelfTest.W // TypeDefIndex: 1098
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
private sealed class HitSoundLocalSelfTest.<>c // TypeDefIndex: 1099
{
	// Fields
	public static readonly HitSoundLocalSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__23_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSoundLocalSelfTest___c_o *this;
		Wardraft_Dev_HitSoundLocalSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HitSoundLocalSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HitSoundLocalSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <MakeWorld>b__23_0(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private struct HitSoundLocalSelfTest.<>c__DisplayClass22_0 // TypeDefIndex: 1100
{
	// Fields
	public HitSoundLocalSelfTest.W w; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundLocalSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1101
{
	// Fields
	public CombatSettings S; // 0x10
	public int ticks; // 0x18
	public int tickFrame; // 0x1C
	public SoundSet flesh; // 0x20
	public int fleshFrame; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ShooterPart>b__0(AudioSource s, SoundSet set)
	{
		int iVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;

		pWVar2 = this.S;
		if (pWVar2 != null) {
			if ((set == pWVar2.hitmarker) || (set == pWVar2.headshotHit)) {
				this.ticks = this.ticks + 1;
				if (this.tickFrame < 0) {
					iVar1 = UnityEngine_Time.get_frameCount();
					this.tickFrame = iVar1;
				}
			}
			else if (((this.flesh != null) && (this.flesh == set)) && (this.fleshFrame < 0)) {
				iVar1 = UnityEngine_Time.get_frameCount();
				this.fleshFrame = iVar1;
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundLocalSelfTest.<>c__DisplayClass25_1 // TypeDefIndex: 1102
{
	// Fields
	public int confirmFrame; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ShooterPart>b__1(Vector3 p, HitZone z, Gun g)
	{
		int iVar1;

		if (this.confirmFrame < 0) {
			iVar1 = UnityEngine_Time.get_frameCount();
			this.confirmFrame = iVar1;
		}
		return;
	}

	internal void <ShooterPart>b__2(Vector3 p, HitZone z, Gun g)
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
private sealed class HitSoundLocalSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1103
{
	// Fields
	public int contactFrame; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <TapPart>b__0(bool isLeft, float speed)
	{
		int iVar1;

		if ((!isLeft) && (this.contactFrame < 0)) {
			iVar1 = UnityEngine_Time.get_frameCount();
			this.contactFrame = iVar1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundLocalSelfTest.<ShooterPart>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1104
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSoundLocalSelfTest <>4__this; // 0x20
	private HitSoundLocalSelfTest.<>c__DisplayClass25_0 <>8__1; // 0x28
	private HitSoundLocalSelfTest.<>c__DisplayClass25_1 <>8__2; // 0x30
	private GunData <pistol>5__2; // 0x38
	private Action<AudioSource, SoundSet> <onPlayed>5__3; // 0x40
	private HitSoundLocalSelfTest.W <A>5__4; // 0x48
	private HitSoundLocalSelfTest.W <B>5__5; // 0x50
	private HitSoundLocalSelfTest.W <N>5__6; // 0x58
	private string[] <names>5__7; // 0x60
	private int <c>5__8; // 0x68
	private PlayerCombatState <victim>5__9; // 0x70
	private int <landedBefore>5__10; // 0x78
	private int <fired>5__11; // 0x7C
	private float <t0>5__12; // 0x80
	private float <t1>5__13; // 0x84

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
		uint uVar1;
		int length;
		Il2CppObject *pIVar2;
		bool bVar3;
		System_Collections_Generic_List_HitSoundLocalSelfTest_W__o *pSVar4;
		Wardraft_Dev_HitSoundLocalSelfTest_o *pWVar5;
		UnityEngine_Object_o *pUVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		uVar1 = this.__1__state + 3;
		if ((uVar1 < 7) && ((1 << (ulong)(uVar1 & 0x1f) & 0x71U) != 0)) {
			SStack_60._list = 0x0;
			SStack_60._index = 0;
			SStack_60._version = 0;
			SStack_60._current = 0x0;
			pWVar5 = this.__4__this;
			this.__1__state = -1;
			Wardraft_Audio_SfxPool.remove_Played(this._onPlayed_5__3);
			if ((pWVar5 != null) && (pWVar5.worlds != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,pWVar5.worlds,  Method_System_Collections_Generic_List<HitSoundLocalSelfTest_W>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				while( true ) {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_MoveNext__);
					pIVar2 = SStack_60._current;
					if (!bVar3) break;
					pUVar6 = SStack_60._current[3].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar3) {
						pUVar6 =  UnityEngine_Component.get_gameObject(pIVar2[3].monitor);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar6);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_Dispose__);
				pSVar4 = pWVar5.worlds;
				if (pSVar4 != null) {
					length = pSVar4._size;
					pSVar4._size = 0;
					pSVar4._version = pSVar4._version + 1;
					if (0 < length) {
						System_Array.Clear(pSVar4._items,0,length);
					}
					pWVar5.server = 0x0;
					func_0x026009b8(&pWVar5.server,0);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		Wardraft_Combat_CombatNetwork_c *pWVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Object_o *x;
		Wardraft_Combat_PlayerHitboxes_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Collider_o *__this_00;
		System_Object_array *args;
		Il2CppObject *pIVar7;
		long lVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		Wardraft_Combat_CombatSettings_o *pWVar11;
		Wardraft_Audio_SurfaceAudio_o *pWVar12;
		System_Action_AudioSource__SoundSet__o *__this_01;
		Wardraft_Dev_FakeCombatServer_o *__this_02;
		Wardraft_Dev_HitSoundLocalSelfTest___c__DisplayClass25_1_o *pWVar13;
		System_Int32_array *all;
		System_Action_T1__T2__T3__o *pSVar14;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_03;
		Wardraft_Combat_PlayerCombatState_o *pWVar15;
		undefined8 uVar16;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		Wardraft_Audio_SoundSet_o *pWVar17;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar18;
		Wardraft_Dev_HitSoundLocalSelfTest___c__DisplayClass25_0_o *pWVar19;
		System_String_array *pSVar20;
		Wardraft_Dev_HitSoundLocalSelfTest_W_o **ppWVar21;
		Wardraft_Dev_HitSoundLocalSelfTest_W_o *pWVar22;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar23;
		Wardraft_Dev_HitSoundLocalSelfTest_o *__this_04;
		Wardraft_Combat_CombatNetwork_o *pWVar24;
		Wardraft_Dev_HitSoundLocalSelfTest_W_o *pWVar25;
		Wardraft_Weapons_GunData_o *pWVar26;
		Wardraft_Combat_CombatSettings_o **ppWVar27;
		Wardraft_Audio_SoundSet_o **ppWVar28;
		System_String_o *pSVar29;
		float fVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o direction;
		undefined1 auVar36 [16];
		int iStack_98;
		int iStack_94;
		UnityEngine_Bounds_o UStack_90;
		undefined8 uStack_78;
		Wardraft_Dev_HitSoundLocalSelfTest__ShooterPart_d__25_o **ppWStack_70;
		undefined8 uStack_68;
		Wardraft_Dev_HitSoundLocalSelfTest__ShooterPart_d__25_o *pWStack_48;

		auVar36._8_8_ = method;
		auVar36._0_8_ = this;
		pWStack_48 = this;
		uVar16 = auVar36._8_8_;
		ppWStack_70 = &pWStack_48;
		uStack_78 = 0;
		uStack_68 = 0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar19 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass25_0_TypeInfo);
			System_Object.ctor(pWVar19);
			pWStack_48.__8__1 = pWVar19;
			func_0x026009b8(&pWStack_48.__8__1,pWVar19);
			System_Text_StringBuilder.AppendLine(__this_04.r,"-- A. shooter: hit tick on the landed frame, once per shot, connected or not");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<CombatFeedback>__);
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_04,false,"A no CombatFeedback in the scene (play the core scene)",in_x3);
				return false;
			}
			pWStack_48._pistol_5__2 = 0x0;
			func_0x026009b8(&pWStack_48._pistol_5__2,0);
			pWVar26 = pWStack_48._pistol_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar26,null);
			if (bVar3) {
				Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_04,false,"A the pistol GunData is missing",in_x3);
				return false;
			}
			pWVar19 = pWStack_48.__8__1;
			pWVar11 = Wardraft_Combat_CombatSettings.Get();
			ppWVar27 = &pWVar19.S;
			*ppWVar27 = pWVar11;
			func_0x026009b8(ppWVar27);
			pWVar19 = pWStack_48.__8__1;
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Audio_SurfaceAudio.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar3) {
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Audio_SurfaceAudio.Get();
				pWVar17 = pWVar12.fleshImpact;
			}
			else {
				pWVar17 = 0x0;
			}
			ppWVar28 = &pWVar19.flesh;
			*ppWVar28 = pWVar17;
			func_0x026009b8(ppWVar28);
			pWVar19 = pWStack_48.__8__1;
			pWVar19.ticks = 0;
			pWVar19.tickFrame = -1;
			pWVar19.fleshFrame = -1;
			__this_01 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
			System_Action<object,_object>.ctor(__this_01,pWVar19, (longlong) Method_Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass25_0_<ShooterPart>b__0__, 0x0);
			pWStack_48._onPlayed_5__3 = __this_01;
			func_0x026009b8(&pWStack_48._onPlayed_5__3,__this_01);
			Wardraft_Audio_SfxPool.add_Played(pWStack_48._onPlayed_5__3);
			__this_02 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
			Wardraft_Dev_FakeCombatServer.ctor(__this_02);
			__this_02.OneWayLatency = 0.3;
			__this_04.server = __this_02;
			func_0x026009b8(&__this_04.server,__this_02);
			pWStack_48.__1__state = -3;
			pWVar13 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass25_1_TypeInfo);
			System_Object.ctor(pWVar13);
			pWStack_48.__8__2 = pWVar13;
			func_0x026009b8(&pWStack_48.__8__2,pWVar13);
			all = func_0x02600adc(int___TypeInfo,2);
			iVar4 = (int)all.Length;
			all[0] = 1;
			all[1] = 2;
			origin.z = 6000.0;
			origin.x = 6000.0;
			origin.y = 300.0;
			pWVar22 = Wardraft_Dev_HitSoundLocalSelfTest.MakeWorld(__this_04,"A",1,origin,all,true,in_x5);
			pWStack_48._A_5__4 = pWVar22;
			func_0x026009b8();
			origin_00.z = 6000.0;
			origin_00.x = 6100.0;
			origin_00.y = 300.0;
			pWVar22 = Wardraft_Dev_HitSoundLocalSelfTest.MakeWorld(__this_04,"B",2,origin_00,all,true,in_x5);
			pWStack_48._B_5__5 = pWVar22;
			func_0x026009b8();
			origin_01.z = 6000.0;
			origin_01.x = 6200.0;
			origin_01.y = 300.0;
			pWVar22 = Wardraft_Dev_HitSoundLocalSelfTest.MakeWorld(__this_04,"N",1,origin_01,all,false,in_x5);
			pWStack_48._N_5__6 = pWVar22;
			func_0x026009b8();
			pWVar13 = pWStack_48.__8__2;
			pWVar13.confirmFrame = -1;
			pWVar24 = pWStack_48._A_5__4.core;
			pSVar14 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
			System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar14,pWVar13, (longlong) Method_Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass25_1_<ShooterPart>b__1__, 0x0);
			Wardraft_Combat_CombatNetwork.add_HitConfirmed(pWVar24,pSVar14);
			pWVar24 = pWStack_48._N_5__6.core;
			pWVar13 = pWStack_48.__8__2;
			pSVar14 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
			System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar14,pWVar13, (longlong) Method_Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass25_1_<ShooterPart>b__2__, 0x0);
			Wardraft_Combat_CombatNetwork.add_HitConfirmed(pWVar24,pSVar14);
			pSVar20 = func_0x02600adc(string___TypeInfo,4);
			pSVar20[0] = "ONLINE (both connected; the victim's confirmation comes ~600 ms later)";
			func_0x026009b8();
			pSVar20[1] = "CODE SWITCH (shooter online, victim unreachable: no confirmation ever)";
			func_0x026009b8();
			pSVar20[2] = "NO SESSION (shooter not connected = offline)";
			func_0x026009b8();
			pSVar20[3] = "NO RUNNER (combat core without any transport)";
			func_0x026009b8();
			pWStack_48._names_5__7 = pSVar20;
			func_0x026009b8(&pWStack_48._names_5__7,pSVar20);
			iVar4 = 0;
			pWStack_48._c_5__8 = 0;
			ppWVar21 = &pWStack_48._A_5__4;
			goto code_r0x029dd704;
		case 1:
			pWVar19 = this.__8__1;
			this.__1__state = -3;
			if (pWVar19 == null) {
				ThrowNullReferenceException(auVar36._0_8_,uVar16);
			}
			pWVar19.ticks = 0;
			pWVar19.tickFrame = -1;
			pWVar19.fleshFrame = -1;
			if (this.__8__2 == null) {
				ThrowNullReferenceException(auVar36._0_8_,uVar16);
			}
			this.__8__2.confirmFrame = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar16 = extraout_x1;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar16 = extraout_x1_01;
			}
			pWVar2 = Wardraft_Combat_CombatNetwork_TypeInfo;
			pWStack_48._landedBefore_5__10 = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
			if (pWStack_48._victim_5__9 == null) {
				ThrowNullReferenceException(pWVar2,uVar16);
			}
			pWVar5 = pWStack_48._victim_5__9.hitboxes;
			if (pWVar5 == null) {
				ThrowNullReferenceException(0,uVar16);
			}
			Wardraft_Combat_PlayerHitboxes.Sync(pWVar5);
			pWVar5 = pWStack_48._victim_5__9.hitboxes;
			pUVar6 = UnityEngine_Component.get_transform(pWVar5);
			pUVar6 = UnityEngine_Transform.Find(pUVar6,"Hitboxes/HB_3");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar3) {
				__this_00 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<Collider>__);
				UnityEngine_Collider.get_bounds(&UStack_90,__this_00);
				fVar30 = UStack_90.m_Center.z;
				fVar33 = UStack_90.m_Center.x;
				fVar34 = UStack_90.m_Center.y;
			}
			else {
				pUVar6 = UnityEngine_Component.get_transform(pWStack_48._victim_5__9);
				UVar35 = UnityEngine_Transform.get_position(pUVar6);
				pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar31 = (pUVar18.upVector).x;
				uVar32 = (pUVar18.upVector).y;
				fVar33 = UVar35.x + (float)uVar31 * 0.2;
				fVar34 = UVar35.y + (float)uVar32 * 0.2;
				fVar30 = UVar35.z + (pUVar18.upVector).z * 0.2;
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			iVar4 = UnityEngine_Time.get_frameCount();
			pWStack_48._fired_5__11 = iVar4;
			pWVar26 = pWStack_48._pistol_5__2;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar35.z = fVar30 + -2.5;
			direction.z = fVar30 - UVar35.z;
			UVar35.x = fVar33 + 0.0;
			direction.x = fVar33 - UVar35.x;
			UVar35.y = fVar34 + 0.05;
			direction.y = fVar34 - (fVar34 + 0.05);
			Wardraft_Weapons_Gun.FireTestBullet(pWVar26,UVar35,direction,0);
			fVar30 = UnityEngine_Time.get_time();
			pWStack_48._t0_5__12 = fVar30;
			break;
		case 2:
			this.__1__state = -3;
			break;
		case 3:
			this.__1__state = -3;
			goto code_r0x029dcce0;
		}
		fVar30 = UnityEngine_Time.get_time();
		if (fVar30 - pWStack_48._t0_5__12 < 1.1) {
			pWStack_48.__2__current = 0x0;
			func_0x026009b8(&pWStack_48.__2__current,0);
			iVar4 = 2;
		code_r0x029dcd24:
			pWStack_48.__1__state = iVar4;
			return true;
		}
		if (pWStack_48._c_5__8 == 0) {
			fVar30 = UnityEngine_Time.get_time();
			pWStack_48._t1_5__13 = fVar30;
			this = pWStack_48;
		code_r0x029dcce0:
			if ((this.__8__2.confirmFrame < 0) && (fVar30 = UnityEngine_Time.get_time(), fVar30 - pWStack_48._t1_5__13 < 3.0)) {
				pWStack_48.__2__current = 0x0;
				func_0x026009b8(&pWStack_48.__2__current,0);
				iVar4 = 3;
				goto code_r0x029dcd24;
			}
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
		uStack_68 = CONCAT44(iVar4,(undefined4)uStack_68);
		iVar1 = pWStack_48._landedBefore_5__10;
		if (iVar4 == iVar1) {
		code_r0x029dcdbc:
			bVar3 = false;
		}
		else {
			pWVar19 = pWStack_48.__8__1;
			if (pWVar19.tickFrame != iVar4) goto code_r0x029dcdbc;
			bVar3 = pWVar19.ticks == 1;
		}
		args = func_0x02600adc(object___TypeInfo,6);
		UStack_90.m_Center.x = (float)(pWStack_48._c_5__8 + 1);
		pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_90);
		args[0] = pIVar7;
		func_0x026009b8(args.m_Items,pIVar7);
		pSVar20 = pWStack_48._names_5__7;
		pSVar29 = pSVar20[pWStack_48._c_5__8];
		args[1] = pSVar29;
		func_0x026009b8(args.m_Items + 1,pSVar29);
		pSVar10 = "A{0} {1}: landed frame {2} (fired {3}), tick frame {4}, ticks {5}";
		pSVar29 = "NONE";
		if (iVar4 != iVar1) {
			pSVar29 = System_Int32.ToString((int)&uStack_68 + 4);
		}
		args[2] = pSVar29;
		func_0x026009b8(args.m_Items + 2,pSVar29);
		UStack_90.m_Center.x = (float)pWStack_48._fired_5__11;
		pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_90);
		args[3] = pIVar7;
		func_0x026009b8(args.m_Items + 3,pIVar7);
		iStack_94 = pWStack_48.__8__1.tickFrame;
		pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_94);
		args[4] = pIVar7;
		func_0x026009b8(args.m_Items + 4,pIVar7);
		iStack_98 = pWStack_48.__8__1.ticks;
		pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_98);
		args[5] = pIVar7;
		func_0x026009b8(args.m_Items + 5,pIVar7);
		pSVar29 = System_String.Format(pSVar10,args);
		Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_04,bVar3,pSVar29,in_x3);
		if (iVar4 == iVar1) {
			bVar3 = false;
		}
		else {
			bVar3 = pWStack_48.__8__1.fleshFrame == uStack_68._4_4_;
		}
		UStack_90.m_Center.x = (float)(pWStack_48._c_5__8 + 1);
		pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_90);
		iStack_94 = pWStack_48.__8__1.fleshFrame;
		pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_94);
		method_01 = 0x0;
		pSVar29 = System_String.Format("A{0} flesh impact at the hit point on the landed frame ({1})",pIVar7,pIVar9);
		Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_04,bVar3,pSVar29,method_01);
		iVar4 = pWStack_48._c_5__8;
		if (iVar4 == 0) {
			iVar4 = pWStack_48.__8__1.ticks;
			UStack_90.m_Center.x = 1.4013e-45;
			pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_90);
			pSVar29 = "A{0} one tick only after waiting for the victim's confirmation ({1}, ticks {2})";
			iVar1 = pWStack_48.__8__2.confirmFrame;
			pSVar10 = "not delivered by the fake world";
			if (0 < iVar1) {
				UStack_90.m_Center.x = (float)(iVar1 - uStack_68._4_4_);
				pIVar9 = func_0x02600b74(int_TypeInfo,&UStack_90);
				pSVar10 = System_String.Format("came {0} frames later",pIVar9);
			}
			UStack_90.m_Center.x = (float)pWStack_48.__8__1.ticks;
			pIVar9 = func_0x02600b74(int_TypeInfo,&UStack_90);
			pSVar29 = System_String.Format(pSVar29,pIVar7,pSVar10,pIVar9);
			Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_04,iVar4 == 1,pSVar29,pIVar9);
			iVar4 = pWStack_48._c_5__8;
		}
		if (1 < iVar4) {
			UStack_90.m_Center.x = (float)(iVar4 + 1);
			pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_90);
			pSVar29 = "A{0} offline confirmation on frame {1} (no second tick: ticks {2})";
			iVar4 = pWStack_48.__8__2.confirmFrame;
			pSVar10 = "-";
			if (0 < iVar4) {
				uStack_68 = CONCAT44(uStack_68._4_4_,iVar4 - uStack_68._4_4_);
				pSVar10 = System_Int32.ToString((int)&uStack_68,"+0");
			}
			UStack_90.m_Center.x = (float)pWStack_48.__8__1.ticks;
			pIVar9 = func_0x02600b74(int_TypeInfo,&UStack_90);
			pSVar29 = System_String.Format(pSVar29,pIVar7,pSVar10,pIVar9);
			Wardraft_Dev_HitSoundLocalSelfTest.Note(__this_04,pSVar29,pSVar10);
		}
		pWStack_48._victim_5__9 = 0x0;
		func_0x026009b8(&pWStack_48._victim_5__9,0);
		uStack_68 = CONCAT44(uStack_68._4_4_,pWStack_48._c_5__8);
		iVar4 = pWStack_48._c_5__8 + 1;
		pWStack_48._c_5__8 = iVar4;
		if (3 < iVar4) {
			pWStack_48.__8__2 = 0x0;
			func_0x026009b8(&pWStack_48.__8__2,0);
			pWStack_48._A_5__4 = 0x0;
			func_0x026009b8(&pWStack_48._A_5__4,0);
			pWStack_48._B_5__5 = 0x0;
			func_0x026009b8(&pWStack_48._B_5__5,0);
			pWStack_48._N_5__6 = 0x0;
			func_0x026009b8(&pWStack_48._N_5__6,0);
			pWStack_48._names_5__7 = 0x0;
			func_0x026009b8(&pWStack_48._names_5__7,0);
			Wardraft_Dev_HitSoundLocalSelfTest_<ShooterPart>d__25.<>m__Finally1(pWStack_48,method_00);
			return false;
		}
		ppWVar21 = &pWStack_48._N_5__6;
		if (iVar4 != 3) {
			ppWVar21 = &pWStack_48._A_5__4;
		}
		code_r0x029dd704:
		pWVar23 = pWStack_48._A_5__4.client;
		pWVar25 = *ppWVar21;
		pWVar23.Connected = iVar4 != 2;
		pWVar22 = pWStack_48._B_5__5;
		pWVar22.client.Connected = iVar4 == 0;
		Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22.core,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
		__this_03 = pWVar25.models;
		pWVar15 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_03,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
		pWStack_48._victim_5__9 = pWVar15;
		func_0x026009b8();
		Wardraft_Combat_PlayerCombatState.Respawn(pWStack_48._victim_5__9,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
		pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
		UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
		pWStack_48.__2__current = pIVar7;
		func_0x026009b8(&pWStack_48.__2__current,pIVar7);
		pWStack_48.__1__state = 1;
		return true;
	}

	private void <>m__Finally1()
	{
		int length;
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_List_HitSoundLocalSelfTest_W__o *pSVar3;
		Wardraft_Dev_HitSoundLocalSelfTest_o *pWVar4;
		UnityEngine_Object_o *pUVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		pWVar4 = this.__4__this;
		this.__1__state = -1;
		Wardraft_Audio_SfxPool.remove_Played(this._onPlayed_5__3);
		if ((pWVar4 != null) && (pWVar4.worlds != null)) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,pWVar4.worlds,  Method_System_Collections_Generic_List<HitSoundLocalSelfTest_W>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_MoveNext__);
				pIVar1 = SStack_60._current;
				if (!bVar2) break;
				pUVar5 = SStack_60._current[3].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					pUVar5 =  UnityEngine_Component.get_gameObject(pIVar1[3].monitor);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar5);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_Dispose__);
			pSVar3 = pWVar4.worlds;
			if (pSVar3 != null) {
				length = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				pWVar4.server = 0x0;
				func_0x026009b8(&pWVar4.server,0);
				return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSoundLocalSelfTest_<ShooterPart>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSoundLocalSelfTest.<TapPart>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1105
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSoundLocalSelfTest <>4__this; // 0x20
	private HitSoundLocalSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x28
	private Player <loco>5__2; // 0x30
	private HandTapSounds <net>5__3; // 0x38
	private NetworkDemoDriver <demo>5__4; // 0x40
	private bool <demoWas>5__5; // 0x48
	private Transform <left>5__6; // 0x50
	private Transform <right>5__7; // 0x58
	private Behaviour[] <tracking>5__8; // 0x60
	private bool[] <trackingWas>5__9; // 0x68
	private Vector3 <oldL>5__10; // 0x70
	private Vector3 <oldR>5__11; // 0x7C
	private Quaternion <oldLr>5__12; // 0x88
	private Quaternion <oldRr>5__13; // 0x98
	private bool <netWasEnabled>5__14; // 0xA8
	private bool <netMutedWas>5__15; // 0xA9
	private Action<bool, float> <onContact>5__16; // 0xB0
	private int <pass>5__17; // 0xB8
	private bool <gap>5__18; // 0xBC
	private int <tapsR>5__19; // 0xC0
	private int <fbTaps>5__20; // 0xC4
	private int <seen>5__21; // 0xC8
	private int <i>5__22; // 0xCC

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
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Behaviour_array *pUVar3;
		System_Boolean_array *pSVar4;
		System_Action_bool__float__o *value;
		Wardraft_Player_HandTapSounds_o *x;
		UnityEngine_Object_o *x_00;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar5;
		ulong uVar6;

		if ((3 < this.__1__state - 1U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		value = this._onContact_5__16;
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		Wardraft_Player_HandTapSounds.remove_LocalHandContact(value);
		x = this._net_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this._net_5__3 == null) goto LAB_029df550;
			UnityEngine_Behaviour.set_enabled(this._net_5__3,this._netWasEnabled_5__14);
			if (this._net_5__3 == null) goto LAB_029df550;
			this._net_5__3._Muted_k__BackingField = this._netMutedWas_5__15;
		}
		if (this._left_5__6 != null) {
			UnityEngine_Transform.set_localPosition(this._left_5__6,this._oldL_5__10);
			if (this._right_5__7 != null) {
				UnityEngine_Transform.set_localPosition(this._right_5__7,this._oldR_5__11);
				if (this._left_5__6 != null) {
					UnityEngine_Transform.set_localRotation(this._left_5__6,this._oldLr_5__12);
					if (this._right_5__7 != null) {
						UnityEngine_Transform.set_localRotation(this._right_5__7,this._oldRr_5__13);
						pUVar3 = this._tracking_5__8;
						if (pUVar3 != null) {
							uVar6 = 0;
							do {
								uVar1 = (uint)pUVar3.Length;
								if ((long)(int)uVar1 <= (long)uVar6) {
									pWVar5 = this._demo_5__4;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
									if (!bVar2) {
										return;
									}
									pWVar5 = this._demo_5__4;
									if (pWVar5 != null) {
										bVar2 = this._demoWas_5__5;
										if (pcRam0000000005e1ad28 == (code *)0x0) {
											pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
										}
										(*pcRam0000000005e1ad28)(pWVar5,bVar2 & 1);
										return;
									}
									break;
								}
								if (uVar1 <= uVar6) goto LAB_029df554;
								x_00 = pUVar3[uVar6];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
								if (bVar2) {
									pUVar3 = this._tracking_5__8;
									if (pUVar3 == null) break;
									if ((uint)pUVar3.Length <= uVar6) {
		LAB_029df554:
										ThrowIndexOutOfRangeException();
									}
									pSVar4 = this._trackingWas_5__9;
									if (pSVar4 == null) break;
									if ((uint)pSVar4.Length <= uVar6) goto LAB_029df554;
									if (pUVar3[uVar6] == null) break;
									UnityEngine_Behaviour.set_enabled(pUVar3[uVar6],pSVar4[uVar6]);
								}
								pUVar3 = this._tracking_5__8;
								uVar6 = uVar6 + 1;
							} while (pUVar3 != null);
						}
					}
				}
			}
		}
		LAB_029df550:
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Dev_HitSoundLocalSelfTest___c__DisplayClass26_0_o *pWVar7;
		System_Object_array *pSVar8;
		long lVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		UnityEngine_Object_o *pUVar12;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar13;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Behaviour_array *pUVar14;
		UnityEngine_Behaviour_o *pUVar15;
		System_Boolean_array *pSVar16;
		System_Action_bool__float__o *pSVar17;
		undefined8 uVar18;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		ulong uVar21;
		Wardraft_Dev_HitSoundLocalSelfTest_o *__this_01;
		Wardraft_Dev_HitSoundLocalSelfTest__TapPart_d__26_o *pWVar22;
		Wardraft_Player_HandTapSounds_o *pWVar23;
		UnityEngine_Transform_o *pUVar24;
		System_String_o *pSVar25;
		ulong uVar26;
		uint uVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar33;
		int iStack_ac;
		int iStack_a8;
		uint auStack_a4 [3];
		Wardraft_Dev_HitSoundLocalSelfTest__TapPart_d__26_o **ppWStack_98;
		Wardraft_Dev_HitSoundLocalSelfTest__TapPart_d__26_o *pWStack_58;

		pWStack_58 = this;
		ppWStack_98 = &pWStack_58;
		auStack_a4[1] = 0;
		auStack_a4[2] = 0;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar7 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass26_0_TypeInfo);
			System_Object.ctor(pWVar7);
			pWStack_58.__8__1 = pWVar7;
			func_0x026009b8(&pWStack_58.__8__1,pWVar7);
			System_Text_StringBuilder.AppendLine(__this_01.r,"-- B. hand taps: our networked model drives them; without it (code-join gap) the session-free driver does");
			pWStack_58._loco_5__2 = GorillaLocomotion_Player._instance;
			func_0x026009b8();
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar23,null);
			Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_01,bVar5,"B the session-free local tap driver exists ([LocalHandTaps])",in_x3);
			bVar5 = UnityEngine_Object.op_Equality(pWStack_58._loco_5__2,null);
			if (bVar5) {
		code_r0x029de164:
				Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_01,false,"B needs the gtag rig",in_x3);
				return false;
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar23,null);
			if (bVar5) goto code_r0x029de164;
			pWStack_58._net_5__3 = 0x0;
			func_0x026009b8(&pWStack_58._net_5__3,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
			uVar4 = (uint)pSVar8.Length;
			if (0 < (int)uVar4) {
				uVar27 = 0;
				do {
					pWVar23 = pSVar8[(int)uVar27];
					pUVar12 =  UnityEngine_Component.GetComponent<object>(pWVar23,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar12,null);
					if (bVar5) {
						if (*(char *)((long)&pUVar12[2].monitor + 4) != '\0') {
							pWStack_58._net_5__3 = pWVar23;
							func_0x026009b8(&pWStack_58._net_5__3,pWVar23);
						}
					}
					uVar4 = (uint)pSVar8.Length;
					uVar27 = uVar27 + 1;
				} while ((int)uVar27 < (int)uVar4);
			}
			pWVar23 = pWStack_58._net_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar23,null);
			pSVar25 = "networked local model: ";
			pSVar11 = "none";
			if (bVar5) {
				pSVar11 = UnityEngine_Object.get_name(pWStack_58._net_5__3);
			}
			method_01 = 0x0;
			pSVar25 = System_String.Concat(pSVar25,pSVar11);
			Wardraft_Dev_HitSoundLocalSelfTest.Note(__this_01,pSVar25,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			pWStack_58._demo_5__4 = pWVar13;
			func_0x026009b8();
			bVar5 = UnityEngine_Object.op_Inequality(pWStack_58._demo_5__4,null);
			pWVar22 = pWStack_58;
			if (bVar5) {
				bVar5 = UnityEngine_Behaviour.get_enabled(pWStack_58._demo_5__4);
			}
			else {
				bVar5 = false;
			}
			pWVar22._demoWas_5__5 = bVar5;
			pWVar13 = pWStack_58._demo_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar5) {
				UnityEngine_Behaviour.set_enabled(pWStack_58._demo_5__4,false);
			}
			pWStack_58._left_5__6 = pWStack_58._loco_5__2.leftHandTransform;
			func_0x026009b8();
			pWStack_58._right_5__7 = pWStack_58._loco_5__2.rightHandTransform;
			func_0x026009b8();
			__this_00 = pWStack_58._loco_5__2.headCollider;
			pUVar24 = UnityEngine_Component.get_transform(__this_00);
			pUVar14 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
			pUVar15 =  FUN_05461088(pWStack_58._left_5__6,"XRController",0);
			if (pUVar15 == null) {
		code_r0x029de9b0:
				pUVar15 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar15.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar9 = func_0x02600b70(pUVar15,(((pUVar14.obj).klass)._1).element_class), lVar9 == 0))
				{
					uVar18 = func_0x02600cac();
					FUN_02600b5c(uVar18,0);
				}
				if ((byte)pUVar15.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029de9b0;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar15 = 0x0;
				}
			}
			pUVar14[0] = pUVar15;
			func_0x026009b8();
			pUVar15 =  FUN_05461088(pWStack_58._right_5__7,"XRController",0);
			if (pUVar15 == null) {
		code_r0x029dea58:
				pUVar15 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar15.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar9 = func_0x02600b70(pUVar15,(((pUVar14.obj).klass)._1).element_class), lVar9 == 0))
				{
					uVar18 = func_0x02600cac();
					FUN_02600b5c(uVar18,0);
				}
				if ((byte)pUVar15.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029dea58;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar15 = 0x0;
				}
			}
			pUVar14[1] = pUVar15;
			func_0x026009b8();
			pUVar15 = FUN_05461088(pUVar24,"TrackedPoseDriver",0);
			if (pUVar15 == null) {
		code_r0x029deb08:
				pUVar15 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar15.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar9 = func_0x02600b70(pUVar15,(((pUVar14.obj).klass)._1).element_class), lVar9 == 0))
				{
					uVar18 = func_0x02600cac();
					FUN_02600b5c(uVar18,0);
				}
				if ((byte)pUVar15.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029deb08;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar15.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar15 = 0x0;
				}
			}
			pUVar14[2] = pUVar15;
			func_0x026009b8();
			pWStack_58._tracking_5__8 = pUVar14;
			func_0x026009b8(&pWStack_58._tracking_5__8,pUVar14);
			pSVar16 =  func_0x02600adc(bool_.TypeInfo,(int)pWStack_58._tracking_5__8.Length);
			pWStack_58._trackingWas_5__9 = pSVar16;
			func_0x026009b8();
			pUVar14 = pWStack_58._tracking_5__8;
			if (pUVar14 == null) {
		code_r0x029def98:
				ThrowNullReferenceException();
			}
			if (0 < (int)pUVar14.Length) {
				uVar26 = 0;
				uVar21 = pUVar14.Length & 0xffffffff;
				do {
					pUVar12 = pUVar14[uVar26];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar12,null);
					if (bVar5) {
						pUVar14 = pWStack_58._tracking_5__8;
						pSVar16 = pWStack_58._trackingWas_5__9;
						bVar5 = UnityEngine_Behaviour.get_enabled(pUVar14[uVar26]);
						pSVar16[uVar26] = bVar5;
						pUVar14 = pWStack_58._tracking_5__8;
						UnityEngine_Behaviour.set_enabled(pUVar14[uVar26],false);
					}
					pUVar14 = pWStack_58._tracking_5__8;
					if (pUVar14 == null) goto code_r0x029def98;
					uVar4 = (uint)pUVar14.Length;
					uVar21 = (ulong)uVar4;
					uVar26 = uVar26 + 1;
				} while ((long)uVar26 < (long)(int)uVar4);
			}
			UVar32 = UnityEngine_Transform.get_localPosition(pWStack_58._left_5__6);
			pUVar24 = pWStack_58._right_5__7;
			(pWStack_58._oldL_5__10).x = UVar32.x;
			(pWStack_58._oldL_5__10).y = UVar32.y;
			(pWStack_58._oldL_5__10).z = UVar32.z;
			UVar32 = UnityEngine_Transform.get_localPosition(pUVar24);
			pUVar24 = pWStack_58._left_5__6;
			(pWStack_58._oldR_5__11).x = UVar32.x;
			(pWStack_58._oldR_5__11).y = UVar32.y;
			(pWStack_58._oldR_5__11).z = UVar32.z;
			UVar33 = UnityEngine_Transform.get_localRotation(pUVar24);
			pUVar24 = pWStack_58._right_5__7;
			(pWStack_58._oldLr_5__12).x = UVar33.x;
			(pWStack_58._oldLr_5__12).y = UVar33.y;
			(pWStack_58._oldLr_5__12).z = UVar33.z;
			(pWStack_58._oldLr_5__12).w = UVar33.w;
			UVar33 = UnityEngine_Transform.get_localRotation(pUVar24);
			(pWStack_58._oldRr_5__13).x = UVar33.x;
			(pWStack_58._oldRr_5__13).y = UVar33.y;
			(pWStack_58._oldRr_5__13).z = UVar33.z;
			(pWStack_58._oldRr_5__13).w = UVar33.w;
			pWVar23 = pWStack_58._net_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar23,null);
			pWVar22 = pWStack_58;
			if (bVar5) {
				bVar5 = UnityEngine_Behaviour.get_enabled(pWStack_58._net_5__3);
			}
			else {
				bVar5 = false;
			}
			pWVar22._netWasEnabled_5__14 = bVar5;
			pWVar23 = pWStack_58._net_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar23,null);
			if (bVar5) {
				bVar5 = pWStack_58._net_5__3._Muted_k__BackingField;
			}
			else {
				bVar5 = false;
			}
			pWVar7 = pWStack_58.__8__1;
			pWStack_58._netMutedWas_5__15 = bVar5;
			pWVar7.contactFrame = -1;
			pSVar17 = func_0x02600c80(System_Action<bool,_float>_TypeInfo);
			FUN_0443ab14(pSVar17,pWVar7, Method_Wardraft_Dev_HitSoundLocalSelfTest_<>c__DisplayClass26_0_<TapPart>b__0__,0);
			pWStack_58._onContact_5__16 = pSVar17;
			func_0x026009b8(&pWStack_58._onContact_5__16,pSVar17);
			pSVar17 = pWStack_58._onContact_5__16;
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_HandTapSounds.add_LocalHandContact(pSVar17);
			pWStack_58.__1__state = -3;
			pWStack_58._pass_5__17 = 0;
			break;
		case 1:
			this.__1__state = -3;
			this.__8__1.contactFrame = -1;
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
				this = pWStack_58;
			}
			pWVar19 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
			this._tapsR_5__19 = pWVar19.LocalRightTaps;
			iVar6 = pWVar19.FallbackTaps;
			this._seen_5__21 = -1;
			this._i_5__22 = 0;
			this._fbTaps_5__20 = iVar6;
		code_r0x029de2c0:
			if (this._seen_5__21 < 0) {
				pUVar24 = this._right_5__7;
				UVar32 = UnityEngine_Transform.get_localPosition(pUVar24);
				pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar29 = (pUVar20.downVector).x;
				fVar30 = (pUVar20.downVector).y;
				fVar31 = (pUVar20.downVector).z;
				fVar28 = UnityEngine_Time.get_deltaTime();
				value.x = UVar32.x + fVar29 * 1.6 * fVar28;
				value.y = UVar32.y + fVar30 * 1.6 * fVar28;
				value.z = UVar32.z + fVar31 * 1.6 * fVar28;
				UnityEngine_Transform.set_localPosition(pUVar24,value);
				pWStack_58.__2__current = 0x0;
				func_0x026009b8(&pWStack_58.__2__current,0);
				iVar6 = 2;
				goto code_r0x029de6b0;
			}
			goto code_r0x029de2c8;
		case 2:
			this.__1__state = -3;
			if (this._loco_5__2.wasRightHandTouching != false) {
				iVar6 = UnityEngine_Time.get_frameCount();
				pWStack_58._seen_5__21 = iVar6;
				this = pWStack_58;
			}
			iVar6 = this._i_5__22 + 1;
			this._i_5__22 = iVar6;
			if (iVar6 < 300) goto code_r0x029de2c0;
		code_r0x029de2c8:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 3;
		code_r0x029de6b0:
			pWStack_58.__1__state = iVar6;
			return true;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -3;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 4;
			goto code_r0x029de6b0;
		case 4:
			this.__1__state = -3;
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
				this = pWStack_58;
			}
			iVar6 = this._fbTaps_5__20;
			iVar2 = Wardraft_Player_HandTapSounds.FallbackTaps;
			ppSVar1 = &"B1 networked model present";
			if (this._gap_5__18 != false) {
				ppSVar1 = &"B2 NO networked model (code-join gap)";
			}
			pSVar25 = *ppSVar1;
			iVar3 = Wardraft_Player_HandTapSounds.LocalRightTaps - this._tapsR_5__19;
			if (this._seen_5__21 < 0) {
		code_r0x029de2e4:
				bVar5 = false;
			}
			else {
				if (this.__8__1.contactFrame != this._seen_5__21) goto code_r0x029de2e4;
				bVar5 = iVar3 == 1;
			}
			pSVar8 = func_0x02600adc(object___TypeInfo,4);
			pSVar8[0] = pSVar25;
			func_0x026009b8(pSVar8.m_Items,pSVar25);
			auStack_a4[0] = pWStack_58._seen_5__21;
			pIVar10 = func_0x02600b74(int_TypeInfo,auStack_a4);
			pSVar8[1] = pIVar10;
			func_0x026009b8(pSVar8.m_Items + 1,pIVar10);
			iStack_a8 = pWStack_58.__8__1.contactFrame;
			pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_a8);
			pSVar8[2] = pIVar10;
			func_0x026009b8(pSVar8.m_Items + 2,pIVar10);
			iStack_ac = iVar3;
			pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_ac);
			pSVar8[3] = pIVar10;
			func_0x026009b8(pSVar8.m_Items + 3,pIVar10);
			pSVar11 = System_String.Format("{0}: right-hand tap on the contact frame (contact {1}, tap decision {2}, taps +{3})",pSVar8);
			Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_01,bVar5,pSVar11,in_x3);
			uVar4 = iVar2 - iVar6;
			bVar5 = uVar4 == 0;
			if (pWStack_58._gap_5__18 != false) {
				bVar5 = uVar4 == 1;
			}
			pSVar8 = func_0x02600adc(object___TypeInfo,4);
			pSVar8[0] = pSVar25;
			func_0x026009b8(pSVar8.m_Items,pSVar25);
			pSVar25 = "{0}: played by the {1} (session-free taps +{2}, want {3}: no double)";
			ppSVar1 = &"networked model";
			if (pWStack_58._gap_5__18 != false) {
				ppSVar1 = &"session-free driver";
			}
			pSVar11 = *ppSVar1;
			pSVar8[1] = pSVar11;
			func_0x026009b8(pSVar8.m_Items + 1,pSVar11);
			auStack_a4[0] = uVar4;
			pIVar10 = func_0x02600b74(int_TypeInfo,auStack_a4);
			pSVar8[2] = pIVar10;
			func_0x026009b8(pSVar8.m_Items + 2,pIVar10);
			auStack_a4[0] = (uint)pWStack_58._gap_5__18;
			pIVar10 = func_0x02600b74(int_TypeInfo,auStack_a4);
			pSVar8[3] = pIVar10;
			func_0x026009b8(pSVar8.m_Items + 3,pIVar10);
			pSVar25 = System_String.Format(pSVar25,pSVar8);
			Wardraft_Dev_HitSoundLocalSelfTest.Check(__this_01,bVar5,pSVar25,in_x3);
			iVar2 = pWStack_58._pass_5__17;
			iVar6 = iVar2 + 1;
			pWStack_58._pass_5__17 = iVar6;
			if (1 < iVar6) {
				Wardraft_Dev_HitSoundLocalSelfTest_<TapPart>d__26.<>m__Finally1(pWStack_58,method_00);
				return false;
			}
			if (iVar2 == 0) {
				bVar5 = true;
				pWVar22 = pWStack_58;
				goto code_r0x029dee24;
			}
		}
		pWVar22 = pWStack_58;
		pWVar23 = pWStack_58._net_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pWVar23,null);
		code_r0x029dee24:
		pWVar22._gap_5__18 = bVar5;
		pWVar23 = pWStack_58._net_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar23,null);
		if (bVar5) {
			pWVar23 = pWStack_58._net_5__3;
			pWVar23._Muted_k__BackingField = false;
			UnityEngine_Behaviour.set_enabled(pWVar23,pWStack_58._gap_5__18 == false);
		}
		UVar32.z = 0.2;
		UVar32.x = -0.3;
		UVar32.y = 0.2;
		UnityEngine_Transform.set_localPosition(pWStack_58._left_5__6,UVar32);
		value_00.z = 0.2;
		value_00.x = 0.3;
		value_00.y = 0.2;
		UnityEngine_Transform.set_localPosition(pWStack_58._right_5__7,value_00);
		pUVar24 = pWStack_58._left_5__6;
		UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbfc90fdb) << 0x40));
		if (pUVar24 != null) {
			UnityEngine_Transform.set_localRotation(pUVar24,UVar33);
			pUVar24 = pWStack_58._right_5__7;
			UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
			if (pUVar24 != null) {
				UnityEngine_Transform.set_localRotation(pUVar24,UVar33);
				pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar10,0.5);
				pWStack_58.__2__current = pIVar10;
				func_0x026009b8(&pWStack_58.__2__current,pIVar10);
				pWStack_58.__1__state = 1;
				return true;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void <>m__Finally1()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Behaviour_array *pUVar3;
		System_Boolean_array *pSVar4;
		System_Action_bool__float__o *value;
		Wardraft_Player_HandTapSounds_o *x;
		UnityEngine_Object_o *x_00;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar5;
		ulong uVar6;

		this.__1__state = -1;
		value = this._onContact_5__16;
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		Wardraft_Player_HandTapSounds.remove_LocalHandContact(value);
		x = this._net_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this._net_5__3 == null) goto LAB_029df550;
			UnityEngine_Behaviour.set_enabled(this._net_5__3,this._netWasEnabled_5__14);
			if (this._net_5__3 == null) goto LAB_029df550;
			this._net_5__3._Muted_k__BackingField = this._netMutedWas_5__15;
		}
		if (this._left_5__6 != null) {
			UnityEngine_Transform.set_localPosition(this._left_5__6,this._oldL_5__10);
			if (this._right_5__7 != null) {
				UnityEngine_Transform.set_localPosition(this._right_5__7,this._oldR_5__11);
				if (this._left_5__6 != null) {
					UnityEngine_Transform.set_localRotation(this._left_5__6,this._oldLr_5__12);
					if (this._right_5__7 != null) {
						UnityEngine_Transform.set_localRotation(this._right_5__7,this._oldRr_5__13);
						pUVar3 = this._tracking_5__8;
						if (pUVar3 != null) {
							uVar6 = 0;
							do {
								uVar1 = (uint)pUVar3.Length;
								if ((long)(int)uVar1 <= (long)uVar6) {
									pWVar5 = this._demo_5__4;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
									if (!bVar2) {
										return;
									}
									pWVar5 = this._demo_5__4;
									if (pWVar5 != null) {
										bVar2 = this._demoWas_5__5;
										if (pcRam0000000005e1ad28 == (code *)0x0) {
											pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
										}
										(*pcRam0000000005e1ad28)(pWVar5,bVar2 & 1);
										return;
									}
									break;
								}
								if (uVar1 <= uVar6) goto LAB_029df554;
								x_00 = pUVar3[uVar6];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
								if (bVar2) {
									pUVar3 = this._tracking_5__8;
									if (pUVar3 == null) break;
									if ((uint)pUVar3.Length <= uVar6) {
		LAB_029df554:
										ThrowIndexOutOfRangeException();
									}
									pSVar4 = this._trackingWas_5__9;
									if (pSVar4 == null) break;
									if ((uint)pSVar4.Length <= uVar6) goto LAB_029df554;
									if (pUVar3[uVar6] == null) break;
									UnityEngine_Behaviour.set_enabled(pUVar3[uVar6],pSVar4[uVar6]);
								}
								pUVar3 = this._tracking_5__8;
								uVar6 = uVar6 + 1;
							} while (pUVar3 != null);
						}
					}
				}
			}
		}
		LAB_029df550:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSoundLocalSelfTest_<TapPart>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSoundLocalSelfTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1106
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSoundLocalSelfTest <>4__this; // 0x20
	private Func<bool> <oldBlock>5__2; // 0x28
	private float <until>5__3; // 0x30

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
		System_Func_bool__o **ppSVar2;
		System_Collections_IEnumerator_o *pSVar3;
		System_String_o *pSVar4;
		Il2CppObject *arg1;
		Il2CppObject *pIVar5;
		System_String_o *str1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		int iVar6;
		int *piVar7;
		Wardraft_Dev_HitSoundLocalSelfTest_o *__this_00;
		System_Func_bool__o *pSVar8;
		System_Text_StringBuilder_o *pSVar9;
		float fVar10;
		int iStack_3c;
		float fStack_38;
		undefined1 auStack_34 [4];

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HitSoundLocalSelfTest._Running_k__BackingField = true;
			if (__this_00 == null) goto code_r0x029dfcbc;
			__this_00.fails = 0;
			pSVar9 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar9,"=== v58 C2: hit sounds never depend on a room (shooter tick + hand taps) ===\n");
			__this_00.r = pSVar9;
			func_0x026009b8(&__this_00.r,pSVar9);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._oldBlock_5__2 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
			func_0x026009b8(&this._oldBlock_5__2);
			fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__3 = fVar10 + 40.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			pSVar8 = this._oldBlock_5__2;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			ppSVar2 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
			*ppSVar2 = pSVar8;
			func_0x026009b8(ppSVar2,pSVar8);
			if (__this_00 == null) goto code_r0x029dfcbc;
			pSVar3 = Wardraft_Dev_HitSoundLocalSelfTest.TapPart(__this_00,method_00);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar6 = 3;
			goto code_r0x029dfa38;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				piVar7 = &__this_00.fails;
				iVar6 = *piVar7;
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
					method = extraout_x1_02;
				}
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
				}
				Wardraft_Dev_HitSoundLocalSelfTest._Failures_k__BackingField = iVar6;
				pSVar9 = __this_00.r;
				pSVar4 = "ALL PASSED";
				if (__this_00.fails != 0) {
					pSVar4 = System_Int32.ToString((int)piVar7);
					pSVar4 = System_String.Concat(pSVar4," FAILED");
				}
				if (pSVar9 != null) {
					System_Text_StringBuilder.AppendLine(pSVar9,pSVar4);
					pSVar9 = __this_00.r;
					if (pSVar9 != null) {
						pSVar4 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField = pSVar4;
						func_0x026009b8(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo.static_fields,pSVar4);
						System_IO_Directory.CreateDirectory("Logs");
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText("Logs/hitsound_local.txt", Wardraft_Dev_HitSoundLocalSelfTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 = Wardraft_Dev_HitSoundLocalSelfTest. _LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar4);
						pSVar4 = "[HitSoundLocal] ";
						str1 = "PASS";
						if (*piVar7 != 0) {
							iStack_3c = *piVar7;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_3c);
							str1 = System_String.Format("FAIL ({0})",pIVar5);
						}
						pSVar4 = System_String.Concat(pSVar4,str1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar4);
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo);
						}
						Wardraft_Dev_HitSoundLocalSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			goto code_r0x029dfcbc;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
		if ((!bVar1) || (fVar10 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__3 <= fVar10)) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_34[0] = Wardraft_Loading_PlayerReady.get_Frozen();
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_34);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_38 = Wardraft_CargoPlane_TabletSettings.loadGate;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_38);
			pSVar4 = System_String.Format("loading frozen: {0}, load gate {1:F2}",pIVar5,arg1);
			if (__this_00 == null) {
		code_r0x029dfcbc:
				ThrowNullReferenceException();
			}
			Wardraft_Dev_HitSoundLocalSelfTest.Note(__this_00,pSVar4,arg1);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			pSVar3 = Wardraft_Dev_HitSoundLocalSelfTest.ShooterPart(__this_00,method_01);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar6 = 2;
		code_r0x029dfa38:
			this.__1__state = iVar6;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSoundLocalSelfTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HitSoundLocalSelfTest : MonoBehaviour // TypeDefIndex: 1107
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
	private readonly List<HitSoundLocalSelfTest.W> worlds; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSoundLocalSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundLocalSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundLocalSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundLocalSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundLocalSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		System_Text_StringBuilder_o *pSVar3;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		pSVar2 = System_String.Concat(*ppSVar1,what);
		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,pSVar2);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar3 = this.r;
			if (pSVar3 != null) {
				pSVar4 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField = pSVar4;
				func_0x026009b8(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo.static_fields,pSVar4);
				if (pSVar2 != null) {
					pSVar2 = System_String.Trim(pSVar2);
					pSVar2 = System_String.Concat("[HitSoundLocal] ",pSVar2);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					uVar6 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar6 = extraout_x1_00;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar10 = UnityEngine_Debug.s_Logger;
					lVar7 = *(long *)pUVar10;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
								goto LAB_05438b74;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar5)(pUVar10,3,pSVar2,puVar5[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Note(string what)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;
		System_Text_StringBuilder_o *pSVar8;

		pSVar8 = this.r;
		pSVar1 = System_String.Concat("        ",what);
		if (pSVar8 != null) {
			System_Text_StringBuilder.AppendLine(pSVar8,pSVar1);
			pSVar8 = this.r;
			if (pSVar8 != null) {
				pSVar1 =  (*(pSVar8.klass.vtable)._3_ToString.methodPtr) (pSVar8,(pSVar8.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField = pSVar1;
				func_0x026009b8(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo.static_fields,pSVar1);
				pSVar1 = System_String.Concat("[HitSoundLocal] ",what);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar3 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar3 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar7 = UnityEngine_Debug.s_Logger;
				lVar4 = *(long *)pUVar7;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar2)(pUVar7,3,pSVar1,puVar2[1]);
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

		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HitSoundLocalSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_HitSoundLocalSelfTest.Test(this,method);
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
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if (this.server != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.server);
		}
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.worlds,  Method_System_Collections_Generic_List<HitSoundLocalSelfTest_W>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HitSoundLocalSelfTest_W>_Dispose__);
					return;
				}
				if (SStack_60._current == null) break;
				if (SStack_60._current[2].monitor != (void *)0x0) {
					Wardraft_Combat_CombatNetwork.Tick(SStack_60._current[3].klass);
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private PlayerCombatState MakeModel(HitSoundLocalSelfTest.W w, int actor, bool local)
	{
		uint uVar1;
		byte bVar2;
		Il2CppType *handle;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		Il2CppObject *pIVar5;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar6;
		System_Object_array *pSVar7;
		System_Type_o *pSVar8;
		Il2CppClass *pIVar9;
		void *pvVar10;
		System_Reflection_FieldInfo_o *__this_00;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		ulong uVar11;
		System_String_o *pSVar12;
		UnityEngine_Object_o *pUVar13;
		ulong uVar14;
		UnityEngine_Vector3_o value_00;
		int iStack_80;
		int iStack_7c;
		Wardraft_Dev_HitSoundLocalSelfTest_W_o *pWStack_78;
		UnityEngine_Object_o *pUStack_70;
		int iStack_64;

		iStack_64 = actor;
		pUStack_70 = 0x0;
		pWStack_78 = w;
		func_0x026009b8(&pWStack_78,w);
		pUVar4 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (pWStack_78 != null) {
			pSVar12 = pWStack_78.name;
			iStack_7c = actor;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_7c);
			pSVar12 = System_String.Format("{0}_holder{1}",pSVar12,pIVar5);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,pSVar12);
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar6 = UnityEngine_GameObject.get_transform(obj);
				if ((((pWStack_78 != null) && (pUVar6 != null)) && (UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,false), pUVar4 != null)) && ((pUVar6 = UnityEngine_GameObject.get_transform(pUVar4), pUVar6 != 0x0 && (pUVar6 = UnityEngine_Transform.Find(pUVar6,"PlayerModel"), pUVar6 != null)))) {
					pUVar4 = UnityEngine_Component.get_gameObject(pUVar6);
					pUVar6 = UnityEngine_GameObject.get_transform(obj);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUStack_70 =  UnityEngine_Object.Instantiate<object>(pUVar4,pUVar6,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					func_0x026009b8(&pUStack_70,pUStack_70);
					pUVar13 = pUStack_70;
					if (pWStack_78 != null) {
						pSVar12 = pWStack_78.name;
						iStack_80 = iStack_64;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_80);
						pSVar12 = System_String.Format("{0}_Player{1}",pSVar12,pIVar5);
						if (((pUVar13 != null) && (UnityEngine_Object.set_name(pUVar13,pSVar12), pUStack_70 != null)) && (pSVar7 = UnityEngine_GameObject.GetComponents<object>(pUStack_70,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar7 != null)) {
							if (0 < (int)pSVar7.Length) {
								uVar14 = 0;
								uVar11 = pSVar7.Length & 0xffffffff;
								do {
									pUVar13 = pSVar7[uVar14];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
									if (bVar3) {
										if ((pUVar13 == null) || (pSVar8 = System_Object.GetType(pUVar13), pSVar8 == null)) goto LAB_029dbde4;
										pSVar12 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
										bVar3 = System_String.op_Equality(pSVar12,"PlayerModelNetwork");
										if (!bVar3) {
											pSVar8 = System_Object.GetType(pUVar13);
											if (pSVar8 == null) goto LAB_029dbde4;
											pSVar12 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
											bVar3 = System_String.op_Equality(pSVar12,"LocalHandInput");
											if (!bVar3) {
												bVar2 = (Wardraft_Player_HandTapSounds_TypeInfo._2).naturalAligment;
												if (((pUVar13.klass._2).naturalAligment < bVar2) || ((pUVar13.klass._2).typeHierarchy[(ulong)bVar2 - 1] != Wardraft_Player_HandTapSounds_TypeInfo)) goto LAB_029dba90;
											}
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(pUVar13);
									}
		LAB_029dba90:
									uVar1 = (uint)pSVar7.Length;
									uVar11 = (ulong)uVar1;
									uVar14 = uVar14 + 1;
								} while ((long)uVar14 < (long)(int)uVar1);
							}
							if (((((pUStack_70 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUStack_70), pWStack_78 != null)) && (pUVar6 != null)) && ((value_00.z = (pWStack_78.origin).z + 0.0, value_00.y = (pWStack_78.origin).y + 0.0, value_00.x = (pWStack_78.origin).x + (float)iStack_64 * 15.0, UnityEngine_Transform.set_position(pUVar6,value_00), pUStack_70 != 0x0 && (pUVar6 = UnityEngine_GameObject.get_transform(pUStack_70), pWStack_78 != null)))) && ((pUVar6 != 0x0 && (UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,true), pUStack_70 != null)))) {
								pIVar5 = UnityEngine_GameObject.GetComponent<object>(pUStack_70,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
								pSVar12 = System_Int32.ToString((int)&iStack_64);
								pSVar12 = System_String.Concat("Head",pSVar12);
								if ((Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo);
								}
								pIVar9 =  Wardraft_Dev_HitSoundLocalSelfTest.<MakeModel>g__T_22_0(0,0x3ee66666,0,pSVar12,&pWStack_78);
								if (pIVar5 != null) {
									pIVar5[2].klass = pIVar9;
									func_0x026009b8();
									pSVar12 = System_Int32.ToString((int)&iStack_64);
									pSVar12 = System_String.Concat("LHand",pSVar12);
									pvVar10 = (void *)Wardraft_Dev_HitSoundLocalSelfTest.<MakeModel>g__T_22_0(0xbe99999a,0xbd4ccccd,0x3e800000,pSVar12,&pWStack_78);
									pIVar5[2].monitor = pvVar10;
									func_0x026009b8();
									pSVar12 = System_Int32.ToString((int)&iStack_64);
									pSVar12 = System_String.Concat("RHand",pSVar12);
									pIVar9 =  Wardraft_Dev_HitSoundLocalSelfTest.<MakeModel>g__T_22_0(0x3e99999a,0xbd4ccccd,0x3e800000,pSVar12,&pWStack_78);
									pIVar5[3].klass = pIVar9;
									func_0x026009b8(pIVar5 + 3,pIVar9);
									handle = Wardraft_Combat_PlayerCombatState_var;
									if ((System_Type_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
									if ((pSVar8 != null) && (__this_00 =  (*(pSVar8.klass.vtable)._87_unknown.methodPtr) (pSVar8,"hideWhenDead",0x24, (pSVar8.klass.vtable)._87_unknown.method), pUStack_70 != null)) {
										pIVar5 = UnityEngine_GameObject.GetComponent<object>(pUStack_70,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
										value = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
										if (__this_00 != null) {
											System_Reflection_FieldInfo.SetValue(__this_00,pIVar5,value);
											UnityEngine_GameObject.SetActive(obj,true);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(obj);
											if ((((pUStack_70 != null) && (__this_01 =  UnityEngine_GameObject.GetComponent<object>(pUStack_70,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__), pWStack_78 != null)) && (__this_01 != null)) && ((Wardraft_Combat_PlayerCombatState.Init(__this_01,pWStack_78.core,iStack_64,local), pWStack_78 != 0x0 && (pWStack_78.models != null))))
											{
												System_Collections_Generic_Dictionary<int,_object>.set_Item( pWStack_78.models,iStack_64,__this_01,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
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
		LAB_029dbde4:
		ThrowNullReferenceException();
	}

	private HitSoundLocalSelfTest.W MakeWorld(string name, int actor, Vector3 origin, int[] all, bool withTransport = True)
	{
		uint uVar1;
		Wardraft_Dev_HitSoundLocalSelfTest_W_o *__this_00;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar4;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Func_int__GunData__o **ppSVar5;
		Wardraft_Combat_PlayerCombatState_o *__this_03;
		System_Collections_Generic_List_HitSoundLocalSelfTest_W__o *__this_04;
		MethodInfo *pMVar6;
		ulong uVar7;
		Wardraft_Dev_HitSoundLocalSelfTest_W_array *pWVar8;
		ulong uVar9;
		System_Func_int__GunData__o *__this_05;
		Wardraft_Combat_CombatNetwork_o **ppWVar10;
		Wardraft_Dev_HitSoundLocalSelfTest___c_o *object;
		undefined1 auVar11 [16];

		pMVar6 = (ulong)withTransport;
		auVar11 = func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_W_TypeInfo);
		__this_00 = auVar11._0_8_;
		Wardraft_Dev_HitSoundLocalSelfTest_W.ctor(__this_00,auVar11._8_8_);
		if (__this_00 != null) {
			__this_00.name = name;
			func_0x026009b8(&__this_00.name,name);
			(__this_00.origin).x = origin.x;
			(__this_00.origin).y = origin.y;
			(__this_00.origin).z = origin.z;
			pSVar2 = System_String.Concat("__HitSoundLocal_",name);
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,pSVar2);
			if (__this_01 != null) {
				pUVar3 = UnityEngine_GameObject.get_transform(__this_01);
				__this_00.root = pUVar3;
				func_0x026009b8();
				if (withTransport) {
					if (this.server == null) goto LAB_029dc250;
					pWVar4 = Wardraft_Dev_FakeCombatServer.AddClient(this.server,actor);
					__this_00.client = pWVar4;
					func_0x026009b8();
				}
				pWVar4 = __this_00.client;
				pSVar2 = System_String.Concat("Combat-",name);
				__this_02 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
				Wardraft_Combat_CombatNetwork.ctor(__this_02,pWVar4,pSVar2);
				if (__this_02 != null) {
					(__this_02._WorldOrigin_k__BackingField).x = origin.x;
					(__this_02._WorldOrigin_k__BackingField).y = origin.y;
					(__this_02._WorldOrigin_k__BackingField).z = origin.z;
					if ((Wardraft_Dev_HitSoundLocalSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_05 = Wardraft_Dev_HitSoundLocalSelfTest_<>c.__9__23_0;
					if (__this_05 == null) {
						if ((Wardraft_Dev_HitSoundLocalSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Dev_HitSoundLocalSelfTest_<>c.__9;
						__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
						System_Func<int,_object>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_HitSoundLocalSelfTest_<>c_<MakeWorld>b__23_0__, 0x0);
						ppSVar5 = &Wardraft_Dev_HitSoundLocalSelfTest_<>c.__9__23_0;
						*ppSVar5 = __this_05;
						func_0x026009b8(ppSVar5,__this_05);
					}
					__this_02.GunLookup = __this_05;
					func_0x026009b8(&__this_02.GunLookup,__this_05);
					ppWVar10 = &__this_00.core;
					*ppWVar10 = __this_02;
					func_0x026009b8(ppWVar10,__this_02);
					__this_03 = 0x0;
					if (__this_00.client != null) {
						__this_00.client.Core = *ppWVar10;
						__this_03 = func_0x026009b8();
					}
					if (all != null) {
						if (0 < (int)all.Length) {
							uVar9 = 0;
							uVar7 = all.Length & 0xffffffff;
							do {
								__this_03 = Wardraft_Dev_HitSoundLocalSelfTest.MakeModel(__this_03,__this_00, all[uVar9],all[uVar9] == actor,pMVar6);
								uVar1 = (uint)all.Length;
								uVar7 = (ulong)uVar1;
								uVar9 = uVar9 + 1;
							} while ((long)uVar9 < (long)(int)uVar1);
						}
						pMVar6 = Method_System_Collections_Generic_List<HitSoundLocalSelfTest_W>_Add__;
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
									System_Collections_Generic_List<object>.AddWithResize(__this_04, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
								}
								if (__this_00.client != null) {
									__this_00.client.Connected = true;
								}
								return __this_00;
							}
						}
					}
				}
			}
		}
		LAB_029dc250:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HitSoundLocalSelfTest.<Test>d__24))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<Test>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HitSoundLocalSelfTest.<ShooterPart>d__25))]
	private IEnumerator ShooterPart()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<ShooterPart>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HitSoundLocalSelfTest.<TapPart>d__26))]
	private IEnumerator TapPart()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSoundLocalSelfTest_<TapPart>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HitSoundLocalSelfTest_W__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HitSoundLocalSelfTest_W>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<HitSoundLocalSelfTest_W>__ctor__);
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
		Wardraft_Dev_HitSoundLocalSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HitSoundLocalSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HitSoundLocalSelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeModel>g__T|22_0(string n, Vector3 l, ref HitSoundLocalSelfTest.<>c__DisplayClass22_0 )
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

