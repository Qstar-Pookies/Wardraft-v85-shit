// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct HeldItemHandSelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 1078
{
	// Fields
	public StringBuilder report; // 0x0
	public bool must; // 0x8
	public int fails; // 0xC
}

// Namespace: 
[CompilerGenerated]
private sealed class HeldItemHandSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1079
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private HeldItemHandSelfTest.<>c__DisplayClass17_0 <>8__1; // 0x20
	private NetworkDemoDriver <demo>5__2; // 0x30
	private bool <demoWas>5__3; // 0x38
	private Player <player>5__4; // 0x40
	private PlayerModelRig <rig>5__5; // 0x48
	private int <locoMask>5__6; // 0x50
	private ItemPrefabLibrary <lib>5__7; // 0x58
	private HandGrabber <left>5__8; // 0x60
	private HandGrabber <right>5__9; // 0x68
	private string[] <>7__wrap9; // 0x70
	private int <>7__wrap10; // 0x78
	private string <key>5__12; // 0x80
	private bool[] <>7__wrap12; // 0x88
	private int <>7__wrap13; // 0x90
	private bool <l>5__15; // 0x94
	private HandGrabber <hand>5__16; // 0x98
	private string <tag>5__17; // 0xA0
	private Transform <bone>5__18; // 0xA8
	private Vector3 <emptyBone>5__19; // 0xB0
	private Quaternion <emptyBoneRot>5__20; // 0xBC
	private Vector3 <emptySphere>5__21; // 0xCC
	private Vector3 <emptyCtrl>5__22; // 0xD8
	private GameObject <item>5__23; // 0xE8
	private Grabbable <g>5__24; // 0xF0
	private int <i>5__25; // 0xF8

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
		long lVar1;
		long lVar2;
		long lVar3;
		System_String_o **ppSVar4;
		uint uVar5;
		byte bVar6;
		bool bVar7;
		uint uVar8;
		int iVar9;
		Wardraft_Player_ArmIK_o *pWVar10;
		Wardraft_Interaction_HandGrabber_o *pWVar11;
		System_Type_o *pSVar12;
		Wardraft_Interaction_Grabbable_o *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		Il2CppObject *pIVar15;
		Il2CppObject *pIVar16;
		UnityEngine_Transform_o *pUVar17;
		Wardraft_Interaction_HandGrabPoint_o *__this_00;
		System_Object_array *pSVar18;
		UnityEngine_GameObject_o *pUVar19;
		System_Reflection_FieldInfo_o *pSVar20;
		UnityEngine_Rigidbody_o *__this_01;
		System_String_o *pSVar21;
		System_Reflection_PropertyInfo_o *pSVar22;
		UnityEngine_WaitForFixedUpdate_o *pUVar23;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Player_PlayerModelRig_o *pWVar24;
		MethodInfo *in_x4;
		uint uVar25;
		ulong uVar26;
		UnityEngine_Quaternion_StaticFields *pUVar27;
		GorillaLocomotion_Player_o *pGVar28;
		Wardraft_Interaction_HandGrabber_o **ppWVar29;
		System_Boolean_array *pSVar30;
		System_String_array *pSVar31;
		Wardraft_Dev_HeldItemHandSelfTest___c__DisplayClass17_0_o *pWVar32;
		UnityEngine_Transform_o **ppUVar33;
		Wardraft_Interaction_Grabbable_o **ppWVar34;
		UnityEngine_Object_o *pUVar35;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar36;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar37;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar38;
		UnityEngine_GameObject_o **ppUVar39;
		GorillaLocomotion_Player_o **ppGVar40;
		UnityEngine_Collider_o *__this_02;
		Wardraft_Player_PlayerModelRig_o **ppWVar41;
		System_Text_StringBuilder_o *pSVar42;
		UnityEngine_Object_o *x;
		Wardraft_Interaction_HandGrabber_o **ppWVar43;
		Wardraft_Interaction_HandGrabber_o **ppWVar44;
		uint uVar45;
		ulong uVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar58;
		UnityEngine_Quaternion_o UVar59;
		float fStack_a8;
		float fStack_a4;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HeldItemHandSelfTest._Running_k__BackingField = true;
			pSVar42 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar42,"[HeldItemHandSelfTest]\n");
			pWVar32 = &this.__8__1;
			pWVar32.report = pSVar42;
			func_0x026009b8(pWVar32,pSVar42);
			(this.__8__1).fails = 0;
			(this.__8__1).must = true;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar37 = &this._demo_5__2;
			*ppWVar37 = pWVar36;
			func_0x026009b8(ppWVar37,pWVar36);
			bVar7 = UnityEngine_Object.op_Inequality(*ppWVar37,null);
			if (bVar7) {
				if (*ppWVar37 == null) goto code_r0x029cfbd8;
				bVar7 = UnityEngine_Behaviour.get_enabled(*ppWVar37);
			}
			else {
				bVar7 = false;
			}
			this._demoWas_5__3 = bVar7;
			pWVar36 = this._demo_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar7) {
				if (*ppWVar37 == null) goto code_r0x029cfbd8;
				UnityEngine_Behaviour.set_enabled(*ppWVar37,false);
			}
			ppGVar40 = &this._player_5__4;
			*ppGVar40 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar40);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar35 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LocalHandInput>__);
			bVar7 = UnityEngine_Object.op_Inequality(pUVar35,null);
			pWVar24 = 0x0;
			if (bVar7) {
				if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_Dev_HeldItemHandSelfTest.RigField;
				if (pSVar20 == null) goto code_r0x029cfbd8;
				pWVar24 =  (*(pSVar20.klass.vtable)._25_unknown.methodPtr) (pSVar20,pUVar35,(pSVar20.klass.vtable)._25_unknown.method);
				if (pWVar24 != null) {
					bVar6 = (Wardraft_Player_PlayerModelRig_TypeInfo._2).naturalAligment;
					if (((pWVar24.klass._2).naturalAligment < bVar6) || ((pWVar24.klass._2).typeHierarchy[(ulong)bVar6 - 1] != Wardraft_Player_PlayerModelRig_TypeInfo)) {
						ThrowInvalidCastException(pWVar24,Wardraft_Player_PlayerModelRig_TypeInfo);
					}
				}
			}
			ppWVar41 = &this._rig_5__5;
			*ppWVar41 = pWVar24;
			func_0x026009b8(ppWVar41);
			pGVar28 = this._player_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pGVar28,null);
			if (bVar7) {
				if (*ppGVar40 == null) goto code_r0x029cfbd8;
				iVar9 = UnityEngine_LayerMask.get_value(&(*ppGVar40).locomotionEnabledLayers);
			}
			else {
				iVar9 = 1;
			}
			this._locoMask_5__6 = iVar9;
			pWVar38 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			this._lib_5__7 = pWVar38;
			func_0x026009b8();
			ppWVar44 = &this._left_5__8;
			*ppWVar44 = 0x0;
			func_0x026009b8(ppWVar44,0);
			ppWVar43 = &this._right_5__9;
			*ppWVar43 = 0x0;
			func_0x026009b8(ppWVar43,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandGrabber>__);
			if (pSVar18 != null) {
				uVar25 = (uint)pSVar18.Length;
				if (0 < (int)uVar25) {
					uVar45 = 0;
					do {
						if (uVar25 <= uVar45) goto code_r0x029cfbdc;
						pWVar11 = pSVar18[(int)uVar45];
						if (pWVar11 == null) goto code_r0x029cfbd8;
						ppWVar29 = ppWVar44;
						if ((pWVar11.handNode == 4) || (ppWVar29 = ppWVar43, pWVar11.handNode == 5)) {
							*ppWVar29 = pWVar11;
							func_0x026009b8(ppWVar29);
						}
						uVar25 = (uint)pSVar18.Length;
						uVar45 = uVar45 + 1;
					} while ((int)uVar45 < (int)uVar25);
				}
				pGVar28 = *ppGVar40;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pGVar28,null);
				if (!bVar7) {
					pWVar24 = *ppWVar41;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pWVar24,null);
					if (!bVar7) {
						pWVar11 = *ppWVar44;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Equality(pWVar11,null);
						if (!bVar7) {
							pWVar11 = *ppWVar43;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Equality(pWVar11,null);
							if (!bVar7) {
								if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this.__7__wrap9 = Wardraft_Dev_HeldItemHandSelfTest.Items;
								func_0x026009b8(&this.__7__wrap9);
								uVar25 = 0;
								this.__7__wrap10 = 0;
								while( true ) {
									pSVar31 = this.__7__wrap9;
									if (pSVar31 == null) break;
									uVar45 = (uint)pSVar31.Length;
									if ((int)uVar45 <= (int)uVar25) {
										this.__7__wrap9 = 0x0;
										func_0x026009b8(&this.__7__wrap9,0);
										pSVar42 = (this.__8__1).report;
										iVar9 = (this.__8__1).fails;
										pWVar36 = this._demo_5__2;
										bVar7 = this._demoWas_5__3;
										if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar7 = bVar7 != false;
										goto code_r0x029cfa54;
									}
									if (uVar45 <= uVar25) goto code_r0x029cfbdc;
									this._key_5__12 = pSVar31[(int)uVar25];
									func_0x026009b8();
									pSVar30 = func_0x02600adc(bool___TypeInfo,2);
									if (pSVar30 == null) break;
									if ((uint)pSVar30.Length < 2) goto code_r0x029cfbdc;
									pSVar30[1] = true;
									this.__7__wrap12 = pSVar30;
									func_0x026009b8(&this.__7__wrap12);
									uVar25 = 0;
									this.__7__wrap13 = 0;
		code_r0x029cf9b0:
									pSVar30 = this.__7__wrap12;
									if (pSVar30 == null) break;
									uVar45 = (uint)pSVar30.Length;
									if ((int)uVar25 < (int)uVar45) {
										if (uVar45 <= uVar25) {
		code_r0x029cfbdc:
											ThrowIndexOutOfRangeException();
										}
										this._l_5__15 = pSVar30[(int)uVar25];
										if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar9 = System_Array.IndexOf<object>( Wardraft_Dev_HeldItemHandSelfTest. Required,this._key_5__12, Method_System_Array_IndexOf<string>__);
										bVar7 = this._l_5__15;
										(this.__8__1).must = (bool)((byte)~(byte)((uint)iVar9 >> 0x18) >> 7);
										lVar3 = 0x68;
										if (bVar7 != false) {
											lVar3 = 0x60;
										}
										ppWVar43 = &this._hand_5__16;
										*ppWVar43 = *(Wardraft_Interaction_HandGrabber_o **)((long)&this.klass + lVar3);
										func_0x026009b8(ppWVar43);
										ppSVar4 = &"right";
										if (this._l_5__15 != false) {
											ppSVar4 = &"left";
										}
										pSVar21 = System_String.Concat(this._key_5__12," (",*ppSVar4, " hand)");
										this._tag_5__17 = pSVar21;
										func_0x026009b8();
										if (*ppWVar43 == null) break;
										if ((*ppWVar43)._Held_k__BackingField != null) {
											if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar22 = Wardraft_Dev_HeldItemHandSelfTest.HeldProp;
											if (pSVar22 == null) break;
											System_Reflection_PropertyInfo.SetValue(pSVar22,*ppWVar43,null);
										}
										this._i_5__25 = 0;
										goto code_r0x029cfb74;
									}
									this.__7__wrap12 = 0x0;
									func_0x026009b8(&this.__7__wrap12,0);
									this._key_5__12 = 0x0;
									func_0x026009b8(&this._key_5__12,0);
									uVar25 = this.__7__wrap10 + 1;
									this.__7__wrap10 = uVar25;
								}
								goto code_r0x029cfbd8;
							}
						}
					}
				}
				if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(0,"local player (locomotion, LocalHandInput, both HandGrabbers) found",pWVar32);
				pSVar42 = (this.__8__1).report;
				iVar9 = (this.__8__1).fails;
				pWVar36 = this._demo_5__2;
				bVar7 = this._demoWas_5__3;
		code_r0x029cfa54:
				Wardraft_Dev_HeldItemHandSelfTest.Finish(pSVar42,iVar9,pWVar36,bVar7,in_x4);
				return false;
			}
			goto code_r0x029cfbd8;
		case 1:
			this.__1__state = -1;
			iVar9 = this._i_5__25 + 1;
			this._i_5__25 = iVar9;
			if (iVar9 < 4) {
		code_r0x029cfb74:
				pUVar23 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(pUVar23);
				this.__2__current = pUVar23;
				func_0x026009b8(&this.__2__current,pUVar23);
				this.__1__state = 1;
				return true;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar9 = 2;
			goto code_r0x029cf900;
		case 2:
			this.__1__state = -1;
			if ((this._rig_5__5 != null) && (pWVar10 = Wardraft_Player_PlayerModelRig.Arm(this._rig_5__5,this._l_5__15), pWVar10 != null)) {
				ppUVar33 = &this._bone_5__18;
				*ppUVar33 = pWVar10.hand;
				func_0x026009b8(ppUVar33);
				if (this._hand_5__16 != null) {
					pUVar14 = UnityEngine_Component.get_transform(this._hand_5__16);
					if ((*ppUVar33 != null) && (UVar56 = UnityEngine_Transform.get_position(*ppUVar33), pUVar14 != null)) {
						UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar14,UVar56);
						pWVar11 = this._hand_5__16;
						(this._emptyBone_5__19).x = UVar56.x;
						(this._emptyBone_5__19).y = UVar56.y;
						(this._emptyBone_5__19).z = UVar56.z;
						if ((pWVar11 != null) && (pUVar14 = UnityEngine_Component.get_transform(pWVar11), pUVar14 != null)) {
							UVar58 = UnityEngine_Transform.get_rotation(pUVar14);
							UVar58 = UnityEngine_Quaternion.Inverse(UVar58);
							fVar47 = UVar58.w;
							fVar55 = UVar58.z;
							fVar54 = UVar58.y;
							fVar53 = UVar58.x;
							if (*ppUVar33 != null) {
								UVar58 = UnityEngine_Transform.get_rotation(*ppUVar33);
								fVar51 = UVar58.w;
								fVar50 = UVar58.z;
								fVar49 = UVar58.y;
								fVar48 = UVar58.x;
								pGVar28 = this._player_5__4;
								(this._emptyBoneRot_5__20).x = (fVar54 * fVar50 + fVar47 * fVar48 + fVar53 * fVar51) - fVar55 * fVar49;
								(this._emptyBoneRot_5__20).y = (fVar55 * fVar48 + fVar47 * fVar49 + fVar54 * fVar51) - fVar53 * fVar50;
								(this._emptyBoneRot_5__20).z = (fVar53 * fVar49 + fVar47 * fVar50 + fVar55 * fVar51) - fVar54 * fVar48;
								(this._emptyBoneRot_5__20).w = ((fVar47 * fVar51 - fVar53 * fVar48) - fVar54 * fVar49) - fVar55 * fVar50;
								if (pGVar28 != null) {
									bVar7 = this._l_5__15 != false;
									lVar3 = 100;
									if (bVar7) {
										lVar3 = 0x58;
									}
									lVar1 = 0x60;
									if (bVar7) {
										lVar1 = 0x54;
									}
									lVar2 = 0x5c;
									if (bVar7) {
										lVar2 = 0x50;
									}
									pWVar11 = this._hand_5__16;
									fVar53 = *(float *)((long)&pGVar28.klass + lVar1);
									fVar54 = *(float *)((long)&pGVar28.klass + lVar3);
									(this._emptySphere_5__21).x = *(float *)((long)&pGVar28.klass + lVar2);
									(this._emptySphere_5__21).y = fVar53;
									(this._emptySphere_5__21).z = fVar54;
									if ((pWVar11 != null) && (pUVar14 = UnityEngine_Component.get_transform(pWVar11), pUVar14 != null)) {
										UVar56 = UnityEngine_Transform.get_position(pUVar14);
										(this._emptyCtrl_5__22).x = UVar56.x;
										(this._emptyCtrl_5__22).y = UVar56.y;
										(this._emptyCtrl_5__22).z = UVar56.z;
										pUVar35 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar35,"__heldTestHolder");
										if (pUVar35 != null) {
											UnityEngine_GameObject.SetActive(pUVar35,false);
											pWVar38 = this._lib_5__7;
											if (pWVar38 != null) {
												iVar9 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar38,this._key_5__12);
												pUVar19 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar38,iVar9);
												pUVar14 = UnityEngine_GameObject.get_transform(pUVar35);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												pUVar19 =  UnityEngine_Object.Instantiate<object>(pUVar19,pUVar14,  Method_UnityEngine_Object_Instantiate<GameObject>__);
												ppUVar39 = &this._item_5__23;
												*ppUVar39 = pUVar19;
												func_0x026009b8(ppUVar39,pUVar19);
												pUVar19 = *ppUVar39;
												if (pUVar19 != null) {
													iVar9 = 0;
													while (iVar9 != 3) {
														pSVar18 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar19,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
														if (pSVar18 == null) goto code_r0x029cfbd8;
														if (0 < (int)pSVar18.Length) {
															uVar46 = 0;
															uVar26 = pSVar18.Length & 0xffffffff;
															do {
																if (uVar26 <= uVar46) goto code_r0x029cfbdc;
																x = pSVar18[uVar46];
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar7 = UnityEngine_Object.op_Inequality(x,null);
																if (bVar7) {
																	if ((x == null) || (pSVar12 = System_Object.GetType(x), pSVar12 == null)) goto code_r0x029cfbd8;
																	pSVar21 =  (*(pSVar12.klass.vtable)._24_unknown.methodPtr) (pSVar12,(pSVar12.klass.vtable)._24_unknown. method);
																	bVar7 = System_String.op_Equality(pSVar21,"Wardraft.Network.Items");
																	if (bVar7) {
																		if (iVar9 == 0) {
																			bVar6 = (Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2) .naturalAligment;
																			if ((bVar6 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar6 - 1] ==  Wardraft_Network_Items_NetworkedGrabbable_TypeInfo)) goto code_r0x029cea50;
																		}
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.DestroyImmediate(x);
																	}
																}
		code_r0x029cea50:
																uVar25 = (uint)pSVar18.Length;
																uVar26 = (ulong)uVar25;
																uVar46 = uVar46 + 1;
															} while ((long)uVar46 < (long)(int)uVar25);
														}
														pUVar19 = *ppUVar39;
														iVar9 = iVar9 + 1;
														if (pUVar19 == null) goto code_r0x029cfbd8;
													}
													pUVar14 = UnityEngine_GameObject.get_transform(pUVar19);
													if (pUVar14 != null) {
														UnityEngine_Transform.SetParent(pUVar14,0x0,false);
														if (*ppUVar39 != null) {
															pUVar14 = UnityEngine_GameObject.get_transform(*ppUVar39);
															if ((this._hand_5__16 != null) && (pUVar17 = UnityEngine_Component.get_transform( this._hand_5__16), pUVar17 != null)) {
																UVar56 = UnityEngine_Transform.get_position(pUVar17);
																if ((this._hand_5__16 != null) && (pUVar17 = UnityEngine_Component.get_transform( this._hand_5__16), pUVar17 != null)) {
																	UVar57 = UnityEngine_Transform.get_forward(pUVar17);
																	UVar58 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) (ZEXT412(0x3fc90fdb) << 0x40));
																	if (pUVar14 != null) {
																		position.z = UVar56.z + UVar57.z * 0.3;
																		position.y = UVar56.y + UVar57.y * 0.3;
																		position.x = UVar56.x + UVar57.x * 0.3;
																		UnityEngine_Transform.SetPositionAndRotation(pUVar14,position,UVar58);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(pUVar35);
																		this.__2__current = 0x0;
																		func_0x026009b8(&this.__2__current,0);
																		iVar9 = 3;
																		goto code_r0x029cf900;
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
		code_r0x029cfbd8:
			ThrowNullReferenceException();
		case 3:
			this.__1__state = -1;
			if (this._item_5__23 == null) goto code_r0x029cfbd8;
			pWVar13 =  UnityEngine_GameObject.GetComponent<object>(this._item_5__23,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			ppWVar34 = &this._g_5__24;
			*ppWVar34 = pWVar13;
			func_0x026009b8(ppWVar34,pWVar13);
			if (*ppWVar34 == null) goto code_r0x029cfbd8;
			Wardraft_Interaction_Grabbable.BeginInteract(*ppWVar34,this._hand_5__16);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar22 = Wardraft_Dev_HeldItemHandSelfTest.HeldProp;
			if (pSVar22 == null) goto code_r0x029cfbd8;
			System_Reflection_PropertyInfo.SetValue(pSVar22,this._hand_5__16,this._g_5__24);
			this._i_5__25 = 0;
			break;
		case 4:
			this.__1__state = -1;
			iVar9 = this._i_5__25 + 1;
			this._i_5__25 = iVar9;
			if (3 < iVar9) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar9 = 5;
				goto code_r0x029cf900;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this._hand_5__16 == null) goto code_r0x029cfbd8;
			pUVar14 = UnityEngine_Component.get_transform(this._hand_5__16);
			if ((this._bone_5__18 == null) || (UVar56 = UnityEngine_Transform.get_position(this._bone_5__18), pUVar14 == null)) goto code_r0x029cfbd8;
			UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar14,UVar56);
			fVar53 = (this._emptyBone_5__19).x;
			fVar54 = (this._emptyBone_5__19).y;
			fVar55 = (this._emptyBone_5__19).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this._hand_5__16 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._hand_5__16), pUVar14 == null)) goto code_r0x029cfbd8;
			UVar58 = UnityEngine_Transform.get_rotation(pUVar14);
			UVar58 = UnityEngine_Quaternion.Inverse(UVar58);
			fVar50 = UVar58.w;
			fVar49 = UVar58.z;
			fVar48 = UVar58.y;
			fVar47 = UVar58.x;
			if (this._bone_5__18 == null) goto code_r0x029cfbd8;
			fVar53 = UVar56.x - fVar53;
			fVar54 = UVar56.y - fVar54;
			fVar55 = UVar56.z - fVar55;
			fVar52 = SQRT(fVar55 * fVar55 + fVar53 * fVar53 + fVar54 * fVar54) * 1000.0;
			UVar58 = UnityEngine_Transform.get_rotation(this._bone_5__18);
			fVar51 = UVar58.w;
			fVar55 = UVar58.z;
			fVar54 = UVar58.y;
			fVar53 = UVar58.x;
			fVar53 = (float)NEON_fminnm(ABS((this._emptyBoneRot_5__20).w * (((fVar50 * fVar51 - fVar47 * fVar53) - fVar48 * fVar54) - fVar49 * fVar55) + (this._emptyBoneRot_5__20).z * ((fVar47 * fVar54 + fVar50 * fVar55 + fVar49 * fVar51) - fVar48 * fVar53) + (this._emptyBoneRot_5__20).x * ((fVar48 * fVar55 + fVar50 * fVar53 + fVar47 * fVar51) - fVar49 * fVar54) + (this._emptyBoneRot_5__20).y * ((fVar49 * fVar53 + fVar50 * fVar54 + fVar48 * fVar51) - fVar47 * fVar55)),0x3f800000);
			fVar54 = 0.0;
			if (fVar53 <= 0.999999) {
				fVar53 = (float)func_0x05699b20();
				fVar54 = (fVar53 + fVar53) * 57.29578;
			}
			pSVar21 = this._tag_5__17;
			fStack_a4 = fVar52;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			fStack_a8 = fVar54;
			pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pSVar21 = System_String.Format("{0}: on pickup the visible hand stays where the empty hand was (moved {1:F2} mm, turned {2:F2} deg)",pSVar21,pIVar15,pIVar16);
			pWVar32 = &this.__8__1;
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(fVar52 < 0.5 && fVar54 < 0.5,pSVar21,pWVar32);
			if ((this._g_5__24 == null) || (pUVar14 = Wardraft_Interaction_Grabbable.SnapPointFor(this._g_5__24,this._hand_5__16), pUVar14 == null)) goto code_r0x029cfbd8;
			UVar56 = UnityEngine_Transform.get_position(pUVar14);
			if ((this._hand_5__16 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._hand_5__16), pUVar17 == null)) goto code_r0x029cfbd8;
			UVar57 = UnityEngine_Transform.get_position(pUVar17);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar58 = UnityEngine_Transform.get_rotation(pUVar14);
			if ((this._hand_5__16 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._hand_5__16), pUVar17 == null)) goto code_r0x029cfbd8;
			fVar55 = UVar56.z - UVar57.z;
			fVar53 = UVar56.x - UVar57.x;
			fVar54 = UVar56.y - UVar57.y;
			fVar55 = SQRT(fVar55 * fVar55 + fVar53 * fVar53 + fVar54 * fVar54) * 1000.0;
			UVar59 = UnityEngine_Transform.get_rotation(pUVar17);
			fVar53 = (float)NEON_fminnm(ABS(UVar58.w * UVar59.w + UVar58.z * UVar59.z + UVar58.x * UVar59.x + UVar58.y * UVar59.y),0x3f800000);
			fVar54 = 0.0;
			if (fVar53 <= 0.999999) {
				fVar53 = (float)func_0x05699b20();
				fVar54 = (fVar53 + fVar53) * 57.29578;
			}
			pSVar21 = this._tag_5__17;
			fStack_a4 = fVar55;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			fStack_a8 = fVar54;
			pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pSVar21 = System_String.Format("{0}: the item snapped into the hand's grip ({1:F2} mm / {2:F2} deg)",pSVar21,pIVar15,pIVar16);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo);
			}
			Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(fVar55 < 0.5 && fVar54 < 0.5,pSVar21,pWVar32);
			__this_00 =  UnityEngine_Component.GetComponent<object>(pUVar14,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (!bVar7) goto code_r0x029cf258;
			if (__this_00 == null) goto code_r0x029cfbd8;
			UVar56 = Wardraft_Interaction_HandGrabPoint.GetPosition(__this_00,this._l_5__15);
			if (1e-08 <= UVar56.z * UVar56.z + UVar56.x * UVar56.x + UVar56.y * UVar56.y) {
		code_r0x029cf258:
				bVar7 = false;
			}
			else {
				UVar58 = Wardraft_Interaction_HandGrabPoint.GetRotation(__this_00,this._l_5__15);
				pUVar27 = UnityEngine_Quaternion_TypeInfo.static_fields;
				fVar53 = (float)NEON_fminnm(ABS(UVar58.w * (pUVar27.identityQuaternion).w + UVar58.z * (pUVar27.identityQuaternion).z + UVar58.x * (pUVar27.identityQuaternion).x + UVar58.y * (pUVar27.identityQuaternion).y),0x3f800000);
				if ((fVar53 <= 0.999999) && (fVar53 = (float)func_0x05699b20(), 0.01 <= (fVar53 + fVar53) * 57.29578)) goto code_r0x029cf258;
				bVar7 = __this_00.keepControllerRotation == false;
			}
			pSVar21 = System_String.Concat(this._tag_5__17,": its grip has no hand offset (the hand is never moved to the item)");
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo);
			}
			Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(bVar7,pSVar21,pWVar32);
			pGVar28 = this._player_5__4;
			if (pGVar28 == null) goto code_r0x029cfbd8;
			bVar7 = this._l_5__15 != false;
			lVar3 = 0x5c;
			if (bVar7) {
				lVar3 = 0x50;
			}
			lVar1 = 0x60;
			if (bVar7) {
				lVar1 = 0x54;
			}
			lVar2 = 100;
			if (bVar7) {
				lVar2 = 0x58;
			}
			if (this._hand_5__16 == null) goto code_r0x029cfbd8;
			fVar53 = *(float *)((long)&pGVar28.klass + lVar2);
			fVar55 = *(float *)((long)&pGVar28.klass + lVar1);
			fVar54 = *(float *)((long)&pGVar28.klass + lVar3);
			pUVar14 = UnityEngine_Component.get_transform(this._hand_5__16);
			if (pUVar14 == null) goto code_r0x029cfbd8;
			UVar56 = UnityEngine_Transform.get_position(pUVar14);
			fVar47 = (this._emptySphere_5__21).x;
			fVar48 = (this._emptySphere_5__21).y;
			fVar49 = (this._emptySphere_5__21).z;
			fVar50 = (this._emptyCtrl_5__22).x;
			fVar51 = (this._emptyCtrl_5__22).y;
			fVar52 = (this._emptyCtrl_5__22).z;
			fVar47 = (fVar54 - UVar56.x) - (fVar47 - fVar50);
			fVar54 = (fVar55 - UVar56.y) - (fVar48 - fVar51);
			fVar53 = (fVar53 - UVar56.z) - (fVar49 - fVar52);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar21 = this._tag_5__17;
			fVar53 = SQRT(fVar53 * fVar53 + fVar47 * fVar47 + fVar54 * fVar54) * 1000.0;
			fStack_a4 = fVar53;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			if (this._player_5__4 == null) goto code_r0x029cfbd8;
			fStack_a8 = this._player_5__4.minimumRaycastDistance * 100.0;
			pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pSVar21 = System_String.Format("{0}: locomotion hand sphere same as with an empty hand ({1:F3} mm off, radius {2:F0} cm unchanged)",pSVar21,pIVar15,pIVar16);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo);
			}
			Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(fVar53 < 0.1,pSVar21,pWVar32);
			if ((this._item_5__23 == null) || (pSVar18 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._item_5__23,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar18 == null)) goto code_r0x029cfbd8;
			uVar25 = (uint)pSVar18.Length;
			if ((int)uVar25 < 1) {
				fVar53 = 0.0;
				fVar54 = 0.0;
			}
			else {
				fVar54 = 0.0;
				fVar53 = 0.0;
				uVar45 = 0;
				do {
					if (uVar25 <= uVar45) goto code_r0x029cfbdc;
					__this_02 = pSVar18[(int)uVar45];
					if (__this_02 == null) goto code_r0x029cfbd8;
					bVar7 = UnityEngine_Collider.get_enabled(__this_02);
					uVar5 = this._locoMask_5__6;
					pUVar19 = UnityEngine_Component.get_gameObject(__this_02);
					if (pUVar19 == null) goto code_r0x029cfbd8;
					fVar53 = (float)((int)fVar53 + (uint)bVar7);
					uVar8 = UnityEngine_GameObject.get_layer(pUVar19);
					uVar25 = (uint)pSVar18.Length;
					uVar45 = uVar45 + 1;
					fVar54 = (float)((int)fVar54 + (uVar5 >> (ulong)(uVar8 & 0x1f) & 1));
				} while ((int)uVar45 < (int)uVar25);
			}
			if (fVar53 == 0.0 && fVar54 == 0.0) {
				if ((this._g_5__24 == null) || (__this_01 = this._g_5__24.body, __this_01 == null)) goto code_r0x029cfbd8;
				bVar7 = UnityEngine_Rigidbody.get_isKinematic(__this_01);
			}
			else {
				bVar7 = false;
			}
			pSVar21 = this._tag_5__17;
			fStack_a4 = fVar53;
			pIVar15 = func_0x02600b74(int_TypeInfo,&fStack_a4);
			fStack_a8 = fVar54;
			pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			pSVar21 = System_String.Format("{0}: while held no collider is on ({1}), none on a locomotion layer ({2}), body kinematic",pSVar21,pIVar15,pIVar16);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo);
			}
			Wardraft_Dev_HeldItemHandSelfTest.<Test>g__Check_17_0(bVar7,pSVar21,pWVar32);
			pSVar22 = Wardraft_Dev_HeldItemHandSelfTest.HeldProp;
			if (pSVar22 == null) goto code_r0x029cfbd8;
			System_Reflection_PropertyInfo.SetValue(pSVar22,this._hand_5__16,null);
			pUVar35 = this._item_5__23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar35);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar9 = 6;
			goto code_r0x029cf900;
		case 6:
			this.__1__state = -1;
			this._hand_5__16 = 0x0;
			func_0x026009b8(&this._hand_5__16,0);
			this._tag_5__17 = 0x0;
			func_0x026009b8(&this._tag_5__17,0);
			this._bone_5__18 = 0x0;
			func_0x026009b8(&this._bone_5__18,0);
			this._item_5__23 = 0x0;
			*(undefined8 *)&(this._emptyBone_5__19).z = 0;
			(this._emptyBone_5__19).x = 0.0;
			(this._emptyBone_5__19).y = 0.0;
			*(undefined8 *)&(this._emptyBoneRot_5__20).w = 0;
			(this._emptyBoneRot_5__20).y = 0.0;
			(this._emptyBoneRot_5__20).z = 0.0;
			(this._emptyCtrl_5__22).x = 0.0;
			(this._emptyCtrl_5__22).y = 0.0;
			(this._emptySphere_5__21).y = 0.0;
			(this._emptySphere_5__21).z = 0.0;
			(this._emptyCtrl_5__22).z = 0.0;
			func_0x026009b8(&this._item_5__23,0);
			this._g_5__24 = 0x0;
			func_0x026009b8(&this._g_5__24,0);
			uVar25 = this.__7__wrap13 + 1;
			this.__7__wrap13 = uVar25;
			goto code_r0x029cf9b0;
		default:
			return false;
		}
		pUVar23 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
		UnityEngine_WaitForFixedUpdate.ctor(pUVar23);
		this.__2__current = pUVar23;
		func_0x026009b8(&this.__2__current,pUVar23);
		iVar9 = 4;
		code_r0x029cf900:
		this.__1__state = iVar9;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HeldItemHandSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HeldItemHandSelfTest : MonoBehaviour // TypeDefIndex: 1080
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly string[] Items; // 0x10
	public static readonly string[] Required; // 0x18
	private static readonly PropertyInfo HeldProp; // 0x20
	private static readonly FieldInfo RigField; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeldItemHandSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HeldItemHandSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeldItemHandSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HeldItemHandSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeldItemHandSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeldItemHandSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeldItemHandSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeldItemHandSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HeldItemHandSelfTest._Running_k__BackingField == false)
		{
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_HeldItemHandSelfTest.Test(0x1,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(HeldItemHandSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HeldItemHandSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	private static void Finish(StringBuilder report, int fails, NetworkDemoDriver demo, bool demoWas)
	{
		bool bVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_HeldItemHandSelfTest_c *pWVar3;
		int iStack_34;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(demo,null);
		if (bVar1) {
			if (demo == null) goto LAB_029cdfb8;
			UnityEngine_Behaviour.set_enabled(demo,demoWas);
		}
		pSVar2 = "ALL PASSED";
		if (fails != 0) {
			iStack_34 = fails;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (report != null) {
			System_Text_StringBuilder.AppendLine(report,pSVar2);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HeldItemHandSelfTest._Failures_k__BackingField = fails;
			pSVar2 =  (*(report.klass.vtable)._3_ToString.methodPtr) (report,(report.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HeldItemHandSelfTest._LastReport_k__BackingField = pSVar2;
			func_0x026009b8(Wardraft_Dev_HeldItemHandSelfTest_TypeInfo.static_fields,pSVar2);
			if ((Wardraft_Dev_HeldItemHandSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Dev_HeldItemHandSelfTest_TypeInfo;
			Wardraft_Dev_HeldItemHandSelfTest._Running_k__BackingField = false;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Dev_HeldItemHandSelfTest_TypeInfo;
			}
			pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
			return;
		}
		LAB_029cdfb8:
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
		Wardraft_Dev_HeldItemHandSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HeldItemHandSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HeldItemHandSelfTest_TypeInfo.static_fields;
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
	internal static void <Test>g__Check|17_0(bool ok, string what, ref HeldItemHandSelfTest.<>c__DisplayClass17_0 )
	{
		System_String_o *value;
		System_String_o **ppSVar1;
		System_Text_StringBuilder_o *this;

		this = *param_3;
		if ((param_1 & 1) == 0) {
			ppSVar1 = &"  info  ";
			if (*(char *)(param_3 + 1) != '\0') {
				ppSVar1 = &"  FAIL  ";
			}
		}
		else {
			ppSVar1 = &"  PASS  ";
		}
		value = System_String.Concat(*ppSVar1,param_2);
		System_Text_StringBuilder.AppendLine(this,value);
		if ((*(byte *)(param_3 + 1) & (param_1 ^ 0xff) & 1) != 0) {
			*(int *)((long)param_3 + 0xc) = *(int *)((long)param_3 + 0xc) + 1;
		}
		return;
	}
}

