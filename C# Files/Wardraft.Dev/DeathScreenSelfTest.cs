// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class DeathScreenSelfTest.FakeTransport : ICombatTransport // TypeDefIndex: 890
{
	// Fields
	public readonly int actor; // 0x10
	public readonly List<CombatNetwork> peers; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }

	// Methods

	public void .ctor(int a)
	{
		System_Collections_Generic_List_CombatNetwork__o *__this_00;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatNetwork>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<CombatNetwork>__ctor__);
		this.peers = __this_00;
		func_0x026009b8(&this.peers,__this_00);
		System_Object.ctor(this);
		this.actor = a;
		return;
	}

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public bool IsActorInRoom(int a)
	{
		return true;
	}

	public string GetPlayerName(int a)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar1 = &"Ana";
		if (a != 3) {
			ppSVar1 = &"";
		}
		ppSVar2 = &"Bob";
		if (a != 2) {
			ppSVar2 = ppSVar1;
		}
		return *ppSVar2;
	}

	public void Send(CombatMessage kind, byte[] payload, int target = 0)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.peers,  Method_System_Collections_Generic_List<CombatNetwork>_GetEnumerator__);
		LAB_02927720:
		bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_MoveNext__);
		__this_00 = SStack_58._current;
		if (!bVar1) {
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_Dispose__);
			return;
		}
		if (target != 0) goto code_r0x02927738;
		goto LAB_02927758;
		code_r0x02927738:
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_58._current);
		if (iVar2 == target) {
		LAB_02927758:
			Wardraft_Combat_CombatNetwork.OnMessage(__this_00,kind,this.actor,payload);
		}
		goto LAB_02927720;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class DeathScreenSelfTest.<>c // TypeDefIndex: 891
{
	// Fields
	public static readonly DeathScreenSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__21_3; // 0x8
	public static Func<int, GunData> <>9__21_4; // 0x10
	public static Predicate<AudioClip> <>9__21_0; // 0x18
	public static Predicate<AudioClip> <>9__21_1; // 0x20
	public static Converter<AudioClip, string> <>9__21_2; // 0x28

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_DeathScreenSelfTest___c_o *this;
		Wardraft_Dev_DeathScreenSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_DeathScreenSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <NetworkChecks>b__21_3(int _)
	{
		return 0x0;
	}

	internal GunData <NetworkChecks>b__21_4(int _)
	{
		return 0x0;
	}

	internal bool <NetworkChecks>b__21_0(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(c,0);
		return (bool)(~bVar1 & 1);
	}

	internal bool <NetworkChecks>b__21_1(AudioClip c)
	{
		float fVar1;

		if (c != null) {
			fVar1 = UnityEngine_AudioClip.get_length(c);
			return fVar1 < 0.42;
		}
		ThrowNullReferenceException();
	}

	internal string <NetworkChecks>b__21_2(AudioClip c)
	{
		bool bVar1;
		System_String_o *pSVar2;
		float fStack_24;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		pSVar2 = "-";
		if (bVar1) {
			fStack_24 = UnityEngine_AudioClip.get_length(c);
			pSVar2 = System_Single.ToString(fStack_24,&fStack_24,"F2");
			pSVar2 = System_String.Concat(pSVar2," s");
		}
		return pSVar2;
	}
}

// Namespace: 
[CompilerGenerated]
private struct DeathScreenSelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 892
{
	// Fields
	public DeathScreenSettings s; // 0x0
	public DeathScreenSelfTest <>4__this; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathScreenSelfTest.<>c__DisplayClass22_0 // TypeDefIndex: 893
{
	// Fields
	public CombatNetwork core; // 0x10
	public int other; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RealDeaths>b__0()
	{
		int attacker;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		__this_00 = this.core;
		attacker = this.other;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		localPos = pUVar2.zeroVector;
		if (cRam0000000005e09133 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09133 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			bVar1 = cRam0000000005e09062 == '\0';
			method = extraout_x1_01;
		}
		else {
			bVar1 = false;
		}
		localNormal = pUVar2.forwardVector;
		if (bVar1) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09062 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		if (__this_00 != null) {
			Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_00,100,attacker,1,0,localPos,localNormal,pUVar2.zeroVector,0,false, "Harrow12Data",false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <RealDeaths>b__1()
	{
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		int attacker;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		__this_00 = this.core;
		if (__this_00 != null) {
			attacker = Wardraft_Combat_CombatNetwork.get_LocalActor(__this_00);
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			localPos = pUVar2.zeroVector;
			if (cRam0000000005e09137 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				bVar1 = cRam0000000005e09062 == '\0';
			}
			else {
				bVar1 = false;
			}
			localNormal = pUVar2.upVector;
			if (bVar1) {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09062 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_00,200,attacker,0,1,localPos,localNormal,pUVar2.zeroVector,2,true, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <RealDeaths>b__2()
	{
		int attacker;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		__this_00 = this.core;
		attacker = this.other;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		localPos = pUVar2.zeroVector;
		if (cRam0000000005e09137 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09137 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			bVar1 = cRam0000000005e09062 == '\0';
			method = extraout_x1_01;
		}
		else {
			bVar1 = false;
		}
		localNormal = pUVar2.upVector;
		if (bVar1) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09062 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		if (__this_00 != null) {
			Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_00,100,attacker,0,1,localPos,localNormal,pUVar2.zeroVector,1,false, "",true,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <RealDeaths>b__3()
	{
		int attacker;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		__this_00 = this.core;
		attacker = this.other;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		localPos = pUVar2.zeroVector;
		if (cRam0000000005e09137 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09137 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			bVar1 = cRam0000000005e09062 == '\0';
			method = extraout_x1_00;
		}
		else {
			bVar1 = false;
		}
		localNormal = pUVar2.upVector;
		if (bVar1) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09062 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		if (__this_00 != null) {
			Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_00,200,attacker,0,1,localPos,localNormal,pUVar2.zeroVector,3,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathScreenSelfTest.<>c__DisplayClass23_0 // TypeDefIndex: 894
{
	// Fields
	public float fadeAtAlive; // 0x10
	public ScreenFx fx; // 0x18
	public CorpseView corpse; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OneDeath>b__0(PlayerCombatState p, bool alive)
	{
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *extraout_x1;
		Wardraft_Combat_ScreenFx_o *x;
		Wardraft_Combat_CorpseView_o *x_00;
		float fVar2;

		if (alive) {
			if (this.fadeAtAlive < 0.0) {
				x = this.fx;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,p);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				fVar2 = 1.0;
				if (bVar1) {
					if (this.fx == null) goto LAB_02928038;
					fVar2 = this.fx.fade;
				}
				this.fadeAtAlive = fVar2;
			}
			x_00 = this.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (this.corpse == null) {
		LAB_02928038:
					ThrowNullReferenceException();
				}
				if (this.corpse.active != false) {
					this.fadeAtAlive = -2.0;
				}
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathScreenSelfTest.<OneDeath>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 895
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocalPlayerLife life; // 0x20
	public CombatNetwork core; // 0x28
	public Action kill; // 0x30
	public DeathScreenSelfTest <>4__this; // 0x38
	public string title; // 0x40
	public HealthWatch watch; // 0x48
	private DeathScreenSelfTest.<>c__DisplayClass23_0 <>8__1; // 0x50
	public PlayerCombatState me; // 0x58
	public bool full; // 0x60
	public Player loco; // 0x68
	private DeathScreenSettings <s>5__2; // 0x70
	private DeathScreen <screen>5__3; // 0x78
	private DeathCam <cam>5__4; // 0x80
	private int <ticks0>5__5; // 0x88
	private int <whoosh0>5__6; // 0x8C
	private int <mask>5__7; // 0x90
	private float <worstDist>5__8; // 0x94
	private float <worstHeight>5__9; // 0x98
	private float <restMove>5__10; // 0x9C
	private float <fadeAtRemove>5__11; // 0xA0
	private float <maxGrey>5__12; // 0xA4
	private int <throughWall>5__13; // 0xA8
	private int <insideWall>5__14; // 0xAC
	private int <frames>5__15; // 0xB0
	private Vector3 <restPos>5__16; // 0xB4
	private bool <hadRest>5__17; // 0xC0
	private bool <wasShowing>5__18; // 0xC1
	private GameObject <wall>5__19; // 0xC8
	private GameObject <roof>5__20; // 0xD0
	private bool <zoomOutChecked>5__21; // 0xD8
	private bool <zoomInChecked>5__22; // 0xD9
	private bool <obstaclesMade>5__23; // 0xDA
	private bool <renderChecked>5__24; // 0xDB
	private float <t0>5__25; // 0xDC
	private Action<PlayerCombatState, bool> <onAlive>5__26; // 0xE0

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
		System_String_o **ppSVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		byte bVar6;
		uint uVar7;
		uint uVar8;
		Wardraft_Combat_DeathScreenSettings_o *pWVar9;
		Wardraft_Combat_CombatSettings_o *pWVar10;
		UnityEngine_Rigidbody_o *pUVar11;
		System_String_array *values;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		UnityEngine_Camera_o *x;
		Wardraft_Combat_ScreenFx_o *pWVar14;
		System_Action_T1__T2__o *__this_00;
		UnityEngine_Component_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		System_Collections_Generic_List_SpawnPoint__o *__this_01;
		Il2CppObject *pIVar17;
		Il2CppObject *arg2;
		System_String_o *str0;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar18;
		MethodInfo *in_x3;
		int iVar19;
		System_Action_o *pSVar20;
		Wardraft_Combat_DeathCam_o *pWVar21;
		Wardraft_Dev_DeathScreenSelfTest___c__DisplayClass23_0_o *pWVar22;
		Wardraft_Combat_DeathScreen_o *pWVar23;
		System_Func_bool__o *pSVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		Wardraft_Combat_DeathCam_StaticFields *pWVar26;
		Wardraft_Dev_DeathScreenSelfTest_o *__this_02;
		UnityEngine_GameObject_o **ppUVar27;
		Wardraft_Combat_CorpseView_o *pWVar28;
		Wardraft_Combat_CorpseView_o **ppWVar29;
		Wardraft_Combat_ScreenFx_o **ppWVar30;
		System_Action_PlayerCombatState__bool__o **ppSVar31;
		UnityEngine_Object_o *pUVar32;
		Wardraft_Combat_PlayerCombatState_o *pWVar33;
		Wardraft_Combat_HealthWatch_o *pWVar34;
		float fVar35;
		double dVar36;
		System_Collections_Generic_List_T__o *pSVar37;
		float fVar38;
		undefined8 uVar39;
		double dVar41;
		float fVar42;
		float fVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o UVar46;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		float fStack_b0;
		float fStack_ac;
		int iStack_a8;
		float fStack_a4;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		undefined4 uVar40;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		if ((uint)this.__1__state < 6) {
			__this_02 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				pWVar22 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass23_0_TypeInfo, method);
				System_Object.ctor(pWVar22);
				this.__8__1 = pWVar22;
				func_0x026009b8(&this.__8__1,pWVar22);
				pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
				this._s_5__2 = pWVar9;
				func_0x026009b8(&this._s_5__2);
				if (this.life != null) {
					pWVar23 = Wardraft_Combat_LocalPlayerLife.get_DeathScreenView(this.life);
					this._screen_5__3 = pWVar23;
					func_0x026009b8(&this._screen_5__3,pWVar23);
					if (this.life != null) {
						pWVar21 = Wardraft_Combat_LocalPlayerLife.get_DeathCamView(this.life);
						this._cam_5__4 = pWVar21;
						func_0x026009b8(&this._cam_5__4,pWVar21);
						pWVar23 = this._screen_5__3;
						if (pWVar23 != null) {
							iVar19 = pWVar23._Whooshes_k__BackingField;
							this._ticks0_5__5 = pWVar23._Ticks_k__BackingField;
							this._whoosh0_5__6 = iVar19;
							if (this.core != null) {
								Wardraft_Combat_CombatNetwork.EndLocalProtection(this.core);
								pSVar20 = this.kill;
								if (pSVar20 != null) {
									(*(code *)pSVar20.invoke_impl)(pSVar20.method_code,pSVar20.method);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									this.__1__state = 1;
									return true;
								}
							}
						}
					}
				}
				goto code_r0x0292998c;
			case 1:
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				iVar19 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (this.core == null) goto code_r0x0292998c;
				if (this.core._LocalDead_k__BackingField == false) {
		code_r0x0292886c:
					bVar5 = false;
				}
				else {
					if (this._screen_5__3 == null) goto code_r0x0292998c;
					bVar5 = Wardraft_Combat_DeathScreen.get_Visible(this._screen_5__3);
					if (!bVar5) goto code_r0x0292886c;
					if (this._screen_5__3 == null) goto code_r0x0292998c;
					pSVar13 = Wardraft_Combat_DeathScreen.get_Title(this._screen_5__3);
					bVar5 = System_String.op_Equality(pSVar13,this.title);
				}
				values = func_0x02600adc(string___TypeInfo,5);
				if (values == null) goto code_r0x0292998c;
				if ((int)values.Length == 0) goto code_r0x0292999c;
				values[0] = "death screen: \"";
				func_0x026009b8();
				if (this._screen_5__3 == null) goto code_r0x0292998c;
				pSVar13 = Wardraft_Combat_DeathScreen.get_Title(this._screen_5__3);
				if ((uint)values.Length < 2) {
		code_r0x0292999c:
					ThrowIndexOutOfRangeException();
				}
				values[1] = pSVar13;
				func_0x026009b8(values.m_Items + 1,pSVar13);
				if ((uint)values.Length < 3) goto code_r0x0292999c;
				values[2] = "\" (want \"";
				func_0x026009b8(values.m_Items + 2);
				if ((uint)values.Length < 4) goto code_r0x0292999c;
				values[3] = this.title;
				func_0x026009b8(values.m_Items + 3);
				if ((uint)values.Length < 5) goto code_r0x0292999c;
				values[4] = "\")";
				func_0x026009b8();
				pSVar13 = System_String.Concat(values);
				if (__this_02 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,pSVar13,in_x3);
				pSVar24 = Wardraft_Combat_HealthWatch.KeepWhileDead;
				if (pSVar24 == null) {
					bVar6 = 0;
				}
				else {
					bVar6 = (*(code *)pSVar24.invoke_impl)(pSVar24.method_code,pSVar24.method);
					bVar6 = bVar6 & 1;
				}
				pWVar34 = this.watch;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar34,null);
				if (bVar5) {
					bVar5 = true;
				}
				else {
					if (this.watch == null) goto code_r0x0292998c;
					bVar5 = Wardraft_Combat_HealthWatch.get_Shown(this.watch);
					bVar5 = (bool)(bVar6 ^ bVar5 ^ 1);
				}
				ppSVar2 = &"watch hidden from the moment you die";
				if (bVar6 != 0) {
					ppSVar2 = &"watch kept from the moment you die (a SOUNDBOARD owner: it opens the soundboard)";
				}
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,*ppSVar2,in_x3);
				if (this._cam_5__4 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,this._cam_5__4._Active_k__BackingField,"death cam on",in_x3);
				x = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				fVar42 = -1.0;
				if (bVar5) {
					if (this._screen_5__3 == null) goto code_r0x0292998c;
					pUVar16 = this._screen_5__3.panel;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar16,null);
					fVar42 = -1.0;
					if (bVar5) {
						if ((this._screen_5__3 == null) || (pUVar16 = this._screen_5__3.panel, pUVar16 == null)) goto code_r0x0292998c;
						UVar44 = UnityEngine_Transform.get_position(pUVar16);
						if ((x == null) || (pUVar16 = UnityEngine_Component.get_transform(x), pUVar16 == null)) goto code_r0x0292998c;
						UVar45 = UnityEngine_Transform.get_position(pUVar16);
						fVar38 = UVar44.x - UVar45.x;
						fVar35 = UVar44.y - UVar45.y;
						fVar42 = UVar44.z - UVar45.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar42 = SQRT(fVar42 * fVar42 + fVar38 * fVar38 + fVar35 * fVar35);
					}
				}
				if (this._s_5__2 == null) goto code_r0x0292998c;
				fVar35 = this._s_5__2.distance;
				SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar42);
				pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
				pSVar13 = System_String.Format("panel {0:F2} m in front of you",pIVar12);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,ABS(fVar42 - fVar35) < 0.2,pSVar13,in_x3);
				pWVar22 = this.__8__1;
				pWVar33 = this.me;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar33,null);
				pWVar28 = 0x0;
				if (bVar5) {
					if (this.me == null) goto code_r0x0292998c;
					pWVar28 = this.me.corpse;
				}
				if (pWVar22 == null) goto code_r0x0292998c;
				ppWVar29 = &pWVar22.corpse;
				*ppWVar29 = pWVar28;
				func_0x026009b8(ppWVar29);
				pWVar22 = this.__8__1;
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Combat_ScreenFx.Get();
				if (pWVar22 == null) goto code_r0x0292998c;
				ppWVar30 = &pWVar22.fx;
				*ppWVar30 = pWVar14;
				func_0x026009b8(ppWVar30,pWVar14);
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar7 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
				}
				uVar8 = Wardraft_Combat_PlayerCombatState.get_GroundMask();
				this._insideWall_5__14 = 0;
				this._frames_5__15 = 0;
				this._maxGrey_5__12 = 0.0;
				this._throughWall_5__13 = 0;
				this._mask_5__7 = (uVar8 | uVar7) & 0xffffbfff;
				this._restMove_5__10 = 0.0;
				this._fadeAtRemove_5__11 = -1.0;
				this._worstDist_5__8 = 0.0;
				this._worstHeight_5__9 = -9.0;
				pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar42 = (pUVar25.zeroVector).x;
				fVar35 = (pUVar25.zeroVector).y;
				fVar38 = (pUVar25.zeroVector).z;
				pWVar22 = this.__8__1;
				this._hadRest_5__17 = false;
				(this._restPos_5__16).x = fVar42;
				(this._restPos_5__16).y = fVar35;
				(this._restPos_5__16).z = fVar38;
				if (pWVar22 == null) goto code_r0x0292998c;
				pWVar28 = pWVar22.corpse;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
				if (bVar5) {
					if ((this.__8__1 == null) || (pWVar28 = this.__8__1.corpse, pWVar28 == null)) goto code_r0x0292998c;
					bVar5 = pWVar28.active;
				}
				else {
					bVar5 = false;
				}
				this._wasShowing_5__18 = bVar5;
				this._wall_5__19 = 0x0;
				func_0x026009b8(&this._wall_5__19,0);
				this._roof_5__20 = 0x0;
				func_0x026009b8(&this._roof_5__20,0);
				this._zoomOutChecked_5__21 = false;
				this._zoomInChecked_5__22 = false;
				this._obstaclesMade_5__23 = false;
				this._renderChecked_5__24 = false;
				fVar42 = UnityEngine_Time.get_time();
				pWVar22 = this.__8__1;
				this._t0_5__25 = fVar42;
				if (pWVar22 == null) goto code_r0x0292998c;
				pWVar22.fadeAtAlive = -1.0;
				__this_00 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Action<object,_bool>.ctor(__this_00,pWVar22, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass23_0_<OneDeath>b__0__, 0x0);
				ppSVar31 = &this._onAlive_5__26;
				*ppSVar31 = __this_00;
				func_0x026009b8(ppSVar31,__this_00);
				pWVar33 = this.me;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar18 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pWVar33,null);
				if (bVar5) {
					if (this.me == null) goto code_r0x0292998c;
					pMVar18 = 0x0;
					Wardraft_Combat_PlayerCombatState.add_AliveChanged(this.me,*ppSVar31);
				}
		code_r0x02929194:
				if (this.core == null) goto code_r0x0292998c;
				if (this.core._LocalDead_k__BackingField == false) goto code_r0x02929494;
				fVar42 = UnityEngine_Time.get_time();
				if (this.full != false) {
					fVar42 = fVar42 - this._t0_5__25;
					if (((fVar42 <= 0.2) || (uVar39 = 0xbf800000, 2.3 <= fVar42)) && ((fVar42 < 2.3 || (uVar39 = 0x3f800000, 4.1 <= fVar42)))) {
						bVar5 = true;
						bVar4 = false;
						if (fVar42 < 4.7) {
							bVar5 = false;
							bVar4 = true;
							if (!NAN(fVar42)) {
								bVar5 = fVar42 < 4.1;
								bVar4 = false;
							}
						}
						uVar39 = 0xbf800000;
						if (bVar5 != bVar4) {
							uVar39 = 0;
						}
					}
					SStack_c8._index = 0;
					SStack_c8._list = 0x0;
					FUN_0385d168(0x3f800000,uVar39,&SStack_c8,Method_System_Nullable<Vector2>__ctor__);
					pWVar26 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
					(pWVar26.InputOverride).value.y = (float)SStack_c8._index;
					*(System_Collections_Generic_List_T__o **)&pWVar26.InputOverride = SStack_c8._list;
					if ((1.0 < fVar42) && (this._renderChecked_5__24 == false)) {
						this._renderChecked_5__24 = true;
						if (__this_02 == null) goto code_r0x0292998c;
						Wardraft_Dev_DeathScreenSelfTest.CheckWorldVisible(__this_02,this._screen_5__3,pMVar18);
					}
					if ((1.2 < fVar42) && (this._obstaclesMade_5__23 == false)) {
						this._obstaclesMade_5__23 = true;
						pWVar21 = this._cam_5__4;
						if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_DeathScreenSelfTest.MakeObstacles(pWVar21,&this._wall_5__19,&this._roof_5__20,in_x3);
					}
					if ((2.28 < fVar42) && (this._zoomOutChecked_5__21 == false)) {
						this._zoomOutChecked_5__21 = true;
						if ((this._cam_5__4 == null) || (this._s_5__2 == null)) goto code_r0x0292998c;
						fVar35 = this._cam_5__4.wantDist;
						fVar38 = this._s_5__2.maxDistance;
						SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar35);
						pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
						pSVar13 = System_String.Format("left stick down zooms out to {0:F2} m",pIVar12);
						if (__this_02 == null) goto code_r0x0292998c;
						Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar38 + -0.05 < fVar35,pSVar13,in_x3);
					}
					if ((4.08 < fVar42) && (this._zoomInChecked_5__22 == false)) {
						this._zoomInChecked_5__22 = true;
						if ((this._cam_5__4 == null) || (this._s_5__2 == null)) goto code_r0x0292998c;
						fVar35 = this._cam_5__4.wantDist;
						fVar38 = this._s_5__2.minDistance;
						SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar35);
						pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
						pSVar13 = System_String.Format("left stick up zooms in to {0:F2} m",pIVar12);
						if (__this_02 == null) goto code_r0x0292998c;
						Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar35 < fVar38 + 0.05,pSVar13,in_x3);
					}
					if (4.7 < fVar42) {
						ppUVar27 = &this._wall_5__19;
						pUVar32 = *ppUVar27;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar32,null);
						if (bVar5) {
							pUVar32 = *ppUVar27;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar32);
							UnityEngine_Object.Destroy(this._roof_5__20);
							this._wall_5__19 = 0x0;
							func_0x026009b8(ppUVar27,0);
						}
					}
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar19 = 3;
				break;
			case 3:
				this.__1__state = -1;
				if (this.core == null) goto code_r0x0292998c;
				if (this.core._LocalDead_k__BackingField != false) {
					this._frames_5__15 = this._frames_5__15 + 1;
					if (this._screen_5__3 == null) goto code_r0x0292998c;
					fVar35 = this._screen_5__3.grey;
					fVar42 = this._maxGrey_5__12;
					if (this._maxGrey_5__12 <= fVar35) {
						fVar42 = fVar35;
					}
					this._maxGrey_5__12 = fVar42;
					if (this._cam_5__4 == null) goto code_r0x0292998c;
					if (this._cam_5__4._Active_k__BackingField != false) {
						if (((this.loco == null) || (pUVar15 = this.loco.headCollider, pUVar15 == null)) || (pUVar16 = UnityEngine_Component.get_transform(pUVar15), pUVar16 == null)) goto code_r0x0292998c;
						UVar44 = UnityEngine_Transform.get_position(pUVar16);
						pWVar21 = this._cam_5__4;
						if (pWVar21 == null) goto code_r0x0292998c;
						fVar42 = this._worstDist_5__8;
						fVar35 = (pWVar21._CorpseCenter_k__BackingField).x;
						fVar43 = (pWVar21._CorpseCenter_k__BackingField).y;
						fVar38 = (pWVar21._CorpseCenter_k__BackingField).z;
						fVar35 = UVar44.x - fVar35;
						fVar43 = UVar44.y - fVar43;
						fVar38 = UVar44.z - fVar38;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar21 = this._cam_5__4;
						fVar35 = SQRT(fVar38 * fVar38 + fVar35 * fVar35 + fVar43 * fVar43);
						if (fVar42 <= fVar35) {
							fVar42 = fVar35;
						}
						this._worstDist_5__8 = fVar42;
						if (pWVar21 == null) goto code_r0x0292998c;
						fVar35 = UVar44.y - (pWVar21._CorpseCenter_k__BackingField).y;
						fVar42 = this._worstHeight_5__9;
						if (this._worstHeight_5__9 <= fVar35) {
							fVar42 = fVar35;
						}
						this._worstHeight_5__9 = fVar42;
						UVar45 = pWVar21.pivot;
						iVar19 = this._mask_5__7;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Physics.Linecast(UVar45,UVar44,iVar19,1);
						if (bVar5) {
		code_r0x0292865c:
							this._throughWall_5__13 = this._throughWall_5__13 + 1;
						}
						else {
							if (this._cam_5__4 == null) goto code_r0x0292998c;
							UVar45 = this._cam_5__4.pivot;
							iVar19 = this._mask_5__7;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Physics.Linecast(UVar44,UVar45,iVar19,1);
							if (bVar5) goto code_r0x0292865c;
						}
						iVar19 = this._mask_5__7;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Physics.CheckSphere(UVar44,0.05,iVar19,1);
						if (bVar5) {
							this._insideWall_5__14 = this._insideWall_5__14 + 1;
						}
					}
					if (this.__8__1 == null) goto code_r0x0292998c;
					pWVar28 = this.__8__1.corpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar18 = 0x0;
					bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
					if (bVar5) {
						pWVar22 = this.__8__1;
						if ((pWVar22 == null) || (pWVar28 = pWVar22.corpse, pWVar28 == null)) goto code_r0x0292998c;
						if ((pWVar28.active != false) && (pWVar28.frozen != false)) {
							if (this._hadRest_5__17 == false) {
								pUVar11 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar28);
								if (pUVar11 == null) goto code_r0x0292998c;
								UVar44 = UnityEngine_Rigidbody.get_position(pUVar11);
								pWVar22 = this.__8__1;
								(this._restPos_5__16).x = UVar44.x;
								(this._restPos_5__16).y = UVar44.y;
								(this._restPos_5__16).z = UVar44.z;
								this._hadRest_5__17 = true;
								if (pWVar22 == null) goto code_r0x0292998c;
							}
							if (pWVar22.corpse == null) goto code_r0x0292998c;
							fVar42 = this._restMove_5__10;
							pUVar11 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar22.corpse);
							if (pUVar11 == null) goto code_r0x0292998c;
							UVar44 = UnityEngine_Rigidbody.get_position(pUVar11);
							fVar43 = (this._restPos_5__16).x;
							fVar38 = (this._restPos_5__16).y;
							fVar35 = (this._restPos_5__16).z;
							fVar43 = UVar44.x - fVar43;
							fVar38 = UVar44.y - fVar38;
							fVar35 = UVar44.z - fVar35;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar35 = SQRT(fVar35 * fVar35 + fVar43 * fVar43 + fVar38 * fVar38);
							if (fVar42 <= fVar35) {
								fVar42 = fVar35;
							}
							this._restMove_5__10 = fVar42;
						}
						pWVar22 = this.__8__1;
						if (this._wasShowing_5__18 == false) {
							if (pWVar22 == null) goto code_r0x0292998c;
						}
						else {
							if ((pWVar22 == null) || (pWVar22.corpse == null)) goto code_r0x0292998c;
							if ((pWVar22.corpse.active == false) && (this._fadeAtRemove_5__11 < 0.0)) {
								this._fadeAtRemove_5__11 = 0.0;
							}
						}
						if (pWVar22.corpse == null) goto code_r0x0292998c;
						this._wasShowing_5__18 = pWVar22.corpse.active;
					}
					goto code_r0x02929194;
				}
		code_r0x02929494:
				pWVar33 = this.me;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar33,null);
				if (bVar5) {
					if (this.me == null) goto code_r0x0292998c;
					Wardraft_Combat_PlayerCombatState.remove_AliveChanged(this.me,this._onAlive_5__26);
				}
				pUVar32 = this._wall_5__19;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar32,null);
				if (bVar5) {
					pUVar32 = this._wall_5__19;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar32);
					UnityEngine_Object.Destroy(this._roof_5__20);
				}
				pWVar26 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
				(pWVar26.InputOverride).value.y = 0.0;
				(pWVar26.InputOverride).hasValue = false;
				*(undefined3 *)&(pWVar26.InputOverride).field_0x1 = 0;
				(pWVar26.InputOverride).value.x = 0.0;
				if (this._fadeAtRemove_5__11 < 0.0) {
					if (this.__8__1 == null) goto code_r0x0292998c;
					pWVar28 = this.__8__1.corpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
					fVar42 = -1.0;
					if (bVar5) {
						pWVar22 = this.__8__1;
						if ((pWVar22 == null) || (pWVar22.corpse == null)) goto code_r0x0292998c;
						if (pWVar22.corpse.active == false) {
							fVar42 = pWVar22.fadeAtAlive;
						}
					}
					this._fadeAtRemove_5__11 = fVar42;
				}
				if (this._s_5__2 == null) {
		code_r0x0292998c:
					ThrowNullReferenceException();
				}
				fVar42 = this._worstDist_5__8;
				fVar35 = this._s_5__2.maxDistance;
				SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar35);
				pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
				fStack_a4 = this._worstDist_5__8;
				pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				iStack_a8 = this._frames_5__15;
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_a8);
				pSVar13 = System_String.Format("camera never more than {0} m from the corpse (worst {1:F2} m, {2} frames)",pIVar12,pIVar17,arg2);
				if (__this_02 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar42 <= fVar35 + 0.02,pSVar13,arg2);
				if (this._s_5__2 == null) goto code_r0x0292998c;
				fVar35 = this._s_5__2.maxHeight;
				fVar42 = this._worstHeight_5__9;
				fStack_ac = fVar35;
				pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				fStack_b0 = this._worstHeight_5__9;
				pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_b0);
				pMVar18 = 0x0;
				pSVar13 = System_String.Format("camera never more than {0} m above the corpse (worst {1:F2} m)",pIVar12,pIVar17);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar42 <= fVar35 + 0.02,pSVar13,pMVar18);
				if (this._throughWall_5__13 == 0) {
					bVar5 = this._insideWall_5__14 == 0;
				}
				else {
					bVar5 = false;
				}
				SStack_c8._list =  CONCAT44(SStack_c8._list._4_4_,this._throughWall_5__13);
				pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_c8);
				fStack_a4 = (float)this._insideWall_5__14;
				pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_a4);
				pMVar18 = 0x0;
				str0 = System_String.Format("camera never through / inside walls, floors, roofs ({0} blocked lines, {1} inside)",pIVar12,pIVar17);
				pSVar13 = "";
				if (this.full != false) {
					if (this._cam_5__4 == null) goto code_r0x0292998c;
					SStack_c8._list =  CONCAT44(SStack_c8._list._4_4_,this._cam_5__4._BlockedFrames_k__BackingField);
					pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_c8);
					pSVar13 = System_String.Format("; test wall + roof pulled it in on {0} frames",pIVar12);
				}
				pSVar13 = System_String.Concat(str0,pSVar13);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,pSVar13,pMVar18);
				if (this.full != false) {
					if (this._cam_5__4 == null) goto code_r0x0292998c;
					Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,0 < this._cam_5__4._BlockedFrames_k__BackingField, "the test wall / roof really were in the way (camera pulled in)",pMVar18);
				}
				if (this._s_5__2 == null) goto code_r0x0292998c;
				fVar42 = this._maxGrey_5__12;
				fVar35 = this._s_5__2.desaturation;
				SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar42);
				pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
				pSVar13 = System_String.Format("world went grey ({0:F2})",pIVar12);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar35 + -0.05 < fVar42,pSVar13,pMVar18);
				if (this.__8__1 == null) goto code_r0x0292998c;
				pWVar28 = this.__8__1.corpse;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
				if (bVar5) {
					bVar5 = this._hadRest_5__17;
					fVar42 = this._restMove_5__10;
					SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar42 * 1000.0);
					pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
					pSVar13 = System_String.Format("corpse never moves once settled (moved {0:F2} mm)",pIVar12);
					Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5 != false && fVar42 < 0.001,pSVar13,pMVar18);
					fVar42 = this._fadeAtRemove_5__11;
					fStack_a4 = fVar42;
					pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_a4);
					pSVar13 = System_String.Format("corpse removed only under the black fade (fade {0:F2})",pIVar12);
					Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,0.99 < fVar42,pSVar13,pMVar18);
				}
				if (this.core == null) goto code_r0x0292998c;
				if (this.core._LocalDead_k__BackingField == false) {
					if (this._cam_5__4 == null) goto code_r0x0292998c;
					bVar5 = this._cam_5__4._Active_k__BackingField == false;
				}
				else {
					bVar5 = false;
				}
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,"respawned, death cam off",pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar19 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if (this._screen_5__3 == null) goto code_r0x0292998c;
				iVar19 = this._screen_5__3._Ticks_k__BackingField;
				iVar3 = this._ticks0_5__5;
				pWVar10 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar10 == null) goto code_r0x0292998c;
				fVar42 = pWVar10.respawnDelay;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar41 = (double)fVar42;
				dVar36 = (double)func_0x05699b50(dVar41,&SStack_c8);
				if (0.0 <= fVar42) {
					if (dVar36 == 0.5) {
						dVar36 = 1.0;
						goto code_r0x02928a04;
					}
					pSVar37 = (long)(dVar41 + 0.5);
				}
				else if (dVar36 == -0.5) {
					dVar36 = -1.0;
		code_r0x02928a04:
					pSVar37 = SStack_c8._list;
					if (((long)(double)SStack_c8._list & 1U) != 0) {
						pSVar37 = ((double)SStack_c8._list + dVar36);
					}
				}
				else {
					pSVar37 = (long)(dVar41 + -0.5);
				}
				uVar40 = 0x7ff00000;
				iVar1 = -0x80000000;
				if ((double)pSVar37 != INFINITY) {
					iVar1 = (int)(double)pSVar37;
				}
				if (this._screen_5__3 == null) goto code_r0x0292998c;
				SStack_c8._list =  CONCAT44(SStack_c8._list._4_4_, this._screen_5__3._Ticks_k__BackingField - this._ticks0_5__5);
				pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_c8);
				pSVar13 = System_String.Format("countdown ticks: {0} (one per second)",pIVar12);
				if (__this_02 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,iVar19 - iVar3 == iVar1,pSVar13,in_x3);
				if (this._screen_5__3 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02, this._screen_5__3._Whooshes_k__BackingField - this._whoosh0_5__6 == 1, "whoosh on respawn",in_x3);
				if (this._screen_5__3 == null) goto code_r0x0292998c;
				bVar5 = Wardraft_Combat_DeathScreen.get_Visible(this._screen_5__3);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,(bool)(~bVar5 & 1),"death screen gone",in_x3);
				pWVar34 = this.watch;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar34,null);
				if (bVar5) {
					bVar5 = true;
				}
				else {
					if (this.watch == null) goto code_r0x0292998c;
					bVar5 = Wardraft_Combat_HealthWatch.get_Shown(this.watch);
				}
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,"watch back after the respawn",in_x3);
				if (((this.loco == null) || (pUVar15 = this.loco.headCollider, pUVar15 == null)) || (pUVar16 = UnityEngine_Component.get_transform(pUVar15), pUVar16 == null)) goto code_r0x0292998c;
				UVar44 = UnityEngine_Transform.get_position(pUVar16);
				uVar39 = CONCAT44(uVar40,UVar44.y);
				if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar44.x,uVar39);
				}
				__this_01 = Wardraft_Combat_SpawnPoint.All;
				if (__this_01 == null) goto code_r0x0292998c;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,__this_01,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
				SStack_a0._list = SStack_c8._list;
				SStack_a0._current = SStack_c8._current;
				fVar42 = 3.4028235e+38;
				while( true ) {
					uVar40 = (undefined4)((ulong)uVar39 >> 0x20);
					bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__);
					pIVar12 = SStack_a0._current;
					if (!bVar5) break;
					pUVar16 = UnityEngine_Component.get_transform(SStack_a0._current);
					UVar45 = UnityEngine_Transform.get_position(pUVar16);
					pUVar16 = UnityEngine_Component.get_transform(pIVar12);
					UVar46 = UnityEngine_Transform.get_position(pUVar16);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar35 = UVar44.x - UVar45.x;
					fVar38 = UVar44.z - UVar46.z;
					uVar39 = 0;
					fVar35 = SQRT(fVar35 * fVar35 + 0.0 + fVar38 * fVar38);
					if (fVar35 <= fVar42) {
						fVar42 = fVar35;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
				SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,fVar42);
				pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
				pSVar13 = System_String.Format("respawned on a spawn point ({0:F2} m)",pIVar12);
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,fVar42 < 0.6,pSVar13,in_x3);
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,1.2);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar19 = 5;
				break;
			case 5:
				pWVar23 = this._screen_5__3;
				this.__1__state = -1;
				if (pWVar23 == null) goto code_r0x0292998c;
				if (0.01 <= pWVar23.grey) {
					bVar5 = false;
				}
				else {
					bVar5 = Wardraft_Combat_DeathScreen.get_GreyQuadOn(pWVar23);
					pWVar23 = this._screen_5__3;
					if (pWVar23 == null) goto code_r0x0292998c;
					bVar5 = !bVar5;
				}
				SStack_c8._list = CONCAT44(SStack_c8._list._4_4_,pWVar23.grey);
				pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_c8);
				pSVar13 = System_String.Format("colour back after the respawn (grey {0:F2})",pIVar12);
				if (__this_02 == null) goto code_r0x0292998c;
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_02,bVar5,pSVar13,in_x3);
				goto LAB_029289e8;
			}
			this.__1__state = iVar19;
			bVar5 = true;
		}
		else {
		LAB_029289e8:
			bVar5 = false;
		}
		return bVar5;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_DeathScreenSelfTest_<OneDeath>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class DeathScreenSelfTest.<RealDeaths>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 896
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DeathScreenSelfTest <>4__this; // 0x20
	private DeathScreenSelfTest.<>c__DisplayClass22_0 <>8__1; // 0x28
	private LocalPlayerLife <life>5__2; // 0x30
	private Player <loco>5__3; // 0x38
	private PlayerCombatState <me>5__4; // 0x40
	private HealthWatch <watch>5__5; // 0x48
	private string <upperName>5__6; // 0x50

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
		int iVar2;
		Wardraft_Combat_PlayerCombatState_o *pWVar3;
		System_String_o *pSVar4;
		System_Action_o *pSVar5;
		System_Collections_IEnumerator_o *pSVar6;
		MethodInfo *extraout_x1;
		int iVar7;
		Wardraft_Dev_DeathScreenSelfTest_o *__this_00;
		Wardraft_Dev_DeathScreenSelfTest___c__DisplayClass22_0_o **ppWVar8;
		Wardraft_Combat_CombatNetwork_o **ppWVar9;
		GorillaLocomotion_Player_o **ppGVar10;
		GorillaLocomotion_Player_o *pGVar11;
		Wardraft_Combat_HealthWatch_o *pWVar12;
		Wardraft_Combat_CombatNetwork_o *pWVar13;
		Wardraft_Combat_LocalPlayerLife_o **ppWVar14;
		Wardraft_Combat_LocalPlayerLife_o *pWVar15;
		Wardraft_Dev_DeathScreenSelfTest___c__DisplayClass22_0_o *pWVar16;

		if ((uint)this.__1__state < 7) {
			__this_00 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				pWVar16 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0_TypeInfo, method);
				Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0.ctor(pWVar16);
				ppWVar8 = &this.__8__1;
				*ppWVar8 = pWVar16;
				func_0x026009b8(ppWVar8,pWVar16);
				if ((__this_00 == null) || (__this_00.report == null)) goto code_r0x0292a2ac;
				System_Text_StringBuilder.AppendLine(__this_00.report,"-- C. real deaths (death screen, death cam, corpse, watch, countdown)");
				pWVar16 = *ppWVar8;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pWVar16 == null) goto code_r0x0292a2ac;
				ppWVar9 = &pWVar16.core;
				*ppWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				func_0x026009b8(ppWVar9);
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppWVar14 = &this._life_5__2;
				*ppWVar14 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				func_0x026009b8(ppWVar14);
				ppGVar10 = &this._loco_5__3;
				*ppGVar10 = GorillaLocomotion_Player._instance;
				func_0x026009b8(ppGVar10);
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
				this._me_5__4 = pWVar3;
				func_0x026009b8();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<HealthWatch>__);
				this._watch_5__5 = pWVar12;
				func_0x026009b8(&this._watch_5__5,pWVar12);
				if (this.__8__1 == null) goto code_r0x0292a2ac;
				if (this.__8__1.core != null) {
					pWVar15 = *ppWVar14;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar15,null);
					if (!bVar1) {
						pGVar11 = *ppGVar10;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pGVar11,null);
						if (!bVar1) goto code_r0x02929e54;
					}
				}
				Wardraft_Dev_DeathScreenSelfTest.Check(__this_00,false,"needs the spawned local player");
				goto LAB_02929e44;
			case 1:
				this.__1__state = -1;
		code_r0x02929e54:
				if ((this.__8__1 == null) || (pWVar13 = this.__8__1.core, pWVar13 == null)) {
		code_r0x0292a2ac:
					ThrowNullReferenceException();
				}
				if (pWVar13._LocalDead_k__BackingField != false) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar13);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 2;
				break;
			case 2:
				this.__1__state = -1;
				pWVar12 = this._watch_5__5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar12,null);
				if (bVar1) {
					bVar1 = true;
				}
				else {
					if (this._watch_5__5 == null) goto code_r0x0292a2ac;
					bVar1 = Wardraft_Combat_HealthWatch.get_Shown(this._watch_5__5);
				}
				if (__this_00 != null) {
					Wardraft_Dev_DeathScreenSelfTest.Check(__this_00,bVar1,"watch shown while alive");
					pWVar16 = this.__8__1;
					if ((pWVar16 != null) && (pWVar16.core != null)) {
						iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar16.core);
						iVar7 = 5;
						if (iVar2 != 2) {
							iVar7 = 2;
						}
						pWVar16.other = iVar7;
						pWVar16 = this.__8__1;
						if ((pWVar16 != null) && (pWVar16.core != null)) {
							pSVar4 = Wardraft_Combat_CombatNetwork.PlayerName(pWVar16.core,pWVar16.other);
							bVar1 = System_String.IsNullOrEmpty(pSVar4);
							if (bVar1) {
								if (this.__8__1 == null) goto code_r0x0292a2ac;
								pSVar4 = System_Int32.ToString((int)this.__8__1 + 0x18);
								pSVar4 = System_String.Concat("Player ",pSVar4);
							}
							if (pSVar4 != null) {
								pSVar4 = System_String.ToUpperInvariant(pSVar4);
								this._upperName_5__6 = pSVar4;
								func_0x026009b8(&this._upperName_5__6,pSVar4);
								if (this.__8__1 != null)
								{
									pWVar13 = this.__8__1.core;
									pWVar15 = this._life_5__2;
									pGVar11 = this._loco_5__3;
									pWVar3 = this._me_5__4;
									pWVar12 = this._watch_5__5;
									pSVar4 = System_String.Concat(this._upperName_5__6," shot YOU in the head with a WREN 12");
									pWVar16 = this.__8__1;
									pSVar5 = func_0x02600c80(System_Action_TypeInfo);
									System_Action.ctor(pSVar5,pWVar16, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0_<RealDeaths>b__0__);
									pSVar6 = Wardraft_Dev_DeathScreenSelfTest.OneDeath(__this_00,pWVar13,pWVar15,pGVar11,pWVar3,pWVar12,true,pSVar4, pSVar5);
									this.__2__current = pSVar6;
									func_0x026009b8(&this.__2__current,pSVar6);
									this.__1__state = 3;
									return true;
								}
							}
						}
					}
				}
				goto code_r0x0292a2ac;
			case 3:
				pWVar16 = this.__8__1;
				this.__1__state = -1;
				if (pWVar16 == null) goto code_r0x0292a2ac;
				pWVar13 = pWVar16.core;
				pWVar15 = this._life_5__2;
				pGVar11 = this._loco_5__3;
				pWVar3 = this._me_5__4;
				pWVar12 = this._watch_5__5;
				pSVar5 = func_0x02600c80(System_Action_TypeInfo,method);
				System_Action.ctor(pSVar5,pWVar16, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0_<RealDeaths>b__1__);
				if (__this_00 == null) goto code_r0x0292a2ac;
				pSVar6 = Wardraft_Dev_DeathScreenSelfTest.OneDeath(__this_00,pWVar13,pWVar15,pGVar11,pWVar3,pWVar12,false, "YOU blew yourself up",pSVar5);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar7 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if (this.__8__1 == null) goto code_r0x0292a2ac;
				pWVar13 = this.__8__1.core;
				pWVar15 = this._life_5__2;
				pGVar11 = this._loco_5__3;
				pWVar3 = this._me_5__4;
				pWVar12 = this._watch_5__5;
				pSVar4 = System_String.Concat(this._upperName_5__6," killed YOU with a thrown knife");
				pWVar16 = this.__8__1;
				pSVar5 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar5,pWVar16, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0_<RealDeaths>b__2__);
				if (__this_00 == null) goto code_r0x0292a2ac;
				pSVar6 = Wardraft_Dev_DeathScreenSelfTest.OneDeath(__this_00,pWVar13,pWVar15,pGVar11,pWVar3,pWVar12,false,pSVar4,pSVar5);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar7 = 5;
				break;
			case 5:
				this.__1__state = -1;
				if (this.__8__1 == null) goto code_r0x0292a2ac;
				pWVar13 = this.__8__1.core;
				pWVar15 = this._life_5__2;
				pGVar11 = this._loco_5__3;
				pWVar3 = this._me_5__4;
				pWVar12 = this._watch_5__5;
				pSVar4 = System_String.Concat("YOU burned to death from ",this._upperName_5__6,"'s grenade");
				pWVar16 = this.__8__1;
				pSVar5 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar5,pWVar16, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c__DisplayClass22_0_<RealDeaths>b__3__);
				if (__this_00 == null) goto code_r0x0292a2ac;
				pSVar6 = Wardraft_Dev_DeathScreenSelfTest.OneDeath(__this_00,pWVar13,pWVar15,pGVar11,pWVar3,pWVar12,false,pSVar4,pSVar5);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar7 = 6;
				break;
			case 6:
				this.__1__state = -1;
				return false;
			}
			this.__1__state = iVar7;
			bVar1 = true;
		}
		else {
		LAB_02929e44:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_DeathScreenSelfTest_<RealDeaths>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class DeathScreenSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 897
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DeathScreenSelfTest <>4__this; // 0x20
	private NetworkDemoDriver <demo>5__2; // 0x28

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
		bool bVar2;
		System_Text_StringBuilder_o *pSVar3;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar4;
		Il2CppObject *arg0;
		System_String_o *pSVar5;
		System_Collections_IEnumerator_o *pSVar6;
		Wardraft_Dev_DeathScreenSelfTest_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_DeathCam_StaticFields *pWVar8;
		Wardraft_Dev_DeathScreenSelfTest_o *__this_00;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar9;
		int iStack_24;

		iVar1 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			pWVar8 = Wardraft_Combat_DeathCam_TypeInfo.static_fields;
			(pWVar8.InputOverride).value.y = 0.0;
			(pWVar8.InputOverride).hasValue = false;
			*(undefined3 *)&(pWVar8.InputOverride).field_0x1 = 0;
			(pWVar8.InputOverride).value.x = 0.0;
			pWVar4 = this._demo_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if (bVar2) {
				if (this._demo_5__2 == null) goto LAB_0292a7c4;
				UnityEngine_Behaviour.set_enabled(this._demo_5__2,true);
			}
			if (__this_00 != null) {
				pSVar3 = __this_00.report;
				pSVar5 = "ALL PASSED";
				if (__this_00.failures != 0) {
					iStack_24 = __this_00.failures;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
					pSVar5 = System_String.Format("{0} FAILED",arg0);
				}
				if (pSVar3 != null) {
					System_Text_StringBuilder.AppendLine(pSVar3,pSVar5);
					pSVar3 = __this_00.report;
					if (pSVar3 != null) {
						pSVar5 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_DeathScreenSelfTest._LastReport_k__BackingField = pSVar5;
						func_0x026009b8(Wardraft_Dev_DeathScreenSelfTest_TypeInfo.static_fields,pSVar5);
						iVar1 = __this_00.failures;
						if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar7 = Wardraft_Dev_DeathScreenSelfTest_TypeInfo;
						Wardraft_Dev_DeathScreenSelfTest._Failures_k__BackingField = iVar1;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Dev_DeathScreenSelfTest_TypeInfo;
						}
						pSVar5 = pWVar7.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar5);
						if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo);
						}
						Wardraft_Dev_DeathScreenSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		LAB_0292a7c4:
			ThrowNullReferenceException();
		}
		if (iVar1 == 1) {
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_0292a7c4;
			Wardraft_Dev_DeathScreenSelfTest.TextChecks(__this_00);
			Wardraft_Dev_DeathScreenSelfTest.NetworkChecks(__this_00);
			pSVar6 = Wardraft_Dev_DeathScreenSelfTest.RealDeaths(__this_00);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			this.__1__state = 2;
			bVar2 = true;
		}
		else if (iVar1 == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_DeathScreenSelfTest._Running_k__BackingField = true;
			if (__this_00 == null) goto LAB_0292a7c4;
			__this_00.failures = 0;
			pSVar3 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar3,"=== Death screen + death cam self-test ===\n");
			__this_00.report = pSVar3;
			func_0x026009b8(&__this_00.report,pSVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar9 = &this._demo_5__2;
			*ppWVar9 = pWVar4;
			func_0x026009b8(ppWVar9,pWVar4);
			bVar2 = UnityEngine_Object.op_Inequality(*ppWVar9,null);
			if (bVar2) {
				if (*ppWVar9 == null) goto LAB_0292a7c4;
				UnityEngine_Behaviour.set_enabled(*ppWVar9,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			bVar2 = false;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_DeathScreenSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class DeathScreenSelfTest : MonoBehaviour // TypeDefIndex: 898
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
		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_DeathScreenSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_DeathScreenSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_DeathScreenSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_DeathScreenSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_DeathScreenSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_DeathScreenSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_DeathScreenSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_DeathScreenSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_DeathScreenSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_DeathScreenSelfTest.Test(this,method);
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
		Wardraft_Dev_DeathScreenSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_DeathScreenSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_DeathScreenSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_DeathScreenSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_DeathScreenSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(DeathScreenSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		Wardraft_Dev_DeathScreenSelfTest__Test_d__16_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<Test>d__16_TypeInfo,method);
		Wardraft_Dev_DeathScreenSelfTest_<Test>d__16.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static string Name(int a)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		ppSVar1 = &"Ana";
		if (a != 3) {
			ppSVar1 = &"";
		}
		ppSVar2 = &"Bob";
		if (a != 2) {
			ppSVar2 = ppSVar1;
		}
		return *ppSVar2;
	}

	private void Expect(KillInfo k, string title, string what)
	{
		bool ok;
		System_Func_int__string__o *nameOf;
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *pSVar1;
		System_String_o *method_00;
		Wardraft_Combat_KillInfo_o WStack_90;
		Wardraft_Combat_KillInfo_o WStack_70;

		WStack_70.cause = k.cause;
		WStack_70.self = k.self;
		WStack_70.headshot = k.headshot;
		WStack_70._11_1_ = k.field_0xb;
		WStack_70.time = k.time;
		WStack_70.victim = k.victim;
		WStack_70.killer = k.killer;
		WStack_70.thrown = k.thrown;
		WStack_70._25_7_ = *(undefined7 *)&k.field_0x19;
		WStack_70.weapon = k.weapon;
		nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(nameOf,0x0, (longlong)Method_Wardraft_Dev_DeathScreenSelfTest_Name__,null);
		s = Wardraft_Combat_DeathScreenSettings.Get();
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
		}
		WStack_90.cause = WStack_70.cause;
		WStack_90.self = WStack_70.self;
		WStack_90.headshot = WStack_70.headshot;
		WStack_90._11_1_ = WStack_70._11_1_;
		WStack_90.time = WStack_70.time;
		WStack_90.victim = WStack_70.victim;
		WStack_90.killer = WStack_70.killer;
		WStack_90.thrown = WStack_70.thrown;
		WStack_90._25_7_ = WStack_70._25_7_;
		WStack_90.weapon = WStack_70.weapon;
		pSVar1 = Wardraft_Combat_DeathMessages.ForVictim(&WStack_90,nameOf,s);
		ok = System_String.op_Equality(pSVar1,title);
		method_00 = "\"";
		pSVar1 = System_String.Concat(what,": \"",pSVar1,"\"");
		Wardraft_Dev_DeathScreenSelfTest.Check(this,ok,pSVar1,method_00);
		return;
	}

	private void TextChecks()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		Il2CppType *pIVar3;
		bool bVar4;
		bool bVar5;
		long lVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		System_String_o *pSVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		System_Type_o *pSVar13;
		System_Reflection_FieldInfo_array *pSVar14;
		System_Type_o *right;
		MethodInfo *in_x4;
		ulong uVar15;
		System_Reflection_FieldInfo_o *pSVar16;
		uint uVar17;
		ulong uVar18;
		undefined8 *puVar19;
		Wardraft_Combat_KillInfo_o WStack_3d0;
		Wardraft_Combat_KillInfo_o WStack_3b0;
		undefined8 uStack_390;
		undefined8 uStack_388;
		undefined8 uStack_380;
		undefined8 uStack_378;
		undefined8 uStack_370;
		undefined8 uStack_368;
		undefined8 uStack_360;
		undefined8 uStack_358;
		undefined8 uStack_350;
		undefined8 uStack_348;
		undefined8 uStack_340;
		undefined8 uStack_338;
		undefined8 uStack_330;
		undefined8 uStack_328;
		undefined8 uStack_320;
		undefined8 uStack_318;
		Wardraft_Combat_KillInfo_o WStack_310;
		Wardraft_Combat_KillInfo_o WStack_2f0;
		Wardraft_Combat_KillInfo_o WStack_2d0;
		Wardraft_Combat_KillInfo_o WStack_2b0;
		Wardraft_Combat_KillInfo_o WStack_290;
		Wardraft_Combat_KillInfo_o WStack_270;
		Wardraft_Combat_KillInfo_o WStack_250;
		Wardraft_Combat_KillInfo_o WStack_230;
		Wardraft_Combat_KillInfo_o WStack_210;
		Wardraft_Combat_KillInfo_o WStack_1f0;
		Wardraft_Combat_KillInfo_o WStack_1d0;
		Wardraft_Combat_KillInfo_o WStack_1b0;
		Wardraft_Combat_KillInfo_o WStack_190;
		Wardraft_Combat_KillInfo_o WStack_170;
		Wardraft_Combat_KillInfo_o WStack_150;
		Wardraft_Combat_KillInfo_o WStack_130;
		Wardraft_Combat_KillInfo_o WStack_110;
		System_ValueTuple_object__object__o SStack_f0;
		System_ValueTuple_object__object__o SStack_e0;
		System_ValueTuple_object__object__o SStack_d0;
		System_ValueTuple_object__object__o SStack_c0;
		System_ValueTuple_object__object__o SStack_b0;
		Wardraft_Combat_KillInfo_o WStack_a0;
		Wardraft_Combat_DeathScreenSettings_o *pWStack_80;
		Wardraft_Dev_DeathScreenSelfTest_o *pWStack_78;

		WStack_a0.cause = 0;
		WStack_a0.self = false;
		WStack_a0.headshot = false;
		WStack_a0._11_1_ = 0;
		WStack_a0.time = 0.0;
		WStack_a0.victim = 0;
		WStack_a0.killer = 0;
		WStack_a0.thrown = false;
		WStack_a0._25_7_ = 0;
		WStack_a0.weapon = 0x0;
		pWStack_80 = 0x0;
		pWStack_78 = this;
		func_0x026009b8(&pWStack_78,this);
		if (this.report == null) goto LAB_02924c80;
		System_Text_StringBuilder.AppendLine(this.report,"-- A. every cause of death (one line)");
		lVar6 = func_0x02600adc(System_ValueTuple<string,_string>___TypeInfo,5);
		SStack_b0.Item2 = 0x0;
		SStack_b0.Item1 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_b0,"PistolData","an OG PISTOL", Method_System_ValueTuple<string,_string>__ctor__);
		if (lVar6 == 0) goto LAB_02924c80;
		if (*(int *)(lVar6 + 0x18) == 0) {
		LAB_02924c84:
			ThrowIndexOutOfRangeException();
		}
		*(Il2CppObject **)(lVar6 + 0x28) = SStack_b0.Item2;
		*(undefined8 *)(lVar6 + 0x20) = SStack_b0.Item1;
		func_0x026009b8((undefined8 *)(lVar6 + 0x20),0);
		SStack_c0.Item2 = 0x0;
		SStack_c0.Item1 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_c0,"TEC9Data","a TEC-9", Method_System_ValueTuple<string,_string>__ctor__);
		if (*(uint *)(lVar6 + 0x18) < 2) goto LAB_02924c84;
		*(Il2CppObject **)(lVar6 + 0x38) = SStack_c0.Item2;
		*(undefined8 *)(lVar6 + 0x30) = SStack_c0.Item1;
		func_0x026009b8((undefined8 *)(lVar6 + 0x30),0);
		SStack_d0.Item2 = 0x0;
		SStack_d0.Item1 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_d0,"Harrow12Data","a WREN 12", Method_System_ValueTuple<string,_string>__ctor__);
		if (*(uint *)(lVar6 + 0x18) < 3) goto LAB_02924c84;
		*(Il2CppObject **)(lVar6 + 0x48) = SStack_d0.Item2;
		*(undefined8 *)(lVar6 + 0x40) = SStack_d0.Item1;
		func_0x026009b8((undefined8 *)(lVar6 + 0x40),0);
		SStack_e0.Item2 = 0x0;
		SStack_e0.Item1 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_e0,"MartenC5Data","a C5", Method_System_ValueTuple<string,_string>__ctor__);
		if (*(uint *)(lVar6 + 0x18) < 4) goto LAB_02924c84;
		*(Il2CppObject **)(lVar6 + 0x58) = SStack_e0.Item2;
		*(undefined8 *)(lVar6 + 0x50) = SStack_e0.Item1;
		func_0x026009b8((undefined8 *)(lVar6 + 0x50),0);
		SStack_f0.Item2 = 0x0;
		SStack_f0.Item1 = 0x0;
		pSVar9 = Method_System_ValueTuple<string,_string>__ctor__;
		System_ValueTuple<object,_object>.ctor(&SStack_f0,"Taiga39Data","a JRACO", Method_System_ValueTuple<string,_string>__ctor__);
		if (*(uint *)(lVar6 + 0x18) < 5) goto LAB_02924c84;
		*(Il2CppObject **)(lVar6 + 0x68) = SStack_f0.Item2;
		*(undefined8 *)(lVar6 + 0x60) = SStack_f0.Item1;
		func_0x026009b8((undefined8 *)(lVar6 + 0x60),0);
		if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
			uVar18 = 0;
			uVar15 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
			puVar19 = (undefined8 *)(lVar6 + 0x28);
			ppSVar1 = &WStack_a0.weapon;
			do {
				if (uVar15 <= uVar18) goto LAB_02924c84;
				pSVar9 = puVar19[-1];
				pSVar10 = *puVar19;
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.victim = 1;
				WStack_a0.killer = 2;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.weapon = pSVar9;
				func_0x026009b8(ppSVar1,pSVar9);
				WStack_110.cause = WStack_a0.cause;
				WStack_110.self = WStack_a0.self;
				WStack_110.headshot = WStack_a0.headshot;
				WStack_110._11_1_ = WStack_a0._11_1_;
				WStack_110.time = WStack_a0.time;
				WStack_110.victim = WStack_a0.victim;
				WStack_110.killer = WStack_a0.killer;
				WStack_110.thrown = WStack_a0.thrown;
				WStack_110._25_7_ = WStack_a0._25_7_;
				WStack_110.weapon = WStack_a0.weapon;
				pSVar7 = System_String.Concat("BOB shot YOU with ",pSVar10);
				pSVar8 = System_String.Concat("shot, ",pSVar10);
				Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_110,pSVar7,pSVar8,in_x4);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.victim = 1;
				WStack_a0.killer = 2;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.weapon = pSVar9;
				func_0x026009b8(ppSVar1,pSVar9);
				WStack_a0.headshot = true;
				uVar12 = WStack_a0._8_8_;
				WStack_130.cause = WStack_a0.cause;
				WStack_130.self = WStack_a0.self;
				WStack_130.headshot = true;
				WStack_130._11_1_ = WStack_a0._11_1_;
				WStack_130.time = WStack_a0.time;
				WStack_130.victim = WStack_a0.victim;
				WStack_130.killer = WStack_a0.killer;
				WStack_130.thrown = WStack_a0.thrown;
				WStack_130._25_7_ = WStack_a0._25_7_;
				WStack_130.weapon = WStack_a0.weapon;
				WStack_a0._8_8_ = uVar12;
				pSVar7 = System_String.Concat("BOB shot YOU in the head with ",pSVar10);
				pSVar8 = System_String.Concat("headshot, ",pSVar10);
				Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_130,pSVar7,pSVar8,in_x4);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.victim = 1;
				WStack_a0.killer = 1;
				WStack_a0.cause = 0;
				WStack_a0.self = true;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.weapon = pSVar9;
				func_0x026009b8(ppSVar1,pSVar9);
				WStack_a0.headshot = true;
				uVar12 = WStack_a0._8_8_;
				WStack_150.cause = WStack_a0.cause;
				WStack_150.self = WStack_a0.self;
				WStack_150.headshot = true;
				WStack_150._11_1_ = WStack_a0._11_1_;
				WStack_150.time = WStack_a0.time;
				WStack_150.victim = WStack_a0.victim;
				WStack_150.killer = WStack_a0.killer;
				WStack_150.thrown = WStack_a0.thrown;
				WStack_150._25_7_ = WStack_a0._25_7_;
				WStack_150.weapon = WStack_a0.weapon;
				WStack_a0._8_8_ = uVar12;
				pSVar9 = System_String.Concat("own ",pSVar10);
				Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_150,"YOU shot yourself",pSVar9,in_x4);
				uVar15 = (ulong)*(uint *)(lVar6 + 0x18);
				uVar18 = uVar18 + 1;
				puVar19 = puVar19 + 2;
			} while ((long)uVar18 < (long)(int)*(uint *)(lVar6 + 0x18));
		}
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_Combat_DeathMessages.Article("AK");
		bVar4 = System_String.op_Equality(pSVar10,"an");
		if (bVar4) {
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Combat_DeathMessages.Article("Uzi");
			bVar4 = System_String.op_Equality(pSVar10,"an");
			if (!bVar4) goto joined_r0x02924480;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Combat_DeathMessages.Article("Pistol");
			bVar4 = System_String.op_Equality(pSVar10,"a");
			if (!bVar4) goto joined_r0x02924480;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Combat_DeathMessages.Article("Harrow 12");
			bVar4 = System_String.op_Equality(pSVar10,"a");
		}
		else {
		joined_r0x02924480:
			bVar4 = false;
		}
		if (this != null) {
			Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar4,"a / an by the gun name (an AK, an Uzi, a Pistol, a Harrow 12)",pSVar9);
			WStack_a0.weapon = "AK47Data";
			ppSVar1 = &WStack_a0.weapon;
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.cause = 0;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 2;
			func_0x026009b8(ppSVar1);
			WStack_170.cause = WStack_a0.cause;
			WStack_170.self = WStack_a0.self;
			WStack_170.headshot = WStack_a0.headshot;
			WStack_170._11_1_ = WStack_a0._11_1_;
			WStack_170.time = WStack_a0.time;
			WStack_170.victim = WStack_a0.victim;
			WStack_170.killer = WStack_a0.killer;
			WStack_170.thrown = WStack_a0.thrown;
			WStack_170._25_7_ = WStack_a0._25_7_;
			WStack_170.weapon = WStack_a0.weapon;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_170,"BOB shot YOU with an AK47","unlisted gun starting with a vowel",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 2;
			WStack_a0.cause = 0;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_190.cause = 0;
			WStack_190.self = false;
			WStack_190.headshot = false;
			WStack_190._11_1_ = 0;
			WStack_190.time = 0.0;
			WStack_190.victim = 1;
			WStack_190.killer = 2;
			WStack_190.thrown = false;
			WStack_190._25_7_ = 0;
			WStack_190.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_190,"BOB shot YOU","gun unknown",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 2;
			WStack_a0.cause = 1;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_1b0.cause = 1;
			WStack_1b0.self = false;
			WStack_1b0.headshot = false;
			WStack_1b0._11_1_ = 0;
			WStack_1b0.time = 0.0;
			WStack_1b0.victim = 1;
			WStack_1b0.killer = 2;
			WStack_1b0.thrown = false;
			WStack_1b0._25_7_ = 0;
			WStack_1b0.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_1b0,"BOB stabbed YOU to death","knife",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 2;
			WStack_a0.cause = 1;
			WStack_a0.self = false;
			WStack_a0.headshot = true;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_1d0.cause = 1;
			WStack_1d0.self = false;
			WStack_1d0.headshot = true;
			WStack_1d0._11_1_ = 0;
			WStack_1d0.time = 0.0;
			WStack_1d0.victim = 1;
			WStack_1d0.killer = 2;
			WStack_1d0.thrown = false;
			WStack_1d0._25_7_ = 0;
			WStack_1d0.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_1d0,"BOB stabbed YOU to death","knife to the head",in_x4);
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 2;
			WStack_a0.cause = 1;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_a0.thrown = true;
			WStack_a0._25_7_ = 0;
			WStack_1f0.cause = 1;
			WStack_1f0.self = false;
			WStack_1f0.headshot = false;
			WStack_1f0._11_1_ = 0;
			WStack_1f0.time = 0.0;
			WStack_1f0.victim = 1;
			WStack_1f0.killer = 2;
			WStack_1f0.thrown = true;
			WStack_1f0._25_7_ = 0;
			WStack_1f0.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_1f0,"BOB killed YOU with a thrown knife","thrown knife",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.cause = 2;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 3;
			WStack_210.cause = 2;
			WStack_210.self = false;
			WStack_210.headshot = false;
			WStack_210._11_1_ = 0;
			WStack_210.time = 0.0;
			WStack_210.victim = 1;
			WStack_210.killer = 3;
			WStack_210.thrown = false;
			WStack_210._25_7_ = 0;
			WStack_210.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_210,"ANA blew YOU up with a grenade","grenade",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 3;
			WStack_a0.cause = 3;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_230.cause = 3;
			WStack_230.self = false;
			WStack_230.headshot = false;
			WStack_230._11_1_ = 0;
			WStack_230.time = 0.0;
			WStack_230.victim = 1;
			WStack_230.killer = 3;
			WStack_230.thrown = false;
			WStack_230._25_7_ = 0;
			WStack_230.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_230,"YOU burned to death from ANA's grenade","someone's fire",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 1;
			WStack_a0.cause = 2;
			WStack_a0.self = true;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_250.cause = 2;
			WStack_250.self = true;
			WStack_250.headshot = false;
			WStack_250._11_1_ = 0;
			WStack_250.time = 0.0;
			WStack_250.victim = 1;
			WStack_250.killer = 1;
			WStack_250.thrown = false;
			WStack_250._25_7_ = 0;
			WStack_250.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_250,"YOU blew yourself up","own grenade",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 1;
			WStack_a0.cause = 3;
			WStack_a0.self = true;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_270.cause = 3;
			WStack_270.self = true;
			WStack_270.headshot = false;
			WStack_270._11_1_ = 0;
			WStack_270.time = 0.0;
			WStack_270.victim = 1;
			WStack_270.killer = 1;
			WStack_270.thrown = false;
			WStack_270._25_7_ = 0;
			WStack_270.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_270,"YOU burned to death","own fire",in_x4);
			WStack_a0.victim = 0;
			WStack_a0.killer = 0;
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.cause = 0;
			WStack_a0.self = true;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_290.cause = 0;
			WStack_290.self = true;
			WStack_290.headshot = false;
			WStack_290._11_1_ = 0;
			WStack_290.time = 0.0;
			WStack_290.victim = 0;
			WStack_290.killer = 0;
			WStack_290.thrown = false;
			WStack_290._25_7_ = 0;
			WStack_290.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_290,"YOU shot yourself","own bullet offline (actor 0)",in_x4);
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.weapon = 0x0;
			WStack_a0.cause = 4;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 0;
			WStack_2b0.cause = 4;
			WStack_2b0.self = false;
			WStack_2b0.headshot = false;
			WStack_2b0._11_1_ = 0;
			WStack_2b0.time = 0.0;
			WStack_2b0.victim = 1;
			WStack_2b0.killer = 0;
			WStack_2b0.thrown = false;
			WStack_2b0._25_7_ = 0;
			WStack_2b0.weapon = 0x0;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_2b0,"YOU fell to your death","unknown",in_x4);
			WStack_a0.weapon = "PistolData";
			WStack_a0.thrown = false;
			WStack_a0._25_7_ = 0;
			WStack_a0.cause = 0;
			WStack_a0.self = false;
			WStack_a0.headshot = false;
			WStack_a0._11_1_ = 0;
			WStack_a0.time = 0.0;
			WStack_a0.victim = 1;
			WStack_a0.killer = 7;
			func_0x026009b8(ppSVar1);
			WStack_2d0.cause = WStack_a0.cause;
			WStack_2d0.self = WStack_a0.self;
			WStack_2d0.headshot = WStack_a0.headshot;
			WStack_2d0._11_1_ = WStack_a0._11_1_;
			WStack_2d0.time = WStack_a0.time;
			WStack_2d0.victim = WStack_a0.victim;
			WStack_2d0.killer = WStack_a0.killer;
			WStack_2d0.thrown = WStack_a0.thrown;
			WStack_2d0._25_7_ = WStack_a0._25_7_;
			WStack_2d0.weapon = WStack_a0.weapon;
			Wardraft_Dev_DeathScreenSelfTest.Expect(this,&WStack_2d0,"PLAYER 7 shot YOU with an OG PISTOL","nameless killer",in_x4);
			if (this.report != null) {
				System_Text_StringBuilder.AppendLine(this.report,"-- A2. kill notice texts (killer side)");
				pWStack_80 = Wardraft_Combat_DeathScreenSettings.Get();
				func_0x026009b8(&pWStack_80,pWStack_80);
				WStack_a0.weapon = "MartenC5Data";
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				func_0x026009b8(ppSVar1);
				WStack_2f0.cause = WStack_a0.cause;
				WStack_2f0.self = WStack_a0.self;
				WStack_2f0.headshot = WStack_a0.headshot;
				WStack_2f0._11_1_ = WStack_a0._11_1_;
				WStack_2f0.time = WStack_a0.time;
				WStack_2f0.victim = WStack_a0.victim;
				WStack_2f0.killer = WStack_a0.killer;
				WStack_2f0.thrown = WStack_a0.thrown;
				WStack_2f0._25_7_ = WStack_a0._25_7_;
				WStack_2f0.weapon = WStack_a0.weapon;
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&WStack_2f0,"YOU KILLED BOB WITH A C5","gun",&pWStack_80);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.weapon = "Harrow12Data";
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				func_0x026009b8(ppSVar1);
				WStack_a0.headshot = true;
				uVar12 = WStack_a0._8_8_;
				WStack_310.cause = WStack_a0.cause;
				WStack_310.self = WStack_a0.self;
				WStack_310.headshot = true;
				WStack_310._11_1_ = WStack_a0._11_1_;
				WStack_310.time = WStack_a0.time;
				WStack_310.victim = WStack_a0.victim;
				WStack_310.killer = WStack_a0.killer;
				WStack_310.thrown = WStack_a0.thrown;
				WStack_310._25_7_ = WStack_a0._25_7_;
				WStack_310.weapon = WStack_a0.weapon;
				WStack_a0._8_8_ = uVar12;
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&WStack_310,"YOU KILLED BOB WITH A WREN 12","headshot (same text)",&pWStack_80);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.weapon = 0x0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				WStack_a0.cause = 1;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				uStack_328 = 1;
				uStack_330 = 0x100000002;
				uStack_318 = 0;
				uStack_320 = 0;
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&uStack_330,"YOU STABBED BOB TO DEATH","knife",&pWStack_80);
				WStack_a0.weapon = 0x0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				WStack_a0.cause = 1;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.thrown = true;
				WStack_a0._25_7_ = 0;
				uStack_348 = 1;
				uStack_350 = 0x100000002;
				uStack_338 = 1;
				uStack_340 = 0;
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&uStack_350,"YOU KILLED BOB WITH A THROWN KNIFE","thrown knife",&pWStack_80);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.weapon = 0x0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				WStack_a0.cause = 2;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				uStack_368 = 2;
				uStack_370 = 0x100000002;
				uStack_358 = 0;
				uStack_360 = 0;
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&uStack_370,"YOU BLEW UP BOB","grenade",&pWStack_80);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.weapon = 0x0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 1;
				WStack_a0.cause = 3;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				uStack_388 = 3;
				uStack_390 = 0x100000002;
				uStack_378 = 0;
				uStack_380 = 0;
				pSVar9 = "fire from my grenade";
				Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__K_19_0(this,&uStack_390,"BOB BURNED TO DEATH FROM YOUR GRENADE","fire from my grenade",&pWStack_80);
				WStack_a0.weapon = "MartenC5Data";
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				WStack_a0.victim = 2;
				WStack_a0.killer = 3;
				uVar11 = func_0x026009b8(ppSVar1);
				WStack_a0.headshot = true;
				uVar12 = WStack_a0._8_8_;
				WStack_3b0.cause = WStack_a0.cause;
				WStack_3b0.self = WStack_a0.self;
				WStack_3b0.headshot = true;
				WStack_3b0._11_1_ = WStack_a0._11_1_;
				WStack_3b0.time = WStack_a0.time;
				WStack_3b0.victim = WStack_a0.victim;
				WStack_3b0.killer = WStack_a0.killer;
				WStack_3b0.thrown = WStack_a0.thrown;
				WStack_3b0._25_7_ = WStack_a0._25_7_;
				WStack_3b0.weapon = WStack_a0.weapon;
				WStack_a0._8_8_ = uVar12;
				pSVar10 =  Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__F_19_1(uVar11,&WStack_3b0,&pWStack_80);
				bVar4 = System_String.op_Equality(pSVar10,"ANA shot BOB in the head with a C5");
				pSVar10 = System_String.Concat("feed: ",pSVar10);
				Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar4,pSVar10,pSVar9);
				WStack_a0.thrown = false;
				WStack_a0._25_7_ = 0;
				WStack_a0.weapon = "TEC9Data";
				WStack_a0.victim = 1;
				WStack_a0.killer = 2;
				WStack_a0.cause = 0;
				WStack_a0.self = false;
				WStack_a0.headshot = false;
				WStack_a0._11_1_ = 0;
				WStack_a0.time = 0.0;
				uVar12 = func_0x026009b8(ppSVar1);
				WStack_3d0.cause = WStack_a0.cause;
				WStack_3d0.self = WStack_a0.self;
				WStack_3d0.headshot = WStack_a0.headshot;
				WStack_3d0._11_1_ = WStack_a0._11_1_;
				WStack_3d0.time = WStack_a0.time;
				WStack_3d0.victim = WStack_a0.victim;
				WStack_3d0.killer = WStack_a0.killer;
				WStack_3d0.thrown = WStack_a0.thrown;
				WStack_3d0._25_7_ = WStack_a0._25_7_;
				WStack_3d0.weapon = WStack_a0.weapon;
				pSVar10 =  Wardraft_Dev_DeathScreenSelfTest.<TextChecks>g__F_19_1(uVar12,&WStack_3d0,&pWStack_80);
				bVar4 = System_String.op_Equality(pSVar10,"BOB shot YOU with a TEC-9");
				pSVar10 = System_String.Concat("feed (own death = death screen words): ",pSVar10);
				Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar4,pSVar10,pSVar9);
				pIVar3 = Wardraft_Combat_DeathScreenSettings_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar13 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
				if ((pSVar13 != null) && (pSVar14 = System_Type.GetFields(pSVar13), pSVar14 != null)) {
					uVar2 = (uint)pSVar14.Length;
					if ((int)uVar2 < 1) {
						bVar4 = true;
					}
					else {
						uVar17 = 0;
						bVar4 = true;
						do {
							if (uVar2 <= uVar17) goto LAB_02924c84;
							pSVar16 = pSVar14[(int)uVar17];
							if (pSVar16 == null) goto LAB_02924c80;
							pSVar13 =  (*(pSVar16.klass.vtable)._17_unknown.methodPtr) (pSVar16,(pSVar16.klass.vtable)._17_unknown.method);
							pIVar3 = string_var;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(System_Type_TypeInfo);
							}
							right = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
							bVar5 = System_Type.op_Equality(pSVar13,right);
							if (bVar5) {
								pSVar10 =  (*(pSVar16.klass.vtable)._25_unknown.methodPtr) (pSVar16,pWStack_80,(pSVar16.klass.vtable)._25_unknown.method);
								if ((pSVar10 != null) && (pSVar10.klass != string_TypeInfo)) {
									ThrowInvalidCastException();
								}
								pSVar7 = "";
								if (pSVar10 != null) {
									pSVar7 = pSVar10;
								}
								if ((pSVar7 == null) || (pSVar10 = System_String.ToUpperInvariant(pSVar7), pSVar10 == null)) goto LAB_02924c80;
								bVar5 = System_String.Contains(pSVar10,"HEADSHOT");
								bVar4 = (bool)(bVar4 & !bVar5);
							}
							uVar2 = (uint)pSVar14.Length;
							uVar17 = uVar17 + 1;
						} while ((int)uVar17 < (int)uVar2);
					}
					Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar4,"no 'headshot' wording in any text",pSVar9);
					return;
				}
			}
		}
		LAB_02924c80:
		ThrowNullReferenceException();
	}

	private void NetworkChecks()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		uint uVar6;
		float fVar7;
		long lVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		Il2CppType *pIVar11;
		System_String_o *format;
		undefined4 uVar12;
		undefined3 uVar13;
		undefined1 uVar14;
		undefined3 uVar15;
		undefined1 uVar16;
		bool bVar17;
		int iVar18;
		int iVar19;
		Wardraft_Dev_DeathScreenSelfTest_FakeTransport_o *__this_00;
		Wardraft_Dev_DeathScreenSelfTest_FakeTransport_o *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Func_int__GunData__o **ppSVar20;
		Wardraft_Combat_CombatNetwork_o *__this_03;
		System_Collections_Generic_List_CombatNetwork__o *pSVar21;
		Wardraft_Network_Items_NetWriter_o *__this_04;
		System_Byte_array *payload;
		Il2CppObject *pIVar22;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar23;
		VirtualInvokeData *pVVar24;
		Wardraft_Combat_DeathScreenSettings_o *pWVar25;
		System_Func_int__string__o *nameOf;
		Wardraft_Audio_GoreAudio_o *pWVar26;
		System_Predicate_AudioClip__o **ppSVar27;
		System_Object_array *args;
		System_Converter_AudioClip__string__o **ppSVar28;
		System_String_array *value;
		long lVar29;
		System_Type_o *pSVar30;
		System_Reflection_FieldInfo_o *left;
		System_Reflection_MethodInfo_o *left_00;
		undefined8 uVar31;
		MethodInfo *pMVar32;
		Wardraft_Combat_CombatNetwork_array *pWVar33;
		System_Collections_Generic_List_KillInfo__c *pSVar34;
		UnityEngine_Vector3_StaticFields *pUVar35;
		ulong uVar36;
		int *piVar37;
		char cVar38;
		Wardraft_Audio_SoundSet_o *pWVar39;
		System_Func_int__GunData__o *pSVar40;
		bool ok;
		System_Collections_Generic_List_KillInfo__o *pSVar41;
		Wardraft_Dev_DeathScreenSelfTest_o *pWVar42;
		UnityEngine_AudioClip_array *pUVar43;
		Wardraft_Dev_DeathScreenSelfTest___c_o *pWVar44;
		Wardraft_Dev_DeathScreenSelfTest_o *pWVar45;
		System_Predicate_object__o *pSVar46;
		byte bVar47;
		System_Converter_AudioClip__string__o *__this_05;
		byte bVar48;
		System_Nullable_int__o SVar49;
		undefined1 uVar50;
		undefined1 uVar51;
		undefined1 uVar52;
		undefined1 uVar53;
		undefined1 uVar54;
		undefined1 uVar55;
		undefined1 uVar56;
		undefined1 uVar57;
		undefined4 uVar60;
		undefined4 uVar61;
		float fStack_15c;
		float fStack_158;
		float fStack_154;
		System_Nullable_int__o SStack_150;
		undefined8 uStack_148;
		System_String_o *pSStack_140;
		bool bStack_138;
		undefined7 uStack_137;
		System_Nullable_int__o SStack_130;
		byte bStack_128;
		bool bStack_127;
		bool bStack_126;
		undefined1 uStack_125;
		float fStack_124;
		undefined1 uStack_120;
		undefined7 uStack_11f;
		bool bStack_118;
		undefined3 uStack_117;
		undefined1 uStack_114;
		undefined3 uStack_113;
		System_Nullable_int__o SStack_110;
		undefined8 uStack_108;
		System_String_o *pSStack_100;
		bool bStack_f8;
		undefined7 uStack_f7;
		System_Nullable_int__o SStack_f0;
		byte bStack_e8;
		undefined1 uStack_e7;
		byte bStack_e6;
		undefined5 uStack_e5;
		undefined1 uStack_e0;
		undefined7 uStack_df;
		bool bStack_d8;
		undefined7 uStack_d7;
		undefined3 uStack_c8;
		undefined1 uStack_c5;
		undefined3 uStack_c4;
		undefined3 uStack_c0;
		undefined1 uStack_bd;
		undefined3 uStack_bc;
		undefined7 uStack_b8;
		undefined1 uStack_b1;
		undefined7 uStack_b0;
		undefined7 uStack_a8;
		undefined1 uStack_a1;
		undefined7 uStack_a0;
		long lStack_98;
		undefined5 uVar58;
		undefined5 uVar59;

		lVar8 = tpidr_el0;
		lStack_98 = *(long *)(lVar8 + 0x28);
		uStack_a8._0_1_ = false;
		uStack_a8._1_1_ = false;
		uStack_a8._2_1_ = 0;
		uStack_a8._3_4_ = 0.0;
		uStack_a1 = 0;
		uStack_a0 = 0;
		uStack_c0 = 0;
		uVar15 = uStack_c0;
		uStack_bd = 0;
		uVar16 = uStack_bd;
		uStack_c0 = 0;
		uStack_bd = 0;
		uStack_bc = 0;
		uStack_b8._0_1_ = false;
		uStack_b8._1_1_ = false;
		uStack_b8._2_1_ = 0;
		uStack_b8._3_4_ = 0.0;
		uStack_b1 = 0;
		uStack_b0 = 0;
		uStack_c8 = 0;
		uVar13 = uStack_c8;
		uStack_c5 = 0;
		uVar14 = uStack_c5;
		uStack_c8 = 0;
		uStack_c5 = 0;
		uStack_c4 = 0;
		if (this.report == null) goto LAB_02926770;
		pMVar32 = 0x0;
		System_Text_StringBuilder.AppendLine(this.report,"-- B. cause over the network");
		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_FakeTransport_TypeInfo);
		Wardraft_Dev_DeathScreenSelfTest_FakeTransport.ctor(__this_00,2,pMVar32);
		__this_01 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_FakeTransport_TypeInfo);
		Wardraft_Dev_DeathScreenSelfTest_FakeTransport.ctor(__this_01,3,pMVar32);
		__this_02 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
		Wardraft_Combat_CombatNetwork.ctor(__this_02,__this_00,"TestA");
		if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar40 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_3;
		if (pSVar40 == null) {
			if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar44 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9;
			pSVar40 = func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
			System_Func<int,_object>.ctor(pSVar40,pWVar44, (longlong)Method_Wardraft_Dev_DeathScreenSelfTest_<>c_<NetworkChecks>b__21_3__, 0x0);
			ppSVar20 = &Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_3;
			*ppSVar20 = pSVar40;
			func_0x026009b8(ppSVar20,pSVar40);
		}
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if (__this_02 == null) goto LAB_02926770;
		__this_02.GunLookup = pSVar40;
		func_0x026009b8(&__this_02.GunLookup,pSVar40);
		__this_03 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
		Wardraft_Combat_CombatNetwork.ctor(__this_03,__this_01,"TestB");
		if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar40 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_4;
		if (pSVar40 == null) {
			if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar44 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9;
			pSVar40 = func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
			System_Func<int,_object>.ctor(pSVar40,pWVar44, (longlong)Method_Wardraft_Dev_DeathScreenSelfTest_<>c_<NetworkChecks>b__21_4__, 0x0);
			ppSVar20 = &Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_4;
			*ppSVar20 = pSVar40;
			func_0x026009b8(ppSVar20,pSVar40);
		}
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if (__this_03 == null) goto LAB_02926770;
		__this_03.GunLookup = pSVar40;
		func_0x026009b8(&__this_03.GunLookup,pSVar40);
		pMVar32 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if ((__this_00 == null) || (pSVar21 = __this_00.peers, pSVar21 == null)) goto LAB_02926770;
		pWVar33 = pSVar21._items;
		pSVar21._version = pSVar21._version + 1;
		if (pWVar33 == null) goto LAB_02926770;
		uVar6 = pSVar21._size;
		if (uVar6 < (uint)pWVar33.Length) {
			pSVar21._size = uVar6 + 1;
			pWVar33[(int)uVar6] = __this_03;
			func_0x026009b8(pWVar33.m_Items + (int)uVar6,__this_03);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar21,__this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar32 + 0x20) + 0xc0) + 0x70));
		}
		pMVar32 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if ((__this_01 == null) || (pSVar21 = __this_01.peers, pSVar21 == null)) goto LAB_02926770;
		pWVar33 = pSVar21._items;
		pSVar21._version = pSVar21._version + 1;
		if (pWVar33 == null) goto LAB_02926770;
		uVar6 = pSVar21._size;
		if (uVar6 < (uint)pWVar33.Length) {
			pSVar21._size = uVar6 + 1;
			pWVar33[(int)uVar6] = __this_02;
			func_0x026009b8(pWVar33.m_Items + (int)uVar6,__this_02);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar21,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar32 + 0x20) + 0xc0) + 0x70));
		}
		__this_04 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
		Wardraft_Network_Items_NetWriter.ctor(__this_04);
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if (__this_04 == null) goto LAB_02926770;
		Wardraft_Network_Items_NetWriter.Int(__this_04,2);
		Wardraft_Network_Items_NetWriter.Int(__this_04,3);
		Wardraft_Network_Items_NetWriter.ItemId(__this_04,0);
		Wardraft_Network_Items_NetWriter.ShortString(__this_04,"");
		Wardraft_Network_Items_NetWriter.UShort(__this_04,-0x7fff);
		Wardraft_Network_Items_NetWriter.Byte(__this_04,0);
		Wardraft_Network_Items_NetWriter.Byte(__this_04,100);
		Wardraft_Network_Items_NetWriter.Byte(__this_04,1);
		Wardraft_Network_Items_NetWriter.SmallVector(__this_04,UnityEngine_Vector3.zeroVector);
		Wardraft_Network_Items_NetWriter.Direction(__this_04,UnityEngine_Vector3.upVector);
		Wardraft_Network_Items_NetWriter.Vector3(__this_04,UnityEngine_Vector3.zeroVector);
		Wardraft_Network_Items_NetWriter.Byte(__this_04,1);
		Wardraft_Network_Items_NetWriter.Bool(__this_04,true);
		payload = Wardraft_Network_Items_NetWriter.ToArray(__this_04);
		Wardraft_Combat_CombatNetwork.OnMessage(__this_03,0xa1,2,payload);
		bVar48 = (__this_03._LocalLastDeath_k__BackingField).cause;
		SStack_f0._0_4_ = (__this_03._LocalLastDeath_k__BackingField).killer;
		bVar17 = (__this_03._LocalLastDeath_k__BackingField).thrown;
		pWVar42 = 0x0;
		if (__this_03._LocalDead_k__BackingField != false) {
			pWVar42 = this;
		}
		ok = false;
		pWVar45 = this;
		if ((bVar48 == 1) && (__this_03._LocalDead_k__BackingField != false)) {
			ok = (bVar17 & 1U) != 0 && SStack_f0._0_4_ == 2;
			pWVar45 = pWVar42;
		}
		fStack_154 = (float)CONCAT31(fStack_154._1_3_,bVar48);
		pIVar22 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,&fStack_154);
		fStack_158 = (float)(CONCAT31(fStack_158._1_3_,bVar17) & 0xffffff01);
		arg1 = func_0x02600b74(bool_TypeInfo,&fStack_158);
		arg2 = func_0x02600b74(int_TypeInfo,&SStack_f0);
		pSVar23 = System_String.Format("thrown knife Hit: B dead, cause {0}, thrown {1}, killer {2}",pIVar22,arg1,arg2);
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if (pWVar45 == null) goto LAB_02926770;
		Wardraft_Dev_DeathScreenSelfTest.Check(pWVar45,ok,pSVar23,arg2);
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if ((__this_02.Stats == null) || (pSVar41 = __this_02.Stats.feed, pSVar41 == null)) goto LAB_02926770;
		pSVar34 = pSVar41.klass;
		uVar1._0_1_ = (pSVar34._2).rank;
		uVar1._1_1_ = (pSVar34._2).minimumAlignment;
		uVar36 = (ulong)uVar1;
		if (uVar36 != 0) {
			piVar37 = &((pSVar34._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
					pVVar24 = &(pSVar34.vtable)._0_Equals + *piVar37;
					goto LAB_029257bc;
				}
				uVar36 = uVar36 - 1;
				piVar37 = piVar37 + 4;
			} while (uVar36 != 0);
		}
		pVVar24 = (VirtualInvokeData *) func_0x025e35b8(pSVar41, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		LAB_029257bc:
		iVar18 = (*pVVar24.methodPtr)(pSVar41,pVVar24.method);
		if (iVar18 < 1) {
			bVar48 = 0;
			bVar47 = 0;
			uStack_b0 = 0;
			uStack_b8._0_1_ = false;
			uStack_b8._1_1_ = false;
			uStack_b8._2_1_ = 0;
			uStack_b8._3_4_ = 0.0;
			uStack_b1 = 0;
			uStack_c8 = 0;
			uStack_c5 = 0;
			uStack_c4 = 0;
			SVar49.hasValue = false;
			SVar49._1_3_ = 0;
			SVar49.value = 0;
		}
		else {
			uVar13 = uStack_c8;
			uVar14 = uStack_c5;
			uVar15 = uStack_c0;
			uVar16 = uStack_bd;
			if ((__this_02.Stats == null) || (pSVar41 = __this_02.Stats.feed, pSVar41 == null)) goto LAB_02926770;
			pSVar34 = pSVar41.klass;
			uVar2._0_1_ = (pSVar34._2).rank;
			uVar2._1_1_ = (pSVar34._2).minimumAlignment;
			uVar36 = (ulong)uVar2;
			if (uVar36 != 0) {
				piVar37 = &((pSVar34._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
						pVVar24 = &(pSVar34.vtable)._0_Equals + *piVar37;
						goto LAB_02925858;
					}
					uVar36 = uVar36 - 1;
					piVar37 = piVar37 + 4;
				} while (uVar36 != 0);
			}
			pVVar24 = (VirtualInvokeData *) func_0x025e35b8(pSVar41, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		LAB_02925858:
			iVar18 = (*pVVar24.methodPtr)(pSVar41,pVVar24.method);
			pSVar34 = pSVar41.klass;
			uVar3._0_1_ = (pSVar34._2).rank;
			uVar3._1_1_ = (pSVar34._2).minimumAlignment;
			uVar36 = (ulong)uVar3;
			if (uVar36 != 0) {
				piVar37 = &((pSVar34._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
						pVVar24 = &(pSVar34.vtable)._0_Equals + *piVar37;
						goto LAB_029258b4;
					}
					uVar36 = uVar36 - 1;
					piVar37 = piVar37 + 4;
				} while (uVar36 != 0);
			}
			pVVar24 = (VirtualInvokeData *) func_0x025e35b8(pSVar41,System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo,0);
		LAB_029258b4:
			(*pVVar24.methodPtr)(&SStack_f0,pSVar41,iVar18 + -1,pVVar24.method);
			uStack_b8._1_1_ = (bool)bStack_e6;
			uStack_b8._0_1_ = (bool)uStack_e7;
			uStack_b8._2_5_ = uStack_e5;
			uStack_b1 = uStack_e0;
			uStack_b0 = uStack_df;
			uStack_c8 = SUB83(_bStack_d8,1);
			uStack_c5 = SUB81(_bStack_d8,4);
			uStack_c4 = SUB83(_bStack_d8,5);
			SVar49 = SStack_f0;
			bVar48 = bStack_d8;
			bVar47 = bStack_e8;
		}
		uStack_a8._0_1_ = uStack_b8._0_1_;
		uStack_a8._1_1_ = uStack_b8._1_1_;
		uStack_a8._2_1_ = uStack_b8._2_1_;
		uStack_a8._3_4_ = uStack_b8._3_4_;
		pWVar42 = 0x0;
		if ((bVar48 & 1) != 0) {
			pWVar42 = this;
		}
		uStack_a1 = uStack_b1;
		uStack_a0 = uStack_b0;
		uStack_c0 = uStack_c8;
		uStack_bd = uStack_c5;
		uStack_bc = uStack_c4;
		pWVar45 = this;
		if (((bVar48 & 1) == 0) || (bVar47 != 1)) {
		LAB_029259d0:
			pWVar42 = pWVar45;
			bVar17 = false;
		}
		else if (SVar49._0_4_ == 3) {
			pWVar45 = pWVar42;
			if (((__this_02._LastConfirmedKill_k__BackingField).thrown & 1U) == 0) goto LAB_029259d0;
			uVar50 = (__this_02._LastConfirmedKill_k__BackingField).cause;
			uVar52 = (__this_02._LastConfirmedKill_k__BackingField).self;
			uVar54 = (__this_02._LastConfirmedKill_k__BackingField).headshot;
			uVar56 = (__this_02._LastConfirmedKill_k__BackingField).field_0xb;
			uVar60 = (__this_02._LastConfirmedKill_k__BackingField).time;
			uVar58 = CONCAT41(uVar60,uVar56);
			SStack_f0 = *&__this_02._LastConfirmedKill_k__BackingField;
			bStack_d8 = (__this_02._LastConfirmedKill_k__BackingField).thrown;
			uStack_d7 = *(undefined7 *)&(__this_02._LastConfirmedKill_k__BackingField).field_0x19;
			pSVar23 = (__this_02._LastConfirmedKill_k__BackingField).weapon;
			uStack_e0 = SUB81(pSVar23,0);
			uStack_df = (undefined7)((ulong)pSVar23 >> 8);
			bStack_e8 = uVar50;
			uStack_e7 = uVar52;
			bStack_e6 = uVar54;
			uStack_e5 = uVar58;
			pWVar25 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
			}
			uStack_108._1_1_ = (bool)uStack_e7;
			uStack_108._0_1_ = bStack_e8;
			uStack_108._2_1_ = (bool)bStack_e6;
			uStack_108._3_5_ = uStack_e5;
			pSStack_100 = CONCAT71(uStack_df,uStack_e0);
			SStack_110 = SStack_f0;
			bStack_f8 = bStack_d8;
			uStack_f7 = uStack_d7;
			pSVar23 = Wardraft_Combat_DeathMessages.ForKiller(&SStack_110,"Ana",pWVar25);
			bVar17 = System_String.op_Equality(pSVar23,"YOU KILLED ANA WITH A THROWN KNIFE");
		}
		else {
			bVar17 = false;
		}
		bStack_127 = uStack_a8._0_1_;
		bStack_126 = uStack_a8._1_1_;
		uStack_125 = uStack_a8._2_1_;
		fStack_124 = uStack_a8._3_4_;
		uStack_120 = uStack_a1;
		uStack_11f = uStack_a0;
		uStack_114 = uStack_bd;
		uStack_117 = uStack_c0;
		uStack_113 = uStack_bc;
		SStack_130 = SVar49;
		bStack_128 = bVar47;
		bStack_118 = (bool)bVar48;
		pSVar23 = Wardraft_Combat_CombatNetwork.Describe(__this_02,&SStack_130);
		pMVar32 = 0x0;
		pSVar23 = System_String.Concat("A's machine gets the same death: \"",pSVar23,"\"");
		uVar13 = uStack_c8;
		uVar14 = uStack_c5;
		uVar15 = uStack_c0;
		uVar16 = uStack_bd;
		if (pWVar42 != null) {
			Wardraft_Dev_DeathScreenSelfTest.Check(pWVar42,bVar17,pSVar23,pMVar32);
			iVar18 = Wardraft_Audio_GoreAudio._SelfHeadshotsPlayed_k__BackingField;
			pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar9 = pUVar35.zeroVector;
			cVar38 = '\x01';
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
				cVar38 = cRam0000000005e09062;
			}
			UVar10 = pUVar35.forwardVector;
			if (cVar38 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09062 = '\x01';
				pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_02,100,3,1,0,UVar9,UVar10,pUVar35.zeroVector,0,false,"MartenC5Data", false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
			uVar13 = uStack_c8;
			uVar14 = uStack_c5;
			uVar15 = uStack_c0;
			uVar16 = uStack_bd;
			if ((__this_03.Stats != null) && (pSVar41 = __this_03.Stats.feed, pSVar41 != null)) {
				pSVar34 = pSVar41.klass;
				uVar4._0_1_ = (pSVar34._2).rank;
				uVar4._1_1_ = (pSVar34._2).minimumAlignment;
				uVar36 = (ulong)uVar4;
				if (uVar36 != 0) {
					piVar37 = &((pSVar34._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
							pVVar24 = &(pSVar34.vtable)._0_Equals + *piVar37;
							goto LAB_02925bb8;
						}
						uVar36 = uVar36 - 1;
						piVar37 = piVar37 + 4;
					} while (uVar36 != 0);
				}
				pVVar24 = (VirtualInvokeData *) func_0x025e35b8(pSVar41, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		LAB_02925bb8:
				iVar19 = (*pVVar24.methodPtr)(pSVar41,pVVar24.method);
				pSVar34 = pSVar41.klass;
				uVar5._0_1_ = (pSVar34._2).rank;
				uVar5._1_1_ = (pSVar34._2).minimumAlignment;
				uVar36 = (ulong)uVar5;
				if (uVar36 != 0) {
					piVar37 = &((pSVar34._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar37 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
							pVVar24 = &(pSVar34.vtable)._0_Equals + *piVar37;
							goto LAB_02925c14;
						}
						uVar36 = uVar36 - 1;
						piVar37 = piVar37 + 4;
					} while (uVar36 != 0);
				}
				pVVar24 = (VirtualInvokeData *) func_0x025e35b8(pSVar41,System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo, 0);
		LAB_02925c14:
				(*pVVar24.methodPtr)(&SStack_f0,pSVar41,iVar19 + -1,pVVar24.method);
				bVar47 = bStack_e6;
				pSVar23 = CONCAT71(uStack_df,uStack_e0);
				uVar12 = SStack_f0._0_4_;
				iVar19 = SStack_f0.value;
				bVar17 = System_String.op_Equality(pSVar23,"MartenC5Data");
				bVar48 = bVar47 & 1;
				if (bVar17) {
					if ((bVar47 & 1) == 0) {
						bVar17 = false;
					}
					else {
						bVar17 = iVar19 == 3 && uVar12 == 2;
						bVar48 = 1;
					}
				}
				else {
					bVar17 = false;
				}
				fStack_158 = (float)CONCAT31(fStack_158._1_3_,bVar48);
				pIVar22 = func_0x02600b74(bool_TypeInfo,&fStack_158);
				pMVar32 = 0x0;
				pSVar23 = System_String.Format("headshot + gun on the other machine: weapon '{0}', headshot {1}",pSVar23,pIVar22);
				uVar13 = uStack_c8;
				uVar14 = uStack_c5;
				uVar15 = uStack_c0;
				uVar16 = uStack_bd;
				if (this != null) {
					Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar17,pSVar23,pMVar32);
					uVar51 = (__this_02._LocalLastDeath_k__BackingField).cause;
					uVar53 = (__this_02._LocalLastDeath_k__BackingField).self;
					uVar55 = (__this_02._LocalLastDeath_k__BackingField).headshot;
					uVar57 = (__this_02._LocalLastDeath_k__BackingField).field_0xb;
					uVar61 = (__this_02._LocalLastDeath_k__BackingField).time;
					uVar59 = CONCAT41(uVar61,uVar57);
					SStack_f0 = *&__this_02._LocalLastDeath_k__BackingField;
					bStack_d8 = (__this_02._LocalLastDeath_k__BackingField).thrown;
					uStack_d7 = *(undefined7 *)&(__this_02._LocalLastDeath_k__BackingField).field_0x19;
					pSVar23 = (__this_02._LocalLastDeath_k__BackingField).weapon;
					uStack_e0 = SUB81(pSVar23,0);
					uStack_df = (undefined7)((ulong)pSVar23 >> 8);
					bStack_e8 = uVar51;
					uStack_e7 = uVar53;
					bStack_e6 = uVar55;
					uStack_e5 = uVar59;
					nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
					System_Func<int,_object>.ctor(nameOf,0x0, (longlong)Method_Wardraft_Dev_DeathScreenSelfTest_Name__, 0x0);
					pWVar25 = Wardraft_Combat_DeathScreenSettings.Get();
					if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
					}
					uStack_148._1_1_ = (bool)uStack_e7;
					uStack_148._0_1_ = bStack_e8;
					uStack_148._2_1_ = (bool)bStack_e6;
					uStack_148._3_5_ = uStack_e5;
					pSStack_140 = CONCAT71(uStack_df,uStack_e0);
					SStack_150 = SStack_f0;
					bStack_138 = bStack_d8;
					uStack_137 = uStack_d7;
					pSVar23 = Wardraft_Combat_DeathMessages.ForVictim(&SStack_150,nameOf,pWVar25);
					bVar17 = System_String.op_Equality(pSVar23,"ANA shot YOU in the head with a C5");
					pMVar32 = 0x0;
					pSVar23 = System_String.Concat("victim's screen: \"",pSVar23,"\"");
					Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar17,pSVar23,pMVar32);
					Wardraft_Dev_DeathScreenSelfTest.Check(this,Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField == iVar18,"someone else's headshot: no self-headshot gore sound", pMVar32);
					Wardraft_Combat_CombatNetwork.LocalRespawn(__this_03,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					iVar18 = Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField;
					pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar9 = pUVar35.zeroVector;
					cVar38 = '\x01';
					if (cRam0000000005e09133 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09133 = '\x01';
						pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
						cVar38 = cRam0000000005e09062;
					}
					UVar10 = pUVar35.forwardVector;
					if (cVar38 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09062 = '\x01';
						pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					pMVar32 = 0x1;
					Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_03,100,3,1,0,UVar9,UVar10,pUVar35.zeroVector,0,true,"PistolData",false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
					fVar7 = (float)(Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField - iVar18);
					fStack_154 = fVar7;
					pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_154);
					pSVar23 = System_String.Format("self headshot: gore sound on the shooter's + the other machine ({0} of 2)",pIVar22);
					Wardraft_Dev_DeathScreenSelfTest.Check(this,fVar7 == 2.8026e-45,pSVar23,pMVar32);
					pWVar26 = Wardraft_Audio_GoreAudio.Get();
					uVar13 = uStack_c8;
					uVar14 = uStack_c5;
					uVar15 = uStack_c0;
					uVar16 = uStack_bd;
					if ((pWVar26 != null) && (pWVar39 = pWVar26.selfHeadshot, pWVar39 != null)) {
						pUVar43 = pWVar39.clips;
						if ((pUVar43 == null) || ((int)pUVar43.Length < 2)) {
							bVar17 = false;
						}
						else {
							if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar46 =  Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_0;
							if (pSVar46 == null) {
								if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar44 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9;
								pSVar46 =  func_0x02600c80(System_Predicate<AudioClip>_TypeInfo);
								pMVar32 = 0x0;
								System_Predicate<object>.ctor(pSVar46,pWVar44, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c_<NetworkChecks>b__21_0__, 0x0);
								ppSVar27 = &Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_0;
								*ppSVar27 = pSVar46;
								func_0x026009b8(ppSVar27,pSVar46);
							}
							bVar17 = System_Array.TrueForAll<object>(pUVar43,pSVar46, Method_System_Array_TrueForAll<AudioClip>__);
							if (bVar17) {
								if (0.949 <= pWVar39.pitch * (1.0 - pWVar39.pitchRandom)) {
									if (pWVar39.pitch * (pWVar39.pitchRandom + 1.0) <= 1.051) {
										if (15.0 <= pWVar39.maxDistance) {
											pUVar43 = pWVar39.clips;
											if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar46 =  Wardraft_Dev_DeathScreenSelfTest_<>c. __9__21_1;
											if (pSVar46 == null) {
												if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar44 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9;
												pSVar46 =  func_0x02600c80(System_Predicate<AudioClip>_TypeInfo);
												pMVar32 = 0x0;
												System_Predicate<object>.ctor(pSVar46,pWVar44, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c_<NetworkChecks>b__21_1__,null);
												ppSVar27 = &Wardraft_Dev_DeathScreenSelfTest_<>c. __9__21_1;
												*ppSVar27 = pSVar46;
												func_0x026009b8(ppSVar27,pSVar46);
											}
											bVar17 = System_Array.TrueForAll<object>(pUVar43, pSVar46,  Method_System_Array_TrueForAll<AudioClip>__);
										}
										else {
											bVar17 = false;
										}
									}
									else {
										bVar17 = false;
									}
								}
								else {
									bVar17 = false;
								}
							}
							else {
								bVar17 = false;
							}
						}
						args = func_0x02600adc(object___TypeInfo,5);
						format = "gore set (squeezy tail cut, {0}): {1} variations, pitch {2:F2}-{3:F2}, heard to {4} m";
						pSVar23 = " / ";
						pUVar43 = pWVar39.clips;
						if (pUVar43 == null) {
							pUVar43 =  func_0x02600adc(UnityEngine_AudioClip___TypeInfo,0);
						}
						if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_05 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_2;
						if (__this_05 == null) {
							if ((Wardraft_Dev_DeathScreenSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar44 = Wardraft_Dev_DeathScreenSelfTest_<>c.__9;
							__this_05 =  func_0x02600c80(System_Converter<AudioClip,_string>_TypeInfo);
							pMVar32 = 0x0;
							System_Converter<object,_object>.ctor(__this_05,pWVar44, (longlong) Method_Wardraft_Dev_DeathScreenSelfTest_<>c_<NetworkChecks>b__21_2__, 0x0);
							ppSVar28 = &Wardraft_Dev_DeathScreenSelfTest_<>c.__9__21_2;
							*ppSVar28 = __this_05;
							func_0x026009b8(ppSVar28,__this_05);
						}
						value =  System_Array.ConvertAll<object,_object>(pUVar43, __this_05,  Method_System_Array_ConvertAll<AudioClip,_string>__);
						pSVar23 = System_String.Join(pSVar23,value);
						uVar13 = uStack_c8;
						uVar14 = uStack_c5;
						uVar15 = uStack_c0;
						uVar16 = uStack_bd;
						if (args != null) {
							if ((pSVar23 != null) && (lVar29 = func_0x02600b70(pSVar23,(((args.obj).klass)._1).element_class), lVar29 == 0)) {
		LAB_02926778:
								uVar31 = func_0x02600cac();
								FUN_02600b5c(uVar31,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar23;
								func_0x026009b8(args.m_Items,pSVar23);
								SStack_f0.hasValue = false;
								SStack_f0._1_3_ = 0;
								SStack_f0.value = 0;
								if (pWVar39.clips != null) {
									SStack_f0.hasValue = false;
									SStack_f0._1_3_ = 0;
									SStack_f0.value = 0;
									System_Nullable<int>.ctor(&SStack_f0,(int)pWVar39.clips.Length, Method_System_Nullable<int>__ctor__);
								}
								pIVar22 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_f0);
								if ((pIVar22 != null) && (lVar29 = func_0x02600b70(pIVar22,(((args.obj).klass)._1).element_class), lVar29 == 0)) goto LAB_02926778;
								if (1 < (uint)args.Length) {
									args[1] = pIVar22;
									func_0x026009b8(args.m_Items + 1,pIVar22);
									fStack_154 = pWVar39.pitch * (1.0 - pWVar39.pitchRandom);
									pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_154);
									if ((pIVar22 != null) && (lVar29 = func_0x02600b70(pIVar22,(((args.obj).klass)._1).element_class), lVar29 == 0)) goto LAB_02926778;
									if (2 < (uint)args.Length) {
										args[2] = pIVar22;
										func_0x026009b8(args.m_Items + 2,pIVar22);
										fStack_158 = pWVar39.pitch * (pWVar39.pitchRandom + 1.0);
										pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_158);
										if ((pIVar22 != null) && (lVar29 = func_0x02600b70(pIVar22,(((args.obj).klass)._1).element_class), lVar29 == 0)) goto LAB_02926778;
										if (3 < (uint)args.Length) {
											args[3] = pIVar22;
											func_0x026009b8(args.m_Items + 3,pIVar22);
											fStack_15c = pWVar39.maxDistance;
											pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_15c);
											if ((pIVar22 != null) && (lVar29 = func_0x02600b70(pIVar22,(((args.obj).klass)._1).element_class), lVar29 == 0)) goto LAB_02926778;
											if (4 < (uint)args.Length) {
												args[4] = pIVar22;
												func_0x026009b8(args.m_Items + 4,pIVar22);
												pSVar23 = System_String.Format(format,args);
												uVar13 = uStack_c8;
												uVar14 = uStack_c5;
												uVar15 = uStack_c0;
												uVar16 = uStack_bd;
												if (this != null) {
													Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar17,pSVar23,pMVar32);
													Wardraft_Combat_CombatNetwork.LocalRespawn(__this_02,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
													iVar18 = Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField;
													pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
													UVar9 = pUVar35.zeroVector;
													if (cRam0000000005e09137 == '\0') {
														func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
														cRam0000000005e09137 = '\x01';
														pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
														bVar17 = cRam0000000005e09062 == '\0';
													}
													else {
														bVar17 = false;
													}
													UVar10 = pUVar35.upVector;
													if (bVar17) {
														func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
														cRam0000000005e09062 = '\x01';
														pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
													}
													pMVar32 = 0x0;
													Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_02,200,2,0,1,UVar9,UVar10,pUVar35.zeroVector,2,true, 0x0,false,0, (Wardraft_Combat_Gore_GoreHit_o)0x0);
													Wardraft_Dev_DeathScreenSelfTest.Check(this,Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField == iVar18, "own grenade: no headshot gore",pMVar32);
													uVar13 = uStack_c8;
													uVar14 = uStack_c5;
													uVar15 = uStack_c0;
													uVar16 = uStack_bd;
													if (this.report != null) {
														System_Text_StringBuilder.AppendLine(this.report,"-- B2. no death grunts");
														pIVar11 = Wardraft_Audio_GoreAudio_var;
														if ((System_Type_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar30 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar11);
														uVar13 = uStack_c8;
														uVar14 = uStack_c5;
														uVar15 = uStack_c0;
														uVar16 = uStack_bd;
														if (pSVar30 != null) {
															left = System_Type.GetField(pSVar30,"deathGrunt");
															bVar17 = System_Reflection_FieldInfo.op_Equality(left,null);
															pIVar11 = Wardraft_Combat_DeathMessages_var;
															if (bVar17) {
																if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar30 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar11);
																uVar13 = uStack_c8;
																uVar14 = uStack_c5;
																uVar15 = uStack_c0;
																uVar16 = uStack_bd;
																if (pSVar30 == null) goto LAB_02926770;
																left_00 = System_Type.GetMethod(pSVar30,"WantsDeathGrunt");
																bVar17 = System_Reflection_MethodInfo.op_Equality(left_00,null);
															}
															else {
																bVar17 = false;
															}
															Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar17,"death grunt system removed (no grunt set, no grunt rule)",pMVar32);
															if (*(long *)(lVar8 + 0x28) != lStack_98) {
																FUN_05699c00();
															}
															return;
														}
													}
												}
												goto LAB_02926770;
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02926770:
		uStack_bd = uVar16;
		uStack_c0 = uVar15;
		uStack_c5 = uVar14;
		uStack_c8 = uVar13;
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(DeathScreenSelfTest.<RealDeaths>d__22))]
	private IEnumerator RealDeaths()
	{
		Wardraft_Dev_DeathScreenSelfTest__RealDeaths_d__22_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<RealDeaths>d__22_TypeInfo,method);
		Wardraft_Dev_DeathScreenSelfTest_<RealDeaths>d__22.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(DeathScreenSelfTest.<OneDeath>d__23))]
	private IEnumerator OneDeath(CombatNetwork core, LocalPlayerLife life, Player loco, PlayerCombatState me, HealthWatch watch, bool full, string title, Action kill)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathScreenSelfTest_<OneDeath>d__23_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		*(Wardraft_Combat_CombatNetwork_o **)&__this_00[1].field_0x10 = core;
		func_0x026009b8(&__this_00[1].field_0x10,core);
		__this_00[1].monitor = life;
		func_0x026009b8(&__this_00[1].monitor,life);
		__this_00[4].monitor = loco;
		func_0x026009b8(&__this_00[4].monitor,loco);
		*(Wardraft_Combat_PlayerCombatState_o **)&__this_00[3].field_0x10 = me;
		func_0x026009b8(&__this_00[3].field_0x10,me);
		__this_00[3].klass = watch;
		func_0x026009b8(__this_00 + 3,watch);
		*(bool *)&__this_00[4].klass = full;
		*(System_String_o **)&__this_00[2].field_0x10 = title;
		func_0x026009b8(&__this_00[2].field_0x10,title);
		__this_00[2].klass = kill;
		func_0x026009b8(__this_00 + 2,kill);
		return __this_00;
	}

	private void CheckWorldVisible(DeathScreen screen)
	{
		Wardraft_Dev_DeathScreenSelfTest_o *pWVar1;
		float fVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Combat_DeathScreenSettings_o *pWVar6;
		Wardraft_Combat_ScreenFx_o *x;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		Il2CppObject *arg2;
		System_String_o *pSVar9;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_RenderTexture_o *pUVar10;
		UnityEngine_Texture2D_o *__this_01;
		UnityEngine_Color_array *pUVar11;
		long lVar12;
		uint uVar13;
		ulong uVar14;
		long lVar15;
		float *pfVar16;
		UnityEngine_Object_o *x_00;
		ulong uVar17;
		Wardraft_Dev_DeathScreenSelfTest_o *pWVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fStack_9c;
		float fStack_98;
		float fStack_94;

		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if (pWVar6 != null) {
			x_00 = pWVar6.desaturateMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				if (x_00 == null) goto LAB_0292707c;
				iVar5 = UnityEngine_Material.get_passCount(x_00);
				bVar3 = iVar5 == 1;
			}
			else {
				bVar3 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			fVar22 = 1.0;
			if (bVar4) {
				if ((screen == null) || (x_00 == null)) goto LAB_0292707c;
				fVar22 = screen.grey;
				bVar4 = UnityEngine_Material.HasProperty(x_00,"_Strength");
				fVar19 = 1.0;
				if (bVar4) {
					fVar19 = UnityEngine_Material.GetFloat(x_00,"_Strength");
				}
				fVar22 = fVar22 * fVar19;
			}
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_ScreenFx.Get();
			pWVar1 = 0x0;
			if (bVar3) {
				pWVar1 = this;
			}
			bVar4 = false;
			pWVar18 = this;
			if ((fVar22 < 0.8) && (bVar3)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				pWVar18 = pWVar1;
				if (bVar4) {
					bVar4 = true;
				}
				else {
					if (x == null) goto LAB_0292707c;
					bVar4 = x.fade < 0.01;
				}
			}
			fStack_98 = (float)CONCAT31(fStack_98._1_3_,bVar3);
			pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_98);
			fStack_94 = fVar22;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_94);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			pSVar9 = "dead: grey overlay is see-through (no GrabPass {0}, overlay alpha {1:F2}), no fade to black ({2:F2})";
			fVar22 = 0.0;
			if (bVar3) {
				if (x == null) goto LAB_0292707c;
				fVar22 = x.fade;
			}
			fStack_94 = fVar22;
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_94);
			pSVar9 = System_String.Format(pSVar9,pIVar7,pIVar8,arg2);
			if (pWVar18 != null) {
				Wardraft_Dev_DeathScreenSelfTest.Check(pWVar18,bVar4,pSVar9,arg2);
				__this_00 = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
				if (bVar3) {
					bVar3 = false;
					pSVar9 = "no main camera";
		LAB_02927048:
					Wardraft_Dev_DeathScreenSelfTest.Check(this,bVar3,pSVar9,arg2);
					return;
				}
				value = UnityEngine_RenderTexture.GetTemporary(0x100,0x90,0x18);
				if (__this_00 != null) {
					pUVar10 = UnityEngine_Camera.get_targetTexture(__this_00);
					UnityEngine_Camera.set_targetTexture(__this_00,value);
					UnityEngine_Camera.Render(__this_00);
					UnityEngine_Camera.set_targetTexture(__this_00,pUVar10);
					pUVar10 = UnityEngine_RenderTexture.get_active();
					UnityEngine_RenderTexture.set_active(value);
					__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(__this_01,0x100,0x90,3,false);
					if (__this_01 != null) {
						UnityEngine_Texture2D.ReadPixels(__this_01,(UnityEngine_Rect_o)(ZEXT816(0x4310000043800000) << 0x40),0,0);
						UnityEngine_RenderTexture.set_active(pUVar10);
						UnityEngine_RenderTexture.ReleaseTemporary(value);
						pUVar11 = UnityEngine_Texture2D.GetPixels(__this_01);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(__this_01);
						if (pUVar11 != null) {
							uVar14 = pUVar11.Length & 0xffffffff;
							if ((int)pUVar11.Length < 1) {
								fVar22 = 0.0;
								fVar21 = 0.0;
								fVar19 = 0.0;
							}
							else {
								uVar17 = 0;
								fVar19 = 0.0;
								fVar21 = 0.0;
								fVar22 = 0.0;
								do {
									if (uVar14 <= uVar17) {
		LAB_02927078:
										ThrowIndexOutOfRangeException();
									}
									fVar24 = pUVar11[uVar17].r;
									fVar23 = pUVar11[uVar17].g;
									fVar25 = pUVar11[uVar17].b;
									lVar12 = func_0x02600adc(float___TypeInfo,3);
									if (lVar12 == 0) goto LAB_0292707c;
									uVar13 = (uint)*(ulong *)(lVar12 + 0x18);
									if (((uVar13 == 0) || (*(float *)(lVar12 + 0x20) = fVar24, uVar13 == 1)) || (*(float *)(lVar12 + 0x24) = fVar23, uVar13 < 3)) goto LAB_02927078;
									*(float *)(lVar12 + 0x28) = fVar25;
									fVar26 = fVar24;
									if (1 < (int)uVar13) {
										fVar26 = fVar23;
										if (fVar23 <= fVar24) {
											fVar26 = fVar24;
										}
										lVar15 = (*(ulong *)(lVar12 + 0x18) & 0xffffffff) - 2;
										if (lVar15 != 0) {
											pfVar16 = (float *)(lVar12 + 0x28);
											do {
												fVar20 = *pfVar16;
												if (*pfVar16 <= fVar26) {
													fVar20 = fVar26;
												}
												fVar26 = fVar20;
												lVar15 = lVar15 + -1;
												pfVar16 = pfVar16 + 1;
											} while (lVar15 != 0);
										}
									}
									lVar12 = func_0x02600adc(float___TypeInfo,3);
									if (lVar12 == 0) goto LAB_0292707c;
									uVar13 = (uint)*(ulong *)(lVar12 + 0x18);
									if (((uVar13 == 0) || (*(float *)(lVar12 + 0x20) = fVar24, uVar13 == 1)) || (*(float *)(lVar12 + 0x24) = fVar23, uVar13 < 3)) goto LAB_02927078;
									*(float *)(lVar12 + 0x28) = fVar25;
									fVar20 = fVar24;
									if (1 < (int)uVar13) {
										fVar20 = fVar23;
										if (fVar24 <= fVar23) {
											fVar20 = fVar24;
										}
										lVar15 = (*(ulong *)(lVar12 + 0x18) & 0xffffffff) - 2;
										if (lVar15 != 0) {
											pfVar16 = (float *)(lVar12 + 0x28);
											do {
												fVar2 = *pfVar16;
												if (fVar20 <= *pfVar16) {
													fVar2 = fVar20;
												}
												fVar20 = fVar2;
												lVar15 = lVar15 + -1;
												pfVar16 = pfVar16 + 1;
											} while (lVar15 != 0);
										}
									}
									uVar13 = (uint)pUVar11.Length;
									uVar14 = (ulong)uVar13;
									fVar23 = fVar24 * 0.299 + fVar23 * 0.587 + fVar25 * 0.114;
									uVar17 = uVar17 + 1;
									fVar22 = fVar22 + fVar23;
									fVar21 = fVar21 + fVar23 * fVar23;
									fVar19 = fVar19 + (fVar26 - fVar20);
								} while ((long)uVar17 < (long)(int)uVar13);
							}
							fVar23 = (float)(int)uVar14;
							fVar22 = fVar22 / fVar23;
							fVar21 = fVar21 / fVar23 - fVar22 * fVar22;
							if (fVar21 <= 0.0) {
								fVar21 = 0.0;
							}
							fStack_94 = fVar22;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_94);
							fStack_98 = SQRT(fVar21);
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_98);
							fStack_9c = fVar19 / fVar23;
							arg2 = func_0x02600b74(float_TypeInfo,&fStack_9c);
							pSVar9 = System_String.Format("dead: the camera sees the world (mean brightness {0:F2}, contrast {1:F3}, colour {2:F3})",pIVar7,pIVar8,arg2);
							if (this != null) {
								bVar3 = 0.12 < fVar22 && 0.02 < SQRT(fVar21);
								goto LAB_02927048;
							}
						}
					}
				}
			}
		}
		LAB_0292707c:
		ThrowNullReferenceException();
	}

	private static void MakeObstacles(DeathCam cam, out GameObject wall, out GameObject roof)
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		undefined4 uVar4;
		float fVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o UVar20;

		if (cam != null) {
			uVar4 = (cam._CorpseCenter_k__BackingField).x;
			uVar6 = (cam._CorpseCenter_k__BackingField).y;
			fVar15 = (cam._CorpseCenter_k__BackingField).z;
			uVar12 = (cam.camSpot).x;
			uVar13 = (cam.camSpot).y;
			fVar14 = (cam.camSpot).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar17 = (pUVar3.upVector).x;
			uVar18 = (pUVar3.upVector).y;
			fVar16 = (pUVar3.upVector).z;
			fVar14 = fVar14 - fVar15;
			fVar8 = (float)uVar12 - (float)uVar4;
			fVar10 = (float)uVar13 - (float)uVar6;
			fVar5 = fVar16 * fVar16 + (float)uVar17 * (float)uVar17 + (float)uVar18 * (float)uVar18;
			if (UnityEngine_Mathf.Epsilon <= fVar5) {
				fVar7 = fVar14 * fVar16 + fVar8 * (float)uVar17 + fVar10 * (float)uVar18;
				fVar8 = fVar8 - ((float)uVar17 * fVar7) / fVar5;
				fVar10 = fVar10 - ((float)uVar18 * fVar7) / fVar5;
				fVar14 = fVar14 - (fVar16 * fVar7) / fVar5;
			}
			if (fVar8 * fVar8 + fVar10 * fVar10 + fVar14 * fVar14 < 0.0001) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar3.forwardVector).x;
				fVar10 = (pUVar3.forwardVector).y;
				fVar14 = (pUVar3.forwardVector).z;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar16 = SQRT(fVar14 * fVar14 + fVar8 * fVar8 + fVar10 * fVar10);
			if (fVar16 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar3.zeroVector).x;
				fVar10 = (pUVar3.zeroVector).y;
				fVar14 = (pUVar3.zeroVector).z;
			}
			else {
				fVar8 = fVar8 / fVar16;
				fVar10 = fVar10 / fVar16;
				fVar14 = fVar14 / fVar16;
			}
			UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f9c61aa) << 0x20));
			UVar19.y = fVar10;
			UVar19.x = fVar8;
			UVar19.z = fVar14;
			UVar19 = UnityEngine_Quaternion.op_Multiply(UVar20,UVar19);
			pUVar1 = UnityEngine_GameObject.CreatePrimitive(3);
			*wall = pUVar1;
			func_0x026009b8(wall,pUVar1);
			if (*wall != null) {
				UnityEngine_Object.set_name(*wall,"[DeathCamTestWall]");
				if (*wall != null) {
					UnityEngine_GameObject.set_layer(*wall,0);
					if (*wall != null) {
						pUVar2 = UnityEngine_GameObject.get_transform(*wall);
						if (pUVar2 != null) {
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar9 = (pUVar3.upVector).x;
							uVar11 = (pUVar3.upVector).y;
							value.x = (float)uVar4 + UVar19.x * 1.1 + (float)uVar9 * 0.8;
							value.z = fVar15 + UVar19.z * 1.1 + (pUVar3.upVector).z * 0.8;
							value.y = (float)uVar6 + UVar19.y * 1.1 + (float)uVar11 * 0.8;
							UnityEngine_Transform.set_position(pUVar2,value);
							if (*wall != null) {
								pUVar2 = UnityEngine_GameObject.get_transform(*wall);
								UVar20 = UnityEngine_Quaternion.LookRotation(UVar19,UnityEngine_Vector3.upVector);
								if (pUVar2 != null) {
									UnityEngine_Transform.set_rotation(pUVar2,UVar20);
									if ((*wall != null) && (pUVar2 = UnityEngine_GameObject.get_transform(*wall), pUVar2 != null)) {
										value_00.z = 0.2;
										value_00.x = 3.0;
										value_00.y = 3.0;
										UnityEngine_Transform.set_localScale(pUVar2,value_00);
										pUVar1 = UnityEngine_GameObject.CreatePrimitive(3);
										*roof = pUVar1;
										func_0x026009b8(roof,pUVar1);
										if (*roof != null) {
											UnityEngine_Object.set_name(*roof,"[DeathCamTestRoof]");
											if (*roof != null) {
												UnityEngine_GameObject.set_layer(*roof,0);
												if (*roof != null) {
													pUVar2 = UnityEngine_GameObject.get_transform(*roof);
													if (pUVar2 != null) {
														pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
														value_01.z = fVar15 + (pUVar3.upVector).z * 1.6;
														value_01.y = (float)uVar6 + (pUVar3.upVector).y * 1.6;
														value_01.x = (float)uVar4 + (pUVar3.upVector).x * 1.6;
														UnityEngine_Transform.set_position(pUVar2,value_01);
														if ((*roof != null) && (pUVar2 = UnityEngine_GameObject.get_transform(*roof), pUVar2 != null)) {
															value_02.z = 8.0;
															value_02.x = 8.0;
															value_02.y = 0.2;
															UnityEngine_Transform.set_localScale(pUVar2,value_02);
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
		Wardraft_Dev_DeathScreenSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_DeathScreenSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_DeathScreenSelfTest_TypeInfo.static_fields;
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
	private void <TextChecks>g__K|19_0(KillInfo k, string want, string what, ref DeathScreenSelfTest.<>c__DisplayClass19_0 )
	{
		bool ok;
		System_String_o *pSVar1;
		System_String_array *values;
		MethodInfo *method;
		Wardraft_Combat_DeathScreenSettings_o *s;
		Wardraft_Combat_KillInfo_o WStack_80;
		Wardraft_Combat_KillInfo_o WStack_60;

		WStack_60._8_8_ = param_2[1];
		WStack_60._0_8_ = *param_2;
		WStack_60._24_8_ = param_2[3];
		WStack_60.weapon = param_2[2];
		s = *param_5;
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method = 0x0;
		WStack_80.cause = WStack_60.cause;
		WStack_80.self = WStack_60.self;
		WStack_80.headshot = WStack_60.headshot;
		WStack_80._11_1_ = WStack_60._11_1_;
		WStack_80.time = WStack_60.time;
		WStack_80.victim = WStack_60.victim;
		WStack_80.killer = WStack_60.killer;
		WStack_80.thrown = WStack_60.thrown;
		WStack_80._25_7_ = WStack_60._25_7_;
		WStack_80.weapon = WStack_60.weapon;
		pSVar1 = Wardraft_Combat_DeathMessages.ForKiller(&WStack_80,"Bob",s);
		ok = System_String.op_Equality(pSVar1,param_3);
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "notice, ";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = param_4;
					func_0x026009b8(values.m_Items + 1,param_4);
					if (2 < (uint)values.Length) {
						values[2] = ": \"";
						func_0x026009b8(values.m_Items + 2);
						if (3 < (uint)values.Length) {
							values[3] = pSVar1;
							func_0x026009b8(values.m_Items + 3,pSVar1);
							if (4 < (uint)values.Length) {
								values[4] = "\"";
								func_0x026009b8();
								pSVar1 = System_String.Concat(values);
								Wardraft_Dev_DeathScreenSelfTest.Check(param_1,ok,pSVar1,method);
								return;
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
	private string <TextChecks>g__F|19_1(KillInfo k, ref DeathScreenSelfTest.<>c__DisplayClass19_0 )
	{
		System_Func_int__string__o *nameOf;
		Wardraft_Combat_DeathScreenSettings_o *s;
		Wardraft_Combat_KillInfo_o WStack_80;
		Wardraft_Combat_KillInfo_o WStack_60;

		WStack_60._8_8_ = param_2[1];
		WStack_60._0_8_ = *param_2;
		WStack_60._24_8_ = param_2[3];
		WStack_60.weapon = param_2[2];
		nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(nameOf,0x0, (longlong)Method_Wardraft_Dev_DeathScreenSelfTest_Name__,null);
		s = *param_3;
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_80.cause = WStack_60.cause;
		WStack_80.self = WStack_60.self;
		WStack_80.headshot = WStack_60.headshot;
		WStack_80._11_1_ = WStack_60._11_1_;
		WStack_80.time = WStack_60.time;
		WStack_80.victim = WStack_60.victim;
		WStack_80.killer = WStack_60.killer;
		WStack_80.thrown = WStack_60.thrown;
		WStack_80._25_7_ = WStack_60._25_7_;
		WStack_80.weapon = WStack_60.weapon;
		Wardraft_Combat_DeathMessages.Feed(&WStack_80,1,nameOf,s);
		return;
	}
}

