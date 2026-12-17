// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class RuntimeHandGapTest.<Test>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1413
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string[] keys; // 0x20
	private StringBuilder <sb>5__2; // 0x28
	private ItemNetwork <net>5__3; // 0x30
	private HandGrabber <left>5__4; // 0x38
	private HandGrabber <right>5__5; // 0x40
	private PlayerModelRig <rig>5__6; // 0x48
	private SkinnedMeshRenderer <skin>5__7; // 0x50
	private string[] <>7__wrap7; // 0x58
	private int <>7__wrap8; // 0x60
	private string <key>5__10; // 0x68
	private bool[] <>7__wrap10; // 0x70
	private int <>7__wrap11; // 0x78
	private bool <leftMain>5__13; // 0x7C
	private HandGrabber <main>5__14; // 0x80
	private HandGrabber <other>5__15; // 0x88
	private NetworkedGrabbable <g>5__16; // 0x90
	private Gun <gun>5__17; // 0x98
	private Transform <sp>5__18; // 0xA0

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
		byte bVar3;
		long lVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Vector2_o UVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		UnityEngine_Object_o *pUVar10;
		Wardraft_Interaction_HandGrabPoint_o *pWVar11;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		UnityEngine_Component_o *__this_01;
		Wardraft_Player_PlayerModelRig_o *pWVar12;
		System_Object_array *pSVar13;
		UnityEngine_Mesh_o *pUVar14;
		long lVar15;
		undefined8 uVar16;
		System_Text_StringBuilder_o *pSVar17;
		System_String_o *pSVar18;
		UnityEngine_Transform_o *pUVar19;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar20;
		UnityEngine_Transform_o *pUVar21;
		Il2CppObject *pIVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *method_00;
		MethodInfo *in_x7;
		uint uVar23;
		Wardraft_Network_Items_NetworkedGun_o *pWVar24;
		ulong uVar25;
		Wardraft_Interaction_HandGrabber_o *pWVar26;
		UnityEngine_Vector3_StaticFields *pUVar27;
		System_Boolean_array *pSVar28;
		System_String_array *pSVar29;
		Wardraft_Weapons_Gun_o **ppWVar30;
		UnityEngine_Transform_o **ppUVar31;
		Wardraft_Player_PlayerModelRig_o **ppWVar32;
		Wardraft_Interaction_Grabbable_o *pWVar33;
		Wardraft_Interaction_HandGrabber_o **ppWVar34;
		UnityEngine_SkinnedMeshRenderer_o **ppUVar35;
		Wardraft_Interaction_HandGrabber_o **ppWVar36;
		Wardraft_Weapons_Gun_o *pWVar37;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar38;
		UnityEngine_SkinnedMeshRenderer_o *pUVar39;
		ulong uVar40;
		float fVar41;
		float fVar42;
		undefined8 in_d1;
		undefined4 uVar43;
		undefined8 in_d2;
		undefined4 uVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar52;
		undefined1 auStack_140 [12];
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		undefined1 auStack_128 [12];
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_e0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_c8;
		undefined8 uStack_b0;
		undefined7 uStack_a8;
		undefined1 uStack_a1;
		undefined7 uStack_a0;
		long lStack_98;

		lVar4 = tpidr_el0;
		lStack_98 = *(long *)(lVar4 + 0x28);
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_RuntimeHandGapTest._Running_k__BackingField = true;
			pSVar17 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar17,"=== runtime hand gap (rendered skin vs gun) ===\n");
			this._sb_5__2 = pSVar17;
			func_0x026009b8(&this._sb_5__2,pSVar17);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar10 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			bVar7 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar7) {
				if (pUVar10 == null) goto code_r0x02aef54c;
				UnityEngine_Behaviour.set_enabled(pUVar10,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar7 = true;
			this.__1__state = 1;
			goto LAB_02aef510;
		case 1:
			this.__1__state = -1;
			this._net_5__3 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__4,&this._right_5__5);
			if ((__this_00 != null) && (__this_01 =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<Transform>__), __this_01 != null)) {
				pWVar12 =  UnityEngine_Component.GetComponentInChildren<object>(__this_01,  Method_UnityEngine_Component_GetComponentInChildren<PlayerModelRig>__);
				ppWVar32 = &this._rig_5__6;
				*ppWVar32 = pWVar12;
				func_0x026009b8(ppWVar32,pWVar12);
				pWVar12 = *ppWVar32;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar12,null);
				if (bVar7) {
					pWVar12 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
					*ppWVar32 = pWVar12;
					func_0x026009b8(ppWVar32,pWVar12);
				}
				ppUVar35 = &this._skin_5__7;
				*ppUVar35 = 0x0;
				func_0x026009b8(ppUVar35,0);
				if (this._rig_5__6 != null) {
					pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(this._rig_5__6,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__);
					uVar44 = (undefined4)((ulong)in_d2 >> 0x20);
					uVar43 = (undefined4)((ulong)in_d1 >> 0x20);
					if (pSVar13 != null) {
						if (0 < (int)pSVar13.Length) {
							uVar40 = 0;
							uVar25 = pSVar13.Length & 0xffffffff;
							do {
								if (uVar25 <= uVar40) goto code_r0x02aef550;
								pUVar39 = pSVar13[uVar40];
								pUVar10 = *ppUVar35;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Equality(pUVar10,null);
								if (bVar7) {
		code_r0x02aee96c:
									*ppUVar35 = pUVar39;
									func_0x026009b8(ppUVar35,pUVar39);
								}
								else {
									if ((pUVar39 == null) || (pUVar14 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar39), pUVar14 == null)) goto code_r0x02aef54c;
									iVar8 = UnityEngine_Mesh.get_vertexCount(pUVar14);
									if ((*ppUVar35 == null) || (pUVar14 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(*ppUVar35), pUVar14 == null)) goto code_r0x02aef54c;
									iVar9 = UnityEngine_Mesh.get_vertexCount(pUVar14);
									if (iVar9 < iVar8) goto code_r0x02aee96c;
								}
								uVar44 = (undefined4)((ulong)in_d2 >> 0x20);
								uVar43 = (undefined4)((ulong)in_d1 >> 0x20);
								uVar23 = (uint)pSVar13.Length;
								uVar25 = (ulong)uVar23;
								uVar40 = uVar40 + 1;
							} while ((long)uVar40 < (long)(int)uVar23);
						}
						pSVar17 = this._sb_5__2;
						pSVar13 = func_0x02600adc(object___TypeInfo,4);
						if ((this._rig_5__6 != null) && (pSVar18 = UnityEngine_Object.get_name(this._rig_5__6), pSVar13 != null)) {
							if ((pSVar18 != null) && (lVar15 = func_0x02600b70(pSVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) {
		code_r0x02aeed80:
								uVar16 = func_0x02600cac();
								FUN_02600b5c(uVar16,0);
							}
							if ((int)pSVar13.Length == 0) goto code_r0x02aef550;
							pSVar13[0] = pSVar18;
							func_0x026009b8(pSVar13.m_Items,pSVar18);
							if (*ppUVar35 != null) {
								pSVar18 = UnityEngine_Object.get_name(*ppUVar35);
								if ((pSVar18 != null) && (lVar15 = func_0x02600b70(pSVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02aeed80;
								if ((uint)pSVar13.Length < 2) goto code_r0x02aef550;
								pSVar13[1] = pSVar18;
								func_0x026009b8(pSVar13.m_Items + 1,pSVar18);
								if ((*ppUVar35 != null) && (pUVar14 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(*ppUVar35), pUVar14 != null)) {
									iVar8 = UnityEngine_Mesh.get_vertexCount(pUVar14);
									SStack_e0._0_4_ = iVar8;
									pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_e0);
									if ((pIVar22 != null) && (lVar15 = func_0x02600b70(pIVar22,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02aeed80;
									if ((uint)pSVar13.Length < 3) goto code_r0x02aef550;
									pSVar13[2] = pIVar22;
									func_0x026009b8(pSVar13.m_Items + 2,pIVar22);
									if ((*ppWVar32 != null) && (pUVar19 = UnityEngine_Component.get_transform(*ppWVar32), pUVar19 != null)) {
										UVar51 = UnityEngine_Transform.get_lossyScale(pUVar19);
										auStack_128._0_4_ = UVar51.x;
										pIVar22 =  func_0x02600b74(auStack_128._0_4_,CONCAT44(uVar43,UVar51.y), CONCAT44(uVar44,UVar51.z),float_TypeInfo,auStack_128);
										if ((pIVar22 != null) && (lVar15 = func_0x02600b70(pIVar22,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02aeed80;
										if ((uint)pSVar13.Length < 4) goto code_r0x02aef550;
										pSVar13[3] = pIVar22;
										func_0x026009b8(pSVar13.m_Items + 3,pIVar22);
										pSVar18 = System_String.Format("rig {0}, skin {1} ({2} verts), model scale {3:F3}",pSVar13);
										if (pSVar17 != null) {
											System_Text_StringBuilder.AppendLine(pSVar17,pSVar18);
											this.__7__wrap7 = this.keys;
											func_0x026009b8(&this.__7__wrap7);
											uVar23 = 0;
											this.__7__wrap8 = 0;
											while( true ) {
												pSVar29 = this.__7__wrap7;
												if (pSVar29 == null) break;
												uVar2 = (uint)pSVar29.Length;
												if ((int)uVar2 <= (int)uVar23) {
													this.__7__wrap7 = 0x0;
													func_0x026009b8(&this.__7__wrap7,0);
													pWVar26 = this._left_5__4;
													SStack_e0.hasValue = false;
													SStack_e0._1_3_ = 0;
													SStack_e0.value.grip = 0.0;
													SStack_e0.value.trigger = 0.0;
													SStack_e0.value.primary = false;
													SStack_e0.value.secondary = false;
													SStack_e0.value._10_2_ = 0;
													SStack_e0.value.stick.x = 0.0;
													SStack_e0.value.stick.y = 0.0;
													if (pWVar26 != null) {
														(pWVar26._Simulated_k__BackingField).value.stick.x = 0.0;
														(pWVar26._Simulated_k__BackingField).value.stick.y = 0.0;
														(pWVar26._Simulated_k__BackingField).value.trigger = 0.0;
														(pWVar26._Simulated_k__BackingField).value.primary = false;
														(pWVar26._Simulated_k__BackingField).value.secondary = false;
														*(undefined2 *)&(pWVar26._Simulated_k__BackingField).value.field_0xa = 0;
														(pWVar26._Simulated_k__BackingField).hasValue = false;
														*(undefined3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = 0;
														(pWVar26._Simulated_k__BackingField).value.grip = 0.0;
														pWVar26 = this._right_5__5;
														auStack_128._0_4_ = 0.0;
														auStack_128._4_4_ = 0.0;
														auStack_128._8_4_ = 0.0;
														fStack_11c = 0.0;
														fStack_118 = 0.0;
														fStack_114 = 0.0;
														if (pWVar26 != null) {
															(pWVar26._Simulated_k__BackingField).value.stick.x = 0.0;
															(pWVar26._Simulated_k__BackingField).value.stick.y = 0.0;
															(pWVar26._Simulated_k__BackingField).value.trigger = 0.0;
															(pWVar26._Simulated_k__BackingField).value.primary = false;
															(pWVar26._Simulated_k__BackingField).value.secondary = false;
															*(undefined2 *)&(pWVar26._Simulated_k__BackingField).value.field_0xa = 0;
															(pWVar26._Simulated_k__BackingField).hasValue = false;
															*(undefined3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = 0;
															(pWVar26._Simulated_k__BackingField).value.grip = 0.0;
															pSVar17 = this._sb_5__2;
															if (pSVar17 != null) {
																pSVar18 =  (*(pSVar17.klass.vtable)._3_ToString.methodPtr) (pSVar17,(pSVar17.klass.vtable)._3_ToString. method);
																if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo);
																}
																if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Dev_RuntimeHandGapTest. _LastReport_k__BackingField = pSVar18;
																func_0x026009b8(Wardraft_Dev_RuntimeHandGapTest_TypeInfo. static_fields,pSVar18);
																if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar18 = Wardraft_Dev_RuntimeHandGapTest. _LastReport_k__BackingField;
																if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																}
																UnityEngine_Debug.Log(pSVar18);
																if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo);
																}
																bVar7 = false;
																Wardraft_Dev_RuntimeHandGapTest. _Running_k__BackingField = false;
																goto LAB_02aef510;
															}
														}
													}
													break;
												}
												if (uVar2 <= uVar23) goto code_r0x02aef550;
												this._key_5__10 = pSVar29[(int)uVar23];
												func_0x026009b8();
												pSVar28 = func_0x02600adc(bool___TypeInfo,2);
												if (pSVar28 == null) break;
												if ((uint)pSVar28.Length < 2) goto code_r0x02aef550;
												pSVar28[1] = true;
												this.__7__wrap10 = pSVar28;
												func_0x026009b8(&this.__7__wrap10);
												uVar23 = 0;
												this.__7__wrap11 = 0;
		code_r0x02aeedec:
												pSVar28 = this.__7__wrap10;
												if (pSVar28 == null) break;
												uVar2 = (uint)pSVar28.Length;
												if ((int)uVar23 < (int)uVar2) {
													if (uVar2 <= uVar23) goto code_r0x02aef550;
													bVar7 = pSVar28[(int)uVar23];
													this._leftMain_5__13 = bVar7;
													lVar15 = 0x40;
													if (bVar7 != false) {
														lVar15 = 0x38;
													}
													ppWVar36 = &this._main_5__14;
													*ppWVar36 = *(Wardraft_Interaction_HandGrabber_o **) ((long)&this.klass + lVar15);
													func_0x026009b8(ppWVar36);
													lVar15 = 0x38;
													if (this._leftMain_5__13 != false) {
														lVar15 = 0x40;
													}
													ppWVar34 = &this._other_5__15;
													*ppWVar34 = *(Wardraft_Interaction_HandGrabber_o **) ((long)&this.klass + lVar15);
													func_0x026009b8(ppWVar34);
													pWVar26 = this._left_5__4;
													if (pWVar26 != null) {
														if (pWVar26._Held_k__BackingField != null) {
															Wardraft_Interaction_HandGrabber.DropHeld(pWVar26);
														}
														pWVar26 = this._right_5__5;
														if (pWVar26 != null) {
															if (pWVar26._Held_k__BackingField != null) {
																Wardraft_Interaction_HandGrabber.DropHeld(pWVar26);
															}
															if (this._main_5__14 != null) {
																__this_02 = this._net_5__3;
																pSVar18 = this._key_5__10;
																pUVar19 = UnityEngine_Component.get_transform(this._main_5__14);
																if (pUVar19 != null) {
																	UVar51 = UnityEngine_Transform.get_position(pUVar19);
																	if ((*ppWVar36 != null) && (pUVar19 = UnityEngine_Component.get_transform(*ppWVar36), pUVar19 != null)) {
																		UVar52 = UnityEngine_Transform.get_rotation(pUVar19);
																		SStack_e0.value.trigger = 0.0;
																		SStack_e0.value.primary = false;
																		SStack_e0.value.secondary = false;
																		SStack_e0.value._10_2_ = 0;
																		SStack_e0.value.stick.x = 0.0;
																		SStack_e0.value.stick.y = 0.0;
																		SStack_e0.hasValue = false;
																		SStack_e0._1_3_ = 0;
																		SStack_e0.value.grip = 0.0;
																		uStack_b0 = 0;
																		uStack_a8 = 0;
																		uStack_a1 = 0;
																		uStack_a0 = 0;
																		if (__this_02 != null) {
																			WStack_110.insertMag = 0x0;
																			WStack_110.holdStill = false;
																			WStack_110._1_3_ = 0;
																			WStack_110.tag = 0;
																			WStack_110.grabWith._1_7_ = 0;
																			WStack_110._25_8_ = 0;
																			WStack_110.exactPose = true;
																			WStack_110.chambered = false;
																			WStack_110._17_3_ = 0;
																			WStack_110.rounds = 0;
																			WStack_110.reserve._0_1_ = 0;
																			WStack_110._41_7_ = 0;
																			pWVar20 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_02,pSVar18,UVar51,UVar52,&WStack_110);
																			ppWVar38 = &this._g_5__16;
																			*ppWVar38 = pWVar20;
																			func_0x026009b8(ppWVar38,pWVar20);
																			if ((*ppWVar38 != null) && (this._main_5__14 != null)) {
																				Wardraft_Interaction_HandGrabber.ForceGrab(this._main_5__14,  (*ppWVar38)._Grabbable_k__BackingField);
																				pWVar26 = *ppWVar36;
																				auStack_128._0_4_ = 0.0;
																				auStack_128._4_4_ = 0.0;
																				auStack_128._8_4_ = 0.0;
																				fStack_11c = 0.0;
																				fStack_118 = 0.0;
																				fStack_114 = 0.0;
																				auStack_140._0_4_ = 1.0;
																				fStack_134 = 0.0;
																				fStack_130 = 0.0;
																				auStack_140._4_4_ = 0.0;
																				auStack_140._8_4_ = 0.0;
																				System_Nullable<HandGrabber_SimulatedInput>.ctor( auStack_128, auStack_140,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																				if (pWVar26 != null) {
																					UVar6.y = fStack_114;
																					UVar6.x = fStack_118;
																					(pWVar26._Simulated_k__BackingField).value.stick = UVar6;
																					(pWVar26._Simulated_k__BackingField).value.trigger = (float)auStack_128._8_4_;
																					(pWVar26._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_11c,0);
																					(pWVar26._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_11c >> 8);
																					*(short *)&(pWVar26._Simulated_k__BackingField).value. field_0xa = (short)((uint)fStack_11c >> 0x10);
																					(pWVar26._Simulated_k__BackingField).hasValue = (bool)(char)auStack_128._0_4_;
																					*(int3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = SUB43(auStack_128._0_4_,1);
																					(pWVar26._Simulated_k__BackingField).value.grip = (float)auStack_128._4_4_;
																					pWVar26 = *ppWVar34;
																					auStack_140._0_4_ = 0.0;
																					auStack_140._4_4_ = 0.0;
																					auStack_140._8_4_ = 0.0;
																					fStack_134 = 0.0;
																					fStack_130 = 0.0;
																					fStack_12c = 0.0;
																					WStack_c8.grip = 0.0;
																					WStack_c8.trigger = 0.0;
																					WStack_c8.primary = false;
																					WStack_c8.secondary = false;
																					WStack_c8._10_2_ = 0;
																					WStack_c8.stick.x = 0.0;
																					WStack_c8.stick.y = 0.0;
																					method_00 = Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__;
																					System_Nullable<HandGrabber_SimulatedInput>.ctor( auStack_140,&WStack_c8, 

																										Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
																					if (pWVar26 != null) {
																						UVar5.y = fStack_12c;
																						UVar5.x = fStack_130;
																						(pWVar26._Simulated_k__BackingField).value.stick = UVar5;
																						(pWVar26._Simulated_k__BackingField).value.trigger = (float)auStack_140._8_4_;
																						(pWVar26._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_134,0);
																						(pWVar26._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_134 >> 8);
																						*(short *)&(pWVar26._Simulated_k__BackingField).value. field_0xa = (short)((uint)fStack_134 >> 0x10);
																						(pWVar26._Simulated_k__BackingField).hasValue = (bool)(char)auStack_140._0_4_;
																						*(int3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = SUB43(auStack_140._0_4_,1);
																						(pWVar26._Simulated_k__BackingField).value.grip = (float)auStack_140._4_4_;
																						pUVar19 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, __,method_00);
																						if (pUVar19 != null) {
																							UVar51 = UnityEngine_Transform.get_forward(pUVar19);
																							fVar47 = UVar51.z;
																							fVar46 = UVar51.y;
																							fVar45 = UVar51.x;
																							pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
																							fVar50 = (pUVar27.upVector).x;
																							fVar49 = (pUVar27.upVector).y;
																							fVar48 = (pUVar27.upVector).z;
																							fVar41 = fVar48 * fVar48 + fVar50 * fVar50 + fVar49 * fVar49;
																							if (UnityEngine_Mathf.Epsilon <= fVar41) {
																								fVar42 = fVar47 * fVar48 + fVar45 * fVar50 + fVar46 * fVar49;
																								fVar45 = fVar45 - (fVar50 * fVar42) / fVar41;
																								fVar46 = fVar46 - (fVar49 * fVar42) / fVar41;
																								fVar47 = fVar47 - (fVar48 * fVar42) / fVar41;
																							}
																							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c();
																							}
																							fVar48 = SQRT(fVar47 * fVar47 + fVar45 * fVar45 + fVar46 * fVar46);
																							if (fVar48 <= 1e-05) {
																								pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
																								fVar45 = (pUVar27.zeroVector).x;
																								fVar46 = (pUVar27.zeroVector).y;
																								fVar47 = (pUVar27.zeroVector).z;
																							}
																							else {
																								fVar45 = fVar45 / fVar48;
																								fVar46 = fVar46 / fVar48;
																								fVar47 = fVar47 / fVar48;
																							}
																							if (*ppWVar36 != null) {
																								pUVar21 = UnityEngine_Component.get_transform( *ppWVar36);
																								UVar51 = UnityEngine_Transform.get_position(pUVar19);
																								if (pUVar21 != null) {
																									pUVar27 = UnityEngine_Vector3_TypeInfo. static_fields;
																									value.z = (fVar47 * 0.35 + UVar51.z) - (pUVar27.upVector).z * 0.25;
																									value.y = (fVar46 * 0.35 + UVar51.y) - (pUVar27.upVector).y * 0.25;
																									value.x = (fVar45 * 0.35 + UVar51.x) - (pUVar27.upVector).x * 0.25;
																									UnityEngine_Transform.set_position(pUVar21,value);
																									if (*ppWVar36 != null) {
																										pUVar21 = UnityEngine_Component.get_transform( *ppWVar36);
																										UVar51.y = fVar46;
																										UVar51.x = fVar45;
																										UVar51.z = fVar47;
																										UVar52 = UnityEngine_Quaternion.LookRotation(UVar51, UnityEngine_Vector3. upVector);
																										if (pUVar21 != null) {
																											UnityEngine_Transform.set_rotation(pUVar21,UVar52);
																											if (*ppWVar34 != null) {
																												pUVar21 = UnityEngine_Component.get_transform(*ppWVar34);
																												UVar51 = UnityEngine_Transform.get_position(pUVar19);
																												if (cRam0000000005e09137 == '\0') {
																													func_0x02600a0c(& UnityEngine_Vector3_TypeInfo);
																										cRam0000000005e09137 = '\x01';
																										}
																										if (pUVar21 != null) {
																											pUVar27 = UnityEngine_Vector3_TypeInfo. static_fields;
																											value_00.z = UVar51.z - (pUVar27.upVector).z * 0.9;
																											value_00.y = UVar51.y - (pUVar27.upVector).y * 0.9;
																											value_00.x = UVar51.x - (pUVar27.upVector).x * 0.9;
																											UnityEngine_Transform.set_position(pUVar21,value_00);
																											pIVar22 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																										UnityEngine_WaitForSeconds.ctor(pIVar22,0.5);
																										this.__2__current = pIVar22;
																										func_0x026009b8(&this.__2__current,pIVar22);
																										iVar8 = 2;
																										goto code_r0x02aef508;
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
												}
												this.__7__wrap10 = 0x0;
												func_0x026009b8(&this.__7__wrap10,0);
												this._key_5__10 = 0x0;
												func_0x026009b8(&this._key_5__10,0);
												uVar23 = this.__7__wrap8 + 1;
												this.__7__wrap8 = uVar23;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02aef54c;
		case 2:
			this.__1__state = -1;
			if ((this._g_5__16 == null) || (pWVar24 = this._g_5__16._Gun_k__BackingField, pWVar24 == null)) goto code_r0x02aef54c;
			ppWVar30 = &this._gun_5__17;
			*ppWVar30 = pWVar24.gun;
			func_0x026009b8(ppWVar30);
			if ((this._g_5__16 == null) || ((pWVar33 = this._g_5__16._Grabbable_k__BackingField, pWVar33 == 0x0 || (pUVar19 = pWVar33.snapPoint, pUVar19 == null)))) goto code_r0x02aef54c;
			pSVar17 = this._sb_5__2;
			pSVar18 = this._key_5__10;
			pWVar37 = *ppWVar30;
			pWVar12 = this._rig_5__6;
			pUVar39 = this._skin_5__7;
			bVar7 = this._leftMain_5__13;
			pWVar11 =  UnityEngine_Component.GetComponent<object>(pUVar19,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
			if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo);
			}
			pSVar18 = Wardraft_Dev_RuntimeHandGapTest.Measure(pSVar18,"firing grip",pWVar37,pWVar12,pUVar39,bVar7 != false, pWVar11,in_x7);
			if (pSVar17 == null) goto code_r0x02aef54c;
			System_Text_StringBuilder.AppendLine(pSVar17,pSVar18);
			if ((*ppWVar30 == null) || (pUVar19 = UnityEngine_Component.get_transform(*ppWVar30), pUVar19 == null)) goto code_r0x02aef54c;
			pUVar19 = UnityEngine_Transform.Find(pUVar19,"Slide/SlideGrabPoint");
			ppUVar31 = &this._sp_5__18;
			*ppUVar31 = pUVar19;
			func_0x026009b8(ppUVar31,pUVar19);
			pUVar19 = *ppUVar31;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (!bVar7) goto code_r0x02aeec64;
			if (this._other_5__15 == null) goto code_r0x02aef54c;
			pUVar19 = UnityEngine_Component.get_transform(this._other_5__15);
			if (*ppUVar31 == null) goto code_r0x02aef54c;
			UVar51 = UnityEngine_Transform.get_position(*ppUVar31);
			if ((*ppUVar31 == null) || (UVar52 = UnityEngine_Transform.get_rotation(*ppUVar31), pUVar19 == null)) goto code_r0x02aef54c;
			UnityEngine_Transform.SetPositionAndRotation(pUVar19,UVar51,UVar52);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 3;
			break;
		case 3:
			pWVar26 = this._other_5__15;
			this.__1__state = -1;
			SStack_e0.hasValue = false;
			SStack_e0._1_3_ = 0;
			SStack_e0.value.grip = 0.0;
			SStack_e0.value.trigger = 0.0;
			SStack_e0.value.primary = false;
			SStack_e0.value.secondary = false;
			SStack_e0.value._10_2_ = 0;
			SStack_e0.value.stick.x = 0.0;
			SStack_e0.value.stick.y = 0.0;
			auStack_128._0_4_ = 1.0;
			fStack_11c = 0.0;
			fStack_118 = 0.0;
			auStack_128._4_4_ = 0.0;
			auStack_128._8_4_ = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_e0,auStack_128, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar26 == null) goto code_r0x02aef54c;
			(pWVar26._Simulated_k__BackingField).value.stick = SStack_e0.value.stick;
			(pWVar26._Simulated_k__BackingField).value.trigger = SStack_e0.value.trigger;
			(pWVar26._Simulated_k__BackingField).value.primary = SStack_e0.value.primary;
			(pWVar26._Simulated_k__BackingField).value.secondary = SStack_e0.value.secondary;
			*(undefined2 *)&(pWVar26._Simulated_k__BackingField).value.field_0xa = SStack_e0.value._10_2_;
			(pWVar26._Simulated_k__BackingField).hasValue = SStack_e0.hasValue;
			*(undefined3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = SStack_e0._1_3_;
			(pWVar26._Simulated_k__BackingField).value.grip = SStack_e0.value.grip;
			pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar22,0.4);
			this.__2__current = pIVar22;
			func_0x026009b8(&this.__2__current,pIVar22);
			iVar8 = 4;
			break;
		case 4:
			this.__1__state = -1;
			if (this._other_5__15 == null) goto code_r0x02aef54c;
			pUVar10 = this._other_5__15._Held_k__BackingField;
			pSVar18 = "nothing";
			if (pUVar10 != null) {
				bVar3 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
				if ((bVar3 <= (pUVar10.klass._2).naturalAligment) && ((pUVar10.klass._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Component_TypeInfo)) {
					pSVar18 = UnityEngine_Object.get_name(pUVar10);
				}
			}
			pSVar17 = this._sb_5__2;
			pSVar29 = func_0x02600adc(string___TypeInfo,5);
			if (pSVar29 == null) goto code_r0x02aef54c;
			if ((int)pSVar29.Length == 0) {
		code_r0x02aef550:
				ThrowIndexOutOfRangeException();
			}
			pSVar29[0] = "  (";
			func_0x026009b8(pSVar29.m_Items);
			ppSVar1 = &"L";
			if (this._leftMain_5__13 != false) {
				ppSVar1 = &"R";
			}
			if ((uint)pSVar29.Length < 2) goto code_r0x02aef550;
			pSVar29[1] = *ppSVar1;
			func_0x026009b8(pSVar29.m_Items + 1);
			if ((uint)pSVar29.Length < 3) goto code_r0x02aef550;
			pSVar29[2] = " hand grabbed: ";
			func_0x026009b8(pSVar29.m_Items + 2);
			if ((uint)pSVar29.Length < 4) goto code_r0x02aef550;
			pSVar29[3] = pSVar18;
			func_0x026009b8(pSVar29.m_Items + 3,pSVar18);
			if ((uint)pSVar29.Length < 5) goto code_r0x02aef550;
			pSVar29[4] = ")";
			func_0x026009b8();
			pSVar18 = System_String.Concat(pSVar29);
			if (pSVar17 == null) goto code_r0x02aef54c;
			System_Text_StringBuilder.AppendLine(pSVar17,pSVar18);
			if (this._sp_5__18 == null) goto code_r0x02aef54c;
			pSVar17 = this._sb_5__2;
			pSVar18 = this._key_5__10;
			pWVar37 = this._gun_5__17;
			pWVar12 = this._rig_5__6;
			pUVar39 = this._skin_5__7;
			bVar7 = this._leftMain_5__13;
			pWVar11 =  UnityEngine_Component.GetComponent<object>(this._sp_5__18,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
			if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo);
			}
			pSVar18 = Wardraft_Dev_RuntimeHandGapTest.Measure(pSVar18,"racking",pWVar37,pWVar12,pUVar39,bVar7 == false, pWVar11,in_x7);
			if (pSVar17 == null) goto code_r0x02aef54c;
			System_Text_StringBuilder.AppendLine(pSVar17,pSVar18);
			pWVar26 = this._other_5__15;
			SStack_e0.hasValue = false;
			SStack_e0._1_3_ = 0;
			SStack_e0.value.grip = 0.0;
			SStack_e0.value.trigger = 0.0;
			SStack_e0.value.primary = false;
			SStack_e0.value.secondary = false;
			SStack_e0.value._10_2_ = 0;
			SStack_e0.value.stick.x = 0.0;
			SStack_e0.value.stick.y = 0.0;
			auStack_128._0_4_ = 0.0;
			auStack_128._4_4_ = 0.0;
			auStack_128._8_4_ = 0.0;
			fStack_11c = 0.0;
			fStack_118 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_e0,auStack_128, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar26 == null) goto code_r0x02aef54c;
			(pWVar26._Simulated_k__BackingField).value.stick = SStack_e0.value.stick;
			(pWVar26._Simulated_k__BackingField).value.trigger = SStack_e0.value.trigger;
			(pWVar26._Simulated_k__BackingField).value.primary = SStack_e0.value.primary;
			(pWVar26._Simulated_k__BackingField).value.secondary = SStack_e0.value.secondary;
			*(undefined2 *)&(pWVar26._Simulated_k__BackingField).value.field_0xa = SStack_e0.value._10_2_;
			(pWVar26._Simulated_k__BackingField).hasValue = SStack_e0.hasValue;
			*(undefined3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = SStack_e0._1_3_;
			(pWVar26._Simulated_k__BackingField).value.grip = SStack_e0.value.grip;
			pIVar22 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar22,0.2);
			this.__2__current = pIVar22;
			func_0x026009b8(&this.__2__current,pIVar22);
			iVar8 = 5;
			break;
		case 5:
			this.__1__state = -1;
		code_r0x02aeec64:
			pWVar26 = this._main_5__14;
			SStack_e0.hasValue = false;
			SStack_e0._1_3_ = 0;
			SStack_e0.value.grip = 0.0;
			SStack_e0.value.trigger = 0.0;
			SStack_e0.value.primary = false;
			SStack_e0.value.secondary = false;
			SStack_e0.value._10_2_ = 0;
			SStack_e0.value.stick.x = 0.0;
			SStack_e0.value.stick.y = 0.0;
			auStack_128._0_4_ = 0.0;
			auStack_128._4_4_ = 0.0;
			auStack_128._8_4_ = 0.0;
			fStack_11c = 0.0;
			fStack_118 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_e0,auStack_128, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar26 == null) {
		code_r0x02aef54c:
				ThrowNullReferenceException();
			}
			(pWVar26._Simulated_k__BackingField).value.stick = SStack_e0.value.stick;
			(pWVar26._Simulated_k__BackingField).value.trigger = SStack_e0.value.trigger;
			(pWVar26._Simulated_k__BackingField).value.primary = SStack_e0.value.primary;
			(pWVar26._Simulated_k__BackingField).value.secondary = SStack_e0.value.secondary;
			*(undefined2 *)&(pWVar26._Simulated_k__BackingField).value.field_0xa = SStack_e0.value._10_2_;
			(pWVar26._Simulated_k__BackingField).hasValue = SStack_e0.hasValue;
			*(undefined3 *)&(pWVar26._Simulated_k__BackingField).field_0x1 = SStack_e0._1_3_;
			(pWVar26._Simulated_k__BackingField).value.grip = SStack_e0.value.grip;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 6;
			break;
		case 6:
			pWVar26 = this._main_5__14;
			this.__1__state = -1;
			if (pWVar26 == null) goto code_r0x02aef54c;
			if (pWVar26._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar26);
			}
			pWVar20 = this._g_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar20,null);
			if (bVar7) {
				if (this._g_5__16 == null) goto code_r0x02aef54c;
				pWVar33 = this._g_5__16._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pWVar33,null);
				if (bVar7) {
					if (this._net_5__3 == null) goto code_r0x02aef54c;
					Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__3,this._g_5__16);
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 7;
			break;
		case 7:
			this.__1__state = -1;
			this._main_5__14 = 0x0;
			func_0x026009b8(&this._main_5__14,0);
			this._other_5__15 = 0x0;
			func_0x026009b8(&this._other_5__15,0);
			this._g_5__16 = 0x0;
			func_0x026009b8(&this._g_5__16,0);
			this._gun_5__17 = 0x0;
			func_0x026009b8(&this._gun_5__17,0);
			this._sp_5__18 = 0x0;
			func_0x026009b8(&this._sp_5__18,0);
			uVar23 = this.__7__wrap11 + 1;
			this.__7__wrap11 = uVar23;
			goto code_r0x02aeedec;
		default:
			bVar7 = false;
			goto LAB_02aef510;
		}
		code_r0x02aef508:
		this.__1__state = iVar8;
		bVar7 = true;
		LAB_02aef510:
		if (*(long *)(lVar4 + 0x28) == lStack_98) {
			return bVar7;
		}
		FUN_05699c00();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RuntimeHandGapTest_<Test>d__9_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class RuntimeHandGapTest : MonoBehaviour // TypeDefIndex: 1414
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RuntimeHandGapTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_RuntimeHandGapTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo,method);
		}
		Wardraft_Dev_RuntimeHandGapTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_RuntimeHandGapTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RuntimeHandGapTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo,method);
		}
		Wardraft_Dev_RuntimeHandGapTest._Running_k__BackingField = value;
		return;
	}

	public void Run(string[] keys)
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Dev_RuntimeHandGapTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_RuntimeHandGapTest.Test(Wardraft_Dev_RuntimeHandGapTest_TypeInfo, keys,method);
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

	[IteratorStateMachine(typeof(RuntimeHandGapTest.<Test>d__9))]
	private IEnumerator Test(string[] keys)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RuntimeHandGapTest_<Test>d__9_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = keys;
		func_0x026009b8(&__this_00[1].monitor,keys);
		return __this_00;
	}

	private static string Measure(string key, string what, Gun gun, PlayerModelRig rig, SkinnedMeshRenderer skin, bool left, HandGrabPoint hp)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		ushort uVar3;
		float fVar4;
		bool bVar5;
		Wardraft_Player_FingerCurl_o *pWVar6;
		Wardraft_Player_ArmIK_o *pWVar7;
		UnityEngine_Object_o *obj;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Collections_Generic_List_ValueTuple_Vector3__Vector3__int___o *this;
		long *plVar10;
		System_Array_o *array;
		UnityEngine_GameObject_o *item;
		Wardraft_Dev_HandPoseFit_o *__this_00;
		VirtualInvokeData *pVVar11;
		System_Object_array *args;
		Wardraft_Dev_RuntimeHandGapTest_c *method_00;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		undefined8 uVar14;
		MethodInfo *pMVar15;
		UnityEngine_Transform_array *pUVar16;
		long lVar17;
		ulong uVar18;
		Wardraft_Dev_HandPoseFit_c *pWVar19;
		uint uVar20;
		long lVar21;
		int *piVar22;
		long lVar23;
		ulong uVar24;
		System_String_o *pSVar25;
		UnityEngine_Transform_o *__this_01;
		uint uVar26;
		uint uVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o UVar42;
		float fStack_1d4;
		System_Collections_Generic_List_T__o *pSStack_1c0;
		float fStack_1b8;
		float fStack_1b4;
		float fStack_1b0;
		float fStack_1ac;
		float fStack_1a8;
		System_Collections_Generic_List_T__o *pSStack_1a0;
		float fStack_198;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		UnityEngine_Matrix4x4_o UStack_180;
		undefined1 auStack_140 [16];
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		undefined8 uStack_120;
		undefined8 uStack_118;
		UnityEngine_Quaternion_o UStack_110;
		System_Collections_Generic_List_T__o *pSStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		System_Collections_Generic_List_T__o *pSStack_c0;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		undefined8 uStack_ac;

		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		UStack_110.z = 0.0;
		UStack_110.w = 0.0;
		uStack_d8._0_4_ = 0.0;
		uStack_d8._4_4_ = 0.0;
		uStack_e0._0_4_ = 0.0;
		uStack_e0._4_4_ = 0.0;
		uStack_c8._0_4_ = 0.0;
		uStack_c8._4_4_ = 0.0;
		uStack_d0._0_4_ = 0.0;
		uStack_d0._4_4_ = 0.0;
		uStack_f8._0_4_ = 0.0;
		uStack_f8._4_4_ = 0.0;
		pSStack_100 = 0x0;
		uStack_e8._0_4_ = 0.0;
		uStack_e8._4_4_ = 0.0;
		uStack_f0._0_4_ = 0.0;
		uStack_f0._4_4_ = 0.0;
		fStack_128 = 0.0;
		fStack_124 = 0.0;
		fStack_130 = 0.0;
		fStack_12c = 0.0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_4_ = 0.0;
		uStack_120._0_4_ = 0.0;
		uStack_120._4_4_ = 0.0;
		auStack_140._8_4_ = 0;
		auStack_140._12_4_ = 0;
		auStack_140._0_8_ = 0x0;
		if (rig != null) {
			pWVar6 = Wardraft_Player_PlayerModelRig.Fingers(rig,left);
			pWVar7 = Wardraft_Player_PlayerModelRig.Arm(rig,left);
			if (pWVar7 != null) {
				__this_01 = pWVar7.hand;
				obj = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(obj);
				if ((skin != null) && (UnityEngine_SkinnedMeshRenderer.BakeMesh(skin,obj,true), obj != null)) {
					pUVar8 = UnityEngine_Mesh.get_vertices(obj);
					pUVar9 = UnityEngine_Component.get_transform(skin);
					if (pUVar9 != null) {
						UnityEngine_Transform.get_localToWorldMatrix(&UStack_180,pUVar9);
						uStack_f8._4_4_ = UStack_180.m30;
						uStack_f8._0_4_ = UStack_180.m20;
						uStack_e8._4_4_ = UStack_180.m31;
						uStack_e8._0_4_ = UStack_180.m21;
						uStack_f0._4_4_ = UStack_180.m11;
						uStack_f0._0_4_ = UStack_180.m01;
						pSStack_100 = UStack_180._0_8_;
						uStack_d8._0_4_ = UStack_180.m22;
						uStack_d8._4_4_ = UStack_180.m32;
						uStack_e0._0_4_ = UStack_180.m02;
						uStack_e0._4_4_ = UStack_180.m12;
						uStack_c8._0_4_ = UStack_180.m23;
						uStack_c8._4_4_ = UStack_180.m33;
						uStack_d0._0_4_ = UStack_180.m03;
						uStack_d0._4_4_ = UStack_180.m13;
						if (__this_01 != null) {
							UVar40 = UnityEngine_Transform.get_position(__this_01);
							if ((pWVar6 != null) && (pUVar16 = pWVar6.index, pUVar16 != null)) {
								if ((int)pUVar16.Length == 0) goto LAB_02aedce8;
								if (pUVar16[0] != null) {
									UVar41 = UnityEngine_Transform.get_position(pUVar16[0]);
									pUVar16 = pWVar6.grip;
									if (pUVar16 != null) {
										if ((int)pUVar16.Length == 0) goto LAB_02aedce8;
										if (pUVar16[0] != null) {
											UVar42 = UnityEngine_Transform.get_position(pUVar16[0]);
											this = func_0x02600c80(System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>_TypeInfo);
											System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>.ctor(this, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>__ctor__);
											pSStack_1a0 = 0x0;
											fStack_198 = 0.0;
											fStack_194 = 0.0;
											fStack_188 = 0.0;
											fStack_190 = 0.0;
											fStack_18c = 0.0;
											System_ValueTuple<Vector3,_Vector3,_int>.ctor(&pSStack_1a0,UVar40, UVar41,3, Method_System_ValueTuple<Vector3,_Vector3,_int>__ctor__);
											pMVar15 = Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>_Add__;
											if (this != null) {
												uStack_ac = CONCAT44(fStack_188,fStack_18c);
												fStack_b8 = fStack_198;
												pSStack_c0 = pSStack_1a0;
												fStack_b4 = fStack_194;
												fStack_b0 = fStack_190;
												lVar17 = *(long *)(this + 0x10);
												*(int *)(this + 0x1c) = *(int *)(this + 0x1c) + 1;
												if (lVar17 != 0) {
													uVar27 = *(uint *)(this + 0x18);
													if (uVar27 < *(uint *)(lVar17 + 0x18)) {
														*(uint *)(this + 0x18) = uVar27 + 1;
														lVar17 = lVar17 + (long)(int)uVar27 * 0x1c;
														*(undefined8 *)(lVar17 + 0x34) = uStack_ac;
														*(ulong *)(lVar17 + 0x2c) = CONCAT44(fStack_190,fStack_194);
														*(ulong *)(lVar17 + 0x28) = CONCAT44(fStack_194,fStack_198);
														*(System_Collections_Generic_List_T__o **)(lVar17 + 0x20) = pSStack_1a0;
													}
													else {
														UStack_180.m20 = fStack_198;
														UStack_180._0_8_ = pSStack_1a0;
														UStack_180.m11 = fStack_18c;
														UStack_180.m21 = fStack_188;
														UStack_180.m30 = fStack_194;
														UStack_180.m01 = fStack_190;
														System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>.AddWithResize(this, &UStack_180, *(MethodInfo_349ED38 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
													}
													pSStack_1c0 = 0x0;
													fStack_1b8 = 0.0;
													fStack_1b4 = 0.0;
													fStack_1a8 = 0.0;
													fStack_1b0 = 0.0;
													fStack_1ac = 0.0;
													System_ValueTuple<Vector3,_Vector3,_int>.ctor(&pSStack_1c0,UVar40,UVar42,3,  Method_System_ValueTuple<Vector3,_Vector3,_int>__ctor__);
													pMVar15 = Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>_Add__;
													uStack_ac = CONCAT44(fStack_1a8,fStack_1ac);
													fStack_b8 = fStack_1b8;
													pSStack_c0 = pSStack_1c0;
													fStack_b4 = fStack_1b4;
													fStack_b0 = fStack_1b0;
													lVar17 = *(long *)(this + 0x10);
													*(int *)(this + 0x1c) = *(int *)(this + 0x1c) + 1;
													if (lVar17 != 0) {
														uVar27 = *(uint *)(this + 0x18);
														if (uVar27 < *(uint *)(lVar17 + 0x18)) {
															*(uint *)(this + 0x18) = uVar27 + 1;
															lVar17 = lVar17 + (long)(int)uVar27 * 0x1c;
															*(undefined8 *)(lVar17 + 0x34) = uStack_ac;
															*(ulong *)(lVar17 + 0x2c) = CONCAT44(fStack_1b0,fStack_1b4);
															*(ulong *)(lVar17 + 0x28) = CONCAT44(fStack_1b4,fStack_1b8);
															*(System_Collections_Generic_List_T__o **)(lVar17 + 0x20) = pSStack_1c0;
														}
														else {
															UStack_180.m20 = fStack_1b8;
															UStack_180._0_8_ = pSStack_1c0;
															UStack_180.m11 = fStack_1ac;
															UStack_180.m21 = fStack_1a8;
															UStack_180.m30 = fStack_1b4;
															UStack_180.m01 = fStack_1b0;
															System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>.AddWithResize(this, &UStack_180, *(MethodInfo_349ED38 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
														}
														plVar10 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
														if (plVar10 != (long *)0x0) {
															pUVar16 = pWVar6.thumb;
															if ((pUVar16 != null) && (lVar17 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar10 + 0x40)), lVar17 == 0)) {
		LAB_02aedd24:
																uVar14 = func_0x02600cac();
																FUN_02600b5c(uVar14,0);
															}
															if ((int)plVar10[3] != 0) {
																plVar10[4] = (long)pUVar16;
																func_0x026009b8(plVar10 + 4,pUVar16);
																pUVar16 = pWVar6.index;
																if ((pUVar16 != null) && (lVar17 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar10 + 0x40)), lVar17 == 0)) goto LAB_02aedd24;
																if (1 < *(uint *)(plVar10 + 3)) {
																	plVar10[5] = (long)pUVar16;
																	func_0x026009b8(plVar10 + 5,pUVar16);
																	pUVar16 = pWVar6.grip;
																	if ((pUVar16 != null) && (lVar17 = func_0x02600b70(pUVar16,*(undefined8 *) (*plVar10 + 0x40)), lVar17 == 0)) goto LAB_02aedd24;
																	if (2 < *(uint *)(plVar10 + 3)) {
																		plVar10[6] = (long)pUVar16;
																		func_0x026009b8(plVar10 + 6,pUVar16);
																		lVar17 = plVar10[3];
																		uVar27 = 0;
																		do {
																			if ((uint)lVar17 <= uVar27) goto LAB_02aedce8;
																			lVar23 = 4;
																			while( true ) {
																				lVar21 = plVar10[(long)(int)uVar27 + 4];
																				if (lVar21 == 0) goto LAB_02aedce4;
																				uVar26 = (int)lVar23 - 4;
																				if ((int)*(uint *)(lVar21 + 0x18) <= (int)uVar26) break;
																				if (*(uint *)(lVar21 + 0x18) <= uVar26) goto LAB_02aedce8;
																				pUVar9 = *(UnityEngine_Transform_o **)(lVar21 + lVar23 * 8);
																				if (pUVar9 == null) goto LAB_02aedce4;
																				UVar41 = UnityEngine_Transform.get_position(pUVar9);
																				if (*(uint *)(plVar10 + 3) <= uVar27) goto LAB_02aedce8;
																				lVar17 = plVar10[(long)(int)uVar27 + 4];
																				if (lVar17 == 0) goto LAB_02aedce4;
																				uVar2 = *(uint *)(lVar17 + 0x18);
																				uVar20 = (int)lVar23 - 3;
																				if ((int)uVar20 < (int)uVar2) {
																					if (uVar2 <= uVar20) goto LAB_02aedce8;
																					pUVar9 = *(UnityEngine_Transform_o **) (lVar17 + (long)(int)uVar20 * 8 + 0x20);
																				}
																				else {
																					if (uVar2 <= uVar26) goto LAB_02aedce8;
																					pUVar9 = *(UnityEngine_Transform_o **)(lVar17 + lVar23 * 8);
																					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					pUVar9 = Wardraft_Dev_HandPoseFit.Tip(pUVar9);
																				}
																				if (pUVar9 == null) goto LAB_02aedce4;
																				UVar42 = UnityEngine_Transform.get_position(pUVar9);
																				pSStack_1a0 = 0x0;
																				fStack_198 = 0.0;
																				fStack_194 = 0.0;
																				fStack_188 = 0.0;
																				fStack_190 = 0.0;
																				fStack_18c = 0.0;
																				System_ValueTuple<Vector3,_Vector3,_int>.ctor( &pSStack_1a0,UVar41,UVar42,uVar27,  Method_System_ValueTuple<Vector3,_Vector3,_int>__ctor__);
																				pMVar15 = Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>_Add__;
																				uStack_ac = CONCAT44(fStack_188,fStack_18c);
																				fStack_b8 = fStack_198;
																				pSStack_c0 = pSStack_1a0;
																				fStack_b4 = fStack_194;
																				fStack_b0 = fStack_190;
																				lVar17 = *(long *)(this + 0x10);
																				*(int *)(this + 0x1c) = *(int *)(this + 0x1c) + 1;
																				if (lVar17 == 0) goto LAB_02aedce4;
																				uVar26 = *(uint *)(this + 0x18);
																				if (uVar26 < *(uint *)(lVar17 + 0x18)) {
																					*(uint *)(this + 0x18) = uVar26 + 1;
																					lVar17 = lVar17 + (long)(int)uVar26 * 0x1c;
																					*(undefined8 *)(lVar17 + 0x34) = uStack_ac;
																					*(ulong *)(lVar17 + 0x2c) = CONCAT44(fStack_190,fStack_194);
																					*(ulong *)(lVar17 + 0x28) = CONCAT44(fStack_194,fStack_198);
																					*(System_Collections_Generic_List_T__o **)(lVar17 + 0x20) = pSStack_1a0;
																				}
																				else {
																					UStack_180.m20 = fStack_198;
																					UStack_180._0_8_ = pSStack_1a0;
																					UStack_180.m11 = fStack_18c;
																					UStack_180.m21 = fStack_188;
																					UStack_180.m30 = fStack_194;
																					UStack_180.m01 = fStack_190;
																					System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>.AddWithResize(this, &UStack_180, *(MethodInfo_349ED38 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
																				}
																				lVar17 = plVar10[3];
																				lVar23 = lVar23 + 1;
																				if ((uint)lVar17 <= uVar27) goto LAB_02aedce8;
																			}
																			uVar27 = uVar27 + 1;
																		} while (uVar27 != 3);
																		array = func_0x02600adc(float___TypeInfo,4);
																		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_F355D69960D10CF285BC786D0405729D0355F4D909595EE32707CF8F8E14C068);
																		if (gun != null) {
																			item = UnityEngine_Component.get_gameObject(gun);
																			__this_00 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_TypeInfo);
																			pMVar15 = 0x0;
																			Wardraft_Dev_HandPoseFit.ctor(__this_00,item,null);
																			if (0 < (int)pUVar8.Length) {
																				uVar24 = 0;
																				uVar18 = pUVar8.Length & 0xffffffff;
																				fStack_1d4 = 1e-09;
																				do {
																					UVar41 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&pSStack_100, pUVar8[uVar24]);
																					fVar33 = UVar41.z;
																					fVar39 = UVar41.y;
																					fVar29 = UVar41.x;
																					fVar28 = fVar29 - UVar40.x;
																					fVar30 = fVar39 - UVar40.y;
																					fVar34 = fVar33 - UVar40.z;
																					if (fVar34 * fVar34 + fVar28 * fVar28 + fVar30 * fVar30 <= 0.0196) {
																						System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>.GetEnumerator( &UStack_180,this,  Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_int>>_GetEnumerator__);
																						auStack_140._12_4_ = UStack_180.m30;
																						auStack_140._8_4_ = UStack_180.m20;
																						fStack_128 = UStack_180.m21;
																						fStack_124 = UStack_180.m31;
																						fStack_130 = UStack_180.m01;
																						fStack_12c = UStack_180.m11;
																						auStack_140._0_4_ = UStack_180.m00;
																						auStack_140._4_4_ = UStack_180.m10;
																						uStack_118._0_4_ = UStack_180.m22;
																						uStack_118._4_4_ = UStack_180.m32;
																						uStack_120._0_4_ = UStack_180.m02;
																						uStack_120._4_4_ = UStack_180.m12;
																						fVar30 = -NAN;
																						fVar28 = 3.4028235e+38;
																						while (bVar5 = System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_int>>.MoveNext( auStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_int>>_MoveNext__), fVar35 = fStack_128, fVar32 = fStack_12c, fVar34 = fStack_130, bVar5) {
																							fVar38 = fStack_124 - fStack_130;
																							fVar37 = (float)uStack_120 - fStack_12c;
																							fVar36 = uStack_120._4_4_ - fStack_128;
																							fVar31 = fVar38 * fVar38 + fVar37 * fVar37 + fVar36 * fVar36;
																							fVar4 = (float)uStack_118;
																							if (fVar31 <= 1e-09) {
																								fVar31 = fStack_1d4;
																							}
																							fVar31 = ((fVar33 - fStack_128) * fVar36 + (fVar29 - fStack_130) * fVar38 + (fVar39 - fStack_12c) * fVar37) / fVar31;
																							if (fVar31 < 0.0) {
																								fVar31 = 0.0;
																							}
																							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c();
																							}
																							fVar35 = fVar33 - (fVar35 + fVar36 * fVar31);
																							fVar34 = fVar29 - (fVar34 + fVar38 * fVar31);
																							fVar32 = fVar39 - (fVar32 + fVar37 * fVar31);
																							fVar34 = SQRT(fVar35 * fVar35 + fVar34 * fVar34 + fVar32 * fVar32);
																							if (fVar34 < fVar28) {
																								fVar30 = fVar4;
																								fVar28 = fVar34;
																							}
																						}
																						System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_int>>.Dispose( auStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_int>>_Dispose__);
																						if (fVar28 <= 0.035) {
																							fVar29 = Wardraft_Dev_HandPoseFit.SignedDistance(__this_00,UVar41);
																							if (fVar29 * 1000.0 < *(float *)(array + (long)(int)fVar30 * 4 + 0x20)) {
																								*(float *)(array + (long)(int)fVar30 * 4 + 0x20) = fVar29 * 1000.0;
																							}
																						}
																					}
																					uVar27 = (uint)pUVar8.Length;
																					uVar18 = (ulong)uVar27;
																					uVar24 = uVar24 + 1;
																				} while ((long)uVar24 < (long)(int)uVar27);
																			}
																			if (__this_00 != null) {
																				pWVar19 = __this_00.klass;
																				uVar3._0_1_ = (pWVar19._2).rank;
																				uVar3._1_1_ = (pWVar19._2).minimumAlignment;
																				uVar24 = (ulong)uVar3;
																				if (uVar24 != 0) {
																					piVar22 = &((pWVar19._1).interfaceOffsets).offset;
																					do {
																						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar22 + -2)). interfaceType == System_IDisposable_TypeInfo) {
																							pVVar11 = &(pWVar19.vtable)._0_Equals + *piVar22;
																							goto LAB_02aed914;
																						}
																						uVar24 = uVar24 - 1;
																						piVar22 = piVar22 + 4;
																					} while (uVar24 != 0);
																				}
																				pVVar11 = (VirtualInvokeData *) func_0x025e35b8(__this_00, System_IDisposable_TypeInfo,0);
		LAB_02aed914:
																				(*pVVar11.methodPtr)(__this_00,pVVar11.method);
																			}
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			UnityEngine_Object.DestroyImmediate(obj);
																			if (hp != null) {
																				pUVar9 = UnityEngine_Component.get_transform(hp);
																				if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c(Wardraft_Dev_RuntimeHandGapTest_TypeInfo);
																				}
																				UVar40 = Wardraft_Dev_RuntimeHandGapTest.HandPoseFitPlacement(hp,left,&UStack_110,pMVar15);
																				if (pUVar9 != null) {
																					UVar40 = UnityEngine_Transform.TransformPoint(pUVar9,UVar40.x,UVar40.y,UVar40.z);
																					args =  func_0x02600adc(object___TypeInfo,8);
																					if (args != null) {
																						if ((key != null) && (lVar17 = func_0x02600b70(key,(((args.obj).klass)._1) .element_class), lVar17 == 0)) goto LAB_02aedd24;
																						if ((int)args.Length != 0) {
																							args[0] = key;
																							func_0x026009b8(args.m_Items,key);
																							if ((what != null) && (lVar17 = func_0x02600b70(what,(((args.obj).klass). _1).element_class), lVar17 == 0)) goto LAB_02aedd24;
																							if (1 < (uint)args.Length) {
																								args[1] = what;
																								func_0x026009b8(args.m_Items + 1,what);
																								pSVar13 = "  {0} {1} {2}: skin gap thumb {3}, index {4}, fingers {5}, palm {6} mm | live hand bone {7:F1} mm from the pose's virtual controller";
																								ppSVar1 = &"L";
																								if (!left) {
																									ppSVar1 = &"R";
																								}
																								pSVar25 = *ppSVar1;
																								if ((pSVar25 != null) && (lVar17 = func_0x02600b70(pSVar25,(((args.obj). klass)._1). element_class), lVar17 == 0)) goto LAB_02aedd24;
																								if (2 < (uint)args.Length) {
																									args[2] = pSVar25;
																									func_0x026009b8(args.m_Items + 2,pSVar25);
																									if (array == null) goto LAB_02aedce4;
																									if (*(int *)(array + 0x18) != 0) {
																										fVar29 = *(float *)(array + 0x20);
																										method_00 = Wardraft_Dev_RuntimeHandGapTest_TypeInfo;
																										if ((Wardraft_Dev_RuntimeHandGapTest_TypeInfo._2) .cctor_finished == 0) {
																											method_00 = func_0x02600b6c();
																										}
																										pSVar25 = Wardraft_Dev_RuntimeHandGapTest.<Measure>g__Ff_10_0(fVar29,method_00);
																										if ((pSVar25 != null) && (lVar17 = func_0x02600b70(pSVar25,(((args.obj) .klass)._1) . element_class), lVar17 == 0)) goto LAB_02aedd24;
																										if (3 < (uint)args.Length) {
																											args[3] = pSVar25;
																											pMVar15 =  func_0x026009b8(args.m_Items + 3, pSVar25);
																											if (1 < *(uint *)(array + 0x18)) {
																												pSVar25 = Wardraft_Dev_RuntimeHandGapTest.<Measure>g__Ff_10_0(*(float *)(array + 0x24),pMVar15);
																										if ((pSVar25 != null) && (lVar17 = func_0x02600b70(pSVar25,(((args.obj) .klass)._1) . element_class), lVar17 == 0)) goto LAB_02aedd24;
																										if (4 < (uint)args.Length) {
																											args[4] = pSVar25;
																											pMVar15 =  func_0x026009b8(args.m_Items + 4, pSVar25);
																											if (2 < *(uint *)(array + 0x18)) {
																												pSVar25 = Wardraft_Dev_RuntimeHandGapTest.<Measure>g__Ff_10_0(*(float *)(array + 0x28),pMVar15);
																										if ((pSVar25 != null) && (lVar17 = func_0x02600b70(pSVar25,(((args.obj) .klass)._1) . element_class), lVar17 == 0)) goto LAB_02aedd24;
																										if (5 < (uint)args.Length) {
																											args[5] = pSVar25;
																											pMVar15 =  func_0x026009b8(args.m_Items + 5, pSVar25);
																											if (3 < *(uint *)(array + 0x18)) {
																												pSVar25 = Wardraft_Dev_RuntimeHandGapTest.<Measure>g__Ff_10_0(*(float *)(array + 0x2c),pMVar15);
																										if ((pSVar25 != null) && (lVar17 = func_0x02600b70(pSVar25,(((args.obj) .klass)._1) . element_class), lVar17 == 0)) goto LAB_02aedd24;
																										if (6 < (uint)args.Length) {
																											args[6] = pSVar25;
																											func_0x026009b8(args.m_Items + 6,pSVar25);
																											UVar41 = UnityEngine_Transform.get_position(__this_01);
																											fVar39 = UVar41.x - UVar40.x;
																											fVar28 = UVar41.y - UVar40.y;
																											fVar29 = UVar41.z - UVar40.z;
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											UStack_180.m00 = SQRT(fVar29 * fVar29 + fVar39 * fVar39 + fVar28 * fVar28) * 1000.0;
																											pIVar12 =  func_0x02600b74(float_TypeInfo, &UStack_180);
																											if ((pIVar12 != null) && (lVar17 = func_0x02600b70(pIVar12,(((args. obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02aedd24;
																										if (7 < (uint)args.Length) {
																											args[7] = pIVar12;
																											func_0x026009b8(args.m_Items + 7,pIVar12);
																											pSVar13 = System_String.Format(pSVar13,args);
																											return pSVar13;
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
																						goto LAB_02aedce8;
																					}
																				}
																			}
																		}
																		goto LAB_02aedce4;
																	}
																}
															}
		LAB_02aedce8:
															ThrowIndexOutOfRangeException();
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
		LAB_02aedce4:
		ThrowNullReferenceException();
	}

	private static Vector3 HandPoseFitPlacement(HandGrabPoint p, bool left, out Quaternion rot)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UVar1 = UnityEngine_Vector3.zeroVector;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandPoseFit.Placement(p,left,UVar1,&UStack_60,rot);
		UVar1.z = UStack_60.z;
		UVar1.x = UStack_60.x;
		UVar1.y = UStack_60.y;
		return UVar1;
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
		Wardraft_Dev_RuntimeHandGapTest_StaticFields *pWVar4;

		Wardraft_Dev_RuntimeHandGapTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_RuntimeHandGapTest_TypeInfo.static_fields;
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
	internal static string <Measure>g__Ff|10_0(float x)
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		float fStack_14;

		pSVar1 = "none";
		if (x <= 98.0) {
			fStack_14 = x;
			arg0 = func_0x02600b74(float_TypeInfo,&fStack_14);
			pSVar1 = System_String.Format("{0:F1}",arg0);
		}
		return pSVar1;
	}
}

