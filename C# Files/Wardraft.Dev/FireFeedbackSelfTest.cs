// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class FireFeedbackSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 941
{
	// Fields
	public float lastTick; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(LocalDamage d)
	{
		float fVar1;

		if (d.cause == 3) {
			fVar1 = UnityEngine_Time.get_time();
			this.lastTick = fVar1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FireFeedbackSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 942
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FireFeedbackSelfTest <>4__this; // 0x20
	private FireFeedbackSelfTest.<>c__DisplayClass16_0 <>8__1; // 0x28
	private CombatNetwork <core>5__2; // 0x30
	private PlayerCombatState <me>5__3; // 0x38
	private Player <loco>5__4; // 0x40
	private Camera <cam>5__5; // 0x48
	private ExplosiveSettings <s>5__6; // 0x50
	private Texture2D <before>5__7; // 0x58
	private int <ticks0>5__8; // 0x60
	private Action<LocalDamage> <onHurt>5__9; // 0x68
	private BurnFlames <flames>5__10; // 0x70
	private ScreenFx <fx>5__11; // 0x78
	private float <waitTick>5__12; // 0x80
	private int <t1>5__13; // 0x84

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
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		uint uVar6;
		uint uVar7;
		Wardraft_Combat_PlayerCombatState_o *pWVar8;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar9;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Action_LocalDamage__o *__this_02;
		Il2CppObject *pIVar10;
		UnityEngine_Material_o *__this_03;
		UnityEngine_GameObject_o *pUVar11;
		UnityEngine_Texture2D_o *pUVar12;
		Wardraft_Combat_CombatFeedback_c *pWVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		Wardraft_Dev_FireFeedbackSelfTest_c *pWVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x3;
		MethodInfo *pMVar17;
		Wardraft_Effects_BurnFlames_o *pWVar18;
		System_String_o **ppSVar19;
		System_Text_StringBuilder_o *pSVar20;
		Wardraft_Dev_FireFeedbackSelfTest_o *__this_04;
		Wardraft_Dev_FireFeedbackSelfTest___c__DisplayClass16_0_o *pWVar21;
		Wardraft_Combat_CombatNetwork_o **ppWVar22;
		Wardraft_Effects_BurnFlames_o **ppWVar23;
		Wardraft_Combat_ScreenFx_o **ppWVar24;
		UnityEngine_Camera_o *pUVar25;
		Wardraft_Combat_ScreenFx_o *pWVar26;
		UnityEngine_Camera_o **ppUVar27;
		Wardraft_Combat_CombatNetwork_o *pWVar28;
		GorillaLocomotion_Player_o **ppGVar29;
		GorillaLocomotion_Player_o *x;
		Wardraft_Combat_PlayerCombatState_o **ppWVar30;
		UnityEngine_Object_o *pUVar31;
		UnityEngine_Object_o *y;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o UVar34;
		float fStack_c8;
		float fStack_c4;
		UnityEngine_RaycastHit_o UStack_c0;

		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar21 =  func_0x02600c80(Wardraft_Dev_FireFeedbackSelfTest_<>c__DisplayClass16_0_TypeInfo);
			System_Object.ctor(pWVar21);
			this.__8__1 = pWVar21;
			func_0x026009b8(&this.__8__1,pWVar21);
			if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_FireFeedbackSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) goto code_r0x0293fcfc;
			__this_04.failures = 0;
			pSVar20 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar20,"=== Fire feedback self-test (you burning) ===\n");
			__this_04.report = pSVar20;
			func_0x026009b8(&__this_04.report,pSVar20);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar22 = &this._core_5__2;
			*ppWVar22 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar22);
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar30 = &this._me_5__3;
			*ppWVar30 = pWVar8;
			func_0x026009b8(ppWVar30,pWVar8);
			ppGVar29 = &this._loco_5__4;
			*ppGVar29 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar29);
			pUVar25 = UnityEngine_Camera.get_main();
			ppUVar27 = &this._cam_5__5;
			*ppUVar27 = pUVar25;
			func_0x026009b8(ppUVar27,pUVar25);
			pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get();
			this._s_5__6 = pWVar9;
			func_0x026009b8(&this._s_5__6,pWVar9);
			if (this._core_5__2 != null) {
				pWVar8 = *ppWVar30;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar8,null);
				if (!bVar2) {
					x = *ppGVar29;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						pUVar25 = *ppUVar27;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar25,null);
						if (!bVar2) {
							pWVar28 = *ppWVar22;
							if (pWVar28 == null) goto code_r0x0293fcfc;
							if (pWVar28._LocalDead_k__BackingField == false) {
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar28,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_FireSystem.Clear();
								pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
								this.__2__current = pIVar14;
								func_0x026009b8(&this.__2__current,pIVar14);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
			ppSVar19 = &"needs the spawned local player (Play mode)";
			break;
		case 1:
			this.__1__state = -1;
			pUVar25 = this._cam_5__5;
			if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pUVar12 = Wardraft_Dev_FireFeedbackSelfTest.Grab(pUVar25,method);
			this._before_5__7 = pUVar12;
			func_0x026009b8(&this._before_5__7,pUVar12);
			if (((this._loco_5__4 == null) || (__this_00 = this._loco_5__4.headCollider, __this_00 == null)) || (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 == null)) goto code_r0x0293fcfc;
			UVar34 = UnityEngine_Transform.get_position(__this_01);
			UVar1 = UnityEngine_Vector3.downVector;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			in_x3 = 0x0;
			bVar2 = UnityEngine_Physics.Raycast(UVar34,UVar1,&UStack_c0,4.0,iVar4,1);
			if (bVar2) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar21 = this.__8__1;
				this._ticks0_5__8 = Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField;
				if (pWVar21 == null) goto code_r0x0293fcfc;
				pWVar21.lastTick = -1.0;
				__this_02 =  func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
				System_Action<LocalDamage>.ctor(__this_02,pWVar21, (longlong) Method_Wardraft_Dev_FireFeedbackSelfTest_<>c__DisplayClass16_0_<Test>b__0__, 0x0);
				this._onHurt_5__9 = __this_02;
				func_0x026009b8(&this._onHurt_5__9,__this_02);
				if (this._core_5__2 == null) goto code_r0x0293fcfc;
				Wardraft_Combat_CombatNetwork.add_LocalDamaged(this._core_5__2,this._onHurt_5__9);
				pWVar28 = this._core_5__2;
				UVar34 = UnityEngine_RaycastHit.get_point(&UStack_c0);
				UVar1 = UnityEngine_Vector3.upVector;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_FireSystem.Light(pWVar28,UVar34,UVar1,999);
				pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar14,1.2);
				this.__2__current = pIVar14;
				func_0x026009b8(&this.__2__current,pIVar14);
				iVar4 = 2;
				goto code_r0x0293f9e4;
			}
			if (__this_04 == null) goto code_r0x0293fcfc;
			ppSVar19 = &"no ground under the player";
			break;
		case 2:
			this.__1__state = -1;
			if (this._me_5__3 == null) goto code_r0x0293fcfc;
			pWVar18 =  UnityEngine_Component.GetComponent<object>(this._me_5__3,  Method_UnityEngine_Component_GetComponent<BurnFlames>__);
			ppWVar23 = &this._flames_5__10;
			*ppWVar23 = pWVar18;
			func_0x026009b8(ppWVar23,pWVar18);
			pWVar28 = this._core_5__2;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_FireSystem.IsBurning(pWVar28);
			if (bVar2) {
				if (this._me_5__3 == null) goto code_r0x0293fcfc;
				bVar2 = Wardraft_Combat_PlayerCombatState.get_IsBurning(this._me_5__3);
			}
			else {
				bVar2 = false;
			}
			if (__this_04 == null) goto code_r0x0293fcfc;
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,"standing in the fire: you're burning",in_x3);
			pWVar18 = *ppWVar23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar2) {
				pWVar18 = *ppWVar23;
				if (pWVar18 == null) goto code_r0x0293fcfc;
				if (pWVar18.on == false) goto code_r0x0293ef58;
				iVar4 = Wardraft_Effects_BurnFlames.get_ArmFlameParticles(pWVar18);
				bVar2 = 0x13 < iVar4;
			}
			else {
		code_r0x0293ef58:
				bVar2 = false;
			}
			pWVar18 = *ppWVar23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
			pSVar15 = "flames on your own hands + forearms ({0} particles)";
			if (bVar3) {
				if (*ppWVar23 == null) goto code_r0x0293fcfc;
				fStack_c4 = (float)Wardraft_Effects_BurnFlames.get_ArmFlameParticles(*ppWVar23);
			}
			else {
				fStack_c4 = 0.0;
			}
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format(pSVar15,pIVar14);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,in_x3);
			uVar6 = 1;
			bVar2 = true;
			iVar4 = 1;
			do {
				pWVar18 = *ppWVar23;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
				pUVar31 = 0x0;
				if (bVar3) {
					if (*ppWVar23 == null) goto code_r0x0293fcfc;
					pUVar31 =  Wardraft_Effects_BurnFlames.FlameSystem(*ppWVar23,iVar4);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar31,null);
				if (bVar3) {
					uVar6 = 0;
				}
				else {
					if (((this._cam_5__5 == null) || (uVar7 = UnityEngine_Camera.get_cullingMask(this._cam_5__5), pUVar31 == null)) || (pUVar11 = UnityEngine_Component.get_gameObject(pUVar31), pUVar11 == null)) goto code_r0x0293fcfc;
					uVar5 = UnityEngine_GameObject.get_layer(pUVar11);
					pUVar31 =  UnityEngine_Component.GetComponent<object>(pUVar31,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					uVar6 = uVar7 >> (ulong)(uVar5 & 0x1f) & uVar6;
					bVar3 = UnityEngine_Object.op_Equality(pUVar31,null);
					if (!bVar3) {
						if (pUVar31 == null) goto code_r0x0293fcfc;
						pUVar31 =  UnityEngine_Renderer.get_sharedMaterial(pUVar31);
						if (this._s_5__6 == null) goto code_r0x0293fcfc;
						y = this._s_5__6.burnFlameMaterial;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar31,y);
						if (!bVar3) {
							if (this._s_5__6 == null) goto code_r0x0293fcfc;
							pUVar31 = this._s_5__6.burnFlameMaterial;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar31,null);
							if (!bVar3) goto code_r0x0293f250;
						}
					}
					bVar2 = false;
				}
		code_r0x0293f250:
				iVar4 = iVar4 + 1;
			} while (iVar4 != 5);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,SUB41(uVar6,0),"your hand / forearm flames are drawn by your own camera (first person)",in_x3);
			if (bVar2) {
				if (((this._s_5__6 == null) || (__this_03 = this._s_5__6.burnFlameMaterial, __this_03 == null)) || ((pUVar31 =  UnityEngine_Material.get_shader(__this_03), pUVar31 == 0x0 || (pSVar15 = UnityEngine_Object.get_name(pUVar31), pSVar15 == null)))) goto code_r0x0293fcfc;
				bVar2 = System_String.Contains(pSVar15,"Alpha Blended");
			}
			else {
				bVar2 = false;
			}
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,"they use the alpha-blended flame material (shows up against snow / fog)",in_x3);
			pWVar18 = *ppWVar23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			pUVar31 = 0x0;
			if (bVar2) {
				if (*ppWVar23 == null) goto code_r0x0293fcfc;
				pUVar31 =  Wardraft_Effects_BurnFlames.FlameSystem(*ppWVar23,0);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar31,null);
			if (bVar2) {
				if (((this._cam_5__5 == null) || (uVar6 = UnityEngine_Camera.get_cullingMask(this._cam_5__5), pUVar31 == null)) || (pUVar11 = UnityEngine_Component.get_gameObject(pUVar31), pUVar11 == null)) goto code_r0x0293fcfc;
				uVar7 = UnityEngine_GameObject.get_layer(pUVar11);
				bVar2 = (uVar6 >> (ulong)(uVar7 & 0x1f) & 1) == 0;
			}
			else {
				bVar2 = false;
			}
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,"your own body flame is hidden from your camera (it would sit in front of your eyes; others see it)",in_x3);
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Combat_ScreenFx.Get();
			ppWVar24 = &this._fx_5__11;
			*ppWVar24 = pWVar26;
			func_0x026009b8(ppWVar24,pWVar26);
			pWVar26 = *ppWVar24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar26,null);
			if (bVar2) {
				if (*ppWVar24 == null) goto code_r0x0293fcfc;
				bVar2 = Wardraft_Combat_ScreenFx.get_QuadVisible(*ppWVar24);
				if (!bVar2) goto code_r0x0293f424;
				if (*ppWVar24 == null) goto code_r0x0293fcfc;
				bVar2 = 0.1 < (*ppWVar24).burn;
			}
			else {
		code_r0x0293f424:
				bVar2 = false;
			}
			pWVar26 = *ppWVar24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar26,null);
			pSVar15 = "orange glow at the edges of the view ({0:F2})";
			fVar32 = 0.0;
			if (bVar3) {
				if (*ppWVar24 == null) goto code_r0x0293fcfc;
				fVar32 = (*ppWVar24).burn;
			}
			fStack_c4 = fVar32;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format(pSVar15,pIVar14);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,in_x3);
			pUVar25 = this._cam_5__5;
			pMVar17 = extraout_x1_01;
			if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar17 = extraout_x1_02;
			}
			pUVar12 = Wardraft_Dev_FireFeedbackSelfTest.Grab(pUVar25,pMVar17);
			fVar32 = Wardraft_Dev_FireFeedbackSelfTest.Diff(this._before_5__7,pUVar12,true,in_x3);
			fVar33 = Wardraft_Dev_FireFeedbackSelfTest.Diff(this._before_5__7,pUVar12,false,in_x3);
			fStack_c4 = fVar32;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			fStack_c8 = fVar33;
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			in_x3 = 0x0;
			pSVar15 = System_String.Format("rendered: the edges of the picture turn orange-red (change {0:F3}), the centre stays clear (change {1:F3})",pIVar14,pIVar10);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,0.03 < fVar32 && fVar33 < 0.01,pSVar15,in_x3);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._ticks0_5__8 < Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField) {
				if (this.__8__1 == null) goto code_r0x0293fcfc;
				bVar2 = 0.0 < this.__8__1.lastTick;
			}
			else {
				bVar2 = false;
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_c4 = (float)(Wardraft_Combat_CombatFeedback. _BurnTicks_k__BackingField - this._ticks0_5__8);
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format("burn damage ticks felt: {0} (each = short red edge pulse + light buzz + quiet hurt sound)",pIVar14);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,in_x3);
			fVar32 = UnityEngine_Time.get_time();
			this._waitTick_5__12 = fVar32 + 1.0;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Combat_CombatFeedback_TypeInfo;
			this._t1_5__13 = Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField;
			goto code_r0x0293f6c8;
		case 3:
			this.__1__state = -1;
			pWVar13 = Wardraft_Combat_CombatFeedback_TypeInfo;
		code_r0x0293f6c8:
			if ((pWVar13._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField == this._t1_5__13) && (fVar32 = UnityEngine_Time.get_time(), fVar32 < this._waitTick_5__12)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 3;
				goto code_r0x0293f9e4;
			}
			pWVar26 = this._fx_5__11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar26,null);
			if (bVar2) {
				pWVar26 = this._fx_5__11;
				if (pWVar26 == null) goto code_r0x0293fcfc;
				bVar2 = 0.2 < pWVar26.burnTick;
			}
			else {
				pWVar26 = this._fx_5__11;
				bVar2 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar26,null);
			pSVar15 = "red pulse on a tick ({0:F2})";
			fVar32 = 0.0;
			if (bVar3) {
				if (this._fx_5__11 == null) goto code_r0x0293fcfc;
				fVar32 = this._fx_5__11.burnTick;
			}
			fStack_c4 = fVar32;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format(pSVar15,pIVar14);
			if (__this_04 == null) goto code_r0x0293fcfc;
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,in_x3);
			pWVar18 = this._flames_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar2) {
				if (this._flames_5__10 == null) goto code_r0x0293fcfc;
				fVar32 = Wardraft_Effects_BurnFlames.get_LoopVolume(this._flames_5__10);
				if (fVar32 <= 0.3) goto code_r0x0293f8a0;
				if (this._flames_5__10 == null) goto code_r0x0293fcfc;
				fVar32 = Wardraft_Effects_BurnFlames.get_LoopSpatial(this._flames_5__10);
				if (this._s_5__6 == null) goto code_r0x0293fcfc;
				bVar2 = ABS(fVar32 - this._s_5__6.localBurnSpatial) < 0.01;
			}
			else {
		code_r0x0293f8a0:
				bVar2 = false;
			}
			pWVar18 = this._flames_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
			pSVar15 = "burning sound on you (volume {0:F2}, spatial {1:F2})";
			fVar32 = 0.0;
			if (bVar3) {
				if (this._flames_5__10 == null) goto code_r0x0293fcfc;
				fVar32 = Wardraft_Effects_BurnFlames.get_LoopVolume(this._flames_5__10);
			}
			fStack_c4 = fVar32;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pWVar18 = this._flames_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
			fVar32 = 1.0;
			if (bVar3) {
				if (this._flames_5__10 == null) goto code_r0x0293fcfc;
				fVar32 = Wardraft_Effects_BurnFlames.get_LoopSpatial(this._flames_5__10);
			}
			fStack_c4 = fVar32;
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pMVar17 = 0x0;
			pSVar15 = System_String.Format(pSVar15,pIVar14,pIVar10);
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,pMVar17);
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FireSystem.Clear();
			if (this._s_5__6 != null) {
				fVar32 = this._s_5__6.burnFadeOut;
				pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar14,fVar32 + 0.25 + 0.1);
				this.__2__current = pIVar14;
				func_0x026009b8(&this.__2__current,pIVar14);
				iVar4 = 4;
		code_r0x0293f9e4:
				this.__1__state = iVar4;
				return true;
			}
			goto code_r0x0293fcfc;
		case 4:
			this.__1__state = -1;
			if (this._me_5__3 != null) {
				bVar2 = Wardraft_Combat_PlayerCombatState.get_IsBurning(this._me_5__3);
				if (bVar2) {
					bVar2 = false;
				}
				else {
					if (this._fx_5__11 == null) goto code_r0x0293fcfc;
					bVar2 = this._fx_5__11.burn <= 0.001;
				}
				if (this._s_5__6 != null) {
					fStack_c4 = this._s_5__6.burnFadeOut;
					pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
					if (this._fx_5__11 != null) {
						fStack_c8 = this._fx_5__11.burn;
						pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_c8);
						pMVar17 = 0x0;
						pSVar15 = System_String.Format("out of the fire: the glow is gone after the {0:F2} s fade ({1:F3})",pIVar14,pIVar10);
						if (__this_04 != null) {
							Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,pMVar17);
							if (this._flames_5__10 != null) {
								fVar32 = Wardraft_Effects_BurnFlames.get_LoopVolume(this._flames_5__10);
								Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,fVar32 <= 0.001,"...the burning sound has faded out",pMVar17);
								pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar14,0.5);
								this.__2__current = pIVar14;
								func_0x026009b8(&this.__2__current,pIVar14);
								iVar4 = 5;
								goto code_r0x0293f9e4;
							}
						}
					}
				}
			}
			goto code_r0x0293fcfc;
		case 5:
			this.__1__state = -1;
			if (this._flames_5__10 == null) goto code_r0x0293fcfc;
			iVar4 = Wardraft_Effects_BurnFlames.get_ArmFlameParticles(this._flames_5__10);
			pWVar18 = this._flames_5__10;
			if (iVar4 == 0) {
				if (pWVar18 == null) goto code_r0x0293fcfc;
				bVar2 = pWVar18.on == false;
			}
			else {
				if (pWVar18 == null) goto code_r0x0293fcfc;
				bVar2 = false;
			}
			fStack_c4 = (float)Wardraft_Effects_BurnFlames.get_ArmFlameParticles(pWVar18);
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format("...the flames have died out ({0} left)",pIVar14);
			if (__this_04 == null) goto code_r0x0293fcfc;
			Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,bVar2,pSVar15,in_x3);
			if (this._core_5__2 == null) goto code_r0x0293fcfc;
			Wardraft_Combat_CombatNetwork.remove_LocalDamaged(this._core_5__2,this._onHurt_5__9);
			if (this._core_5__2 == null) goto code_r0x0293fcfc;
			Wardraft_Combat_CombatNetwork.LocalRespawn(this._core_5__2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			goto code_r0x0293fa8c;
		}
		Wardraft_Dev_FireFeedbackSelfTest.Check(__this_04,false,*ppSVar19,in_x3);
		code_r0x0293fa8c:
		pSVar20 = __this_04.report;
		pSVar15 = "ALL PASSED";
		if ((float)__this_04.failures != 0.0) {
			fStack_c4 = (float)__this_04.failures;
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			pSVar15 = System_String.Format("{0} FAILED",pIVar14);
		}
		if (pSVar20 != null) {
			System_Text_StringBuilder.AppendLine(pSVar20,pSVar15);
			pSVar20 = __this_04.report;
			if (pSVar20 != null) {
				pSVar15 =  (*(pSVar20.klass.vtable)._3_ToString.methodPtr) (pSVar20,(pSVar20.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_FireFeedbackSelfTest._LastReport_k__BackingField = pSVar15;
				func_0x026009b8(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo.static_fields,pSVar15);
				iVar4 = __this_04.failures;
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Dev_FireFeedbackSelfTest_TypeInfo;
				Wardraft_Dev_FireFeedbackSelfTest._Failures_k__BackingField = iVar4;
				if ((pWVar16._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar16 = Wardraft_Dev_FireFeedbackSelfTest_TypeInfo;
				}
				pSVar15 = pWVar16.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar15);
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo);
				}
				Wardraft_Dev_FireFeedbackSelfTest._Running_k__BackingField = false;
				return false;
			}
		}
		code_r0x0293fcfc:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireFeedbackSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class FireFeedbackSelfTest : MonoBehaviour // TypeDefIndex: 943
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
		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireFeedbackSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FireFeedbackSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireFeedbackSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_FireFeedbackSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireFeedbackSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireFeedbackSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireFeedbackSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireFeedbackSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_FireFeedbackSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_FireFeedbackSelfTest.Test(this,method);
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
		Wardraft_Dev_FireFeedbackSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FireFeedbackSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_FireFeedbackSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_FireFeedbackSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(FireFeedbackSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FireFeedbackSelfTest_<Test>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static Texture2D Grab(Camera cam)
	{
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		System_Object_array *pSVar3;
		UnityEngine_Texture2D_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_04;
		System_Object_array *pSVar6;
		UnityEngine_Renderer_o *__this_00;
		uint uVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		this =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<Renderer>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ParticleSystemRenderer>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			pMVar5 = extraout_x1_00;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					__this_00 = pSVar3[(int)uVar7];
					if (__this_00 == null) goto LAB_0293e290;
					bVar2 = UnityEngine_Renderer.get_enabled(__this_00);
					pMVar5 = extraout_x1_01;
					if (bVar2) {
						UnityEngine_Renderer.set_enabled(__this_00,false);
						pMVar5 = Method_System_Collections_Generic_List<Renderer>_Add__;
						if (this == null) goto LAB_0293e290;
						pSVar6 = this._items;
						this._version = this._version + 1;
						if (pSVar6 == null) goto LAB_0293e290;
						uVar1 = this._size;
						if (uVar1 < (uint)pSVar6.Length) {
							this._size = uVar1 + 1;
							pSVar6[(int)uVar1] = __this_00;
							func_0x026009b8(pSVar6.m_Items + (int)uVar1,__this_00);
							pMVar5 = extraout_x1_02;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(this,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
							pMVar5 = extraout_x1_03;
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			if ((Wardraft_Dev_FireFeedbackSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_04;
			}
			pUVar4 = Wardraft_Dev_FireFeedbackSelfTest.Render(cam,pMVar5);
			if (this != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
				while( true ) {
					do {
						bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__);
						x = SStack_58._current;
						if (!bVar2) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
							return pUVar4;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
					} while (!bVar2);
					if (x == null) break;
					UnityEngine_Renderer.set_enabled(x,true);
				}
				ThrowNullReferenceException();
			}
		}
		LAB_0293e290:
		ThrowNullReferenceException();
	}

	private static Texture2D Render(Camera cam)
	{
		UnityEngine_RenderTexture_o *value;
		UnityEngine_RenderTexture_o *pUVar1;
		UnityEngine_Texture2D_o *this;
		float value_00;

		value = UnityEngine_RenderTexture.GetTemporary(0x80,0x80,0x18);
		if (cam != null) {
			pUVar1 = UnityEngine_Camera.get_targetTexture(cam);
			value_00 = UnityEngine_Camera.get_fieldOfView(cam);
			UnityEngine_Camera.set_targetTexture(cam,value);
			UnityEngine_Camera.set_fieldOfView(cam,96.0);
			UnityEngine_Camera.Render(cam);
			UnityEngine_Camera.set_fieldOfView(cam,value_00);
			UnityEngine_Camera.set_targetTexture(cam,pUVar1);
			pUVar1 = UnityEngine_RenderTexture.get_active();
			UnityEngine_RenderTexture.set_active(value);
			this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(this,0x80,0x80,4,false);
			if (this != null) {
				UnityEngine_Texture2D.ReadPixels(this,(UnityEngine_Rect_o)(ZEXT816(0x4300000043000000) << 0x40),0,0);
				UnityEngine_Texture2D.Apply(this);
				UnityEngine_RenderTexture.set_active(pUVar1);
				UnityEngine_RenderTexture.ReleaseTemporary(value);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private static float Diff(Texture2D a, Texture2D b, bool edge)
	{
		bool bVar1;
		uint y;
		uint x;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Color_o UVar6;
		UnityEngine_Color_o UVar7;

		iVar2 = 0;
		fVar5 = 0.0;
		y = 0;
		do {
			fVar3 = (float)(int)y / 63.5 + -1.0;
			x = 0xfffffffe;
			do {
				x = x + 2;
				fVar4 = (float)(int)x / 63.5 + -1.0;
				fVar4 = SQRT(fVar3 * fVar3 + fVar4 * fVar4);
				bVar1 = fVar4 < 0.95;
				if (!edge) {
					bVar1 = 0.25 < fVar4;
				}
				if (!bVar1) {
					if (a == null) {
		LAB_0293e5d0:
						ThrowNullReferenceException();
					}
					UVar6 = UnityEngine_Texture2D.GetPixel(a,x,y);
					if (b == null) goto LAB_0293e5d0;
					UVar7 = UnityEngine_Texture2D.GetPixel(b,x,y);
					fVar5 = fVar5 + ABS(UVar6.b - UVar7.b) + ABS(UVar6.r - UVar7.r) + ABS(UVar6.g - UVar7.g);
					iVar2 = iVar2 + 1;
				}
			} while (x < 0x7e);
			bVar1 = 0x7d < y;
			y = y + 2;
			if (bVar1) {
				if (iVar2 < 1) {
					fVar5 = 0.0;
				}
				else {
					fVar5 = fVar5 / ((float)iVar2 * 3.0);
				}
				return fVar5;
			}
		} while( true );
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
		Wardraft_Dev_FireFeedbackSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_FireFeedbackSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_FireFeedbackSelfTest_TypeInfo.static_fields;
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

