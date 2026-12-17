// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct RackPrioritySelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 1393
{
	// Fields
	public Transform root; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class RackPrioritySelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1394
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RackPrioritySelfTest <>4__this; // 0x20
	private RackPrioritySelfTest.<>c__DisplayClass20_0 <>8__1; // 0x28
	private GameObject <go>5__2; // 0x30
	private GunSlide <slide>5__3; // 0x38
	private GunForegrip <fore>5__4; // 0x40
	private HandGrabber <left>5__5; // 0x48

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
		Wardraft_Dev_RackPrioritySelfTest___c__DisplayClass20_0_o *pWVar1;
		int iVar2;
		uint uVar3;
		float fVar4;
		Il2CppType *handle;
		MethodInfo *pMVar5;
		float fVar6;
		bool bVar7;
		System_Text_StringBuilder_o *pSVar8;
		System_String_o *pSVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		long *plVar12;
		float *pfVar13;
		Il2CppObject *pIVar14;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		Wardraft_Dev_RackPrioritySelfTest_o *__this_02;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		undefined8 uVar17;
		Wardraft_Dev_RackPrioritySelfTest_o *__this_03;
		UnityEngine_GameObject_o *pUVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_GameObject_o *pUVar20;
		System_Object_array *pSVar21;
		System_Type_o *pSVar22;
		long lVar23;
		Wardraft_Interaction_IHandInteractable_o *item;
		Wardraft_Weapons_GunSlide_o *pWVar24;
		Wardraft_Weapons_GunForegrip_o *pWVar25;
		Wardraft_Interaction_HandGrabber_o *__this_04;
		Wardraft_Interaction_HandGrabber_o *pWVar26;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *pMVar27;
		MethodInfo *extraout_x1_16;
		MethodInfo *in_x3;
		MethodInfo *pMVar28;
		System_String_o **ppSVar29;
		UnityEngine_Vector3_array *pUVar30;
		UnityEngine_GameObject_o **ppUVar31;
		UnityEngine_Object_o *pUVar32;
		uint uVar33;
		Wardraft_Dev_RackPrioritySelfTest_o *__this_05;
		float v;
		float fVar34;
		float fVar35;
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
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o position;
		float fStack_15c;
		float fStack_158;
		float fStack_154;
		undefined8 uStack_150;
		float fStack_148;
		int iStack_144;
		float fStack_134;
		float fStack_124;
		float fStack_120;
		float fStack_118;
		float fStack_114;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		undefined8 uStack_f8;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		undefined1 auStack_d0 [16];
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		float fStack_a8;

		fStack_a8 = 0.0;
		uStack_b0 = 0;
		fStack_d8 = 0.0;
		auStack_d0._8_4_ = 0;
		auStack_d0._12_4_ = 0;
		auStack_d0._0_8_ = 0x0;
		uStack_b8 = 0;
		uStack_c0 = 0x0;
		fStack_e0 = 0.0;
		fStack_dc = 0.0;
		iVar2 = this.__1__state;
		__this_05 = this.__4__this;
		if (iVar2 != 2) {
			if (iVar2 == 1) {
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				bVar7 = true;
			}
			else {
				bVar7 = false;
				if (iVar2 == 0) {
					this.__1__state = -1;
					if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo,method);
						method = extraout_x1_00;
					}
					if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo,method);
					}
					Wardraft_Dev_RackPrioritySelfTest._Running_k__BackingField = true;
					if (__this_05 != null) {
						__this_05.failures = 0;
						pSVar8 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
						System_Text_StringBuilder.ctor(pSVar8,"=== Rack priority self-test (charging handle vs foregrip) ===\n");
						__this_05.report = pSVar8;
						func_0x026009b8(&__this_05.report,pSVar8);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Equality(0x0,null);
						if (bVar7) {
							pSVar9 = System_String.Concat("prefab ",__this_05.gunPrefab);
							Wardraft_Dev_RackPrioritySelfTest.Check(__this_05,false,pSVar9,in_x3);
							pMVar28 = extraout_x1_02;
		LAB_02ade8a0:
							Wardraft_Dev_RackPrioritySelfTest.Finish(__this_05,pMVar28);
							return false;
						}
						pUVar18 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar18,"__RackPriorityTest");
						if (pUVar18 != null) {
							pWVar1 = &this.__8__1;
							pUVar19 = UnityEngine_GameObject.get_transform(pUVar18);
							pWVar1.root = pUVar19;
							func_0x026009b8(pWVar1,pUVar19);
							if (pWVar1.root != null) {
								UVar47.z = 300.0;
								UVar47.x = 0.0;
								UVar47.y = 500.0;
								UnityEngine_Transform.set_position(pWVar1.root,UVar47);
								pUVar18 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar18,"holder");
								if (pUVar18 != null) {
									UnityEngine_GameObject.SetActive(pUVar18,false);
									pUVar19 = UnityEngine_GameObject.get_transform(pUVar18);
									if (pUVar19 != null) {
										UnityEngine_Transform.SetParent(pUVar19,pWVar1.root,false);
										pUVar19 = UnityEngine_GameObject.get_transform(pUVar18);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										pUVar20 =  UnityEngine_Object.Instantiate<object>(0x0,pUVar19,  Method_UnityEngine_Object_Instantiate<GameObject>__);
										ppUVar31 = &this._go_5__2;
										*ppUVar31 = pUVar20;
										func_0x026009b8(ppUVar31);
										if ((*ppUVar31 != null) && (pSVar21 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar31,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar21 != null)) {
											uVar3 = (uint)pSVar21.Length;
											if (0 < (int)uVar3) {
												uVar33 = 0;
												do {
													if (uVar3 <= uVar33) goto LAB_02adebd4;
													pUVar32 = pSVar21[(int)uVar33];
													if ((pUVar32 == null) || (pSVar22 = System_Object.GetType(pUVar32), pSVar22 == null)) goto LAB_02adebd0;
													lVar23 = (*(pSVar22.klass.vtable)._24_unknown.methodPtr) (pSVar22,(pSVar22.klass.vtable)._24_unknown.method);
													if (lVar23 != 0) {
														pSVar22 = System_Object.GetType(pUVar32);
														if ((pSVar22 == null) || (pSVar9 =  (*(pSVar22.klass.vtable)._24_unknown.methodPtr) (pSVar22,(pSVar22.klass.vtable)._24_unknown. method), pSVar9 == null)) goto LAB_02adebd0;
														bVar7 = System_String.StartsWith(pSVar9,"Wardraft.Network");
														if (bVar7) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UnityEngine_Object.DestroyImmediate(pUVar32);
														}
													}
													uVar3 = (uint)pSVar21.Length;
													uVar33 = uVar33 + 1;
												} while ((int)uVar33 < (int)uVar3);
											}
											UnityEngine_GameObject.SetActive(pUVar18,true);
											if (*ppUVar31 != null) {
												item =  UnityEngine_GameObject.GetComponent<object>(*ppUVar31,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
												if (*ppUVar31 != null) {
													pWVar24 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar31,  Method_UnityEngine_GameObject_GetComponentInChildren<GunSlide>__);
													this._slide_5__3 = pWVar24;
													func_0x026009b8(&this._slide_5__3,pWVar24);
													if (this._go_5__2 != null) {
														pWVar25 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__2,  Method_UnityEngine_GameObject_GetComponentInChildren<GunForegrip>__);
														this._fore_5__4 = pWVar25;
														func_0x026009b8();
														if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0)
														{
															func_0x02600b6c();
														}
														__this_04 =  Wardraft_Dev_RackPrioritySelfTest.<Test>g__Hand_20_0("R",5,pWVar1);
														pWVar26 =  Wardraft_Dev_RackPrioritySelfTest.<Test>g__Hand_20_0("L",4,pWVar1);
														this._left_5__5 = pWVar26;
														func_0x026009b8();
														if (__this_04 != null) {
															Wardraft_Interaction_HandGrabber.ForceGrab(__this_04,item);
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
					}
					goto LAB_02adebd0;
				}
			}
			return bVar7;
		}
		this.__1__state = -1;
		if (this._go_5__2 != null) {
			pUVar19 = UnityEngine_GameObject.get_transform(this._go_5__2);
			if ((this._slide_5__3 != null) && (pUVar10 = UnityEngine_Component.get_transform(this._slide_5__3), pUVar10 != null)) {
				pUVar10 = UnityEngine_Transform.Find(pUVar10,"HandleGrabPoint");
				if ((this._fore_5__4 != null) && ((pUVar11 = UnityEngine_Component.get_transform(this._fore_5__4), pUVar11 != 0x0 && (UVar46 = UnityEngine_Transform.get_position(pUVar11), pUVar19 != null)))) {
					UVar46 = UnityEngine_Transform.InverseTransformPoint(pUVar19,UVar46);
					handle = Wardraft_Weapons_GunSlide_var;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar22 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
					if (((pSVar22 != null) && (plVar12 = (long *)(*(pSVar22.klass.vtable)._87_unknown.methodPtr) (pSVar22,"grabSideOffset",0x24, (pSVar22.klass.vtable)._87_unknown.method), plVar12 != (long *)0x0)) && (plVar12 = (long *)(**(code **)(*plVar12 + 0x2c8)) (plVar12,this._slide_5__3, *(undefined8 *)(*plVar12 + 0x2d0)), plVar12 != (long *)0x0)) {
						if (*(long *)(*plVar12 + 0x40) != *(long *)(float_TypeInfo + 0x40)) {
							ThrowInvalidCastException();
						}
						pfVar13 = (float *)func_0x02600b78();
						if (pUVar10 != null) {
							v = *pfVar13;
							UVar47 = UnityEngine_Transform.get_position(pUVar10);
							UVar47 = UnityEngine_Transform.InverseTransformPoint(pUVar19,UVar47);
							fStack_124 = UVar47.z;
							fStack_120 = UVar47.y;
							if (__this_05 != null) {
								pSVar8 = __this_05.report;
								pSVar21 = func_0x02600adc(UVar47.x,object___TypeInfo,6);
								if (((this._go_5__2 != null) && (pSVar9 = UnityEngine_Object.get_name(this._go_5__2), pSVar9 != null)) && (pSVar9 = System_String.Replace(pSVar9,"(Clone)",""), pSVar21 != null)) {
									if ((pSVar9 != null) && (lVar23 = func_0x02600b70(pSVar9,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) {
		LAB_02adebd8:
										uVar17 = func_0x02600cac();
										FUN_02600b5c(uVar17,0);
									}
									if ((int)pSVar21.Length != 0) {
										pSVar21[0] = pSVar9;
										func_0x026009b8(pSVar21.m_Items,pSVar9);
										SStack_110._list._0_4_ = v * 1000.0;
										pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_110);
										if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) goto LAB_02adebd8;
										if (1 < (uint)pSVar21.Length) {
											pSVar21[1] = pIVar14;
											func_0x026009b8(pSVar21.m_Items + 1,pIVar14);
											fStack_e4 = fStack_120 * 1000.0;
											pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_e4);
											if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) goto LAB_02adebd8;
											if (2 < (uint)pSVar21.Length) {
												pSVar21[2] = pIVar14;
												func_0x026009b8(pSVar21.m_Items + 2,pIVar14);
												fStack_e8 = fStack_124 * 1000.0;
												pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_e8);
												if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
												if (3 < (uint)pSVar21.Length) {
													pSVar21[3] = pIVar14;
													func_0x026009b8(pSVar21.m_Items + 3,pIVar14);
													fStack_a8 = UVar46.z * 1000.0;
													pMVar28 = 0x0;
													uStack_b0 = CONCAT44(UVar46.y * 1000.0,UVar46.x * 1000.0);
													pIVar14 =  func_0x029028d4(&uStack_b0,"F1",0);
													if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
													if (4 < (uint)pSVar21.Length) {
														pSVar21[4] = pIVar14;
														func_0x026009b8(pSVar21.m_Items + 4,pIVar14);
														pWVar25 = this._fore_5__4;
														pMVar27 = extraout_x1_03;
														if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0)
														{
															func_0x02600b6c();
															pMVar27 = extraout_x1_04;
														}
														fStack_ec = Wardraft_Dev_RackPrioritySelfTest.GetReach(pWVar25,pMVar27);
														fStack_ec = fStack_ec * 1000.0;
														pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_ec);
														if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
														if (5 < (uint)pSVar21.Length) {
															pSVar21[5] = pIVar14;
															func_0x026009b8(pSVar21.m_Items + 5,pIVar14);
															pSVar9 = System_String.Format("-- {0}: knob centre x +-{1:F1} y {2:F1} z {3:F1} mm; foregrip hook {4} mm, reach {5:F0} mm",pSVar21);
															if (pSVar8 != null) {
																System_Text_StringBuilder.AppendLine(pSVar8,pSVar9);
																__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
																System_Collections_Generic_List<Vector3>.ctor(__this_00,  Method_System_Collections_Generic_List<Vector3>__ctor__);
																if (__this_00 != null) {
																	fVar45 = 0.06;
																	fVar39 = -0.1;
																	pMVar27 = extraout_x1_05;
																	fVar42 = fVar45;
																	fVar40 = -0.13;
																	while( true ) {
																		pMVar5 = Method_System_Collections_Generic_List<Vector3>_Add__;
																		pUVar30 = __this_00._items;
																		__this_00._version = __this_00._version + 1;
																		if (pUVar30 == null) break;
																		uVar3 = __this_00._size;
																		if (uVar3 < (uint)pUVar30.Length) {
																			__this_00._size = uVar3 + 1;
																			pUVar30[(int)uVar3].x = fVar39;
																			pUVar30[(int)uVar3].y = fVar40;
																			pUVar30[(int)uVar3].z = fVar42;
																		}
																		else {
																			UVar46.y = fVar40;
																			UVar46.x = fVar39;
																			UVar46.z = fVar42;
																			System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar46, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
																			pMVar27 = extraout_x1_06;
																		}
																		fVar42 = fVar42 + 0.01;
																		if (((0.27 < fVar42) && (fVar40 = fVar40 + 0.01, fVar42 = fVar45, 0.09 < fVar40)) && (fVar39 = fVar39 + 0.01, fVar40 = -0.13, 0.1001 < fVar39)) {
																			iStack_144 = 0;
		LAB_02add7e8:
																			pWVar25 = this._fore_5__4;
																			if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																				pMVar27 = extraout_x1_07;
																			}
																			fVar42 = Wardraft_Dev_RackPrioritySelfTest.GetReach(pWVar25,pMVar27);
																			if (iStack_144 == 0) {
																				pWVar24 = this._slide_5__3;
																				pMVar27 = extraout_x1_08;
																				if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																					pMVar27 = extraout_x1_09;
																				}
																				Wardraft_Dev_RackPrioritySelfTest.SetSide(pWVar24,0.0,pMVar27);
																				Wardraft_Dev_RackPrioritySelfTest.SetReach(this._fore_5__4,0.04,method_00);
																			}
																			__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
																			System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<string>__ctor__);
																			System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_110,__this_00,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
																			auStack_d0._0_8_ = CONCAT44(SStack_110._list._4_4_,SStack_110._list._0_4_);
																			fStack_15c = 0.0;
																			fStack_158 = 0.0;
																			fStack_154 = 0.0;
																			uStack_150 = 0;
																			fStack_148 = 0.0;
																			auStack_d0._8_4_ = SStack_110._index;
																			auStack_d0._12_4_ = SStack_110._version;
																			uStack_b8 = uStack_f8;
																			uStack_c0 = SStack_110._current;
																			do {
																				fStack_134 = fStack_e0;
																				do {
																					bVar7 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext( auStack_d0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__);
																					if (!bVar7) {
																						fStack_e0 = fStack_134;
																						System_Collections_Generic_List_Enumerator<Vector3>.Dispose( auStack_d0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
																						ppSVar29 = &"NOW";
																						if (iStack_144 == 0) {
																							pWVar24 = this._slide_5__3;
																							pMVar27 = extraout_x1_12;
																							if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2). cctor_finished == 0) {
																								func_0x02600b6c();
																								pMVar27 = extraout_x1_13;
																							}
																							Wardraft_Dev_RackPrioritySelfTest.SetSide(pWVar24,v,pMVar27);
																							Wardraft_Dev_RackPrioritySelfTest.SetReach(this._fore_5__4,fVar42,method_01);
																							ppSVar29 = &"OLD (before the fix)";
																						}
																						pSVar9 = *ppSVar29;
																						pSVar21 =  func_0x02600adc(object___TypeInfo,4);
																						if (pSVar21 == null) goto LAB_02adebd0;
																						if ((pSVar9 != null) && (lVar23 = func_0x02600b70(pSVar9,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((int)pSVar21.Length == 0) goto LAB_02adebd4;
																						pSVar21[0] = pSVar9;
																						func_0x026009b8(pSVar21.m_Items,pSVar9);
																						SStack_110._list._0_4_ = fStack_154;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&SStack_110);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 2) goto LAB_02adebd4;
																						pSVar21[1] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 1,pIVar14);
																						fStack_e4 = fStack_148;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&fStack_e4);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 3) goto LAB_02adebd4;
																						pSVar21[2] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 2,pIVar14);
																						fVar42 = fStack_148;
																						if ((int)fStack_148 < 2) {
																							fVar42 = 1.4013e-45;
																						}
																						fStack_e8 = ((float)(int)fStack_154 * 100.0) / (float)(int)fVar42;
																						pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_e8);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 4) goto LAB_02adebd4;
																						pSVar21[3] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 3,pIVar14);
																						pSVar15 = System_String.Format("{0}: hand nearer to a charging-handle knob (within 10 cm): charging handle grabbed {1}/{2} ({3:F0} %)",pSVar21);
																						if (__this_01 == null) goto LAB_02adebd0;
																						pSVar16 = "";
																						if (0 < __this_01._size) {
																							pSVar16 = System_String.Join(", ", __this_01);
																							pSVar16 = System_String.Concat("; e.g. ",pSVar16);
																						}
																						pSVar15 = System_String.Concat(pSVar15,pSVar16);
																						pSVar21 =  func_0x02600adc(object___TypeInfo,4);
																						if (pSVar21 == null) goto LAB_02adebd0;
																						if ((pSVar9 != null) && (lVar23 = func_0x02600b70(pSVar9,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((int)pSVar21.Length == 0) goto LAB_02adebd4;
																						pSVar21[0] = pSVar9;
																						func_0x026009b8(pSVar21.m_Items,pSVar9);
																						SStack_110._list._0_4_ = uStack_150._4_4_;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&SStack_110);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 2) goto LAB_02adebd4;
																						pSVar21[1] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 1,pIVar14);
																						fStack_e4 = (float)uStack_150;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&fStack_e4);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 3) goto LAB_02adebd4;
																						pSVar21[2] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 2,pIVar14);
																						fVar42 = (float)uStack_150;
																						if ((int)(float)uStack_150 < 2) {
																							fVar42 = 1.4013e-45;
																						}
																						fStack_e8 = ((float)(int)uStack_150._4_4_ * 100.0) / (float)(int)fVar42;
																						pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_e8);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 4) goto LAB_02adebd4;
																						pSVar21[3] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 3,pIVar14);
																						pSVar16 = System_String.Format("{0}: hand nearer to the foregrip hook (within 10 cm): foregrip grabbed {1}/{2} ({3:F0} %)",pSVar21);
																						pSVar21 =  func_0x02600adc(object___TypeInfo,4);
																						if (pSVar21 == null) goto LAB_02adebd0;
																						if ((pSVar9 != null) && (lVar23 = func_0x02600b70(pSVar9,(((pSVar21.obj).klass)._1).element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((int)pSVar21.Length == 0) goto LAB_02adebd4;
																						pSVar21[0] = pSVar9;
																						func_0x026009b8(pSVar21.m_Items,pSVar9);
																						fStack_ec = fStack_15c;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&fStack_ec);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 2) goto LAB_02adebd4;
																						pSVar21[1] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 1,pIVar14);
																						fStack_114 = fStack_158;
																						pIVar14 =  func_0x02600b74(int_TypeInfo,&fStack_114);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 3) goto LAB_02adebd4;
																						pSVar21[2] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 2,pIVar14);
																						fVar42 = fStack_158;
																						if ((int)fStack_158 < 2) {
																							fVar42 = 1.4013e-45;
																						}
																						fStack_118 = ((float)(int)fStack_15c * 100.0) / (float)(int)fVar42;
																						pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_118);
																						if ((pIVar14 != null) && (lVar23 = func_0x02600b70(pIVar14,(((pSVar21.obj). klass)._1). element_class), lVar23 == 0)) goto LAB_02adebd8;
																						if ((uint)pSVar21.Length < 4) goto LAB_02adebd4;
																						pSVar21[3] = pIVar14;
																						func_0x026009b8(pSVar21.m_Items + 3,pIVar14);
																						pSVar9 = System_String.Format("{0}: 9 cm ball round the hook: foregrip grabbed from {1}/{2} positions ({3:F0} %)",pSVar21);
																						if (iStack_144 == 0) {
																							pSVar8 = __this_05.report;
																							pSVar15 = System_String.Concat("  INFO  ",pSVar15);
																							if (pSVar8 == null) goto LAB_02adebd0;
																							System_Text_StringBuilder.AppendLine(pSVar8,pSVar15);
																							pSVar8 = __this_05.report;
																							pSVar15 = System_String.Concat("  INFO  ",pSVar16);
																							if (pSVar8 == null) goto LAB_02adebd0;
																							System_Text_StringBuilder.AppendLine(pSVar8,pSVar15);
																							pSVar8 = __this_05.report;
																							pSVar9 = System_String.Concat("  INFO  ",pSVar9);
																							if (pSVar8 == null) goto LAB_02adebd0;
																							System_Text_StringBuilder.AppendLine(pSVar8,pSVar9);
																							pMVar27 = extraout_x1_15;
																						}
																						else {
																							Wardraft_Dev_RackPrioritySelfTest.Check(__this_05, fStack_154 == fStack_148 && 0x32 < (int)fStack_148,pSVar15,pMVar28);
																							Wardraft_Dev_RackPrioritySelfTest.Check(__this_05, uStack_150._4_4_ == (float)uStack_150 && 0x32 < (int)(float)uStack_150,pSVar16,pMVar28);
																							Wardraft_Dev_RackPrioritySelfTest.Check(__this_05, (float)(int)fStack_158 * 0.6 <= (float)(int)fStack_15c && 0x32 < (int)fStack_158,pSVar9,pMVar28);
																							pMVar27 = extraout_x1_14;
																						}
																						iStack_144 = iStack_144 + 1;
																						if (iStack_144 != 2) goto LAB_02add7e8;
																						if (this._left_5__5 == null) goto LAB_02adebd0;
																						pUVar10 = UnityEngine_Component.get_transform( this._left_5__5);
																						UVar46 = UnityEngine_Transform.TransformPoint(pUVar19,v + 0.05,fStack_120,fStack_124);
																						if (pUVar10 == null) goto LAB_02adebd0;
																						UnityEngine_Transform.set_position(pUVar10,UVar46);
																						pWVar24 =  Wardraft_Dev_RackPrioritySelfTest.Grab(__this_03,this._left_5__5,true, pMVar28);
																						Wardraft_Dev_RackPrioritySelfTest.Check(__this_05,pWVar24 == this._slide_5__3, "a hand 5 cm out from the right knob grabs the charging handle",pMVar28);
																						pUVar19 = (this.__8__1).root;
																						if (pUVar19 == null) goto LAB_02adebd0;
																						pUVar32 =  UnityEngine_Component.get_gameObject(pUVar19);
																						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0)
																						{
																							func_0x02600b6c(UnityEngine_Object_TypeInfo);
																						}
																						UnityEngine_Object.Destroy(pUVar32);
																						pMVar28 = extraout_x1_16;
																						goto LAB_02ade8a0;
																					}
																					fVar40 = (float)uStack_c0;
																					fVar39 = uStack_c0._4_4_;
																					fVar45 = (float)uStack_b8;
																					UVar46 = UnityEngine_Transform.get_position(pUVar10);
																					UVar46 = UnityEngine_Transform.InverseTransformPoint(pUVar19,UVar46);
																					fStack_124 = UVar46.z;
																					fStack_120 = UVar46.y;
																					if (this._fore_5__4 == null) {
																						_fStack_e0 = CONCAT44(fStack_dc,fStack_134);
																						ThrowNullReferenceException();
																					}
																					pUVar11 = UnityEngine_Component.get_transform( this._fore_5__4);
																					if (pUVar11 == null) {
																						_fStack_e0 = CONCAT44(fStack_dc,fStack_134);
																						ThrowNullReferenceException();
																					}
																					UVar46 = UnityEngine_Transform.get_position(pUVar11);
																					UVar46 = UnityEngine_Transform.InverseTransformPoint(pUVar19,UVar46);
																					fVar38 = UVar46.z;
																					fVar37 = UVar46.y;
																					fVar36 = UVar46.x;
																					fStack_134 = -v;
																					if (0.0 <= fVar40) {
																						fStack_134 = v;
																					}
																					fStack_d8 = fStack_124;
																					if (this._fore_5__4 == null) {
																						_fStack_e0 = CONCAT44(fStack_120,fStack_134);
																						ThrowNullReferenceException();
																					}
																					fStack_dc = fStack_120;
																					pUVar11 = UnityEngine_Component.get_transform( this._fore_5__4);
																					if (pUVar11 == null) {
																						_fStack_e0 = CONCAT44(fStack_dc,fStack_134);
																						ThrowNullReferenceException();
																					}
																					UVar46 = UnityEngine_Transform.get_position(pUVar11);
																					if (this._fore_5__4 == null) {
																						_fStack_e0 = CONCAT44(fStack_dc,fStack_134);
																						ThrowNullReferenceException();
																					}
																					pUVar11 = UnityEngine_Component.get_transform( this._fore_5__4);
																					if (pUVar11 == null) {
																						_fStack_e0 = CONCAT44(fStack_dc,fStack_134);
																						ThrowNullReferenceException();
																					}
																					UVar47 = UnityEngine_Transform.get_forward(pUVar11);
																					pWVar25 = this._fore_5__4;
																					pMVar27 = extraout_x1_10;
																					if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2). cctor_finished == 0) {
																						func_0x02600b6c();
																						pMVar27 = extraout_x1_11;
																					}
																					fVar34 = Wardraft_Dev_RackPrioritySelfTest.GetLength(pWVar25,pMVar27);
																					position.x = UVar46.x + UVar47.x * fVar34;
																					position.y = UVar46.y + UVar47.y * fVar34;
																					position.z = UVar46.z + UVar47.z * fVar34;
																					UVar46 = UnityEngine_Transform.InverseTransformPoint(pUVar19,position);
																					fVar6 = fStack_d8;
																					fVar34 = fStack_dc;
																					fVar43 = UVar46.y - fVar37;
																					fVar44 = UVar46.z - fVar38;
																					fVar41 = UVar46.x - fVar36;
																					fVar35 = fVar44 * fVar44 + fVar41 * fVar41 + fVar43 * fVar43;
																					if (fVar35 <= 1e-09) {
																						fVar35 = 1e-09;
																					}
																					fVar35 = ((fVar45 - fVar38) * fVar44 + (fVar40 - fVar36) * fVar41 + (fVar39 - fVar37) * fVar43) / fVar35;
																					fVar4 = fVar35;
																					if (1.0 < fVar35) {
																						fVar4 = 1.0;
																					}
																					if (fVar35 < 0.0) {
																						fVar4 = 0.0;
																					}
																					if (((System_Math_TypeInfo._2).cctor_finished == 0) && (func_0x02600b6c(), cRam0000000005e09132 == '\0')) {
																						func_0x02600a0c(&System_Math_TypeInfo);
																						cRam0000000005e09132 = '\x01';
																					}
																					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					fVar36 = fVar40 - (fVar36 + fVar41 * fVar4);
																					fVar37 = fVar39 - (fVar37 + fVar43 * fVar4);
																					fVar38 = fVar45 - (fVar38 + fVar44 * fVar4);
																					fVar34 = SQRT((fVar45 - fVar6) * (fVar45 - fVar6) + (fVar40 - fStack_134) * (fVar40 - fStack_134) + (fVar39 - fVar34) * (fVar39 - fVar34));
																					fVar36 = SQRT(fVar38 * fVar38 + fVar36 * fVar36 + fVar37 * fVar37);
																				} while (((0.09 <= fVar36) && (fVar34 >= 0.1 || fVar34 >= fVar36)) && (0.1 <= fVar36 || fVar34 <= fVar36));
																				fStack_e0 = fStack_134;
																				pUVar11 = UnityEngine_Component.get_transform( this._left_5__5);
																				UVar46 = UnityEngine_Transform.TransformPoint(pUVar19,fVar40,fVar39,fVar45);
																				UnityEngine_Transform.set_position(pUVar11,UVar46);
																				pWVar24 =  Wardraft_Dev_RackPrioritySelfTest.Grab(__this_02,this._left_5__5,false, pMVar28);
																				if (fVar34 < 0.1 && fVar34 < fVar36) {
																					fStack_148 = (float)((int)fStack_148 + 1);
																					if (pWVar24 == this._slide_5__3) {
																						fStack_154 = (float)((int)fStack_154 + 1);
																					}
																					else {
																						if (__this_01._size < 4) {
																							pSVar21 =  func_0x02600adc(object___TypeInfo,6);
																							SStack_110._list._0_4_ = fVar40 * 100.0;
																							pIVar14 =  func_0x02600b74(float_TypeInfo,&SStack_110);
																							pSVar21[0] = pIVar14;
																							func_0x026009b8(pSVar21.m_Items,pIVar14);
																							fStack_e4 = fVar39 * 100.0;
																							pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_e4);
																							pSVar21[1] = pIVar14;
																							func_0x026009b8(pSVar21.m_Items + 1,pIVar14);
																							fStack_e8 = fVar45 * 100.0;
																							pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_e8);
																							pSVar21[2] = pIVar14;
																							func_0x026009b8(pSVar21.m_Items + 2,pIVar14);
																							fStack_ec = fVar34 * 1000.0;
																							pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_ec);
																							pSVar21[3] = pIVar14;
																							func_0x026009b8(pSVar21.m_Items + 3,pIVar14);
																							fStack_114 = fVar36 * 1000.0;
																							pIVar14 =  func_0x02600b74(float_TypeInfo,&fStack_114);
																							pSVar21[4] = pIVar14;
																							func_0x026009b8(pSVar21.m_Items + 4,pIVar14);
																							pSVar15 = "({0:F0},{1:F0},{2:F0}) cm knob {3:F1} / hook {4:F1} mm -> {5}";
																							pSVar9 = "nothing";
																							if (pWVar24 != null) {
																								pSVar22 = System_Object.GetType(pWVar24);
																								pSVar9 =  (*(pSVar22.klass.vtable)._7_unknown. methodPtr)(pSVar22,(pSVar22.klass.vtable) ._7_unknown.method);
																							}
																							pSVar21[5] = pSVar9;
																							func_0x026009b8(pSVar21.m_Items + 5,pSVar9);
																							pSVar9 = System_String.Format(pSVar15,pSVar21);
																							pMVar27 = Method_System_Collections_Generic_List<string>_Add__;
																							pSVar21 = __this_01._items;
																							__this_01._version = __this_01._version + 1;
																							uVar3 = __this_01._size;
																							if (uVar3 < (uint)pSVar21.Length) {
																								__this_01._size = uVar3 + 1;
																								pSVar21[(int)uVar3] = pSVar9;
																								func_0x026009b8();
																							}
																							else {
																								System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar9, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
																							}
																						}
																					}
																				}
																				if (0.1 > fVar36 && fVar34 > fVar36) {
																					if (pWVar24 == this._fore_5__4) {
																						uStack_150._4_4_ = (float)((int)uStack_150._4_4_ + 1);
																					}
																					uStack_150 = CONCAT44(uStack_150._4_4_, (int)(float)uStack_150 + 1);
																				}
																				if ((fVar36 < 0.09) && (fStack_158 = (float)((int)fStack_158 + 1), pWVar24 == this._fore_5__4)) {
																					fStack_15c = (float)((int)fStack_15c + 1);
																				}
																			} while( true );
																		}
																	}
																}
															}
															goto LAB_02adebd0;
														}
													}
												}
											}
										}
									}
		LAB_02adebd4:
									ThrowIndexOutOfRangeException();
								}
							}
						}
					}
				}
			}
		}
		LAB_02adebd0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RackPrioritySelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class RackPrioritySelfTest : MonoBehaviour // TypeDefIndex: 1395
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	public string gunPrefab; // 0x20
	private static readonly FieldInfo HandNodeField; // 0x18
	private static readonly MethodInfo TryGrabM; // 0x20
	private static readonly MethodInfo ReleaseM; // 0x28
	private StringBuilder report; // 0x28
	private int failures; // 0x30

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RackPrioritySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RackPrioritySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RackPrioritySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_RackPrioritySelfTest._LastReport_k__BackingField;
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
		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RackPrioritySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RackPrioritySelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_RackPrioritySelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_RackPrioritySelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(RackPrioritySelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RackPrioritySelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private object Grab(HandGrabber h, bool keep = False)
	{
		System_Reflection_MethodInfo_o *pSVar1;
		System_Object_array *parameters;
		Il2CppObject *pIVar2;
		long lVar3;
		undefined8 uVar4;
		Wardraft_Interaction_IHandInteractable_o *pWVar5;
		undefined1 auStack_34 [4];

		if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_RackPrioritySelfTest.TryGrabM;
		if ((pSVar1 != null) && (System_Reflection_MethodBase.Invoke(pSVar1,h, 0x0), h != null)) {
			pWVar5 = h._Held_k__BackingField;
			if ((pWVar5 == null) || (keep)) {
				return pWVar5;
			}
			if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = Wardraft_Dev_RackPrioritySelfTest.ReleaseM;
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

	private static float GetLength(GunForegrip f)
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		long *plVar2;
		float *pfVar3;
		MethodInfo *extraout_x1;

		handle = Wardraft_Weapons_GunForegrip_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar1 != null) {
			plVar2 = (long *)(*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"length",0x24, (pSVar1.klass.vtable)._87_unknown.method);
			if (plVar2 != (long *)0x0) {
				plVar2 = (long *)(**(code **)(*plVar2 + 0x2c8))(plVar2,f,*(undefined8 *)(*plVar2 + 0x2d0));
				if (plVar2 != (long *)0x0) {
					if (*(long *)(*plVar2 + 0x40) == *(long *)(float_TypeInfo + 0x40)) {
						pfVar3 = (float *)func_0x02600b78();
						return *pfVar3;
					}
					ThrowInvalidCastException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static float GetReach(GunForegrip f)
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		long *plVar2;
		float *pfVar3;
		MethodInfo *extraout_x1;

		handle = Wardraft_Weapons_GunForegrip_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar1 != null) {
			plVar2 = (long *)(*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"grabReach",0x24, (pSVar1.klass.vtable)._87_unknown.method);
			if (plVar2 != (long *)0x0) {
				plVar2 = (long *)(**(code **)(*plVar2 + 0x2c8))(plVar2,f,*(undefined8 *)(*plVar2 + 0x2d0));
				if (plVar2 != (long *)0x0) {
					if (*(long *)(*plVar2 + 0x40) == *(long *)(float_TypeInfo + 0x40)) {
						pfVar3 = (float *)func_0x02600b78();
						return *pfVar3;
					}
					ThrowInvalidCastException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetReach(GunForegrip f, float v)
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		System_Reflection_FieldInfo_o *this;
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		float fStack_34;

		handle = Wardraft_Weapons_GunForegrip_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar1 != null) {
			this =  (*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"grabReach",0x24,(pSVar1.klass.vtable)._87_unknown.method);
			fStack_34 = v;
			value = func_0x02600b74(float_TypeInfo,&fStack_34);
			if (this != null) {
				System_Reflection_FieldInfo.SetValue(this,f,value);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetSide(GunSlide s, float v)
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		System_Reflection_FieldInfo_o *this;
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		float fStack_34;

		handle = Wardraft_Weapons_GunSlide_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar1 != null) {
			this =  (*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"grabSideOffset",0x24,(pSVar1.klass.vtable)._87_unknown.method);
			fStack_34 = v;
			value = func_0x02600b74(float_TypeInfo,&fStack_34);
			if (this != null) {
				System_Reflection_FieldInfo.SetValue(this,s,value);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		Wardraft_Dev_RackPrioritySelfTest_c *pWVar4;
		System_Text_StringBuilder_o *pSVar5;
		int iStack_24;

		pSVar5 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar5 != null) {
			System_Text_StringBuilder.AppendLine(pSVar5,pSVar2);
			pSVar5 = this.report;
			if (pSVar5 != null) {
				pSVar2 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_RackPrioritySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar3 = &Wardraft_Dev_RackPrioritySelfTest. _LastReport_k__BackingField;
				*ppSVar3 = pSVar2;
				func_0x026009b8(ppSVar3,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_RackPrioritySelfTest_TypeInfo;
				Wardraft_Dev_RackPrioritySelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_RackPrioritySelfTest_TypeInfo;
				}
				pSVar2 = pWVar4.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_RackPrioritySelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.gunPrefab = "Assets/Models/Weapons/Hornet50/Prefabs/Hornet50.prefab";
		func_0x026009b8();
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

		ppSVar4 = &Wardraft_Dev_RackPrioritySelfTest._LastReport_k__BackingField;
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

	[CompilerGenerated]
	internal static HandGrabber <Test>g__Hand|20_0(string n, XRNode node, ref RackPrioritySelfTest.<>c__DisplayClass20_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_02;
		undefined4 uStack_34;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_1);
		if (((this != null) && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__), __this_00 != null)) && (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 != null)) {
			UnityEngine_Transform.SetParent(__this_01,*param_3,false);
			if ((Wardraft_Dev_RackPrioritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Dev_RackPrioritySelfTest.HandNodeField;
			uStack_34 = param_2;
			value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&uStack_34);
			if (__this_02 != null) {
				System_Reflection_FieldInfo.SetValue(__this_02,__this_00,value);
				UnityEngine_Behaviour.set_enabled(__this_00,false);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}
}

