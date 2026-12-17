// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class Round5QuickSelfTest.<Recoil>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1409
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Round5QuickSelfTest <>4__this; // 0x20
	private GameObject <go>5__2; // 0x28
	private Grabbable <g>5__3; // 0x30
	private Gun <gun>5__4; // 0x38
	private GunRecoil <rc>5__5; // 0x40
	private GunForegrip <fg>5__6; // 0x48
	private HandGrabber <right>5__7; // 0x50
	private HandGrabber <left>5__8; // 0x58
	private Transform <eye>5__9; // 0x60
	private bool[] <>7__wrap9; // 0x68
	private int <>7__wrap10; // 0x70
	private bool <twoHanded>5__12; // 0x74
	private float[] <>7__wrap12; // 0x78
	private int <>7__wrap13; // 0x80
	private float <relief>5__15; // 0x84
	private float <minAlong>5__16; // 0x88
	private float <maxPitch>5__17; // 0x8C
	private Quaternion <rest>5__18; // 0x90
	private int <shot>5__19; // 0xA0
	private float <t>5__20; // 0xA4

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
		uint uVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Weapons_GunRecoil_o *pWVar8;
		System_Object_array *pSVar9;
		long lVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		undefined8 uVar13;
		UnityEngine_Transform_o *pUVar14;
		System_String_o *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		int iVar15;
		uint uVar16;
		Wardraft_Weapons_GunData_o *pWVar17;
		System_Single_array *pSVar18;
		System_Boolean_array *pSVar19;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_00;
		Wardraft_Weapons_GunForegrip_o *pWVar20;
		Wardraft_Interaction_Grabbable_o *pWVar21;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o **ppUVar22;
		Wardraft_Interaction_Grabbable_o **ppWVar23;
		UnityEngine_Transform_o **ppUVar24;
		Wardraft_Interaction_HandGrabber_o *pWVar25;
		Wardraft_Weapons_Gun_o **ppWVar26;
		Wardraft_Interaction_HandGrabber_o **ppWVar27;
		System_String_o *pSVar28;
		Wardraft_Weapons_GunRecoil_o **ppWVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Quaternion_o UVar38;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02aeb6a0;
			pUVar6 = Wardraft_Dev_Round5QuickSelfTest.Spawn(__this_00,method,in_x2);
			ppUVar22 = &this._go_5__2;
			*ppUVar22 = pUVar6;
			func_0x026009b8(ppUVar22,pUVar6);
			if (*ppUVar22 == null) goto code_r0x02aeb6a0;
			pWVar21 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar22,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			ppWVar23 = &this._g_5__3;
			*ppWVar23 = pWVar21;
			func_0x026009b8(ppWVar23,pWVar21);
			if (this._go_5__2 == null) goto code_r0x02aeb6a0;
			pWVar5 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__2, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			ppWVar26 = &this._gun_5__4;
			*ppWVar26 = pWVar5;
			func_0x026009b8(ppWVar26,pWVar5);
			if (this._go_5__2 == null) goto code_r0x02aeb6a0;
			pWVar8 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__2,  Method_UnityEngine_GameObject_GetComponent<GunRecoil>__);
			ppWVar29 = &this._rc_5__5;
			*ppWVar29 = pWVar8;
			func_0x026009b8(ppWVar29,pWVar8);
			if (this._go_5__2 == null) goto code_r0x02aeb6a0;
			pWVar20 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__2,  Method_UnityEngine_GameObject_GetComponentInChildren<GunForegrip>__);
			this._fg_5__6 = pWVar20;
			func_0x026009b8(&this._fg_5__6,pWVar20);
			if (this._rc_5__5 == null) goto code_r0x02aeb6a0;
			pUVar7 = this._rc_5__5.eyepiece;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			if (*ppWVar29 == null) goto code_r0x02aeb6a0;
			bVar3 = UnityEngine_Object.op_Inequality((*ppWVar29).eyepiece,null);
			pSVar12 = "Osprey GunRecoil eyepiece set ({0}), clearance {1:F1} cm, kick {2:F0} cm / {3:F0} deg";
			pSVar28 = "none";
			if (bVar3) {
				if ((*ppWVar29 == null) || (pUVar7 = (*ppWVar29).eyepiece, pUVar7 == null)) goto code_r0x02aeb6a0;
				pSVar28 = UnityEngine_Object.get_name(pUVar7);
			}
			if (pSVar9 == null) goto code_r0x02aeb6a0;
			if ((pSVar28 != null) && (lVar10 = func_0x02600b70(pSVar28,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
			if ((int)pSVar9.Length != 0) {
				pSVar9[0] = pSVar28;
				func_0x026009b8(pSVar9.m_Items,pSVar28);
				if (*ppWVar29 != null) {
					fStack_94 = (*ppWVar29).eyeClearance * 100.0;
					pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_94);
					if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
					if ((uint)pSVar9.Length < 2) goto code_r0x02aeb6a4;
					pSVar9[1] = pIVar11;
					func_0x026009b8(pSVar9.m_Items + 1,pIVar11);
					if ((*ppWVar26 != null) && (pWVar17 = (*ppWVar26).data, pWVar17 != null)) {
						fStack_98 = pWVar17.recoilKickBack * 100.0;
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_98);
						if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
						if ((uint)pSVar9.Length < 3) goto code_r0x02aeb6a4;
						pSVar9[2] = pIVar11;
						func_0x026009b8(pSVar9.m_Items + 2,pIVar11);
						if ((*ppWVar26 != null) && (pWVar17 = (*ppWVar26).data, pWVar17 != null)) {
							fStack_9c = pWVar17.recoilPitch;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_9c);
							if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
							if ((uint)pSVar9.Length < 4) goto code_r0x02aeb6a4;
							pSVar9[3] = pIVar11;
							func_0x026009b8(pSVar9.m_Items + 3,pIVar11);
							pSVar12 = System_String.Format(pSVar12,pSVar9);
							Wardraft_Dev_Round5QuickSelfTest.Check(__this_00,bVar4,pSVar12,in_x3);
							pWVar25 = Wardraft_Dev_Round5QuickSelfTest.Hand(__this_00,"R",5,in_x3);
							ppWVar27 = &this._right_5__7;
							*ppWVar27 = pWVar25;
							func_0x026009b8(ppWVar27);
							pWVar25 = Wardraft_Dev_Round5QuickSelfTest.Hand(__this_00,"L",4,in_x3);
							this._left_5__8 = pWVar25;
							func_0x026009b8();
							if (*ppWVar27 != null) {
								pUVar7 = UnityEngine_Component.get_transform(*ppWVar27);
								if ((*ppWVar23 != null) && (pUVar14 = (*ppWVar23).snapPoint, pUVar14 != null)) {
									UVar36 = UnityEngine_Transform.get_position(pUVar14);
									if ((*ppWVar23 != null) && ((pUVar14 = (*ppWVar23).snapPoint, pUVar14 != 0x0 && (UVar38 = UnityEngine_Transform.get_rotation(pUVar14), pUVar7 != null)))) {
										UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar36,UVar38);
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
				goto code_r0x02aeb6a0;
			}
			goto code_r0x02aeb6a4;
		case 1:
			this.__1__state = -1;
			if (this._g_5__3 != null) {
				Wardraft_Interaction_Grabbable.BeginInteract(this._g_5__3,this._right_5__7);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.1);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar15 = 2;
				goto code_r0x02aeb5d8;
			}
			goto code_r0x02aeb6a0;
		case 2:
			this.__1__state = -1;
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"__eye");
			if (pUVar6 != null) {
				pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
				ppUVar24 = &this._eye_5__9;
				*ppUVar24 = pUVar7;
				func_0x026009b8(ppUVar24,pUVar7);
				if ((__this_00 != null) && (*ppUVar24 != null)) {
					UnityEngine_Transform.SetParent(*ppUVar24,__this_00.root,true);
					Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar24;
					func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
					pSVar19 = func_0x02600adc(bool___TypeInfo,2);
					if (pSVar19 != null) {
						if ((uint)pSVar19.Length < 2) goto code_r0x02aeb6a4;
						pSVar19[1] = true;
						this.__7__wrap9 = pSVar19;
						func_0x026009b8(&this.__7__wrap9);
						uVar16 = 0;
						this.__7__wrap10 = 0;
						while( true ) {
							pSVar19 = this.__7__wrap9;
							if (pSVar19 == null) break;
							uVar2 = (uint)pSVar19.Length;
							if ((int)uVar2 <= (int)uVar16) {
								this.__7__wrap9 = 0x0;
								func_0x026009b8(&this.__7__wrap9,0);
								Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
								func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
								pWVar20 = this._fg_5__6;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pWVar20,null);
								if (bVar4) {
									if (this._fg_5__6 == null) break;
									bVar4 = Wardraft_Weapons_GunForegrip.get_IsHeld(this._fg_5__6);
									if (bVar4) {
										pWVar20 = this._fg_5__6;
										pWVar25 = this._left_5__8;
										if (pWVar20 == null) break;
										Wardraft_Weapons_GunForegrip.EndInteract(pWVar20,pWVar25,UnityEngine_Vector3.zeroVector,UnityEngine_Vector3.zeroVector);
									}
								}
								if (this._g_5__3 == null) break;
								bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(this._g_5__3);
								if (bVar4) {
									pWVar21 = this._g_5__3;
									pWVar25 = this._right_5__7;
									if (pWVar21 == null) break;
									Wardraft_Interaction_Grabbable.EndInteract(pWVar21,pWVar25,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
								}
								obj = this._go_5__2;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(obj);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar15 = 6;
								goto code_r0x02aeb5d8;
							}
							if (uVar2 <= uVar16) goto code_r0x02aeb6a4;
							this._twoHanded_5__12 = pSVar19[(int)uVar16];
							pSVar18 = func_0x02600adc(float___TypeInfo,2);
							if (pSVar18 == null) break;
							iVar15 = (int)pSVar18.Length;
							if ((iVar15 == 0) || (pSVar18[0] = 0.07, iVar15 == 1)) goto code_r0x02aeb6a4;
							pSVar18[1] = 0.04;
							this.__7__wrap12 = pSVar18;
							func_0x026009b8(&this.__7__wrap12);
							uVar16 = 0;
							this.__7__wrap13 = 0;
		code_r0x02aeb37c:
							pSVar18 = this.__7__wrap12;
							if (pSVar18 == null) break;
							uVar2 = (uint)pSVar18.Length;
							if ((int)uVar16 < (int)uVar2) {
								if (uVar2 <= uVar16) goto code_r0x02aeb6a4;
								this._relief_5__15 = pSVar18[(int)uVar16];
								if (this._twoHanded_5__12 == false) goto code_r0x02aeb5a0;
								pWVar20 = this._fg_5__6;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pWVar20,null);
								if (!bVar4) goto code_r0x02aeb5a0;
								if (this._fg_5__6 != null) {
									bVar4 = Wardraft_Weapons_GunForegrip.get_IsHeld(this._fg_5__6);
									if (bVar4) goto code_r0x02aeb5a0;
									if (this._left_5__8 != null) {
										pUVar7 = UnityEngine_Component.get_transform(this._left_5__8);
										if (((this._fg_5__6 != null) && (pUVar14 = UnityEngine_Component.get_transform(this._fg_5__6), pUVar14 != null)) && (UVar36 = UnityEngine_Transform.get_position(pUVar14), pUVar7 != null)) {
											UnityEngine_Transform.set_position(pUVar7,UVar36);
											if (this._fg_5__6 != null) {
												Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__6,this._left_5__8);
												pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar11,0.2);
												this.__2__current = pIVar11;
												func_0x026009b8(&this.__2__current,pIVar11);
												iVar15 = 3;
												goto code_r0x02aeb5d8;
											}
										}
									}
								}
								break;
							}
							this.__7__wrap12 = 0x0;
							func_0x026009b8(&this.__7__wrap12,0);
							uVar16 = this.__7__wrap10 + 1;
							this.__7__wrap10 = uVar16;
						}
					}
				}
			}
		code_r0x02aeb6a0:
			ThrowNullReferenceException();
		case 3:
			this.__1__state = -1;
		code_r0x02aeb5a0:
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.6);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar15 = 4;
			goto code_r0x02aeb5d8;
		case 4:
			this.__1__state = -1;
			if ((this._rc_5__5 == null) || (pUVar7 = this._rc_5__5.eyepiece, pUVar7 == null)) goto code_r0x02aeb6a0;
			pUVar14 = this._eye_5__9;
			UVar36 = UnityEngine_Transform.get_position(pUVar7);
			if ((this._go_5__2 == null) || (pUVar7 = UnityEngine_GameObject.get_transform(this._go_5__2), pUVar7 == null)) goto code_r0x02aeb6a0;
			UVar37 = UnityEngine_Transform.get_forward(pUVar7);
			if (this._go_5__2 == null) goto code_r0x02aeb6a0;
			fVar33 = this._relief_5__15;
			pUVar7 = UnityEngine_GameObject.get_transform(this._go_5__2);
			if ((pUVar7 == null) || (UVar38 = UnityEngine_Transform.get_rotation(pUVar7), pUVar14 == null)) goto code_r0x02aeb6a0;
			position.x = UVar36.x - UVar37.x * fVar33;
			position.y = UVar36.y - UVar37.y * fVar33;
			position.z = UVar36.z - UVar37.z * fVar33;
			UnityEngine_Transform.SetPositionAndRotation(pUVar14,position,UVar38);
			this._minAlong_5__16 = 9.0;
			this._maxPitch_5__17 = 0.0;
			if ((this._go_5__2 == null) || (pUVar7 = UnityEngine_GameObject.get_transform(this._go_5__2), pUVar7 == null)) goto code_r0x02aeb6a0;
			UVar38 = UnityEngine_Transform.get_rotation(pUVar7);
			iVar15 = 0;
			(this._rest_5__18).x = UVar38.x;
			(this._rest_5__18).y = UVar38.y;
			(this._rest_5__18).z = UVar38.z;
			(this._rest_5__18).w = UVar38.w;
			this._shot_5__19 = 0;
		code_r0x02aeadec:
			pWVar8 = this._rc_5__5;
			if (5 < iVar15) {
				if (pWVar8 != null) {
					fVar30 = this._minAlong_5__16;
					fVar33 = pWVar8.eyeClearance;
					if (this._relief_5__15 <= pWVar8.eyeClearance) {
						fVar33 = this._relief_5__15;
					}
					pSVar9 = func_0x02600adc(object___TypeInfo,5);
					pSVar12 = "{0}-handed, eye {1:F0} cm behind the eyepiece: scope tube nearest the eye {2:F1} cm over 6 shots (>= {3:F1} cm, near clip 1 cm); the gun still turns up to {4:F0} deg";
					ppSVar1 = &"one";
					if (this._twoHanded_5__12 != false) {
						ppSVar1 = &"two";
					}
					if (pSVar9 != null) {
						pSVar28 = *ppSVar1;
						if ((pSVar28 != null) && (lVar10 = func_0x02600b70(pSVar28,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) {
		code_r0x02aeb304:
							uVar13 = func_0x02600cac();
							FUN_02600b5c(uVar13,0);
						}
						if ((int)pSVar9.Length != 0) {
							pSVar9[0] = pSVar28;
							func_0x026009b8(pSVar9.m_Items,pSVar28);
							fStack_94 = this._relief_5__15 * 100.0;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_94);
							if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
							if (1 < (uint)pSVar9.Length) {
								pSVar9[1] = pIVar11;
								func_0x026009b8(pSVar9.m_Items + 1,pIVar11);
								fStack_98 = this._minAlong_5__16 * 100.0;
								pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_98);
								if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
								if (2 < (uint)pSVar9.Length) {
									pSVar9[2] = pIVar11;
									func_0x026009b8(pSVar9.m_Items + 2,pIVar11);
									fStack_9c = (fVar33 + -0.002) * 100.0;
									pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_9c);
									if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
									if (3 < (uint)pSVar9.Length) {
										pSVar9[3] = pIVar11;
										func_0x026009b8(pSVar9.m_Items + 3,pIVar11);
										fStack_a0 = this._maxPitch_5__17;
										pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a0);
										if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02aeb304;
										if (4 < (uint)pSVar9.Length) {
											pSVar9[4] = pIVar11;
											func_0x026009b8(pSVar9.m_Items + 4,pIVar11);
											pSVar12 = System_String.Format(pSVar12,pSVar9);
											if (__this_00 != null) {
												Wardraft_Dev_Round5QuickSelfTest.Check(__this_00,0.01 < fVar30 && fVar33 + -0.002 <= fVar30,pSVar12,in_x3);
												iVar15 = this.__7__wrap13;
												(this._rest_5__18).x = 0.0;
												(this._rest_5__18).y = 0.0;
												(this._rest_5__18).z = 0.0;
												(this._rest_5__18).w = 0.0;
												uVar16 = iVar15 + 1;
												this.__7__wrap13 = uVar16;
												goto code_r0x02aeb37c;
											}
											goto code_r0x02aeb6a0;
										}
									}
								}
							}
						}
		code_r0x02aeb6a4:
						ThrowIndexOutOfRangeException();
					}
				}
				goto code_r0x02aeb6a0;
			}
			if ((this._gun_5__4 == null) || (pWVar8 == null)) goto code_r0x02aeb6a0;
			Wardraft_Weapons_GunRecoil.Kick(pWVar8,this._gun_5__4.data);
			this._t_5__20 = 0.0;
			break;
		case 5:
			this.__1__state = -1;
			if ((this._go_5__2 == null) || (pUVar7 = UnityEngine_GameObject.get_transform(this._go_5__2), pUVar7 == null)) goto code_r0x02aeb6a0;
			UVar36 = UnityEngine_Transform.get_forward(pUVar7);
			if ((this._rc_5__5 == null) || (pUVar7 = this._rc_5__5.eyepiece, pUVar7 == null)) goto code_r0x02aeb6a0;
			UVar37 = UnityEngine_Transform.get_position(pUVar7);
			if ((this._rc_5__5 == null) || (this._eye_5__9 == null)) goto code_r0x02aeb6a0;
			fVar30 = this._rc_5__5.scopeLength;
			fVar32 = UVar36.x * fVar30;
			fVar34 = UVar36.y * fVar30;
			fVar30 = UVar36.z * fVar30;
			UVar36 = UnityEngine_Transform.get_position(this._eye_5__9);
			fVar31 = (fVar30 * (UVar36.z - UVar37.z) + fVar32 * (UVar36.x - UVar37.x) + fVar34 * (UVar36.y - UVar37.y)) / (fVar30 * fVar30 + fVar32 * fVar32 + fVar34 * fVar34);
			fVar33 = fVar31;
			if (1.0 < fVar31) {
				fVar33 = 1.0;
			}
			if (fVar31 < 0.0) {
				fVar33 = 0.0;
			}
			if (this._eye_5__9 == null) goto code_r0x02aeb6a0;
			fVar31 = this._minAlong_5__16;
			UVar36 = UnityEngine_Transform.get_position(this._eye_5__9);
			fVar35 = UVar36.x - (UVar37.x + fVar32 * fVar33);
			fVar32 = UVar36.y - (UVar37.y + fVar34 * fVar33);
			fVar33 = UVar36.z - (UVar37.z + fVar30 * fVar33);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar33 = SQRT(fVar33 * fVar33 + fVar35 * fVar35 + fVar32 * fVar32);
			if (fVar33 <= fVar31) {
				fVar31 = fVar33;
			}
			this._minAlong_5__16 = fVar31;
			if (this._go_5__2 == null) goto code_r0x02aeb6a0;
			fVar33 = this._maxPitch_5__17;
			fVar32 = (this._rest_5__18).x;
			fVar34 = (this._rest_5__18).y;
			fVar31 = (this._rest_5__18).z;
			fVar30 = (this._rest_5__18).w;
			pUVar7 = UnityEngine_GameObject.get_transform(this._go_5__2);
			if (pUVar7 == null) goto code_r0x02aeb6a0;
			UVar38 = UnityEngine_Transform.get_rotation(pUVar7);
			fVar30 = (float)NEON_fminnm(ABS(fVar30 * UVar38.w + fVar31 * UVar38.z + fVar32 * UVar38.x + fVar34 * UVar38.y), 0x3f800000);
			fVar31 = 0.0;
			if (fVar30 <= 0.999999) {
				fVar30 = (float)func_0x05699b20();
				fVar31 = (fVar30 + fVar30) * 57.29578;
			}
			fVar30 = this._t_5__20;
			if (fVar33 <= fVar31) {
				fVar33 = fVar31;
			}
			this._maxPitch_5__17 = fVar33;
			fVar33 = UnityEngine_Time.get_deltaTime();
			fVar30 = fVar30 + fVar33;
			this._t_5__20 = fVar30;
			if (0.25 <= fVar30) {
				iVar15 = this._shot_5__19 + 1;
				this._shot_5__19 = iVar15;
				goto code_r0x02aeadec;
			}
			break;
		case 6:
			this.__1__state = -1;
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar15 = 5;
		code_r0x02aeb5d8:
		this.__1__state = iVar15;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Round5QuickSelfTest_<Recoil>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class Round5QuickSelfTest.<Support>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1410
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Round5QuickSelfTest <>4__this; // 0x20
	public string path; // 0x28
	private GameObject <go>5__2; // 0x30
	private Grabbable <g>5__3; // 0x38
	private GunForegrip <fg>5__4; // 0x40
	private GunSlide <slide>5__5; // 0x48
	private HandGrabber <right>5__6; // 0x50
	private HandGrabber <left>5__7; // 0x58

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
		undefined8 uVar1;
		UnityEngine_Quaternion_o value;
		UnityEngine_Quaternion_o rotation;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		long lVar6;
		long lVar7;
		long lVar8;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_00;
		Wardraft_Weapons_GunForegrip_o *pWVar9;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_01;
		long lVar10;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_02;
		System_String_o *pSVar11;
		Il2CppObject *pIVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		UnityEngine_Transform_o *__this_03;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_04;
		System_Type_o *pSVar15;
		System_String_o *str2;
		System_String_o *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_String_o *method_01;
		uint uVar16;
		int iVar17;
		ulong uVar18;
		ulong uVar19;
		ulong uVar20;
		ulong uVar21;
		ulong uVar22;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_05;
		Wardraft_Interaction_Grabbable_o *pWVar23;
		UnityEngine_Object_o *pUVar24;
		Wardraft_Interaction_Grabbable_o **ppWVar25;
		Wardraft_Interaction_HandGrabber_o *pWVar26;
		int iVar27;
		UnityEngine_GameObject_o **ppUVar28;
		Wardraft_Interaction_HandGrabber_o **ppWVar29;
		Wardraft_Weapons_GunSlide_o *pWVar30;
		Wardraft_Weapons_GunSlide_o *pWVar31;
		int iVar32;
		undefined4 *puVar33;
		int iVar34;
		int iVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o UVar58;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar59;
		UnityEngine_Quaternion_o rotation_00;
		int iStack_f0;
		int iStack_ec;
		int iStack_b8;
		int iStack_b4;
		int iStack_b0;
		int iStack_ac;
		int iStack_a8;
		int iStack_a4;

		bVar2 = false;
		if ((uint)this.__1__state < 4) {
			__this_05 = this.__4__this;
			iVar27 = -1;
			bVar2 = false;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if (__this_05 == null) {
		code_r0x02aec488:
					ThrowNullReferenceException();
				}
				pUVar3 = Wardraft_Dev_Round5QuickSelfTest.Spawn(__this_05,method,in_x2);
				ppUVar28 = &this._go_5__2;
				*ppUVar28 = pUVar3;
				func_0x026009b8(ppUVar28,pUVar3);
				if (*ppUVar28 == null) goto code_r0x02aec488;
				pWVar23 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar28,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
				ppWVar25 = &this._g_5__3;
				*ppWVar25 = pWVar23;
				func_0x026009b8(ppWVar25,pWVar23);
				if (this._go_5__2 == null) goto code_r0x02aec488;
				pIVar12 = UnityEngine_GameObject.GetComponent<object>(this._go_5__2, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				if (*ppUVar28 == null) goto code_r0x02aec488;
				pWVar9 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar28,  Method_UnityEngine_GameObject_GetComponentInChildren<GunForegrip>__);
				this._fg_5__4 = pWVar9;
				func_0x026009b8();
				if (pIVar12 == null) goto code_r0x02aec488;
				this._slide_5__5 = pIVar12[3].monitor;
				func_0x026009b8();
				pWVar26 = Wardraft_Dev_Round5QuickSelfTest.Hand(__this_05,"R",5,in_x3);
				ppWVar29 = &this._right_5__6;
				*ppWVar29 = pWVar26;
				func_0x026009b8(ppWVar29,pWVar26);
				pWVar26 = Wardraft_Dev_Round5QuickSelfTest.Hand(__this_05,"L",4,in_x3);
				this._left_5__7 = pWVar26;
				func_0x026009b8();
				if (*ppWVar29 == null) goto code_r0x02aec488;
				pUVar4 = UnityEngine_Component.get_transform(*ppWVar29);
				if ((*ppWVar25 == null) || (pUVar5 = (*ppWVar25).snapPoint, pUVar5 == null)) goto code_r0x02aec488;
				UVar57 = UnityEngine_Transform.get_position(pUVar5);
				if ((*ppWVar25 == null) || ((pUVar5 = (*ppWVar25).snapPoint, pUVar5 == 0x0 || (UVar59 = UnityEngine_Transform.get_rotation(pUVar5), pUVar4 == null)))) goto code_r0x02aec488;
				UnityEngine_Transform.SetPositionAndRotation(pUVar4,UVar57,UVar59);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar27 = 1;
				bVar2 = true;
				break;
			case 1:
				this.__1__state = -1;
				if (this._g_5__3 == null) goto code_r0x02aec488;
				Wardraft_Interaction_Grabbable.BeginInteract(this._g_5__3,this._right_5__6);
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.05);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				bVar2 = true;
				iVar27 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (this._go_5__2 == null) goto code_r0x02aec488;
				pUVar4 = UnityEngine_GameObject.get_transform(this._go_5__2);
				if (((this._fg_5__4 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._fg_5__4), pUVar5 == null)) || (UVar57 = UnityEngine_Transform.get_position(pUVar5), pUVar4 == null)) goto code_r0x02aec488;
				UVar57 = UnityEngine_Transform.InverseTransformPoint(pUVar4,UVar57);
				UVar59 = UnityEngine_Transform.get_rotation(pUVar4);
				fVar45 = UVar59.w;
				fVar41 = UVar59.z;
				fVar53 = UVar59.y;
				fVar51 = UVar59.x;
				UVar59 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
				fVar46 = UVar59.w;
				fVar42 = UVar59.z;
				fVar54 = UVar59.y;
				fVar52 = UVar59.x;
				UVar59 = UnityEngine_Transform.get_rotation(pUVar4);
				fVar47 = UVar59.w;
				fVar43 = UVar59.z;
				fVar39 = UVar59.y;
				fVar37 = UVar59.x;
				UVar59 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbfc90fdb) << 0x40));
				fVar48 = UVar59.w;
				fVar44 = UVar59.z;
				fVar50 = UVar59.y;
				fVar38 = UVar59.x;
				lVar6 = func_0x02600adc(float___TypeInfo,3);
				if (lVar6 == 0) goto code_r0x02aec488;
				uVar16 = (uint)*(ulong *)(lVar6 + 0x18);
				if ((uVar16 == 0) || (*(undefined4 *)(lVar6 + 0x20) = 0xbd23d70a, uVar16 < 3)) {
		code_r0x02aec48c:
					ThrowIndexOutOfRangeException();
				}
				fVar49 = (fVar39 * fVar44 + fVar47 * fVar38 + fVar37 * fVar48) - fVar43 * fVar50;
				fVar36 = (fVar43 * fVar38 + fVar47 * fVar50 + fVar39 * fVar48) - fVar37 * fVar44;
				fVar40 = (fVar37 * fVar50 + fVar47 * fVar44 + fVar43 * fVar48) - fVar39 * fVar38;
				fVar37 = ((fVar47 * fVar48 - fVar37 * fVar38) - fVar39 * fVar50) - fVar43 * fVar44;
				*(undefined4 *)(lVar6 + 0x28) = 0x3d23d70a;
				if ((int)uVar16 < 1) {
					iVar32 = 0;
					iStack_f0 = 0;
					iVar35 = 0;
					iVar27 = 0;
					iVar34 = 0;
					iStack_ec = 0;
				}
				else {
					fVar50 = (fVar53 * fVar42 + fVar45 * fVar52 + fVar51 * fVar46) - fVar41 * fVar54;
					fVar38 = (fVar41 * fVar52 + fVar45 * fVar54 + fVar53 * fVar46) - fVar51 * fVar42;
					uVar22 = 0;
					iStack_ec = 0;
					iVar34 = 0;
					iVar27 = 0;
					iVar35 = 0;
					iVar32 = 0;
					uVar18 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
					fVar39 = (fVar51 * fVar54 + fVar45 * fVar42 + fVar41 * fVar46) - fVar53 * fVar52;
					fVar51 = ((fVar45 * fVar46 - fVar51 * fVar52) - fVar53 * fVar54) - fVar41 * fVar42;
					iStack_f0 = 0;
					do {
						if (uVar18 <= uVar22) goto code_r0x02aec48c;
						fVar52 = *(float *)(lVar6 + uVar22 * 4 + 0x20);
						lVar7 = func_0x02600adc(float___TypeInfo,3);
						if (lVar7 == 0) goto code_r0x02aec488;
						uVar16 = (uint)*(ulong *)(lVar7 + 0x18);
						if ((uVar16 == 0) || (*(undefined4 *)(lVar7 + 0x20) = 0xbcf5c28f, uVar16 < 3)) goto code_r0x02aec48c;
						*(undefined4 *)(lVar7 + 0x28) = 0x3cf5c28f;
						if (0 < (int)uVar16) {
							uVar18 = 0;
							uVar19 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
							fVar52 = UVar57.x + fVar52;
							do {
								if (uVar19 <= uVar18) goto code_r0x02aec48c;
								fVar53 = *(float *)(lVar7 + uVar18 * 4 + 0x20);
								lVar8 = func_0x02600adc(float___TypeInfo,2);
								if (lVar8 == 0) goto code_r0x02aec488;
								iVar17 = (int)*(ulong *)(lVar8 + 0x18);
								if ((iVar17 == 0) || (*(undefined4 *)(lVar8 + 0x20) = 0xbcf5c28f, iVar17 == 1)) goto code_r0x02aec48c;
								*(undefined4 *)(lVar8 + 0x24) = 0xbd75c28f;
								fVar53 = UVar57.z + fVar53;
								if (0 < iVar17) {
									uVar19 = 0;
									uVar20 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
									do {
										if (uVar20 <= uVar19) goto code_r0x02aec48c;
										if (this._left_5__7 == null) goto code_r0x02aec488;
										fVar54 = *(float *)(lVar8 + 0x20 + uVar19 * 4);
										pUVar5 = UnityEngine_Component.get_transform(this._left_5__7);
										UVar58 = UnityEngine_Transform.TransformPoint(pUVar4,fVar52,UVar57.y + fVar54,fVar53);
										if ((pUVar5 == null) || (UVar59.y = fVar38, UVar59.x = fVar50, UVar59.w = fVar51, UVar59.z = fVar39, UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar58,UVar59), __this_05 == null)) goto code_r0x02aec488;
										pWVar9 =  Wardraft_Dev_Round5QuickSelfTest.Grab(__this_00,this._left_5__7,in_x2);
										if (pWVar9 == this._fg_5__4) {
											iVar34 = iVar34 + 1;
										}
										if ((this._left_5__7 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._left_5__7), pUVar5 == null)) goto code_r0x02aec488;
										value.y = fVar36;
										value.x = fVar49;
										value.z = fVar40;
										value.w = fVar37;
										UnityEngine_Transform.set_rotation(pUVar5,value);
										pWVar9 =  Wardraft_Dev_Round5QuickSelfTest.Grab(__this_01,this._left_5__7,in_x2);
										uVar20 = (ulong)*(uint *)(lVar8 + 0x18);
										uVar19 = uVar19 + 1;
										if (pWVar9 == this._fg_5__4) {
											iVar32 = iVar32 + 1;
										}
									} while ((long)uVar19 < (long)(int)*(uint *)(lVar8 + 0x18));
									iStack_ec = iStack_ec + (int)uVar19;
									iStack_f0 = iStack_f0 + (int)uVar19;
								}
								lVar8 = func_0x02600adc(float___TypeInfo,2);
								if (lVar8 == 0) goto code_r0x02aec488;
								iVar17 = (int)*(ulong *)(lVar8 + 0x18);
								if ((iVar17 == 0) || (*(undefined4 *)(lVar8 + 0x20) = 0x3d23d70a, iVar17 == 1)) goto code_r0x02aec48c;
								*(undefined4 *)(lVar8 + 0x24) = 0x3d8f5c29;
								if (0 < iVar17) {
									uVar19 = 0;
									uVar20 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
									do {
										if (uVar20 <= uVar19) goto code_r0x02aec48c;
										fVar54 = *(float *)(lVar8 + uVar19 * 4 + 0x20);
										lVar10 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
										if (lVar10 == 0) goto code_r0x02aec488;
										if (*(int *)(lVar10 + 0x18) == 0) goto code_r0x02aec48c;
										*(float *)(lVar10 + 0x20) = fVar50;
										*(float *)(lVar10 + 0x24) = fVar38;
										*(float *)(lVar10 + 0x28) = fVar39;
										*(float *)(lVar10 + 0x2c) = fVar51;
										if (*(int *)(lVar10 + 0x18) == 1) goto code_r0x02aec48c;
										*(float *)(lVar10 + 0x30) = fVar49;
										*(float *)(lVar10 + 0x34) = fVar36;
										*(float *)(lVar10 + 0x38) = fVar40;
										*(float *)(lVar10 + 0x3c) = fVar37;
										UVar59 = UnityEngine_Transform.get_rotation(pUVar4);
										uVar16 = (uint)*(ulong *)(lVar10 + 0x18);
										if (uVar16 < 3) goto code_r0x02aec48c;
										*(float *)(lVar10 + 0x40) = UVar59.x;
										*(float *)(lVar10 + 0x44) = UVar59.y;
										*(float *)(lVar10 + 0x48) = UVar59.z;
										*(float *)(lVar10 + 0x4c) = UVar59.w;
										if (0 < (int)uVar16) {
											uVar20 = 0;
											uVar21 = *(ulong *)(lVar10 + 0x18) & 0xffffffff;
											puVar33 = (undefined4 *)(lVar10 + 0x2c);
											do {
												if (uVar21 <= uVar20) goto code_r0x02aec48c;
												if (this._left_5__7 == null) goto code_r0x02aec488;
												uVar1 = *(undefined8 *)(puVar33 + -3);
												uVar55 = puVar33[-1];
												uVar56 = *puVar33;
												pUVar5 = UnityEngine_Component.get_transform(this._left_5__7);
												UVar58 = UnityEngine_Transform.TransformPoint(pUVar4,fVar52,UVar57.y + fVar54,fVar53);
												if ((pUVar5 == null) || (rotation_00.w = (float)uVar56, rotation_00.z = (float)uVar55, rotation_00._0_8_ = uVar1, UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar58,rotation_00), __this_05 == null)) goto code_r0x02aec488;
												pWVar9 =  Wardraft_Dev_Round5QuickSelfTest.Grab(__this_02,this._left_5__7,in_x2);
												uVar21 = (ulong)*(uint *)(lVar10 + 0x18);
												uVar20 = uVar20 + 1;
												puVar33 = puVar33 + 4;
												if (pWVar9 == this._fg_5__4) {
													iVar35 = iVar35 + 1;
												}
											} while ((long)uVar20 < (long)(int)*(uint *)(lVar10 + 0x18));
											iVar27 = iVar27 + (int)uVar20;
										}
										uVar20 = (ulong)*(uint *)(lVar8 + 0x18);
										uVar19 = uVar19 + 1;
									} while ((long)uVar19 < (long)(int)*(uint *)(lVar8 + 0x18));
								}
								uVar19 = (ulong)*(uint *)(lVar7 + 0x18);
								uVar18 = uVar18 + 1;
							} while ((long)uVar18 < (long)(int)*(uint *)(lVar7 + 0x18));
						}
						uVar18 = (ulong)*(uint *)(lVar6 + 0x18);
						uVar22 = uVar22 + 1;
					} while ((long)uVar22 < (long)(int)*(uint *)(lVar6 + 0x18));
				}
				if ((this._go_5__2 == null) || (pSVar11 = UnityEngine_Object.get_name(this._go_5__2), pSVar11 == null)) goto code_r0x02aec488;
				pSVar11 = System_String.Replace(pSVar11,"(Clone)","");
				iStack_a4 = iVar34;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_a4);
				iStack_a8 = iStack_ec;
				pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_a8);
				pSVar14 = System_String.Format("{0}: hand UNDER the support grip, palm up -> support grip {1}/{2}",pSVar11,pIVar12,pIVar13);
				if (__this_05 == null) goto code_r0x02aec488;
				Wardraft_Dev_Round5QuickSelfTest.Check(__this_05,iVar34 == iStack_ec,pSVar14,pIVar13);
				iStack_ac = iVar35;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_ac);
				iStack_b0 = iVar27;
				pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_b0);
				pSVar14 = System_String.Format("{0}: hand ABOVE the support grip (palm up / down / level) -> support grip {1}/{2} (must be 0)",pSVar11,pIVar12,pIVar13);
				Wardraft_Dev_Round5QuickSelfTest.Check(__this_05,iVar35 == 0,pSVar14,pIVar13);
				iStack_b4 = iVar32;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_b4);
				iStack_b8 = iStack_f0;
				pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_b8);
				pSVar14 = System_String.Format("{0}: hand under it but palm DOWN -> support grip {1}/{2} (must be 0)",pSVar11,pIVar12,pIVar13);
				Wardraft_Dev_Round5QuickSelfTest.Check(__this_05,iVar32 == 0,pSVar14,pIVar13);
				pWVar30 = this._slide_5__5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar30,null);
				if (bVar2) {
					if ((this._slide_5__5 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._slide_5__5), pUVar5 == null)) goto code_r0x02aec488;
					pUVar5 = UnityEngine_Transform.Find(pUVar5,"SlideGrabPoint");
					if (pUVar5 == null) {
						if ((this._slide_5__5 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._slide_5__5), pUVar5 == null)) goto code_r0x02aec488;
						pUVar5 = UnityEngine_Transform.Find(pUVar5,"HandleGrabPoint");
					}
					if (this._left_5__7 == null) goto code_r0x02aec488;
					__this_03 = UnityEngine_Component.get_transform(this._left_5__7);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (!bVar2) {
						if (this._slide_5__5 == null) goto code_r0x02aec488;
						pUVar5 = UnityEngine_Component.get_transform(this._slide_5__5);
					}
					if (pUVar5 == null) goto code_r0x02aec488;
					UVar57 = UnityEngine_Transform.get_position(pUVar5);
					UVar58 = UnityEngine_Transform.get_up(pUVar4);
					if (__this_03 == null) goto code_r0x02aec488;
					rotation.y = fVar36;
					rotation.x = fVar49;
					rotation.z = fVar40;
					rotation.w = fVar37;
					position.z = UVar57.z + UVar58.z * 0.03;
					position.y = UVar57.y + UVar58.y * 0.03;
					position.x = UVar57.x + UVar58.x * 0.03;
					UnityEngine_Transform.SetPositionAndRotation(__this_03,position,rotation);
					pWVar30 =  Wardraft_Dev_Round5QuickSelfTest.Grab(__this_04,this._left_5__7,method_00);
					pSVar14 = ": hand over the slide / handle still grabs it (";
					pWVar31 = this._slide_5__5;
					if (pWVar30 == null) {
						bVar2 = pWVar31 == 0x0;
						str2 = "nothing";
					}
					else {
						pSVar15 = System_Object.GetType(pWVar30);
						if (pSVar15 == null) goto code_r0x02aec488;
						bVar2 = pWVar30 == pWVar31;
						str2 =  (*(pSVar15.klass.vtable)._7_unknown.methodPtr) (pSVar15,(pSVar15.klass.vtable)._7_unknown.method);
					}
					method_01 = ")";
					pSVar11 = System_String.Concat(pSVar11,pSVar14,str2,")");
					Wardraft_Dev_Round5QuickSelfTest.Check(__this_05,bVar2,pSVar11,method_01);
				}
				if (this._g_5__3 == null) goto code_r0x02aec488;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this._g_5__3);
				if (bVar2) {
					pWVar23 = this._g_5__3;
					pWVar26 = this._right_5__6;
					if (pWVar23 == null) goto code_r0x02aec488;
					Wardraft_Interaction_Grabbable.EndInteract(pWVar23,pWVar26,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				}
				pUVar24 = this._go_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar24);
				if (this._right_5__6 == null) goto code_r0x02aec488;
				pUVar24 =  UnityEngine_Component.get_gameObject(this._right_5__6);
				UnityEngine_Object.Destroy(pUVar24);
				if (this._left_5__7 == null) goto code_r0x02aec488;
				pUVar24 =  UnityEngine_Component.get_gameObject(this._left_5__7);
				UnityEngine_Object.Destroy(pUVar24);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar2 = true;
				iVar27 = 3;
			}
			this.__1__state = iVar27;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Round5QuickSelfTest_<Support>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class Round5QuickSelfTest.<Test>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1411
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Round5QuickSelfTest <>4__this; // 0x20
	private NetworkDemoDriver <nd>5__2; // 0x28
	private string[] <>7__wrap2; // 0x30
	private int <>7__wrap3; // 0x38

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
		uint uVar2;
		bool bVar3;
		System_Text_StringBuilder_o *pSVar4;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		System_String_array *pSVar7;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar8;
		Il2CppObject *arg0;
		System_String_array **ppSVar9;
		System_Collections_IEnumerator_o *pSVar10;
		System_String_o **ppSVar11;
		Wardraft_Dev_Round5QuickSelfTest_c *pWVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		uint uVar13;
		Wardraft_Dev_Round5QuickSelfTest_o *__this_01;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar14;
		UnityEngine_Transform_o **ppUVar15;
		UnityEngine_Vector3_o value;
		int iStack_24;

		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.root == null)) goto LAB_02aecb98;
			obj =  UnityEngine_Component.get_gameObject(__this_01.root);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
			bVar3 = UnityEngine_Object.op_Inequality( Wardraft_Weapons_LocalPlayerHead.Override, 0x0);
			if (bVar3) {
				pUVar6 = Wardraft_Weapons_LocalPlayerHead.Override;
				if (pUVar6 == null) goto LAB_02aecb98;
				pSVar8 = UnityEngine_Object.get_name(pUVar6);
				bVar3 = System_String.op_Equality(pSVar8,"__eye");
				if (bVar3) {
					Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
					func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
				}
			}
			pWVar5 = this._nd_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar3) {
				if (this._nd_5__2 == null) goto LAB_02aecb98;
				UnityEngine_Behaviour.set_enabled(this._nd_5__2,true);
			}
			pSVar4 = __this_01.report;
			pSVar8 = "ALL PASSED";
			if (__this_01.failures != 0) {
				iStack_24 = __this_01.failures;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
				pSVar8 = System_String.Format("{0} FAILED",arg0);
			}
			if (pSVar4 == null) goto LAB_02aecb98;
			System_Text_StringBuilder.AppendLine(pSVar4,pSVar8);
			pSVar4 = __this_01.report;
			if (pSVar4 == null) goto LAB_02aecb98;
			pSVar8 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo);
			}
			if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar11 = &Wardraft_Dev_Round5QuickSelfTest. _LastReport_k__BackingField;
			*ppSVar11 = pSVar8;
			func_0x026009b8(ppSVar11,pSVar8);
			iVar1 = __this_01.failures;
			if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Dev_Round5QuickSelfTest_TypeInfo;
			Wardraft_Dev_Round5QuickSelfTest._Failures_k__BackingField = iVar1;
			if ((pWVar12._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar12 = Wardraft_Dev_Round5QuickSelfTest_TypeInfo;
			}
			pWVar12.static_fields._Running_k__BackingField = false;
			if ((pWVar12._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar12 = Wardraft_Dev_Round5QuickSelfTest_TypeInfo;
			}
			pSVar8 = pWVar12.static_fields._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar8);
		LAB_02aecb84:
			bVar3 = false;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
				uVar13 = this.__7__wrap3 + 1;
				this.__7__wrap3 = uVar13;
			}
			else {
				if (iVar1 != 0) goto LAB_02aecb84;
				this.__1__state = -1;
				if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo,method);
				}
				Wardraft_Dev_Round5QuickSelfTest._Running_k__BackingField = true;
				if (__this_01 == null) goto LAB_02aecb98;
				__this_01.failures = 0;
				pSVar4 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar4,"=== Round 5 quick checks (pistol support from below, sniper recoil vs the eye) ===\n");
				__this_01.report = pSVar4;
				func_0x026009b8(&__this_01.report,pSVar4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				ppWVar14 = &this._nd_5__2;
				*ppWVar14 = pWVar5;
				func_0x026009b8(ppWVar14,pWVar5);
				bVar3 = UnityEngine_Object.op_Inequality(*ppWVar14,null);
				if (bVar3) {
					if (*ppWVar14 == null) goto LAB_02aecb98;
					UnityEngine_Behaviour.set_enabled(*ppWVar14,false);
				}
				__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				in_x2 = 0x0;
				UnityEngine_GameObject.ctor(__this_00,"__Round5Quick");
				if (__this_00 == null) goto LAB_02aecb98;
				pUVar6 = UnityEngine_GameObject.get_transform(__this_00);
				ppUVar15 = &__this_01.root;
				*ppUVar15 = pUVar6;
				func_0x026009b8(ppUVar15,pUVar6);
				if (*ppUVar15 == null) goto LAB_02aecb98;
				value.z = 6000.0;
				value.x = -6000.0;
				value.y = 400.0;
				UnityEngine_Transform.set_position(*ppUVar15,value);
				pSVar7 = func_0x02600adc(string___TypeInfo,4);
				if (pSVar7 == null) goto LAB_02aecb98;
				if ((int)pSVar7.Length == 0) goto LAB_02aecb9c;
				pSVar7[0] = "Assets/PROTOTYPE GUN/Prefabs/Pistol.prefab";
				func_0x026009b8(pSVar7.m_Items);
				if ((uint)pSVar7.Length < 2) goto LAB_02aecb9c;
				pSVar7[1] = "Assets/Models/Weapons/StoatA2/Prefabs/StoatA2.prefab";
				func_0x026009b8(pSVar7.m_Items + 1);
				if ((uint)pSVar7.Length < 3) goto LAB_02aecb9c;
				pSVar7[2] = "Assets/Models/Weapons/TEC9/Prefabs/TEC9.prefab";
				func_0x026009b8(pSVar7.m_Items + 2);
				if ((uint)pSVar7.Length < 4) goto LAB_02aecb9c;
				pSVar7[3] = "Assets/Models/Weapons/Badger/Prefabs/Badger.prefab";
				func_0x026009b8();
				this.__7__wrap2 = pSVar7;
				func_0x026009b8(&this.__7__wrap2,pSVar7);
				uVar13 = 0;
				this.__7__wrap3 = 0;
			}
			ppSVar9 = &this.__7__wrap2;
			pSVar7 = *ppSVar9;
			if (pSVar7 == null) {
		LAB_02aecb98:
				ThrowNullReferenceException();
			}
			uVar2 = (uint)pSVar7.Length;
			if ((int)uVar13 < (int)uVar2) {
				if (uVar2 <= uVar13) {
		LAB_02aecb9c:
					ThrowIndexOutOfRangeException();
				}
				if (__this_01 == null) goto LAB_02aecb98;
				pSVar10 = Wardraft_Dev_Round5QuickSelfTest.Support(__this_01,pSVar7[(int)uVar13],in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				bVar3 = true;
				this.__1__state = 1;
			}
			else {
				*ppSVar9 = 0x0;
				func_0x026009b8(ppSVar9,0);
				if (__this_01 == null) goto LAB_02aecb98;
				pSVar10 = Wardraft_Dev_Round5QuickSelfTest.Recoil(__this_01,method_00);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				this.__1__state = 2;
				bVar3 = true;
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Round5QuickSelfTest_<Test>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class Round5QuickSelfTest : MonoBehaviour // TypeDefIndex: 1412
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private static readonly FieldInfo HandNodeField; // 0x18
	private static readonly MethodInfo TryGrabM; // 0x20
	private static readonly MethodInfo ReleaseM; // 0x28
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private Transform root; // 0x30

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Round5QuickSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Round5QuickSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Round5QuickSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_Round5QuickSelfTest._LastReport_k__BackingField;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Round5QuickSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Round5QuickSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Round5QuickSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_Round5QuickSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_Round5QuickSelfTest.Test(this,method);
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
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"  PASS  ";
		}
		else {
			this.failures = this.failures + 1;
			ppSVar6 = &"  FAIL  ";
		}
		__this_00 = this.report;
		pSVar5 = System_String.Concat(*ppSVar6,what);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private GameObject Spawn(string path)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_GameObject_o *__this_00;
		System_Object_array *pSVar4;
		System_Type_o *pSVar5;
		long lVar6;
		System_String_o *__this_01;
		System_String_o *extraout_x1;
		UnityEngine_Object_o *obj_00;
		UnityEngine_Rigidbody_o *__this_02;
		uint uVar7;

		obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo,path);
		UnityEngine_GameObject.ctor(obj,"h");
		if (obj != null) {
			UnityEngine_GameObject.SetActive(obj,false);
			pUVar3 = UnityEngine_GameObject.get_transform(obj);
			if (pUVar3 != null) {
				UnityEngine_Transform.SetParent(pUVar3,this.root,false);
				pUVar3 = UnityEngine_GameObject.get_transform(obj);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				__this_00 =  UnityEngine_Object.Instantiate<object>(0x0,pUVar3,  Method_UnityEngine_Object_Instantiate<GameObject>__);
				if ((__this_00 != null) && (pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar4 != null)) {
					uVar1 = (uint)pSVar4.Length;
					if (0 < (int)uVar1) {
						uVar7 = 0;
						do {
							if (uVar1 <= uVar7) goto LAB_02aea0f4;
							obj_00 = pSVar4[(int)uVar7];
							if ((obj_00 == null) || (pSVar5 = System_Object.GetType(obj_00), pSVar5 == null)) goto LAB_02aea0f0;
							lVar6 = (*(pSVar5.klass.vtable)._24_unknown.methodPtr) (pSVar5,(pSVar5.klass.vtable)._24_unknown.method);
							if (lVar6 != 0) {
								pSVar5 = System_Object.GetType(obj_00);
								if (pSVar5 == null) goto LAB_02aea0f0;
								__this_01 =  (*(pSVar5.klass.vtable)._24_unknown.methodPtr) (pSVar5,(pSVar5.klass.vtable)._24_unknown.method);
								if (__this_01 == null) goto LAB_02aea0f0;
								bVar2 = System_String.StartsWith(__this_01,"Wardraft.Network");
								if (bVar2) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DestroyImmediate(obj_00);
								}
							}
							uVar1 = (uint)pSVar4.Length;
							uVar7 = uVar7 + 1;
						} while ((int)uVar7 < (int)uVar1);
					}
					pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
					if (pSVar4 != null) {
						uVar1 = (uint)pSVar4.Length;
						if (0 < (int)uVar1) {
							uVar7 = 0;
							do {
								if (uVar1 <= uVar7) {
		LAB_02aea0f4:
									ThrowIndexOutOfRangeException();
								}
								__this_02 = pSVar4[(int)uVar7];
								if (__this_02 == null) goto LAB_02aea0f0;
								UnityEngine_Rigidbody.set_isKinematic(__this_02,true);
								UnityEngine_Rigidbody.set_useGravity(__this_02,false);
								uVar1 = (uint)pSVar4.Length;
								uVar7 = uVar7 + 1;
							} while ((int)uVar7 < (int)uVar1);
						}
						pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
						if (pUVar3 != null) {
							UnityEngine_Transform.SetParent(pUVar3,this.root,false);
							pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar3 != null) {
								UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(ZEXT412(0x3fa66666) << 0x20));
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(obj);
								return __this_00;
							}
						}
					}
				}
			}
		}
		LAB_02aea0f0:
		ThrowNullReferenceException();
	}

	private HandGrabber Hand(string n, XRNode node)
	{
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_03;
		int iStack_34;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (((__this_00 != null) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<HandGrabber>__), __this_01 != null)) && (__this_02 = UnityEngine_Component.get_transform(__this_01), __this_02 != null)) {
			UnityEngine_Transform.SetParent(__this_02,this.root,false);
			if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_03 = Wardraft_Dev_Round5QuickSelfTest.HandNodeField;
			iStack_34 = node;
			value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_34);
			if (__this_03 != null) {
				System_Reflection_FieldInfo.SetValue(__this_03,__this_01,value);
				UnityEngine_Behaviour.set_enabled(__this_01,false);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	private object Grab(HandGrabber h)
	{
		System_Reflection_MethodInfo_o *pSVar1;
		System_Object_array *parameters;
		Il2CppObject *pIVar2;
		long lVar3;
		undefined8 uVar4;
		Wardraft_Interaction_IHandInteractable_o *pWVar5;
		undefined1 auStack_34 [4];

		if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_Round5QuickSelfTest.TryGrabM;
		if ((pSVar1 != null) && (System_Reflection_MethodBase.Invoke(pSVar1,h, 0x0), h != null)) {
			pWVar5 = h._Held_k__BackingField;
			if (pWVar5 == null) {
				return 0x0;
			}
			if ((Wardraft_Dev_Round5QuickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = Wardraft_Dev_Round5QuickSelfTest.ReleaseM;
			parameters = func_0x02600adc(object___TypeInfo,1);
			auStack_34[0] = 0;
			pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_34);
			if (parameters != null) {
				parameters[0] = pIVar2;
				func_0x026009b8(parameters.m_Items,pIVar2);
				if (pSVar1 != null) {
					System_Reflection_MethodBase.Invoke(pSVar1,h,parameters);
					return pWVar5;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(Round5QuickSelfTest.<Test>d__23))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Round5QuickSelfTest_<Test>d__23_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(Round5QuickSelfTest.<Support>d__24))]
	private IEnumerator Support(string path)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Round5QuickSelfTest_<Support>d__24_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_String_o **)&__this_00[1].field_0x10 = path;
		func_0x026009b8(&__this_00[1].field_0x10,path);
		return __this_00;
	}

	[IteratorStateMachine(typeof(Round5QuickSelfTest.<Recoil>d__25))]
	private IEnumerator Recoil()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Round5QuickSelfTest_<Recoil>d__25_TypeInfo,method);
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_Round5QuickSelfTest._LastReport_k__BackingField;
		*ppSVar4 = "";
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
}

