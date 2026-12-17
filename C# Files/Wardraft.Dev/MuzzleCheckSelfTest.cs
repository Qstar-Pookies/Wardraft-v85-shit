// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class MuzzleCheckSelfTest.<BarrelThroughRail>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1287
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleCheckSelfTest <>4__this; // 0x20
	public Gun gun; // 0x28
	private Vector3 <headPos>5__2; // 0x30
	private Vector3 <gripPos>5__3; // 0x3C
	private GameObject <rail>5__4; // 0x48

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
		UnityEngine_Vector3_o end;
		Wardraft_Dev_MuzzleCheckSelfTest_c *pWVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		Il2CppObject *pIVar6;
		UnityEngine_WaitForFixedUpdate_o *__this_00;
		System_String_o *pSVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Collections_Generic_List_GameObject__o *__this_01;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar12;
		Wardraft_Weapons_GunData_o *pWVar13;
		System_String_o **ppSVar14;
		UnityEngine_GameObject_array *pUVar15;
		System_Text_StringBuilder_o *pSVar16;
		Wardraft_Dev_MuzzleCheckSelfTest_o *__this_02;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o **ppUVar17;
		Wardraft_Weapons_Gun_o *gun;
		Il2CppClass *pIVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Vector3_o upwards;
		float fStack_94;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_Vector3_o UStack_80;
		float fVar26;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
			}
			pWVar2 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo;
			pWVar12 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			uVar22 = (pWVar12.Origin).x;
			uVar24 = (pWVar12.Origin).y;
			UVar36.x = (float)uVar22 + 20.0;
			UVar36.y = (float)uVar24 + 1.6;
			fVar21 = (pWVar12.Origin).z + 0.0;
			(this._headPos_5__2).x = UVar36.x;
			(this._headPos_5__2).y = (float)uVar24 + 1.6;
			(this._headPos_5__2).z = fVar21;
			pWVar12 = pWVar2.static_fields;
			uVar25 = (pWVar12.Origin).x;
			uVar27 = (pWVar12.Origin).y;
			fVar20 = (pWVar12.Origin).z;
			(this._gripPos_5__3).x = (float)uVar25 + 20.25;
			(this._gripPos_5__3).y = (float)uVar27 + 1.3;
			(this._gripPos_5__3).z = fVar20 + 0.35;
			if (__this_02 != null) {
				pUVar9 = __this_02.head;
				if (pUVar9 != null) {
					UVar36.z = fVar21;
					UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar36,UnityEngine_Quaternion.identityQuaternion);
					if (__this_02.hand != null) {
						pUVar9 = UnityEngine_Component.get_transform(__this_02.hand);
						UVar36 = this._gripPos_5__3;
						if (pUVar9 != null) {
							UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar36, UnityEngine_Quaternion.identityQuaternion);
							Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_02,0.0,method_00);
							if ((this.gun != null) && (pWVar13 = this.gun.data, pWVar13 != null)) {
								fVar20 = pWVar13.recoilRecoverySpeed;
								if (fVar20 <= 1.0) {
									fVar20 = 1.0;
								}
								fVar21 = 7.0 / fVar20;
								if (7.0 / fVar20 <= 0.4) {
									fVar21 = 0.4;
								}
								pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar6,fVar21);
								this.__2__current = pIVar6;
								func_0x026009b8(&this.__2__current,pIVar6);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this.gun != null) && (pIVar6 = UnityEngine_Component.GetComponent<object>(this.gun,  Method_UnityEngine_Component_GetComponent<Grabbable>__), pIVar6 != null)) {
				pIVar18 = pIVar6[2].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pIVar18,null);
				if (bVar4) {
					pIVar18 = pIVar6[2].klass;
				}
				else {
					if ((__this_02 == null) || (__this_02.hand == null)) break;
					pIVar18 =  UnityEngine_Component.get_transform(__this_02.hand);
				}
				if (pIVar18 != null) {
					UVar36 = UnityEngine_Transform.get_position(pIVar18);
					fVar26 = UVar36.z;
					fVar21 = UVar36.y;
					fVar20 = UVar36.x;
					if (this.gun != null) {
						UVar37 = Wardraft_Weapons_Gun.get_BoreTip(this.gun);
						if (this.gun != null) {
							Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_80,&UStack_90);
							fVar33 = UStack_80.z;
							fVar32 = UStack_80.y;
							fVar31 = UStack_80.x;
							fVar29 = UStack_90.z;
							fVar28 = UStack_90.y;
							fVar30 = UStack_90.x;
							fVar32 = fVar32 - UVar37.y;
							fVar31 = fVar31 - UVar37.x;
							fVar19 = fVar29 * fVar29 + fVar30 * fVar30 + fVar28 * fVar28;
							fVar33 = fVar33 - UVar37.z;
							if (UnityEngine_Mathf.Epsilon <= fVar19) {
								fVar23 = fVar33 * fVar29 + fVar31 * fVar30 + fVar32 * fVar28;
								fVar31 = fVar31 - (fVar30 * fVar23) / fVar19;
								fVar32 = fVar32 - (fVar28 * fVar23) / fVar19;
								fVar33 = fVar33 - (fVar29 * fVar23) / fVar19;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar30 = SQRT(fVar31 * fVar31 + fVar32 * fVar32 + fVar33 * fVar33);
							if (0.015 <= fVar30) {
								fVar34 = UVar37.x - UStack_90.x * 0.03;
								fVar35 = UVar37.y - UStack_90.y * 0.03;
								fVar23 = UVar37.z - UStack_90.z * 0.03;
								fVar29 = UStack_90.z * (fVar26 - fVar23) + UStack_90.x * (fVar20 - fVar34) + UStack_90.y * (fVar21 - fVar35);
								fVar19 = UStack_90.z * (UStack_80.z - fVar23) + UStack_90.x * (UStack_80.x - fVar34) + UStack_90.y * (UStack_80.y - fVar35);
								fVar31 = fVar31 / fVar30;
								fVar32 = fVar32 / fVar30;
								fVar33 = fVar33 / fVar30;
								fVar28 = 0.0;
								if (0.0001 < ABS(fVar19 - fVar29)) {
									fVar28 = -fVar29 / (fVar19 - fVar29);
								}
								fVar20 = fVar33 * ((fVar26 + (UStack_80.z - fVar26) * fVar28) - fVar23) + fVar31 * ((fVar20 + (UStack_80.x - fVar20) * fVar28) - fVar34) + fVar32 * ((fVar21 + (UStack_80.y - fVar21) * fVar28) - fVar35) + -0.005;
								if (fVar30 + -0.008 <= fVar20) {
									fVar20 = fVar30 + -0.008;
								}
								if (0.004 <= fVar20) {
									pUVar8 = UnityEngine_GameObject.CreatePrimitive(3);
									ppUVar17 = &this._rail_5__4;
									*ppUVar17 = pUVar8;
									func_0x026009b8(ppUVar17,pUVar8);
									if (*ppUVar17 != null) {
										UnityEngine_Object.set_name(*ppUVar17,"__TestRail");
										if (*ppUVar17 != null) {
											UnityEngine_GameObject.set_layer(*ppUVar17,0);
											if (*ppUVar17 != null) {
												pUVar9 = UnityEngine_GameObject.get_transform(*ppUVar17);
												UVar37.y = UStack_90.y;
												UVar37.x = UStack_90.x;
												UVar37.z = UStack_90.z;
												upwards.y = fVar32;
												upwards.x = fVar31;
												upwards.z = fVar33;
												value_01 = UnityEngine_Quaternion.LookRotation(UVar37,upwards);
												if (pUVar9 != null) {
													UnityEngine_Transform.set_rotation(pUVar9,value_01);
													if ((*ppUVar17 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(*ppUVar17), pUVar9 != null)) {
														fVar21 = (fVar20 + -0.012) * 0.5;
														value.z = fVar23 + fVar33 * fVar21;
														value.y = fVar35 + fVar32 * fVar21;
														value.x = fVar34 + fVar31 * fVar21;
														UnityEngine_Transform.set_position(pUVar9,value);
														if ((*ppUVar17 != null) && (((pUVar9 = UnityEngine_GameObject.get_transform(*ppUVar17), pUVar9 != 0x0 && (value_00.y = fVar20 + 0.012, value_00.x = 0.4, value_00.z = 0.02, UnityEngine_Transform.set_localScale(pUVar9,value_00), pMVar3 = Method_System_Collections_Generic_List<GameObject>_Add__, __this_02 != null)) && (__this_01 = __this_02.temp, __this_01 != null))))
														{
															pUVar8 = *ppUVar17;
															pUVar15 = __this_01._items;
															__this_01._version = __this_01._version + 1;
															if (pUVar15 != null) {
																uVar1 = __this_01._size;
																if (uVar1 < (uint)pUVar15.Length) {
																	__this_01._size = uVar1 + 1;
																	pUVar15[(int)uVar1] = pUVar8;
																	func_0x026009b8(pUVar15.m_Items + (int)uVar1);
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(__this_01, pUVar8, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																}
																if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																UnityEngine_Physics.SyncTransforms();
																end.y = UStack_80.y;
																end.x = UStack_80.x;
																end.z = UStack_80.z;
																pWVar10 = Wardraft_Weapons_MuzzleCheckSettings.Get();
																if (pWVar10 != null) {
																	iVar5 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o) (pWVar10.worldLayers).m_Mask);
																	bVar4 = UnityEngine_Physics.Linecast(UVar36,end,iVar5,1);
																	pSVar16 = __this_02.report;
																	fStack_94 = fVar30 * 1000.0;
																	pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_94);
																	ppSVar14 = &"blocked";
																	if (!bVar4) {
																		ppSVar14 = &"CLEAR = shot through the rail";
																	}
																	pSVar7 = System_String.Format("  (rail: sight line {0:F0} mm above the bore, the old grip -> shot start line alone would be {1})",pIVar6, *ppSVar14);
																	if (pSVar16 != null) {
																		System_Text_StringBuilder.AppendLine(pSVar16,pSVar7);
																		gun = this.gun;
																		UVar36 = this._headPos_5__2;
																		pSVar11 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_02,gun,"Barrel through a thin rail, sight line above it",false, UVar36,UnityEngine_Quaternion_TypeInfo. static_fields.identityQuaternion, this._gripPos_5__3, UnityEngine_Quaternion_TypeInfo. static_fields.identityQuaternion,NAN,NAN, false,in_x5);
																		this.__2__current = pSVar11;
																		func_0x026009b8(&this.__2__current,pSVar11);
																		iVar5 = 2;
																		goto code_r0x02a72724;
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
								if (__this_02 == null) break;
								pSVar16 = __this_02.report;
								fStack_94 = fVar20 * 1000.0;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_94);
								ppSVar14 = &"Barrel through a rail: skipped (no room under the sight line: {0:F1} mm)";
							}
							else {
								if (__this_02 == null) break;
								pSVar16 = __this_02.report;
								fStack_94 = fVar30 * 1000.0;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_94);
								ppSVar14 = &"Barrel through a rail: skipped (sight line only {0:F0} mm above the bore)";
							}
							pSVar7 = System_String.Format(*ppSVar14,pIVar6);
							if (pSVar16 != null) {
								System_Text_StringBuilder.AppendLine(pSVar16,pSVar7);
								return false;
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			obj = this._rail_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			UnityEngine_Object.Destroy(obj);
			if ((__this_02 != null) && (__this_02.temp != null)) {
				System_Collections_Generic_List<object>.Remove(__this_02.temp, this._rail_5__4, Method_System_Collections_Generic_List<GameObject>_Remove__);
				__this_00 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(__this_00);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				iVar5 = 3;
		code_r0x02a72724:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleCheckSelfTest_<BarrelThroughRail>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleCheckSelfTest.<FullAutoThroughWall>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1288
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleCheckSelfTest <>4__this; // 0x20
	public Gun gun; // 0x28
	private int <ammoBefore>5__2; // 0x30
	private int <checksBefore>5__3; // 0x34
	private int <blockedBefore>5__4; // 0x38
	private int <newBullets>5__5; // 0x3C
	private float <end>5__6; // 0x40
	private HashSet<Bullet> <before>5__7; // 0x48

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
		int iVar2;
		int iVar3;
		int iVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Wardraft_Weapons_MuzzleCheck_c *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *args;
		Il2CppObject *pIVar10;
		long lVar11;
		System_String_o *value;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar13;
		Wardraft_Dev_MuzzleCheckSelfTest_o *__this_00;
		System_Collections_Generic_HashSet_Bullet__o **ppSVar14;
		Wardraft_Weapons_Gun_o *pWVar15;
		System_Text_StringBuilder_o *__this_01;
		System_Reflection_PropertyInfo_o *__this_02;
		System_Collections_Generic_HashSet_Bullet__o *pSVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		int iStack_88;
		int iStack_84;
		int iStack_78;
		int iStack_74;

		if ((uint)this.__1__state < 4) {
			__this_00 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if (__this_00 != null) {
					pUVar9 = __this_00.head;
					if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
					}
					pWVar13 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
					fVar17 = (pWVar13.Origin).x;
					fVar18 = (pWVar13.Origin).y;
					fVar19 = (pWVar13.Origin).z;
					if (pUVar9 != null) {
						position.x = fVar17 + 0.0;
						position.y = fVar18 + 1.6;
						position.z = fVar19 + 0.0;
						UnityEngine_Transform.SetPositionAndRotation(pUVar9,position, UnityEngine_Quaternion.identityQuaternion);
						if (__this_00.hand != null) {
							pUVar9 = UnityEngine_Component.get_transform(__this_00.hand);
							pWVar13 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
							fVar19 = (pWVar13.Origin).x;
							fVar17 = (pWVar13.Origin).y;
							fVar18 = (pWVar13.Origin).z;
							if (pUVar9 != null) {
								position_00.x = fVar19 + 0.25;
								position_00.y = fVar17 + 1.35;
								position_00.z = fVar18 + 0.75;
								UnityEngine_Transform.SetPositionAndRotation(pUVar9,position_00, UnityEngine_Quaternion.identityQuaternion);
								Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_00,0.0);
								pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar10,0.4);
								this.__2__current = pIVar10;
								func_0x026009b8(&this.__2__current,pIVar10);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
		code_r0x02a735d4:
				ThrowNullReferenceException();
			case 1:
				this.__1__state = -1;
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
				}
				pWVar15 = this.gun;
				__this_02 = Wardraft_Dev_MuzzleCheckSelfTest.ChamberedProperty;
				iStack_74 = CONCAT31(iStack_74._1_3_,1);
				pIVar10 = func_0x02600b74(bool_TypeInfo,&iStack_74);
				if (__this_02 == null) goto code_r0x02a735d4;
				System_Reflection_PropertyInfo.SetValue(__this_02,pWVar15,pIVar10);
				iVar7 = Wardraft_Dev_MuzzleCheckSelfTest.Ammo(this.gun);
				this._ammoBefore_5__2 = iVar7 + 1;
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
				this._checksBefore_5__3 = Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField;
				if ((pWVar8._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar8 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
				}
				this._blockedBefore_5__4 = pWVar8.static_fields._BlockedCount_k__BackingField;
				this._newBullets_5__5 = 0;
				if (__this_00 == null) goto code_r0x02a735d4;
				Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_00,1.0);
				fVar17 = UnityEngine_Time.get_time();
				this._end_5__6 = fVar17 + 0.5;
				break;
			case 2:
				ppSVar14 = &this._before_5__7;
				pSVar16 = *ppSVar14;
				this.__1__state = -1;
				iVar7 = this._newBullets_5__5;
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
				}
				iVar6 = Wardraft_Dev_MuzzleCheckSelfTest.CountNew(pSVar16);
				this._newBullets_5__5 = iVar6 + iVar7;
				if ((__this_00 == null) || (__this_00.hand == null)) goto code_r0x02a735d4;
				pUVar9 = UnityEngine_Component.get_transform(__this_00.hand);
				pWVar13 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				fVar19 = (pWVar13.Origin).x;
				fVar17 = (pWVar13.Origin).y;
				fVar18 = (pWVar13.Origin).z;
				if (pUVar9 == null) goto code_r0x02a735d4;
				position_01.x = fVar19 + 0.25;
				position_01.y = fVar17 + 1.35;
				position_01.z = fVar18 + 0.75;
				UnityEngine_Transform.SetPositionAndRotation(pUVar9,position_01, UnityEngine_Quaternion.identityQuaternion);
				*ppSVar14 = 0x0;
				func_0x026009b8(ppSVar14,0);
				break;
			case 3:
				this.__1__state = -1;
				pWVar15 = this.gun;
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
				}
				iVar7 = Wardraft_Dev_MuzzleCheckSelfTest.Ammo(pWVar15);
				if (this.gun == null) goto code_r0x02a735d4;
				bVar5 = this.gun._HasRoundChambered_k__BackingField;
				iVar6 = this._ammoBefore_5__2;
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = this._checksBefore_5__3;
				iVar2 = Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField;
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (__this_00 == null) goto code_r0x02a735d4;
				iVar3 = this._blockedBefore_5__4;
				__this_01 = __this_00.report;
				iVar4 = Wardraft_Weapons_MuzzleCheck._BlockedCount_k__BackingField;
				iVar6 = iVar6 - (iVar7 + (uint)bVar5);
				args = func_0x02600adc(object___TypeInfo,4);
				iStack_74 = iVar6;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_74);
				if (args == null) goto code_r0x02a735d4;
				if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		code_r0x02a735dc:
					uVar12 = func_0x02600cac();
					FUN_02600b5c(uVar12,0);
				}
				if ((int)args.Length == 0) {
		code_r0x02a735d8:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar10;
				iVar2 = iVar2 - iVar1;
				func_0x026009b8(args.m_Items,pIVar10);
				iStack_78 = iVar2;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_78);
				if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a735dc;
				if ((uint)args.Length < 2) goto code_r0x02a735d8;
				args[1] = pIVar10;
				iVar4 = iVar4 - iVar3;
				func_0x026009b8(args.m_Items + 1,pIVar10);
				iStack_84 = iVar4;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_84);
				if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a735dc;
				if ((uint)args.Length < 3) goto code_r0x02a735d8;
				args[2] = pIVar10;
				func_0x026009b8(args.m_Items + 2,pIVar10);
				iStack_88 = this._newBullets_5__5;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
				if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a735dc;
				if ((uint)args.Length < 4) goto code_r0x02a735d8;
				args[3] = pIVar10;
				func_0x026009b8(args.m_Items + 3,pIVar10);
				value = System_String.Format("Full-auto through wall (0.5 s): rounds used {0}, checks {1}, blocked {2}, bullets spawned {3}",args);
				if (__this_01 == null) goto code_r0x02a735d4;
				System_Text_StringBuilder.AppendLine(__this_01,value);
				Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_00,3 < iVar6,"full-auto: several rounds fired");
				Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_00,iVar2 == iVar6 && iVar4 == iVar6,"full-auto: every round checked and blocked");
				Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_00,this._newBullets_5__5 == 0,"full-auto: no bullets through the wall");
				goto LAB_02a73578;
			}
			fVar17 = UnityEngine_Time.get_time();
			if (this._end_5__6 <= fVar17) {
				Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_00,0.0);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 3;
			}
			else {
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar16 = Wardraft_Dev_MuzzleCheckSelfTest.ActiveBullets();
				this._before_5__7 = pSVar16;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 2;
			}
			this.__1__state = iVar7;
			bVar5 = true;
		}
		else {
		LAB_02a73578:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleCheckSelfTest_<FullAutoThroughWall>d__37_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleCheckSelfTest.<Shot>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1289
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleCheckSelfTest <>4__this; // 0x20
	public Vector3 headPos; // 0x28
	public Quaternion headRot; // 0x34
	public Vector3 gripPos; // 0x44
	public Quaternion gripRot; // 0x50
	public Gun gun; // 0x60
	public string label; // 0x68
	public bool expectClear; // 0x70
	public float expectBlockZ; // 0x74
	public float expectBlockY; // 0x78
	public bool expectOverlap; // 0x7C
	private int <ammoBefore>5__2; // 0x80
	private int <checksBefore>5__3; // 0x84
	private HashSet<Bullet> <bulletsBefore>5__4; // 0x88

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
		int iVar2;
		int iVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		bool ok;
		int iVar8;
		int iVar9;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *pIVar10;
		System_Collections_Generic_HashSet_Bullet__o *pSVar11;
		System_Object_array *args;
		long lVar12;
		Il2CppObject *arg2;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *pWVar14;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar15;
		System_String_o **ppSVar16;
		Wardraft_Dev_MuzzleCheckSelfTest_o *__this_01;
		Wardraft_Weapons_Gun_o *pWVar17;
		Wardraft_Weapons_Revolver_o *pWVar18;
		System_Reflection_PropertyInfo_o *__this_02;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Weapons_MuzzleCheck_c *pWVar19;
		System_String_o *pSVar20;
		System_String_o *pSVar21;
		System_String_o *pSVar22;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		int iStack_dc;
		int iStack_d8;
		int iStack_d4;
		undefined8 uStack_d0;
		float fStack_c8;
		Wardraft_Weapons_MuzzleCheck_Record_o WStack_c0;

		fStack_c8 = 0.0;
		WStack_c0.BlockPoint.y = 0.0;
		WStack_c0.BlockPoint.z = 0.0;
		WStack_c0.BlockPoint.x = 0.0;
		WStack_c0.Grip.z = 0.0;
		WStack_c0.Muzzle.x = 0.0;
		WStack_c0.Grip.x = 0.0;
		WStack_c0.Grip.y = 0.0;
		WStack_c0.ShoulderClamped = false;
		WStack_c0.ShoulderToGripBlocked = false;
		WStack_c0.GripToMuzzleBlocked = false;
		WStack_c0.MuzzleInside = false;
		WStack_c0._60_4_ = 0;
		WStack_c0.Muzzle.y = 0.0;
		WStack_c0.Muzzle.z = 0.0;
		WStack_c0.Head.x = 0.0;
		WStack_c0.Head.y = 0.0;
		WStack_c0.Valid = false;
		WStack_c0._1_3_ = 0;
		WStack_c0.Time = 0.0;
		WStack_c0.Shoulder.y = 0.0;
		WStack_c0.Shoulder.z = 0.0;
		WStack_c0.Head.z = 0.0;
		WStack_c0.Shoulder.x = 0.0;
		uStack_d0 = 0;
		iVar9 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar9 == 2) {
			this.__1__state = -1;
			pSVar11 = this._bulletsBefore_5__4;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
			}
			iVar9 = Wardraft_Dev_MuzzleCheckSelfTest.CountNew(pSVar11);
			if (__this_01 != null) {
				Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_01,0.0);
				if (this.gun != null) {
					pWVar18 = this.gun.revolver;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pWVar18,null);
					pWVar17 = this.gun;
					if (bVar7) {
						if ((pWVar17 == null) || (pWVar17.revolver == null)) goto LAB_02a74288;
						iVar8 = Wardraft_Weapons_Revolver.get_LoadedCount(pWVar17.revolver);
						pWVar17 = this.gun;
						if (pWVar17 == null) goto LAB_02a74288;
					}
					else {
						if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Dev_MuzzleCheckSelfTest.Ammo(pWVar17);
						pWVar17 = this.gun;
						if (pWVar17 == null) goto LAB_02a74288;
						iVar8 = iVar8 + (uint)pWVar17._HasRoundChambered_k__BackingField;
					}
					if (pWVar17.data != null) {
						iVar2 = pWVar17.data.pelletsPerShot;
						iVar1 = iVar2;
						if (iVar2 < 2) {
							iVar1 = 1;
						}
						if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
						}
						pWVar19 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
						func_0x05699b30(&WStack_c0,Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields,0x4c);
						if ((pWVar19._2).cctor_finished == 0) {
							func_0x02600b6c(pWVar19);
							pWVar19 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
						}
						if ((WStack_c0.ShoulderToGripBlocked & 1U) == 0) {
							if ((WStack_c0.GripToMuzzleBlocked & 1U) == 0) {
								ppSVar16 = &"-";
								if ((WStack_c0.MuzzleInside & 1U) != 0) {
									ppSVar16 = &"muzzle inside";
								}
							}
							else {
								ppSVar16 = &"grip->muzzle";
							}
						}
						else {
							ppSVar16 = &"shoulder->grip";
						}
						iVar3 = pWVar19.static_fields._CheckCount_k__BackingField;
						iVar4 = this._checksBefore_5__3;
						pSVar21 = *ppSVar16;
						__this_03 = __this_01.report;
						args = func_0x02600adc(object___TypeInfo,6);
						if (args != null) {
							pSVar20 = this.label;
							if ((pSVar20 != null) && (lVar12 = func_0x02600b70(pSVar20,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02a74290:
								uVar13 = func_0x02600cac();
								FUN_02600b5c(uVar13,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar20;
								func_0x026009b8(args.m_Items,pSVar20);
								bVar7 = Wardraft_Weapons_MuzzleCheck_Record.get_Clear(&WStack_c0);
								pSVar20 = "{0}: {1} ({2}), bullets spawned {3}, ammo {4}->{5}";
								ppSVar16 = &"CLEAR";
								if (!bVar7) {
									ppSVar16 = &"BLOCKED";
								}
								pSVar22 = *ppSVar16;
								if ((pSVar22 != null) && (lVar12 = func_0x02600b70(pSVar22,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02a74290;
								if (1 < (uint)args.Length) {
									args[1] = pSVar22;
									func_0x026009b8(args.m_Items + 1,pSVar22);
									if ((pSVar21 != null) && (lVar12 = func_0x02600b70(pSVar21,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02a74290;
									if (2 < (uint)args.Length) {
										args[2] = pSVar21;
										func_0x026009b8(args.m_Items + 2,pSVar21);
										iStack_d4 = iVar9;
										pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_d4);
										if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02a74290;
										if (3 < (uint)args.Length) {
											args[3] = pIVar10;
											func_0x026009b8(args.m_Items + 3,pIVar10);
											iStack_d8 = this._ammoBefore_5__2;
											pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_d8);
											if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02a74290;
											if (4 < (uint)args.Length) {
												args[4] = pIVar10;
												func_0x026009b8(args.m_Items + 4,pIVar10);
												iStack_dc = iVar8;
												pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_dc);
												if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02a74290;
												if (5 < (uint)args.Length) {
													args[5] = pIVar10;
													func_0x026009b8(args.m_Items + 5,pIVar10);
													pSVar20 = System_String.Format(pSVar20,args);
													fVar6 = WStack_c0.BlockPoint.z;
													fVar5 = WStack_c0.BlockPoint.y;
													fVar23 = WStack_c0.BlockPoint.x;
													pSVar21 = "";
													if ((WStack_c0._60_4_ & 1) != 0) {
														if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pWVar15 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
														uVar24 = (pWVar15.Origin).x;
														uVar25 = (pWVar15.Origin).y;
														uStack_d0 = CONCAT44(fVar5 - (float)uVar25,fVar23 - (float)uVar24);
														fStack_c8 = fVar6 - (pWVar15.Origin).z;
														pSVar21 =  func_0x029028d4(&uStack_d0,"F3",0,0);
														pSVar21 = System_String.Concat(", impact at ",pSVar21," (rel.)");
													}
													pSVar21 = System_String.Concat(pSVar20,pSVar21);
													if (__this_03 != null) {
														System_Text_StringBuilder.AppendLine(__this_03,pSVar21);
														pSVar21 = System_String.Concat(this.label,": shot happened (1 check)");
														Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,iVar3 == iVar4 + 1,pSVar21);
														iVar3 = this._ammoBefore_5__2;
														pSVar21 = System_String.Concat(this.label,": one round used");
														Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,iVar8 == iVar3 + -1,pSVar21);
														bVar7 = this.expectClear;
														ok = Wardraft_Weapons_MuzzleCheck_Record.get_Clear(&WStack_c0);
														if (bVar7 == false) {
															pSVar21 = System_String.Concat(this.label,": blocked");
															Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,(bool)(~ok & 1),pSVar21);
															pSVar21 = System_String.Concat(this.label,": no bullet");
															Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,iVar9 == 0,pSVar21);
															bVar7 = WStack_c0.HasBlockPoint;
															pSVar21 = System_String.Concat(this.label,": impact effect placed");
															Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,(bool)(bVar7 & 1),pSVar21);
															fVar5 = WStack_c0.BlockPoint.z;
															fVar23 = this.expectBlockZ;
															if ((uint)ABS(fVar23) < 0x7f800001) {
																if ((WStack_c0._60_4_ & 1) == 0) {
																	bVar7 = false;
																}
																else {
																	if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																		fVar23 = this.expectBlockZ;
																	}
																	bVar7 = ABS(fVar5 - ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo. static_fields.Origin).z + fVar23)) < 0.005;
																}
																pSVar21 = System_String.Concat(this.label,": impact on the wall's near face");
																Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,bVar7,pSVar21);
															}
															fVar5 = WStack_c0.BlockPoint.y;
															fVar23 = this.expectBlockY;
															if ((uint)ABS(fVar23) < 0x7f800001) {
																if ((WStack_c0._60_4_ & 1) == 0) {
																	bVar7 = false;
																}
																else {
																	if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																		fVar23 = this.expectBlockY;
																	}
																	bVar7 = ABS(fVar5 - ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo. static_fields.Origin).y + fVar23)) < 0.005;
																}
																pSVar21 = System_String.Concat(this.label,": impact on the floor surface");
																Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,bVar7,pSVar21);
															}
															bVar7 = WStack_c0.MuzzleInside;
															if (this.expectOverlap == false) {
																return false;
															}
															pSVar21 = System_String.Concat(this.label,": caught by the muzzle overlap check");
															bVar7 = (bool)(bVar7 & 1);
														}
														else {
															pSVar21 = System_String.Concat(this.label,": clear");
															Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,ok,pSVar21);
															pSVar21 = ": bullet{0} spawned ({1}/{2})";
															pSVar20 = this.label;
															ppSVar16 = &"s";
															if (iVar2 < 2) {
																ppSVar16 = &"";
															}
															pSVar22 = *ppSVar16;
															iStack_d4 = iVar9;
															pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_d4);
															iStack_d8 = iVar1;
															arg2 = func_0x02600b74(int_TypeInfo,&iStack_d8);
															pSVar21 = System_String.Format(pSVar21,pSVar22,pIVar10,arg2);
															pSVar21 = System_String.Concat(pSVar20,pSVar21);
															bVar7 = iVar9 == iVar1;
														}
														Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_01,bVar7,pSVar21);
														return false;
													}
													goto LAB_02a74288;
												}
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
		else if (iVar9 == 1) {
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
			}
			pWVar17 = this.gun;
			__this_02 = Wardraft_Dev_MuzzleCheckSelfTest.ChamberedProperty;
			iStack_d4 = CONCAT31(iStack_d4._1_3_,1);
			pIVar10 = func_0x02600b74(bool_TypeInfo,&iStack_d4);
			if (__this_02 != null) {
				System_Reflection_PropertyInfo.SetValue(__this_02,pWVar17,pIVar10);
				if (this.gun != null) {
					pWVar18 = this.gun.revolver;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pWVar18,null);
					if (bVar7) {
						if ((this.gun == null) || (pWVar18 = this.gun.revolver, pWVar18 == null)) goto LAB_02a74288;
						Wardraft_Weapons_Revolver.SetAll(pWVar18,1);
					}
					if (this.gun != null) {
						pWVar18 = this.gun.revolver;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Inequality(pWVar18,null);
						pWVar17 = this.gun;
						if (bVar7) {
							if ((pWVar17 == null) || (pWVar17.revolver == null)) goto LAB_02a74288;
							iVar9 = Wardraft_Weapons_Revolver.get_LoadedCount(pWVar17.revolver);
						}
						else {
							if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar9 = Wardraft_Dev_MuzzleCheckSelfTest.Ammo(pWVar17);
							iVar9 = iVar9 + 1;
						}
						this._ammoBefore_5__2 = iVar9;
						if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this._checksBefore_5__3 = Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField;
						if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_MuzzleCheckSelfTest.ActiveBullets();
						this._bulletsBefore_5__4 = pSVar11;
						func_0x026009b8();
						if (__this_01 != null) {
							Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_01,1.0);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 2;
							return true;
						}
					}
				}
			}
		}
		else {
			if (iVar9 != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_01 != null) {
				Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_01,0.0);
				if (__this_01.head != null) {
					UnityEngine_Transform.SetPositionAndRotation(__this_01.head,this.headPos,this.headRot);
					if ((__this_01.hand != null) && (__this_00 = UnityEngine_Component.get_transform(__this_01.hand), __this_00 != null)) {
						UnityEngine_Transform.SetPositionAndRotation(__this_00,this.gripPos,this.gripRot);
						if ((this.gun != null) && (pWVar14 = this.gun.data, pWVar14 != null)) {
							fVar23 = pWVar14.recoilRecoverySpeed;
							if (fVar23 <= 1.0) {
								fVar23 = 1.0;
							}
							fVar5 = 7.0 / fVar23;
							if (7.0 / fVar23 <= 0.4) {
								fVar5 = 0.4;
							}
							pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar10,fVar5);
							this.__2__current = pIVar10;
							func_0x026009b8(&this.__2__current,pIVar10);
							this.__1__state = 1;
							return true;
						}
					}
				}
			}
		}
		LAB_02a74288:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleCheckSelfTest_<Shot>d__34_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleCheckSelfTest.<Test>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1290
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleCheckSelfTest <>4__this; // 0x20
	private MuzzleCheckSettings <settings>5__2; // 0x28
	private Gun[] <>7__wrap2; // 0x30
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
		Wardraft_Dev_MuzzleCheckSelfTest_c *pWVar4;
		System_Text_StringBuilder_o *pSVar5;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar8;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Interaction_HandGrabber_o *pWVar10;
		UnityEngine_WaitForFixedUpdate_o *__this_01;
		Wardraft_Weapons_Gun_array *pWVar11;
		Wardraft_Weapons_Gun_array **ppWVar12;
		System_Collections_IEnumerator_o *pSVar13;
		UnityEngine_Object_o *pUVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar15;
		System_Collections_Generic_List_GameObject__o *pSVar16;
		Wardraft_Dev_MuzzleCheckSelfTest_o *__this_02;
		System_Text_StringBuilder_o **ppSVar17;
		UnityEngine_Transform_o **ppUVar18;
		Wardraft_Weapons_MuzzleCheckSettings_o **ppWVar19;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		int iStack_58;
		float fStack_54;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		iVar1 = this.__1__state;
		__this_02 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			uVar15 = this.__7__wrap3 + 1;
			this.__7__wrap3 = uVar15;
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo;
				Wardraft_Dev_MuzzleCheckSelfTest._Running_k__BackingField = true;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo;
				}
				pWVar4.static_fields._Failures_k__BackingField = 0;
				pSVar5 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar5,"=== Muzzle check self-test ===\n");
				if (__this_02 != null) {
					ppSVar17 = &__this_02.report;
					*ppSVar17 = pSVar5;
					func_0x026009b8(ppSVar17,pSVar5);
					pWVar6 = Wardraft_Weapons_MuzzleCheckSettings.Get();
					ppWVar19 = &this._settings_5__2;
					*ppWVar19 = pWVar6;
					func_0x026009b8(ppWVar19,pWVar6);
					pWVar6 = *ppWVar19;
					if (pWVar6 != null) {
						pSVar5 = *ppSVar17;
						SStack_70._list = *(System_Collections_Generic_List_T__o **)&pWVar6.rightShoulderOffset;
						SStack_70._index = (int)(pWVar6.rightShoulderOffset).z;
						pIVar7 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_70);
						if (*ppWVar19 != null) {
							fStack_54 = (*ppWVar19).muzzleCheckRadius;
							arg1 = func_0x02600b74(float_TypeInfo,&fStack_54);
							if (*ppWVar19 != null) {
								iStack_58 = UnityEngine_LayerMask.get_value(&(*ppWVar19).worldLayers);
								arg2 = func_0x02600b74(int_TypeInfo,&iStack_58);
								pSVar8 = System_String.Format("Settings: shoulder offset {0}, radius {1}, world layers {2}",pIVar7,arg1,arg2);
								if (pSVar5 != null) {
									System_Text_StringBuilder.AppendLine(pSVar5,pSVar8);
									Wardraft_Dev_MuzzleCheckSelfTest.BuildGeometry(__this_02);
									__this_00 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(__this_00,"__TestHead");
									if (__this_00 != null) {
										pUVar9 = UnityEngine_GameObject.get_transform(__this_00);
										ppUVar18 = &__this_02.head;
										*ppUVar18 = pUVar9;
										func_0x026009b8(ppUVar18,pUVar9);
										Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar18;
										func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
										pWVar10 = Wardraft_Dev_MuzzleCheckSelfTest.MakeHand("__TestGunHand",5);
										__this_02.hand = pWVar10;
										func_0x026009b8();
										pWVar10 = Wardraft_Dev_MuzzleCheckSelfTest.MakeHand("__TestOtherHand",4);
										__this_02.otherHand = pWVar10;
										func_0x026009b8(&__this_02.otherHand,pWVar10);
										__this_01 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
										UnityEngine_WaitForFixedUpdate.ctor(__this_01);
										this.__2__current = __this_01;
										func_0x026009b8(&this.__2__current,__this_01);
										this.__1__state = 1;
										return true;
									}
								}
							}
						}
					}
				}
				goto LAB_02a74b98;
			}
			this.__1__state = -1;
			if (__this_02 == null) goto LAB_02a74b98;
			Wardraft_Dev_MuzzleCheckSelfTest.GarbageCheck(__this_02,this._settings_5__2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 =  UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Gun>__);
			this.__7__wrap2 = pWVar11;
			func_0x026009b8(&this.__7__wrap2,pWVar11);
			uVar15 = 0;
			this.__7__wrap3 = 0;
			method = extraout_x1_00;
		}
		ppWVar12 = &this.__7__wrap2;
		pWVar11 = *ppWVar12;
		if (pWVar11 != null) {
			uVar2 = (uint)pWVar11.Length;
			if ((int)uVar15 < (int)uVar2) {
				if (uVar2 <= uVar15) {
					ThrowIndexOutOfRangeException(ppWVar12,method);
				}
				if (__this_02 != null) {
					pSVar13 = Wardraft_Dev_MuzzleCheckSelfTest.TestGun(__this_02,pWVar11[(int)uVar15]);
					this.__2__current = pSVar13;
					func_0x026009b8(&this.__2__current,pSVar13);
					this.__1__state = 2;
					return true;
				}
			}
			else {
				*ppWVar12 = 0x0;
				func_0x026009b8(ppWVar12,0);
				Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
				func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
				if ((__this_02 != null) && (__this_02.temp != null)) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_70,__this_02.temp,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
					SStack_50._version = SStack_70._version;
					SStack_50._index = SStack_70._index;
					SStack_50._list = SStack_70._list;
					SStack_50._current = SStack_70._current;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar7 = SStack_50._current, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pIVar7,null);
						if (bVar3) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pIVar7);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
					pSVar16 = __this_02.temp;
					if (pSVar16 != null) {
						iVar1 = pSVar16._size;
						pSVar16._size = 0;
						pSVar16._version = pSVar16._version + 1;
						if (0 < iVar1) {
							System_Array.Clear(pSVar16._items,0,iVar1);
						}
						if (__this_02.head != null) {
							pUVar14 =  UnityEngine_Component.get_gameObject(__this_02.head);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							UnityEngine_Object.Destroy(pUVar14);
							if (__this_02.hand != null) {
								pUVar14 =  UnityEngine_Component.get_gameObject(__this_02.hand);
								UnityEngine_Object.Destroy(pUVar14);
								if (__this_02.otherHand != null) {
									pUVar14 =  UnityEngine_Component.get_gameObject(__this_02.otherHand);
									UnityEngine_Object.Destroy(pUVar14);
									pSVar5 = __this_02.report;
									if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar8 = "RESULT: ALL PASSED";
									if (Wardraft_Dev_MuzzleCheckSelfTest. _Failures_k__BackingField != 0) {
										if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										SStack_70._list =  CONCAT44(SStack_70._list._4_4_, Wardraft_Dev_MuzzleCheckSelfTest. _Failures_k__BackingField);
										pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_70);
										pSVar8 = System_String.Format("RESULT: {0} FAILED",pIVar7);
									}
									if (pSVar5 != null) {
										System_Text_StringBuilder.AppendLine(pSVar5,pSVar8);
										pSVar5 = __this_02.report;
										if (pSVar5 != null) {
											pSVar8 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
											if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo);
											}
											if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_MuzzleCheckSelfTest. _LastReport_k__BackingField = pSVar8;
											func_0x026009b8(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields,pSVar8);
											if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar8 = Wardraft_Dev_MuzzleCheckSelfTest. _LastReport_k__BackingField;
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar8);
											if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo);
											}
											Wardraft_Dev_MuzzleCheckSelfTest. _Running_k__BackingField = false;
											return false;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02a74b98:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleCheckSelfTest_<Test>d__28_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleCheckSelfTest.<TestGun>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1291
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public MuzzleCheckSelfTest <>4__this; // 0x28
	private GunData <data>5__2; // 0x30
	private Grabbable <grabbable>5__3; // 0x38
	private Transform <muzzle>5__4; // 0x40
	private MagazineWell <well>5__5; // 0x48
	private Vector3 <startPos>5__6; // 0x50
	private Quaternion <startRot>5__7; // 0x5C
	private Magazine <mag>5__8; // 0x70
	private Vector3 <magPos>5__9; // 0x78
	private Quaternion <magRot>5__10; // 0x84
	private TubeMagazine <tube>5__11; // 0x98
	private int <tubeBefore>5__12; // 0xA0
	private int <selectorBefore>5__13; // 0xA4
	private Vector3 <muzzleInHand>5__14; // 0xA8
	private Vector3 <boreInHand>5__15; // 0xB4
	private Quaternion <down>5__16; // 0xC0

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
		byte bVar2;
		ushort uVar3;
		long lVar4;
		UnityEngine_Vector3_o gripPos;
		UnityEngine_Vector3_o gripPos_00;
		UnityEngine_Vector3_o gripPos_01;
		UnityEngine_Vector3_o gripPos_02;
		UnityEngine_Vector3_o gripPos_03;
		UnityEngine_Quaternion_o gripRot;
		UnityEngine_Quaternion_o gripRot_00;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		Wardraft_Weapons_MagazineWell_c *pWVar9;
		UnityEngine_Transform_c *pUVar10;
		bool bVar11;
		int iVar12;
		System_Object_array *args;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Network_Items_ItemNetwork_o *pWVar14;
		System_Collections_IEnumerator_o *pSVar15;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar16;
		System_String_o *pSVar17;
		System_Reflection_FieldInfo_o *pSVar18;
		UnityEngine_Object_o *y;
		VirtualInvokeData *pVVar19;
		Il2CppObject *pIVar20;
		Il2CppObject *arg1;
		long *plVar21;
		undefined8 *puVar22;
		UnityEngine_Transform_o *pUVar23;
		undefined8 uVar24;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Interaction_Grabbable_o *pWVar25;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar26;
		undefined4 uVar29;
		undefined4 uVar30;
		System_Collections_Generic_List_Magazine__c *pSVar27;
		long lVar28;
		ulong uVar31;
		int *piVar32;
		Wardraft_Dev_MuzzleCheckSelfTest_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar33;
		Wardraft_Interaction_Grabbable_o **ppWVar34;
		Wardraft_Weapons_TubeMagazine_o *pWVar35;
		Wardraft_Weapons_FireSelector_o *pWVar36;
		Wardraft_Weapons_MagazineWell_o *pWVar37;
		Wardraft_Weapons_Magazine_o *pWVar38;
		UnityEngine_Rigidbody_o *pUVar39;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar40;
		Wardraft_Weapons_Gun_o *pWVar41;
		Wardraft_Weapons_Magazine_o **ppWVar42;
		System_Text_StringBuilder_o *pSVar43;
		Wardraft_Weapons_Revolver_o *pWVar44;
		Wardraft_Weapons_GunData_o **ppWVar45;
		Wardraft_Interaction_HandGrabber_o *pWVar46;
		Wardraft_Weapons_Magazine_o *y_00;
		Wardraft_Weapons_TubeMagazine_o **ppWVar47;
		System_Collections_Generic_List_Magazine__o *pSVar48;
		UnityEngine_Object_o *x;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		UnityEngine_Vector3_o headPos;
		UnityEngine_Vector3_o headPos_00;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o start;
		UnityEngine_Vector3_o headPos_01;
		UnityEngine_Vector3_o headPos_02;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o headPos_03;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o UVar58;
		UnityEngine_Vector3_o end;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		undefined1 auStack_e0 [4];
		undefined1 auStack_dc [4];
		undefined8 uStack_d8;
		undefined7 uStack_d0;
		undefined1 uStack_c9;
		undefined7 uStack_c8;
		undefined8 uStack_c0;
		undefined7 uStack_b8;
		undefined4 uStack_b1;
		long lStack_a8;

		lVar4 = tpidr_el0;
		lStack_a8 = *(long *)(lVar4 + 0x28);
		if (0xc < (uint)this.__1__state) goto LAB_02a76354;
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.gun == null) goto LAB_02a76e60;
			ppWVar45 = &this._data_5__2;
			*ppWVar45 = this.gun.data;
			func_0x026009b8(ppWVar45);
			if ((__this_00 == null) || (this.gun == null)) goto LAB_02a76e60;
			pSVar43 = __this_00.report;
			pSVar17 = UnityEngine_Object.get_name(this.gun);
			if (*ppWVar45 == null) goto LAB_02a76e60;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,(*ppWVar45).fireMode);
			pIVar20 = func_0x02600b74(Wardraft_Weapons_FireMode_TypeInfo,&uStack_d8);
			pSVar17 = System_String.Format("\n--- {0} ({1}) ---",pSVar17,pIVar20);
			if (pSVar43 == null) goto LAB_02a76e60;
			System_Text_StringBuilder.AppendLine(pSVar43,pSVar17);
			if (this.gun == null) goto LAB_02a76e60;
			pWVar25 =  UnityEngine_Component.GetComponent<object>(this.gun,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
			ppWVar34 = &this._grabbable_5__3;
			*ppWVar34 = pWVar25;
			func_0x026009b8(ppWVar34,pWVar25);
			if (*ppWVar34 == null) goto LAB_02a76e60;
			bVar11 = Wardraft_Interaction_Grabbable.get_IsHeld(*ppWVar34);
			if (!bVar11) {
				pWVar25 = *ppWVar34;
				if (pWVar25 == null) goto LAB_02a76e60;
				if (((pWVar25._IsStowed_k__BackingField == false) && (pWVar25._IsAttached_k__BackingField == false)) && (pWVar25._HeldElsewhere_k__BackingField == false)) {
					if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar18 = Wardraft_Dev_MuzzleCheckSelfTest.MuzzleField;
					if (pSVar18 == null) goto LAB_02a76e60;
					pWVar37 =  (*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,this.gun,(pSVar18.klass.vtable)._25_unknown.method);
					pUVar10 = UnityEngine_Transform_TypeInfo;
					if (pWVar37 == null) {
						this._muzzle_5__4 = 0x0;
					}
					else {
						bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if ((((pWVar37.klass)._2).naturalAligment < bVar2) || (((pWVar37.klass)._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) goto code_r0x02a76d44;
						this._muzzle_5__4 = pWVar37;
						if ((((pWVar37.klass)._2).naturalAligment < bVar2) || (((pWVar37.klass)._2).typeHierarchy[(ulong)bVar2 - 1] != pUVar10)) goto code_r0x02a76d44;
					}
					func_0x026009b8(&this._muzzle_5__4,pWVar37);
					pSVar18 = Wardraft_Dev_MuzzleCheckSelfTest.WellField;
					if (pSVar18 == null) goto LAB_02a76e60;
					pWVar37 =  (*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,this.gun,(pSVar18.klass.vtable)._25_unknown.method);
					pWVar9 = Wardraft_Weapons_MagazineWell_TypeInfo;
					if (pWVar37 == null) {
						this._well_5__5 = 0x0;
					}
					else {
						bVar2 = (Wardraft_Weapons_MagazineWell_TypeInfo._2).naturalAligment;
						if ((((pWVar37.klass)._2).naturalAligment < bVar2) || (((pWVar37.klass)._2).typeHierarchy[(ulong)bVar2 - 1] != Wardraft_Weapons_MagazineWell_TypeInfo)) {
		code_r0x02a76d44:
							ThrowInvalidCastException(pWVar37);
						}
						this._well_5__5 = pWVar37;
						if ((((pWVar37.klass)._2).naturalAligment < bVar2) || (((pWVar37.klass)._2).typeHierarchy[(ulong)bVar2 - 1] != pWVar9)) goto code_r0x02a76d44;
					}
					func_0x026009b8(&this._well_5__5,pWVar37);
					if ((this.gun == null) || (pUVar13 = UnityEngine_Component.get_transform(this.gun), pUVar13 == null)) goto LAB_02a76e60;
					UVar56 = UnityEngine_Transform.get_position(pUVar13);
					pWVar41 = this.gun;
					(this._startPos_5__6).x = UVar56.x;
					(this._startPos_5__6).y = UVar56.y;
					(this._startPos_5__6).z = UVar56.z;
					if ((pWVar41 == null) || (pUVar13 = UnityEngine_Component.get_transform(pWVar41), pUVar13 == null)) goto LAB_02a76e60;
					UVar58 = UnityEngine_Transform.get_rotation(pUVar13);
					(this._startRot_5__7).x = UVar58.x;
					(this._startRot_5__7).y = UVar58.y;
					(this._startRot_5__7).z = UVar58.z;
					(this._startRot_5__7).w = UVar58.w;
					if (__this_00.hand == null) goto LAB_02a76e60;
					pUVar13 = UnityEngine_Component.get_transform(__this_00.hand);
					pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
					fVar55 = (pWVar26.Origin).x;
					fVar53 = (pWVar26.Origin).y;
					fVar54 = (pWVar26.Origin).z;
					if (pUVar13 == null) goto LAB_02a76e60;
					position_00.x = fVar55 + 0.0;
					position_00.y = fVar53 + 1.3;
					position_00.z = fVar54 + 0.3;
					UnityEngine_Transform.SetPositionAndRotation(pUVar13,position_00, UnityEngine_Quaternion.identityQuaternion);
					if (*ppWVar34 == null) goto LAB_02a76e60;
					Wardraft_Interaction_Grabbable.BeginInteract(*ppWVar34,__this_00.hand);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar11 = true;
					this.__1__state = 1;
					goto LAB_02a765e0;
				}
			}
			pSVar43 = __this_00.report;
			args = func_0x02600adc(object___TypeInfo,4);
			if (*ppWVar34 == null) goto LAB_02a76e60;
			bVar11 = Wardraft_Interaction_Grabbable.get_IsHeld(*ppWVar34);
			uStack_d8 = CONCAT71(uStack_d8._1_7_,bVar11);
			pIVar20 = func_0x02600b74(bool_TypeInfo,&uStack_d8);
			if (args == null) goto LAB_02a76e60;
			if ((pIVar20 != null) && (lVar28 = func_0x02600b70(pIVar20,(((args.obj).klass)._1).element_class), lVar28 == 0)) {
		code_r0x02a76e6c:
				uVar24 = func_0x02600cac();
				FUN_02600b5c(uVar24,0);
			}
			if ((int)args.Length == 0) {
		code_r0x02a76e68:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pIVar20;
			func_0x026009b8(args.m_Items,pIVar20);
			if (*ppWVar34 == null) goto LAB_02a76e60;
			uStack_c0 = CONCAT71(uStack_c0._1_7_,(*ppWVar34)._IsStowed_k__BackingField);
			pIVar20 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			if ((pIVar20 != null) && (lVar28 = func_0x02600b70(pIVar20,(((args.obj).klass)._1).element_class), lVar28 == 0)) goto code_r0x02a76e6c;
			if ((uint)args.Length < 2) goto code_r0x02a76e68;
			args[1] = pIVar20;
			func_0x026009b8(args.m_Items + 1,pIVar20);
			if (*ppWVar34 == null) goto LAB_02a76e60;
			auStack_dc[0] = (*ppWVar34)._IsAttached_k__BackingField;
			pIVar20 = func_0x02600b74(bool_TypeInfo,auStack_dc);
			if ((pIVar20 != null) && (lVar28 = func_0x02600b70(pIVar20,(((args.obj).klass)._1).element_class), lVar28 == 0)) goto code_r0x02a76e6c;
			if ((uint)args.Length < 3) goto code_r0x02a76e68;
			args[2] = pIVar20;
			func_0x026009b8(args.m_Items + 2,pIVar20);
			if (*ppWVar34 == null) goto LAB_02a76e60;
			auStack_e0[0] = (*ppWVar34)._HeldElsewhere_k__BackingField;
			pIVar20 = func_0x02600b74(bool_TypeInfo,auStack_e0);
			if ((pIVar20 != null) && (lVar28 = func_0x02600b70(pIVar20,(((args.obj).klass)._1).element_class), lVar28 == 0)) goto code_r0x02a76e6c;
			if ((uint)args.Length < 4) goto code_r0x02a76e68;
			args[3] = pIVar20;
			func_0x026009b8(args.m_Items + 3,pIVar20);
			pSVar17 = System_String.Format("(skipped: in use - held {0}, stowed {1}, attached {2}, held elsewhere {3})",args);
			if (pSVar43 == null) goto LAB_02a76e60;
			System_Text_StringBuilder.AppendLine(pSVar43,pSVar17);
			goto LAB_02a76354;
		case 1:
			ppWVar42 = &this._mag_5__8;
			*ppWVar42 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(ppWVar42,0);
			(this._magPos_5__9).x = 0.0;
			(this._magPos_5__9).y = 0.0;
			*(undefined8 *)&(this._magPos_5__9).z = 0;
			(this._magRot_5__10).w = 0.0;
			(this._magRot_5__10).y = 0.0;
			(this._magRot_5__10).z = 0.0;
			if (__this_00 == null) goto LAB_02a76e60;
			ppWVar33 = &__this_00.spawnedMag;
			*ppWVar33 = 0x0;
			func_0x026009b8(ppWVar33,0);
			if (this.gun == null) goto LAB_02a76e60;
			ppWVar47 = &this._tube_5__11;
			*ppWVar47 = this.gun.tube;
			func_0x026009b8(ppWVar47);
			pWVar35 = *ppWVar47;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar35,null);
			if (bVar11) {
				if (*ppWVar47 == null) goto LAB_02a76e60;
				iVar12 = (*ppWVar47)._Rounds_k__BackingField;
			}
			else {
				iVar12 = 0;
			}
			this._tubeBefore_5__12 = iVar12;
			if (this.gun == null) goto LAB_02a76e60;
			pWVar36 = this.gun.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar36,null);
			pWVar41 = this.gun;
			if (bVar11) {
				if ((pWVar41 == null) || (pWVar41.selector == null)) goto LAB_02a76e60;
				this._selectorBefore_5__13 = pWVar41.selector._Index_k__BackingField;
			}
			else {
				this._selectorBefore_5__13 = 0;
				if (pWVar41 == null) goto LAB_02a76e60;
			}
			pWVar36 = pWVar41.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar11) {
				if ((this.gun == null) || (pWVar36 = this.gun.selector, pWVar36 == null)) goto LAB_02a76e60;
				bVar11 = Wardraft_Weapons_FireSelector.get_IsSafe(pWVar36);
				if (bVar11) {
					if ((this.gun == null) || (pWVar36 = this.gun.selector, pWVar36 == null)) goto LAB_02a76e60;
					Wardraft_Weapons_FireSelector.TrySetMode(pWVar36,1);
				}
			}
			pWVar37 = this._well_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar37,null);
			if (bVar11) {
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_Dev_MuzzleCheckSelfTest.AcceptedField;
				if (pSVar18 == null) goto LAB_02a76e60;
				y =  (*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,this._well_5__5,(pSVar18.klass.vtable)._25_unknown.method);
				if (y != null) {
					bVar2 = (Wardraft_Weapons_MagazineType_TypeInfo._2).naturalAligment;
					if (((y.klass._2).naturalAligment < bVar2) || ((y.klass._2).typeHierarchy[(ulong)bVar2 - 1] != Wardraft_Weapons_MagazineType_TypeInfo)) {
						ThrowInvalidCastException(y);
					}
				}
				if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar48 = Wardraft_Weapons_Magazine.all;
				if (pSVar48 == null) goto LAB_02a76e60;
				pSVar27 = pSVar48.klass;
				uVar3._0_1_ = (pSVar27._2).rank;
				uVar3._1_1_ = (pSVar27._2).minimumAlignment;
				uVar31 = (ulong)uVar3;
				if (uVar31 != 0) {
					piVar32 = &((pSVar27._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Magazine>_TypeInfo) {
							pVVar19 = &(pSVar27.vtable)._0_Equals + *piVar32;
							goto code_r0x02a76630;
						}
						uVar31 = uVar31 - 1;
						piVar32 = piVar32 + 4;
					} while (uVar31 != 0);
				}
				pVVar19 = (VirtualInvokeData *) func_0x025e35b8(pSVar48,System_Collections_Generic_IEnumerable<Magazine>_TypeInfo,0);
		code_r0x02a76630:
				plVar21 = (long *)(*pVVar19.methodPtr)(pSVar48,pVVar19.method);
				do {
					do {
						lVar28 = *plVar21;
						uVar31 = (ulong)*(ushort *)(lVar28 + 0x12e);
						if (uVar31 != 0) {
							piVar32 = (int *)(*(long *)(lVar28 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar32 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar22 = (undefined8 *)(lVar28 + (long)*piVar32 * 0x10 + 0x138);
									goto code_r0x02a766a4;
								}
								uVar31 = uVar31 - 1;
								piVar32 = piVar32 + 4;
							} while (uVar31 != 0);
						}
						puVar22 = (undefined8 *)func_0x025e35b8(plVar21,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02a766a4:
						uVar31 = (*(code *)*puVar22)(plVar21,puVar22[1]);
						if ((uVar31 & 1) == 0) goto code_r0x02a76784;
						lVar28 = *plVar21;
						uVar31 = (ulong)*(ushort *)(lVar28 + 0x12e);
						if (uVar31 != 0) {
							piVar32 = (int *)(*(long *)(lVar28 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_Magazine__c **)(piVar32 + -2) == System_Collections_Generic_IEnumerator<Magazine>_TypeInfo) {
									puVar22 = (undefined8 *)(lVar28 + (long)*piVar32 * 0x10 + 0x138);
									goto code_r0x02a76700;
								}
								uVar31 = uVar31 - 1;
								piVar32 = piVar32 + 4;
							} while (uVar31 != 0);
						}
						puVar22 = (undefined8 *) func_0x025e35b8(plVar21, System_Collections_Generic_IEnumerator<Magazine>_TypeInfo,0);
		code_r0x02a76700:
						pWVar38 = (*(code *)*puVar22)(plVar21,puVar22[1]);
						pWVar37 = pWVar38._InsertedInto_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pWVar37,null);
					} while (!bVar11);
					x = pWVar38.type;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(x,y);
				} while ((!bVar11) || (pWVar38._Rounds_k__BackingField != pWVar38.capacity));
				*ppWVar42 = pWVar38;
				func_0x026009b8(ppWVar42,pWVar38);
		code_r0x02a76784:
				if (plVar21 != (long *)0x0) {
					lVar28 = *plVar21;
					uVar31 = (ulong)*(ushort *)(lVar28 + 0x12e);
					if (uVar31 != 0) {
						piVar32 = (int *)(*(long *)(lVar28 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar32 + -2) == System_IDisposable_TypeInfo) {
								puVar22 = (undefined8 *)(lVar28 + (long)*piVar32 * 0x10 + 0x138);
								goto LAB_02a767e4;
							}
							uVar31 = uVar31 - 1;
							piVar32 = piVar32 + 4;
						} while (uVar31 != 0);
					}
					puVar22 = (undefined8 *)func_0x025e35b8(plVar21,System_IDisposable_TypeInfo,0);
		LAB_02a767e4:
					(*(code *)*puVar22)(plVar21,puVar22[1]);
				}
				if (this._well_5__5 == null) goto LAB_02a76e60;
				pWVar38 = this._well_5__5._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pWVar38,null);
				if (bVar11) {
					pWVar38 = *ppWVar42;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pWVar38,null);
					if (bVar11) {
						if (Wardraft_Network_Items_ItemNetwork._Main_k__BackingField != null) {
							pWVar41 = this.gun;
							if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar17 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar41);
							bVar11 = System_String.IsNullOrEmpty(pSVar17);
							pWVar40 = 0x0;
							if (!bVar11) {
								pWVar14 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
								if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
								fVar53 = (pWVar26.Origin).x;
								fVar54 = (pWVar26.Origin).y;
								fVar55 = (pWVar26.Origin).z;
								uStack_c0 = 0;
								uStack_b8 = 0;
								uStack_b1 = 0;
								uStack_d8 = 0;
								uStack_d0 = 0;
								uStack_c9 = 0;
								uStack_c8 = 0;
								if (pWVar14 == null) goto LAB_02a76e60;
								WStack_110.grabWith._1_7_ = 0;
								WStack_110._25_8_ = 0;
								WStack_110.holdStill = true;
								WStack_110.exactPose = true;
								WStack_110.insertMag._1_7_ = 0;
								WStack_110._1_8_ = 0;
								position.x = fVar53 + 0.3;
								position.y = fVar54 + 1.3;
								position.z = fVar55 + 0.3;
								WStack_110.chambered = false;
								WStack_110._17_3_ = 0;
								WStack_110.rounds = -1;
								WStack_110.reserve._0_1_ = 0;
								WStack_110._41_7_ = 0;
								pWVar40 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar14,pSVar17,position, UnityEngine_Quaternion. identityQuaternion,&WStack_110);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Inequality(pWVar40,null);
							if (bVar11) {
								if ((pWVar40 == null) || (pWVar40._Mag_k__BackingField == null)) goto LAB_02a76e60;
								pWVar38 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar40._Mag_k__BackingField);
								*ppWVar42 = pWVar38;
								func_0x026009b8(ppWVar42,pWVar38);
								*ppWVar33 = pWVar40;
								func_0x026009b8(ppWVar33,pWVar40);
							}
						}
					}
				}
				if (this._well_5__5 == null) goto LAB_02a76e60;
				pWVar38 = this._well_5__5._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pWVar38,null);
				if (bVar11) {
					pWVar38 = *ppWVar42;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pWVar38,null);
					if (bVar11) {
						if ((*ppWVar42 == null) || (pUVar13 = UnityEngine_Component.get_transform(*ppWVar42), pUVar13 == null)) goto LAB_02a76e60;
						UVar56 = UnityEngine_Transform.get_position(pUVar13);
						pWVar38 = this._mag_5__8;
						(this._magPos_5__9).x = UVar56.x;
						(this._magPos_5__9).y = UVar56.y;
						(this._magPos_5__9).z = UVar56.z;
						if ((pWVar38 == null) || (pUVar13 = UnityEngine_Component.get_transform(pWVar38), pUVar13 == null)) goto LAB_02a76e60;
						UVar58 = UnityEngine_Transform.get_rotation(pUVar13);
						(this._magRot_5__10).x = UVar58.x;
						(this._magRot_5__10).y = UVar58.y;
						(this._magRot_5__10).z = UVar58.z;
						(this._magRot_5__10).w = UVar58.w;
						if (__this_00.otherHand == null) goto LAB_02a76e60;
						pUVar13 = UnityEngine_Component.get_transform(__this_00.otherHand);
						if (((*ppWVar42 == null) || (pUVar23 = UnityEngine_Component.get_transform(*ppWVar42), pUVar23 == null)) || (UVar56 = UnityEngine_Transform.get_position(pUVar23), pUVar13 == null)) goto LAB_02a76e60;
						UnityEngine_Transform.set_position(pUVar13,UVar56);
						if ((*ppWVar42 == null) || (pWVar25 = (*ppWVar42)._Grabbable_k__BackingField, pWVar25 == null)) goto LAB_02a76e60;
						Wardraft_Interaction_Grabbable.BeginInteract(pWVar25,__this_00.otherHand);
						if (*ppWVar42 == null) goto LAB_02a76e60;
						pUVar13 = UnityEngine_Component.get_transform(*ppWVar42);
						if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo);
						}
						pSVar18 = Wardraft_Dev_MuzzleCheckSelfTest.SocketField;
						if ((pSVar18 == null) || (pUVar23 =  (*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,this._well_5__5, (pSVar18.klass.vtable)._25_unknown.method), pUVar23 == null)) goto LAB_02a76e60;
						bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if (((pUVar23.klass._2).naturalAligment < bVar2) || ((pUVar23.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) {
							ThrowInvalidCastException();
						}
						UVar56 = UnityEngine_Transform.get_position(pUVar23);
						if (pUVar13 == null) goto LAB_02a76e60;
						UnityEngine_Transform.set_position(pUVar13,UVar56);
						pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar20,0.35);
						this.__2__current = pIVar20;
						func_0x026009b8(&this.__2__current,pIVar20);
						iVar12 = 2;
						break;
					}
				}
				goto LAB_02a75744;
			}
			pWVar35 = *ppWVar47;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar35,null);
			if (bVar11) {
				pWVar35 = *ppWVar47;
				if (pWVar35 == null) goto LAB_02a76e60;
				Wardraft_Weapons_TubeMagazine.SetRounds(pWVar35,pWVar35.capacity);
				pWVar35 = *ppWVar47;
				if (pWVar35 == null) goto LAB_02a76e60;
				bVar11 = pWVar35._Rounds_k__BackingField == pWVar35.capacity;
				pSVar17 = "tube loaded for the test";
		LAB_02a7613c:
				Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_00,bVar11,pSVar17);
			}
			else {
				if (this.gun == null) goto LAB_02a76e60;
				pWVar44 = this.gun.revolver;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Inequality(pWVar44,null);
				if (bVar11) {
					if ((this.gun == null) || (pWVar44 = this.gun.revolver, pWVar44 == null)) goto LAB_02a76e60;
					Wardraft_Weapons_Revolver.SetAll(pWVar44,1);
					if ((this.gun == null) || (pWVar44 = this.gun.revolver, pWVar44 == null)) goto LAB_02a76e60;
					iVar12 = Wardraft_Weapons_Revolver.get_LoadedCount(pWVar44);
					bVar11 = iVar12 == 6;
					pSVar17 = "cylinder loaded for the test";
					goto LAB_02a7613c;
				}
			}
			if ((__this_00.hand == null) || (pUVar13 = UnityEngine_Component.get_transform(__this_00.hand), pUVar13 == null)) goto LAB_02a76e60;
			UVar56 = UnityEngine_Transform.get_position(pUVar13);
			if ((this.gun == null) || (pUVar13 = UnityEngine_Component.get_transform(this.gun), pUVar13 == null)) goto LAB_02a76e60;
			UVar57 = UnityEngine_Transform.get_position(pUVar13);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_00.hand == null) goto LAB_02a76e60;
			fVar53 = UVar56.x - UVar57.x;
			fVar54 = UVar56.y - UVar57.y;
			fVar55 = UVar56.z - UVar57.z;
			pUVar13 = UnityEngine_Component.get_transform(__this_00.hand);
			if (SQRT(fVar55 * fVar55 + fVar53 * fVar53 + fVar54 * fVar54) <= 0.6) {
				if ((this._muzzle_5__4 == null) || (UVar56 = UnityEngine_Transform.get_position(this._muzzle_5__4), pUVar13 == null)) goto LAB_02a76e60;
				UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar13,UVar56);
				(this._muzzleInHand_5__14).x = UVar56.x;
				(this._muzzleInHand_5__14).y = UVar56.y;
				(this._muzzleInHand_5__14).z = UVar56.z;
				if (__this_00.hand == null) goto LAB_02a76e60;
				pUVar13 = UnityEngine_Component.get_transform(__this_00.hand);
				if ((this.gun == null) || (UVar56 = Wardraft_Weapons_Gun.get_BoreTip(this.gun), pUVar13 == null)) goto LAB_02a76e60;
				UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar13,UVar56);
				(this._boreInHand_5__15).x = UVar56.x;
				(this._boreInHand_5__15).y = UVar56.y;
				(this._boreInHand_5__15).z = UVar56.z;
				pSVar43 = __this_00.report;
				fVar55 = (this._muzzleInHand_5__14).x;
				fVar54 = (this._muzzleInHand_5__14).y;
				fVar53 = (this._muzzleInHand_5__14).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_d8 = CONCAT44(uStack_d8._4_4_,SQRT(fVar55 * fVar55 + fVar54 * fVar54 + fVar53 * fVar53));
				pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_d8);
				fVar55 = (this._boreInHand_5__15).x;
				fVar54 = (this._boreInHand_5__15).y;
				fVar53 = (this._boreInHand_5__15).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_c0 = CONCAT44(uStack_c0._4_4_,SQRT(fVar55 * fVar55 + fVar54 * fVar54 + fVar53 * fVar53));
				arg1 = func_0x02600b74(float_TypeInfo,&uStack_c0);
				pSVar17 = System_String.Format("Grip -> muzzle: {0:F3} m (bore tip {1:F3} m)",pIVar20,arg1);
				if (pSVar43 == null) goto LAB_02a76e60;
				System_Text_StringBuilder.AppendLine(pSVar43,pSVar17);
				pWVar41 = this.gun;
				if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				fVar53 = (pWVar26.Origin).x;
				fVar54 = (pWVar26.Origin).y;
				fVar55 = (pWVar26.Origin).z;
				fVar49 = fVar53 + -10.0;
				fVar50 = fVar54 + 1.6;
				fVar51 = fVar55 + 0.0;
				if (cRam0000000005e09066 == '\0') {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
					pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
					fVar53 = (pWVar26.Origin).x;
					fVar54 = (pWVar26.Origin).y;
					fVar55 = (pWVar26.Origin).z;
				}
				gripPos_03.y = fVar54 + 1.3;
				gripPos_03.x = fVar53 + -9.75;
				gripPos_03.z = fVar55 + 0.35;
				headPos_03.y = fVar50;
				headPos_03.x = fVar49;
				headPos_03.z = fVar51;
				pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Open air",true,headPos_03, UnityEngine_Quaternion.identityQuaternion, gripPos_03, UnityEngine_Quaternion.identityQuaternion,NAN, NAN,false);
				this.__2__current = pSVar15;
				func_0x026009b8(&this.__2__current,pSVar15);
				iVar12 = 3;
				goto code_r0x02a765dc;
			}
			if (pUVar13 == null) goto LAB_02a76e60;
			UVar56 = UnityEngine_Transform.get_position(pUVar13);
			if ((this.gun == null) || (pUVar13 = UnityEngine_Component.get_transform(this.gun), pUVar13 == null)) goto LAB_02a76e60;
			UVar57 = UnityEngine_Transform.get_position(pUVar13);
			fVar55 = UVar56.x - UVar57.x;
			fVar54 = UVar56.y - UVar57.y;
			fVar53 = UVar56.z - UVar57.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uStack_d8 = CONCAT44(uStack_d8._4_4_,SQRT(fVar53 * fVar53 + fVar55 * fVar55 + fVar54 * fVar54));
			pIVar20 = func_0x02600b74(float_TypeInfo,&uStack_d8);
			pSVar17 = System_String.Format("the test hand holds the gun (gun is {0:F1} m away)",pIVar20);
			Wardraft_Dev_MuzzleCheckSelfTest.Check(__this_00,false,pSVar17);
			pWVar25 = this._grabbable_5__3;
			pWVar46 = __this_00.hand;
			if (pWVar25 == null) goto LAB_02a76e60;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar25,pWVar46,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			goto LAB_02a76354;
		case 2:
			this.__1__state = -1;
			if (((__this_00 == null) || (this._mag_5__8 == null)) || (__this_00.otherHand == null)) goto LAB_02a76e60;
			Wardraft_Interaction_HandGrabber.ClearHeld(__this_00.otherHand,  this._mag_5__8._Grabbable_k__BackingField);
		LAB_02a75744:
			if (this._well_5__5 == null) goto LAB_02a76e60;
			pWVar38 = this._well_5__5._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar38,null);
			pSVar17 = "mag loaded for the test";
			if (__this_00 == null) goto LAB_02a76e60;
			goto LAB_02a7613c;
		case 3:
			this.__1__state = -1;
			pWVar41 = this.gun;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			fVar50 = (pWVar26.Origin).x;
			fVar49 = (pWVar26.Origin).y;
			fVar51 = (pWVar26.Origin).z;
			fVar53 = fVar49;
			fVar54 = fVar51;
			fVar55 = fVar50;
			if (cRam0000000005e09066 == '\0') {
				func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo,method);
				cRam0000000005e09066 = '\x01';
				pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				fVar55 = (pWVar26.Origin).x;
				fVar53 = (pWVar26.Origin).y;
				fVar54 = (pWVar26.Origin).z;
			}
			if (__this_00 == null) goto LAB_02a76e60;
			headPos_00.y = fVar49 + 1.6;
			headPos_00.x = fVar50 + 0.0;
			headPos_00.z = fVar51 + 0.0;
			gripPos_00.y = fVar53 + 1.35;
			gripPos_00.x = fVar55 + 0.25;
			gripPos_00.z = fVar54 + 0.75;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Through wall (arm through)",false,headPos_00, UnityEngine_Quaternion.identityQuaternion, gripPos_00, UnityEngine_Quaternion.identityQuaternion,0.55,NAN,false);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 4;
			break;
		case 4:
			this.__1__state = -1;
			fVar53 = (this._muzzleInHand_5__14).z;
			pWVar41 = this.gun;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			fVar51 = (pWVar26.Origin).x;
			fVar50 = (pWVar26.Origin).y;
			fVar52 = (pWVar26.Origin).z;
			fVar54 = fVar50;
			fVar55 = fVar52;
			fVar49 = fVar51;
			if (cRam0000000005e09066 == '\0') {
				func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo,method);
				cRam0000000005e09066 = '\x01';
				pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				fVar49 = (pWVar26.Origin).x;
				fVar54 = (pWVar26.Origin).y;
				fVar55 = (pWVar26.Origin).z;
			}
			if (__this_00 == null) goto LAB_02a76e60;
			headPos.x = fVar51 + 0.0;
			headPos.z = fVar52 + 0.0;
			headPos.y = fVar50 + 1.6;
			gripPos.y = fVar54 + 1.35;
			gripPos.x = fVar49 + 0.25;
			gripPos.z = fVar53 * -0.5 + 0.55 + fVar55;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Barrel pushed into wall",false,headPos, UnityEngine_Quaternion.identityQuaternion,gripPos, UnityEngine_Quaternion.identityQuaternion,0.55,NAN,false);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 5;
			break;
		case 5:
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			fVar53 = (pWVar26.Origin).x;
			fVar54 = (pWVar26.Origin).y;
			fVar55 = (pWVar26.Origin).z;
			pWVar16 = Wardraft_Weapons_MuzzleCheckSettings.Get();
			if (pWVar16 == null) goto LAB_02a76e60;
			fVar49 = fVar53 + 9.85;
			fVar53 = fVar53 + 10.3;
			fVar50 = fVar54 + 1.6;
			fVar54 = fVar54 + 1.38;
			fVar51 = fVar55 + 0.0;
			fVar55 = fVar55 + 0.6;
			iVar12 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar16.worldLayers).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			start.y = fVar50;
			start.x = fVar49;
			start.z = fVar51;
			end.y = fVar54;
			end.x = fVar53;
			end.z = fVar55;
			bVar11 = UnityEngine_Physics.Linecast(start,end,iVar12,1);
			if (__this_00 == null) goto LAB_02a76e60;
			pSVar43 = __this_00.report;
			ppSVar1 = &"BLOCKED";
			if (!bVar11) {
				ppSVar1 = &"clear";
			}
			pSVar17 = System_String.Concat("  (corner setup: a head->grip line would be ",*ppSVar1,")");
			if (pSVar43 == null) goto LAB_02a76e60;
			System_Text_StringBuilder.AppendLine(pSVar43,pSVar17);
			pWVar41 = this.gun;
			gripPos_01.y = fVar54;
			gripPos_01.x = fVar53;
			gripPos_01.z = fVar55;
			headPos_01.y = fVar50;
			headPos_01.x = fVar49;
			headPos_01.z = fVar51;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Blind-fire around corner",true,headPos_01, UnityEngine_Quaternion.identityQuaternion, gripPos_01, UnityEngine_Quaternion.identityQuaternion,NAN,NAN, false);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 6;
			goto code_r0x02a765dc;
		case 6:
			this.__1__state = -1;
			UVar58 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3f860a92));
			(this._down_5__16).x = UVar58.x;
			(this._down_5__16).y = UVar58.y;
			(this._down_5__16).z = UVar58.z;
			(this._down_5__16).w = UVar58.w;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			pWVar41 = this.gun;
			fVar54 = (pWVar26.Origin).x;
			fVar53 = (pWVar26.Origin).y;
			fVar55 = (pWVar26.Origin).z;
			UVar58 = UnityEngine_Quaternion.identityQuaternion;
			UVar56 = UnityEngine_Quaternion.op_Multiply(this._down_5__16,this._boreInHand_5__15);
			if (__this_00 == null) goto LAB_02a76e60;
			uVar30 = (this._down_5__16).z;
			uVar7 = (this._down_5__16).x;
			uVar8 = (this._down_5__16).y;
			gripRot_00.y = (float)uVar8;
			gripRot_00.x = (float)uVar7;
			gripPos_02.y = (fVar53 + 0.07) - UVar56.y;
			gripPos_02.x = (fVar54 + -9.7) - UVar56.x;
			gripPos_02.z = (fVar55 + 0.5) - UVar56.z;
			gripRot_00.z = (float)uVar30;
			gripRot_00.w = (this._down_5__16).w;
			headPos_02.y = fVar53 + 1.6;
			headPos_02.x = fVar54 + -10.0;
			headPos_02.z = fVar55 + 0.0;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Muzzle in the floor",false,headPos_02,UVar58,gripPos_02, gripRot_00,NAN,0.1,false);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 7;
			break;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			pWVar26 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
			pWVar41 = this.gun;
			fVar54 = (pWVar26.Origin).x;
			fVar53 = (pWVar26.Origin).y;
			fVar55 = (pWVar26.Origin).z;
			UVar58 = UnityEngine_Quaternion.identityQuaternion;
			UVar56 = UnityEngine_Quaternion.op_Multiply(this._down_5__16,this._boreInHand_5__15);
			if (__this_00 == null) goto LAB_02a76e60;
			uVar29 = (this._down_5__16).z;
			uVar5 = (this._down_5__16).x;
			uVar6 = (this._down_5__16).y;
			gripRot.y = (float)uVar6;
			gripRot.x = (float)uVar5;
			UVar57.y = (fVar53 + 0.104) - UVar56.y;
			UVar57.x = (fVar54 + -9.7) - UVar56.x;
			UVar57.z = (fVar55 + 0.5) - UVar56.z;
			gripRot.z = (float)uVar29;
			gripRot.w = (this._down_5__16).w;
			UVar56.y = fVar53 + 1.6;
			UVar56.x = fVar54 + -10.0;
			UVar56.z = fVar55 + 0.0;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.Shot(__this_00,pWVar41,"Muzzle resting on the floor (4 mm)",false,UVar56,UVar58,UVar57,gripRot, NAN,0.1,true);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 8;
		code_r0x02a765dc:
			bVar11 = true;
			this.__1__state = iVar12;
			goto LAB_02a765e0;
		case 8:
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_02a76e60;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.BarrelThroughRail(__this_00,this.gun);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if (this._data_5__2 == null) goto LAB_02a76e60;
			if (this._data_5__2.fireMode != 1) goto code_r0x02a75e00;
			if (this.gun == null) goto LAB_02a76e60;
			pWVar36 = this.gun.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar11) {
				if ((this.gun == null) || (pWVar36 = this.gun.selector, pWVar36 == null)) goto LAB_02a76e60;
				Wardraft_Weapons_FireSelector.TrySetMode(pWVar36,2);
			}
			if (__this_00 == null) goto LAB_02a76e60;
			pSVar15 = Wardraft_Dev_MuzzleCheckSelfTest.FullAutoThroughWall(__this_00,this.gun);
			this.__2__current = pSVar15;
			func_0x026009b8(&this.__2__current,pSVar15);
			iVar12 = 10;
			break;
		case 10:
			this.__1__state = -1;
		code_r0x02a75e00:
			if (__this_00 == null) goto LAB_02a76e60;
			Wardraft_Dev_MuzzleCheckSelfTest.SetTrigger(__this_00,0.0);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_02a76e60;
			pWVar25 = this._grabbable_5__3;
			pWVar46 = __this_00.hand;
			if (pWVar25 == null) goto LAB_02a76e60;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar25,pWVar46,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pWVar35 = this._tube_5__11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar35,null);
			if (bVar11) {
				if (this._tube_5__11 == null) goto LAB_02a76e60;
				Wardraft_Weapons_TubeMagazine.SetRounds(this._tube_5__11,this._tubeBefore_5__12);
			}
			if (this.gun == null) goto LAB_02a76e60;
			pWVar36 = this.gun.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar11) {
				if ((this.gun == null) || (pWVar36 = this.gun.selector, pWVar36 == null)) goto LAB_02a76e60;
				Wardraft_Weapons_FireSelector.SetFromNetwork(pWVar36,this._selectorBefore_5__13,false);
			}
			pWVar37 = this._well_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar37,null);
			if (bVar11) {
				if (this._well_5__5 == null) goto LAB_02a76e60;
				pWVar38 = this._well_5__5._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Inequality(pWVar38,null);
				if (bVar11) {
					pWVar38 = this._mag_5__8;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pWVar38,null);
					if (bVar11) {
						if (this._well_5__5 == null) goto LAB_02a76e60;
						pWVar38 = this._well_5__5._Current_k__BackingField;
						y_00 = this._mag_5__8;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pWVar38,y_00);
						if (bVar11) {
							pWVar37 = this._well_5__5;
							if (pWVar37 == null) goto LAB_02a76e60;
							Wardraft_Weapons_MagazineWell.Eject(pWVar37,UnityEngine_Vector3.zeroVector);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar12 = 0xc;
							break;
						}
					}
				}
			}
			goto code_r0x02a75530;
		case 0xc:
			this.__1__state = -1;
			if ((this._mag_5__8 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._mag_5__8), pUVar13 == null)) goto LAB_02a76e60;
			UnityEngine_Transform.SetPositionAndRotation(pUVar13,this._magPos_5__9,this._magRot_5__10);
			if ((this._mag_5__8 == null) || (pWVar25 = this._mag_5__8._Grabbable_k__BackingField, pWVar25 == null)) goto LAB_02a76e60;
			pUVar39 = pWVar25.body;
			if ((pUVar39 == null) || (UnityEngine_Rigidbody.set_velocity(pUVar39,UnityEngine_Vector3.zeroVector), __this_00 == null)) goto LAB_02a76e60;
		code_r0x02a75530:
			ppWVar33 = &__this_00.spawnedMag;
			pWVar40 = *ppWVar33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar40,null);
			if (bVar11) {
				pWVar14 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
				if (pWVar14 != null) {
					Wardraft_Network_Items_ItemNetwork.Despawn(pWVar14,*ppWVar33);
				}
				*ppWVar33 = 0x0;
				func_0x026009b8(ppWVar33,0);
			}
			if ((this.gun == null) || (pUVar13 = UnityEngine_Component.get_transform(this.gun), pUVar13 == null)) {
		LAB_02a76e60:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.SetPositionAndRotation(pUVar13,this._startPos_5__6,this._startRot_5__7);
			if (this._grabbable_5__3 == null) goto LAB_02a76e60;
			pUVar39 = this._grabbable_5__3.body;
			if (pUVar39 == null) goto LAB_02a76e60;
			UnityEngine_Rigidbody.set_velocity(pUVar39,UnityEngine_Vector3.zeroVector);
			if (this._grabbable_5__3 == null) goto LAB_02a76e60;
			pUVar39 = this._grabbable_5__3.body;
			if (pUVar39 == null) goto LAB_02a76e60;
			UnityEngine_Rigidbody.set_angularVelocity(pUVar39,UnityEngine_Vector3.zeroVector);
		LAB_02a76354:
			bVar11 = false;
			goto LAB_02a765e0;
		}
		this.__1__state = iVar12;
		bVar11 = true;
		LAB_02a765e0:
		if (*(long *)(lVar4 + 0x28) == lStack_a8) {
			return bVar11;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleCheckSelfTest_<TestGun>d__32_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MuzzleCheckSelfTest : MonoBehaviour // TypeDefIndex: 1292
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly Vector3 Origin; // 0x10
	private const float WallNearZ = 0.55;
	private const float FloorTopY = 0.1;
	private static readonly PropertyInfo TriggerProperty; // 0x20
	private static readonly PropertyInfo ChamberedProperty; // 0x28
	private static readonly FieldInfo HandNodeField; // 0x30
	private static readonly FieldInfo MuzzleField; // 0x38
	private static readonly FieldInfo WellField; // 0x40
	private static readonly FieldInfo SocketField; // 0x48
	private static readonly FieldInfo AcceptedField; // 0x50
	private StringBuilder report; // 0x20
	private readonly List<GameObject> temp; // 0x28
	private Transform head; // 0x30
	private HandGrabber hand; // 0x38
	private HandGrabber otherHand; // 0x40
	private NetworkedGrabbable spawnedMag; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleCheckSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleCheckSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleCheckSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleCheckSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleCheckSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleCheckSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MuzzleCheckSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MuzzleCheckSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(MuzzleCheckSelfTest.<Test>d__28))]
	private IEnumerator Test()
	{
		Wardraft_Dev_MuzzleCheckSelfTest__Test_d__28_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleCheckSelfTest_<Test>d__28_TypeInfo,method);
		Wardraft_Dev_MuzzleCheckSelfTest_<Test>d__28.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void BuildGeometry()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_String_o *value;
		UnityEngine_GameObject_o **ppUVar6;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		System_Collections_Generic_List_GameObject__o *pSVar8;
		MethodInfo *in_x2;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar9;
		UnityEngine_GameObject_array *pUVar10;
		UnityEngine_Vector3_o localCenter;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;

		localCenter.z = 0.6;
		localCenter.x = 0.0;
		localCenter.y = 1.5;
		size.z = 0.1;
		size.x = 3.0;
		size.y = 3.0;
		Wardraft_Dev_MuzzleCheckSelfTest.Box(this,"__TestWall",localCenter,size,in_x2);
		size_00.z = 3.0;
		size_00.x = 3.0;
		size_00.y = 0.2;
		Wardraft_Dev_MuzzleCheckSelfTest.Box(this,"__TestFloor",(UnityEngine_Vector3_o)ZEXT412(0xc1200000),size_00,in_x2);
		value = "__TestCorner";
		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,value);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo);
			}
			if (pUVar7 != null) {
				pWVar9 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				value_00.z = (pWVar9.Origin).z + 0.35;
				value_00.y = (pWVar9.Origin).y + 1.5;
				value_00.x = (pWVar9.Origin).x + 8.6;
				UnityEngine_Transform.set_position(pUVar7,value_00);
				pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar7 != null) {
					value_01.z = 0.1;
					value_01.x = 3.0;
					value_01.y = 3.0;
					UnityEngine_Transform.set_localScale(pUVar7,value_01);
					pMVar5 = Method_System_Collections_Generic_List<GameObject>_Add__;
					pSVar8 = this.temp;
					if (pSVar8 != null) {
						pUVar10 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pUVar10 != null) {
							uVar2 = pSVar8._size;
							if (uVar2 < (uint)pUVar10.Length) {
								pSVar8._size = uVar2 + 1;
								ppUVar6 = pUVar10.m_Items + (int)uVar2;
								*ppUVar6 = __this_00;
							}
							else {
								uVar2 = pSVar8._size;
								FUN_03655e08(pSVar8,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
								pUVar10 = pSVar8._items;
								pSVar8._size = uVar2 + 1;
								ppUVar6 = pUVar10.m_Items + (int)uVar2;
								*ppUVar6 = __this_00;
							}
							if (iRam0000000006032b30 != 0) {
								puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
								do {
									cVar3 = '\x01';
									bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
									if (bVar4) {
										*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
										cVar3 = ExclusiveMonitorsStatus();
									}
								} while (cVar3 != '\0');
							}
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Box(string name, Vector3 localCenter, Vector3 size)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		UnityEngine_GameObject_o **ppUVar6;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		System_Collections_Generic_List_GameObject__o *pSVar8;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar9;
		UnityEngine_GameObject_array *pUVar10;
		UnityEngine_Vector3_o value;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo);
			}
			if (pUVar7 != null) {
				pWVar9 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
				value.z = localCenter.z + (pWVar9.Origin).z;
				value.y = localCenter.y + (pWVar9.Origin).y;
				value.x = localCenter.x + (pWVar9.Origin).x;
				UnityEngine_Transform.set_position(pUVar7,value);
				pUVar7 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar7 != null) {
					UnityEngine_Transform.set_localScale(pUVar7,size);
					pMVar5 = Method_System_Collections_Generic_List<GameObject>_Add__;
					pSVar8 = this.temp;
					if (pSVar8 != null) {
						pUVar10 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pUVar10 != null) {
							uVar2 = pSVar8._size;
							if (uVar2 < (uint)pUVar10.Length) {
								pSVar8._size = uVar2 + 1;
								ppUVar6 = pUVar10.m_Items + (int)uVar2;
								*ppUVar6 = __this_00;
							}
							else {
								uVar2 = pSVar8._size;
								FUN_03655e08(pSVar8,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
								pUVar10 = pSVar8._items;
								pSVar8._size = uVar2 + 1;
								ppUVar6 = pUVar10.m_Items + (int)uVar2;
								*ppUVar6 = __this_00;
							}
							if (iRam0000000006032b30 != 0) {
								puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
								do {
									cVar3 = '\x01';
									bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
									if (bVar4) {
										*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
										cVar3 = ExclusiveMonitorsStatus();
									}
								} while (cVar3 != '\0');
							}
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static HandGrabber MakeHand(string name, XRNode node)
	{
		UnityEngine_GameObject_o *this;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_01;
		int iStack_24;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__), __this_00 != null)) {
			UnityEngine_Behaviour.set_enabled(__this_00,false);
			if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Dev_MuzzleCheckSelfTest.HandNodeField;
			iStack_24 = node;
			value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_24);
			if (__this_01 != null) {
				System_Reflection_FieldInfo.SetValue(__this_01,__this_00,value);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleCheckSelfTest.<TestGun>d__32))]
	private IEnumerator TestGun(Gun gun)
	{
		Wardraft_Dev_MuzzleCheckSelfTest__TestGun_d__32_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleCheckSelfTest_<TestGun>d__32_TypeInfo);
		Wardraft_Dev_MuzzleCheckSelfTest_<TestGun>d__32.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.gun = gun;
			func_0x026009b8(&__this_00.gun,gun);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleCheckSelfTest.<Shot>d__34))]
	private IEnumerator Shot(Gun gun, string label, bool expectClear, Vector3 headPos, Quaternion headRot, Vector3 gripPos, Quaternion gripRot, float expectBlockZ = NaN, float expectBlockY = NaN, bool expectOverlap = False)
	{
		Wardraft_Dev_MuzzleCheckSelfTest__Shot_d__34_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleCheckSelfTest_<Shot>d__34_TypeInfo);
		Wardraft_Dev_MuzzleCheckSelfTest_<Shot>d__34.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.gun = gun;
			func_0x026009b8(&__this_00.gun,gun);
			__this_00.label = label;
			func_0x026009b8(&__this_00.label,label);
			__this_00.expectClear = expectClear;
			(__this_00.gripPos).y = gripPos.y;
			(__this_00.gripPos).z = gripPos.z;
			(__this_00.gripRot).x = gripRot.x;
			(__this_00.gripRot).y = gripRot.y;
			(__this_00.headPos).x = headPos.x;
			(__this_00.headPos).y = headPos.y;
			__this_00.expectBlockZ = expectBlockZ;
			__this_00.expectBlockY = expectBlockY;
			__this_00.expectOverlap = expectOverlap;
			(__this_00.headPos).z = headPos.z;
			(__this_00.headRot).x = headRot.x;
			(__this_00.headRot).y = headRot.y;
			(__this_00.headRot).z = headRot.z;
			(__this_00.headRot).w = headRot.w;
			(__this_00.gripPos).x = gripPos.x;
			(__this_00.gripRot).z = gripRot.z;
			(__this_00.gripRot).w = gripRot.w;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleCheckSelfTest.<BarrelThroughRail>d__35))]
	private IEnumerator BarrelThroughRail(Gun gun)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleCheckSelfTest_<BarrelThroughRail>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Weapons_Gun_o **)&__this_00[1].field_0x10 = gun;
		func_0x026009b8(&__this_00[1].field_0x10,gun);
		return __this_00;
	}

	private static int Ammo(Gun gun)
	{
		byte bVar1;
		bool bVar2;
		System_Reflection_FieldInfo_o *pSVar3;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		int iVar4;
		Wardraft_Weapons_TubeMagazine_o *x_00;
		int iVar5;
		UnityEngine_Object_o *x_01;

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
		}
		pSVar3 = Wardraft_Dev_MuzzleCheckSelfTest.WellField;
		if (pSVar3 == null) goto LAB_02a717e8;
		x =  (*(pSVar3.klass.vtable)._25_unknown.methodPtr) (pSVar3,gun,(pSVar3.klass.vtable)._25_unknown.method);
		if (x != null) {
			bVar1 = (Wardraft_Weapons_MagazineWell_TypeInfo._2).naturalAligment;
			if (((x.klass._2).naturalAligment < bVar1) || ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Weapons_MagazineWell_TypeInfo)) {
				ThrowInvalidCastException(x);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_02a717e8;
			x_01 = x[4].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
			if (!bVar2) goto LAB_02a71790;
			if (x[4].monitor == (void *)0x0) goto LAB_02a717e8;
			iVar5 = *(int *)((long)x[4].monitor + 0x30);
		}
		else {
		LAB_02a71790:
			iVar5 = 0;
		}
		if (gun != null) {
			x_00 = gun.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar2) {
				if (gun.tube == null) goto LAB_02a717e8;
				iVar4 = gun.tube._Rounds_k__BackingField;
			}
			else {
				iVar4 = 0;
			}
			return iVar4 + iVar5;
		}
		LAB_02a717e8:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleCheckSelfTest.<FullAutoThroughWall>d__37))]
	private IEnumerator FullAutoThroughWall(Gun gun)
	{
		Wardraft_Dev_MuzzleCheckSelfTest__FullAutoThroughWall_d__37_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleCheckSelfTest_<FullAutoThroughWall>d__37_TypeInfo);
		Wardraft_Dev_MuzzleCheckSelfTest_<FullAutoThroughWall>d__37.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.gun = gun;
			func_0x026009b8(&__this_00.gun,gun);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void GarbageCheck(MuzzleCheckSettings settings)
	{
		UnityEngine_Quaternion_o UVar1;
		UnityEngine_Vector3_o gripPosition;
		UnityEngine_Vector3_o gripPosition_00;
		UnityEngine_Vector3_o gripPosition_01;
		UnityEngine_Vector3_o muzzlePosition;
		UnityEngine_Vector3_o muzzlePosition_00;
		UnityEngine_Vector3_o muzzlePosition_01;
		longlong lVar2;
		longlong lVar3;
		Il2CppObject *arg0;
		System_String_o *value;
		MethodInfo *method_00;
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar4;
		System_Text_StringBuilder_o *__this_00;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Vector3_o headPosition_01;
		long lStack_e0;
		MethodInfo aMStack_d4 [4];
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		aMStack_d4[0] = (MethodInfo)0x0;
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
		fVar7 = (pWVar4.Origin).x + 0.0;
		fVar8 = (pWVar4.Origin).y + 1.6;
		fVar9 = (pWVar4.Origin).z + 0.0;
		fVar10 = fVar7 + 0.25;
		fVar6 = fVar8 + -0.25;
		UVar1 = UnityEngine_Quaternion.identityQuaternion;
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		gripPosition.y = fVar6;
		gripPosition.x = fVar10;
		gripPosition.z = fVar9 + 0.75;
		muzzlePosition.y = fVar6;
		muzzlePosition.x = fVar10;
		muzzlePosition.z = fVar9 + 0.95;
		headPosition.y = fVar8;
		headPosition.x = fVar7;
		headPosition.z = fVar9;
		Wardraft_Weapons_MuzzleCheck.Check(headPosition,UVar1,true,gripPosition,muzzlePosition,settings,&UStack_d0, (bool *)aMStack_d4);
		if ((System_GC_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar2 = System_GC.GetAllocatedBytesForCurrentThread();
		iVar5 = 200;
		do {
			UVar1 = UnityEngine_Quaternion.identityQuaternion;
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			gripPosition_00.y = fVar6;
			gripPosition_00.x = fVar10;
			gripPosition_00.z = fVar9 + 0.3;
			muzzlePosition_00.y = fVar6;
			muzzlePosition_00.x = fVar10;
			muzzlePosition_00.z = fVar9 + 0.5;
			headPosition_00.y = fVar8;
			headPosition_00.x = fVar7;
			headPosition_00.z = fVar9;
			Wardraft_Weapons_MuzzleCheck.Check(headPosition_00,UVar1,true,gripPosition_00,muzzlePosition_00,settings,&UStack_d0, (bool *)aMStack_d4);
			method_00 = aMStack_d4;
			gripPosition_01.y = fVar6;
			gripPosition_01.x = fVar10;
			gripPosition_01.z = fVar9 + 0.75;
			muzzlePosition_01.y = fVar6;
			muzzlePosition_01.x = fVar10;
			muzzlePosition_01.z = fVar9 + 0.95;
			headPosition_01.y = fVar8;
			headPosition_01.x = fVar7;
			headPosition_01.z = fVar9;
			Wardraft_Weapons_MuzzleCheck.Check(headPosition_01,UnityEngine_Quaternion.identityQuaternion, true,gripPosition_01,muzzlePosition_01,settings,&UStack_d0,(bool *)method_00);
			iVar5 = iVar5 + -1;
		} while (iVar5 != 0);
		if ((System_GC_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar3 = System_GC.GetAllocatedBytesForCurrentThread();
		__this_00 = this.report;
		lStack_e0 = lVar3 - lVar2;
		arg0 = func_0x02600b74(long_TypeInfo,&lStack_e0);
		value = System_String.Format("Garbage for 400 checks: {0} bytes",arg0);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			Wardraft_Dev_MuzzleCheckSelfTest.Check(this,lVar3 - lVar2 == 0,"no garbage per check",method_00);
			return;
		}
		ThrowNullReferenceException();
	}

	private void SetTrigger(float value)
	{
		Il2CppObject *value_00;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *obj;
		System_Reflection_PropertyInfo_o *__this_00;
		float fStack_24;

		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo,method);
		}
		obj = this.hand;
		__this_00 = Wardraft_Dev_MuzzleCheckSelfTest.TriggerProperty;
		fStack_24 = value;
		value_00 = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (__this_00 != null) {
			System_Reflection_PropertyInfo.SetValue(__this_00,obj,value_00);
			return;
		}
		ThrowNullReferenceException();
	}

	private static HashSet<Bullet> ActiveBullets()
	{
		System_Object_array *collection;
		System_Collections_Generic_HashSet_object__o *this;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		collection = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
		this =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(this,collection, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
		return this;
	}

	private static int CountNew(HashSet<Bullet> before)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		MethodInfo *extraout_x1;
		ulong uVar4;
		int iVar5;
		ulong uVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
		if (pSVar3 == null) {
		LAB_02a71fa0:
			ThrowNullReferenceException();
		}
		if ((int)pSVar3.Length < 1) {
			iVar5 = 0;
		}
		else {
			iVar5 = 0;
			uVar6 = 0;
			uVar4 = pSVar3.Length & 0xffffffff;
			do {
				if (before == null) goto LAB_02a71fa0;
				bVar2 = System_Collections_Generic_HashSet<object>.Contains(before, pSVar3[uVar6],  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
				uVar1 = (uint)pSVar3.Length;
				uVar4 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
				iVar5 = iVar5 + (~(uint)bVar2 & 1);
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		return iVar5;
	}

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		if (ok) {
			return;
		}
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Dev_MuzzleCheckSelfTest._Failures_k__BackingField;
		if ((Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_MuzzleCheckSelfTest._Failures_k__BackingField = iVar1 + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL: ",what);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GameObject__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.temp = __this_00;
		func_0x026009b8(&this.temp,__this_00);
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
		Wardraft_Dev_MuzzleCheckSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MuzzleCheckSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MuzzleCheckSelfTest_TypeInfo.static_fields;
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

