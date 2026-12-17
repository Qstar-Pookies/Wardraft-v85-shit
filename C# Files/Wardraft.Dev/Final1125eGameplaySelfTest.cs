// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class Final1125eGameplaySelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 931
{
	// Fields
	public bool holdBody; // 0x10
	public Func<bool> prevHold; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Bodies>b__0()
	{
		undefined1 uVar1;
		System_Func_bool__o *pSVar2;

		if (this.holdBody != false) {
			return true;
		}
		pSVar2 = this.prevHold;
		if (pSVar2 != null) {
			uVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return (bool)uVar1;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Final1125eGameplaySelfTest.<Bodies>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 932
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Final1125eGameplaySelfTest <>4__this; // 0x20
	private Final1125eGameplaySelfTest.<>c__DisplayClass21_0 <>8__1; // 0x28
	private PlayerCombatState <me>5__2; // 0x30
	private BurnFlames <bf>5__3; // 0x38
	private CombatNetwork <core>5__4; // 0x40
	private float <wa>5__5; // 0x48
	private float <wp>5__6; // 0x4C
	private int <hpBefore>5__7; // 0x50
	private CorpseView <corpse>5__8; // 0x58
	private float <wc>5__9; // 0x60
	private ExplosiveSettings <s>5__10; // 0x68
	private float <wr>5__11; // 0x70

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
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Combat_PlayerCombatState_o *pWVar6;
		UnityEngine_WaitForEndOfFrame_o *__this_00;
		Wardraft_Combat_PlayerHitboxes_o *__this_01;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar8;
		System_String_o *pSVar9;
		Il2CppObject *pIVar10;
		System_Object_array *args;
		long lVar11;
		UnityEngine_GameObject_o *pUVar12;
		Il2CppObject *arg2;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Dev_Final1125eGameplaySelfTest___c__DisplayClass21_0_o *pWVar14;
		Wardraft_Effects_BurnFlames_o *pWVar15;
		Wardraft_Dev_Final1125eGameplaySelfTest_o *__this_02;
		Wardraft_Weapons_ExplosiveSettings_o **ppWVar16;
		System_Func_bool__o *pSVar17;
		Wardraft_Combat_CombatNetwork_o *pWVar18;
		Wardraft_Combat_PlayerCombatState_o **ppWVar19;
		Wardraft_Effects_BurnFlames_o **ppWVar20;
		System_Func_bool__o **ppSVar21;
		Wardraft_Combat_CorpseView_o *pWVar22;
		Wardraft_Combat_CombatNetwork_o **ppWVar23;
		Wardraft_Combat_CorpseView_o **ppWVar24;
		System_String_o *arg0;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		System_Nullable_int__o SStack_90;
		undefined1 auStack_88 [4];
		undefined1 auStack_84 [4];
		int iStack_48;
		undefined1 auStack_44 [4];

		if (0xb < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar14 =  func_0x02600c80(Wardraft_Dev_Final1125eGameplaySelfTest_<>c__DisplayClass21_0_TypeInfo,method);
			System_Object.ctor(pWVar14);
			this.__8__1 = pWVar14;
			func_0x026009b8(&this.__8__1,pWVar14);
			if ((__this_02 == null) || (__this_02.r == null)) goto code_r0x02939098;
			System_Text_StringBuilder.AppendLine(__this_02.r,"F3 a dead body in fire burns like a living player");
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar19 = &this._me_5__2;
			*ppWVar19 = pWVar6;
			func_0x026009b8(ppWVar19,pWVar6);
			pWVar6 = *ppWVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
			pWVar15 = 0x0;
			if (bVar2) {
				if (*ppWVar19 == null) goto code_r0x02939098;
				pWVar15 =  UnityEngine_Component.GetComponent<object>(*ppWVar19,  Method_UnityEngine_Component_GetComponent<BurnFlames>__);
			}
			ppWVar20 = &this._bf_5__3;
			*ppWVar20 = pWVar15;
			func_0x026009b8(ppWVar20);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar23 = &this._core_5__4;
			*ppWVar23 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar23);
			pWVar6 = this._me_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
			if (!bVar2) {
				pWVar15 = *ppWVar20;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar15,null);
				if ((!bVar2) && (*ppWVar23 != null)) {
					fVar25 = UnityEngine_Time.get_time();
					this._wa_5__5 = fVar25 + 25.0;
					goto code_r0x02938400;
				}
			}
			bVar2 = false;
			pSVar9 = "the local player with BurnFlames";
		code_r0x02938dec:
			Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,bVar2,pSVar9,in_x3);
			return false;
		case 1:
			this.__1__state = -1;
		code_r0x02938400:
			if (this._core_5__4 == null) goto code_r0x02939098;
			if ((this._core_5__4._LocalDead_k__BackingField != false) && (fVar25 = UnityEngine_Time.get_time(), fVar25 < this._wa_5__5)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			fVar25 = UnityEngine_Time.get_time();
			this._wp_5__6 = fVar25 + 12.0;
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__1__state = -1;
			pWVar14 = this.__8__1;
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar14 == null) goto code_r0x02939098;
			ppSVar21 = &pWVar14.prevHold;
			*ppSVar21 = Wardraft_Combat_LocalPlayerLife.RespawnHold;
			func_0x026009b8(ppSVar21);
			pWVar14 = this.__8__1;
			if (pWVar14 == null) goto code_r0x02939098;
			pWVar14.holdBody = true;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<bool>.ctor(pSVar17,pWVar14, (longlong) Method_Wardraft_Dev_Final1125eGameplaySelfTest_<>c__DisplayClass21_0_<Bodies>b__0__, 0x0);
			ppSVar21 = &Wardraft_Combat_LocalPlayerLife.RespawnHold;
			*ppSVar21 = pSVar17;
			func_0x026009b8(ppSVar21,pSVar17);
			pWVar18 = this._core_5__4;
			if (pWVar18 == null) goto code_r0x02939098;
			this._hpBefore_5__7 = pWVar18._LocalHealth_k__BackingField;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar18,500);
			this._corpse_5__8 = 0x0;
			func_0x026009b8(&this._corpse_5__8,0);
			fVar25 = UnityEngine_Time.get_time();
			this._wc_5__9 = fVar25 + 3.0;
			goto code_r0x0293852c;
		case 4:
			this.__1__state = -1;
		code_r0x0293852c:
			fVar25 = UnityEngine_Time.get_time();
			if (this._wc_5__9 <= fVar25) {
				pWVar22 = this._corpse_5__8;
		code_r0x02938a50:
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar22,null);
				if (!bVar2) {
					if (this._corpse_5__8 == null) goto code_r0x02939098;
					if (this._corpse_5__8.active != false) {
						if ((this._bf_5__3 != null) && (__this_02 != null)) {
							Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,this._bf_5__3.on == false,"dead, no fire: the body does not burn",in_x3);
							if (this._corpse_5__8 != null) {
								pWVar18 = this._core_5__4;
								UVar28 = this._corpse_5__8.groundPos;
								UVar29 = UnityEngine_Vector3.upVector;
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_FireSystem.Light(pWVar18,UVar28,UVar29,999);
								pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar10,0.5);
								this.__2__current = pIVar10;
								func_0x026009b8(&this.__2__current,pIVar10);
								iVar4 = 5;
								goto code_r0x02939050;
							}
						}
						goto code_r0x02939098;
					}
				}
				args = func_0x02600adc(object___TypeInfo,5);
				if (this._core_5__4 != null) {
					auStack_44[0] = this._core_5__4._LocalDead_k__BackingField;
					pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_44);
					if (args != null) {
						if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		code_r0x029390a0:
							uVar13 = func_0x02600cac();
							FUN_02600b5c(uVar13,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pIVar10;
							func_0x026009b8(args.m_Items,pIVar10);
							SStack_90._0_4_ = this._hpBefore_5__7;
							pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_90);
							if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x029390a0;
							if (1 < (uint)args.Length) {
								args[1] = pIVar10;
								func_0x026009b8(args.m_Items + 1,pIVar10);
								if (this._core_5__4 == null) goto code_r0x02939098;
								iStack_48 = this._core_5__4._LocalHealth_k__BackingField;
								pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_48);
								if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x029390a0;
								if (2 < (uint)args.Length) {
									args[2] = pIVar10;
									func_0x026009b8(args.m_Items + 2,pIVar10);
									pWVar22 = this._corpse_5__8;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									auStack_84[0] = UnityEngine_Object.op_Inequality(pWVar22,null);
									pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_84);
									if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x029390a0;
									if (3 < (uint)args.Length) {
										args[3] = pIVar10;
										func_0x026009b8(args.m_Items + 3,pIVar10);
										if (this._core_5__4 != null) {
											auStack_88[0] = Wardraft_Combat_CombatNetwork.get_LocalProtected(this._core_5__4);
											pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_88);
											if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x029390a0;
											if ((uint)args.Length < 5) goto code_r0x0293909c;
											args[4] = pIVar10;
											func_0x026009b8(args.m_Items + 4,pIVar10);
											pSVar9 = System_String.Format("the local corpse shows after the death (dead {0}, HP {1} -> {2}, corpse {3}, protected {4})",args);
											if (__this_02 != null) {
												Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,false,pSVar9,in_x3);
												pWVar14 = this.__8__1;
												if (pWVar14 != null) {
													pWVar14.holdBody = false;
													pSVar17 = pWVar14.prevHold;
													if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													ppSVar21 = &Wardraft_Combat_LocalPlayerLife. RespawnHold;
													*ppSVar21 = pSVar17;
													func_0x026009b8(ppSVar21,pSVar17);
													return false;
												}
											}
										}
										goto code_r0x02939098;
									}
								}
							}
						}
		code_r0x0293909c:
						ThrowIndexOutOfRangeException();
					}
				}
				goto code_r0x02939098;
			}
			if (this._me_5__2 == null) goto code_r0x02939098;
			ppWVar24 = &this._corpse_5__8;
			*ppWVar24 = this._me_5__2.corpse;
			func_0x026009b8(ppWVar24);
			pWVar22 = *ppWVar24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (bVar2) {
				pWVar22 = *ppWVar24;
				if (pWVar22 == null) goto code_r0x02939098;
				if (pWVar22.active != false) goto code_r0x02938a50;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 4;
			goto code_r0x02939050;
		case 5:
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo,method);
			UnityEngine_WaitForEndOfFrame.ctor(__this_00);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			this.__1__state = 6;
			return true;
		case 6:
			this.__1__state = -1;
			if ((this._me_5__2 == null) || (__this_01 = this._me_5__2.hitboxes, __this_01 == null)) goto code_r0x02939098;
			pWVar22 = this._corpse_5__8;
			pUVar7 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,1);
			if (pWVar22 == null) goto code_r0x02939098;
			pUVar7 = Wardraft_Combat_CorpseView.MapBone(pWVar22,pUVar7);
			if (this._bf_5__3 == null) goto code_r0x02939098;
			x =  Wardraft_Effects_BurnFlames.FlameSystem(this._bf_5__3,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar2) goto code_r0x02938e88;
				if (pUVar7 == null) goto code_r0x02939098;
				UVar28 = UnityEngine_Transform.get_position(pUVar7);
				if ((x == null) || (pUVar7 = UnityEngine_Component.get_transform(x), pUVar7 == null)) goto code_r0x02939098;
				UVar29 = UnityEngine_Transform.get_position(pUVar7);
				fVar27 = UVar28.x - UVar29.x;
				fVar26 = UVar28.y - UVar29.y;
				fVar25 = UVar28.z - UVar29.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar25 = SQRT(fVar25 * fVar25 + fVar27 * fVar27 + fVar26 * fVar26);
			}
			else {
		code_r0x02938e88:
				fVar25 = 99.0;
			}
			iVar4 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
			pWVar15 = this._bf_5__3;
			if (pWVar15 == null) goto code_r0x02939098;
			if ((pWVar15.on == false) || (bVar2 = Wardraft_Effects_BurnFlames.get_OnCorpse(pWVar15), !bVar2)) {
				bVar2 = false;
			}
			else if (0.02 <= fVar25) {
				bVar2 = false;
			}
			else {
				if ((x == null) || (pUVar12 = UnityEngine_Component.get_gameObject(x), pUVar12 == null)) goto code_r0x02939098;
				bVar2 = UnityEngine_GameObject.get_activeInHierarchy(pUVar12);
				if (bVar2) {
					pUVar12 = UnityEngine_Component.get_gameObject(x);
					if (pUVar12 == null) goto code_r0x02939098;
					iVar5 = UnityEngine_GameObject.get_layer(pUVar12);
					bVar2 = iVar5 != iVar4;
				}
				else {
					bVar2 = false;
				}
			}
			if (this._bf_5__3 == null) goto code_r0x02939098;
			bVar3 = Wardraft_Effects_BurnFlames.get_OnCorpse(this._bf_5__3);
			pSVar9 = "the corpse lies in the fire: it burns (flames on {0}, body flame {1:F1} cm from the corpse torso, visible layer {2})";
			ppSVar1 = &"the corpse";
			if (!bVar3) {
				ppSVar1 = &"?";
			}
			arg0 = *ppSVar1;
			SStack_90._0_4_ = fVar25 * 100.0;
			pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_90);
			if (x == null) {
				SStack_90.hasValue = false;
				SStack_90._1_3_ = 0;
				SStack_90.value = 0;
			}
			else {
				pUVar12 = UnityEngine_Component.get_gameObject(x);
				if (pUVar12 == null) goto code_r0x02939098;
				iVar4 = UnityEngine_GameObject.get_layer(pUVar12);
				SStack_90.hasValue = false;
				SStack_90._1_3_ = 0;
				SStack_90.value = 0;
				System_Nullable<int>.ctor(&SStack_90,iVar4,Method_System_Nullable<int>__ctor__);
			}
			arg2 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_90);
			pSVar9 = System_String.Format(pSVar9,arg0,pIVar10,arg2);
			if (__this_02 == null) goto code_r0x02939098;
			Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,bVar2,pSVar9,arg2);
			pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar10,0.4);
			this.__2__current = pIVar10;
			func_0x026009b8(&this.__2__current,pIVar10);
			iVar4 = 7;
			goto code_r0x02939050;
		case 7:
			this.__1__state = -1;
			if (this._bf_5__3 != null) {
				iVar4 = Wardraft_Effects_BurnFlames.get_ArmFlameParticles(this._bf_5__3);
				if (this._bf_5__3 != null) {
					iVar5 = Wardraft_Effects_BurnFlames.get_ArmFlameParticles(this._bf_5__3);
					SStack_90._0_4_ = iVar5;
					pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_90);
					pSVar9 = System_String.Format("hands / forearms of the corpse burn too ({0} particles)",pIVar10);
					if (__this_02 != null) {
						Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,0 < iVar4,pSVar9,in_x3);
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_FireSystem.Clear();
						pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get();
						ppWVar16 = &this._s_5__10;
						*ppWVar16 = pWVar8;
						func_0x026009b8(ppWVar16,pWVar8);
						if (*ppWVar16 != null) {
							fVar25 = (*ppWVar16).afterburnSeconds;
							pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar10,fVar25 * 0.5);
							this.__2__current = pIVar10;
							func_0x026009b8(&this.__2__current,pIVar10);
							iVar4 = 8;
							goto code_r0x02939050;
						}
					}
				}
			}
			goto code_r0x02939098;
		case 8:
			this.__1__state = -1;
			if ((this._bf_5__3 == null) || (this._s_5__10 == null)) goto code_r0x02939098;
			bVar2 = this._bf_5__3.on;
			SStack_90._0_4_ = this._s_5__10.afterburnSeconds;
			pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_90);
			pSVar9 = System_String.Format("fire out: it keeps burning for the normal afterburn ({0} s) like a living player",pIVar10);
			if (__this_02 == null) goto code_r0x02939098;
			Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,bVar2 != false,pSVar9,in_x3);
			if (this._s_5__10 == null) goto code_r0x02939098;
			fVar25 = this._s_5__10.afterburnSeconds;
			pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar10,fVar25 * 0.5 + 0.8);
			this.__2__current = pIVar10;
			func_0x026009b8(&this.__2__current,pIVar10);
			iVar4 = 9;
			goto code_r0x02939050;
		case 9:
			this.__1__state = -1;
			if ((this._bf_5__3 == null) || (__this_02 == null)) goto code_r0x02939098;
			Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_02,this._bf_5__3.on == false,"after the afterburn the flames stop (the same way as on a living player)",in_x3);
			pWVar14 = this.__8__1;
			if (pWVar14 == null) goto code_r0x02939098;
			pWVar14.holdBody = false;
			pSVar17 = pWVar14.prevHold;
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar21 = &Wardraft_Combat_LocalPlayerLife.RespawnHold;
			*ppSVar21 = pSVar17;
			func_0x026009b8(ppSVar21,pSVar17);
			fVar25 = UnityEngine_Time.get_time();
			this._wr_5__11 = fVar25 + 20.0;
			goto code_r0x0293899c;
		case 10:
			this.__1__state = -1;
		code_r0x0293899c:
			if (this._core_5__4 == null) goto code_r0x02939098;
			if ((this._core_5__4._LocalDead_k__BackingField == false) || (fVar25 = UnityEngine_Time.get_time(), this._wr_5__11 <= fVar25)) {
				pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar10,0.5);
				this.__2__current = pIVar10;
				func_0x026009b8(&this.__2__current,pIVar10);
				iVar4 = 0xb;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 10;
			}
			goto code_r0x02939050;
		case 0xb:
			this.__1__state = -1;
			if ((this._bf_5__3 == null) || (bVar2 = Wardraft_Effects_BurnFlames.get_OnCorpse(this._bf_5__3), __this_02 == null)) goto code_r0x02939098;
			bVar2 = (bool)(~bVar2 & 1);
			pSVar9 = "respawned: the flames are back on the living model's rules";
			goto code_r0x02938dec;
		}
		if (this._core_5__4 == null) {
		code_r0x02939098:
			ThrowNullReferenceException();
		}
		bVar2 = Wardraft_Combat_CombatNetwork.get_LocalProtected(this._core_5__4);
		if ((!bVar2) || (fVar25 = UnityEngine_Time.get_time(), this._wp_5__6 <= fVar25)) {
			pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar10,0.3);
			this.__2__current = pIVar10;
			func_0x026009b8(&this.__2__current,pIVar10);
			iVar4 = 3;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
		}
		code_r0x02939050:
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Final1125eGameplaySelfTest_<Bodies>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class Final1125eGameplaySelfTest.<Grenades>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 933
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Final1125eGameplaySelfTest <>4__this; // 0x20
	private Vector3 <O>5__2; // 0x28
	private float <Y>5__3; // 0x34
	private GameObject <sill>5__4; // 0x38
	private Vector3 <g>5__5; // 0x40
	private Vector3[] <body>5__6; // 0x50
	private GameObject <upper>5__7; // 0x58
	private ExplosiveSettings <s>5__8; // 0x60
	private CombatNetwork <core>5__9; // 0x68
	private bool <fxWas>5__10; // 0x70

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
		bool bVar3;
		int iVar4;
		UnityEngine_WaitForFixedUpdate_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_GameObject_o *pUVar7;
		undefined8 *puVar8;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Collider_o *pUVar11;
		System_String_o *arg0;
		Il2CppObject *pIVar12;
		long *plVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		System_Object_array *args;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar17;
		long lVar18;
		ulong uVar19;
		int *piVar20;
		Wardraft_Dev_Final1125eGameplaySelfTest_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *pWVar21;
		UnityEngine_Vector3_array *pUVar22;
		UnityEngine_Vector3_array **ppUVar23;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar24;
		Wardraft_Weapons_ExplosiveSettings_o **ppWVar25;
		Wardraft_Combat_CombatNetwork_o **ppWVar26;
		UnityEngine_Object_o *y;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		float fVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o centre_00;
		UnityEngine_Vector3_o centre_01;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		UnityEngine_Vector3_o size_04;
		UnityEngine_Vector3_o size_05;
		UnityEngine_Vector3_o size_06;
		UnityEngine_Vector3_o size_07;
		UnityEngine_Vector3_o size_08;
		UnityEngine_Vector3_o size_09;
		undefined1 auStack_104 [4];
		float fStack_100;
		int iStack_fc;
		float fStack_f8;
		bool abStack_f4 [4];
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_RaycastHit_o UStack_c0;
		bool abStack_88 [4];
		bool abStack_84 [4];

		abStack_84[0] = false;
		abStack_88[0] = false;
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
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		abStack_f4[0] = false;
		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.r != null)) {
				pMVar17 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_00.r,"F2 grenades: thin / small things are not cover");
				size.z = 0.3;
				size.x = 1.5;
				size.y = 0.06;
				pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"sill", (UnityEngine_Vector3_o)ZEXT812(0xc461000000000000),size,pMVar17);
				if (pUVar7 != null) {
					pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
					}
					bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
					pSVar15 = "window sill 1.5 x 0.06 x 0.3 = no cover";
					Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,(bool)(~bVar2 & 1),"window sill 1.5 x 0.06 x 0.3 = no cover",in_x3);
					size_00.z = 0.8;
					size_00.x = 1.6;
					size_00.y = 0.05;
					pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"table", (UnityEngine_Vector3_o)ZEXT812(0xc461000040a00000),size_00, pSVar15);
					if (pUVar7 != null) {
						pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
						bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
						pSVar15 = "table top 1.6 x 0.05 x 0.8 = no cover";
						Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,(bool)(~bVar2 & 1),"table top 1.6 x 0.05 x 0.8 = no cover",in_x3);
						size_01.z = 0.4;
						size_01.x = 1.2;
						size_01.y = 0.03;
						pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"shelf", (UnityEngine_Vector3_o)ZEXT812(0xc461000041200000),size_01, pSVar15);
						if (pUVar7 != null) {
							pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
							bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
							pSVar15 = "shelf 1.2 x 0.03 x 0.4 = no cover";
							Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,(bool)(~bVar2 & 1),"shelf 1.2 x 0.03 x 0.4 = no cover",in_x3);
							size_02.z = 0.2;
							size_02.x = 1.2;
							size_02.y = 0.1;
							pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"fixture", (UnityEngine_Vector3_o)ZEXT812(0xc461000041700000),size_02, pSVar15);
							if (pUVar7 != null) {
								pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
								bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
								pSVar15 = "light fixture 1.2 x 0.1 x 0.2 = no cover";
								Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,(bool)(~bVar2 & 1),"light fixture 1.2 x 0.1 x 0.2 = no cover",in_x3);
								size_03.z = 6.0;
								size_03.x = 6.0;
								size_03.y = 0.3;
								pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"floor", (UnityEngine_Vector3_o)ZEXT812(0xc461000041a00000),size_03, pSVar15);
								if (pUVar7 != null) {
									pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
									bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
									pSVar15 = "floor slab 6 x 0.3 x 6 = cover";
									Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,"floor slab 6 x 0.3 x 6 = cover",in_x3);
									size_04.z = 0.25;
									size_04.x = 4.0;
									size_04.y = 3.0;
									pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"wall", (UnityEngine_Vector3_o)ZEXT812(0xc461000041f00000),size_04, pSVar15);
									if (pUVar7 != null) {
										pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
										bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
										pSVar15 = "wall 4 x 3 x 0.25 = cover";
										Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,"wall 4 x 3 x 0.25 = cover",in_x3);
										size_05.z = 1.0;
										size_05.x = 1.0;
										size_05.y = 1.0;
										pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"crate", (UnityEngine_Vector3_o)ZEXT812(0xc461000042200000),size_05, pSVar15);
										if (pUVar7 != null) {
											pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
											bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
											pSVar15 = "crate 1 x 1 x 1 = cover";
											Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,"crate 1 x 1 x 1 = cover",in_x3);
											size_06.z = 4.0;
											size_06.x = 4.0;
											size_06.y = 0.01;
											pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"finish", (UnityEngine_Vector3_o)ZEXT812(0xc461000042480000),size_06, pSVar15);
											if (pUVar7 != null) {
												pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar7, Method_UnityEngine_GameObject_GetComponent<Collider>__);
												bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar11);
												Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,"1 cm floor finish 4 x 4 = cover (floors protect)",in_x3);
												Wardraft_Dev_Final1125eGameplaySelfTest.ClearBoxes(__this_00,method_00);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 1;
												return true;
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
		case 1:
			this.__1__state = -1;
			*(undefined8 *)&(this._O_5__2).z = 0x44160000459c4000;
			(this._O_5__2).x = 5000.0;
			(this._O_5__2).y = 600.0;
			if (__this_00 == null) break;
			centre_00.z = 5000.0;
			centre_00.x = 5000.0;
			centre_00.y = 599.85;
			size_08.z = 8.0;
			size_08.x = 8.0;
			size_08.y = 0.3;
			Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"Floor",centre_00,size_08,in_x2);
			centre_01.y = (this._O_5__2).y + 1.0;
			centre_01.x = (this._O_5__2).x + 0.0;
			centre_01.z = (this._O_5__2).z + 0.0;
			size_09.z = 0.3;
			size_09.x = 1.5;
			size_09.y = 0.06;
			pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"Sill",centre_01,size_09,in_x2);
			this._sill_5__4 = pUVar7;
			func_0x026009b8();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_ExplosionSystem.ClearCoverCache();
			pUVar5 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar5);
			this.__2__current = pUVar5;
			func_0x026009b8(&this.__2__current,pUVar5);
			iVar4 = 2;
			goto code_r0x0293a994;
		case 2:
			uVar27 = (this._O_5__2).x;
			uVar30 = (this._O_5__2).y;
			fVar29 = (this._O_5__2).z;
			this.__1__state = -1;
			(this._g_5__5).z = fVar29 + 0.0;
			(this._g_5__5).x = (float)uVar27 + 0.0;
			(this._g_5__5).y = (float)uVar30 + 1.0699999;
			pUVar22 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
			if (pUVar22 != null) {
				uVar1 = (uint)pUVar22.Length;
				if (uVar1 != 0) {
					uVar31 = (this._O_5__2).x;
					uVar33 = (this._O_5__2).y;
					fVar29 = (this._O_5__2).z;
					pUVar22[0].x = (float)uVar31 + 0.05;
					pUVar22[0].y = (float)uVar33 + 0.8;
					pUVar22[0].z = fVar29 + 0.05;
					if (uVar1 != 1) {
						fVar29 = (this._O_5__2).z;
						uVar42 = (this._O_5__2).x;
						uVar46 = (this._O_5__2).y;
						pUVar22[1].x = (float)uVar42 + 0.05;
						pUVar22[1].y = (float)uVar46 + 0.55;
						pUVar22[1].z = fVar29 + 0.08;
						if (2 < uVar1) {
							uVar43 = (this._O_5__2).x;
							uVar47 = (this._O_5__2).y;
							pUVar22[2].z = (this._O_5__2).z + 0.08;
							pUVar22[2].x = (float)uVar43 + 0.05;
							pUVar22[2].y = (float)uVar47 + 0.35;
							if (uVar1 != 3) {
								uVar36 = (this._O_5__2).x;
								uVar38 = (this._O_5__2).y;
								pUVar22[3].z = (this._O_5__2).z + 0.05;
								pUVar22[3].x = (float)uVar36 + -0.25;
								pUVar22[3].y = (float)uVar38 + 0.45;
								if (4 < uVar1) {
									uVar37 = (this._O_5__2).x;
									uVar39 = (this._O_5__2).y;
									pUVar22[4].z = (this._O_5__2).z + 0.05;
									pUVar22[4].x = (float)uVar37 + 0.3;
									pUVar22[4].y = (float)uVar39 + 0.45;
									ppUVar23 = &this._body_5__6;
									*ppUVar23 = pUVar22;
									func_0x026009b8(ppUVar23);
									UVar50 = this._g_5__5;
									pUVar22 = *ppUVar23;
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar29 = Wardraft_Combat_ExplosionSystem.Exposure(UVar50,pUVar22,true,abStack_84);
									bVar2 = abStack_84[0];
									fStack_f8 = fVar29;
									pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_f8);
									iStack_fc = CONCAT31(iStack_fc._1_3_,abStack_84[0]);
									pIVar12 = func_0x02600b74(bool_TypeInfo,&iStack_fc);
									pMVar17 = 0x0;
									pSVar15 = System_String.Format("grenade on the window sill, player sitting right under it: exposed {0:P0}, covered {1} (= dead like IRL)",pIVar14,pIVar12);
									if (__this_00 != null) {
										Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,1.0 <= fVar29 && bVar2 == false,pSVar15,pMVar17);
										if ((this._sill_5__4 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(this._sill_5__4), pUVar6 != null)) {
											value.z = 3.0;
											value.x = 3.0;
											value.y = 0.06;
											UnityEngine_Transform.set_localScale(pUVar6,value);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Physics.SyncTransforms();
											if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Combat_ExplosionSystem.ClearCoverCache();
											pUVar5 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
											UnityEngine_WaitForFixedUpdate.ctor(pUVar5);
											this.__2__current = pUVar5;
											func_0x026009b8(&this.__2__current,pUVar5);
											iVar4 = 3;
											goto code_r0x0293a994;
										}
									}
									break;
								}
							}
						}
					}
				}
				goto code_r0x0293a9e4;
			}
			break;
		case 3:
			this.__1__state = -1;
			UVar50 = this._g_5__5;
			pUVar22 = this._body_5__6;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
			}
			pMVar17 = 0x0;
			fVar29 = Wardraft_Combat_ExplosionSystem.Exposure(UVar50,pUVar22,true,abStack_84);
			bVar2 = abStack_84[0];
			fStack_f8 = fVar29;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_f8);
			pSVar15 = System_String.Format("control: a 3 x 3 m slab there instead (a real floor / ceiling) = covered ({0:P0})",pIVar14);
			if (__this_00 != null) {
				Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,fVar29 <= 0.0 && bVar2 != false,pSVar15,pMVar17);
				if ((this._sill_5__4 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(this._sill_5__4), pUVar6 != null)) {
					value_00.z = 0.3;
					value_00.x = 1.5;
					value_00.y = 0.06;
					UnityEngine_Transform.set_localScale(pUVar6,value_00);
					centre.z = (this._O_5__2).z + 0.0;
					centre.y = (this._O_5__2).y + 3.0;
					centre.x = (this._O_5__2).x + 0.0;
					size_07.z = 8.0;
					size_07.x = 8.0;
					size_07.y = 0.3;
					pUVar7 = Wardraft_Dev_Final1125eGameplaySelfTest.Box(__this_00,"Upper",centre,size_07,pSVar15);
					this._upper_5__7 = pUVar7;
					func_0x026009b8();
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_ExplosionSystem.ClearCoverCache();
					pUVar5 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
					UnityEngine_WaitForFixedUpdate.ctor(pUVar5);
					this.__2__current = pUVar5;
					func_0x026009b8(&this.__2__current,pUVar5);
					iVar4 = 4;
					goto code_r0x0293a994;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			fVar29 = (this._O_5__2).x;
			fVar28 = (this._O_5__2).y;
			fVar32 = (this._O_5__2).z;
			pUVar22 = this._body_5__6;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
			}
			pMVar17 = 0x0;
			p.y = fVar28 + 3.19;
			p.x = fVar29 + 0.2;
			p.z = fVar32 + 0.2;
			fStack_f8 = Wardraft_Combat_ExplosionSystem.Exposure(p,pUVar22,true,abStack_84);
			bVar2 = abStack_84[0];
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_f8);
			pSVar15 = System_String.Format("grenade on the floor above (2 m over the head): the player below is covered ({0:P0})",pIVar14);
			if (__this_00 != null) {
				Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2 != false,pSVar15,pMVar17);
				pUVar10 = this._upper_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar10);
				if (__this_00.made != null) {
					System_Collections_Generic_List<object>.Remove(__this_00.made, this._upper_5__7, Method_System_Collections_Generic_List<GameObject>_Remove__);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					Wardraft_Combat_ExplosionSystem.ClearCoverCache();
					pUVar5 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
					UnityEngine_WaitForFixedUpdate.ctor(pUVar5);
					this.__2__current = pUVar5;
					func_0x026009b8(&this.__2__current,pUVar5);
					iVar4 = 5;
					goto code_r0x0293a994;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get();
			ppWVar25 = &this._s_5__8;
			*ppWVar25 = pWVar9;
			func_0x026009b8(ppWVar25,pWVar9);
			if (*ppWVar25 == null) break;
			UVar50 = this._g_5__5;
			fVar29 = (*ppWVar25).fireMaxDrop;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar40 = 0;
			uVar34 = 0;
			bVar2 = Wardraft_Combat_ExplosionSystem.FireSpots(UVar50,fVar29,&UStack_c0,abStack_88,&UStack_f0,abStack_f4);
			if ((bVar2 & abStack_88[0] & abStack_f4[0]) == 0) {
		code_r0x0293a070:
				bVar2 = false;
			}
			else {
				UVar50 = UnityEngine_RaycastHit.get_point(&UStack_f0);
				uVar40 = 0;
				if (0.02 <= ABS(UVar50.y - this._Y_5__3)) goto code_r0x0293a070;
				pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar2) {
					pUVar11 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
					if (pUVar11 == null) break;
					pUVar10 =  UnityEngine_Component.get_gameObject(pUVar11);
					y = this._sill_5__4;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar10,y);
				}
				else {
					bVar2 = false;
				}
			}
			pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			pSVar15 = "fire spots: on the sill ({0}, minor {1}) + the real floor below (y {2:F3} from the floor top)";
			arg0 = "-";
			if (bVar3) {
				pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
				if (pUVar10 == null) break;
				arg0 = UnityEngine_Object.get_name(pUVar10);
			}
			iStack_fc = CONCAT31(iStack_fc._1_3_,abStack_88[0]);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&iStack_fc);
			UVar50 = UnityEngine_RaycastHit.get_point(&UStack_f0);
			fStack_f8 = UVar50.y - this._Y_5__3;
			pIVar12 =  func_0x02600b74(fStack_f8,CONCAT44(uVar34,UVar50.y),CONCAT44(uVar40,UVar50.z), float_TypeInfo,&fStack_f8);
			pSVar15 = System_String.Format(pSVar15,arg0,pIVar14,pIVar12);
			if (__this_00 != null) {
				Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,pSVar15,pIVar12);
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppWVar26 = &this._core_5__9;
				*ppWVar26 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				func_0x026009b8(ppWVar26);
				if (*ppWVar26 == null) {
					if (__this_00 != null) {
						Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,false,"the scene's combat network",pIVar12);
						pMVar17 = extraout_x1_04;
		code_r0x0293a6f4:
						Wardraft_Dev_Final1125eGameplaySelfTest.ClearBoxes(__this_00,pMVar17);
						return false;
					}
				}
				else {
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_FireSystem.Clear();
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar21 = this._core_5__9;
					this._fxWas_5__10 = Wardraft_Combat_ExplosionSystem.Effects;
					if (pWVar21 != null) {
						UVar50 = this._g_5__5;
						iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar21);
						Wardraft_Combat_CombatNetwork.Explode(pWVar21,UVar50,iVar4,0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar4 = 6;
		code_r0x0293a994:
						this.__1__state = iVar4;
						return true;
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
			}
			pSVar24 = Wardraft_Combat_FireSystem.patches;
			if (pSVar24 != null) {
				lVar18 = *(long *)pSVar24;
				uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
				if (uVar19 != 0) {
					piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_FireSystem_Patch__c **)(piVar20 + -2) == System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
							goto code_r0x0293a42c;
						}
						uVar19 = uVar19 - 1;
						piVar20 = piVar20 + 4;
					} while (uVar19 != 0);
				}
				puVar8 = (undefined8 *) func_0x025e35b8(pSVar24, System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo,0);
		code_r0x0293a42c:
				plVar13 = (long *)(*(code *)*puVar8)(pSVar24,puVar8[1]);
				iVar4 = 0;
				fVar29 = 0.0;
				fVar28 = 9.0;
				do {
					lVar18 = *plVar13;
					uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
					if (uVar19 != 0) {
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar20 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
								goto code_r0x0293a4c4;
							}
							uVar19 = uVar19 - 1;
							piVar20 = piVar20 + 4;
						} while (uVar19 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar13,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x0293a4c4:
					uVar19 = (*(code *)*puVar8)(plVar13,puVar8[1]);
					if ((uVar19 & 1) == 0) {
						if (plVar13 == (long *)0x0) goto code_r0x0293a71c;
						lVar18 = *plVar13;
						uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
						if (uVar19 == 0) goto code_r0x0293a5f8;
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						goto code_r0x0293a5e0;
					}
					lVar18 = *plVar13;
					uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
					if (uVar19 != 0) {
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_FireSystem_Patch__c **)(piVar20 + -2) == System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo) {
								puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
								goto code_r0x0293a520;
							}
							uVar19 = uVar19 - 1;
							piVar20 = piVar20 + 4;
						} while (uVar19 != 0);
					}
					puVar8 = (undefined8 *) func_0x025e35b8(plVar13, System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo,0);
		code_r0x0293a520:
					lVar18 = (*(code *)*puVar8)(plVar13,puVar8[1]);
					uVar45 = (this._O_5__2).y;
					uVar49 = (this._O_5__2).z;
					fVar35 = *(float *)(lVar18 + 0x18) - (this._O_5__2).x;
					fVar32 = (float)*(undefined8 *)(lVar18 + 0x1c);
					fVar41 = (float)((ulong)*(undefined8 *)(lVar18 + 0x1c) >> 0x20) - (float)uVar49;
					if (fVar35 * fVar35 + (fVar32 - (float)uVar45) * (fVar32 - (float)uVar45) + fVar41 * fVar41 <= 25.0) {
						if ((ABS(fVar32 - this._Y_5__3) < 0.05) && (0.99 <= *(float *)(lVar18 + 0x40))) {
							fVar29 = (float)((int)fVar29 + 1);
						}
						if (ABS(fVar32 - (this._Y_5__3 + 1.03)) < 0.05) {
							iVar4 = iVar4 + 1;
							fVar28 = *(float *)(lVar18 + 0x40) * this._s_5__8.fireRadius;
						}
					}
				} while( true );
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
			}
			pSVar24 = Wardraft_Combat_FireSystem.patches;
			if (pSVar24 != null) {
				lVar18 = *(long *)pSVar24;
				uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
				if (uVar19 != 0) {
					piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_FireSystem_Patch__c **)(piVar20 + -2) == System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
							goto code_r0x0293a294;
						}
						uVar19 = uVar19 - 1;
						piVar20 = piVar20 + 4;
					} while (uVar19 != 0);
				}
				puVar8 = (undefined8 *) func_0x025e35b8(pSVar24, System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo,0);
		code_r0x0293a294:
				plVar13 = (long *)(*(code *)*puVar8)(pSVar24,puVar8[1]);
				fVar29 = 0.0;
				do {
					lVar18 = *plVar13;
					uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
					if (uVar19 != 0) {
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar20 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
								goto code_r0x0293a314;
							}
							uVar19 = uVar19 - 1;
							piVar20 = piVar20 + 4;
						} while (uVar19 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar13,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x0293a314:
					uVar19 = (*(code *)*puVar8)(plVar13,puVar8[1]);
					if ((uVar19 & 1) == 0) {
						if (plVar13 == (long *)0x0) goto code_r0x0293a620;
						lVar18 = *plVar13;
						uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
						if (uVar19 == 0) goto code_r0x0293a410;
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						goto code_r0x0293a3f8;
					}
					lVar18 = *plVar13;
					uVar19 = (ulong)*(ushort *)(lVar18 + 0x12e);
					if (uVar19 != 0) {
						piVar20 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_FireSystem_Patch__c **)(piVar20 + -2) == System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo) {
								puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
								goto code_r0x0293a370;
							}
							uVar19 = uVar19 - 1;
							piVar20 = piVar20 + 4;
						} while (uVar19 != 0);
					}
					puVar8 = (undefined8 *) func_0x025e35b8(plVar13, System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo,0);
		code_r0x0293a370:
					lVar18 = (*(code *)*puVar8)(plVar13,puVar8[1]);
					uVar44 = (this._O_5__2).y;
					uVar48 = (this._O_5__2).z;
					fVar28 = *(float *)(lVar18 + 0x18) - (this._O_5__2).x;
					fVar32 = (float)*(undefined8 *)(lVar18 + 0x1c) - (float)uVar44;
					fVar35 = (float)((ulong)*(undefined8 *)(lVar18 + 0x1c) >> 0x20) - (float)uVar48;
					if ((fVar28 * fVar28 + fVar32 * fVar32 + fVar35 * fVar35 < 25.0) && (0.99 <= *(float *)(lVar18 + 0x40))) {
						fVar29 = (float)((int)fVar29 + 1);
					}
				} while( true );
			}
		}
		code_r0x0293a9e0:
		ThrowNullReferenceException();
		while( true ) {
			uVar19 = uVar19 - 1;
			piVar20 = piVar20 + 4;
			if (uVar19 == 0) break;
		code_r0x0293a3f8:
			if (*(System_IDisposable_c **)(piVar20 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
				goto code_r0x0293a614;
			}
		}
		code_r0x0293a410:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar13,System_IDisposable_TypeInfo,0);
		code_r0x0293a614:
		(*(code *)*puVar8)(plVar13,puVar8[1]);
		code_r0x0293a620:
		if (fVar29 == 1.4013e-45) {
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_ExplosionSystem.LastFireSpilled == false;
		}
		else {
			bVar2 = false;
		}
		fStack_f8 = fVar29;
		pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_f8);
		pSVar15 = System_String.Format("grenade on the floor: one normal fire patch ({0}), nothing spilled",pIVar14);
		if (__this_00 == null) goto code_r0x0293a9e0;
		Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,pSVar15,in_x3);
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_FireSystem.Clear();
		bVar2 = this._fxWas_5__10;
		pMVar17 = extraout_x1_05;
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar17 = extraout_x1_06;
		}
		Wardraft_Combat_ExplosionSystem.Effects = bVar2;
		goto code_r0x0293a6f4;
		while( true ) {
			uVar19 = uVar19 - 1;
			piVar20 = piVar20 + 4;
			if (uVar19 == 0) break;
		code_r0x0293a5e0:
			if (*(System_IDisposable_c **)(piVar20 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar18 + (long)*piVar20 * 0x10 + 0x138);
				goto code_r0x0293a710;
			}
		}
		code_r0x0293a5f8:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar13,System_IDisposable_TypeInfo,0);
		code_r0x0293a710:
		(*(code *)*puVar8)(plVar13,puVar8[1]);
		code_r0x0293a71c:
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = false;
		if ((Wardraft_Combat_ExplosionSystem.LastFireSpilled != false) && (fVar29 == 1.4013e-45)) {
			bVar2 = fVar28 <= 0.3 && iVar4 == 1;
		}
		args = func_0x02600adc(object___TypeInfo,4);
		fStack_f8 = fVar29;
		pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_f8);
		if (args != null) {
			if ((pIVar14 != null) && (lVar18 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar18 == 0)) {
		code_r0x0293a9f0:
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			if ((int)args.Length != 0) {
				args[0] = pIVar14;
				func_0x026009b8(args.m_Items,pIVar14);
				iStack_fc = iVar4;
				pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_fc);
				if ((pIVar14 != null) && (lVar18 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x0293a9f0;
				if (1 < (uint)args.Length) {
					args[1] = pIVar14;
					func_0x026009b8(args.m_Items + 1,pIVar14);
					fStack_100 = fVar28;
					pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_100);
					if ((pIVar14 != null) && (lVar18 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x0293a9f0;
					if (2 < (uint)args.Length) {
						args[2] = pIVar14;
						func_0x026009b8(args.m_Items + 2,pIVar14);
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						auStack_104[0] = Wardraft_Combat_ExplosionSystem.LastFireSpilled;
						pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_104);
						if ((pIVar14 != null) && (lVar18 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x0293a9f0;
						if (3 < (uint)args.Length) {
							args[3] = pIVar14;
							func_0x026009b8(args.m_Items + 3,pIVar14);
							pSVar15 = System_String.Format("real blast on the sill: the main fire formed on the floor below ({0}), a small flame stays on the sill ({1}, radius {2:F2} m), spilled {3}",args);
							if (__this_00 != null) {
								Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_00,bVar2,pSVar15,in_x3);
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_FireSystem.Clear();
								pWVar21 = this._core_5__9;
								if (pWVar21 != null) {
									fVar28 = (this._O_5__2).y;
									fVar29 = (this._O_5__2).z;
									fVar32 = (this._O_5__2).x;
									iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar21);
									UVar50.y = fVar28 + 0.04;
									UVar50.x = fVar32 + 2.0;
									UVar50.z = fVar29 + 2.0;
									Wardraft_Combat_CombatNetwork.Explode(pWVar21,UVar50,iVar4,0);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar4 = 7;
									goto code_r0x0293a994;
								}
							}
							goto code_r0x0293a9e0;
						}
					}
				}
			}
		code_r0x0293a9e4:
			ThrowIndexOutOfRangeException();
		}
		goto code_r0x0293a9e0;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Final1125eGameplaySelfTest_<Grenades>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class Final1125eGameplaySelfTest.<MetaMenu>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 934
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Final1125eGameplaySelfTest <>4__this; // 0x20
	private Player <loco>5__2; // 0x28
	private Rigidbody <rb>5__3; // 0x30
	private CombatNetwork <core4>5__4; // 0x38
	private float <wa>5__5; // 0x40
	private float <y0>5__6; // 0x44
	private bool <handsStopped>5__7; // 0x48
	private bool <notHeld>5__8; // 0x49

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
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_WaitForFixedUpdate_o *__this_02;
		System_Object_array *args;
		long lVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Rigidbody_o *pUVar6;
		MethodInfo *in_x3;
		int iVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Dev_Final1125eGameplaySelfTest_o *__this_03;
		GorillaLocomotion_Player_o *pGVar9;
		GorillaLocomotion_Player_o **ppGVar10;
		UnityEngine_Rigidbody_o **ppUVar11;
		UnityEngine_Object_o *x;
		float fVar12;
		undefined8 in_d1;
		undefined4 uVar13;
		float fVar14;
		undefined8 in_d2;
		undefined4 uVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o UVar18;
		undefined1 auStack_74 [4];
		undefined1 auStack_70 [4];
		float fStack_6c;
		byte abStack_68 [4];
		undefined1 auStack_64 [4];

		uVar15 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar13 = (undefined4)((ulong)in_d1 >> 0x20);
		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_03 == null) || (__this_03.r == null)) break;
			System_Text_StringBuilder.AppendLine(__this_03.r,"F4 Meta menu: hands frozen, body keeps gravity");
			ppGVar10 = &this._loco_5__2;
			*ppGVar10 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar10);
			pGVar9 = *ppGVar10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pGVar9,null);
			pUVar6 = 0x0;
			if (bVar1) {
				if (*ppGVar10 == null) break;
				pUVar6 =  UnityEngine_Component.GetComponent<object>(*ppGVar10,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			}
			ppUVar11 = &this._rb_5__3;
			*ppUVar11 = pUVar6;
			func_0x026009b8(ppUVar11);
			pGVar9 = this._loco_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pGVar9,null);
			if (!bVar1) {
				x = *ppUVar11;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._core4_5__4 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					func_0x026009b8(&this._core4_5__4);
					fVar12 = UnityEngine_Time.get_time();
					this._wa_5__5 = fVar12 + 25.0;
					goto code_r0x0293ae24;
				}
			}
			bVar1 = false;
			pSVar4 = "the local locomotion";
			goto code_r0x0293b578;
		case 1:
			this.__1__state = -1;
		code_r0x0293ae24:
			if (((this._core4_5__4 != null) && (this._core4_5__4._LocalDead_k__BackingField != false)) && (fVar12 = UnityEngine_Time.get_time(), fVar12 < this._wa_5__5)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar3,0.5);
			this.__2__current = pIVar3;
			func_0x026009b8(&this.__2__current,pIVar3);
			iVar7 = 2;
			goto code_r0x0293b38c;
		case 2:
			this.__1__state = -1;
			if (this._loco_5__2 == null) break;
			bVar1 = UnityEngine_Behaviour.get_enabled(this._loco_5__2);
			if (!bVar1) {
				pGVar9 = this._loco_5__2;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar9,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 3;
				goto code_r0x0293b38c;
			}
			goto code_r0x0293af04;
		case 3:
			this.__1__state = -1;
		code_r0x0293af04:
			if (((this._loco_5__2 != null) && (__this_00 = this._loco_5__2.headCollider, __this_00 != null)) && (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 != null)) {
				pGVar9 = this._loco_5__2;
				UVar18 = UnityEngine_Transform.get_position(__this_01);
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar8.upVector).x;
				fVar16 = (pUVar8.upVector).y;
				fVar14 = (pUVar8.upVector).z;
				uVar13 = 0;
				uVar15 = 0;
				UVar17 = UnityEngine_Transform.get_eulerAngles(__this_01);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar17.x,CONCAT44(uVar13,UVar17.y),CONCAT44(uVar15,UVar17.z));
				}
				headPosition.y = UVar18.y + fVar16 * 2.5;
				headPosition.x = UVar18.x + fVar12 * 2.5;
				headPosition.z = UVar18.z + fVar14 * 2.5;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar9,headPosition,UVar17.y);
				__this_02 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(__this_02);
				this.__2__current = __this_02;
				func_0x026009b8(&this.__2__current,__this_02);
				iVar7 = 4;
		code_r0x0293b38c:
				this.__1__state = iVar7;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._rb_5__3 == null) break;
			UVar18 = UnityEngine_Rigidbody.get_position(this._rb_5__3);
			this._y0_5__6 = UVar18.y;
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar18.x,CONCAT44(uVar13,UVar18.y),CONCAT44(uVar15,UVar18.z));
			}
			Wardraft_Player_FocusGuard.TestSetFocus(false,false);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 5;
			goto code_r0x0293b38c;
		case 5:
			this.__1__state = -1;
			if (this._loco_5__2 != null) {
				bVar1 = UnityEngine_Behaviour.get_enabled(this._loco_5__2);
				this._handsStopped_5__7 = (bool)(~bVar1 & 1);
				if (this._rb_5__3 != null) {
					bVar1 = UnityEngine_Rigidbody.get_isKinematic(this._rb_5__3);
					this._notHeld_5__8 = (bool)(~bVar1 & 1);
					pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar3,0.4);
					this.__2__current = pIVar3;
					func_0x026009b8(&this.__2__current,pIVar3);
					iVar7 = 6;
					goto code_r0x0293b38c;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (this._rb_5__3 != null) {
				fVar16 = this._y0_5__6;
				UVar18 = UnityEngine_Rigidbody.get_position(this._rb_5__3);
				fVar12 = UVar18.x;
				bVar1 = false;
				fVar16 = fVar16 - UVar18.y;
				if (((this._notHeld_5__8 & this._handsStopped_5__7) != 0) && (fVar12 = 0.4, 0.4 < fVar16)) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						fVar12 = (float)func_0x02600b6c(0x3ecccccd,CONCAT44(uVar13,UVar18.y), CONCAT44(uVar15,UVar18.z));
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						fVar12 = (float)func_0x02600b6c();
					}
					bVar1 = Wardraft_Interaction_HandGrabber.focusFrozen != false;
				}
				args = func_0x02600adc(fVar12,object___TypeInfo,4);
				auStack_64[0] = this._handsStopped_5__7;
				pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_64);
				if (args != null) {
					if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		code_r0x0293b5ac:
						uVar5 = func_0x02600cac();
						FUN_02600b5c(uVar5,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pIVar3;
						func_0x026009b8(args.m_Items,pIVar3);
						abStack_68[0] = this._notHeld_5__8 ^ 1;
						pIVar3 = func_0x02600b74(bool_TypeInfo,abStack_68);
						if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x0293b5ac;
						if (1 < (uint)args.Length) {
							args[1] = pIVar3;
							func_0x026009b8(args.m_Items + 1,pIVar3);
							fStack_6c = fVar16;
							pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_6c);
							if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x0293b5ac;
							if (2 < (uint)args.Length) {
								args[2] = pIVar3;
								func_0x026009b8(args.m_Items + 2,pIVar3);
								if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								auStack_70[0] = Wardraft_Interaction_HandGrabber.focusFrozen;
								pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_70);
								if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x0293b5ac;
								if (3 < (uint)args.Length) {
									args[3] = pIVar3;
									func_0x026009b8(args.m_Items + 3,pIVar3);
									pSVar4 = System_String.Format("menu open in the air: hands stopped (locomotion off {0}), body not held (kinematic {1}), it FELL {2:F2} m in 0.4 s, input frozen {3}",args);
									if (__this_03 != null) {
										Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_03,bVar1,pSVar4,in_x3);
										pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar3,1.5);
										this.__2__current = pIVar3;
										func_0x026009b8(&this.__2__current,pIVar3);
										iVar7 = 7;
										goto code_r0x0293b38c;
									}
									break;
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
			}
			Wardraft_Player_FocusGuard.TestSetFocus(true,false);
			pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar3,0.35000002);
			this.__2__current = pIVar3;
			func_0x026009b8(&this.__2__current,pIVar3);
			this.__1__state = 8;
			return true;
		case 8:
			this.__1__state = -1;
			if (this._loco_5__2 == null) break;
			bVar1 = UnityEngine_Behaviour.get_enabled(this._loco_5__2);
			if (bVar1) {
				if (this._rb_5__3 == null) break;
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this._rb_5__3);
				if (bVar1) goto code_r0x0293b43c;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Interaction_HandGrabber.focusFrozen == false;
			}
			else {
		code_r0x0293b43c:
				bVar1 = false;
			}
			if (this._loco_5__2 != null) {
				auStack_74[0] = UnityEngine_Behaviour.get_enabled(this._loco_5__2);
				pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_74);
				pSVar4 = System_String.Format("menu closed: locomotion runs again ({0}), input back",pIVar3);
				if (__this_03 != null) {
		code_r0x0293b578:
					Wardraft_Dev_Final1125eGameplaySelfTest.Check(__this_03,bVar1,pSVar4,in_x3);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Final1125eGameplaySelfTest_<MetaMenu>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class Final1125eGameplaySelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 935
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Final1125eGameplaySelfTest <>4__this; // 0x20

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
		System_Collections_IEnumerator_o *pSVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		Wardraft_Dev_Final1125eGameplaySelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		int iVar5;
		Wardraft_Dev_Final1125eGameplaySelfTest_o *__this_00;
		System_Text_StringBuilder_o *pSVar6;
		int iStack_24;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_Final1125eGameplaySelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.failures = 0;
				pSVar6 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar6,"=== final_1125e gameplay self-test (F2 grenades / F3 burning bodies / F4 Meta menu gravity) ===\n");
				__this_00.r = pSVar6;
				func_0x026009b8(&__this_00.r,pSVar6);
				pIVar2 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar2,1.0);
				this.__2__current = pIVar2;
				func_0x026009b8(&this.__2__current,pIVar2);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar1 = Wardraft_Dev_Final1125eGameplaySelfTest.Grenades(__this_00,method);
				this.__2__current = pSVar1;
				func_0x026009b8(&this.__2__current,pSVar1);
				iVar5 = 2;
		code_r0x0293b810:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar1 = Wardraft_Dev_Final1125eGameplaySelfTest.Bodies(__this_00,method);
				this.__2__current = pSVar1;
				func_0x026009b8(&this.__2__current,pSVar1);
				iVar5 = 3;
				goto code_r0x0293b810;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar1 = Wardraft_Dev_Final1125eGameplaySelfTest.MetaMenu(__this_00,method);
				this.__2__current = pSVar1;
				func_0x026009b8(&this.__2__current,pSVar1);
				iVar5 = 4;
				goto code_r0x0293b810;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar6 = __this_00.r;
				pSVar3 = "ALL PASSED";
				if (__this_00.failures != 0) {
					iStack_24 = __this_00.failures;
					pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_24);
					pSVar3 = System_String.Format("{0} FAILED",pIVar2);
				}
				if (pSVar6 != null) {
					System_Text_StringBuilder.AppendLine(pSVar6,pSVar3);
					pSVar6 = __this_00.r;
					if (pSVar6 != null) {
						pSVar3 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_Final1125eGameplaySelfTest. _LastReport_k__BackingField = pSVar3;
						func_0x026009b8(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo.static_fields,pSVar3);
						iVar5 = __this_00.failures;
						if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo;
						Wardraft_Dev_Final1125eGameplaySelfTest._Failures_k__BackingField = iVar5;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo;
						}
						pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_Final1125eGameplaySelfTest._Running_k__BackingField = false;
						return false;
					}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Final1125eGameplaySelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class Final1125eGameplaySelfTest : MonoBehaviour // TypeDefIndex: 936
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int failures; // 0x28
	private readonly List<GameObject> made; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Final1125eGameplaySelfTest. _LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_Final1125eGameplaySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Final1125eGameplaySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo.static_fields;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Final1125eGameplaySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Final1125eGameplaySelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Final1125eGameplaySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Final1125eGameplaySelfTest._Running_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_Final1125eGameplaySelfTest_StaticFields *pWVar6;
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
				this.failures = this.failures + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_Final1125eGameplaySelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_Final1125eGameplaySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_Final1125eGameplaySelfTest.Test(this,method);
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

	private GameObject Box(string n, Vector3 centre, Vector3 size)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Object_o *__this_00;
		System_String_o *value;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_Generic_List_GameObject__o *__this_01;
		UnityEngine_GameObject_array *pUVar4;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		value = System_String.Concat("F1125e_",n);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,value);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar3 != null) {
				UnityEngine_Transform.set_position(pUVar3,centre);
				pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar3 != null) {
					UnityEngine_Transform.set_localScale(pUVar3,size);
					pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
					__this_01 = this.made;
					if (__this_01 != null) {
						pUVar4 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pUVar4 != null) {
							uVar1 = __this_01._size;
							if (uVar1 < (uint)pUVar4.Length) {
								__this_01._size = uVar1 + 1;
								pUVar4[(int)uVar1] = __this_00;
								func_0x026009b8(pUVar4.m_Items + (int)uVar1,__this_00);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							return __this_00;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ClearBoxes()
	{
		int length;
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_GameObject__o *pSVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if (this.made != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.made,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), x = SStack_60._current, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(x);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
			pSVar2 = this.made;
			if (pSVar2 != null) {
				length = pSVar2._size;
				pSVar2._size = 0;
				pSVar2._version = pSVar2._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar2._items,0,length);
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_ExplosionSystem.ClearCoverCache();
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(Final1125eGameplaySelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Final1125eGameplaySelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(Final1125eGameplaySelfTest.<Grenades>d__20))]
	private IEnumerator Grenades()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Final1125eGameplaySelfTest_<Grenades>d__20_TypeInfo, method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(Final1125eGameplaySelfTest.<Bodies>d__21))]
	private IEnumerator Bodies()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Final1125eGameplaySelfTest_<Bodies>d__21_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(Final1125eGameplaySelfTest.<MetaMenu>d__22))]
	private IEnumerator MetaMenu()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Final1125eGameplaySelfTest_<MetaMenu>d__22_TypeInfo, method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GameObject__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.made = __this_00;
		func_0x026009b8(&this.made,__this_00);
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
		Wardraft_Dev_Final1125eGameplaySelfTest_StaticFields *pWVar4;

		Wardraft_Dev_Final1125eGameplaySelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_Final1125eGameplaySelfTest_TypeInfo.static_fields;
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

