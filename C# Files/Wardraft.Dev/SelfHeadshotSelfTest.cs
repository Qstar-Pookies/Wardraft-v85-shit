// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SelfHeadshotSelfTest.<>c__DisplayClass30_0 // TypeDefIndex: 1443
{
	// Fields
	public PropertyInfo protProp; // 0x10
	public CombatNetwork core; // 0x18
	public ShotInfo last; // 0x20
	public int fired; // 0x5C
	public Random rnd; // 0x60
	public Gun gun; // 0x68

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Burst>g__Protect|0()
	{
		System_Reflection_PropertyInfo_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *obj;
		Il2CppObject *value;
		float fStack_24;

		__this_00 = this.protProp;
		obj = this.core;
		fStack_24 = UnityEngine_Time.get_time();
		fStack_24 = fStack_24 + 999.0;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (__this_00 != null) {
			System_Reflection_PropertyInfo.SetValue(__this_00,obj,value);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Burst>b__1(Gun _)
	{
		System_Reflection_PropertyInfo_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *obj;
		Il2CppObject *value;
		float fStack_24;

		__this_00 = this.protProp;
		obj = this.core;
		fStack_24 = UnityEngine_Time.get_time();
		fStack_24 = fStack_24 + 999.0;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (__this_00 != null) {
			System_Reflection_PropertyInfo.SetValue(__this_00,obj,value);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Burst>b__2(ShotInfo s)
	{
		func_0x05699b30(&this.last,s,0x3c);
		this.fired = this.fired + 1;
		return;
	}

	internal float <Burst>g__J|3(float a)
	{
		double dVar1;
		System_Random_o *pSVar2;

		pSVar2 = this.rnd;
		if (pSVar2 != null) {
			dVar1 = (double)(*(pSVar2.klass.vtable)._8_NextDouble.methodPtr) (pSVar2,(pSVar2.klass.vtable)._8_NextDouble.method);
			return ((float)dVar1 + (float)dVar1 + -1.0) * a;
		}
		ThrowNullReferenceException();
	}

	internal Vector3 <Burst>g__Tip|4(ref SelfHeadshotSelfTest.<>c__DisplayClass30_1 )
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		long lVar3;
		UnityEngine_Object_o *x;
		undefined8 uStack_30;
		undefined4 uStack_28;

		lVar3 = *(long *)(param_1 + 0x68);
		if (lVar3 == 0) {
		LAB_02aff7dc:
			ThrowNullReferenceException();
		}
		if (*param_2 == '\0') {
			pUVar2 = *(UnityEngine_Transform_o **)(lVar3 + 0x28);
			if (pUVar2 == null) goto LAB_02aff7dc;
		}
		else {
			x = *(UnityEngine_Object_o **)(lVar3 + 0x58);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (*(UnityEngine_Component_o **)(lVar3 + 0x58) == null) goto LAB_026cf4f8;
				pUVar2 = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(lVar3 + 0x58));
			}
			else {
				pUVar2 = *(UnityEngine_Transform_o **)(lVar3 + 0x28);
			}
			if (pUVar2 == null) {
		LAB_026cf4f8:
				ThrowNullReferenceException();
			}
		}
		uStack_28 = 0;
		uStack_30 = 0;
		if (pcRam0000000005e1b320 == (code *)0x0) {
			pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
		}
		(*pcRam0000000005e1b320)(pUVar2,&uStack_30);
		return (undefined4)uStack_30;
	}
}

// Namespace: 
[CompilerGenerated]
private struct SelfHeadshotSelfTest.<>c__DisplayClass30_1 // TypeDefIndex: 1444
{
	// Fields
	public bool bore; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class SelfHeadshotSelfTest.<>c__DisplayClass31_0 // TypeDefIndex: 1445
{
	// Fields
	public Gun gun; // 0x10
	public int shots; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Case>b__0(Gun x)
	{
		bool bVar1;
		Wardraft_Weapons_Gun_o *y;

		y = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,y);
		if (bVar1) {
			this.shots = this.shots + 1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SelfHeadshotSelfTest.<Burst>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1446
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string key; // 0x20
	public int shots; // 0x28
	private SelfHeadshotSelfTest.<>c__DisplayClass30_0 <>8__1; // 0x30
	private SelfHeadshotSelfTest.<>c__DisplayClass30_1 <>8__2; // 0x38
	private StringBuilder <sb>5__2; // 0x40
	private PlayerCombatState <me>5__3; // 0x48
	private ItemNetwork <net>5__4; // 0x50
	private HandGrabber <left>5__5; // 0x58
	private HandGrabber <right>5__6; // 0x60
	private Action<Gun> <reProtect>5__7; // 0x68
	private NetworkedGrabbable <g>5__8; // 0x70
	private Action<ShotInfo> <onFired>5__9; // 0x78
	private GunData <data>5__10; // 0x80
	private int[] <>7__wrap10; // 0x88
	private int <>7__wrap11; // 0x90
	private int <mode>5__13; // 0x94
	private int <head>5__14; // 0x98
	private int <other>5__15; // 0x9C
	private int <none>5__16; // 0xA0
	private int <s>5__17; // 0xA4
	private float <headR>5__18; // 0xA8
	private Vector3 <from>5__19; // 0xAC
	private bool <past>5__20; // 0xB8
	private Vector3 <aimAt>5__21; // 0xBC
	private Vector3 <muzzleAt>5__22; // 0xC8
	private int <rep>5__23; // 0xD4
	private int <res>5__24; // 0xD8
	private int <f0>5__25; // 0xDC
	private Vector3 <mz>5__26; // 0xE0
	private Vector3 <md>5__27; // 0xEC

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
		float *radius;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector2_o UVar6;
		UnityEngine_Vector3_o p;
		Il2CppType *handle;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		Wardraft_Dev_SelfKillSelfTest_c *method_00;
		Wardraft_Combat_PlayerCombatState_o *pWVar13;
		System_Action_ShotInfo__o *__this_00;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		System_Text_StringBuilder_o *pSVar16;
		System_String_o *pSVar17;
		Wardraft_Combat_CombatSettings_o *pWVar18;
		System_Type_o *__this_01;
		System_Reflection_PropertyInfo_o *pSVar19;
		System_Object_array *pSVar20;
		long lVar21;
		Il2CppObject *pIVar22;
		System_Array_o *array;
		System_Array_o *array_00;
		System_Random_o *pSVar23;
		System_String_array *values;
		UnityEngine_Object_o *pUVar24;
		UnityEngine_Collider_o *__this_02;
		UnityEngine_GameObject_o *__this_03;
		Il2CppObject *arg1;
		undefined8 uVar25;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Weapons_Gun_o *__;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Weapons_Gun_o *extraout_x1_01;
		Wardraft_Weapons_Gun_o *extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *pMVar26;
		uint uVar27;
		Wardraft_Dev_SelfHeadshotSelfTest_StaticFields *pWVar28;
		Wardraft_Combat_CombatNetwork_o *pWVar29;
		Wardraft_Interaction_HandGrabber_o *pWVar30;
		Wardraft_Network_Items_NetworkedGun_o *pWVar31;
		Wardraft_Dev_SelfHeadshotSelfTest___c__DisplayClass30_0_o *pWVar32;
		Wardraft_Weapons_Gun_o *pWVar33;
		System_Single_array *pSVar34;
		UnityEngine_Vector3_StaticFields *pUVar35;
		System_String_o **ppSVar36;
		Wardraft_Weapons_Gun_o *pWVar37;
		System_Int32_array *pSVar38;
		Wardraft_Combat_CombatNetwork_o **ppWVar39;
		System_Random_o **ppSVar40;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar41;
		Wardraft_Interaction_Grabbable_o *x;
		System_Reflection_PropertyInfo_o **ppSVar42;
		System_Action_Gun__o **ppSVar43;
		Wardraft_Network_Items_ItemNetwork_o *pWVar44;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar45;
		Wardraft_Weapons_FireSelector_o *pWVar46;
		Wardraft_Combat_PlayerHitboxes_o *pWVar47;
		System_Action_Gun__o *pSVar48;
		Wardraft_Weapons_Revolver_o *x_00;
		Wardraft_Weapons_MagazineWell_o *pWVar49;
		Wardraft_Weapons_Magazine_o *pWVar50;
		Wardraft_Weapons_GunSlide_o *pWVar51;
		System_String_o *pSVar52;
		Wardraft_Dev_SelfHeadshotSelfTest___c__DisplayClass30_1_o *pWVar53;
		System_String_o *pSVar54;
		float fVar55;
		float fVar56;
		double dVar57;
		double dVar58;
		float fVar59;
		ulong in_d1;
		float fVar62;
		undefined4 uVar63;
		ulong in_d2;
		undefined4 uVar65;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		float fVar76;
		float fVar77;
		float fVar78;
		UnityEngine_Quaternion_o UVar79;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar80;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o axis;
		UnityEngine_Vector3_o axis_00;
		UnityEngine_Vector3_o UVar81;
		UnityEngine_Vector3_o toDirection;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;
		float fStack_250;
		float fStack_24c;
		float fStack_248;
		undefined1 auStack_244 [4];
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_240;
		undefined1 auStack_210 [12];
		float fStack_204;
		float fStack_200;
		float fStack_1fc;
		bool bStack_1f8;
		undefined7 uStack_1f7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1f0;
		int iStack_1e8;
		undefined4 uStack_1e4;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1e0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1b0;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_180;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined1 auStack_144 [4];
		UnityEngine_Vector3_o UStack_140;
		UnityEngine_RaycastHit_o UStack_130;
		undefined1 auStack_100 [12];
		int iStack_f4;
		UnityEngine_Vector3_o UStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		UnityEngine_Vector3_o UStack_b0;
		ulong uVar60;
		float fVar61;
		ulong uVar64;
		float fVar66;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_f0.z = 0.0;
		stack0xffffffffffffff08 = 0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		auStack_100._0_4_ = 0.0;
		auStack_100._4_4_ = 0.0;
		UStack_140.z = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		WStack_e0.exactPose = false;
		WStack_e0._25_7_ = 0;
		WStack_e0.chambered = false;
		WStack_e0._17_3_ = 0;
		WStack_e0.rounds = 0;
		WStack_e0.reserve = 0;
		WStack_e0._44_4_ = 0;
		WStack_e0.grabWith = 0x0;
		WStack_e0.insertMag = 0x0;
		WStack_e0.holdStill = false;
		WStack_e0._1_3_ = 0;
		WStack_e0.tag = 0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		auStack_144 = (undefined1  [4])0x0;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar32 =  func_0x02600c80(Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0_TypeInfo);
			System_Object.ctor(pWVar32);
			this.__8__1 = pWVar32;
			func_0x026009b8(&this.__8__1,pWVar32);
			if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar28 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo.static_fields;
			pWVar28._BurstRunning_k__BackingField = true;
			pWVar28.BurstHeadHits = 0;
			pWVar28.BurstShots = 0;
			pSVar17 = this.key;
			SStack_180._0_4_ = this.shots;
			pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_180);
			pSVar17 = System_String.Format("=== self-headshot burst: {0}, {1} shots x 2 positions ===\n",pSVar17,pIVar22);
			pSVar16 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar16,pSVar17);
			this._sb_5__2 = pSVar16;
			func_0x026009b8(&this._sb_5__2,pSVar16);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar24 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			bVar10 = UnityEngine_Object.op_Inequality(pUVar24,null);
			if (bVar10) {
				if (pUVar24 == null) break;
				UnityEngine_Behaviour.set_enabled(pUVar24,false);
			}
			method_00 = Wardraft_Dev_SelfKillSelfTest_TypeInfo;
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR(method_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		case 1:
			this.__1__state = -1;
			pWVar32 = this.__8__1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar32 == null) break;
			ppWVar39 = &pWVar32.core;
			*ppWVar39 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar39);
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			this._me_5__3 = pWVar13;
			func_0x026009b8();
			this._net_5__4 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(&this._net_5__4);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__5,&this._right_5__6,in_x2);
			goto code_r0x02affe40;
		case 2:
			this.__1__state = -1;
		code_r0x02affe40:
			if ((this.__8__1 != null) && (pWVar29 = this.__8__1.core, pWVar29 != null)) {
				if (pWVar29._LocalDead_k__BackingField != false) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 2;
					goto code_r0x02b02780;
				}
				iVar12 = pWVar29._LocalHealth_k__BackingField;
				pWVar18 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar18 != null) {
					if (iVar12 < pWVar18.maxHealth) {
						if (this.__8__1 != null) {
							pWVar29 = this.__8__1.core;
							UStack_b0.z = 0.0;
							UStack_b0.x = 0.0;
							UStack_b0.y = 0.0;
							if (pWVar29 != null) {
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar29,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar12 = 3;
								goto code_r0x02b02780;
							}
						}
					}
					else {
		code_r0x02b00958:
						handle = Wardraft_Combat_CombatNetwork_var;
						pWVar32 = this.__8__1;
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_01 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
						if ((__this_01 != null) && (pSVar19 = System_Type.GetProperty(__this_01,"LocalProtectedUntil"), pWVar32 != null)) {
							ppSVar42 = &pWVar32.protProp;
							*ppSVar42 = pSVar19;
							func_0x026009b8(ppSVar42,pSVar19);
							pWVar32 = this.__8__1;
							pSVar48 = func_0x02600c80(System_Action<Gun>_TypeInfo);
							pMVar26 = Method_Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0_<Burst>b__1__;
							System_Action<object>.ctor(pSVar48,pWVar32, (longlong) Method_Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0_<Burst>b__1__, 0x0);
							ppSVar43 = &this._reProtect_5__7;
							*ppSVar43 = pSVar48;
							func_0x026009b8(ppSVar43,pSVar48);
							pSVar48 = *ppSVar43;
							if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Weapons_Gun.add_LocalShotFired(pSVar48);
							if (this.__8__1 != null)
							{
								Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Protect_0(this.__8__1,__,pMVar26);
								pWVar30 = this._left_5__5;
								if (pWVar30 != null) {
									if (pWVar30._Held_k__BackingField != null) {
										Wardraft_Interaction_HandGrabber.DropHeld(pWVar30);
									}
									pWVar30 = this._right_5__6;
									if (pWVar30 != null) {
										if (pWVar30._Held_k__BackingField != null) {
											Wardraft_Interaction_HandGrabber.DropHeld(pWVar30);
										}
										pWVar30 = this._left_5__5;
										auStack_210._0_4_ = 0.0;
										auStack_210._4_4_ = 0.0;
										auStack_210._8_4_ = 0.0;
										fStack_204 = 0.0;
										fStack_200 = 0.0;
										fStack_1fc = 0.0;
										SStack_180.hasValue = false;
										SStack_180._1_3_ = 0;
										SStack_180.value.grip = 0.0;
										SStack_180.value.trigger = 0.0;
										SStack_180.value.primary = false;
										SStack_180.value.secondary = false;
										SStack_180.value._10_2_ = 0;
										SStack_180.value.stick = (UnityEngine_Vector2_o)((ulong)SStack_180.value.stick & 0xffffffff00000000);
										System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_210, &SStack_180,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
										if (pWVar30 != null) {
											UVar6.y = fStack_1fc;
											UVar6.x = fStack_200;
											(pWVar30._Simulated_k__BackingField).value.stick = UVar6;
											(pWVar30._Simulated_k__BackingField).value.trigger = (float)auStack_210._8_4_;
											(pWVar30._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_204,0);
											(pWVar30._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_204 >> 8);
											*(short *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_204 >> 0x10);
											(pWVar30._Simulated_k__BackingField).hasValue = (bool)(char)auStack_210._0_4_;
											*(int3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = SUB43(auStack_210._0_4_,1);
											(pWVar30._Simulated_k__BackingField).value.grip = (float)auStack_210._4_4_;
											if (this._right_5__6 != null) {
												pWVar44 = this._net_5__4;
												pSVar17 = this.key;
												pUVar15 = UnityEngine_Component.get_transform(this._right_5__6);
												if (pUVar15 != null) {
													UVar80 = UnityEngine_Transform.get_position(pUVar15);
													if ((this._right_5__6 != null) && (pUVar15 = UnityEngine_Component.get_transform(this._right_5__6), pUVar15 != null)) {
														UVar79 = UnityEngine_Transform.get_rotation(pUVar15);
														WStack_e0.chambered = false;
														WStack_e0._17_3_ = 0;
														WStack_e0.rounds = 0;
														WStack_e0.reserve = 0;
														WStack_e0._44_4_ = 0;
														WStack_e0.grabWith = 0x0;
														WStack_e0.insertMag = 0x0;
														WStack_e0.holdStill = false;
														WStack_e0._1_3_ = 0;
														WStack_e0.tag = 0;
														WStack_e0.exactPose = true;
														WStack_e0._25_7_ = 0;
														SStack_180.value.trigger = 0.0;
														SStack_180.value.primary = false;
														SStack_180.value.secondary = false;
														SStack_180.value._10_2_ = 0;
														SStack_180.hasValue = false;
														SStack_180._1_3_ = 0;
														SStack_180.value.grip = 0.0;
														uStack_168 = 1;
														SStack_180.value.stick.x = 0.0;
														SStack_180.value.stick.y = 0.0;
														uStack_158 = 0;
														uStack_160 = 0;
														if (pWVar44 != null) {
															WStack_1b0.insertMag = 0x0;
															WStack_1b0.holdStill = false;
															WStack_1b0._1_3_ = 0;
															WStack_1b0.tag = 0;
															WStack_1b0.exactPose = true;
															WStack_1b0._25_7_ = 0;
															WStack_1b0.chambered = false;
															WStack_1b0._17_3_ = 0;
															WStack_1b0.rounds = 0;
															WStack_1b0.reserve = 0;
															WStack_1b0._44_4_ = 0;
															WStack_1b0.grabWith = 0x0;
															pWVar41 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar44,pSVar17,UVar80,UVar79,&WStack_1b0);
															ppWVar45 = &this._g_5__8;
															*ppWVar45 = pWVar41;
															func_0x026009b8(ppWVar45,pWVar41);
															if (((*ppWVar45 != null) && (pWVar31 = (*ppWVar45)._Gun_k__BackingField, pWVar31 != null)) && (this.__8__1 != null)) {
																this.__8__1.gun = pWVar31.gun;
																func_0x026009b8();
																if (this.__8__1 != null)
																{
																	pWVar33 = this.__8__1.gun;
																	if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar17 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar33);
																	if ((this.__8__1 !=  0x0) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
																		pWVar49 = pWVar33.magazineWell;
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar10 = UnityEngine_Object.op_Inequality(pWVar49, 0x0);
																		if ((bVar10) && (bVar10 = System_String.IsNullOrEmpty(pSVar17), !bVar10)) {
																			if (this._net_5__4 == null) break;
																			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._g_5__8);
																			if (this._right_5__6 == null) break;
																			pWVar44 = this._net_5__4;
																			pUVar15 = UnityEngine_Component.get_transform( this._right_5__6);
																			if (pUVar15 == null) break;
																			UVar80 = UnityEngine_Transform.get_position(pUVar15);
																			if ((this._right_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform( this._right_5__6), pUVar15 == null)) break;
																			UVar79 = UnityEngine_Transform.get_rotation(pUVar15);
																			WStack_e0.reserve = 0;
																			WStack_e0._44_4_ = 0;
																			WStack_e0.grabWith = 0x0;
																			WStack_e0.exactPose = true;
																			WStack_e0._25_7_ = 0;
																			WStack_e0.insertMag = 0x0;
																			WStack_e0.holdStill = false;
																			WStack_e0._1_3_ = 0;
																			WStack_e0.tag = 0;
																			WStack_e0.chambered = false;
																			WStack_e0._17_3_ = 0;
																			WStack_e0.rounds = -1;
																			SStack_180.value.trigger = 0.0;
																			SStack_180.value.primary = false;
																			SStack_180.value.secondary = false;
																			SStack_180.value._10_2_ = 0;
																			SStack_180.hasValue = false;
																			SStack_180._1_3_ = 0;
																			SStack_180.value.grip = 0.0;
																			uStack_168 = 1;
																			SStack_180.value.stick.x = 0.0;
																			SStack_180.value.stick.y = -NAN;
																			uStack_158 = 0;
																			uStack_160 = 0;
																			if (pWVar44 == null) break;
																			WStack_1e0.insertMag = 0x0;
																			WStack_1e0.holdStill = false;
																			WStack_1e0._1_3_ = 0;
																			WStack_1e0.tag = 0;
																			WStack_1e0.exactPose = true;
																			WStack_1e0._25_7_ = 0;
																			WStack_1e0.chambered = false;
																			WStack_1e0._17_3_ = 0;
																			WStack_1e0.rounds = -1;
																			WStack_1e0.reserve = 0;
																			WStack_1e0._44_4_ = 0;
																			WStack_1e0.grabWith = 0x0;
																			pWVar41 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar44,pSVar17,UVar80,UVar79,&WStack_1e0);
																			if (this._right_5__6 == null) break;
																			pWVar44 = this._net_5__4;
																			pSVar17 = this.key;
																			pUVar15 = UnityEngine_Component.get_transform( this._right_5__6);
																			if (pUVar15 == null) break;
																			UVar80 = UnityEngine_Transform.get_position(pUVar15);
																			if ((this._right_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform( this._right_5__6), pUVar15 == null)) break;
																			UVar79 = UnityEngine_Transform.get_rotation(pUVar15);
																			WStack_e0.holdStill = false;
																			WStack_e0._1_3_ = 0;
																			WStack_e0.tag = 0;
																			WStack_e0.chambered = false;
																			WStack_e0._17_3_ = 0;
																			WStack_e0.rounds = 0;
																			WStack_e0.reserve = 0;
																			WStack_e0._44_4_ = 0;
																			WStack_e0.grabWith = 0x0;
																			WStack_e0.exactPose = true;
																			WStack_e0._25_7_ = 0;
																			WStack_e0.insertMag = pWVar41;
																			func_0x026009b8((ulong)&WStack_e0 | 8,pWVar41);
																			uVar25 = WStack_e0._16_8_;
																			WStack_e0.chambered = true;
																			auStack_210._8_4_ = SUB84(WStack_e0.insertMag,0);
																			fStack_204 = (float)((ulong)WStack_e0.insertMag >> 0x20);
																			auStack_210._0_4_ = WStack_e0._0_4_;
																			auStack_210._4_4_ = WStack_e0.tag;
																			bStack_1f8 = WStack_e0.exactPose;
																			uStack_1f7 = WStack_e0._25_7_;
																			fStack_200 = WStack_e0._16_4_;
																			fStack_1fc = SUB84(uVar25,4);
																			iStack_1e8 = WStack_e0.reserve;
																			uStack_1e4 = WStack_e0._44_4_;
																			pWStack_1f0 = WStack_e0.grabWith;
																			if (pWVar44 == null) break;
																			WStack_240.insertMag = WStack_e0.insertMag;
																			WStack_240.holdStill = WStack_e0.holdStill;
																			WStack_240._1_3_ = WStack_e0._1_3_;
																			WStack_240.tag = WStack_e0.tag;
																			WStack_240.rounds = (int)fStack_1fc;
																			WStack_240._16_4_ = fStack_200;
																			WStack_240.exactPose = WStack_e0.exactPose;
																			WStack_240._25_7_ = WStack_e0._25_7_;
																			WStack_240.reserve = WStack_e0.reserve;
																			WStack_240._44_4_ = WStack_e0._44_4_;
																			WStack_240.grabWith = WStack_e0.grabWith;
																			pWVar41 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar44,pSVar17,UVar80,UVar79,&WStack_240);
																			this._g_5__8 = pWVar41;
																			func_0x026009b8(ppWVar45,pWVar41);
																			if (((this._g_5__8 == null) || (pWVar31 = this._g_5__8._Gun_k__BackingField, pWVar31 == null)) || (this.__8__1 == null)) break;
																			this.__8__1.gun = pWVar31.gun;
																			func_0x026009b8();
																		}
																		if ((this._g_5__8 != null) && (this._right_5__6 != null)) {
																			Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__6,  this._g_5__8._Grabbable_k__BackingField);
																			pWVar30 = this._right_5__6;
																			SStack_180.hasValue = false;
																			SStack_180._1_3_ = 0;
																			SStack_180.value.grip = 0.0;
																			SStack_180.value.trigger = 0.0;
																			SStack_180.value.primary = false;
																			SStack_180.value.secondary = false;
																			SStack_180.value._10_2_ = 0;
																			SStack_180.value.stick.x = 0.0;
																			SStack_180.value.stick.y = 0.0;
																			auStack_210._0_4_ = 1.0;
																			fStack_204 = 0.0;
																			fStack_200 = 0.0;
																			auStack_210._4_4_ = 0.0;
																			auStack_210._8_4_ = 0.0;
																			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_180,  auStack_210,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																			if (pWVar30 != null) {
																				(pWVar30._Simulated_k__BackingField).value.stick = SStack_180.value.stick;
																				(pWVar30._Simulated_k__BackingField).value.trigger = SStack_180.value.trigger;
																				(pWVar30._Simulated_k__BackingField).value.primary = SStack_180.value.primary;
																				(pWVar30._Simulated_k__BackingField).value.secondary = SStack_180.value.secondary;
																				*(undefined2 *) &(pWVar30._Simulated_k__BackingField).value.field_0xa = SStack_180.value._10_2_;
																				(pWVar30._Simulated_k__BackingField).hasValue = SStack_180.hasValue;
																				*(undefined3 *) &(pWVar30._Simulated_k__BackingField).field_0x1 = SStack_180._1_3_;
																				(pWVar30._Simulated_k__BackingField).value.grip = SStack_180.value.grip;
																				if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
																					pWVar46 = pWVar33.selector;
																					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					bVar10 = UnityEngine_Object.op_Inequality(pWVar46, 0x0);
																					if (bVar10) {
																						if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pWVar46 = pWVar33.selector, pWVar46 == null)) break;
																						bVar10 = Wardraft_Weapons_FireSelector.get_IsSafe(pWVar46);
																						if (bVar10) {
																							if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pWVar46 = pWVar33.selector, pWVar46 == null)) break;
																							Wardraft_Weapons_FireSelector.TrySetMode(pWVar46,1);
																						}
																					}
																					pIVar22 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																					UnityEngine_WaitForSeconds.ctor(pIVar22,0.5);
																					this.__2__current = pIVar22;
																					func_0x026009b8(&this.__2__current,pIVar22);
																					iVar12 = 4;
																					goto code_r0x02b02780;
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
		case 3:
			this.__1__state = -1;
			goto code_r0x02b00958;
		case 4:
			pWVar32 = this.__8__1;
			this.__1__state = -1;
			if (pWVar32 != null) {
				*(undefined8 *)&(pWVar32.last).blockNormal.z = 0;
				(pWVar32.last).blockNormal.x = 0.0;
				(pWVar32.last).blockNormal.y = 0.0;
				*(undefined8 *)&(pWVar32.last).direction.z = 0;
				(pWVar32.last).direction.x = 0.0;
				(pWVar32.last).direction.y = 0.0;
				*(undefined8 *)&(pWVar32.last).blockPoint.z = 0;
				(pWVar32.last).blockPoint.x = 0.0;
				(pWVar32.last).blockPoint.y = 0.0;
				(pWVar32.last).origin.y = 0.0;
				(pWVar32.last).origin.z = 0.0;
				(pWVar32.last).sequence = 0;
				*(undefined2 *)&(pWVar32.last).field_0x2 = 0;
				(pWVar32.last).origin.x = 0.0;
				pWVar32 = this.__8__1;
				if (pWVar32 != null) {
					pWVar32.fired = 0;
					__this_00 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
					System_Action<ShotInfo>.ctor(__this_00,pWVar32, (longlong) Method_Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0_<Burst>b__2__, 0x0);
					this._onFired_5__9 = __this_00;
					func_0x026009b8(&this._onFired_5__9,__this_00);
					if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
						Wardraft_Weapons_Gun.add_Fired(pWVar33,this._onFired_5__9);
						pWVar32 = this.__8__1;
						pSVar23 = func_0x02600c80(System_Random_TypeInfo);
						System_Random.ctor(pSVar23,7);
						if (pWVar32 != null) {
							ppSVar40 = &pWVar32.rnd;
							*ppSVar40 = pSVar23;
							func_0x026009b8(ppSVar40,pSVar23);
							if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
								this._data_5__10 = pWVar33.data;
								func_0x026009b8();
								if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this.__7__wrap10 = Wardraft_Dev_SelfHeadshotSelfTest.Modes;
								func_0x026009b8(&this.__7__wrap10);
								uVar27 = 0;
								this.__7__wrap11 = 0;
								while( true ) {
									pSVar38 = this.__7__wrap10;
									if (pSVar38 == null) break;
									uVar2 = (uint)pSVar38.Length;
									if ((int)uVar2 <= (int)uVar27) {
										this.__7__wrap10 = 0x0;
										func_0x026009b8(&this.__7__wrap10,0);
										if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
											Wardraft_Weapons_Gun.remove_Fired(pWVar33,this._onFired_5__9);
											pSVar48 = this._reProtect_5__7;
											if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Weapons_Gun.remove_LocalShotFired(pSVar48);
											pWVar32 = this.__8__1;
											if (pWVar32 != null)
											{
												pSVar19 = pWVar32.protProp;
												pWVar29 = pWVar32.core;
												fStack_248 = -1.0;
												pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_248);
												if (pSVar19 != null) {
													System_Reflection_PropertyInfo.SetValue(pSVar19,pWVar29,pIVar22);
													pWVar30 = this._right_5__6;
													SStack_180.hasValue = false;
													SStack_180._1_3_ = 0;
													SStack_180.value.grip = 0.0;
													SStack_180.value.trigger = 0.0;
													SStack_180.value.primary = false;
													SStack_180.value.secondary = false;
													SStack_180.value._10_2_ = 0;
													SStack_180.value.stick.x = 0.0;
													SStack_180.value.stick.y = 0.0;
													fStack_204 = 0.0;
													fStack_200 = 0.0;
													auStack_210._0_4_ = 1.0;
													auStack_210._4_4_ = 0.0;
													auStack_210._8_4_ = 0.0;
													System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_180, auStack_210,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
													if (pWVar30 != null) {
														(pWVar30._Simulated_k__BackingField).value.stick = SStack_180.value.stick;
														(pWVar30._Simulated_k__BackingField).value.trigger = SStack_180.value.trigger;
														(pWVar30._Simulated_k__BackingField).value.primary = SStack_180.value.primary;
														(pWVar30._Simulated_k__BackingField).value.secondary = SStack_180.value.secondary;
														*(undefined2 *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = SStack_180.value._10_2_;
														(pWVar30._Simulated_k__BackingField).hasValue = SStack_180.hasValue;
														*(undefined3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = SStack_180._1_3_;
														(pWVar30._Simulated_k__BackingField).value.grip = SStack_180.value.grip;
														pWVar30 = this._right_5__6;
														if (pWVar30 != null) {
															if (pWVar30._Held_k__BackingField != null) {
																Wardraft_Interaction_HandGrabber.DropHeld(pWVar30);
															}
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
															iVar12 = 0xf;
															goto code_r0x02b02780;
														}
													}
												}
											}
										}
										break;
									}
									if (uVar2 <= uVar27) goto code_r0x02b02d6c;
									this._mode_5__13 = pSVar38[(int)uVar27];
									this._none_5__16 = 0;
									this._s_5__17 = -1;
									this._head_5__14 = 0;
									this._other_5__15 = 0;
									iVar12 = -1;
		code_r0x02b027d8:
									if (iVar12 < this.shots) {
										if ((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) break;
										x_00 = pWVar33.revolver;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar10 = UnityEngine_Object.op_Inequality(x_00,null);
										if ((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) break;
										if (bVar10) {
											if (pWVar33.revolver == null) break;
											Wardraft_Weapons_Revolver.SetAll(pWVar33.revolver,1);
										}
										else {
											Wardraft_Weapons_Gun.DebugSetChambered(pWVar33,true);
										}
										if ((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) break;
										pWVar49 = pWVar33.magazineWell;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar10 = UnityEngine_Object.op_Inequality(pWVar49,null);
										if (bVar10) {
											if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pWVar49 = pWVar33.magazineWell, pWVar49 == null)) break;
											pWVar50 = pWVar49._Current_k__BackingField;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
											if (bVar10) {
												if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || ((pWVar49 = pWVar33.magazineWell, pWVar49 == 0x0 || (pWVar50 = pWVar49._Current_k__BackingField, pWVar50 == null)))) break;
												Wardraft_Weapons_Magazine.SetRounds(pWVar50,pWVar50.capacity);
											}
										}
										if ((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) break;
										pWVar51 = pWVar33.slide;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar26 = 0x0;
										bVar10 = UnityEngine_Object.op_Inequality(pWVar51,null);
										pWVar33 = extraout_x1_01;
										if (bVar10) {
											if (((this.__8__1 == null) || (pWVar37 = this.__8__1.gun, pWVar37 == null)) || (pWVar51 = pWVar37.slide, pWVar51 == null)) break;
											if (pWVar51._IsLockedBack_k__BackingField != false) {
												Wardraft_Weapons_GunSlide.ReleaseLock(pWVar51);
												pWVar33 = extraout_x1_02;
											}
										}
										if (this.__8__1 != null) {
											Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Protect_0(this.__8__1,pWVar33,pMVar26);
											fVar69 = *(float *)(&UNK_01157b40 /* constant table: float[] {0.4, 0.12, 1.45} or int[] {1053609165, 1039516303, -1610612736, 1069128089} */ + (ulong)(this._mode_5__13 == 4) * 4);
											pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar22,fVar69);
											this.__2__current = pIVar22;
											func_0x026009b8(&this.__2__current,pIVar22);
											iVar12 = 5;
											goto code_r0x02b02780;
										}
										break;
									}
									pSVar16 = this._sb_5__2;
									pSVar20 = func_0x02600adc(object___TypeInfo,6);
									if (pSVar20 == null) break;
									pSVar17 = this.key;
									if ((pSVar17 != null) && (lVar21 = func_0x02600b70(pSVar17,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((int)pSVar20.Length == 0) goto code_r0x02b02d6c;
									pSVar20[0] = pSVar17;
									func_0x026009b8(pSVar20.m_Items,pSVar17);
									pSVar17 = "{0} {1}: {2}/{3} head hits, {4} other part, {5} nothing";
									if (this._mode_5__13 == 0) {
										ppSVar36 = &"muzzle touching";
									}
									else if (this._mode_5__13 == 2) {
										ppSVar36 = &"30 cm";
									}
									else {
										ppSVar36 = &"varied holds";
									}
									pSVar52 = *ppSVar36;
									if ((pSVar52 != null) && (lVar21 = func_0x02600b70(pSVar52,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 2) goto code_r0x02b02d6c;
									pSVar20[1] = pSVar52;
									func_0x026009b8(pSVar20.m_Items + 1,pSVar52);
									SStack_180._0_4_ = this._head_5__14;
									pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_180);
									if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 3) goto code_r0x02b02d6c;
									pSVar20[2] = pIVar22;
									func_0x026009b8(pSVar20.m_Items + 2,pIVar22);
									auStack_210._0_4_ = this.shots;
									pIVar22 = func_0x02600b74(int_TypeInfo,auStack_210);
									if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 4) goto code_r0x02b02d6c;
									pSVar20[3] = pIVar22;
									func_0x026009b8(pSVar20.m_Items + 3,pIVar22);
									fStack_248 = (float)this._other_5__15;
									pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_248);
									if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 5) goto code_r0x02b02d6c;
									pSVar20[4] = pIVar22;
									func_0x026009b8(pSVar20.m_Items + 4,pIVar22);
									fStack_24c = (float)this._none_5__16;
									pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_24c);
									if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 6) goto code_r0x02b02d6c;
									pSVar20[5] = pIVar22;
									func_0x026009b8(pSVar20.m_Items + 5,pIVar22);
									pSVar17 = System_String.Format(pSVar17,pSVar20);
									if (pSVar16 == null) break;
									System_Text_StringBuilder.AppendLine(pSVar16,pSVar17);
									pSVar16 = this._sb_5__2;
									if (pSVar16 == null) break;
									pSVar17 =  (*(pSVar16.klass.vtable)._3_ToString.methodPtr) (pSVar16,(pSVar16.klass.vtable)._3_ToString.method);
									if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo);
									}
									if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									ppSVar36 = &Wardraft_Dev_SelfHeadshotSelfTest. _BurstReport_k__BackingField;
									*ppSVar36 = pSVar17;
									func_0x026009b8(ppSVar36,pSVar17);
									uVar27 = this.__7__wrap11 + 1;
									this.__7__wrap11 = uVar27;
								}
							}
						}
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			pUVar15 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
			if (pUVar15 == null) break;
			UVar80 = UnityEngine_Transform.get_forward(pUVar15);
			fVar75 = UVar80.z;
			fVar69 = UVar80.y;
			fVar68 = UVar80.x;
			pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar70 = (pUVar35.upVector).x;
			fVar77 = (pUVar35.upVector).y;
			fVar73 = (pUVar35.upVector).z;
			fVar71 = fVar73 * fVar73 + fVar70 * fVar70 + fVar77 * fVar77;
			if (UnityEngine_Mathf.Epsilon <= fVar71) {
				fVar56 = fVar75 * fVar73 + fVar68 * fVar70 + fVar69 * fVar77;
				fVar68 = fVar68 - (fVar70 * fVar56) / fVar71;
				fVar69 = fVar69 - (fVar77 * fVar56) / fVar71;
				fVar75 = fVar75 - (fVar73 * fVar56) / fVar71;
			}
			UStack_b0.y = fVar69;
			UStack_b0.x = fVar68;
			UStack_b0.z = fVar75;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar73 = SQRT(fVar75 * fVar75 + fVar68 * fVar68 + fVar69 * fVar69);
			if (fVar73 <= 1e-05) {
				pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar68 = (pUVar35.zeroVector).x;
				fVar69 = (pUVar35.zeroVector).y;
				fVar75 = (pUVar35.zeroVector).z;
			}
			else {
				fVar69 = fVar69 / fVar73;
				fVar68 = fVar68 / fVar73;
				fVar75 = fVar75 / fVar73;
			}
			if (this._left_5__5 == null) break;
			pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar73 = (pUVar35.upVector).x;
			fVar77 = (pUVar35.upVector).y;
			fVar70 = (pUVar35.upVector).z;
			pUVar14 = UnityEngine_Component.get_transform(this._left_5__5);
			UVar80 = UnityEngine_Transform.get_position(pUVar15);
			if (pUVar14 == null) break;
			pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar71 = fVar75 * fVar77 - fVar69 * fVar70;
			fVar70 = fVar68 * fVar70 - fVar75 * fVar73;
			fVar73 = fVar69 * fVar73 - fVar68 * fVar77;
			value_01.z = (UVar80.z - (pUVar35.upVector).z * 0.9) - fVar73 * 0.5;
			value_01.y = (UVar80.y - (pUVar35.upVector).y * 0.9) - fVar70 * 0.5;
			value_01.x = (UVar80.x - (pUVar35.upVector).x * 0.9) - fVar71 * 0.5;
			UnityEngine_Transform.set_position(pUVar14,value_01);
			if ((this._me_5__3 == null) || (pWVar47 = this._me_5__3.hitboxes, pWVar47 == null)) break;
			radius = &this._headR_5__18;
			Wardraft_Combat_PlayerHitboxes.GetPart(pWVar47,0,&UStack_f0,&UStack_b0,radius);
			if (this.__8__1 == null) break;
			fVar77 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,40.0,method_01);
			UVar79 = UnityEngine_Quaternion.AngleAxis(fVar77,UnityEngine_Vector3.upVector);
			fVar78 = UVar79.w;
			fVar74 = UVar79.z;
			fVar56 = UVar79.y;
			fVar77 = UVar79.x;
			if (this.__8__1 == null) break;
			fVar55 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,25.0,method_02);
			axis.y = fVar70;
			axis.x = fVar71;
			axis.z = fVar73;
			UVar79 = UnityEngine_Quaternion.AngleAxis(fVar55,axis);
			fVar66 = UVar79.w;
			fVar61 = UVar79.z;
			fVar59 = UVar79.y;
			fVar55 = UVar79.x;
			fVar72 = fVar68 + fVar71 * 0.35;
			fVar76 = fVar69 + fVar70 * 0.35;
			fVar67 = fVar75 + fVar73 * 0.35;
			UStack_b0.y = fVar76;
			UStack_b0.x = fVar72;
			UStack_b0.z = fVar67;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			rotation.x = (fVar56 * fVar61 + fVar78 * fVar55 + fVar77 * fVar66) - fVar74 * fVar59;
			fVar62 = SQRT(fVar67 * fVar67 + fVar72 * fVar72 + fVar76 * fVar76);
			if (fVar62 <= 1e-05) {
				pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar72 = (pUVar35.zeroVector).x;
				fVar76 = (pUVar35.zeroVector).y;
				fVar67 = (pUVar35.zeroVector).z;
			}
			else {
				fVar72 = fVar72 / fVar62;
				fVar76 = fVar76 / fVar62;
				fVar67 = fVar67 / fVar62;
			}
			rotation.y = (fVar74 * fVar55 + fVar78 * fVar59 + fVar56 * fVar66) - fVar77 * fVar61;
			rotation.w = ((fVar78 * fVar66 - fVar77 * fVar55) - fVar56 * fVar59) - fVar74 * fVar61;
			rotation.z = (fVar77 * fVar59 + fVar78 * fVar61 + fVar74 * fVar66) - fVar56 * fVar55;
			point_00.y = fVar76;
			point_00.x = fVar72;
			point_00.z = fVar67;
			UVar80 = UnityEngine_Quaternion.op_Multiply(rotation,point_00);
			iVar12 = this._mode_5__13;
			(this._from_5__19).x = UVar80.x;
			(this._from_5__19).y = UVar80.y;
			(this._from_5__19).z = UVar80.z;
			if (iVar12 == 0) {
				fVar77 = *radius;
				pMVar26 = method_03;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar26 = extraout_x1_00;
				}
				pSVar34 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar34 == null) break;
				if ((int)pSVar34.Length == 0) goto code_r0x02b02d6c;
				if (this.__8__1 == null) break;
				fVar74 = pSVar34[0];
				fVar56 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,0.006,pMVar26);
				fVar77 = fVar77 * fVar74 + 0.004;
			}
			else {
				if (this.__8__1 == null) break;
				fVar56 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,0.02,method_03);
				fVar77 = 0.3;
			}
			fVar56 = fVar56 + fVar77;
			fVar77 = 0.0;
			this._past_5__20 = false;
			if (this._mode_5__13 == 3) {
				array = func_0x02600adc(float___TypeInfo,10);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_22EBC027EDFEDCDD9965620DDDFCBDEF5E8D3EA63E6B958C20B39F91E0625C2D);
				array_00 = func_0x02600adc(float___TypeInfo,5);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array_00, _Field_<PrivateImplementationDetails>_90AEBEBFCFB8ACD40E84851BACD6E957A9F0CCE43DAB9B8A35C3C565B393C1A9);
				if (array == null) break;
				uVar2 = *(uint *)(array + 0x18);
				uVar27 = this._s_5__17 & (this._s_5__17 >> 0x1f ^ 0xffffffffU);
				iVar12 = 0;
				if (uVar2 != 0) {
					iVar12 = (int)uVar27 / (int)uVar2;
				}
				uVar3 = uVar27 - iVar12 * uVar2;
				if (uVar2 <= uVar3) goto code_r0x02b02d6c;
				if (array_00 == null) break;
				uVar2 = *(uint *)(array_00 + 0x18);
				iVar12 = 0;
				if (uVar2 != 0) {
					iVar12 = (int)(uVar27 >> 1) / (int)uVar2;
				}
				uVar4 = (uVar27 >> 1) - iVar12 * uVar2;
				if (uVar2 <= uVar4) goto code_r0x02b02d6c;
				if (this.__8__1 == null) break;
				fVar56 = *(float *)(array + (ulong)uVar3 * 4 + 0x20);
				fVar77 = *(float *)(array_00 + (ulong)uVar4 * 4 + 0x20);
				fVar74 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,10.0,method_04);
				this._past_5__20 = fVar56 < 0.0;
				UVar79 = UnityEngine_Quaternion.AngleAxis((float)(int)uVar27 * 37.0, UnityEngine_Vector3.upVector);
				fVar61 = UVar79.w;
				fVar59 = UVar79.z;
				fVar55 = UVar79.y;
				fVar78 = UVar79.x;
				if (this.__8__1 == null) break;
				fVar77 = fVar77 + fVar74;
				fVar74 = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__J_3(this.__8__1,30.0,method_05);
				axis_00.y = fVar70;
				axis_00.x = fVar71;
				axis_00.z = fVar73;
				UVar79 = UnityEngine_Quaternion.AngleAxis(fVar74,axis_00);
				fVar74 = UVar79.w;
				fVar71 = UVar79.z;
				fVar70 = UVar79.y;
				fVar73 = UVar79.x;
				rotation_00.x = (fVar55 * fVar71 + fVar61 * fVar73 + fVar78 * fVar74) - fVar59 * fVar70;
				rotation_00.y = (fVar59 * fVar73 + fVar61 * fVar70 + fVar55 * fVar74) - fVar78 * fVar71;
				rotation_00.z = (fVar78 * fVar70 + fVar61 * fVar71 + fVar59 * fVar74) - fVar55 * fVar73;
				rotation_00.w = ((fVar61 * fVar74 - fVar78 * fVar73) - fVar55 * fVar70) - fVar59 * fVar71;
				point_01.y = fVar69;
				point_01.x = fVar68;
				point_01.z = fVar75;
				UVar80 = UnityEngine_Quaternion.op_Multiply(rotation_00,point_01);
				(this._from_5__19).x = UVar80.x;
				(this._from_5__19).y = UVar80.y;
				(this._from_5__19).z = UVar80.z;
			}
			fVar69 = UStack_f0.z;
			uVar25 = UStack_f0._0_8_;
			UVar80 = UnityEngine_Random.get_insideUnitSphere();
			iVar12 = this._mode_5__13;
			fVar68 = *(float *)(&UNK_01157e68 /* constant table: float[] {0.03, 0.02, 0, 900} or int[] {1022739087, 1017370378, 0, 1147207680} */ + (ulong)(iVar12 == 0) * 4);
			pWVar53 = &this.__8__2;
			pWVar53.bore = iVar12 == 4;
			(this._aimAt_5__21).x = (float)uVar25 + UVar80.x * fVar68;
			(this._aimAt_5__21).y = SUB84(uVar25,4) + UVar80.y * fVar68;
			(this._aimAt_5__21).z = fVar69 + UVar80.z * fVar68;
			if (iVar12 == 4) {
				if ((this.__8__1 == null) || (pSVar23 = this.__8__1.rnd, pSVar23 == null)) break;
				dVar58 = (double)(*(pSVar23.klass.vtable)._8_NextDouble.methodPtr) (pSVar23,(pSVar23.klass.vtable)._8_NextDouble.method);
				if (0.3 <= (float)dVar58) {
					if ((this.__8__1 == null) || (pSVar23 = this.__8__1.rnd, pSVar23 == null)) break;
					dVar57 = (double)(*(pSVar23.klass.vtable)._8_NextDouble.methodPtr) (pSVar23,(pSVar23.klass.vtable)._8_NextDouble.method);
					if (0.45 <= (float)dVar58) {
						fVar56 = (float)dVar57 * 0.33 + 0.12;
					}
					else {
						fVar56 = (float)dVar57 * -0.05;
					}
				}
				else {
					fVar69 = *radius;
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar34 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
					if (pSVar34 == null) break;
					if ((int)pSVar34.Length == 0) goto code_r0x02b02d6c;
					if ((this.__8__1 == null) || (pSVar23 = this.__8__1.rnd, pSVar23 == null)) break;
					fVar68 = pSVar34[0];
					dVar58 = (double)(*(pSVar23.klass.vtable)._8_NextDouble.methodPtr) (pSVar23,(pSVar23.klass.vtable)._8_NextDouble.method);
					fVar56 = fVar69 * fVar68 + (float)dVar58 * 0.015;
				}
				this._past_5__20 = fVar56 < 0.0;
				UVar80 = UnityEngine_Random.get_onUnitSphere();
				fVar73 = UVar80.z;
				fVar75 = UVar80.y;
				fVar68 = UVar80.x;
				fVar69 = -fVar75;
				if (-0.6 <= fVar75) {
					fVar69 = fVar75;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar75 = SQRT(fVar73 * fVar73 + fVar68 * fVar68 + fVar69 * fVar69);
				if (fVar75 <= 1e-05) {
					pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar68 = (pUVar35.zeroVector).x;
					fVar69 = (pUVar35.zeroVector).y;
					fVar73 = (pUVar35.zeroVector).z;
				}
				else {
					fVar68 = fVar68 / fVar75;
					fVar69 = fVar69 / fVar75;
					fVar73 = fVar73 / fVar75;
				}
				pWVar32 = this.__8__1;
				(this._from_5__19).x = fVar68;
				(this._from_5__19).y = fVar69;
				(this._from_5__19).z = fVar73;
				if ((pWVar32 == null) || (pSVar23 = pWVar32.rnd, pSVar23 == null)) break;
				dVar58 = (double)(*(pSVar23.klass.vtable)._8_NextDouble.methodPtr) (pSVar23,(pSVar23.klass.vtable)._8_NextDouble.method);
				fVar69 = UStack_f0.z;
				uVar25 = UStack_f0._0_8_;
				UVar80 = UnityEngine_Random.get_insideUnitSphere();
				fVar68 = *radius;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar34 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar34 == null) break;
				if ((int)pSVar34.Length == 0) {
		code_r0x02b02d6c:
					ThrowIndexOutOfRangeException();
				}
				fVar75 = pSVar34[0];
				fVar77 = (float)dVar58 * 360.0;
				(this._aimAt_5__21).x = (float)uVar25 + UVar80.x * fVar68 * fVar75 * 0.8;
				(this._aimAt_5__21).y = SUB84(uVar25,4) + UVar80.y * fVar68 * fVar75 * 0.8;
				(this._aimAt_5__21).z = fVar69 + UVar80.z * fVar68 * fVar75 * 0.8;
			}
			uVar63 = (this._from_5__19).x;
			uVar65 = (this._from_5__19).y;
			iVar12 = 4;
			uVar64 = CONCAT44((float)uVar65 * fVar56,(float)uVar63 * fVar56);
			fVar69 = UStack_f0.z + fVar56 * (this._from_5__19).z;
			uVar60 = (ulong)(uint)fVar69;
			(this._muzzleAt_5__22).x = UStack_f0.x + (float)uVar63 * fVar56;
			(this._muzzleAt_5__22).y = UStack_f0.y + (float)uVar65 * fVar56;
			(this._muzzleAt_5__22).z = fVar69;
			do {
				fVar68 = (float)uVar64;
				fVar69 = (float)uVar60;
				if (this._past_5__20 == false) {
					if (this.__8__1 == null) goto code_r0x02b02d68;
					fVar70 = (this._aimAt_5__21).y;
					fVar71 = (this._aimAt_5__21).z;
					fVar73 = (this._aimAt_5__21).x;
					fVar75 = (float)Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Tip_4(this.__8__1,pWVar53);
					fVar73 = fVar73 - fVar75;
					fVar70 = fVar70 - fVar69;
					fVar71 = fVar71 - fVar68;
					UStack_b0.y = fVar70;
					UStack_b0.x = fVar73;
					UStack_b0.z = fVar71;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar69 = SQRT(fVar71 * fVar71 + fVar73 * fVar73 + fVar70 * fVar70);
					if (fVar69 <= 1e-05) {
						pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar73 = (pUVar35.zeroVector).x;
						fVar70 = (pUVar35.zeroVector).y;
						fVar71 = (pUVar35.zeroVector).z;
					}
					else {
						fVar73 = fVar73 / fVar69;
						fVar70 = fVar70 / fVar69;
						fVar71 = fVar71 / fVar69;
					}
				}
				else {
					fVar73 = -(this._from_5__19).x;
					fVar70 = -(this._from_5__19).y;
					fVar71 = -(this._from_5__19).z;
				}
				if (this._right_5__6 == null) goto code_r0x02b02d68;
				pUVar15 = UnityEngine_Component.get_transform(this._right_5__6);
				if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pUVar14 = pWVar33.muzzle, pUVar14 == null)) goto code_r0x02b02d68;
				UVar80 = UnityEngine_Transform.get_forward(pUVar14);
				toDirection.y = fVar70;
				toDirection.x = fVar73;
				toDirection.z = fVar71;
				UVar79 = UnityEngine_Quaternion.FromToRotation(UVar80,toDirection);
				fVar73 = UVar79.w;
				fVar75 = UVar79.z;
				fVar68 = UVar79.y;
				fVar69 = UVar79.x;
				if ((this._right_5__6 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._right_5__6), pUVar14 == null)) goto code_r0x02b02d68;
				UVar79 = UnityEngine_Transform.get_rotation(pUVar14);
				fVar74 = UVar79.w;
				fVar56 = UVar79.z;
				fVar71 = UVar79.y;
				fVar70 = UVar79.x;
				if (pUVar15 == null) goto code_r0x02b02d68;
				value.w = ((fVar73 * fVar74 - fVar69 * fVar70) - fVar68 * fVar71) - fVar75 * fVar56;
				value.z = (fVar69 * fVar71 + fVar73 * fVar56 + fVar75 * fVar74) - fVar68 * fVar70;
				value.y = (fVar75 * fVar70 + fVar73 * fVar71 + fVar68 * fVar74) - fVar69 * fVar56;
				value.x = (fVar68 * fVar56 + fVar73 * fVar70 + fVar69 * fVar74) - fVar75 * fVar71;
				UnityEngine_Transform.set_rotation(pUVar15,value);
				if ((this._right_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._right_5__6), pUVar15 == null)) goto code_r0x02b02d68;
				UVar80 = UnityEngine_Transform.get_position(pUVar15);
				if (this.__8__1 == null) goto code_r0x02b02d68;
				fVar70 = (this._muzzleAt_5__22).y;
				fVar73 = (this._muzzleAt_5__22).z;
				fVar71 = (this._muzzleAt_5__22).x;
				fVar69 = UVar80.y;
				fVar68 = UVar80.z;
				fVar75 = (float)Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Tip_4(this.__8__1,pWVar53);
				value_02.x = UVar80.x + (fVar71 - fVar75);
				value_02.y = UVar80.y + (fVar70 - fVar69);
				value_02.z = UVar80.z + (fVar73 - fVar68);
				uVar64 = (ulong)(uint)value_02.z;
				uVar60 = (ulong)(uint)value_02.y;
				UnityEngine_Transform.set_position(pUVar15,value_02);
				iVar12 = iVar12 + -1;
			} while (iVar12 != 0);
			if (fVar77 != 0.0) {
				if (this._right_5__6 == null) break;
				pUVar15 = UnityEngine_Component.get_transform(this._right_5__6);
				if (this.__8__1 == null) break;
				point.x = Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Tip_4(this.__8__1,pWVar53);
				if ((((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pUVar14 = pWVar33.muzzle, pUVar14 == null)) || (UVar80 = UnityEngine_Transform.get_forward(pUVar14), pUVar15 == null)) break;
				point.y = (undefined4)uVar60;
				point.z = (float)uVar64;
				UnityEngine_Transform.RotateAround(pUVar15,point,UVar80,fVar77);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 6;
			goto code_r0x02b02780;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 7;
			goto code_r0x02b02780;
		case 7:
			this.__1__state = -1;
			iVar12 = 4;
			do {
				fVar68 = (float)in_d2;
				fVar69 = (float)in_d1;
				if (this._past_5__20 == false) {
					if (this.__8__1 == null) goto code_r0x02b02d68;
					fVar77 = (this._aimAt_5__21).y;
					fVar70 = (this._aimAt_5__21).z;
					fVar73 = (this._aimAt_5__21).x;
					fVar75 = (float)Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Tip_4(this.__8__1,&this.__8__2);
					fVar73 = fVar73 - fVar75;
					fVar77 = fVar77 - fVar69;
					fVar70 = fVar70 - fVar68;
					UStack_b0.y = fVar77;
					UStack_b0.x = fVar73;
					UStack_b0.z = fVar70;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar69 = SQRT(fVar70 * fVar70 + fVar73 * fVar73 + fVar77 * fVar77);
					if (fVar69 <= 1e-05) {
						pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar73 = (pUVar35.zeroVector).x;
						fVar77 = (pUVar35.zeroVector).y;
						fVar70 = (pUVar35.zeroVector).z;
					}
					else {
						fVar73 = fVar73 / fVar69;
						fVar77 = fVar77 / fVar69;
						fVar70 = fVar70 / fVar69;
					}
				}
				else {
					fVar73 = -(this._from_5__19).x;
					fVar77 = -(this._from_5__19).y;
					fVar70 = -(this._from_5__19).z;
				}
				if (this._right_5__6 == null) goto code_r0x02b02d68;
				pUVar15 = UnityEngine_Component.get_transform(this._right_5__6);
				if (((this.__8__1 == null) || (pWVar33 = this.__8__1.gun, pWVar33 == null)) || (pUVar14 = pWVar33.muzzle, pUVar14 == null)) goto code_r0x02b02d68;
				UVar80 = UnityEngine_Transform.get_forward(pUVar14);
				UVar81.y = fVar77;
				UVar81.x = fVar73;
				UVar81.z = fVar70;
				UVar79 = UnityEngine_Quaternion.FromToRotation(UVar80,UVar81);
				fVar73 = UVar79.w;
				fVar75 = UVar79.z;
				fVar68 = UVar79.y;
				fVar69 = UVar79.x;
				if ((this._right_5__6 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._right_5__6), pUVar14 == null)) goto code_r0x02b02d68;
				UVar79 = UnityEngine_Transform.get_rotation(pUVar14);
				fVar56 = UVar79.w;
				fVar71 = UVar79.z;
				fVar70 = UVar79.y;
				fVar77 = UVar79.x;
				if (pUVar15 == null) goto code_r0x02b02d68;
				UVar79.w = ((fVar73 * fVar56 - fVar69 * fVar77) - fVar68 * fVar70) - fVar75 * fVar71;
				UVar79.z = (fVar69 * fVar70 + fVar73 * fVar71 + fVar75 * fVar56) - fVar68 * fVar77;
				UVar79.y = (fVar75 * fVar77 + fVar73 * fVar70 + fVar68 * fVar56) - fVar69 * fVar71;
				UVar79.x = (fVar68 * fVar71 + fVar73 * fVar77 + fVar69 * fVar56) - fVar75 * fVar70;
				UnityEngine_Transform.set_rotation(pUVar15,UVar79);
				if ((this._right_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._right_5__6), pUVar15 == null)) goto code_r0x02b02d68;
				UVar80 = UnityEngine_Transform.get_position(pUVar15);
				if (this.__8__1 == null) goto code_r0x02b02d68;
				fVar77 = (this._muzzleAt_5__22).y;
				fVar73 = (this._muzzleAt_5__22).z;
				fVar70 = (this._muzzleAt_5__22).x;
				fVar69 = UVar80.y;
				fVar68 = UVar80.z;
				fVar75 = (float)Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass30_0.<Burst>g__Tip_4(this.__8__1,&this.__8__2);
				value_00.x = UVar80.x + (fVar70 - fVar75);
				value_00.y = UVar80.y + (fVar77 - fVar69);
				value_00.z = UVar80.z + (fVar73 - fVar68);
				in_d2 = (ulong)(uint)value_00.z;
				in_d1 = (ulong)(uint)value_00.y;
				UnityEngine_Transform.set_position(pUVar15,value_00);
				iVar12 = iVar12 + -1;
			} while (iVar12 != 0);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 8;
			goto code_r0x02b02780;
		case 8:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 9;
			goto code_r0x02b02780;
		case 9:
			this.__1__state = -1;
			if (this._data_5__10 != null) {
				fVar69 = this._data_5__10.roundsPerMinute;
				if (fVar69 <= 1.0) {
					fVar69 = 1.0;
				}
				pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar22,60.0 / fVar69 + 0.02);
				this.__2__current = pIVar22;
				func_0x026009b8(&this.__2__current,pIVar22);
				iVar12 = 10;
				goto code_r0x02b02780;
			}
			break;
		case 10:
			this.__1__state = -1;
			if (this._s_5__17 < 0) {
		code_r0x02b02770:
				iVar12 = this._s_5__17 + 1;
				this._s_5__17 = iVar12;
				goto code_r0x02b027d8;
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._rep_5__23 = Wardraft_Combat_SelfHit._Reported_k__BackingField;
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar32 = this.__8__1;
			this._res_5__24 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
			if (pWVar32 != null) {
				this._f0_5__25 = pWVar32.fired;
				if ((pWVar32.gun != null) && (pUVar15 = pWVar32.gun.muzzle, pUVar15 != null)) {
					UVar80 = UnityEngine_Transform.get_position(pUVar15);
					pWVar32 = this.__8__1;
					(this._mz_5__26).x = UVar80.x;
					(this._mz_5__26).y = UVar80.y;
					(this._mz_5__26).z = UVar80.z;
					if ((pWVar32 != null) && ((pWVar33 = pWVar32.gun, pWVar33 != 0x0 && (pUVar15 = pWVar33.muzzle, pUVar15 != null)))) {
						UVar80 = UnityEngine_Transform.get_forward(pUVar15);
						(this._md_5__27).x = UVar80.x;
						(this._md_5__27).y = UVar80.y;
						(this._md_5__27).z = UVar80.z;
						pWVar30 = this._right_5__6;
						SStack_180.hasValue = false;
						SStack_180._1_3_ = 0;
						SStack_180.value.grip = 0.0;
						SStack_180.value.trigger = 0.0;
						SStack_180.value.primary = false;
						SStack_180.value.secondary = false;
						SStack_180.value._10_2_ = 0;
						SStack_180.value.stick.x = 0.0;
						SStack_180.value.stick.y = 0.0;
						uVar25 = NEON_fmov(0x3f800000,4);
						auStack_210._0_4_ = (undefined4)uVar25;
						auStack_210._4_4_ = (undefined4)((ulong)uVar25 >> 0x20);
						auStack_210._8_4_ = 0.0;
						fStack_204 = 0.0;
						fStack_200 = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_180,auStack_210,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar30 != null) {
							(pWVar30._Simulated_k__BackingField).value.stick = SStack_180.value.stick;
							(pWVar30._Simulated_k__BackingField).value.trigger = SStack_180.value.trigger;
							(pWVar30._Simulated_k__BackingField).value.primary = SStack_180.value.primary;
							(pWVar30._Simulated_k__BackingField).value.secondary = SStack_180.value.secondary;
							*(undefined2 *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = SStack_180.value._10_2_;
							(pWVar30._Simulated_k__BackingField).hasValue = SStack_180.hasValue;
							*(undefined3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = SStack_180._1_3_;
							(pWVar30._Simulated_k__BackingField).value.grip = SStack_180.value.grip;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar12 = 0xb;
							goto code_r0x02b02780;
						}
					}
				}
			}
			break;
		case 0xb:
			pWVar30 = this._right_5__6;
			this.__1__state = -1;
			SStack_180.hasValue = false;
			SStack_180._1_3_ = 0;
			SStack_180.value.grip = 0.0;
			SStack_180.value.trigger = 0.0;
			SStack_180.value.primary = false;
			SStack_180.value.secondary = false;
			SStack_180.value._10_2_ = 0;
			SStack_180.value.stick.x = 0.0;
			SStack_180.value.stick.y = 0.0;
			auStack_210._0_4_ = 1.0;
			fStack_204 = 0.0;
			fStack_200 = 0.0;
			auStack_210._4_4_ = 0.0;
			auStack_210._8_4_ = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_180,auStack_210, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar30 != null) {
				(pWVar30._Simulated_k__BackingField).value.stick = SStack_180.value.stick;
				(pWVar30._Simulated_k__BackingField).value.trigger = SStack_180.value.trigger;
				(pWVar30._Simulated_k__BackingField).value.primary = SStack_180.value.primary;
				(pWVar30._Simulated_k__BackingField).value.secondary = SStack_180.value.secondary;
				*(undefined2 *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = SStack_180.value._10_2_;
				(pWVar30._Simulated_k__BackingField).hasValue = SStack_180.hasValue;
				*(undefined3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = SStack_180._1_3_;
				(pWVar30._Simulated_k__BackingField).value.grip = SStack_180.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0xc;
				goto code_r0x02b02780;
			}
			break;
		case 0xc:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xd;
			goto code_r0x02b02780;
		case 0xd:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xe;
		code_r0x02b02780:
			this.__1__state = iVar12;
			return true;
		case 0xe:
			this.__1__state = -1;
			if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfHeadshotSelfTest.BurstShots = Wardraft_Dev_SelfHeadshotSelfTest.BurstShots + 1;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._rep_5__23 < Wardraft_Combat_SelfHit._Reported_k__BackingField) {
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar69 = (float)Wardraft_Combat_SelfHit. _LastReportedPart_k__BackingField;
			}
			else {
				fVar69 = -NAN;
			}
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar32 = this.__8__1;
			ppSVar36 = &"muzzle-inside";
			if (Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField <= this._res_5__24) {
				ppSVar36 = &"bullet";
			}
			if (pWVar32 != null) {
				if (pWVar32.fired != this._f0_5__25) {
					if (fVar69 == 0.0) {
						this._head_5__14 = this._head_5__14 + 1;
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_SelfHeadshotSelfTest.BurstHeadHits = Wardraft_Dev_SelfHeadshotSelfTest.BurstHeadHits + 1;
					}
					else {
						pSVar17 = *ppSVar36;
						if ((int)fVar69 < 0) {
							this._none_5__16 = this._none_5__16 + 1;
						}
						else {
							this._other_5__15 = this._other_5__15 + 1;
						}
						pUVar1 = &(pWVar32.last).origin;
						fVar71 = pUVar1.x;
						fVar70 = (pWVar32.last).origin.y;
						fVar77 = (pWVar32.last).origin.z;
						UVar81 = *pUVar1;
						UVar5 = *pUVar1;
						UVar80 = *pUVar1;
						fVar68 = (pWVar32.last).direction.x;
						fVar75 = (pWVar32.last).direction.y;
						fVar73 = (pWVar32.last).direction.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar56 = SQRT(fVar73 * fVar73 + fVar68 * fVar68 + fVar75 * fVar75);
						if (fVar56 <= 1e-05) {
							pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar68 = (pUVar35.zeroVector).x;
							fVar75 = (pUVar35.zeroVector).y;
							fVar73 = (pUVar35.zeroVector).z;
						}
						else {
							fVar68 = fVar68 / fVar56;
							fVar75 = fVar75 / fVar56;
							fVar73 = fVar73 / fVar56;
						}
						if (this._me_5__3 == null) break;
						pWVar47 = this._me_5__3.hitboxes;
						fVar56 = fVar71 + fVar68 * 1.5;
						fVar74 = fVar70 + fVar75 * 1.5;
						fVar78 = fVar77 + fVar73 * 1.5;
						if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						b.y = fVar74;
						b.x = fVar56;
						b.z = fVar78;
						bVar10 = Wardraft_Combat_SelfHit.TryHit(pWVar47,UVar80,b,&iStack_f4,auStack_100, &UStack_b0,-1,0);
						if (this._data_5__10 == null) break;
						iVar12 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(this._data_5__10.bulletHitMask).m_Mask);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						UVar80.y = fVar75;
						UVar80.x = fVar68;
						UVar80.z = fVar73;
						bVar11 = UnityEngine_Physics.Raycast(UVar5,UVar80,&UStack_130,1.5,iVar12,1);
						if ((this._me_5__3 == null) || (pWVar47 = this._me_5__3.hitboxes, pWVar47 == null)) break;
						Wardraft_Combat_PlayerHitboxes.GetPart(pWVar47,0,&UStack_140,&UStack_b0,(float *)auStack_144);
						p.y = UStack_140.y;
						p.x = UStack_140.x;
						p.z = UStack_140.z;
						UVar5.y = fVar74;
						UVar5.x = fVar56;
						UVar5.z = fVar78;
						fVar68 = Wardraft_Combat_SelfHit.DistancePointSegment(p,UVar81,UVar5);
						pSVar16 = this._sb_5__2;
						values = func_0x02600adc(string___TypeInfo,9);
						pSVar20 = func_0x02600adc(object___TypeInfo,8);
						pSVar52 = "  [{0} #{1}] part {2} ({3}), blocked {4}; shot line passes {5:F1} cm from the head centre (r {6:F1}, counted r {7:F1}); ";
						ppSVar36 = &"touch";
						if (this._mode_5__13 != 0) {
							ppSVar36 = &"30cm";
						}
						if (pSVar20 == null) break;
						pSVar54 = *ppSVar36;
						if ((pSVar54 != null) && (lVar21 = func_0x02600b70(pSVar54,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((int)pSVar20.Length == 0) goto code_r0x02b02d6c;
						pSVar20[0] = pSVar54;
						func_0x026009b8(pSVar20.m_Items,pSVar54);
						SStack_180._0_4_ = this._s_5__17;
						pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_180);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 2) goto code_r0x02b02d6c;
						pSVar20[1] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 1,pIVar22);
						auStack_210._0_4_ = fVar69;
						pIVar22 = func_0x02600b74(int_TypeInfo,auStack_210);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 3) goto code_r0x02b02d6c;
						pSVar20[2] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 2,pIVar22);
						if ((pSVar17 != null) && (lVar21 = func_0x02600b70(pSVar17,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 4) goto code_r0x02b02d6c;
						pSVar20[3] = pSVar17;
						func_0x026009b8(pSVar20.m_Items + 3,pSVar17);
						if (this.__8__1 == null) break;
						auStack_244[0] = (this.__8__1.last).blocked;
						pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_244);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 5) goto code_r0x02b02d6c;
						pSVar20[4] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 4,pIVar22);
						fStack_248 = fVar68 * 100.0;
						pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_248);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 6) goto code_r0x02b02d6c;
						pSVar20[5] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 5,pIVar22);
						fStack_24c = this._headR_5__18 * 100.0;
						pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_24c);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 7) goto code_r0x02b02d6c;
						pSVar20[6] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 6,pIVar22);
						fVar69 = this._headR_5__18;
						if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_250 = fVar69 * Wardraft_Combat_SelfHit.Shrink * 100.0;
						pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_250);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if ((uint)pSVar20.Length < 8) goto code_r0x02b02d6c;
						pSVar20[7] = pIVar22;
						func_0x026009b8(pSVar20.m_Items + 7,pIVar22);
						pSVar17 = System_String.Format(pSVar52,pSVar20);
						if (values == null) break;
						if ((int)values.Length == 0) goto code_r0x02b02d6c;
						values[0] = pSVar17;
						func_0x026009b8(values.m_Items,pSVar17);
						if ((uint)values.Length < 2) goto code_r0x02b02d6c;
						values[1] = "analytic first part ";
						func_0x026009b8();
						pSVar17 = "none";
						if (bVar10) {
							pSVar17 = System_Int32.ToString((int)&iStack_f4);
						}
						if ((uint)values.Length < 3) goto code_r0x02b02d6c;
						values[2] = pSVar17;
						func_0x026009b8(values.m_Items + 2);
						if ((uint)values.Length < 4) goto code_r0x02b02d6c;
						values[3] = " at ";
						func_0x026009b8();
						pSVar17 = "-";
						if (bVar10) {
							uVar7 = auStack_100._0_4_;
							uVar8 = auStack_100._4_4_;
							uVar9 = auStack_100._8_4_;
							fVar71 = fVar71 - (float)uVar7;
							fVar70 = fVar70 - (float)uVar8;
							fVar77 = fVar77 - (float)uVar9;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							auStack_144 = (undefined1  [4]) (SQRT(fVar77 * fVar77 + fVar71 * fVar71 + fVar70 * fVar70) * 100.0);
							pSVar17 = System_Single.ToString((float)auStack_144,auStack_144, "F1");
							pSVar17 = System_String.Concat(pSVar17," cm");
						}
						if ((uint)values.Length < 5) goto code_r0x02b02d6c;
						values[4] = pSVar17;
						func_0x026009b8(values.m_Items + 4);
						if ((uint)values.Length < 6) goto code_r0x02b02d6c;
						values[5] = "; first collider ";
						func_0x026009b8();
						pSVar17 = "none";
						if (bVar11) {
							pUVar24 =  UnityEngine_RaycastHit.get_collider(&UStack_130);
							if (pUVar24 == null) break;
							pSVar17 = UnityEngine_Object.get_name(pUVar24);
							__this_02 = UnityEngine_RaycastHit.get_collider(&UStack_130);
							if ((__this_02 == null) || (__this_03 = UnityEngine_Component.get_gameObject(__this_02), __this_03 == null)) break;
							iVar12 = UnityEngine_GameObject.get_layer(__this_03);
							pSVar52 = UnityEngine_LayerMask.LayerToName(iVar12);
							fVar69 = UnityEngine_RaycastHit.get_distance(&UStack_130);
							SStack_180._0_4_ = fVar69 * 100.0;
							pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_180);
							pSVar17 = System_String.Format("{0} (layer {1}) at {2:F1} cm",pSVar17, pSVar52,pIVar22);
						}
						if ((uint)values.Length < 7) goto code_r0x02b02d6c;
						values[6] = pSVar17;
						func_0x026009b8(values.m_Items + 6);
						if ((uint)values.Length < 8) goto code_r0x02b02d6c;
						values[7] = "; ";
						func_0x026009b8();
						fVar75 = UStack_140.z;
						fVar68 = UStack_140.y;
						fVar69 = UStack_140.x;
						fVar73 = (this._mz_5__26).x;
						fVar70 = (this._mz_5__26).y;
						fVar77 = (this._mz_5__26).z;
						fVar73 = fVar73 - fVar69;
						fVar70 = fVar70 - fVar68;
						fVar77 = fVar77 - fVar75;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						SStack_180._0_4_ = SQRT(fVar77 * fVar77 + fVar73 * fVar73 + fVar70 * fVar70) * 100.0;
						pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_180);
						fVar69 = (this._md_5__27).x;
						fVar75 = (this._md_5__27).y;
						fVar68 = (this._md_5__27).z;
						fVar70 = UStack_140.x - (this._mz_5__26).x;
						fVar77 = UStack_140.y - (this._mz_5__26).y;
						fVar73 = UStack_140.z - (this._mz_5__26).z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar71 = SQRT((fVar68 * fVar68 + fVar69 * fVar69 + fVar75 * fVar75) * (fVar73 * fVar73 + fVar70 * fVar70 + fVar77 * fVar77));
						fVar56 = 0.0;
						if (1e-15 <= fVar71) {
							fVar71 = (fVar68 * fVar73 + fVar69 * fVar70 + fVar75 * fVar77) / fVar71;
							if (fVar71 < -1.0) {
								fVar71 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar58 = (double)FUN_05699c10((double)fVar71);
							fVar56 = (float)dVar58 * 57.29578;
						}
						auStack_210._0_4_ = fVar56;
						arg1 = func_0x02600b74(float_TypeInfo,auStack_210);
						pSVar17 = System_String.Format("muzzle->head {0:F1} cm, aim {1:F1} deg",pIVar22,arg1);
						if ((uint)values.Length < 9) goto code_r0x02b02d6c;
						values[8] = pSVar17;
						func_0x026009b8();
						pSVar17 = System_String.Concat(values);
						if (pSVar16 == null) break;
						System_Text_StringBuilder.AppendLine(pSVar16,pSVar17);
					}
					(this._from_5__19).z = 0.0;
					(this._from_5__19).x = 0.0;
					(this._from_5__19).y = 0.0;
					(this._aimAt_5__21).x = 0.0;
					(this._aimAt_5__21).y = 0.0;
					(this._muzzleAt_5__22).y = 0.0;
					(this._muzzleAt_5__22).z = 0.0;
					*(undefined8 *)&(this._aimAt_5__21).z = 0;
					*(undefined8 *)&(this._mz_5__26).z = 0;
					(this._md_5__27).y = 0.0;
					(this._md_5__27).z = 0.0;
					(this._mz_5__26).x = 0.0;
					(this._mz_5__26).y = 0.0;
					goto code_r0x02b02770;
				}
				pSVar16 = this._sb_5__2;
				this._none_5__16 = this._none_5__16 + 1;
				pSVar20 = func_0x02600adc(object___TypeInfo,4);
				pSVar17 = "  [{0} #{1}] NO SHOT FIRED (chambered {2}, safe {3})";
				ppSVar36 = &"touch";
				if (this._mode_5__13 != 0) {
					ppSVar36 = &"30cm";
				}
				if (pSVar20 != null) {
					pSVar52 = *ppSVar36;
					if ((pSVar52 != null) && (lVar21 = func_0x02600b70(pSVar52,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) {
		code_r0x02b02d70:
						uVar25 = func_0x02600cac();
						FUN_02600b5c(uVar25,0);
					}
					if ((int)pSVar20.Length != 0) {
						pSVar20[0] = pSVar52;
						func_0x026009b8(pSVar20.m_Items,pSVar52);
						SStack_180._0_4_ = this._s_5__17;
						pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_180);
						if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
						if (1 < (uint)pSVar20.Length) {
							pSVar20[1] = pIVar22;
							func_0x026009b8(pSVar20.m_Items + 1,pIVar22);
							if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
								auStack_210[0] = pWVar33._HasRoundChambered_k__BackingField;
								pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_210);
								if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
								if ((uint)pSVar20.Length < 3) goto code_r0x02b02d6c;
								pSVar20[2] = pIVar22;
								func_0x026009b8(pSVar20.m_Items + 2,pIVar22);
								if ((this.__8__1 != null) && (pWVar33 = this.__8__1.gun, pWVar33 != null)) {
									bVar10 = Wardraft_Weapons_Gun.get_IsSafe(pWVar33);
									fStack_248 = (float)CONCAT31(fStack_248._1_3_,bVar10);
									pIVar22 = func_0x02600b74(bool_TypeInfo,&fStack_248);
									if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02b02d70;
									if ((uint)pSVar20.Length < 4) goto code_r0x02b02d6c;
									pSVar20[3] = pIVar22;
									func_0x026009b8(pSVar20.m_Items + 3,pIVar22);
									pSVar17 = System_String.Format(pSVar17,pSVar20);
									if (pSVar16 != null) {
										System_Text_StringBuilder.AppendLine(pSVar16,pSVar17);
										goto code_r0x02b02770;
									}
								}
							}
							break;
						}
					}
					goto code_r0x02b02d6c;
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			pWVar41 = this._g_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar41,null);
			if (bVar10) {
				if (this._g_5__8 == null) break;
				x = this._g_5__8._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar10) {
					if (this._net_5__4 == null) break;
					Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._g_5__8);
				}
			}
			pWVar30 = this._right_5__6;
			SStack_180.hasValue = false;
			SStack_180._1_3_ = 0;
			SStack_180.value.grip = 0.0;
			SStack_180.value.trigger = 0.0;
			SStack_180.value.primary = false;
			SStack_180.value.secondary = false;
			SStack_180.value._10_2_ = 0;
			SStack_180.value.stick.x = 0.0;
			SStack_180.value.stick.y = 0.0;
			if (pWVar30 != null) {
				(pWVar30._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar30._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar30._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar30._Simulated_k__BackingField).value.primary = false;
				(pWVar30._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar30._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar30._Simulated_k__BackingField).value.grip = 0.0;
				pWVar30 = this._left_5__5;
				auStack_210._0_4_ = 0.0;
				auStack_210._4_4_ = 0.0;
				auStack_210._8_4_ = 0.0;
				fStack_204 = 0.0;
				fStack_200 = 0.0;
				fStack_1fc = 0.0;
				if (pWVar30 != null) {
					(pWVar30._Simulated_k__BackingField).value.stick.x = 0.0;
					(pWVar30._Simulated_k__BackingField).value.stick.y = 0.0;
					(pWVar30._Simulated_k__BackingField).value.trigger = 0.0;
					(pWVar30._Simulated_k__BackingField).value.primary = false;
					(pWVar30._Simulated_k__BackingField).value.secondary = false;
					*(undefined2 *)&(pWVar30._Simulated_k__BackingField).value.field_0xa = 0;
					(pWVar30._Simulated_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar30._Simulated_k__BackingField).field_0x1 = 0;
					(pWVar30._Simulated_k__BackingField).value.grip = 0.0;
					pSVar16 = this._sb_5__2;
					if (pSVar16 != null) {
						pSVar17 =  (*(pSVar16.klass.vtable)._3_ToString.methodPtr) (pSVar16,(pSVar16.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar36 = &Wardraft_Dev_SelfHeadshotSelfTest. _BurstReport_k__BackingField;
						*ppSVar36 = pSVar17;
						func_0x026009b8(ppSVar36,pSVar17);
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar17 = Wardraft_Dev_SelfHeadshotSelfTest. _BurstReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar17);
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo);
						}
						Wardraft_Dev_SelfHeadshotSelfTest._BurstRunning_k__BackingField = false;
						return false;
					}
				}
			}
			break;
		default:
			return false;
		}
		code_r0x02b02d68:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfHeadshotSelfTest_<Burst>d__30_System_Collections_IEnumerator_Reset__);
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
private sealed class SelfHeadshotSelfTest.<Case>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1447
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatNetwork core; // 0x20
	public HandGrabber left; // 0x28
	public HandGrabber right; // 0x30
	public ItemNetwork net; // 0x38
	public string key; // 0x40
	private SelfHeadshotSelfTest.<>c__DisplayClass31_0 <>8__1; // 0x48
	public PlayerCombatState me; // 0x50
	public int mode; // 0x58
	public SelfHeadshotSelfTest <>4__this; // 0x60
	public string what; // 0x68
	private float <until>5__2; // 0x70
	private NetworkedGrabbable <g>5__3; // 0x78
	private Vector3 <target>5__4; // 0x80
	private Vector3 <from>5__5; // 0x8C
	private float <dist>5__6; // 0x98
	private int <hp>5__7; // 0x9C
	private int <sh>5__8; // 0xA0
	private int <resolved>5__9; // 0xA4
	private int <suicides>5__10; // 0xA8
	private float <muzzleToHead>5__11; // 0xAC
	private float <aimErr>5__12; // 0xB0
	private bool <chambered>5__13; // 0xB4
	private Action<Gun> <onShot>5__14; // 0xB8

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
		System_String_o **ppSVar1;
		UnityEngine_Vector2_o UVar2;
		bool bVar3;
		float fVar4;
		int iVar5;
		int iVar6;
		int actor;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		Wardraft_Combat_PlayerHitboxes_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *pSVar10;
		Il2CppObject *pIVar11;
		long lVar12;
		System_String_o *pSVar13;
		Wardraft_Combat_MatchStats_Line_o *pWVar14;
		UnityEngine_Transform_o *pUVar15;
		undefined8 uVar16;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedGun_o *pWVar17;
		Wardraft_Weapons_Gun_o *pWVar18;
		Wardraft_Combat_CombatNetwork_o *pWVar19;
		Wardraft_Interaction_HandGrabber_o *pWVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		System_Single_array *pSVar22;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar23;
		Wardraft_Dev_SelfHeadshotSelfTest_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar24;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Weapons_FireSelector_o *pWVar25;
		Wardraft_Weapons_Revolver_o *pWVar26;
		Wardraft_Dev_SelfHeadshotSelfTest___c__DisplayClass31_0_o *pWVar27;
		System_Action_Gun__o **ppSVar28;
		System_Action_Gun__o *pSVar29;
		Wardraft_Weapons_MagazineWell_o *x_00;
		Wardraft_Network_Items_ItemNetwork_o *pWVar30;
		Wardraft_Weapons_GunData_o *__this_01;
		Wardraft_Combat_MatchStats_o *pWVar31;
		System_String_o *pSVar32;
		System_String_o *pSVar33;
		float fVar34;
		double dVar35;
		undefined8 uVar36;
		float fVar37;
		float fVar38;
		undefined4 uVar39;
		float fVar40;
		undefined4 uVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar50;
		UnityEngine_Quaternion_o value_02;
		UnityEngine_Vector3_o toDirection;
		bool bStack_240;
		float fStack_228;
		float fStack_224;
		int iStack_220;
		int iStack_21c;
		int iStack_218;
		undefined1 auStack_214 [4];
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_210;
		undefined1 auStack_1e0 [12];
		float fStack_1d4;
		float fStack_1d0;
		float fStack_1cc;
		bool bStack_1c8;
		undefined7 uStack_1c7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1c0;
		int iStack_1b8;
		undefined4 uStack_1b4;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1b0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_180;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_150;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		float fStack_114;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Vector3_o UStack_d0;
		undefined1 auStack_c0 [8];
		undefined8 uStack_b8;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		uStack_b8 = 0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		auStack_c0._0_4_ = 0.0;
		auStack_c0._4_4_ = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		WStack_110.exactPose = false;
		WStack_110._25_7_ = 0;
		WStack_110.chambered = false;
		WStack_110._17_3_ = 0;
		WStack_110.rounds = 0;
		WStack_110.reserve = 0;
		WStack_110._44_4_ = 0;
		WStack_110.grabWith = 0x0;
		WStack_110.insertMag = 0x0;
		WStack_110.holdStill = false;
		WStack_110._1_3_ = 0;
		WStack_110.tag = 0;
		fStack_114 = 0.0;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar27 =  func_0x02600c80(Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass31_0_TypeInfo);
			System_Object.ctor(pWVar27);
			this.__8__1 = pWVar27;
			func_0x026009b8(&this.__8__1,pWVar27);
			fVar4 = UnityEngine_Time.get_time();
			this._until_5__2 = fVar4 + 15.0;
			goto code_r0x02b033e4;
		case 1:
			this.__1__state = -1;
		code_r0x02b033e4:
			if (this.core != null) {
				if ((this.core._LocalDead_k__BackingField != false) && (fVar4 = UnityEngine_Time.get_time(), fVar4 < this._until_5__2)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar6 = 2;
		code_r0x02b052b8:
				this.__1__state = iVar6;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this.core == null) break;
			Wardraft_Combat_CombatNetwork.EndLocalProtection(this.core);
			if (this.core == null) break;
			iVar6 = this.core._LocalHealth_k__BackingField;
			pWVar7 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar7 == null) break;
			if (iVar6 < pWVar7.maxHealth) {
				UStack_e0.z = 0.0;
				UStack_e0.x = 0.0;
				UStack_e0.y = 0.0;
				if (this.core != null) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(this.core,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 3;
					goto code_r0x02b052b8;
				}
				break;
			}
			goto code_r0x02b034f4;
		case 3:
			this.__1__state = -1;
			if (this.core == null) break;
			Wardraft_Combat_CombatNetwork.EndLocalProtection(this.core);
		code_r0x02b034f4:
			pWVar20 = this.left;
			if (pWVar20 == null) break;
			if (pWVar20._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar20);
			}
			pWVar20 = this.right;
			if (pWVar20 == null) break;
			if (pWVar20._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar20);
			}
			pWVar20 = this.left;
			auStack_1e0._0_4_ = 0.0;
			auStack_1e0._4_4_ = 0.0;
			auStack_1e0._8_4_ = 0.0;
			fStack_1d4 = 0.0;
			fStack_1d0 = 0.0;
			fStack_1cc = 0.0;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick = (UnityEngine_Vector2_o)((ulong)SStack_150.value.stick & 0xffffffff00000000);
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1e0, &SStack_150, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar20 == null) break;
			UVar2.y = fStack_1cc;
			UVar2.x = fStack_1d0;
			(pWVar20._Simulated_k__BackingField).value.stick = UVar2;
			(pWVar20._Simulated_k__BackingField).value.trigger = (float)auStack_1e0._8_4_;
			(pWVar20._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_1d4,0);
			(pWVar20._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_1d4 >> 8);
			*(short *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_1d4 >> 0x10);
			(pWVar20._Simulated_k__BackingField).hasValue = (bool)(char)auStack_1e0._0_4_;
			*(int3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = SUB43(auStack_1e0._0_4_,1);
			(pWVar20._Simulated_k__BackingField).value.grip = (float)auStack_1e0._4_4_;
			if (this.right == null) break;
			pWVar30 = this.net;
			pSVar13 = this.key;
			pUVar9 = UnityEngine_Component.get_transform(this.right);
			if (pUVar9 == null) break;
			UVar48 = UnityEngine_Transform.get_position(pUVar9);
			if ((this.right == null) || (pUVar9 = UnityEngine_Component.get_transform(this.right), pUVar9 == null)) break;
			UVar50 = UnityEngine_Transform.get_rotation(pUVar9);
			WStack_110.chambered = false;
			WStack_110._17_3_ = 0;
			WStack_110.rounds = 0;
			WStack_110.reserve = 0;
			WStack_110._44_4_ = 0;
			WStack_110.grabWith = 0x0;
			WStack_110.insertMag = 0x0;
			WStack_110.holdStill = false;
			WStack_110._1_3_ = 0;
			WStack_110.tag = 0;
			WStack_110.exactPose = true;
			WStack_110._25_7_ = 0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			uStack_138 = 1;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			uStack_128 = 0;
			uStack_130 = 0;
			if (pWVar30 == null) break;
			WStack_180.insertMag = 0x0;
			WStack_180.holdStill = false;
			WStack_180._1_3_ = 0;
			WStack_180.tag = 0;
			WStack_180.exactPose = true;
			WStack_180._25_7_ = 0;
			WStack_180.chambered = false;
			WStack_180._17_3_ = 0;
			WStack_180.rounds = 0;
			WStack_180.reserve = 0;
			WStack_180._44_4_ = 0;
			WStack_180.grabWith = 0x0;
			pWVar24 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar13,UVar48,UVar50,&WStack_180);
			ppWVar23 = &this._g_5__3;
			*ppWVar23 = pWVar24;
			func_0x026009b8(ppWVar23,pWVar24);
			if (((*ppWVar23 == null) || (pWVar17 = (*ppWVar23)._Gun_k__BackingField, pWVar17 == null)) || (this.__8__1 == null)) break;
			this.__8__1.gun = pWVar17.gun;
			func_0x026009b8();
			if (this.__8__1 == null) break;
			pWVar18 = this.__8__1.gun;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar18);
			if ((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) break;
			x_00 = pWVar18.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if ((bVar3) && (bVar3 = System_String.IsNullOrEmpty(pSVar13), !bVar3)) {
				if (this.net == null) break;
				Wardraft_Network_Items_ItemNetwork.Despawn(this.net,this._g_5__3);
				if (this.right == null) break;
				pWVar30 = this.net;
				pUVar9 = UnityEngine_Component.get_transform(this.right);
				if (pUVar9 == null) break;
				UVar48 = UnityEngine_Transform.get_position(pUVar9);
				if ((this.right == null) || (pUVar9 = UnityEngine_Component.get_transform(this.right), pUVar9 == null)) break;
				UVar50 = UnityEngine_Transform.get_rotation(pUVar9);
				WStack_110.reserve = 0;
				WStack_110._44_4_ = 0;
				WStack_110.grabWith = 0x0;
				WStack_110.insertMag = 0x0;
				WStack_110.holdStill = false;
				WStack_110._1_3_ = 0;
				WStack_110.tag = 0;
				WStack_110.exactPose = true;
				WStack_110._25_7_ = 0;
				WStack_110.chambered = false;
				WStack_110._17_3_ = 0;
				WStack_110.rounds = -1;
				SStack_150.value.trigger = 0.0;
				SStack_150.value.primary = false;
				SStack_150.value.secondary = false;
				SStack_150.value._10_2_ = 0;
				SStack_150.hasValue = false;
				SStack_150._1_3_ = 0;
				SStack_150.value.grip = 0.0;
				uStack_138 = 1;
				SStack_150.value.stick.x = 0.0;
				SStack_150.value.stick.y = -NAN;
				uStack_128 = 0;
				uStack_130 = 0;
				if (pWVar30 == null) break;
				WStack_1b0.insertMag = 0x0;
				WStack_1b0.holdStill = false;
				WStack_1b0._1_3_ = 0;
				WStack_1b0.tag = 0;
				WStack_1b0.exactPose = true;
				WStack_1b0._25_7_ = 0;
				WStack_1b0.chambered = false;
				WStack_1b0._17_3_ = 0;
				WStack_1b0.rounds = -1;
				WStack_1b0.reserve = 0;
				WStack_1b0._44_4_ = 0;
				WStack_1b0.grabWith = 0x0;
				pWVar24 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar13,UVar48,UVar50,&WStack_1b0);
				if (this.right == null) break;
				pWVar30 = this.net;
				pSVar13 = this.key;
				pUVar9 = UnityEngine_Component.get_transform(this.right);
				if (pUVar9 == null) break;
				UVar48 = UnityEngine_Transform.get_position(pUVar9);
				if ((this.right == null) || (pUVar9 = UnityEngine_Component.get_transform(this.right), pUVar9 == null)) break;
				UVar50 = UnityEngine_Transform.get_rotation(pUVar9);
				WStack_110.holdStill = false;
				WStack_110._1_3_ = 0;
				WStack_110.tag = 0;
				WStack_110.chambered = false;
				WStack_110._17_3_ = 0;
				WStack_110.rounds = 0;
				WStack_110.reserve = 0;
				WStack_110._44_4_ = 0;
				WStack_110.grabWith = 0x0;
				WStack_110.exactPose = true;
				WStack_110._25_7_ = 0;
				WStack_110.insertMag = pWVar24;
				func_0x026009b8((ulong)&WStack_110 | 8,pWVar24);
				uVar16 = WStack_110._16_8_;
				WStack_110.chambered = true;
				auStack_1e0._8_4_ = SUB84(WStack_110.insertMag,0);
				fStack_1d4 = (float)((ulong)WStack_110.insertMag >> 0x20);
				auStack_1e0._0_4_ = WStack_110._0_4_;
				auStack_1e0._4_4_ = WStack_110.tag;
				bStack_1c8 = WStack_110.exactPose;
				uStack_1c7 = WStack_110._25_7_;
				fStack_1d0 = WStack_110._16_4_;
				fStack_1cc = SUB84(uVar16,4);
				iStack_1b8 = WStack_110.reserve;
				uStack_1b4 = WStack_110._44_4_;
				pWStack_1c0 = WStack_110.grabWith;
				if (pWVar30 == null) break;
				WStack_210.insertMag = WStack_110.insertMag;
				WStack_210.holdStill = WStack_110.holdStill;
				WStack_210._1_3_ = WStack_110._1_3_;
				WStack_210.tag = WStack_110.tag;
				WStack_210.rounds = (int)fStack_1cc;
				WStack_210._16_4_ = fStack_1d0;
				WStack_210.exactPose = WStack_110.exactPose;
				WStack_210._25_7_ = WStack_110._25_7_;
				WStack_210.reserve = WStack_110.reserve;
				WStack_210._44_4_ = WStack_110._44_4_;
				WStack_210.grabWith = WStack_110.grabWith;
				pWVar24 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar30,pSVar13,UVar48,UVar50,&WStack_210);
				this._g_5__3 = pWVar24;
				func_0x026009b8(ppWVar23,pWVar24);
				if (((this._g_5__3 == null) || (pWVar17 = this._g_5__3._Gun_k__BackingField, pWVar17 == null)) || (this.__8__1 == null)) break;
				this.__8__1.gun = pWVar17.gun;
				func_0x026009b8();
			}
			if ((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) break;
			pWVar26 = pWVar18.revolver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar26,null);
			if ((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) break;
			if (bVar3) {
				if (pWVar18.revolver == null) break;
				Wardraft_Weapons_Revolver.SetAll(pWVar18.revolver,1);
			}
			else {
				Wardraft_Weapons_Gun.DebugSetChambered(pWVar18,true);
			}
			if ((this._g_5__3 == null) || (this.right == null)) break;
			Wardraft_Interaction_HandGrabber.ForceGrab(this.right,  this._g_5__3._Grabbable_k__BackingField);
			pWVar20 = this.right;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			auStack_1e0._0_4_ = 1.0;
			fStack_1d4 = 0.0;
			fStack_1d0 = 0.0;
			auStack_1e0._4_4_ = 0.0;
			auStack_1e0._8_4_ = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,auStack_1e0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar20 == null) break;
			(pWVar20._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
			(pWVar20._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
			(pWVar20._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
			(pWVar20._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
			*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
			(pWVar20._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
			*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
			(pWVar20._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
			if ((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) break;
			pWVar25 = pWVar18.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar25,null);
			if (bVar3) {
				if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (pWVar25 = pWVar18.selector, pWVar25 == null)) break;
				bVar3 = Wardraft_Weapons_FireSelector.get_IsSafe(pWVar25);
				if (bVar3) {
					if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (pWVar25 = pWVar18.selector, pWVar25 == null)) break;
					Wardraft_Weapons_FireSelector.TrySetMode(pWVar25,1);
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 4;
			goto code_r0x02b052b8;
		case 4:
			this.__1__state = -1;
			pUVar9 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
			if (pUVar9 != null) {
				UVar48 = UnityEngine_Transform.get_forward(pUVar9);
				fVar43 = UVar48.z;
				fVar4 = UVar48.y;
				fVar45 = UVar48.x;
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar46 = (pUVar21.upVector).x;
				fVar47 = (pUVar21.upVector).y;
				fVar44 = (pUVar21.upVector).z;
				fVar34 = fVar44 * fVar44 + fVar46 * fVar46 + fVar47 * fVar47;
				if (UnityEngine_Mathf.Epsilon <= fVar34) {
					fVar37 = fVar43 * fVar44 + fVar45 * fVar46 + fVar4 * fVar47;
					fVar45 = fVar45 - (fVar46 * fVar37) / fVar34;
					fVar4 = fVar4 - (fVar47 * fVar37) / fVar34;
					fVar43 = fVar43 - (fVar44 * fVar37) / fVar34;
				}
				UStack_e0.y = fVar4;
				UStack_e0.x = fVar45;
				UStack_e0.z = fVar43;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar44 = SQRT(fVar43 * fVar43 + fVar45 * fVar45 + fVar4 * fVar4);
				if (fVar44 <= 1e-05) {
					pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar45 = (pUVar21.zeroVector).x;
					fVar4 = (pUVar21.zeroVector).y;
					fVar43 = (pUVar21.zeroVector).z;
				}
				else {
					fVar45 = fVar45 / fVar44;
					fVar4 = fVar4 / fVar44;
					fVar43 = fVar43 / fVar44;
				}
				if (this.left != null) {
					pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar44 = (pUVar21.upVector).x;
					fVar47 = (pUVar21.upVector).y;
					fVar46 = (pUVar21.upVector).z;
					pUVar15 = UnityEngine_Component.get_transform(this.left);
					UVar48 = UnityEngine_Transform.get_position(pUVar9);
					if (pUVar15 != null) {
						pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar34 = fVar43 * fVar47 - fVar4 * fVar46;
						fVar46 = fVar45 * fVar46 - fVar43 * fVar44;
						fVar44 = fVar4 * fVar44 - fVar45 * fVar47;
						value.z = (UVar48.z - (pUVar21.upVector).z * 0.9) - fVar44 * 0.5;
						value.y = (UVar48.y - (pUVar21.upVector).y * 0.9) - fVar46 * 0.5;
						value.x = (UVar48.x - (pUVar21.upVector).x * 0.9) - fVar34 * 0.5;
						UnityEngine_Transform.set_position(pUVar15,value);
						if ((this.me != null) && (pWVar8 = this.me.hitboxes, pWVar8 != null)) {
							Wardraft_Combat_PlayerHitboxes.GetPart(pWVar8,0,&UStack_b0,&UStack_e0,(float *)((long)&uStack_b8 + 4));
							if ((this.me != null) && (pWVar8 = this.me.hitboxes, pWVar8 != null)) {
								Wardraft_Combat_PlayerHitboxes.GetPart(pWVar8,1,auStack_c0,&UStack_d0,&fStack_114);
								uVar36 = UStack_b0._0_8_;
								fVar47 = UStack_b0.z;
								if (this.mode == 3) {
									uVar36._0_4_ = auStack_c0._0_4_ + (UStack_d0.x - auStack_c0._0_4_) * 0.6;
									uVar36._4_4_ = auStack_c0._4_4_ + (UStack_d0.y - auStack_c0._4_4_) * 0.6;
									fVar47 = (float)uStack_b8 + (UStack_d0.z - (float)uStack_b8) * 0.6;
								}
								(this._target_5__4).x = (float)uVar36;
								(this._target_5__4).y = SUB84(uVar36,4);
								(this._target_5__4).z = fVar47;
								fVar45 = fVar45 + fVar34 * 0.35;
								fVar4 = fVar4 + fVar46 * 0.35;
								fVar43 = fVar43 + fVar44 * 0.35;
								UStack_e0.y = fVar4;
								UStack_e0.x = fVar45;
								UStack_e0.z = fVar43;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar44 = SQRT(fVar43 * fVar43 + fVar45 * fVar45 + fVar4 * fVar4);
								if (fVar44 <= 1e-05) {
									pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar45 = (pUVar21.zeroVector).x;
									fVar4 = (pUVar21.zeroVector).y;
									fVar43 = (pUVar21.zeroVector).z;
								}
								else {
									fVar45 = fVar45 / fVar44;
									fVar4 = fVar4 / fVar44;
									fVar43 = fVar43 / fVar44;
								}
								iVar6 = this.mode;
								(this._from_5__5).x = fVar45;
								(this._from_5__5).y = fVar4;
								(this._from_5__5).z = fVar43;
								if (iVar6 == 0) {
									fVar44 = uStack_b8._4_4_;
									if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar22 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
									if (pSVar22 == null) break;
									if ((int)pSVar22.Length == 0) goto code_r0x02b0534c;
									fVar45 = (this._from_5__5).x;
									fVar4 = (this._from_5__5).y;
									fVar43 = (this._from_5__5).z;
									fVar44 = fVar44 * pSVar22[0] + 0.004;
								}
								else {
									fVar44 = *(float *)(&UNK_01156c30 /* constant table: float[] {0.3, 0.03, 0} or int[] {1050253722, 1022739087, 2, 0} */ + (ulong)(iVar6 == 1) * 4);
								}
								pWVar27 = this.__8__1;
								this._dist_5__6 = fVar44;
								if (pWVar27 != null) {
									fVar46 = (this._target_5__4).x;
									fVar34 = (this._target_5__4).y;
									fVar47 = (this._target_5__4).z;
									iVar6 = 4;
									fVar45 = fVar46 + fVar45 * fVar44;
									fVar37 = fVar34 + fVar4 * fVar44;
									fVar4 = fVar47 + fVar43 * fVar44;
									while ((pWVar27.gun != 0x0 && (pUVar9 = pWVar27.gun.muzzle, pUVar9 != null))) {
										UVar48 = UnityEngine_Transform.get_position(pUVar9);
										fVar46 = fVar46 - UVar48.x;
										fVar34 = fVar34 - UVar48.y;
										fVar47 = fVar47 - UVar48.z;
										UStack_e0.y = fVar34;
										UStack_e0.x = fVar46;
										UStack_e0.z = fVar47;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar43 = SQRT(fVar47 * fVar47 + fVar46 * fVar46 + fVar34 * fVar34);
										if (fVar43 <= 1e-05) {
											pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar46 = (pUVar21.zeroVector).x;
											fVar34 = (pUVar21.zeroVector).y;
											fVar47 = (pUVar21.zeroVector).z;
										}
										else {
											fVar46 = fVar46 / fVar43;
											fVar34 = fVar34 / fVar43;
											fVar47 = fVar47 / fVar43;
										}
										if (this.mode == 1) {
											fVar46 = -(this._from_5__5).x;
											fVar34 = -(this._from_5__5).y;
											fVar47 = -(this._from_5__5).z;
										}
										if (this.right == null) break;
										pUVar9 = UnityEngine_Component.get_transform(this.right);
										if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (pUVar15 = pWVar18.muzzle, pUVar15 == null)) break;
										UVar48 = UnityEngine_Transform.get_forward(pUVar15);
										toDirection.y = fVar34;
										toDirection.x = fVar46;
										toDirection.z = fVar47;
										UVar50 = UnityEngine_Quaternion.FromToRotation(UVar48,toDirection);
										fVar46 = UVar50.w;
										fVar47 = UVar50.z;
										fVar44 = UVar50.y;
										fVar43 = UVar50.x;
										if ((this.right == null) || (pUVar15 = UnityEngine_Component.get_transform(this.right), pUVar15 == null)) break;
										UVar50 = UnityEngine_Transform.get_rotation(pUVar15);
										fVar42 = UVar50.w;
										fVar40 = UVar50.z;
										fVar38 = UVar50.y;
										fVar34 = UVar50.x;
										if (pUVar9 == null) break;
										value_02.w = ((fVar46 * fVar42 - fVar43 * fVar34) - fVar44 * fVar38) - fVar47 * fVar40;
										value_02.z = (fVar43 * fVar38 + fVar46 * fVar40 + fVar47 * fVar42) - fVar44 * fVar34;
										value_02.y = (fVar47 * fVar34 + fVar46 * fVar38 + fVar44 * fVar42) - fVar43 * fVar40;
										value_02.x = (fVar44 * fVar40 + fVar46 * fVar34 + fVar43 * fVar42) - fVar47 * fVar38;
										UnityEngine_Transform.set_rotation(pUVar9,value_02);
										if ((this.right == null) || (pUVar9 = UnityEngine_Component.get_transform(this.right), pUVar9 == null)) break;
										UVar48 = UnityEngine_Transform.get_position(pUVar9);
										if ((this.__8__1 == null) || ((pWVar18 = this.__8__1.gun, pWVar18 == 0x0 || (pUVar15 = pWVar18.muzzle, pUVar15 == null)))) break;
										UVar49 = UnityEngine_Transform.get_position(pUVar15);
										value_01.x = UVar48.x + (fVar45 - UVar49.x);
										value_01.y = UVar48.y + (fVar37 - UVar49.y);
										value_01.z = UVar48.z + (fVar4 - UVar49.z);
										UnityEngine_Transform.set_position(pUVar9,value_01);
										iVar6 = iVar6 + -1;
										if (iVar6 == 0) {
											pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar11,0.35);
											this.__2__current = pIVar11;
											func_0x026009b8(&this.__2__current,pIVar11);
											iVar6 = 5;
											goto code_r0x02b052b8;
										}
										fVar46 = (this._target_5__4).x;
										fVar34 = (this._target_5__4).y;
										pWVar27 = this.__8__1;
										fVar47 = (this._target_5__4).z;
										if (pWVar27 == null) break;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this.me != null) && (pWVar8 = this.me.hitboxes, pWVar8 != null)) {
				Wardraft_Combat_PlayerHitboxes.GetPart(pWVar8,0,&UStack_b0,&UStack_e0,&fStack_114);
				if ((this.me != null) && (pWVar8 = this.me.hitboxes, pWVar8 != null)) {
					Wardraft_Combat_PlayerHitboxes.GetPart(pWVar8,1,auStack_c0,&UStack_d0,&fStack_114);
					iVar6 = this.mode;
					uVar16 = UStack_b0._0_8_;
					fVar4 = UStack_b0.z;
					if (iVar6 == 3) {
						uVar16._0_4_ = auStack_c0._0_4_ + (UStack_d0.x - auStack_c0._0_4_) * 0.6;
						uVar16._4_4_ = auStack_c0._4_4_ + (UStack_d0.y - auStack_c0._4_4_) * 0.6;
						fVar4 = (float)uStack_b8 + (UStack_d0.z - (float)uStack_b8) * 0.6;
					}
					uVar39 = (this._from_5__5).x;
					uVar41 = (this._from_5__5).y;
					fVar45 = (this._from_5__5).z;
					fVar43 = this._dist_5__6;
					(this._target_5__4).x = (float)uVar16;
					(this._target_5__4).y = SUB84(uVar16,4);
					(this._target_5__4).z = fVar4;
					iVar5 = 3;
					while( true ) {
						if (iVar6 == 1) {
							fVar44 = -(this._from_5__5).x;
							fVar47 = -(this._from_5__5).y;
							fVar46 = -(this._from_5__5).z;
						}
						else {
							if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (pUVar9 = pWVar18.muzzle, pUVar9 == null)) goto code_r0x02b04d58;
							fVar44 = (this._target_5__4).x;
							fVar47 = (this._target_5__4).y;
							fVar46 = (this._target_5__4).z;
							UVar48 = UnityEngine_Transform.get_position(pUVar9);
							fVar44 = fVar44 - UVar48.x;
							fVar47 = fVar47 - UVar48.y;
							fVar46 = fVar46 - UVar48.z;
							UStack_e0.y = fVar47;
							UStack_e0.x = fVar44;
							UStack_e0.z = fVar46;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar34 = SQRT(fVar46 * fVar46 + fVar44 * fVar44 + fVar47 * fVar47);
							if (fVar34 <= 1e-05) {
								pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar44 = (pUVar21.zeroVector).x;
								fVar47 = (pUVar21.zeroVector).y;
								fVar46 = (pUVar21.zeroVector).z;
							}
							else {
								fVar44 = fVar44 / fVar34;
								fVar47 = fVar47 / fVar34;
								fVar46 = fVar46 / fVar34;
							}
						}
						if (this.right == null) goto code_r0x02b04d58;
						pUVar9 = UnityEngine_Component.get_transform(this.right);
						if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (pUVar15 = pWVar18.muzzle, pUVar15 == null)) goto code_r0x02b04d58;
						UVar48 = UnityEngine_Transform.get_forward(pUVar15);
						UVar49.y = fVar47;
						UVar49.x = fVar44;
						UVar49.z = fVar46;
						UVar50 = UnityEngine_Quaternion.FromToRotation(UVar48,UVar49);
						fVar34 = UVar50.w;
						fVar46 = UVar50.z;
						fVar47 = UVar50.y;
						fVar44 = UVar50.x;
						if ((this.right == null) || (pUVar15 = UnityEngine_Component.get_transform(this.right), pUVar15 == null)) goto code_r0x02b04d58;
						UVar50 = UnityEngine_Transform.get_rotation(pUVar15);
						fVar42 = UVar50.w;
						fVar40 = UVar50.z;
						fVar38 = UVar50.y;
						fVar37 = UVar50.x;
						if (pUVar9 == null) goto code_r0x02b04d58;
						UVar50.w = ((fVar34 * fVar42 - fVar44 * fVar37) - fVar47 * fVar38) - fVar46 * fVar40;
						UVar50.z = (fVar44 * fVar38 + fVar34 * fVar40 + fVar46 * fVar42) - fVar47 * fVar37;
						UVar50.y = (fVar46 * fVar37 + fVar34 * fVar38 + fVar47 * fVar42) - fVar44 * fVar40;
						UVar50.x = (fVar47 * fVar40 + fVar34 * fVar37 + fVar44 * fVar42) - fVar46 * fVar38;
						UnityEngine_Transform.set_rotation(pUVar9,UVar50);
						if ((this.right == null) || (pUVar9 = UnityEngine_Component.get_transform(this.right), pUVar9 == null)) goto code_r0x02b04d58;
						UVar48 = UnityEngine_Transform.get_position(pUVar9);
						if ((this.__8__1 == null) || ((pWVar18 = this.__8__1.gun, pWVar18 == 0x0 || (pUVar15 = pWVar18.muzzle, pUVar15 == null)))) goto code_r0x02b04d58;
						UVar49 = UnityEngine_Transform.get_position(pUVar15);
						value_00.x = UVar48.x + (((float)uVar16 + (float)uVar39 * fVar43) - UVar49.x);
						value_00.z = UVar48.z + ((fVar4 + fVar45 * fVar43) - UVar49.z);
						value_00.y = UVar48.y + ((SUB84(uVar16,4) + (float)uVar41 * fVar43) - UVar49.y);
						UnityEngine_Transform.set_position(pUVar9,value_00);
						if (iVar5 == 0) break;
						iVar6 = this.mode;
						iVar5 = iVar5 + -1;
					}
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 6;
					goto code_r0x02b052b8;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pWVar19 = this.core;
			if (pWVar19 != null) {
				this._hp_5__7 = pWVar19._LocalHealth_k__BackingField;
				this._sh_5__8 = pWVar19._SelfHits_k__BackingField;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar19 = this.core;
				this._resolved_5__9 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
				if (pWVar19 != null) {
					pWVar31 = pWVar19.Stats;
					iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar19);
					if ((pWVar31 != null) && (pWVar14 = Wardraft_Combat_MatchStats.Of(pWVar31,iVar6), pWVar14 != null)) {
						this._suicides_5__10 = pWVar14.suicides;
						if ((this.__8__1 != null) && ((pWVar18 = this.__8__1.gun, pWVar18 != 0x0 && (pUVar9 = pWVar18.muzzle, pUVar9 != null)))) {
							UVar48 = UnityEngine_Transform.get_position(pUVar9);
							fVar43 = (this._target_5__4).x;
							fVar45 = (this._target_5__4).y;
							fVar4 = (this._target_5__4).z;
							fVar43 = UVar48.x - fVar43;
							fVar45 = UVar48.y - fVar45;
							fVar4 = UVar48.z - fVar4;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							this._muzzleToHead_5__11 = SQRT(fVar4 * fVar4 + fVar43 * fVar43 + fVar45 * fVar45);
							if (((this.__8__1 != null) && (pWVar18 = this.__8__1.gun, pWVar18 != null)) && (pUVar9 = pWVar18.muzzle, pUVar9 != null)) {
								UVar48 = UnityEngine_Transform.get_forward(pUVar9);
								fVar43 = UVar48.z;
								fVar45 = UVar48.y;
								fVar4 = UVar48.x;
								if (((this.__8__1 != null) && (pWVar18 = this.__8__1.gun, pWVar18 != null)) && (pUVar9 = pWVar18.muzzle, pUVar9 != null)) {
									fVar44 = (this._target_5__4).x;
									fVar46 = (this._target_5__4).y;
									fVar47 = (this._target_5__4).z;
									UVar48 = UnityEngine_Transform.get_position(pUVar9);
									fVar44 = fVar44 - UVar48.x;
									fVar46 = fVar46 - UVar48.y;
									fVar47 = fVar47 - UVar48.z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar34 = SQRT((fVar43 * fVar43 + fVar4 * fVar4 + fVar45 * fVar45) * (fVar47 * fVar47 + fVar44 * fVar44 + fVar46 * fVar46));
									fVar37 = 0.0;
									if (1e-15 <= fVar34) {
										fVar34 = (fVar43 * fVar47 + fVar4 * fVar44 + fVar45 * fVar46) / fVar34;
										if (fVar34 < -1.0) {
											fVar34 = -1.0;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										dVar35 = (double)FUN_05699c10((double)fVar34);
										fVar37 = (float)dVar35 * 57.29578;
									}
									this._aimErr_5__12 = fVar37;
									if ((this.__8__1 != null) && (pWVar18 = this.__8__1.gun, pWVar18 != null)) {
										if (pWVar18._HasRoundChambered_k__BackingField == false) {
											pWVar26 = pWVar18.revolver;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Inequality(pWVar26,null);
										}
										else {
											bVar3 = true;
										}
										pWVar27 = this.__8__1;
										this._chambered_5__13 = bVar3;
										if (pWVar27 != null) {
											pWVar27.shots = 0;
											pSVar29 = func_0x02600c80(System_Action<Gun>_TypeInfo);
											System_Action<object>.ctor(pSVar29,pWVar27, (longlong) Method_Wardraft_Dev_SelfHeadshotSelfTest_<>c__DisplayClass31_0_<Case>b__0__,null);
											ppSVar28 = &this._onShot_5__14;
											*ppSVar28 = pSVar29;
											func_0x026009b8(ppSVar28,pSVar29);
											pSVar29 = *ppSVar28;
											if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Weapons_Gun.add_LocalShotFired(pSVar29);
											pWVar20 = this.right;
											SStack_150.hasValue = false;
											SStack_150._1_3_ = 0;
											SStack_150.value.grip = 0.0;
											SStack_150.value.trigger = 0.0;
											SStack_150.value.primary = false;
											SStack_150.value.secondary = false;
											SStack_150.value._10_2_ = 0;
											SStack_150.value.stick.x = 0.0;
											SStack_150.value.stick.y = 0.0;
											uVar16 = NEON_fmov(0x3f800000,4);
											auStack_1e0._0_4_ = (undefined4)uVar16;
											auStack_1e0._4_4_ = (undefined4)((ulong)uVar16 >> 0x20);
											auStack_1e0._8_4_ = 0.0;
											fStack_1d4 = 0.0;
											fStack_1d0 = 0.0;
											System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150, auStack_1e0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
											if (pWVar20 != null) {
												(pWVar20._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
												(pWVar20._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
												(pWVar20._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
												(pWVar20._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
												*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
												(pWVar20._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
												*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
												(pWVar20._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												iVar6 = 7;
												goto code_r0x02b052b8;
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
			pWVar20 = this.right;
			this.__1__state = -1;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			auStack_1e0._0_4_ = 1.0;
			fStack_1d4 = 0.0;
			fStack_1d0 = 0.0;
			auStack_1e0._4_4_ = 0.0;
			auStack_1e0._8_4_ = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,auStack_1e0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar20 == null) break;
			(pWVar20._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
			(pWVar20._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
			(pWVar20._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
			(pWVar20._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
			*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
			(pWVar20._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
			*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
			(pWVar20._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.25);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar6 = 8;
			goto code_r0x02b052b8;
		case 8:
			this.__1__state = -1;
			__this_00 = this.__4__this;
			pSVar29 = this._onShot_5__14;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Gun.remove_LocalShotFired(pSVar29);
			if (((this.__8__1 == null) || (pWVar18 = this.__8__1.gun, pWVar18 == null)) || (__this_01 = pWVar18.data, __this_01 == null)) break;
			fVar45 = (float)__this_01.pelletsPerShot;
			fVar4 = fVar45;
			if ((int)fVar45 < 2) {
				fVar4 = 1.4013e-45;
			}
			pSVar10 = func_0x02600adc(object___TypeInfo,8);
			if (this.__8__1 == null) break;
			SStack_150._0_4_ = this.__8__1.shots;
			pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_150);
			if (pSVar10 == null) break;
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((int)pSVar10.Length == 0) goto code_r0x02b0534c;
			pSVar10[0] = pIVar11;
			func_0x026009b8(pSVar10.m_Items,pIVar11);
			auStack_214[0] = this._chambered_5__13;
			pIVar11 = func_0x02600b74(bool_TypeInfo,auStack_214);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 2) goto code_r0x02b0534c;
			pSVar10[1] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar11);
			if (this.core == null) break;
			auStack_1e0._0_4_ = this.core._SelfHits_k__BackingField - this._sh_5__8;
			pIVar11 = func_0x02600b74(int_TypeInfo,auStack_1e0);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 3) goto code_r0x02b0534c;
			pSVar10[2] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 2,pIVar11);
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_218 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField - this._resolved_5__9;
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_218);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 4) goto code_r0x02b0534c;
			pSVar10[3] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 3,pIVar11);
			iStack_21c = this._hp_5__7;
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_21c);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 5) goto code_r0x02b0534c;
			pSVar10[4] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 4,pIVar11);
			if (this.core == null) break;
			iStack_220 = this.core._LocalHealth_k__BackingField;
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_220);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 6) goto code_r0x02b0534c;
			pSVar10[5] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 5,pIVar11);
			fStack_224 = this._muzzleToHead_5__11 * 100.0;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_224);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 7) goto code_r0x02b0534c;
			pSVar10[6] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 6,pIVar11);
			fStack_228 = this._aimErr_5__12;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_228);
			if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
			if ((uint)pSVar10.Length < 8) goto code_r0x02b0534c;
			pSVar10[7] = pIVar11;
			func_0x026009b8(pSVar10.m_Items + 7,pIVar11);
			pSVar13 = System_String.Format("shots {0}, chambered {1}, self-hits +{2}, in-body +{3}, HP {4} -> {5}, muzzle->target {6:F1} cm, aim {7:F0} deg",pSVar10);
			if (this.mode < 3) {
				method_00 = 0x0;
				iVar6 = Wardraft_Weapons_GunData.DamageAt(__this_01,true,false,this._muzzleToHead_5__11);
				pWVar19 = this.core;
				if ((pWVar19 == null) || (this.__8__1 == null)) break;
				iVar5 = pWVar19._SelfHits_k__BackingField - this._sh_5__8;
				if ((this.__8__1.shots < 1) || (iVar5 < 1)) {
		code_r0x02b05030:
					bStack_240 = false;
				}
				else if ((int)fVar4 < iVar5) {
					bStack_240 = false;
				}
				else if (pWVar19._LocalDead_k__BackingField == false) {
					bStack_240 = false;
				}
				else if (pWVar19._LocalKilledSelf_k__BackingField == false) {
					bStack_240 = false;
				}
				else {
					if (((pWVar19._LocalLastDeath_k__BackingField).headshot & 1U) == 0) goto code_r0x02b05030;
					pWVar31 = pWVar19.Stats;
					actor = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar19);
					if ((pWVar31 == null) || (pWVar14 = Wardraft_Combat_MatchStats.Of(pWVar31,actor), pWVar14 == null)) break;
					bStack_240 = pWVar14.suicides == this._suicides_5__10 + 1;
				}
				pSVar10 = func_0x02600adc(object___TypeInfo,7);
				if (pSVar10 == null) break;
				pSVar32 = this.key;
				if ((pSVar32 != null) && (lVar12 = func_0x02600b70(pSVar32,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((int)pSVar10.Length == 0) goto code_r0x02b0534c;
				pSVar10[0] = pSVar32;
				func_0x026009b8(pSVar10.m_Items,pSVar32);
				pSVar32 = this.what;
				if ((pSVar32 != null) && (lVar12 = func_0x02600b70(pSVar32,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 2) goto code_r0x02b0534c;
				pSVar10[1] = pSVar32;
				func_0x026009b8(pSVar10.m_Items + 1,pSVar32);
				SStack_150._0_4_ = iVar5;
				pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_150);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 3) goto code_r0x02b0534c;
				pSVar10[2] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar11);
				auStack_1e0._0_4_ = fVar4;
				pIVar11 = func_0x02600b74(int_TypeInfo,auStack_1e0);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 4) goto code_r0x02b0534c;
				pSVar10[3] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 3,pIVar11);
				pSVar32 = "{0} {1}: head kill ({2}/{3} {4} on the head, gun head damage {5} each, own head = lethal) [{6}]";
				ppSVar1 = &"pellets";
				if ((int)fVar45 < 2) {
					ppSVar1 = &"bullet";
				}
				pSVar33 = *ppSVar1;
				if ((pSVar33 != null) && (lVar12 = func_0x02600b70(pSVar33,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 5) goto code_r0x02b0534c;
				pSVar10[4] = pSVar33;
				func_0x026009b8(pSVar10.m_Items + 4,pSVar33);
				SStack_150._0_4_ = iVar6;
				pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_150);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 6) goto code_r0x02b0534c;
				pSVar10[5] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 5,pIVar11);
				if ((pSVar13 != null) && (lVar12 = func_0x02600b70(pSVar13,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 7) goto code_r0x02b0534c;
				pSVar10[6] = pSVar13;
				func_0x026009b8(pSVar10.m_Items + 6,pSVar13);
				pSVar13 = System_String.Format(pSVar32,pSVar10);
			}
			else {
				method_00 = 0x0;
				fVar4 = (float)Wardraft_Combat_WeaponDamage.Compute(__this_01,0,1,this._muzzleToHead_5__11);
				pWVar19 = this.core;
				if ((pWVar19 == null) || (this.__8__1 == null)) break;
				iVar6 = this._hp_5__7 - pWVar19._LocalHealth_k__BackingField;
				if (this.__8__1.shots < 1) {
		code_r0x02b04e9c:
					bStack_240 = false;
				}
				else {
					bStack_240 = false;
					if ((0 < iVar6) && (this._sh_5__8 < pWVar19._SelfHits_k__BackingField)) {
						fVar45 = fVar4;
						if ((int)fVar4 < 2) {
							fVar45 = 1.4013e-45;
						}
						iVar5 = 0;
						if (fVar45 != 0.0) {
							iVar5 = iVar6 / (int)fVar45;
						}
						if ((iVar6 != iVar5 * (int)fVar45) && (pWVar19._LocalDead_k__BackingField == false)) goto code_r0x02b04e9c;
						pWVar31 = pWVar19.Stats;
						iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar19);
						if (((pWVar31 == null) || (pWVar14 = Wardraft_Combat_MatchStats.Of(pWVar31,iVar5), pWVar14 == null)) || (this.core == null)) break;
						bStack_240 = pWVar14.suicides == this._suicides_5__10 + (uint)this.core._LocalDead_k__BackingField;
					}
				}
				pSVar10 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar10 == null) break;
				pSVar32 = this.key;
				if ((pSVar32 != null) && (lVar12 = func_0x02600b70(pSVar32,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x02b05350:
					uVar16 = func_0x02600cac();
					FUN_02600b5c(uVar16,0);
				}
				if ((int)pSVar10.Length == 0) {
		code_r0x02b0534c:
					ThrowIndexOutOfRangeException();
				}
				pSVar10[0] = pSVar32;
				func_0x026009b8(pSVar10.m_Items,pSVar32);
				pSVar32 = this.what;
				if ((pSVar32 != null) && (lVar12 = func_0x02600b70(pSVar32,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 2) goto code_r0x02b0534c;
				pSVar10[1] = pSVar32;
				func_0x026009b8(pSVar10.m_Items + 1,pSVar32);
				SStack_150._0_4_ = iVar6;
				pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_150);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 3) goto code_r0x02b0534c;
				pSVar10[2] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar11);
				auStack_1e0._0_4_ = fVar4;
				pIVar11 = func_0x02600b74(int_TypeInfo,auStack_1e0);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 4) goto code_r0x02b0534c;
				pSVar10[3] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 3,pIVar11);
				if ((pSVar13 != null) && (lVar12 = func_0x02600b70(pSVar13,(((pSVar10.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b05350;
				if ((uint)pSVar10.Length < 5) goto code_r0x02b0534c;
				pSVar10[4] = pSVar13;
				func_0x026009b8(pSVar10.m_Items + 4,pSVar13);
				pSVar13 = System_String.Format("{0} {1}: body damage {2} (per hit {3}) [{4}]",pSVar10);
			}
			if (__this_00 == null) break;
			Wardraft_Dev_SelfHeadshotSelfTest.Check(__this_00,bStack_240,pSVar13,method_00);
			pWVar20 = this.right;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			fStack_1d4 = 0.0;
			fStack_1d0 = 0.0;
			auStack_1e0._0_4_ = 1.0;
			auStack_1e0._4_4_ = 0.0;
			auStack_1e0._8_4_ = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,auStack_1e0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar20 == null) break;
			(pWVar20._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
			(pWVar20._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
			(pWVar20._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
			(pWVar20._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
			*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
			(pWVar20._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
			*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
			(pWVar20._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
			pWVar20 = this.right;
			if (pWVar20 == null) break;
			if (pWVar20._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar20);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 9;
			goto code_r0x02b052b8;
		case 9:
			this.__1__state = -1;
			pWVar24 = this._g_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar24,null);
			if (bVar3) {
				if (this._g_5__3 == null) break;
				x = this._g_5__3._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					if (this.net == null) break;
					Wardraft_Network_Items_ItemNetwork.Despawn(this.net,this._g_5__3);
				}
			}
			pWVar20 = this.right;
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.grip = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			if (pWVar20 != null) {
				(pWVar20._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar20._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar20._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar20._Simulated_k__BackingField).value.primary = false;
				(pWVar20._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar20._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar20._Simulated_k__BackingField).value.grip = 0.0;
				pWVar20 = this.left;
				auStack_1e0._0_4_ = 0.0;
				auStack_1e0._4_4_ = 0.0;
				auStack_1e0._8_4_ = 0.0;
				fStack_1d4 = 0.0;
				fStack_1d0 = 0.0;
				fStack_1cc = 0.0;
				if (pWVar20 != null) {
					(pWVar20._Simulated_k__BackingField).value.stick.x = 0.0;
					(pWVar20._Simulated_k__BackingField).value.stick.y = 0.0;
					(pWVar20._Simulated_k__BackingField).value.trigger = 0.0;
					(pWVar20._Simulated_k__BackingField).value.primary = false;
					(pWVar20._Simulated_k__BackingField).value.secondary = false;
					*(undefined2 *)&(pWVar20._Simulated_k__BackingField).value.field_0xa = 0;
					(pWVar20._Simulated_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar20._Simulated_k__BackingField).field_0x1 = 0;
					(pWVar20._Simulated_k__BackingField).value.grip = 0.0;
					return false;
				}
			}
			break;
		default:
			return false;
		}
		code_r0x02b04d58:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfHeadshotSelfTest_<Case>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class SelfHeadshotSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1448
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SelfHeadshotSelfTest <>4__this; // 0x20
	private CombatNetwork <core>5__2; // 0x28
	private PlayerCombatState <me>5__3; // 0x30
	private HandGrabber <left>5__4; // 0x38
	private HandGrabber <right>5__5; // 0x40
	private ItemNetwork <net>5__6; // 0x48
	private ItemPrefabLibrary.Entry[] <>7__wrap6; // 0x50
	private int <>7__wrap7; // 0x58
	private ItemPrefabLibrary.Entry <e>5__9; // 0x60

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
		bool bVar2;
		int iVar3;
		Wardraft_Dev_SelfKillSelfTest_c *method_00;
		Wardraft_Combat_PlayerCombatState_o *pWVar4;
		UnityEngine_Transform_o *x;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x_00;
		UnityEngine_GameObject_o *__this_00;
		System_String_array *array;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array **ppWVar5;
		Il2CppObject *arg0;
		System_String_o *pSVar6;
		Wardraft_Dev_SelfHeadshotSelfTest_c *pWVar7;
		System_Collections_IEnumerator_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		uint uVar9;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar10;
		System_Text_StringBuilder_o *pSVar11;
		Wardraft_Dev_SelfHeadshotSelfTest_o *__this_01;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o **ppWVar12;
		UnityEngine_Object_o *pUVar13;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar14;
		Wardraft_Interaction_HandGrabber_o *pWVar15;
		Wardraft_Combat_PlayerCombatState_o **ppWVar16;
		MethodInfo *in_stack_ffffffffffffff98;
		int iStack_54;

		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_SelfHeadshotSelfTest._Running_k__BackingField = true;
			if (__this_01 != null) {
				__this_01.failures = 0;
				pSVar11 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar11,"=== Self-headshot self-test (every gun) ===\n");
				__this_01.report = pSVar11;
				func_0x026009b8(&__this_01.report,pSVar11);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar13 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar2) {
					if (pUVar13 == null) break;
					UnityEngine_Behaviour.set_enabled(pUVar13,false);
				}
				method_00 = Wardraft_Dev_SelfKillSelfTest_TypeInfo;
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_Dev_SelfKillSelfTest.StopXR(method_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			this._core_5__2 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar16 = &this._me_5__3;
			*ppWVar16 = pWVar4;
			func_0x026009b8(ppWVar16,pWVar4);
			x = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__4,&this._right_5__5,in_x2);
			ppWVar14 = &this._net_5__6;
			*ppWVar14 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar14);
			x_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if (this._core_5__2 != null) {
				pWVar4 = *ppWVar16;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar4,null);
				if (!bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						pWVar15 = this._left_5__4;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar15,null);
						if (!bVar2) {
							pWVar15 = this._right_5__5;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pWVar15,null);
							if ((!bVar2) && (*ppWVar14 != null)) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Equality(x_00,null);
								if (!bVar2) {
									if (x_00 != null) {
										this.__7__wrap6 = x_00.items;
										func_0x026009b8(&this.__7__wrap6);
										uVar9 = 0;
										this.__7__wrap7 = 0;
										while( true ) {
											ppWVar5 = &this.__7__wrap6;
											pWVar10 = *ppWVar5;
											if (pWVar10 == null) break;
											uVar1 = (uint)pWVar10.Length;
											if ((int)uVar1 <= (int)uVar9) {
												*ppWVar5 = 0x0;
												func_0x026009b8(ppWVar5,0);
												if (__this_01 != null) goto code_r0x02b05a78;
												break;
											}
											ppWVar12 = &this._e_5__9;
											*ppWVar12 = pWVar10[(int)uVar9];
											func_0x026009b8(ppWVar12);
											if (*ppWVar12 != null) {
												pUVar13 = (*ppWVar12).prefab;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
												if (!bVar2) {
													if ((*ppWVar12 == null) || (__this_00 = (*ppWVar12).prefab, __this_00 == null)) break;
													pUVar13 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
													if (!bVar2) {
														if (__this_01 != null) {
															array = __this_01.only;
															if ((array != null) && (array.Length != 0)) {
																if (*ppWVar12 == null) break;
																iVar3 = System_Array.IndexOf<object>(array, (*ppWVar12).key,  Method_System_Array_IndexOf<string>__);
																if (iVar3 < 0) goto code_r0x02b05a44;
															}
															if (*ppWVar12 != null) {
																pSVar8 = Wardraft_Dev_SelfHeadshotSelfTest.Case(__this_01,(*ppWVar12).key,"muzzle touching the head",0,this._core_5__2,this._me_5__3, this._left_5__4,this._right_5__5, this._net_5__6,in_stack_ffffffffffffff98);
																this.__2__current = pSVar8;
																func_0x026009b8(&this.__2__current,pSVar8);
																iVar3 = 2;
																goto code_r0x02b05c8c;
															}
														}
														break;
													}
												}
											}
		code_r0x02b05a44:
											uVar9 = this.__7__wrap7 + 1;
											this.__7__wrap7 = uVar9;
										}
									}
									break;
								}
							}
						}
					}
				}
			}
			if (__this_01 != null) {
				Wardraft_Dev_SelfHeadshotSelfTest.Check(__this_01,false,"needs the spawned local player (+ hands)",in_x3);
		code_r0x02b05a78:
				pSVar11 = __this_01.report;
				pSVar6 = "ALL PASSED";
				if (__this_01.failures != 0) {
					iStack_54 = __this_01.failures;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_54);
					pSVar6 = System_String.Format("{0} FAILED",arg0);
				}
				if (pSVar11 != null) {
					System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
					pSVar11 = __this_01.report;
					if (pSVar11 != null) {
						pSVar6 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_SelfHeadshotSelfTest._LastReport_k__BackingField = pSVar6;
						func_0x026009b8(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo.static_fields,pSVar6);
						iVar3 = __this_01.failures;
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar7 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo;
						Wardraft_Dev_SelfHeadshotSelfTest._Failures_k__BackingField = iVar3;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo;
						}
						pSVar6 = pWVar7.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar6);
						if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_SelfHeadshotSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._e_5__9 != null) && (__this_01 != null)) {
				pSVar8 = Wardraft_Dev_SelfHeadshotSelfTest.Case(__this_01,this._e_5__9.key,"muzzle inside the head",1,this._core_5__2, this._me_5__3,this._left_5__4,this._right_5__5,this._net_5__6, in_stack_ffffffffffffff98);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				this.__1__state = 3;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((this._e_5__9 != null) && (__this_01 != null)) {
				pSVar8 = Wardraft_Dev_SelfHeadshotSelfTest.Case(__this_01,this._e_5__9.key,"30 cm from the head",2,this._core_5__2, this._me_5__3,this._left_5__4,this._right_5__5,this._net_5__6, in_stack_ffffffffffffff98);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar3 = 4;
		code_r0x02b05c8c:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this._e_5__9 != null) && (__this_01 != null)) {
				pSVar8 = Wardraft_Dev_SelfHeadshotSelfTest.Case(__this_01,this._e_5__9.key,"body shot (torso, 30 cm)",3,this._core_5__2, this._me_5__3,this._left_5__4,this._right_5__5,this._net_5__6, in_stack_ffffffffffffff98);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar3 = 5;
				goto code_r0x02b05c8c;
			}
			break;
		case 5:
			this._e_5__9 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._e_5__9,0);
			goto code_r0x02b05a44;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfHeadshotSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SelfHeadshotSelfTest : MonoBehaviour // TypeDefIndex: 1449
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public string[] only; // 0x20
	private StringBuilder report; // 0x28
	private int failures; // 0x30
	[CompilerGenerated]
	private static string <BurstReport>k__BackingField; // 0x10
	[CompilerGenerated]
	private static bool <BurstRunning>k__BackingField; // 0x18
	public static int BurstHeadHits; // 0x1C
	public static int BurstShots; // 0x20
	public static int[] Modes; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	public static string BurstReport { get; set; }
	public static bool BurstRunning { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfHeadshotSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SelfHeadshotSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfHeadshotSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfHeadshotSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfHeadshotSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfHeadshotSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfHeadshotSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SelfHeadshotSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_SelfHeadshotSelfTest.Test(this,method);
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
		Wardraft_Dev_SelfHeadshotSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SelfHeadshotSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(SelfHeadshotSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SelfHeadshotSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[CompilerGenerated]
	public static string get_BurstReport()
	{
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfHeadshotSelfTest._BurstReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BurstReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_SelfHeadshotSelfTest._BurstReport_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static bool get_BurstRunning()
	{
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfHeadshotSelfTest._BurstRunning_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BurstRunning(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SelfHeadshotSelfTest._BurstRunning_k__BackingField = value;
		return;
	}

	public void RunBurst(string key, int shots)
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Dev_SelfHeadshotSelfTest._BurstRunning_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SelfHeadshotSelfTest.Burst( Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo,key,shots,method);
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

	[IteratorStateMachine(typeof(SelfHeadshotSelfTest.<Burst>d__30))]
	private IEnumerator Burst(string key, int shots)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SelfHeadshotSelfTest_<Burst>d__30_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = key;
		func_0x026009b8(&__this_00[1].monitor,key);
		*(int *)&__this_00[1].field_0x10 = shots;
		return __this_00;
	}

	[IteratorStateMachine(typeof(SelfHeadshotSelfTest.<Case>d__31))]
	private IEnumerator Case(string key, string what, int mode, CombatNetwork core, PlayerCombatState me, HandGrabber left, HandGrabber right, ItemNetwork net)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SelfHeadshotSelfTest_<Case>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[4].klass = this;
		func_0x026009b8(__this_00 + 4,this);
		*(System_String_o **)&__this_00[2].field_0x10 = key;
		func_0x026009b8(&__this_00[2].field_0x10,key);
		__this_00[4].monitor = what;
		func_0x026009b8(&__this_00[4].monitor,what);
		*(int *)&__this_00[3].field_0x10 = mode;
		__this_00[1].monitor = core;
		func_0x026009b8(&__this_00[1].monitor,core);
		__this_00[3].monitor = me;
		func_0x026009b8(&__this_00[3].monitor,me);
		*(Wardraft_Interaction_HandGrabber_o **)&__this_00[1].field_0x10 = left;
		func_0x026009b8(&__this_00[1].field_0x10,left);
		__this_00[2].klass = right;
		func_0x026009b8(__this_00 + 2,right);
		__this_00[2].monitor = net;
		func_0x026009b8(&__this_00[2].monitor,net);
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
		Wardraft_Dev_SelfHeadshotSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_SelfHeadshotSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_SelfHeadshotSelfTest_TypeInfo.static_fields;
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

