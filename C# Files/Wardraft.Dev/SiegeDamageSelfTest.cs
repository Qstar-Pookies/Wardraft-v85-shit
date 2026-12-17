// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct SiegeDamageSelfTest.Expect // TypeDefIndex: 1465
{
	// Fields
	public string label; // 0x0
	public string dataName; // 0x8
	public string libKey; // 0x10
	public string magKey; // 0x18
	public int[] body; // 0x20
	public float limb; // 0x28
	public bool headKills; // 0x2C
	public int toKill5; // 0x30
	public FireMode fire; // 0x34
	public float rpm; // 0x38
	public int mag; // 0x3C
	public int pellets; // 0x40
}

// Namespace: 
[CompilerGenerated]
private sealed class SiegeDamageSelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 1466
{
	// Fields
	public SiegeDamageSelfTest.Expect t; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__0(ItemPrefabLibrary.Entry e)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = e.key;
		pSVar8 = (this.t).libKey;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)pSVar10._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Test>b__1(ItemPrefabLibrary.Entry e)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = e.key;
		pSVar8 = (this.t).magKey;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)pSVar10._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private struct SiegeDamageSelfTest.<>c__DisplayClass22_0 // TypeDefIndex: 1467
{
	// Fields
	public GameObject holder; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class SiegeDamageSelfTest.<RealHitboxes>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1468
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SiegeDamageSelfTest <>4__this; // 0x20
	public Dictionary<string, GunData> datas; // 0x28
	private SiegeDamageSelfTest.<>c__DisplayClass22_0 <>8__1; // 0x30
	private GameObject <model>5__2; // 0x38
	private int <i>5__3; // 0x40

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
		undefined1 auVar2 [8];
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *pSVar10;
		System_Type_o *pSVar11;
		System_String_o *pSVar12;
		Il2CppObject *pIVar13;
		Il2CppClass *pIVar14;
		void *pvVar15;
		System_Collections_Generic_Dictionary_int__object__o *__this_01;
		long lVar16;
		System_Text_StringBuilder_o *__this_02;
		UnityEngine_Collider_o *__this_03;
		Wardraft_Dev_SiegeDamageSelfTest_c *pWVar17;
		long lVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		ulong uVar20;
		System_Single_array *pSVar21;
		ulong uVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		undefined8 *puVar24;
		System_Int32_array *pSVar25;
		uint uVar26;
		ulong uVar27;
		Wardraft_Dev_SiegeDamageSelfTest_Expect_array *pWVar28;
		Wardraft_Dev_SiegeDamageSelfTest___c__DisplayClass22_0_o *pWVar29;
		UnityEngine_GameObject_o **ppUVar30;
		UnityEngine_Object_o *pUVar31;
		Wardraft_Dev_SiegeDamageSelfTest_o *__this_04;
		undefined8 *puVar32;
		System_String_o *pSVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		UnityEngine_Vector3_o UVar44;
		ulong uStack_238;
		UnityEngine_Ray_o UStack_228;
		undefined1 auStack_210 [8];
		Il2CppObject *pIStack_208;
		System_ValueTuple_int__object__o SStack_1f0;
		System_ValueTuple_int__object__o SStack_1e0;
		System_ValueTuple_int__object__o SStack_1d0;
		System_ValueTuple_int__object__o SStack_1c0;
		int iStack_1a4;
		UnityEngine_Component_o *pUStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined4 uStack_178;
		float fStack_174;
		float fStack_170;
		float fStack_16c;
		Il2CppObject *pIStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		Wardraft_Combat_BulletHit_o WStack_140;
		UnityEngine_RaycastHit_o UStack_e0;
		UnityEngine_Component_o *pUStack_b0;
		Il2CppObject *pIStack_a8;

		pIStack_a8 = 0x0;
		pUStack_b0 = 0x0;
		WStack_140.graze = false;
		WStack_140.throughLimb = false;
		WStack_140._82_6_ = 0;
		uStack_150 = 0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		WStack_140.gun = 0x0;
		WStack_140.origin.y = 0.0;
		WStack_140.origin.z = 0.0;
		WStack_140.shooterGun = 0x0;
		WStack_140.gunItemId = 0;
		WStack_140.sequence = 0;
		WStack_140._70_2_ = 0;
		WStack_140.normal.y = 0.0;
		WStack_140.normal.z = 0.0;
		WStack_140.point.z = 0.0;
		WStack_140.normal.x = 0.0;
		WStack_140.direction.z = 0.0;
		WStack_140.origin.x = 0.0;
		WStack_140.direction.x = 0.0;
		WStack_140.direction.y = 0.0;
		WStack_140.point.x = 0.0;
		WStack_140.point.y = 0.0;
		WStack_140.hitbox = 0x0;
		pIStack_168 = 0x0;
		fStack_170 = 0.0;
		fStack_16c = 0.0;
		uStack_158 = 0;
		uStack_160 = 0;
		uStack_188 = 0;
		uStack_190 = 0;
		uStack_178 = 0;
		fStack_174 = 0.0;
		uStack_180 = 0;
		uStack_198 = 0;
		pUStack_1a0 = 0x0;
		if (this.__1__state == 1) {
			__this_04 = this.__4__this;
			this.__1__state = -1;
			iVar7 = this._i_5__3 + 1;
			this._i_5__3 = iVar7;
			if (iVar7 < 4) {
		LAB_02b17ac8:
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_Hitbox>_TypeInfo,method);
			System_Collections_Generic_Dictionary<int,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>__ctor__);
			if ((this._model_5__2 != null) && (pSVar10 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._model_5__2,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Hitbox>__), pSVar10 != null)) {
				uVar1 = (uint)pSVar10.Length;
				if (0 < (int)uVar1) {
					uVar26 = 0;
					do {
						if (uVar1 <= uVar26) goto LAB_02b185d4;
						pIVar13 = pSVar10[(int)uVar26];
						if ((pIVar13 == null) || (__this_01 == null)) goto LAB_02b185d0;
						in_x3 = Method_System_Collections_Generic_Dictionary<int,_Hitbox>_set_Item__;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_01,*(int *)((long)&pIVar13[2].klass + 4),pIVar13,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_set_Item__);
						uVar1 = (uint)pSVar10.Length;
						uVar26 = uVar26 + 1;
					} while ((int)uVar26 < (int)uVar1);
				}
				if (__this_01 != null) {
					bVar3 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01,0,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_ContainsKey__);
					bVar4 = false;
					if (bVar3) {
						bVar3 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01,1,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_ContainsKey__);
						if (bVar3) {
							bVar3 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01,7,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_ContainsKey__);
							if (bVar3) {
								bVar3 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01,2,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_ContainsKey__);
								if (bVar3) {
									bVar4 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01,3,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_ContainsKey__);
								}
								else {
									bVar4 = false;
								}
							}
							else {
								bVar4 = false;
							}
						}
						else {
							bVar4 = false;
						}
					}
					iStack_1a4 = System_Collections_Generic_Dictionary<int,_object>.get_Count(__this_01,  Method_System_Collections_Generic_Dictionary<int,_Hitbox>_get_Count__);
					pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_1a4);
					pSVar12 = System_String.Format("real hitboxes found: {0} (head, torso, arms, hands)",pIVar13);
					if (__this_04 != null) {
						Wardraft_Dev_SiegeDamageSelfTest.Check(__this_04,bVar4,pSVar12,in_x3);
						lVar16 = func_0x02600adc(System_ValueTuple<int,_string>___TypeInfo,5);
						auStack_210 = (undefined1  [8])0x0;
						pIStack_208 = 0x0;
						System_ValueTuple<int,_object>.ctor(auStack_210,0, "head", Method_System_ValueTuple<int,_string>__ctor__);
						if (lVar16 != 0) {
							if (*(int *)(lVar16 + 0x18) != 0) {
								*(Il2CppObject **)(lVar16 + 0x28) = pIStack_208;
								*(undefined1 (*) [8])(lVar16 + 0x20) = auStack_210;
								func_0x026009b8(lVar16 + 0x28,0);
								SStack_1c0.Item1 = 0;
								SStack_1c0._4_4_ = 0;
								SStack_1c0.Item2 = 0x0;
								System_ValueTuple<int,_object>.ctor(&SStack_1c0,1,"torso", Method_System_ValueTuple<int,_string>__ctor__);
								if (1 < *(uint *)(lVar16 + 0x18)) {
									*(Il2CppObject **)(lVar16 + 0x38) = SStack_1c0.Item2;
									*(undefined8 *)(lVar16 + 0x30) = SStack_1c0._0_8_;
									func_0x026009b8(lVar16 + 0x38,0);
									SStack_1d0.Item1 = 0;
									SStack_1d0._4_4_ = 0;
									SStack_1d0.Item2 = 0x0;
									System_ValueTuple<int,_object>.ctor(&SStack_1d0,2,"upper arm", Method_System_ValueTuple<int,_string>__ctor__);
									if (2 < *(uint *)(lVar16 + 0x18)) {
										*(Il2CppObject **)(lVar16 + 0x48) = SStack_1d0.Item2;
										*(undefined8 *)(lVar16 + 0x40) = SStack_1d0._0_8_;
										func_0x026009b8(lVar16 + 0x48,0);
										SStack_1e0.Item1 = 0;
										SStack_1e0._4_4_ = 0;
										SStack_1e0.Item2 = 0x0;
										System_ValueTuple<int,_object>.ctor(&SStack_1e0,3,"forearm", Method_System_ValueTuple<int,_string>__ctor__);
										if (3 < *(uint *)(lVar16 + 0x18)) {
											*(Il2CppObject **)(lVar16 + 0x58) = SStack_1e0.Item2;
											*(undefined8 *)(lVar16 + 0x50) = SStack_1e0._0_8_;
											func_0x026009b8(lVar16 + 0x58,0);
											SStack_1f0.Item1 = 0;
											SStack_1f0._4_4_ = 0;
											SStack_1f0.Item2 = 0x0;
											System_ValueTuple<int,_object>.ctor(&SStack_1f0,7,"hand", Method_System_ValueTuple<int,_string>__ctor__);
											if (4 < *(uint *)(lVar16 + 0x18)) {
												*(Il2CppObject **)(lVar16 + 0x68) = SStack_1f0.Item2;
												*(undefined8 *)(lVar16 + 0x60) = SStack_1f0._0_8_;
												func_0x026009b8(lVar16 + 0x68,0);
												if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar28 = Wardraft_Dev_SiegeDamageSelfTest.Table;
												if (pWVar28 != null) {
													if (0 < (int)pWVar28.Length) {
														uVar27 = 0;
														uVar20 = pWVar28.Length & 0xffffffff;
														puVar24 = (undefined8 *)((ulong)&pUStack_1a0 | 8);
														do {
															if (uVar20 <= uVar27) goto LAB_02b185d4;
															if (this.datas == null) goto LAB_02b185d0;
															pSVar12 = pWVar28[uVar27].label;
															fVar34 = pWVar28[uVar27].limb;
															pSVar25 = pWVar28[uVar27].body;
															bVar3 = pWVar28[uVar27].headKills;
															bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.datas, pWVar28[uVar27].dataName, &pIStack_a8,  Method_System_Collections_Generic_Dictionary<string,_GunData>_TryGetValue__);
															if (bVar4) {
																__this_02 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
																System_Text_StringBuilder.ctor(__this_02);
																uStack_238 = 0;
																bVar4 = true;
																while( true ) {
																	if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar21 = Wardraft_Dev_SiegeDamageSelfTest. Ranges;
																	if (pSVar21 == null) goto LAB_02b185d0;
																	if ((long)(int)pSVar21.Length <= (long)uStack_238) break;
																	if (0 < (int)*(ulong *)(lVar16 + 0x18)) {
																		uVar20 = 0;
																		uVar22 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
																		puVar32 = (undefined8 *)(lVar16 + 0x28);
																		do {
																			if (uVar22 <= uVar20) goto LAB_02b185d4;
																			iVar7 = *(int *)(puVar32 + -1);
																			pSVar33 = *puVar32;
																			bVar5 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_01,iVar7,(Il2CppObject **)&pUStack_b0, 

																										Method_System_Collections_Generic_Dictionary<int,_Hitbox>_TryGetValue__);
																			if (bVar5) {
																				if ((pUStack_b0 == null) || (__this_03 =  UnityEngine_Component.GetComponent<object>(pUStack_b0, 

																										Method_UnityEngine_Component_GetComponent<Collider>__), __this_03 == null)) goto LAB_02b185d0;
																				UnityEngine_Collider.get_bounds(auStack_210,__this_03);
																				auVar2 = auStack_210;
																				fVar37 = pIStack_208._0_4_;
																				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
																				uVar42 = (pUVar23.forwardVector).x;
																				uVar43 = (pUVar23.forwardVector).y;
																				fVar41 = (pUVar23.forwardVector).z;
																				if (cRam0000000005e09137 == '\0') {
																					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																					cRam0000000005e09137 = '\x01';
																					pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
																				}
																				uVar39 = (pUVar23.upVector).x;
																				uVar40 = (pUVar23.upVector).y;
																				fVar38 = (pUVar23.upVector).z;
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar41 = fVar38 * 0.05 - fVar41;
																				fVar38 = (float)uVar39 * 0.05 - (float)uVar42;
																				fVar35 = (float)uVar40 * 0.05 - (float)uVar43;
																				fVar36 = SQRT(fVar41 * fVar41 + fVar38 * fVar38 + fVar35 * fVar35);
																				if (fVar36 <= 1e-05) {
																					pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
																					uVar19._0_4_ = (pUVar23.zeroVector).x;
																					uVar19._4_4_ = (pUVar23.zeroVector).y;
																					fVar41 = (pUVar23.zeroVector).z;
																				}
																				else {
																					uVar19 = CONCAT44(fVar35 / fVar36,fVar38 / fVar36);
																					fVar41 = fVar41 / fVar36;
																				}
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar35 = (float)uVar19;
																				fVar36 = (float)((ulong)uVar19 >> 0x20);
																				fVar38 = SQRT(fVar41 * fVar41 + fVar35 * fVar35 + fVar36 * fVar36);
																				if (fVar38 <= 1e-05) {
																					pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
																					UStack_228.m_Direction.x = (pUVar23.zeroVector).x;
																					UStack_228.m_Direction.y = (pUVar23.zeroVector).y;
																					UStack_228.m_Direction.z = (pUVar23.zeroVector).z;
																				}
																				else {
																					UStack_228.m_Direction.x = fVar35 / fVar38;
																					UStack_228.m_Direction.y = fVar36 / fVar38;
																					UStack_228.m_Direction.z = fVar41 / fVar38;
																				}
																				UStack_228.m_Origin.x = auVar2._0_4_ - (fVar35 + fVar35);
																				UStack_228.m_Origin.y = auVar2._4_4_ - (fVar36 + fVar36);
																				UStack_228.m_Origin.z = fVar37 - (fVar41 + fVar41);
																				bVar5 = UnityEngine_Collider.Raycast(__this_03,&UStack_228,&UStack_e0,4.0);
																				if (!bVar5) {
																					pSVar33 = System_String.Concat(" ",pSVar33, " no ray hit;");
		LAB_02b184e8:
																					if (__this_02 != null) {
																						System_Text_StringBuilder.Append(__this_02,pSVar33);
																						goto LAB_02b184fc;
																					}
																					goto LAB_02b185d0;
																				}
																				puVar24[7] = 0;
																				puVar24[6] = 0;
																				puVar24[9] = 0;
																				puVar24[8] = 0;
																				puVar24[3] = 0;
																				puVar24[2] = 0;
																				puVar24[5] = 0;
																				puVar24[4] = 0;
																				puVar24[1] = 0;
																				*puVar24 = 0;
																				pUStack_1a0 = pUStack_b0;
																				func_0x026009b8(&pUStack_1a0);
																				UVar44 = UnityEngine_RaycastHit.get_point(&UStack_e0);
																				uStack_198 = UVar44._0_8_;
																				uStack_190 = CONCAT44(uStack_190._4_4_,UVar44.z);
																				UVar44 = UnityEngine_RaycastHit.get_point(&UStack_e0);
																				if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				pSVar21 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo. static_fields.Ranges;
																				if (pSVar21 == null) goto LAB_02b185d0;
																				if ((uint)pSVar21.Length <= uStack_238) goto LAB_02b185d4;
																				fVar37 = pSVar21[uStack_238];
																				fStack_174 = UVar44.x - fVar35 * fVar37;
																				fStack_170 = UVar44.y - fVar36 * fVar37;
																				fStack_16c = UVar44.z - fVar41 * fVar37;
																				pIStack_168 = pIStack_a8;
																				func_0x026009b8(&pIStack_168);
																				func_0x05699ae0(&WStack_140,&pUStack_1a0,0x58);
																				if (pUStack_b0 == null) goto LAB_02b185d0;
																				pWVar17 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo;
																				if (*(char *)&pUStack_b0[1].monitor == '\x01') {
																					if ((bVar3 & 1U) == 0) {
																						if (pSVar25 == null) goto LAB_02b185d0;
																						if ((uint)pSVar25.Length <= uStack_238) goto LAB_02b185d4;
																						iVar7 = pSVar25[uStack_238];
																						if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2). cctor_finished == 0) {
																							pWVar17 =  func_0x02600b6c();
																						}
																						fVar37 = (float)iVar7 * 1.5;
		LAB_02b1831c:
																						iVar6 = Wardraft_Dev_SiegeDamageSelfTest.R(fVar37,pWVar17);
																					}
																					else {
																						iVar6 = 100;
																					}
																				}
																				else {
																					if (pSVar25 == null) goto LAB_02b185d0;
																					if ((uint)pSVar25.Length <= uStack_238) goto LAB_02b185d4;
																					iVar6 = pSVar25[uStack_238];
																					if (iVar7 != 1) {
																						if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2). cctor_finished == 0) {
																							pWVar17 =  func_0x02600b6c();
																						}
																						fVar37 = fVar34 * (float)iVar6;
																						goto LAB_02b1831c;
																					}
																				}
																				iVar7 = Wardraft_Combat_BulletHit.get_Damage(&WStack_140);
																				if (iVar7 != iVar6) {
																					pSVar10 =  func_0x02600adc(object___TypeInfo,4);
																					if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2). cctor_finished == 0) {
																						func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
																					}
																					pSVar21 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo. static_fields.Ranges;
																					if (pSVar21 != null) {
																						if (uStack_238 < (uint)pSVar21.Length) {
																							auStack_210._0_4_ = pSVar21[uStack_238];
																							pIVar13 =  func_0x02600b74(float_TypeInfo,auStack_210);
																							if (pSVar10 != null) {
																								if ((pIVar13 != null) && (lVar18 = func_0x02600b70(pIVar13,(((pSVar10.obj). klass)._1). element_class), lVar18 == 0)) {
		LAB_02b185d8:
																									uVar19 = func_0x02600cac();
																									FUN_02600b5c(uVar19,0);
																								}
																								if ((int)pSVar10.Length != 0) {
																									pSVar10[0] = pIVar13;
																									func_0x026009b8(pSVar10.m_Items,pIVar13);
																									if ((pSVar33 != null) && (lVar18 = func_0x02600b70(pSVar33,(((pSVar10.obj).klass)._1) .element_class), lVar18 == 0)) goto LAB_02b185d8;
																									if (1 < (uint)pSVar10.Length) {
																										pSVar10[1] = pSVar33;
																										func_0x026009b8(pSVar10.m_Items + 1,pSVar33);
																										iVar7 = Wardraft_Combat_BulletHit.get_Damage(&WStack_140);
																										SStack_1c0.Item1 = iVar7;
																										pIVar13 =  func_0x02600b74(int_TypeInfo,&SStack_1c0);
																										if ((pIVar13 != null) && (lVar18 = func_0x02600b70(pIVar13,(((pSVar10. obj).klass) ._1). element_class), lVar18 == 0)) goto LAB_02b185d8;
																										if (2 < (uint)pSVar10.Length) {
																											pSVar10[2] = pIVar13;
																											func_0x026009b8(pSVar10.m_Items + 2,pIVar13);
																											SStack_1d0.Item1 = iVar6;
																											pIVar13 =  func_0x02600b74(int_TypeInfo, &SStack_1d0);
																											if ((pIVar13 != null) && (lVar18 = func_0x02600b70(pIVar13,(((pSVar10 .obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b185d8;
																										if (3 < (uint)pSVar10.Length) {
																											pSVar10[3] = pIVar13;
																											func_0x026009b8(pSVar10.m_Items + 3,pIVar13);
																											pSVar33 = System_String.Format(" {0:F0}m {1} {2} (want {3});", pSVar10);
																											goto LAB_02b184e8;
																										}
																										}
																									}
																								}
																								goto LAB_02b185d4;
																							}
																							goto LAB_02b185d0;
																						}
																						goto LAB_02b185d4;
																					}
																					goto LAB_02b185d0;
																				}
																			}
																			else {
		LAB_02b184fc:
																				bVar4 = false;
																			}
																			uVar22 = (ulong)*(uint *)(lVar16 + 0x18);
																			uVar20 = uVar20 + 1;
																			puVar32 = puVar32 + 2;
																		} while ((long)uVar20 < (long)(int)*(uint *)(lVar16 + 0x18));
																	}
																	uStack_238 = uStack_238 + 1;
																}
																method_00 = 0x0;
																pSVar12 = System_String.Format("{0}: real head / torso / upper arm / forearm / hand at 5-60 m{1}",pSVar12, __this_02);
																if (__this_04 == null) goto LAB_02b185d0;
																Wardraft_Dev_SiegeDamageSelfTest.Check(__this_04,bVar4,pSVar12,method_00);
															}
															uVar1 = (uint)pWVar28.Length;
															uVar20 = (ulong)uVar1;
															uVar27 = uVar27 + 1;
														} while ((long)uVar27 < (long)(int)uVar1);
													}
													pUVar31 = (this.__8__1).holder;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.Destroy(pUVar31);
													return false;
												}
												goto LAB_02b185d0;
											}
										}
									}
								}
							}
		LAB_02b185d4:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pUVar8 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"__SiegeDamageTest");
			pWVar29 = &this.__8__1;
			pWVar29.holder = __this_00;
			func_0x026009b8(pWVar29,__this_00);
			if ((pWVar29.holder != null) && (pUVar9 = UnityEngine_GameObject.get_transform(pWVar29.holder), pUVar9 != null)) {
				UVar44.z = 6000.0;
				UVar44.x = 6000.0;
				UVar44.y = 400.0;
				UnityEngine_Transform.set_position(pUVar9,UVar44);
				if ((pWVar29.holder != null) && (((UnityEngine_GameObject.SetActive(pWVar29.holder,false), pUVar8 != 0x0 && (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pUVar9 != null)) && (pUVar9 = UnityEngine_Transform.Find(pUVar9,"PlayerModel"), pUVar9 != null)))) {
					pUVar8 = UnityEngine_Component.get_gameObject(pUVar9);
					if (pWVar29.holder != null) {
						pUVar9 = UnityEngine_GameObject.get_transform(pWVar29.holder);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pUVar8 =  UnityEngine_Object.Instantiate<object>(pUVar8,pUVar9,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						ppUVar30 = &this._model_5__2;
						*ppUVar30 = pUVar8;
						func_0x026009b8(ppUVar30,pUVar8);
						if ((*ppUVar30 != null) && (pSVar10 = UnityEngine_GameObject.GetComponents<object>(*ppUVar30,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar10 != null)) {
							if (0 < (int)pSVar10.Length) {
								uVar27 = 0;
								uVar20 = pSVar10.Length & 0xffffffff;
								do {
									if (uVar20 <= uVar27) goto LAB_02b185d4;
									pUVar31 = pSVar10[uVar27];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar31,null);
									if (bVar3) {
										if ((pUVar31 == null) || (pSVar11 = System_Object.GetType(pUVar31), pSVar11 == null)) goto LAB_02b185d0;
										pSVar12 =  (*(pSVar11.klass.vtable)._7_unknown.methodPtr) (pSVar11,(pSVar11.klass.vtable)._7_unknown.method);
										bVar3 = System_String.op_Equality(pSVar12,"PlayerModelNetwork");
										if (!bVar3) {
											pSVar11 = System_Object.GetType(pUVar31);
											if (pSVar11 == null) goto LAB_02b185d0;
											pSVar12 =  (*(pSVar11.klass.vtable)._7_unknown.methodPtr) (pSVar11,(pSVar11.klass.vtable)._7_unknown.method);
											bVar3 = System_String.op_Equality(pSVar12,"LocalHandInput");
											if (!bVar3) goto LAB_02b17990;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(pUVar31);
									}
		LAB_02b17990:
									uVar1 = (uint)pSVar10.Length;
									uVar20 = (ulong)uVar1;
									uVar27 = uVar27 + 1;
								} while ((long)uVar27 < (long)(int)uVar1);
							}
							if (*ppUVar30 != null) {
								pIVar13 = UnityEngine_GameObject.GetComponent<object>(*ppUVar30,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
								if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
								}
								pIVar14 =  Wardraft_Dev_SiegeDamageSelfTest.<RealHitboxes>g__T_22_0(0,0x3fcccccd,0,"Head",pWVar29);
								if (pIVar13 != null) {
									pIVar13[2].klass = pIVar14;
									func_0x026009b8();
									pvVar15 = (void *)Wardraft_Dev_SiegeDamageSelfTest.<RealHitboxes>g__T_22_0(0xbee66666,0x3f8ccccd,0x3dcccccd,"L", pWVar29);
									pIVar13[2].monitor = pvVar15;
									func_0x026009b8();
									pIVar14 =  Wardraft_Dev_SiegeDamageSelfTest.<RealHitboxes>g__T_22_0(0x3ee66666,0x3f8ccccd,0x3dcccccd,"R",pWVar29);
									pIVar13[3].klass = pIVar14;
									func_0x026009b8(pIVar13 + 3,pIVar14);
									if (pWVar29.holder != null) {
										UnityEngine_GameObject.SetActive(pWVar29.holder,true);
										this._i_5__3 = 0;
										goto LAB_02b17ac8;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02b185d0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SiegeDamageSelfTest_<RealHitboxes>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class SiegeDamageSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1469
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SiegeDamageSelfTest <>4__this; // 0x20
	private ItemPrefabLibrary <lib>5__2; // 0x28
	private Dictionary<string, GunData> <datas>5__3; // 0x30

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
		Wardraft_Weapons_GunData_o *data;
		bool bVar2;
		bool bVar3;
		byte bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		System_Text_StringBuilder_o *pSVar12;
		System_Text_StringBuilder_o **ppSVar13;
		Wardraft_Combat_DamageProfile_o *__this_00;
		System_String_o *pSVar14;
		System_Predicate_object__o *pSVar15;
		Wardraft_Weapons_FireSelector_o *sel;
		Il2CppObject *pIVar16;
		System_String_o *pSVar17;
		Il2CppObject *pIVar18;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar19;
		System_Collections_Generic_Dictionary_string__GunData__o *pSVar20;
		System_Collections_Generic_Dictionary_string__GunData__o **ppSVar21;
		Wardraft_Combat_DamageProfile_GunEntry_o *pWVar22;
		Wardraft_Dev_SiegeDamageSelfTest_c *pWVar23;
		System_Object_array *pSVar24;
		long lVar25;
		Il2CppObject *pIVar26;
		Il2CppObject *pIVar27;
		System_Collections_IEnumerator_o *pSVar28;
		undefined8 uVar29;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar30;
		MethodInfo *pMVar31;
		System_String_o *pSVar32;
		byte bVar33;
		System_String_o **ppSVar34;
		ulong uVar35;
		System_Single_array *pSVar36;
		System_Int32_array *pSVar37;
		Il2CppClass *pIVar38;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar39;
		UnityEngine_Object_o *pUVar40;
		UnityEngine_Object_o *x;
		Wardraft_Dev_SiegeDamageSelfTest_Expect_array *pWVar41;
		Wardraft_Dev_SiegeDamageSelfTest_Expect_o *pWVar42;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar43;
		ulong uVar44;
		uint uVar45;
		Wardraft_Dev_SiegeDamageSelfTest_o *__this_01;
		long lVar46;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar47;
		UnityEngine_GameObject_o *__this_02;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		int iStack_ec;
		System_Nullable_int__o SStack_e8;
		undefined8 uStack_e0;
		int iStack_d8;
		int iStack_9c;
		int iStack_98;
		int iStack_94;
		Wardraft_Weapons_GunData_o *pWStack_90;
		Wardraft_Weapons_GunData_o *pWStack_88;

		pWStack_90 = 0x0;
		pWStack_88 = 0x0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_01.report,"3. Shots to kill at 5 m (torso) + gun config");
				if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar41 = Wardraft_Dev_SiegeDamageSelfTest.Table;
				if (pWVar41 != null) {
					if (0 < (int)pWVar41.Length) {
						uVar44 = 0;
						pWVar42 = pWVar41.m_Items;
						do {
							pIVar18 =  func_0x02600c80(Wardraft_Dev_SiegeDamageSelfTest_<>c__DisplayClass20_0_TypeInfo);
							System_Object.ctor(pIVar18);
							if ((uint)pWVar41.Length <= uVar44) goto LAB_02b19eb0;
							func_0x05699ae0(&SStack_e8,pWVar42,0x48);
							if (pIVar18 == null) goto LAB_02b19eb4;
							pIVar26 = pIVar18 + 1;
							func_0x05699ae0(pIVar26,&SStack_e8,0x48);
							func_0x026009b8(pIVar26,0);
							if (this._datas_5__3 == null) goto LAB_02b19eb4;
							bVar3 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this._datas_5__3,pIVar18[1].monitor,(Il2CppObject **)&pWStack_90,  Method_System_Collections_Generic_Dictionary<string,_GunData>_TryGetValue__);
							if (bVar3) {
								pMVar31 = 0x0;
								iVar7 = Wardraft_Combat_WeaponDamage.Compute(pWStack_90,0,1,5.0);
								if (pWStack_90 == null) goto LAB_02b19eb4;
								iVar8 = pWStack_90.pelletsPerShot;
								if (iVar8 < 2) {
									iVar8 = 1;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar10 = *(int *)&pIVar18[4].klass;
								fVar51 = 100.0 / (float)(iVar8 * iVar7);
								iVar9 = -0x80000000;
								if ((float)(int)fVar51 != INFINITY) {
									iVar9 = (int)fVar51;
								}
								pSVar24 = func_0x02600adc(object___TypeInfo,4);
								if (pSVar24 == null) goto LAB_02b19eb4;
								pIVar38 = pIVar18[1].klass;
								if ((pIVar38 != null) && (lVar46 = func_0x02600b70(pIVar38,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) {
		LAB_02b19eb8:
									uVar29 = func_0x02600cac();
									FUN_02600b5c(uVar29,0);
								}
								if ((int)pSVar24.Length == 0) goto LAB_02b19eb0;
								pSVar24[0] = pIVar38;
								func_0x026009b8(pSVar24.m_Items,pIVar38);
								SStack_e8._0_4_ = iVar8 * iVar7;
								pIVar27 = func_0x02600b74(int_TypeInfo,&SStack_e8);
								if ((pIVar27 != null) && (lVar46 = func_0x02600b70(pIVar27,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 2) goto LAB_02b19eb0;
								pSVar24[1] = pIVar27;
								func_0x026009b8(pSVar24.m_Items + 1,pIVar27);
								iStack_94 = iVar9;
								pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar27 != null) && (lVar46 = func_0x02600b70(pIVar27,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 3) goto LAB_02b19eb0;
								pSVar24[2] = pIVar27;
								func_0x026009b8(pSVar24.m_Items + 2,pIVar27);
								iStack_98 = *(int *)&pIVar18[4].klass;
								pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_98);
								if ((pIVar27 != null) && (lVar46 = func_0x02600b70(pIVar27,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 4) goto LAB_02b19eb0;
								pSVar24[3] = pIVar27;
								func_0x026009b8(pSVar24.m_Items + 3,pIVar27);
								pSVar14 = System_String.Format("{0}: {1} per shot at 5 m = {2} shot(s) to kill (want {3})",pSVar24);
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,iVar9 == iVar10,pSVar14,pMVar31);
								if (this._lib_5__2 == null) goto LAB_02b19eb4;
								pWVar43 = this._lib_5__2.items;
								pSVar15 =  func_0x02600c80(System_Predicate<ItemPrefabLibrary_Entry>_TypeInfo);
								pMVar31 = 0x0;
								System_Predicate<object>.ctor(pSVar15,pIVar18, (longlong) Method_Wardraft_Dev_SiegeDamageSelfTest_<>c__DisplayClass20_0_<Test>b__0__, 0x0);
								pIVar27 = System_Array.Find<object>(pWVar43,pSVar15,  Method_System_Array_Find<ItemPrefabLibrary_Entry>__);
								if ((pIVar27 == null) || (__this_02 = pIVar27[1].monitor, __this_02 == null)) goto LAB_02b19eb4;
								pIVar27 = UnityEngine_GameObject.GetComponent<object>(__this_02,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
								sel =  UnityEngine_GameObject.GetComponentInChildren<object>(__this_02,true,  Method_UnityEngine_GameObject_GetComponentInChildren<FireSelector>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Inequality(sel,null);
								if (bVar3) {
									pMVar30 = extraout_x1_02;
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar30 = extraout_x1_03;
									}
									bVar3 = (bool)Wardraft_Dev_SiegeDamageSelfTest.SelectorStart(sel,pMVar30);
									SStack_e8.hasValue = bVar3;
									pIVar16 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,&SStack_e8);
									pSVar14 = System_String.Format("selector start {0}",pIVar16);
								}
								else {
									if (pWStack_90 == null) goto LAB_02b19eb4;
									SStack_e8 = (System_Nullable_int__o)Wardraft_Weapons_FireMode_TypeInfo;
									uStack_e0 = 0xffffffffffffffff;
									iStack_d8 = pWStack_90.fireMode;
									pSVar14 = System_Enum.ToString(&SStack_e8);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(sel,null);
								if (bVar3) {
									pMVar30 = extraout_x1_04;
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar30 = extraout_x1_05;
									}
									bVar4 = Wardraft_Dev_SiegeDamageSelfTest.SelectorStart(sel,pMVar30);
									bVar33 = 1;
									if (*(int *)((long)&pIVar18[4].klass + 4) == 1) {
										bVar33 = 2;
									}
									bVar3 = bVar33 == bVar4;
								}
								else {
									if (pWStack_90 == null) goto LAB_02b19eb4;
									bVar3 = pWStack_90.fireMode == *(int *)((long)&pIVar18[4].klass + 4);
								}
								bVar5 = System_String.op_Equality(pIVar18[2].klass,"Osprey50");
								if (bVar5) {
									if (pWStack_90 == null) goto LAB_02b19eb4;
									pSVar14 = "bolt action";
									if (!(bool)(bVar3 & pWStack_90.actionType == 2)) goto LAB_02b18fa0;
		LAB_02b18f08:
									fVar51 = *(float *)&pIVar18[4].monitor;
									if (0.0 <= fVar51) {
										if (pWStack_90 == null) goto LAB_02b19eb4;
										fVar52 = pWStack_90.roundsPerMinute;
										fVar48 = ABS(fVar52);
										if (fVar48 <= ABS(fVar51)) {
											fVar48 = ABS(fVar51);
										}
										fVar50 = UnityEngine_Mathf.Epsilon * 8.0;
										fVar49 = fVar48 * 1e-06;
										if (fVar48 * 1e-06 <= fVar50) {
											fVar49 = fVar50;
										}
										if (fVar49 <= ABS(fVar51 - fVar52)) goto LAB_02b18fa0;
									}
									if (pWStack_90 == null) goto LAB_02b19eb4;
									bVar3 = pWStack_90.pelletsPerShot == *(int *)&pIVar18[5].klass;
								}
								else {
									if (bVar3) goto LAB_02b18f08;
		LAB_02b18fa0:
									bVar3 = false;
								}
								pSVar24 = func_0x02600adc(object___TypeInfo,4);
								if (pSVar24 == null) goto LAB_02b19eb4;
								pIVar38 = pIVar26.klass;
								if ((pIVar38 != null) && (lVar46 = func_0x02600b70(pIVar38,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((int)pSVar24.Length == 0) goto LAB_02b19eb0;
								pSVar24[0] = pIVar38;
								func_0x026009b8(pSVar24.m_Items,pIVar38);
								if ((pSVar14 != null) && (lVar46 = func_0x02600b70(pSVar14,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 2) goto LAB_02b19eb0;
								pSVar24[1] = pSVar14;
								func_0x026009b8(pSVar24.m_Items + 1,pSVar14);
								if (pWStack_90 == null) goto LAB_02b19eb4;
								SStack_e8._0_4_ = pWStack_90.roundsPerMinute;
								pIVar16 = func_0x02600b74(float_TypeInfo,&SStack_e8);
								if ((pIVar16 != null) && (lVar46 = func_0x02600b70(pIVar16,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 3) goto LAB_02b19eb0;
								pSVar24[2] = pIVar16;
								func_0x026009b8(pSVar24.m_Items + 2,pIVar16);
								if (pWStack_90 == null) goto LAB_02b19eb4;
								iStack_94 = pWStack_90.pelletsPerShot;
								pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar16 != null) && (lVar46 = func_0x02600b70(pIVar16,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 4) goto LAB_02b19eb0;
								pSVar24[3] = pIVar16;
								func_0x026009b8(pSVar24.m_Items + 3,pIVar16);
								pSVar14 = System_String.Format("{0}: {1}, {2} rpm, {3} pellet(s)",pSVar24);
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,bVar3,pSVar14,pMVar31);
								bVar3 = System_String.IsNullOrEmpty(pIVar18[2].monitor);
								if (bVar3) {
									if (pIVar27 == null) goto LAB_02b19eb4;
									pIVar38 = pIVar27[7].klass;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(pIVar38,null);
									if (bVar3) {
										if (pIVar27[7].klass == null) goto LAB_02b19eb4;
										iVar7 = *(int *)&((pIVar27[7].klass)._1).byval_arg.data;
									}
									else {
										pUVar40 =  UnityEngine_GameObject.GetComponentInChildren<object>(__this_02,true,  Method_UnityEngine_GameObject_GetComponentInChildren<Revolver>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Inequality(pUVar40,null);
										iVar7 = 6;
										if (!bVar3) {
											iVar7 = -1;
										}
									}
								}
								else {
									if (this._lib_5__2 == null) goto LAB_02b19eb4;
									pWVar43 = this._lib_5__2.items;
									pSVar15 =  func_0x02600c80(System_Predicate<ItemPrefabLibrary_Entry>_TypeInfo);
									pMVar31 = 0x0;
									System_Predicate<object>.ctor(pSVar15,pIVar18, (longlong) Method_Wardraft_Dev_SiegeDamageSelfTest_<>c__DisplayClass20_0_<Test>b__1__,null);
									pIVar27 = System_Array.Find<object>(pWVar43,pSVar15, Method_System_Array_Find<ItemPrefabLibrary_Entry>__);
									if (((pIVar27 == null) || (pIVar27[1].monitor == null)) || (pIVar27 = UnityEngine_GameObject.GetComponent<object>(pIVar27[1].monitor,  Method_UnityEngine_GameObject_GetComponent<Magazine>__), pIVar27 == null)) goto LAB_02b19eb4;
									iVar7 = *(int *)&pIVar27[2].monitor;
								}
								iVar8 = *(int *)((long)&pIVar18[4].monitor + 4);
								pSVar24 = func_0x02600adc(object___TypeInfo,4);
								if (pSVar24 == null) goto LAB_02b19eb4;
								pIVar38 = pIVar26.klass;
								if ((pIVar38 != null) && (lVar46 = func_0x02600b70(pIVar38,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((int)pSVar24.Length == 0) goto LAB_02b19eb0;
								pSVar24[0] = pIVar38;
								func_0x026009b8(pSVar24.m_Items,pIVar38);
								SStack_e8._0_4_ = iVar7;
								pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_e8);
								if ((pIVar26 != null) && (lVar46 = func_0x02600b70(pIVar26,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 2) goto LAB_02b19eb0;
								pSVar24[1] = pIVar26;
								func_0x026009b8(pSVar24.m_Items + 1,pIVar26);
								iStack_94 = *(int *)((long)&pIVar18[4].monitor + 4);
								pIVar26 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar26 != null) && (lVar46 = func_0x02600b70(pIVar26,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 3) goto LAB_02b19eb0;
								pSVar24[2] = pIVar26;
								func_0x026009b8(pSVar24.m_Items + 2,pIVar26);
								bVar3 = System_String.op_Equality(pIVar18[2].klass,"Badger");
								pSVar14 = "{0}: holds {1} (want {2}{3})";
								if (bVar3) {
		LAB_02b19360:
									ppSVar34 = &"";
								}
								else {
									bVar3 = System_String.op_Equality(pIVar18[2].klass,"Harrow12");
									ppSVar34 = &"+1";
									if (bVar3) goto LAB_02b19360;
								}
								pSVar17 = *ppSVar34;
								if ((pSVar17 != null) && (lVar46 = func_0x02600b70(pSVar17,(((pSVar24.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b19eb8;
								if ((uint)pSVar24.Length < 4) goto LAB_02b19eb0;
								pSVar24[3] = pSVar17;
								func_0x026009b8(pSVar24.m_Items + 3,pSVar17);
								pSVar14 = System_String.Format(pSVar14,pSVar24);
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,iVar7 == iVar8,pSVar14,pMVar31);
							}
							uVar44 = uVar44 + 1;
							pWVar42 = pWVar42 + 1;
						} while ((long)uVar44 < (long)(int)pWVar41.Length);
					}
					pSVar12 = __this_01.report;
					pSVar14 = "ALL PASSED";
					if (__this_01.failures != 0) {
						SStack_e8._0_4_ = __this_01.failures;
						pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_e8);
						pSVar14 = System_String.Format("{0} FAILED",pIVar18);
					}
					if (pSVar12 != null) {
						System_Text_StringBuilder.AppendLine(pSVar12,pSVar14);
						pSVar12 = __this_01.report;
						if (pSVar12 != null) {
							pSVar14 =  (*(pSVar12.klass.vtable)._3_ToString.methodPtr) (pSVar12,(pSVar12.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_SiegeDamageSelfTest._LastReport_k__BackingField = pSVar14;
							func_0x026009b8(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo.static_fields,pSVar14);
							iVar7 = __this_01.failures;
							if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar23 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo;
							Wardraft_Dev_SiegeDamageSelfTest._Failures_k__BackingField = iVar7;
							if ((pWVar23._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar23 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo;
							}
							pSVar14 = pWVar23.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar14);
							if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
							}
							Wardraft_Dev_SiegeDamageSelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
			goto LAB_02b19eb4;
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SiegeDamageSelfTest._Running_k__BackingField = true;
		if (__this_01 == null) goto LAB_02b19eb4;
		__this_01.failures = 0;
		pSVar12 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar12,"=== Siege damage self-test ===\n");
		ppSVar13 = &__this_01.report;
		*ppSVar13 = pSVar12;
		func_0x026009b8(ppSVar13,pSVar12);
		__this_00 = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if (__this_00 == null) goto LAB_02b19eb4;
			pSVar14 = UnityEngine_Object.get_name(__this_00);
			bVar3 = System_String.op_Equality(pSVar14,"Siege");
			if (!bVar3) goto LAB_02b19440;
			bVar3 = __this_00.maxHealth == 100;
		}
		else {
		LAB_02b19440:
			bVar3 = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
		pSVar14 = "active profile = {0}, {1} HP";
		if (bVar5) {
			if (__this_00 == null) goto LAB_02b19eb4;
			pSVar17 = UnityEngine_Object.get_name(__this_00);
		LAB_02b194a0:
			SStack_e8.hasValue = false;
			SStack_e8._1_3_ = 0;
			SStack_e8.value = 0;
			System_Nullable<int>.ctor(&SStack_e8,__this_00.maxHealth, Method_System_Nullable<int>__ctor__);
			bVar5 = false;
		}
		else {
			pSVar17 = "none";
			if (__this_00 != null) goto LAB_02b194a0;
			SStack_e8.hasValue = false;
			SStack_e8._1_3_ = 0;
			SStack_e8.value = 0;
			bVar5 = true;
		}
		pIVar18 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_e8);
		pMVar31 = 0x0;
		pSVar14 = System_String.Format(pSVar14,pSVar17,pIVar18);
		Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,bVar3,pSVar14,pMVar31);
		pWVar19 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		ppWVar39 = &this._lib_5__2;
		*ppWVar39 = pWVar19;
		func_0x026009b8(ppWVar39,pWVar19);
		pSVar20 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_GunData>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar20,  Method_System_Collections_Generic_Dictionary<string,_GunData>__ctor__);
		ppSVar21 = &this._datas_5__3;
		*ppSVar21 = pSVar20;
		func_0x026009b8(ppSVar21,pSVar20);
		if ((*ppWVar39 != null) && (pWVar43 = (*ppWVar39).items, pWVar43 != null)) {
			uVar1 = (uint)pWVar43.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					if (uVar1 <= uVar45) goto LAB_02b19eb0;
					pWVar47 = pWVar43[(int)uVar45];
					if (pWVar47 == null) goto LAB_02b19eb4;
					pUVar40 = pWVar47.prefab;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar40,null);
					pUVar40 = 0x0;
					if (bVar3) {
						if (pWVar47.prefab == null) goto LAB_02b19eb4;
						pUVar40 =  UnityEngine_GameObject.GetComponent<object>(pWVar47.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar40,null);
					if (bVar3) {
						if (pUVar40 == null) goto LAB_02b19eb4;
						x = pUVar40[1].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar3) {
							if (pUVar40[1].monitor == null) goto LAB_02b19eb4;
							pSVar20 = *ppSVar21;
							pSVar14 = UnityEngine_Object.get_name(pUVar40[1].monitor);
							if (pSVar20 == null) goto LAB_02b19eb4;
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar20, pSVar14,pUVar40[1].monitor,  Method_System_Collections_Generic_Dictionary<string,_GunData>_set_Item__);
						}
					}
					uVar1 = (uint)pWVar43.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			if (*ppSVar13 != null) {
				System_Text_StringBuilder.AppendLine(*ppSVar13,"1. Damage per hit (head / torso / limb) vs the table");
				if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar41 = Wardraft_Dev_SiegeDamageSelfTest.Table;
				if (pWVar41 != null) {
					if (0 < (int)pWVar41.Length) {
						uVar44 = 0;
						uVar35 = pWVar41.Length & 0xffffffff;
						do {
							if (uVar35 <= uVar44) {
		LAB_02b19eb0:
								ThrowIndexOutOfRangeException();
							}
							if (*ppSVar21 == null) goto LAB_02b19eb4;
							pSVar14 = pWVar41[uVar44].label;
							pSVar17 = pWVar41[uVar44].dataName;
							pSVar37 = pWVar41[uVar44].body;
							fVar51 = pWVar41[uVar44].limb;
							bVar3 = pWVar41[uVar44].headKills;
							pMVar31 = Method_System_Collections_Generic_Dictionary<string,_GunData>_TryGetValue__;
							bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(*ppSVar21, pSVar17,(Il2CppObject **)&pWStack_88,  Method_System_Collections_Generic_Dictionary<string,_GunData>_TryGetValue__);
							if (bVar6) {
								if (bVar5) goto LAB_02b19eb4;
								pWVar22 = Wardraft_Combat_DamageProfile.Find(__this_00,pWStack_88);
								pSVar17 = System_String.Concat(pSVar14,": listed in the Siege profile");
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,pWVar22 != 0x0, pSVar17,pMVar31);
								pSVar12 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
								System_Text_StringBuilder.ctor(pSVar12);
								bVar6 = true;
								lVar46 = 8;
								while( true ) {
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									data = pWStack_88;
									pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
									if (pSVar36 == null) goto LAB_02b19eb4;
									uVar35 = lVar46 - 8;
									if ((long)(int)pSVar36.Length <= (long)uVar35) break;
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
										if (pSVar36 == null) goto LAB_02b19eb4;
									}
									if ((uint)pSVar36.Length <= uVar35) goto LAB_02b19eb0;
									iVar7 = Wardraft_Combat_WeaponDamage.Compute(data,0,1,pSVar36[lVar46 + -8]);
									pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
									if (pSVar36 == null) goto LAB_02b19eb4;
									if ((uint)pSVar36.Length <= uVar35) goto LAB_02b19eb0;
									iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_88,1,0,pSVar36[lVar46 + -8]);
									pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
									if (pSVar36 == null) goto LAB_02b19eb4;
									if ((uint)pSVar36.Length <= uVar35) goto LAB_02b19eb0;
									iVar9 = Wardraft_Combat_WeaponDamage.Compute(pWStack_88,0,7,pSVar36[lVar46 + -8]);
									pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
									if (pSVar36 == null) goto LAB_02b19eb4;
									if ((uint)pSVar36.Length <= uVar35) goto LAB_02b19eb0;
									iVar10 = Wardraft_Combat_WeaponDamage.Compute(pWStack_88,0,3,pSVar36[lVar46 + -8]);
									if ((bVar3 & 1U) == 0) {
										if (pSVar37 == null) goto LAB_02b19eb4;
										if ((uint)pSVar37.Length <= uVar35) goto LAB_02b19eb0;
										iVar11 = pSVar37[lVar46 + -8];
										pWVar23 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo;
										if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
											pWVar23 = func_0x02600b6c();
										}
										iStack_ec = Wardraft_Dev_SiegeDamageSelfTest.R((float)iVar11 * 1.5,pWVar23);
									}
									else {
										if (pSVar37 == null) goto LAB_02b19eb4;
										iStack_ec = 100;
									}
									if ((uint)pSVar37.Length <= uVar35) goto LAB_02b19eb0;
									iVar11 = pSVar37[lVar46 + -8];
									pWVar23 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo;
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										pWVar23 = func_0x02600b6c();
									}
									iVar11 = Wardraft_Dev_SiegeDamageSelfTest.R(fVar51 * (float)iVar11,pWVar23);
									if ((uint)pSVar37.Length <= uVar35) goto LAB_02b19eb0;
									bVar2 = iVar7 == pSVar37[lVar46 + -8];
									pSVar24 = func_0x02600adc(object___TypeInfo,5);
									if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
									}
									pSVar36 = Wardraft_Dev_SiegeDamageSelfTest.Ranges;
									if (pSVar36 == null) goto LAB_02b19eb4;
									if ((uint)pSVar36.Length <= uVar35) goto LAB_02b19eb0;
									SStack_e8._0_4_ = pSVar36[lVar46 + -8];
									pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e8);
									if (pSVar24 == null) goto LAB_02b19eb4;
									if ((pIVar18 != null) && (lVar25 = func_0x02600b70(pIVar18,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto LAB_02b19eb8;
									if ((int)pSVar24.Length == 0) goto LAB_02b19eb0;
									pSVar24[0] = pIVar18;
									func_0x026009b8(pSVar24.m_Items,pIVar18);
									iStack_94 = iVar8;
									pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_94);
									if ((pIVar18 != null) && (lVar25 = func_0x02600b70(pIVar18,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto LAB_02b19eb8;
									if ((uint)pSVar24.Length < 2) goto LAB_02b19eb0;
									pSVar24[1] = pIVar18;
									func_0x026009b8(pSVar24.m_Items + 1,pIVar18);
									iStack_98 = iVar7;
									pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_98);
									if ((pIVar18 != null) && (lVar25 = func_0x02600b70(pIVar18,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto LAB_02b19eb8;
									if ((uint)pSVar24.Length < 3) goto LAB_02b19eb0;
									pSVar24[2] = pIVar18;
									func_0x026009b8(pSVar24.m_Items + 2,pIVar18);
									iStack_9c = iVar9;
									pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_9c);
									if ((pIVar18 != null) && (lVar25 = func_0x02600b70(pIVar18,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto LAB_02b19eb8;
									if ((uint)pSVar24.Length < 4) goto LAB_02b19eb0;
									pSVar24[3] = pIVar18;
									func_0x026009b8(pSVar24.m_Items + 3,pIVar18);
									pSVar32 = " {0:F0}m {1}/{2}/{3}{4} |";
									pSVar17 = "";
									if (iVar10 != iVar11 || (iVar9 != iVar11 || (iVar8 != iStack_ec || !bVar2))) {
										SStack_e8._0_4_ = iStack_ec;
										pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_e8);
										if ((uint)pSVar37.Length <= uVar35) goto LAB_02b19eb0;
										iStack_94 = pSVar37[lVar46 + -8];
										pIVar26 = func_0x02600b74(int_TypeInfo,&iStack_94);
										iStack_98 = iVar11;
										pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_98);
										pSVar17 = System_String.Format(" (want {0}/{1}/{2})",pIVar18,pIVar26,pIVar27);
									}
									if ((pSVar17 != null) && (lVar25 = func_0x02600b70(pSVar17,(((pSVar24.obj).klass)._1).element_class), lVar25 == 0)) goto LAB_02b19eb8;
									if ((uint)pSVar24.Length < 5) goto LAB_02b19eb0;
									pSVar24[4] = pSVar17;
									func_0x026009b8(pSVar24.m_Items + 4,pSVar17);
									pSVar17 = System_String.Format(pSVar32,pSVar24);
									if (pSVar12 == null) goto LAB_02b19eb4;
									bVar6 = (bool)(bVar6 & (iVar10 == iVar11 && (iVar9 == iVar11 && (iVar8 == iStack_ec && bVar2))));
									System_Text_StringBuilder.Append(pSVar12,pSVar17);
									lVar46 = lVar46 + 1;
								}
								pMVar31 = 0x0;
								pSVar14 = System_String.Format("{0}:{1}",pSVar14, pSVar12);
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,bVar6,pSVar14,pMVar31);
							}
							else {
								pSVar32 = " in the item library";
								pSVar14 = System_String.Concat(pSVar14,": GunData ",pSVar17," in the item library");
								Wardraft_Dev_SiegeDamageSelfTest.Check(__this_01,false,pSVar14,pSVar32);
							}
							uVar1 = (uint)pWVar41.Length;
							uVar35 = (ulong)uVar1;
							uVar44 = uVar44 + 1;
						} while ((long)uVar44 < (long)(int)uVar1);
					}
					if (*ppSVar13 != null) {
						pMVar31 = 0x0;
						System_Text_StringBuilder.AppendLine(*ppSVar13,"2. Real hitbox colliders (PhotonVR/Player model copy, BulletHit.Damage)");
						pSVar28 = Wardraft_Dev_SiegeDamageSelfTest.RealHitboxes(__this_01,this._datas_5__3,pMVar31);
						this.__2__current = pSVar28;
						func_0x026009b8(&this.__2__current,pSVar28);
						this.__1__state = 1;
						return true;
					}
				}
			}
		}
		LAB_02b19eb4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SiegeDamageSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SiegeDamageSelfTest : MonoBehaviour // TypeDefIndex: 1470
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
	private static readonly float[] Ranges; // 0x10
	private static readonly SiegeDamageSelfTest.Expect[] Table; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SiegeDamageSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SiegeDamageSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SiegeDamageSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SiegeDamageSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SiegeDamageSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SiegeDamageSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SiegeDamageSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SiegeDamageSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SiegeDamageSelfTest.Test(this,method);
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
		Wardraft_Dev_SiegeDamageSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_SiegeDamageSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SiegeDamageSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_SiegeDamageSelfTest_TypeInfo.static_fields;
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

	private static int R(float v)
	{
		int iVar1;
		double dVar2;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar2 = System_Math.Round((double)v,0,1);
		iVar1 = -0x80000000;
		if (dVar2 != INFINITY) {
			iVar1 = (int)dVar2;
		}
		return iVar1;
	}

	[IteratorStateMachine(typeof(SiegeDamageSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SiegeDamageSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static SelectorMode SelectorStart(FireSelector sel)
	{
		Il2CppType *pIVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Type_o *pSVar5;
		System_Reflection_FieldInfo_o *pSVar6;
		long *plVar7;
		int *piVar8;
		System_Array_o *this;
		Il2CppObject *__this_00;
		byte *pbVar9;
		MethodInfo *extraout_x1;
		int iVar10;

		pIVar1 = Wardraft_Weapons_FireSelector_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar1);
		if (pSVar5 != null) {
			pSVar6 =  (*(pSVar5.klass.vtable)._87_unknown.methodPtr) (pSVar5,"startIndex",0x34,(pSVar5.klass.vtable)._87_unknown.method);
			bVar2 = System_Reflection_FieldInfo.op_Inequality(pSVar6,null);
			if (bVar2) {
				if ((pSVar6 == null) || (plVar7 = (long *)(*(pSVar6.klass.vtable)._25_unknown.methodPtr) (pSVar6,sel,(pSVar6.klass.vtable)._25_unknown.method), plVar7 == (long *)0x0)) goto LAB_02b16494;
				if (*(long *)(*plVar7 + 0x40) != *(long *)(int_TypeInfo + 0x40)) goto LAB_02b16498;
				piVar8 = (int *)func_0x02600b78();
				iVar10 = *piVar8;
			}
			else {
				iVar10 = 0;
			}
			pIVar1 = Wardraft_Weapons_FireSelector_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar1);
			if (pSVar5 != null) {
				pSVar6 =  (*(pSVar5.klass.vtable)._87_unknown.methodPtr) (pSVar5,"positions",0x34, (pSVar5.klass.vtable)._87_unknown.method);
				bVar2 = System_Reflection_FieldInfo.op_Inequality(pSVar6,null);
				if (bVar2) {
					if (pSVar6 == null) goto LAB_02b16494;
					this =  (*(pSVar6.klass.vtable)._25_unknown.methodPtr) (pSVar6,sel,(pSVar6.klass.vtable)._25_unknown.method);
					if (this != null) {
						if ((((byte)System_Array_TypeInfo[0x130] <= (byte)*(*(long *)this + 0x130)) && (*(System_Array_c **) (*(long *)(*(long *)this + 200) + (ulong)(byte)System_Array_TypeInfo[0x130] * 8 + -8) == System_Array_TypeInfo)) && (iVar3 = System_Array.get_Length(this), iVar3 != 0)) {
							iVar4 = System_Array.get_Length(this);
							iVar3 = iVar4 + -1;
							if (iVar10 <= iVar4 + -1) {
								iVar3 = iVar10;
							}
							iVar4 = 0;
							if (-1 < iVar10) {
								iVar4 = iVar3;
							}
							__this_00 = System_Array.GetValue(this,iVar4);
							if (((__this_00 != null) && (pSVar5 = System_Object.GetType(__this_00), pSVar5 != null)) && ((pSVar6 = System_Type.GetField(pSVar5,"mode"), pSVar6 != 0x0 && (plVar7 = (long *)(*(pSVar6.klass.vtable)._25_unknown.methodPtr) (pSVar6,__this_00, (pSVar6.klass.vtable)._25_unknown.method), plVar7 != (long *)0x0)))) {
								if (*(long *)(*plVar7 + 0x40) == *(long *)(Wardraft_Weapons_SelectorMode_TypeInfo + 0x40)) {
									pbVar9 = (byte *)func_0x02600b78();
									return *pbVar9;
								}
		LAB_02b16498:
								ThrowInvalidCastException();
							}
							goto LAB_02b16494;
						}
					}
				}
				return 1;
			}
		}
		LAB_02b16494:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SiegeDamageSelfTest.<RealHitboxes>d__22))]
	private IEnumerator RealHitboxes(Dictionary<string, GunData> datas)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SiegeDamageSelfTest_<RealHitboxes>d__22_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_Collections_Generic_Dictionary_string__GunData__o **)&__this_00[1].field_0x10 = datas;
		func_0x026009b8(&__this_00[1].field_0x10,datas);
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
		System_Single_array *array;
		System_Single_array **ppSVar1;
		Wardraft_Dev_SiegeDamageSelfTest_Expect_array *pWVar2;
		System_Array_o *pSVar3;
		Wardraft_Dev_SiegeDamageSelfTest_Expect_array **ppWVar4;
		undefined1 auStack_3d0 [72];
		undefined1 auStack_388 [72];
		undefined1 auStack_340 [72];
		undefined1 auStack_2f8 [72];
		undefined1 auStack_2b0 [72];
		undefined1 auStack_268 [72];
		undefined1 auStack_220 [72];
		undefined1 auStack_1d8 [72];
		undefined1 auStack_190 [72];
		undefined1 auStack_148 [72];
		undefined1 auStack_100 [72];
		System_String_o *pSStack_b8;
		System_String_o *pSStack_b0;
		System_String_o *pSStack_a8;
		System_String_o *pSStack_a0;
		System_Array_o *pSStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined4 uStack_80;
		undefined4 uStack_7c;
		undefined4 uStack_78;
		undefined4 uStack_74;

		Wardraft_Dev_SiegeDamageSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_SiegeDamageSelfTest_TypeInfo.static_fields,"");
		array = func_0x02600adc(float___TypeInfo,5);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_88EC6E9EE3D5B0319C53B312A1A2BABAF45E0D3595AC68EF6D9C3BE6FB43AE14);
		ppSVar1 = &Wardraft_Dev_SiegeDamageSelfTest.Ranges;
		*ppSVar1 = array;
		func_0x026009b8(ppSVar1,array);
		pWVar2 =  func_0x02600adc(Wardraft_Dev_SiegeDamageSelfTest_Expect___TypeInfo,10);
		pSStack_b8 = "Pistol";
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_98 = 0x0;
		pSStack_a0 = 0x0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_74 = 0;
		uStack_80 = 0;
		uStack_7c = 0;
		func_0x026009b8(&pSStack_b8);
		pSStack_b0 = "PistolData";
		func_0x026009b8(&pSStack_b0);
		pSStack_a8 = "Glock";
		func_0x026009b8(&pSStack_a8);
		pSStack_a0 = "GlockMag";
		func_0x026009b8(&pSStack_a0);
		pSVar3 = func_0x02600adc(int___TypeInfo,5);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_F964D6A19E6DE2A056EE320C87DB3C682C77F251230248FEB685934941A4B310);
		pSStack_98 = pSVar3;
		func_0x026009b8(&pSStack_98,pSVar3);
		uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
		uStack_80 = 0xbf800000;
		uStack_88 = 2;
		uStack_7c = 0x1a;
		uStack_78 = 1;
		func_0x05699ae0(auStack_100,&pSStack_b8,0x48);
		if (pWVar2 != null) {
			func_0x05699ae0(auStack_148,auStack_100,0x48);
			if ((int)pWVar2.Length != 0) {
				func_0x05699ae0(pWVar2.m_Items,auStack_148,0x48);
				func_0x026009b8(pWVar2.m_Items,0);
				pSStack_b8 = "Tec-9";
				uStack_78 = 0;
				uStack_74 = 0;
				uStack_80 = 0;
				uStack_7c = 0;
				uStack_88 = 0;
				uStack_90 = 0;
				pSStack_98 = 0x0;
				pSStack_a0 = 0x0;
				pSStack_a8 = 0x0;
				pSStack_b0 = 0x0;
				func_0x026009b8(&pSStack_b8);
				pSStack_b0 = "TEC9Data";
				func_0x026009b8(&pSStack_b0);
				pSStack_a8 = "TEC9";
				func_0x026009b8(&pSStack_a8);
				pSStack_a0 = "TEC9Mag";
				func_0x026009b8(&pSStack_a0);
				pSVar3 = func_0x02600adc(int___TypeInfo,5);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_399D2ACA50AC790AB1A20D75CCB1210A876542E8C2195BAFE726CF54AA52E6B9);
				pSStack_98 = pSVar3;
				func_0x026009b8(&pSStack_98,pSVar3);
				uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
				uStack_80 = 0x449ec000;
				uStack_88 = 0x100000004;
				uStack_7c = 0x30;
				uStack_78 = 1;
				func_0x05699ae0(auStack_190,&pSStack_b8,0x48);
				if (1 < (uint)pWVar2.Length) {
					func_0x05699ae0(pWVar2.m_Items + 1,auStack_190,0x48);
					func_0x026009b8(pWVar2.m_Items + 1,0);
					uStack_78 = 0;
					uStack_74 = 0;
					uStack_80 = 0;
					uStack_7c = 0;
					uStack_88 = 0;
					uStack_90 = 0;
					pSStack_98 = 0x0;
					pSStack_a0 = 0x0;
					pSStack_b8 = "Glock";
					pSStack_a8 = 0x0;
					pSStack_b0 = 0x0;
					func_0x026009b8(&pSStack_b8);
					pSStack_b0 = "StoatA2Data";
					func_0x026009b8(&pSStack_b0);
					pSStack_a8 = "StoatA2";
					func_0x026009b8(&pSStack_a8);
					pSStack_a0 = "StoatA2Mag";
					func_0x026009b8(&pSStack_a0);
					pSVar3 = func_0x02600adc(int___TypeInfo,5);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_09CBB4AEDE1A5B2F8D599FD184CA17E1AD2248C49B0C8123243852273B0C686C);
					pSStack_98 = pSVar3;
					func_0x026009b8(&pSStack_98,pSVar3);
					uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
					uStack_88 = 0x100000004;
					uStack_80 = 0x44898000;
					uStack_7c = 0x32;
					uStack_78 = 1;
					func_0x05699ae0(auStack_1d8,&pSStack_b8,0x48);
					if (2 < (uint)pWVar2.Length) {
						func_0x05699ae0(pWVar2.m_Items + 2,auStack_1d8,0x48);
						func_0x026009b8(pWVar2.m_Items + 2,0);
						pSStack_b8 = "MP7";
						uStack_78 = 0;
						uStack_74 = 0;
						uStack_80 = 0;
						uStack_7c = 0;
						uStack_88 = 0;
						uStack_90 = 0;
						pSStack_98 = 0x0;
						pSStack_a0 = 0x0;
						pSStack_a8 = 0x0;
						pSStack_b0 = 0x0;
						func_0x026009b8(&pSStack_b8);
						pSStack_b0 = "WrenPDWData";
						func_0x026009b8(&pSStack_b0);
						pSStack_a8 = "WrenPDW";
						func_0x026009b8(&pSStack_a8);
						pSStack_a0 = "WrenPDWMag";
						func_0x026009b8(&pSStack_a0);
						pSVar3 = func_0x02600adc(int___TypeInfo,5);
						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_AC2A6FBE92B49F7819C4CE5BD2336578B0BC3EBA2FA8AA001C13D4CF3D66062A);
						pSStack_98 = pSVar3;
						func_0x026009b8(&pSStack_98,pSVar3);
						uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
						uStack_88 = 0x100000004;
						uStack_80 = 0x44610000;
						uStack_7c = 0x3c;
						uStack_78 = 1;
						func_0x05699ae0(auStack_220,&pSStack_b8,0x48);
						if (3 < (uint)pWVar2.Length) {
							func_0x05699ae0(pWVar2.m_Items + 3,auStack_220,0x48);
							func_0x026009b8(pWVar2.m_Items + 3,0);
							pSStack_b8 = "P90";
							uStack_78 = 0;
							uStack_74 = 0;
							uStack_80 = 0;
							uStack_7c = 0;
							uStack_88 = 0;
							uStack_90 = 0;
							pSStack_98 = 0x0;
							pSStack_a0 = 0x0;
							pSStack_a8 = 0x0;
							pSStack_b0 = 0x0;
							func_0x026009b8(&pSStack_b8);
							pSStack_b0 = "Hornet50Data";
							func_0x026009b8(&pSStack_b0);
							pSStack_a8 = "Hornet50";
							func_0x026009b8(&pSStack_a8);
							pSStack_a0 = "Hornet50Mag";
							func_0x026009b8(&pSStack_a0);
							pSVar3 = func_0x02600adc(int___TypeInfo,5);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_90C18F89CDBF759C65E8BA53044C43019DFE255EB93C86AD488279B548F64AAD);
							pSStack_98 = pSVar3;
							func_0x026009b8(&pSStack_98,pSVar3);
							uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
							uStack_80 = 0x44728000;
							uStack_88 = 0x100000005;
							uStack_7c = 0x4b;
							uStack_78 = 1;
							func_0x05699ae0(auStack_268,&pSStack_b8,0x48);
							if (4 < (uint)pWVar2.Length) {
								func_0x05699ae0(pWVar2.m_Items + 4,auStack_268,0x48);
								func_0x026009b8(pWVar2.m_Items + 4,0);
								pSStack_b8 = "AR";
								uStack_78 = 0;
								uStack_74 = 0;
								uStack_80 = 0;
								uStack_7c = 0;
								uStack_88 = 0;
								uStack_90 = 0;
								pSStack_98 = 0x0;
								pSStack_a0 = 0x0;
								pSStack_a8 = 0x0;
								pSStack_b0 = 0x0;
								func_0x026009b8(&pSStack_b8);
								pSStack_b0 = "MartenC5Data";
								func_0x026009b8(&pSStack_b0);
								pSStack_a8 = "MartenC5";
								func_0x026009b8(&pSStack_a8);
								pSStack_a0 = "MartenC5Mag";
								func_0x026009b8(&pSStack_a0);
								pSVar3 = func_0x02600adc(int___TypeInfo,5);
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_CA95A1E490455A865C204CAF5793BB89ABC71E6A33CB16E3EA2E4A06D89708CA);
								pSStack_98 = pSVar3;
								func_0x026009b8(&pSStack_98,pSVar3);
								uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
								uStack_88 = 2;
								uStack_80 = 0x43de0000;
								uStack_7c = 0x1e;
								uStack_78 = 1;
								func_0x05699ae0(auStack_2b0,&pSStack_b8,0x48);
								if (5 < (uint)pWVar2.Length) {
									func_0x05699ae0(pWVar2.m_Items + 5,auStack_2b0,0x48);
									func_0x026009b8(pWVar2.m_Items + 5,0);
									pSStack_b8 = "Draco";
									uStack_78 = 0;
									uStack_74 = 0;
									uStack_80 = 0;
									uStack_7c = 0;
									uStack_88 = 0;
									uStack_90 = 0;
									pSStack_98 = 0x0;
									pSStack_a0 = 0x0;
									pSStack_a8 = 0x0;
									pSStack_b0 = 0x0;
									func_0x026009b8(&pSStack_b8);
									pSStack_b0 = "Taiga39Data";
									func_0x026009b8(&pSStack_b0);
									pSStack_a8 = "Taiga39";
									func_0x026009b8(&pSStack_a8);
									pSStack_a0 = "Taiga39Mag";
									func_0x026009b8(&pSStack_a0);
									pSVar3 = func_0x02600adc(int___TypeInfo,5);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_A3C4EA9B68F93A023D5D0F13F6472E0944A7AB7E23C5D5849F63CFD5FFFFAB19);
									pSStack_98 = pSVar3;
									func_0x026009b8(&pSStack_98,pSVar3);
									uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
									uStack_80 = 0xbf800000;
									uStack_88 = 3;
									uStack_7c = 0x1e;
									uStack_78 = 1;
									func_0x05699ae0(auStack_2f8,&pSStack_b8,0x48);
									if (6 < (uint)pWVar2.Length) {
										func_0x05699ae0(pWVar2.m_Items + 6,auStack_2f8,0x48);
										func_0x026009b8(pWVar2.m_Items + 6,0);
										pSStack_b8 = "Revolver";
										uStack_78 = 0;
										uStack_74 = 0;
										uStack_80 = 0;
										uStack_7c = 0;
										uStack_88 = 0;
										uStack_90 = 0;
										pSStack_98 = 0x0;
										pSStack_a0 = 0x0;
										pSStack_a8 = 0x0;
										pSStack_b0 = 0x0;
										func_0x026009b8(&pSStack_b8);
										pSStack_b0 = "BadgerData";
										func_0x026009b8(&pSStack_b0);
										pSStack_a8 = "Badger";
										func_0x026009b8(&pSStack_a8);
										pSStack_a0 = "";
										func_0x026009b8(&pSStack_a0);
										pSVar3 = func_0x02600adc(int___TypeInfo,5);
										System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_56627E792D9F78B7B06F0515195AC5E019751786D7ACEA87BCB5D352D8FAC097);
										pSStack_98 = pSVar3;
										func_0x026009b8(&pSStack_98,pSVar3);
										uStack_90 = CONCAT35(uStack_90._5_3_,0x13f400000);
										uStack_88 = 2;
										uStack_80 = 0xbf800000;
										uStack_7c = 6;
										uStack_78 = 1;
										func_0x05699ae0(auStack_340,&pSStack_b8,0x48);
										if (7 < (uint)pWVar2.Length) {
											func_0x05699ae0(pWVar2.m_Items + 7,auStack_340,0x48);
											func_0x026009b8(pWVar2.m_Items + 7,0);
											pSStack_b8 = "Sniper";
											uStack_78 = 0;
											uStack_74 = 0;
											uStack_80 = 0;
											uStack_7c = 0;
											uStack_88 = 0;
											uStack_90 = 0;
											pSStack_98 = 0x0;
											pSStack_a0 = 0x0;
											pSStack_a8 = 0x0;
											pSStack_b0 = 0x0;
											func_0x026009b8(&pSStack_b8);
											pSStack_b0 = "Osprey50Data";
											func_0x026009b8(&pSStack_b0);
											pSStack_a8 = "Osprey50";
											func_0x026009b8(&pSStack_a8);
											pSStack_a0 = "Osprey50Mag";
											func_0x026009b8(&pSStack_a0);
											pSVar3 = func_0x02600adc(int___TypeInfo,5);
											System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_9B87FA19C6FD9BD01FA76256AB6EA80AD45BE2BF5B9416A7907C12B8AC296068);
											pSStack_98 = pSVar3;
											func_0x026009b8(&pSStack_98,pSVar3);
											uStack_90 = CONCAT35(uStack_90._5_3_,0x100000000);
											uStack_90 = CONCAT44(uStack_90._4_4_,0x3f19999a);
											uStack_80 = 0xbf800000;
											uStack_88 = 1;
											uStack_7c = 8;
											uStack_78 = 1;
											func_0x05699ae0(auStack_388,&pSStack_b8,0x48);
											if (8 < (uint)pWVar2.Length) {
												func_0x05699ae0(pWVar2.m_Items + 8,auStack_388,0x48);
												func_0x026009b8(pWVar2.m_Items + 8,0);
												pSStack_b8 = "Shotgun";
												uStack_78 = 0;
												uStack_74 = 0;
												uStack_80 = 0;
												uStack_7c = 0;
												uStack_88 = 0;
												uStack_90 = 0;
												pSStack_98 = 0x0;
												pSStack_a0 = 0x0;
												pSStack_a8 = 0x0;
												pSStack_b0 = 0x0;
												func_0x026009b8(&pSStack_b8);
												pSStack_b0 = "Harrow12Data";
												func_0x026009b8(&pSStack_b0);
												pSStack_a8 = "Harrow12";
												func_0x026009b8(&pSStack_a8);
												pSStack_a0 = "";
												func_0x026009b8(&pSStack_a0);
												pSVar3 = func_0x02600adc(int___TypeInfo,5);
												System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar3, _Field_<PrivateImplementationDetails>_D64D27D8D8BFB287FF2F4F3906C8A5DDEFBD28AC446DD76CBF4F052D5458EE7C);
												pSStack_98 = pSVar3;
												func_0x026009b8(&pSStack_98,pSVar3);
												uStack_90 = CONCAT35(uStack_90._5_3_,0x3f400000);
												uStack_88 = 1;
												uStack_80 = 0x42ae0000;
												uStack_7c = 0xb;
												uStack_78 = 8;
												func_0x05699ae0(auStack_3d0,&pSStack_b8,0x48);
												if (9 < (uint)pWVar2.Length) {
													func_0x05699ae0(pWVar2.m_Items + 9,auStack_3d0,0x48);
													func_0x026009b8(pWVar2.m_Items + 9,0);
													ppWVar4 = &Wardraft_Dev_SiegeDamageSelfTest.Table;
													*ppWVar4 = pWVar2;
													func_0x026009b8(ppWVar4,pWVar2);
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Transform <RealHitboxes>g__T|22_0(string n, Vector3 p, ref SiegeDamageSelfTest.<>c__DisplayClass22_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != null) && (parent = UnityEngine_GameObject.get_transform(*param_5), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				value.y = (float)param_2;
				value.x = (float)param_1;
				value.z = param_3;
				UnityEngine_Transform.set_localPosition(__this_00,value);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}
}

