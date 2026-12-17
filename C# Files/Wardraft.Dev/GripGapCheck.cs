// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct GripGapCheck.Result // TypeDefIndex: 1007
{
	// Fields
	public float maxGap; // 0x0
	public float meanGap; // 0x4
	public int samples; // 0x8
	public int seamOpen; // 0xC
	public string detail; // 0x10
}

// Namespace: Wardraft.Dev
public static class GripGapCheck // TypeDefIndex: 1008
{
	// Fields
	private const int Probe = 31;

	// Methods

	public static GripGapCheck.Result MeasureMounted(GameObject gunRoot, Transform grip)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		System_Collections_Generic_Dictionary_object__int__o *pSVar8;
		System_Object_array *pSVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_GameObject_o *pUVar12;
		System_String_o *pSVar13;
		UnityEngine_MeshCollider_o *pUVar14;
		UnityEngine_Mesh_o *pUVar15;
		UnityEngine_GameObject_o *pUVar16;
		UnityEngine_Vector3_array *pUVar17;
		System_Int32_array *pSVar18;
		long lVar19;
		Il2CppObject *pIVar20;
		uint uVar21;
		System_Object_array *pSVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		ulong uVar24;
		uint uVar25;
		int iVar26;
		uint uVar27;
		UnityEngine_Object_o *pUVar28;
		UnityEngine_Collider_o *this;
		ulong uVar29;
		float *pfVar30;
		undefined4 uVar31;
		undefined4 uVar33;
		undefined8 uVar32;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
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
		UnityEngine_Vector3_o origin;
		float fStack_20c;
		float afStack_208 [2];
		int iStack_200;
		float fStack_1fc;
		float fStack_1f8;
		undefined4 uStack_1f4;
		undefined8 uStack_1f0;
		System_Collections_Generic_List_object__o **ppSStack_1e8;
		undefined8 *puStack_1e0;
		undefined8 *puStack_1d8;
		System_Collections_Generic_Dictionary_object__int__o **ppSStack_1d0;
		undefined8 *puStack_1c8;
		undefined8 *puStack_1c0;
		System_Collections_Generic_List_object__o **ppSStack_1b8;
		undefined8 *puStack_1b0;
		undefined8 *puStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		UnityEngine_RaycastHit_o UStack_120;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		System_String_o *pSStack_e0;
		System_Collections_Generic_List_object__o *pSStack_d8;
		System_Collections_Generic_Dictionary_object__int__o *pSStack_d0;
		System_Collections_Generic_List_object__o *pSStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		System_String_o *apSStack_b0 [2];

		pSStack_e0 = "";
		uStack_c0 = 0;
		uStack_b8 = 0;
		apSStack_b0[0] = 0x0;
		pSStack_d0 = 0x0;
		pSStack_c8 = 0x0;
		uStack_130 = 0;
		uStack_128 = 0;
		uStack_140 = 0;
		uStack_138 = 0;
		uStack_150 = 0;
		uStack_180 = 0;
		uStack_178 = 0;
		uStack_198 = 0;
		uStack_190 = 0;
		uStack_188 = 0;
		uStack_1a0 = 0;
		uStack_f0 = 0;
		uStack_e8 = 0;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		uStack_158 = 0;
		uStack_160 = 0;
		uStack_168 = 0;
		uStack_170 = 0;
		pSStack_d8 = 0x0;
		func_0x026009b8(&pSStack_e0);
		apSStack_b0[0] = pSStack_e0;
		uStack_b8 = uStack_e8;
		uStack_c0 = uStack_f0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(gunRoot,null);
		if (!bVar5) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(grip,null);
			if (!bVar5) {
				pSVar7 =  func_0x02600c80(System_Collections_Generic_List<MeshCollider>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar7, Method_System_Collections_Generic_List<MeshCollider>__ctor__);
				pSStack_c8 = pSVar7;
				pSVar8 =  func_0x02600c80(System_Collections_Generic_Dictionary<GameObject,_int>_TypeInfo);
				System_Collections_Generic_Dictionary<object,_int>.ctor(pSVar8, Method_System_Collections_Generic_Dictionary<GameObject,_int>__ctor__);
				pSStack_d0 = pSVar8;
				pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar7, Method_System_Collections_Generic_List<Collider>__ctor__);
				ppSStack_1e8 = &pSStack_c8;
				puStack_1e0 = &uStack_138;
				puStack_1d8 = &uStack_140;
				uStack_1f0 = 0;
				puStack_1c0 = &uStack_180;
				ppSStack_1b8 = &pSStack_d8;
				ppSStack_1d0 = &pSStack_d0;
				puStack_1c8 = &uStack_170;
				puStack_1b0 = &uStack_198;
				puStack_1a8 = &uStack_1a0;
				pSStack_d8 = pSVar7;
				pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(gunRoot,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
				uVar21 = (uint)pSVar9.Length;
				if (0 < (int)uVar21) {
					uVar25 = 0;
					do {
						this = pSVar9[(int)uVar25];
						bVar5 = UnityEngine_Collider.get_enabled(this);
						if (bVar5) {
							UnityEngine_Collider.set_enabled(this,false);
							pMVar4 = Method_System_Collections_Generic_List<Collider>_Add__;
							pSVar22 = pSStack_d8._items;
							pSStack_d8._version = pSStack_d8._version + 1;
							uVar21 = pSStack_d8._size;
							if (uVar21 < (uint)pSVar22.Length) {
								pSStack_d8._size = uVar21 + 1;
								pSVar22[(int)uVar21] = this;
								func_0x026009b8(pSVar22.m_Items + (int)uVar21,this);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSStack_d8,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar21 = (uint)pSVar9.Length;
						uVar25 = uVar25 + 1;
					} while ((int)uVar25 < (int)uVar21);
				}
				pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(gunRoot,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
				uVar21 = (uint)pSVar9.Length;
				if (0 < (int)uVar21) {
					uVar25 = 0;
					do {
						pUVar28 = pSVar9[(int)uVar25];
						pUVar10 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
						if (!bVar5) {
							pUVar11 = UnityEngine_Component.get_transform(pUVar28);
							bVar5 = UnityEngine_Transform.IsChildOf(pUVar11,grip);
							if (!bVar5) {
								pUVar10 =  UnityEngine_Component.GetComponent<object>(pUVar28,  Method_UnityEngine_Component_GetComponent<Renderer>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
								if (!bVar5) {
									bVar5 = UnityEngine_Renderer.get_enabled(pUVar10);
									if (bVar5) {
										pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
										bVar5 = UnityEngine_GameObject.get_activeInHierarchy(pUVar12);
										if (bVar5) {
											pSVar13 = UnityEngine_Object.get_name(pUVar28);
											bVar5 = System_String.op_Equality(pSVar13,"Flash");
											if (!bVar5) {
												pSVar13 = UnityEngine_Object.get_name(pUVar28);
												bVar5 = System_String.StartsWith(pSVar13,"Round_");
												if (!bVar5) {
													pUVar10 =  UnityEngine_Component.GetComponentInParent<object>(pUVar28,  Method_UnityEngine_Component_GetComponentInParent<AttachmentInfo>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
													if (!bVar5) {
														pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
														pUVar14 =  UnityEngine_GameObject.AddComponent<object>(pUVar12,

																										Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
														pUVar15 = UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
														UnityEngine_MeshCollider.set_sharedMesh(pUVar14,pUVar15);
														pSVar8 = pSStack_d0;
														pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
														pUVar16 = UnityEngine_Component.get_gameObject(pUVar28);
														iVar6 = UnityEngine_GameObject.get_layer(pUVar16);
														if (pSVar8 == null)
														{
															ThrowNullReferenceException();
														}
														System_Collections_Generic_Dictionary<object,_int>.set_Item(pSVar8,pUVar12,iVar6,  Method_System_Collections_Generic_Dictionary<GameObject,_int>_set_Item__);
														pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
														UnityEngine_GameObject.set_layer(pUVar12,0x1f);
														pMVar4 = Method_System_Collections_Generic_List<MeshCollider>_Add__;
														pSVar22 = pSStack_c8._items;
														pSStack_c8._version = pSStack_c8._version + 1;
														uVar21 = pSStack_c8._size;
														if (uVar21 < (uint)pSVar22.Length) {
															pSStack_c8._size = uVar21 + 1;
															pSVar22[(int)uVar21] = pUVar14;
															func_0x026009b8(pSVar22.m_Items + (int)uVar21,pUVar14);
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(pSStack_c8,pUVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
														}
													}
												}
											}
										}
									}
								}
							}
						}
						uVar21 = (uint)pSVar9.Length;
						uVar25 = uVar25 + 1;
					} while ((int)uVar25 < (int)uVar21);
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(grip,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
				uVar21 = (uint)pSVar9.Length;
				fVar45 = 0.0;
				if (0 < (int)uVar21) {
					uVar25 = 0;
					fVar45 = 0.0;
					do {
						pUVar28 = pSVar9[(int)uVar25];
						pSVar13 = UnityEngine_Object.get_name(pUVar28);
						bVar5 = System_String.op_Inequality(pSVar13,"Body");
						if (!bVar5) {
							pUVar10 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
							if (!bVar5) {
								pUVar15 = UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
								pUVar17 = UnityEngine_Mesh.get_vertices(pUVar15);
								pSVar18 = UnityEngine_Mesh.get_triangles(pUVar15);
								pUVar11 = UnityEngine_Component.get_transform(pUVar28);
								uVar21 = (uint)pSVar18.Length;
								if (0 < (int)uVar21) {
									uVar27 = 0;
									do {
										uVar2 = pSVar18[(int)uVar27];
										uVar1 = (uint)pUVar17.Length;
										uVar3 = pSVar18[(int)(uVar27 + 1)];
										uVar21 = pSVar18[(int)(uVar27 + 2)];
										uVar34 = pUVar17[(int)uVar3].x;
										uVar35 = pUVar17[(int)uVar3].y;
										uVar31 = pUVar17[(int)uVar21].x;
										uVar33 = pUVar17[(int)uVar21].y;
										uVar36 = pUVar17[(int)uVar2].x;
										uVar37 = pUVar17[(int)uVar2].y;
										fVar44 = (float)uVar35;
										if ((float)uVar33 <= (float)uVar35) {
											fVar44 = (float)uVar33;
										}
										fVar38 = (float)uVar37;
										if (fVar44 <= (float)uVar37) {
											fVar38 = fVar44;
										}
										if (-0.0049 <= fVar38) {
											fVar41 = pUVar17[(int)uVar2].z;
											fVar40 = pUVar17[(int)uVar3].z;
											fVar39 = pUVar17[(int)uVar21].z;
											uVar32 = NEON_rev64(CONCAT44((float)uVar33 - (float)uVar37, (float)uVar31 - (float)uVar36),4);
											fVar38 = ((float)uVar34 - (float)uVar36) * (float)uVar32 - ((float)uVar35 - (float)uVar37) * (float)((ulong)uVar32 >> 0x20);
											fVar43 = (fVar39 - fVar41) * ((float)uVar35 - (float)uVar37) - (fVar40 - fVar41) * ((float)uVar33 - (float)uVar37);
											fVar42 = (fVar40 - fVar41) * ((float)uVar31 - (float)uVar36) - (fVar39 - fVar41) * ((float)uVar34 - (float)uVar36);
											fVar44 = fVar38 * fVar38 + fVar43 * fVar43 + fVar42 * fVar42;
											if (1e-12 <= fVar44) {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar44 = SQRT(fVar44);
												if (fVar44 <= 1e-05) {
													pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar43 = (pUVar23.zeroVector).x;
													fVar42 = (pUVar23.zeroVector).y;
													fVar38 = (pUVar23.zeroVector).z;
												}
												else {
													fVar43 = fVar43 / fVar44;
													fVar42 = fVar42 / fVar44;
													fVar38 = fVar38 / fVar44;
												}
												pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
												if (0.7 <= fVar38 * (pUVar23.upVector).z + fVar43 * (pUVar23.upVector).x + fVar42 * (pUVar23.upVector).y) {
													lVar19 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
													uVar21 = (uint)*(ulong *)(lVar19 + 0x18);
													uVar32 = NEON_fmov(0x40400000,4);
													fVar44 = ((float)uVar36 + (float)uVar34 + (float)uVar31) / (float)uVar32;
													fVar38 = ((float)uVar37 + (float)uVar35 + (float)uVar33) / (float)((ulong)uVar32 >> 0x20);
													fVar42 = (fVar41 + fVar40 + fVar39) / 3.0;
													*(ulong *)(lVar19 + 0x20) = CONCAT44(fVar38,fVar44);
													*(float *)(lVar19 + 0x28) = fVar42;
													*(ulong *)(lVar19 + 0x2c) = CONCAT44(fVar38 + ((float)uVar37 - fVar38) * 0.9, fVar44 + ((float)uVar36 - fVar44) * 0.9);
													*(float *)(lVar19 + 0x34) = fVar42 + (fVar41 - fVar42) * 0.9;
													*(ulong *)(lVar19 + 0x38) = CONCAT44(fVar38 + ((float)uVar35 - fVar38) * 0.9, fVar44 + ((float)uVar34 - fVar44) * 0.9);
													*(float *)(lVar19 + 0x40) = fVar42 + (fVar40 - fVar42) * 0.9;
													*(ulong *)(lVar19 + 0x44) = CONCAT44(fVar38 + ((float)uVar33 - fVar38) * 0.9, fVar44 + ((float)uVar31 - fVar44) * 0.9);
													*(float *)(lVar19 + 0x4c) = fVar42 + (fVar39 - fVar42) * 0.9;
													if (0 < (int)uVar21) {
														uVar29 = 0;
														uVar24 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
														pfVar30 = (float *)(lVar19 + 0x28);
														do {
															UVar46 = UnityEngine_Transform.TransformPoint(pUVar11,pfVar30[-2],pfVar30[-1],*pfVar30);
															pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
															UVar47 = UnityEngine_Transform.TransformDirection(pUVar11,(pUVar23.upVector).x,(pUVar23.upVector).y, (pUVar23.upVector).z);
															if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															origin.x = UVar46.x - UVar47.x * 0.01;
															origin.y = UVar46.y - UVar47.y * 0.01;
															origin.z = UVar46.z - UVar47.z * 0.01;
															bVar5 = UnityEngine_Physics.Raycast(origin,UVar47,&UStack_120,0.04,-0x80000000,1);
															if (bVar5) {
																fVar44 = UnityEngine_RaycastHit.get_distance(&UStack_120);
																fVar44 = fVar44 + -0.01;
																if (fVar44 <= 0.0) {
																	fVar44 = 0.0;
																}
																fVar45 = fVar45 + fVar44;
																fVar38 = (float)uStack_c0;
																if ((float)uStack_c0 <= fVar44) {
																	fVar38 = fVar44;
																}
																uStack_b8 = CONCAT44(uStack_b8._4_4_,(int)uStack_b8 + 1);
																uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar38);
															}
															uVar24 = (ulong)*(uint *)(lVar19 + 0x18);
															uVar29 = uVar29 + 1;
															pfVar30 = pfVar30 + 3;
														} while ((long)uVar29 < (long)(int)*(uint *)(lVar19 + 0x18));
													}
												}
											}
										}
										uVar21 = (uint)pSVar18.Length;
										uVar27 = uVar27 + 3;
									} while ((int)uVar27 < (int)uVar21);
								}
							}
						}
						uVar21 = (uint)pSVar9.Length;
						uVar25 = uVar25 + 1;
					} while ((int)uVar25 < (int)uVar21);
				}
				fVar44 = 0.0;
				if (0 < (int)uStack_b8) {
					fVar44 = fVar45 / (float)(int)uStack_b8;
				}
				uStack_c0 = CONCAT44(fVar44,(float)uStack_c0);
				pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(grip,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
				uVar21 = (uint)pSVar9.Length;
				if (0 < (int)uVar21) {
					uVar25 = 0;
					do {
						pUVar28 = pSVar9[(int)uVar25];
						pSVar13 = UnityEngine_Object.get_name(pUVar28);
						bVar5 = System_String.op_Inequality(pSVar13,"Body");
						if (!bVar5) {
							pUVar10 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
							if (!bVar5) {
								pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
								pUVar14 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
								pUVar15 = UnityEngine_MeshFilter.get_sharedMesh(pUVar28);
								UnityEngine_MeshCollider.set_sharedMesh(pUVar14,pUVar15);
								pSVar8 = pSStack_d0;
								pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
								pUVar16 = UnityEngine_Component.get_gameObject(pUVar28);
								iVar6 = UnityEngine_GameObject.get_layer(pUVar16);
								System_Collections_Generic_Dictionary<object,_int>.set_Item(pSVar8,pUVar12,iVar6,  Method_System_Collections_Generic_Dictionary<GameObject,_int>_set_Item__);
								pUVar12 = UnityEngine_Component.get_gameObject(pUVar28);
								UnityEngine_GameObject.set_layer(pUVar12,0x1f);
								pMVar4 = Method_System_Collections_Generic_List<MeshCollider>_Add__;
								pSVar22 = pSStack_c8._items;
								pSStack_c8._version = pSStack_c8._version + 1;
								uVar21 = pSStack_c8._size;
								if (uVar21 < (uint)pSVar22.Length) {
									pSStack_c8._size = uVar21 + 1;
									pSVar22[(int)uVar21] = pUVar14;
									func_0x026009b8(pSVar22.m_Items + (int)uVar21,pUVar14);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSStack_c8,pUVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						uVar21 = (uint)pSVar9.Length;
						uVar25 = uVar25 + 1;
					} while ((int)uVar25 < (int)uVar21);
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				fVar45 = -0.0005;
				iVar6 = 0;
				do {
					iVar26 = 0;
					do {
						func_0x05699b70(((float)iVar26 * 3.1415927) / 6.0,afStack_208,&fStack_20c);
						UVar46 = UnityEngine_Transform.TransformPoint(grip,fStack_20c * 0.05 + 0.0,fVar45 + 0.0,afStack_208[0] * 0.05 + 0.0);
						UVar47 = UnityEngine_Transform.TransformPoint(grip,0.0,fVar45,0.0);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Physics.Linecast(UVar46,UVar47,-0x80000000,1);
						iVar26 = iVar26 + 1;
						iVar6 = iVar6 + (~(uint)bVar5 & 1);
					} while (iVar26 != 0xc);
					fVar45 = fVar45 + -0.0007;
				} while (-0.0096 <= fVar45);
				uStack_b8 = CONCAT44(iVar6,(int)uStack_b8);
				pSVar9 = func_0x02600adc(object___TypeInfo,5);
				uStack_1f4 = (int)uStack_b8;
				pIVar20 = func_0x02600b74(int_TypeInfo,&uStack_1f4);
				if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar9.obj).klass)._1).element_class), lVar19 == 0))
				{
					uVar32 = func_0x02600cac();
					FUN_02600b5c(uVar32,0);
				}
				pSVar9[0] = pIVar20;
				func_0x026009b8(pSVar9.m_Items,pIVar20);
				fStack_1f8 = (float)uStack_c0 * 1000.0;
				pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_1f8);
				if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar9.obj).klass)._1).element_class), lVar19 == 0))
				{
					uVar32 = func_0x02600cac();
					FUN_02600b5c(uVar32,0);
				}
				pSVar9[1] = pIVar20;
				func_0x026009b8(pSVar9.m_Items + 1,pIVar20);
				fStack_1fc = uStack_c0._4_4_ * 1000.0;
				pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_1fc);
				if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar9.obj).klass)._1).element_class), lVar19 == 0))
				{
					uVar32 = func_0x02600cac();
					FUN_02600b5c(uVar32,0);
				}
				pSVar9[2] = pIVar20;
				func_0x026009b8(pSVar9.m_Items + 2,pIVar20);
				iStack_200 = iVar6;
				pIVar20 = func_0x02600b74(int_TypeInfo,&iStack_200);
				if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar9.obj).klass)._1).element_class), lVar19 == 0))
				{
					uVar32 = func_0x02600cac();
					FUN_02600b5c(uVar32,0);
				}
				pSVar9[3] = pIVar20;
				func_0x026009b8(pSVar9.m_Items + 3,pIVar20);
				afStack_208[1] = 2.35418e-43;
				pIVar20 = func_0x02600b74(int_TypeInfo,afStack_208 + 1);
				if ((pIVar20 != null) && (lVar19 = func_0x02600b70(pIVar20,(((pSVar9.obj).klass)._1).element_class), lVar19 == 0))
				{
					uVar32 = func_0x02600cac();
					FUN_02600b5c(uVar32,0);
				}
				pSVar9[4] = pIVar20;
				func_0x026009b8(pSVar9.m_Items + 4,pIVar20);
				apSStack_b0[0] = System_String.Format("{0} upward clamp samples under the gun: max gap {1:F2} mm, mean {2:F2} mm; clamp-post seam: {3}/{4} see-through rays",pSVar9);
				func_0x026009b8(apSStack_b0);
				func_0x02291650(&uStack_1f0);
				goto LAB_0297b24c;
			}
		}
		uStack_c0 = CONCAT44(uStack_c0._4_4_,0x42c60000);
		apSStack_b0[0] = "no grip";
		func_0x026009b8(apSStack_b0);
		LAB_0297b24c:
		__return_storage_ptr__.detail = apSStack_b0[0];
		__return_storage_ptr__.samples = (int)uStack_b8;
		__return_storage_ptr__.seamOpen = uStack_b8._4_4_;
		__return_storage_ptr__.maxGap = (float)uStack_c0;
		__return_storage_ptr__.meanGap = uStack_c0._4_4_;
		return;
	}

	public static GripGapCheck.Result MeasurePrefab(GameObject gunPrefab)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		bool bVar2;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *this;
		UnityEngine_Object_o *obj;
		System_Object_array *pSVar3;
		Wardraft_Weapons_Attachments_GunAttachments_o *__this_00;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar4;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar5;
		uint uVar6;
		Wardraft_Dev_GripGapCheck_Result_o WStack_a8;
		Wardraft_Dev_GripGapCheck_Result_o WStack_90;

		WStack_90.maxGap = 0.0;
		WStack_90.meanGap = 0.0;
		WStack_90.samples = 0;
		WStack_90.seamOpen = 0;
		WStack_90.detail = 0x0;
		this =  UnityEngine_Resources.Load<object>("AttachmentLibrary", Method_UnityEngine_Resources_Load<AttachmentLibrary>__);
		rotation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		obj =  UnityEngine_Object.Instantiate<object>(gunPrefab,(UnityEngine_Vector3_o)ZEXT812(0x442f000000000000), rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
		pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(obj,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
		uVar1 = (uint)pSVar3.Length;
		if (0 < (int)uVar1) {
			uVar6 = 0;
			do {
				if (pSVar3[(int)uVar6] == null)
				{
					ThrowNullReferenceException();
				}
				UnityEngine_Rigidbody.set_isKinematic(pSVar3[(int)uVar6],true);
				uVar1 = (uint)pSVar3.Length;
				uVar6 = uVar6 + 1;
			} while ((int)uVar6 < (int)uVar1);
		}
		__this_00 =  UnityEngine_GameObject.GetComponent<object>(obj,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			pWVar4 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(__this_00,2,0x11);
			if (pWVar4 != null) {
				x =  Wardraft_Weapons_Attachments_AttachmentLibrary.Prefab(this,0x11,pWVar4.variant);
				goto LAB_0297b7f4;
			}
		}
		else {
			pWVar4 = 0x0;
		}
		x = 0x0;
		LAB_0297b7f4:
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			WStack_90.samples = 0;
			WStack_90.seamOpen = 0;
			WStack_90.maxGap = 99.0;
			WStack_90.meanGap = 0.0;
			WStack_90.detail = "no grip mount / prefab";
			func_0x026009b8(&WStack_90.detail);
		}
		else {
			pUVar5 = pWVar4.point;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			__this_01 =  UnityEngine_Object.Instantiate<object>(x,pUVar5,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
			pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
			UnityEngine_Transform.set_localPosition(pUVar5,UnityEngine_Vector3.zeroVector);
			pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
			UnityEngine_Transform.set_localRotation(pUVar5,UnityEngine_Quaternion.identityQuaternion);
			pUVar5 = UnityEngine_GameObject.get_transform(__this_01);
			Wardraft_Dev_GripGapCheck.MeasureMounted(&WStack_a8,obj,pUVar5,method_00);
			WStack_90.samples = WStack_a8.samples;
			WStack_90.seamOpen = WStack_a8.seamOpen;
			WStack_90.maxGap = WStack_a8.maxGap;
			WStack_90.meanGap = WStack_a8.meanGap;
			WStack_90.detail = WStack_a8.detail;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DestroyImmediate(obj);
		__return_storage_ptr__.detail = WStack_90.detail;
		__return_storage_ptr__.samples = WStack_90.samples;
		__return_storage_ptr__.seamOpen = WStack_90.seamOpen;
		__return_storage_ptr__.maxGap = WStack_90.maxGap;
		__return_storage_ptr__.meanGap = WStack_90.meanGap;
		return;
	}
}

