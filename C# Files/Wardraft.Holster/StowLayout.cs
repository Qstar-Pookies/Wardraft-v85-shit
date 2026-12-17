// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct StowLayout.Shape // TypeDefIndex: 704
{
	// Fields
	public Bounds bounds; // 0x0
	public Quaternion gunToCanonical; // 0x18
	public bool longGun; // 0x28
	public bool valid; // 0x29
}

// Namespace: 
public struct StowLayout.Placement // TypeDefIndex: 705
{
	// Fields
	public Vector3 position; // 0x0
	public Quaternion rotation; // 0xC
	public Vector3 min; // 0x1C
	public Vector3 max; // 0x28
}

// Namespace: Wardraft.Holster
public static class StowLayout // TypeDefIndex: 706
{
	// Methods

	public static StowLayout.Shape Measure(Grabbable item)
	{
		int iVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined1 uVar4;
		bool bVar5;
		bool bVar6;
		UnityEngine_Transform_o *this;
		UnityEngine_Object_o *x;
		System_Object_array *pSVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Mesh_o *__this_00;
		System_Object_array *extraout_x0;
		System_Object_array *pSVar9;
		Wardraft_Holster_HolsterSettings_o *pWVar10;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		char cVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_MeshFilter_o *__this_01;
		uint uVar15;
		uint uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		ulong uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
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
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Quaternion_o UVar40;
		UnityEngine_Vector3_o upwards;
		float fStack_104;
		UnityEngine_Bounds_o UStack_100;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		undefined1 uStack_a8;
		undefined1 uStack_a7;
		undefined2 uStack_a6;

		uStack_e8 = 0;
		uStack_e0 = 0;
		uStack_d8 = 0;
		pUVar11 = UnityEngine_Quaternion_TypeInfo.static_fields;
		uVar27 = (pUVar11.identityQuaternion).z;
		uVar28 = (pUVar11.identityQuaternion).w;
		uVar21 = (pUVar11.identityQuaternion).x;
		uVar25 = (pUVar11.identityQuaternion).y;
		uStack_c0 = uStack_d8;
		uStack_c8 = uStack_e0;
		uStack_d0 = uStack_e8;
		uStack_a8 = 0;
		uStack_a7 = 0;
		uStack_a6 = 0;
		fStack_b8 = (float)uVar21;
		fStack_b4 = (float)uVar25;
		fStack_b0 = (float)uVar27;
		fStack_ac = (float)uVar28;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(item,null);
		uVar4 = uStack_a8;
		if (bVar5) goto LAB_02882184;
		if (item == null) goto LAB_028821cc;
		this = UnityEngine_Component.get_transform(item);
		x =  UnityEngine_Component.GetComponent<object>(item, Method_UnityEngine_Component_GetComponent<Gun>__);
		pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar32 = (pUVar12.forwardVector).x;
		fVar33 = (pUVar12.forwardVector).y;
		fVar34 = (pUVar12.forwardVector).z;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			if (x == null) goto LAB_028821cc;
			pUVar14 = x[1].m_CachedPtr;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar5) {
				if ((x[1].m_CachedPtr == null) || (UVar39 = UnityEngine_Transform.get_forward(x[1].m_CachedPtr), this == null)) goto LAB_028821cc;
				UVar39 = UnityEngine_Transform.InverseTransformDirection(this,UVar39);
				fVar38 = UVar39.z;
				fVar36 = UVar39.y;
				fVar35 = UVar39.x;
				fVar37 = fVar38 * fVar38 + fVar35 * fVar35 + fVar36 * fVar36;
				if (0.0001 < fVar37) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar37 = SQRT(fVar37);
					if (fVar37 <= 1e-05) {
						pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar32 = (pUVar12.zeroVector).x;
						fVar33 = (pUVar12.zeroVector).y;
						fVar34 = (pUVar12.zeroVector).z;
					}
					else {
						fVar32 = fVar35 / fVar37;
						fVar33 = fVar36 / fVar37;
						fVar34 = fVar38 / fVar37;
					}
				}
			}
		}
		pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar35 = (pUVar12.upVector).x;
		fVar37 = (pUVar12.upVector).y;
		fVar36 = (pUVar12.upVector).z;
		fVar38 = fVar34 * fVar34 + fVar32 * fVar32 + fVar33 * fVar33;
		if (UnityEngine_Mathf.Epsilon <= fVar38) {
			fVar17 = fVar34 * fVar36 + fVar32 * fVar35 + fVar33 * fVar37;
			fVar35 = fVar35 - (fVar32 * fVar17) / fVar38;
			fVar37 = fVar37 - (fVar33 * fVar17) / fVar38;
			fVar36 = fVar36 - (fVar34 * fVar17) / fVar38;
		}
		if (fVar35 * fVar35 + fVar37 * fVar37 + fVar36 * fVar36 < 0.0001) {
			cVar13 = '\x01';
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = (pUVar12.forwardVector).x;
			fVar37 = (pUVar12.forwardVector).y;
			fVar36 = (pUVar12.forwardVector).z;
			if (cVar13 == '\0') {
				func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
				cRam0000000005e09131 = '\x01';
			}
			if (UnityEngine_Mathf.Epsilon <= fVar38) {
				fVar17 = fVar34 * fVar36 + fVar32 * fVar35 + fVar33 * fVar37;
				fVar35 = fVar35 - (fVar32 * fVar17) / fVar38;
				fVar37 = fVar37 - (fVar33 * fVar17) / fVar38;
				fVar36 = fVar36 - (fVar34 * fVar17) / fVar38;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar38 = SQRT(fVar36 * fVar36 + fVar37 * fVar37 + fVar35 * fVar35);
		if (fVar38 <= 1e-05) {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = (pUVar12.zeroVector).x;
			fVar37 = (pUVar12.zeroVector).y;
			fVar36 = (pUVar12.zeroVector).z;
		}
		else {
			fVar35 = fVar35 / fVar38;
			fVar37 = fVar37 / fVar38;
			fVar36 = fVar36 / fVar38;
		}
		UVar39.y = fVar33;
		UVar39.x = fVar32;
		UVar39.z = fVar34;
		upwards.y = fVar37;
		upwards.x = fVar35;
		upwards.z = fVar36;
		UVar40 = UnityEngine_Quaternion.LookRotation(UVar39,upwards);
		fStack_ac = UVar40.w;
		fStack_b0 = UVar40.z;
		fStack_b4 = UVar40.y;
		fStack_b8 = UVar40.x;
		UVar40 = UnityEngine_Quaternion.Inverse(UVar40);
		pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
		if (pSVar7 == null) goto LAB_028821cc;
		uVar15 = (uint)pSVar7.Length;
		if ((int)uVar15 < 1) {
		LAB_02882094:
			pSVar9 = pSVar7;
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = 0.02;
			fVar37 = 0.06;
			fVar32 = (pUVar12.zeroVector).x;
			fVar34 = (pUVar12.zeroVector).y;
			fVar33 = (pUVar12.zeroVector).z;
			fStack_104 = 0.1;
		}
		else {
			fStack_104 = 0.0;
			uVar16 = 0;
			bVar5 = false;
			fVar37 = 0.0;
			fVar35 = 0.0;
			fVar33 = 0.0;
			fVar34 = 0.0;
			fVar32 = 0.0;
			do {
				__this_01 = pSVar7[(int)uVar16];
				if (__this_01 == null) goto LAB_028821cc;
				pUVar14 =  UnityEngine_MeshFilter.get_sharedMesh(__this_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar14,null);
				pSVar9 = (ulong)bVar6;
				if (!bVar6) {
					pUVar14 =  UnityEngine_Component.GetComponentInParent<object>(__this_01,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar14,null);
					pSVar9 = (ulong)bVar6;
					if (!bVar6) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar6) {
							if (x == null) goto LAB_028821cc;
							pUVar14 = x[1].m_CachedPtr;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(pUVar14,null);
							if (bVar6) {
								pUVar8 = UnityEngine_Component.get_transform(__this_01);
								if (pUVar8 == null) goto LAB_028821cc;
								bVar6 = UnityEngine_Transform.IsChildOf(pUVar8,x[1].m_CachedPtr);
								pSVar9 = (ulong)bVar6;
								if (bVar6) goto LAB_02882058;
							}
						}
						pUVar14 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<Renderer>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar14,null);
						pSVar9 = (ulong)bVar6;
						if (!bVar6) {
							__this_00 = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
							if (__this_00 == null) goto LAB_028821cc;
							UnityEngine_Mesh.get_bounds(&UStack_100,__this_00);
							fVar38 = UStack_100.m_Extents.z;
							uVar3 = UStack_100.m_Extents._0_8_;
							fVar36 = UStack_100.m_Center.z;
							uVar2 = UStack_100.m_Center._0_8_;
							uVar15 = 0;
							fVar17 = -UStack_100.m_Extents.z;
							fVar22 = UStack_100.m_Extents.x;
							fVar26 = UStack_100.m_Extents.y;
							do {
								pUVar8 = UnityEngine_Component.get_transform(__this_01);
								if (pUVar8 == null) goto LAB_028821cc;
								uVar20 = CONCAT44(uVar15,uVar15) & 0x200000001;
								fVar18 = fVar17;
								if ((uVar15 & 4) != 0) {
									fVar18 = fVar38;
								}
								uVar20 = uVar3 ^ (uVar3 ^ CONCAT44(-fVar26,-fVar22)) & CONCAT44(-(uint)((int)(uVar20 >> 0x20) == 0), -(uint)((int)uVar20 == 0));
								UVar39 = UnityEngine_Transform.TransformPoint(pUVar8,(float)uVar2 + (float)uVar20, SUB84(uVar2,4) + (float)(uVar20 >> 0x20),fVar36 + fVar18);
								if (this == null) goto LAB_028821cc;
								UVar39 = UnityEngine_Transform.InverseTransformPoint(this,UVar39);
								UVar39 = UnityEngine_Quaternion.op_Multiply(UVar40,UVar39);
								fVar29 = UVar39.z;
								fVar23 = UVar39.y;
								fVar18 = UVar39.x;
								pSVar9 = extraout_x0;
								if (bVar5) {
									fVar19 = fVar32 - fVar35;
									if (fVar18 <= fVar32 - fVar35) {
										fVar19 = fVar18;
									}
									fVar24 = fVar34 - fVar37;
									if (fVar23 <= fVar34 - fVar37) {
										fVar24 = fVar23;
									}
									fVar30 = fVar33 - fStack_104;
									if (fVar29 <= fVar33 - fStack_104) {
										fVar30 = fVar29;
									}
									fVar31 = fVar35 + fVar32;
									if (fVar35 + fVar32 <= fVar18) {
										fVar31 = fVar18;
									}
									fVar32 = fVar37 + fVar34;
									if (fVar37 + fVar34 <= fVar23) {
										fVar32 = fVar23;
									}
									fVar34 = fStack_104 + fVar33;
									if (fStack_104 + fVar33 <= fVar29) {
										fVar34 = fVar29;
									}
									fVar35 = (fVar31 - fVar19) * 0.5;
									fVar37 = (fVar32 - fVar24) * 0.5;
									fStack_104 = (fVar34 - fVar30) * 0.5;
									fVar32 = fVar19 + fVar35;
									fVar33 = fVar30 + fStack_104;
									fVar34 = fVar24 + fVar37;
								}
								else {
									pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar35 = (pUVar12.zeroVector).x * 0.5;
									fStack_104 = (pUVar12.zeroVector).z * 0.5;
									fVar37 = (pUVar12.zeroVector).y * 0.5;
									fVar32 = fVar18;
									fVar33 = fVar29;
									fVar34 = fVar23;
								}
								uVar15 = uVar15 + 1;
								bVar5 = true;
							} while (uVar15 != 8);
						}
					}
				}
		LAB_02882058:
				uVar15 = (uint)pSVar7.Length;
				uVar16 = uVar16 + 1;
			} while ((int)uVar16 < (int)uVar15);
			pSVar7 = pSVar9;
			if (!bVar5) goto LAB_02882094;
		}
		uStack_c8 = CONCAT44(fVar35,fVar33);
		uStack_d0 = CONCAT44(fVar34,fVar32);
		uStack_a7 = 1;
		uStack_c0 = CONCAT44(fStack_104,fVar37);
		pWVar10 = Wardraft_Holster_HolsterSettings.Get(pSVar9);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			if (x == null) goto LAB_028821cc;
			pUVar14 = x[1].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar5) {
				if (x[1].monitor == (void *)0x0) goto LAB_028821cc;
				iVar1 = *(int *)((long)x[1].monitor + 0x1e4);
				uVar4 = 1;
				if (iVar1 == 1) goto LAB_02882184;
				if (iVar1 != 0) {
					uVar4 = 0;
					goto LAB_02882184;
				}
			}
		}
		if (pWVar10 != null) {
			uVar4 = pWVar10.longGunMinLength <= fStack_104 + fStack_104;
		LAB_02882184:
			uStack_a8 = uVar4;
			*(ulong *)&(__return_storage_ptr__.gunToCanonical).w = CONCAT26(uStack_a6,CONCAT15(uStack_a7,CONCAT14(uStack_a8,fStack_ac)));
			(__return_storage_ptr__.gunToCanonical).y = fStack_b4;
			(__return_storage_ptr__.gunToCanonical).z = fStack_b0;
			*(undefined8 *)&(__return_storage_ptr__.bounds).m_Center.z = uStack_c8;
			(__return_storage_ptr__.bounds).m_Center.x = (float)(undefined4)uStack_d0;
			(__return_storage_ptr__.bounds).m_Center.y = (float)uStack_d0._4_4_;
			(__return_storage_ptr__.gunToCanonical).x = fStack_b8;
			(__return_storage_ptr__.gunToCanonical).y = fStack_b4;
			(__return_storage_ptr__.bounds).m_Extents.y = (float)(undefined4)uStack_c0;
			(__return_storage_ptr__.bounds).m_Extents.z = (float)uStack_c0._4_4_;
			return;
		}
		LAB_028821cc:
		ThrowNullReferenceException();
	}

	public static StowLayout.Placement Place(StowLayout.Shape shape, int slot, float pushBack)
	{
		UnityEngine_Vector2_o *pUVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		UnityEngine_Vector2_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		uint uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar13;
		ulong uVar12;
		float fVar14;
		float fVar16;
		float fVar17;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		ulong uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o point;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		float fStack_74;
		float fVar11;
		float fVar15;
		float fVar18;

		pWVar2 = Wardraft_Holster_HolsterSettings.Get(shape);
		fVar19 = -1.0;
		if (slot != 0) {
			fVar19 = 1.0;
		}
		if ((shape.longGun & 1U) == 0) {
			func_0x05699b70(pWVar2.pistolTilt * 0.017453292,&fStack_7c,&fStack_80);
			pUVar3 = &pWVar2.pistolCenter;
			pUVar1 = &pWVar2.pistolCenter;
			fVar28 = fStack_7c * -fVar19;
			fVar8 = -fStack_80;
		}
		else {
			func_0x05699b70(pWVar2.longGunTilt * 0.017453292,&fStack_74,&fStack_78);
			pUVar3 = &pWVar2.longGunCenter;
			pUVar1 = &pWVar2.longGunCenter;
			fVar28 = fVar19 * fStack_74;
			fVar8 = fStack_78;
		}
		fVar6 = pUVar3.x;
		fVar7 = pUVar1.y;
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar14 = (pUVar4.forwardVector).x;
		fVar16 = (pUVar4.forwardVector).y;
		fVar20 = (pUVar4.forwardVector).z;
		fVar29 = fVar16 * 0.0 - fVar8 * fVar20;
		fVar20 = fVar28 * fVar20 - fVar14 * 0.0;
		fVar14 = fVar8 * fVar14 - fVar28 * fVar16;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar16 = SQRT(fVar14 * fVar14 + fVar29 * fVar29 + fVar20 * fVar20);
		if (fVar16 <= 1e-05) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar29 = (pUVar4.zeroVector).x;
			fVar20 = (pUVar4.zeroVector).y;
			fVar14 = (pUVar4.zeroVector).z;
		}
		else {
			fVar29 = fVar29 / fVar16;
			fVar20 = fVar20 / fVar16;
			fVar14 = fVar14 / fVar16;
		}
		fVar22 = -fVar29;
		fVar16 = -fVar20;
		fVar21 = -fVar14;
		if (0.0 <= fVar19 * fVar29) {
			fVar22 = fVar29;
			fVar16 = fVar20;
			fVar21 = fVar14;
		}
		UVar32.y = fVar8;
		UVar32.x = fVar28;
		UVar32.z = 0.0;
		upwards.y = fVar16;
		upwards.x = fVar22;
		upwards.z = fVar21;
		rotation = UnityEngine_Quaternion.LookRotation(UVar32,upwards);
		fVar21 = rotation.w;
		fVar20 = rotation.z;
		fVar14 = rotation.y;
		fVar8 = rotation.x;
		UVar33 = UnityEngine_Quaternion.Inverse(shape.gunToCanonical);
		fVar22 = UVar33.w;
		fVar29 = UVar33.z;
		fVar16 = UVar33.y;
		fVar28 = UVar33.x;
		uVar9 = (shape.bounds).m_Center.x;
		uVar13 = (shape.bounds).m_Center.y;
		uVar25._0_4_ = (shape.bounds).m_Extents.x;
		uVar25._4_4_ = (shape.bounds).m_Extents.y;
		fVar10 = (shape.bounds).m_Center.z;
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar26 = (shape.bounds).m_Extents.z;
		fVar24 = (pUVar4.oneVector).z;
		fVar17 = (pUVar4.oneVector).x;
		fVar23 = (pUVar4.oneVector).y;
		uVar5 = 0;
		fVar27 = fVar17 * 3.4028235e+38;
		fVar31 = fVar23 * 3.4028235e+38;
		fVar30 = fVar24 * 3.4028235e+38;
		fVar17 = fVar17 * -3.4028235e+38;
		fVar23 = fVar23 * -3.4028235e+38;
		fVar24 = fVar24 * -3.4028235e+38;
		do {
			uVar12 = CONCAT44(uVar5,uVar5) & 0x200000001;
			fVar11 = -fVar26;
			if ((uVar5 & 4) != 0) {
				fVar11 = fVar26;
			}
			uVar12 = uVar25 ^ (uVar25 ^ CONCAT44(-(float)uVar25._4_4_,-(float)(undefined4)uVar25)) & CONCAT44(-(uint)((int)(uVar12 >> 0x20) == 0),-(uint)((int)uVar12 == 0));
			point.x = (float)uVar9 + (float)uVar12;
			point.z = fVar10 + fVar11;
			point.y = (float)uVar13 + (float)(uVar12 >> 0x20);
			UVar32 = UnityEngine_Quaternion.op_Multiply(rotation,point);
			fVar18 = UVar32.z;
			fVar15 = UVar32.y;
			fVar11 = UVar32.x;
			if (fVar11 <= fVar27) {
				fVar27 = fVar11;
			}
			if (fVar15 <= fVar31) {
				fVar31 = fVar15;
			}
			if (fVar18 <= fVar30) {
				fVar30 = fVar18;
			}
			if (fVar17 <= fVar11) {
				fVar17 = fVar11;
			}
			uVar5 = uVar5 + 1;
			if (fVar23 <= fVar15) {
				fVar23 = fVar15;
			}
			if (fVar24 <= fVar18) {
				fVar24 = fVar18;
			}
		} while (uVar5 != 8);
		fVar6 = fVar19 * fVar6 - (fVar17 + fVar27) * 0.5;
		fVar7 = fVar7 - (fVar23 + fVar31) * 0.5;
		fVar19 = pWVar2.backSurfaceZ;
		(__return_storage_ptr__.position).x = fVar6;
		(__return_storage_ptr__.position).y = fVar7;
		(__return_storage_ptr__.rotation).w = ((fVar21 * fVar22 - fVar8 * fVar28) - fVar14 * fVar16) - fVar20 * fVar29;
		(__return_storage_ptr__.min).x = fVar27 + fVar6;
		fVar19 = (fVar19 - pushBack) - fVar24;
		(__return_storage_ptr__.rotation).y = (fVar20 * fVar28 + fVar21 * fVar16 + fVar14 * fVar22) - fVar8 * fVar29;
		(__return_storage_ptr__.rotation).z = (fVar8 * fVar16 + fVar21 * fVar29 + fVar20 * fVar22) - fVar14 * fVar28;
		(__return_storage_ptr__.max).x = fVar17 + fVar6;
		(__return_storage_ptr__.max).y = fVar23 + fVar7;
		(__return_storage_ptr__.position).z = fVar19;
		(__return_storage_ptr__.rotation).x = (fVar14 * fVar29 + fVar21 * fVar28 + fVar8 * fVar22) - fVar20 * fVar16;
		(__return_storage_ptr__.min).y = fVar31 + fVar7;
		(__return_storage_ptr__.min).z = fVar30 + fVar19;
		(__return_storage_ptr__.max).z = fVar24 + fVar19;
		return;
	}

	public static bool OverlapXY(in StowLayout.Placement a, in StowLayout.Placement b)
	{
		if ((((a.min).x < (b.max).x) && ((b.min).x < (a.max).x)) && ((a.min).y < (b.max).y)) {
			return (b.min).y < (a.max).y;
		}
		return false;
	}
}

