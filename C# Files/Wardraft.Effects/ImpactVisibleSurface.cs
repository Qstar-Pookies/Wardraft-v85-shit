// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public static class ImpactVisibleSurface // TypeDefIndex: 727
{
	// Fields
	private static readonly Dictionary<int, bool> cylinderCache; // 0x0
	private static readonly Collider[] overlap; // 0x8

	// Methods

	public static bool IsCylinderProxy(Collider c)
	{
		byte bVar1;
		bool bVar2;
		int key;
		System_Collections_Generic_Dictionary_int__bool__o *pSVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		bool abStack_44 [4];

		abStack_44[0] = false;
		if (c == null) {
			return false;
		}
		bVar1 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
		if ((c.klass._2).naturalAligment < bVar1) {
			return false;
		}
		if ((c.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_BoxCollider_TypeInfo) {
			c = 0x0;
		}
		if (c == null) {
			return false;
		}
		key = UnityEngine_Object.GetInstanceID(c);
		if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactVisibleSurface_TypeInfo);
		}
		pSVar3 = Wardraft_Effects_ImpactVisibleSurface.cylinderCache;
		if (pSVar3 == null) goto LAB_02892288;
		bVar2 = System_Collections_Generic_Dictionary<int,_bool>.TryGetValue(pSVar3,key,abStack_44,  Method_System_Collections_Generic_Dictionary<int,_bool>_TryGetValue__);
		if (bVar2) goto LAB_02892278;
		UVar6 = UnityEngine_BoxCollider.get_size(c);
		fVar5 = UVar6.z;
		fVar4 = UVar6.x;
		UVar7 = UnityEngine_BoxCollider.get_center(c);
		if ((1e-06 <= UVar7.z * UVar7.z + UVar7.x * UVar7.x + UVar7.y * UVar7.y) || (0.01 <= ABS(UVar6.y + -2.0))) {
		LAB_02892238:
			abStack_44[0] = false;
		}
		else {
			if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (0.02 <= ABS(fVar4 + -1.792)) {
		LAB_02892184:
				if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (ABS(fVar4 + -0.742) < 0.02) {
					if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (ABS(fVar5 + -1.792) < 0.02) goto LAB_028921c8;
				}
				if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.02 <= ABS(fVar4 + -1.37)) goto LAB_02892238;
				if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				abStack_44[0] = ABS(fVar5 + -1.37) < 0.02;
			}
			else {
				if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.02 <= ABS(fVar5 + -0.742)) goto LAB_02892184;
		LAB_028921c8:
				abStack_44[0] = true;
			}
		}
		if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Effects_ImpactVisibleSurface.cylinderCache;
		if (pSVar3 != null) {
			System_Collections_Generic_Dictionary<int,_bool>.set_Item(pSVar3,key,abStack_44[0],  Method_System_Collections_Generic_Dictionary<int,_bool>_set_Item__);
		LAB_02892278:
			return abStack_44[0] != false;
		}
		LAB_02892288:
		ThrowNullReferenceException();
	}

	private static bool Near(float a, float b)
	{
		return ABS(a - b) < 0.02;
	}

	public static bool Resolve(Collider c, Vector3 point, Vector3 dir, out Vector3 visiblePoint, out Vector3 visibleNormal)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;

		fVar15 = dir.z;
		fVar14 = dir.y;
		fVar11 = dir.x;
		visiblePoint.x = point.x;
		visiblePoint.y = point.y;
		visiblePoint.z = point.z;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar17 = (pUVar3.zeroVector).y;
		fVar6 = (pUVar3.zeroVector).z;
		visibleNormal.x = (pUVar3.zeroVector).x;
		visibleNormal.y = fVar17;
		visibleNormal.z = fVar6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(c,null);
		if (bVar2) {
			return false;
		}
		fVar17 = fVar15 * fVar15 + fVar11 * fVar11 + fVar14 * fVar14;
		if (fVar17 < 1e-10) {
			return false;
		}
		method_00 = extraout_x1;
		if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Effects_ImpactVisibleSurface.IsCylinderProxy(c,method_00);
		if (!bVar2) {
			return false;
		}
		UVar24 = UnityEngine_Transform.get_lossyScale(this);
		fVar12 = ABS(UVar24.x);
		fVar7 = ABS(UVar24.y);
		fVar4 = ABS(UVar24.z);
		fVar6 = fVar7;
		if (fVar7 <= fVar4) {
			fVar6 = fVar4;
		}
		fVar18 = fVar12;
		if (fVar12 <= fVar6) {
			fVar18 = fVar6;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = SQRT(fVar17);
		fVar18 = fVar18 * 2.2;
		if (fVar17 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar3.zeroVector).x;
			fVar8 = (pUVar3.zeroVector).y;
			fVar17 = (pUVar3.zeroVector).z;
		}
		else {
			fVar6 = fVar11 / fVar17;
			fVar8 = fVar14 / fVar17;
			fVar17 = fVar15 / fVar17;
		}
		UVar25.x = point.x - fVar18 * fVar6;
		UVar25.y = point.y - fVar18 * fVar8;
		UVar25.z = point.z - fVar18 * fVar17;
		UVar25 = UnityEngine_Transform.InverseTransformPoint(this,UVar25);
		fVar18 = UVar25.z;
		fVar6 = UVar25.y;
		fVar17 = UVar25.x;
		UVar25 = UnityEngine_Transform.InverseTransformPoint(this,point);
		fVar8 = UVar25.x - fVar17;
		fVar19 = UVar25.z - fVar18;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar9 = fVar8 * fVar8 + fVar19 * fVar19;
		fVar21 = (pUVar3.zeroVector).x;
		fVar23 = (pUVar3.zeroVector).y;
		fVar22 = (pUVar3.zeroVector).z;
		fVar5 = UVar25.y - fVar6;
		if (1e-12 < fVar9) {
			fVar10 = fVar17 * fVar8 + fVar18 * fVar19;
			fVar10 = fVar10 + fVar10;
			fVar13 = fVar10 * fVar10 + (fVar17 * fVar17 + fVar18 * fVar18 + -1.0) * fVar9 * -4.0;
			if (0.0 <= fVar13) {
				fVar9 = (-fVar10 - SQRT(fVar13)) / (fVar9 + fVar9);
				if ((fVar9 < 0.0) || (1.001 < fVar9)) {
					fVar9 = 3.4028235e+38;
					goto LAB_028925f8;
				}
				if (ABS(fVar6 + fVar5 * fVar9) <= 1.0) {
					fVar21 = fVar17 + fVar8 * fVar9;
					fVar22 = fVar18 + fVar19 * fVar9;
					fVar23 = 0.0;
					goto LAB_028925f8;
				}
			}
		}
		fVar9 = 3.4028235e+38;
		LAB_028925f8:
		if (1e-09 < ABS(fVar5)) {
			bVar2 = true;
			do {
				bVar1 = bVar2;
				fVar10 = 1.0;
				if (!bVar1) {
					fVar10 = -1.0;
				}
				fVar13 = (fVar10 - fVar6) / fVar5;
				if ((((0.0 <= fVar13) && (fVar13 <= 1.001)) && (fVar13 < fVar9)) && (fVar16 = fVar17 + fVar8 * fVar13, fVar20 = fVar18 + fVar19 * fVar13, fVar16 * fVar16 + fVar20 * fVar20 <= 1.0)) {
					fVar16 = 1.0;
					if (fVar6 - fVar10 < 0.0) {
						fVar16 = -1.0;
					}
					if (fVar16 == fVar10) {
						fVar21 = 0.0;
						fVar22 = 0.0;
						fVar23 = fVar10;
						fVar9 = fVar13;
					}
				}
				bVar2 = false;
			} while (bVar1);
		}
		if (fVar9 == 3.4028235e+38) {
			return false;
		}
		UVar25 = UnityEngine_Transform.TransformPoint(this,fVar17 + fVar8 * fVar9,fVar6 + fVar5 * fVar9,fVar18 + fVar19 * fVar9);
		visiblePoint.x = UVar25.x;
		visiblePoint.y = UVar25.y;
		visiblePoint.z = UVar25.z;
		if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = 1e-06;
		fVar6 = fVar17;
		if (1e-06 <= fVar12) {
			fVar6 = UVar24.x;
		}
		fVar12 = fVar17;
		if (1e-06 <= fVar7) {
			fVar12 = UVar24.y;
		}
		if (1e-06 <= fVar4) {
			fVar17 = UVar24.z;
		}
		UVar24 = UnityEngine_Transform.TransformDirection(this,fVar21 / fVar6,fVar23 / fVar12,fVar22 / fVar17);
		fVar4 = UVar24.z;
		fVar6 = UVar24.y;
		fVar17 = UVar24.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar7 = SQRT(fVar4 * fVar4 + fVar17 * fVar17 + fVar6 * fVar6);
		if (fVar7 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar17 = (pUVar3.zeroVector).x;
			fVar6 = (pUVar3.zeroVector).y;
			fVar4 = (pUVar3.zeroVector).z;
		}
		else {
			fVar17 = fVar17 / fVar7;
			fVar6 = fVar6 / fVar7;
			fVar4 = fVar4 / fVar7;
		}
		visibleNormal.x = fVar17;
		visibleNormal.y = fVar6;
		visibleNormal.z = fVar4;
		if (0.0 < fVar15 * fVar4 + fVar11 * fVar17 + fVar14 * fVar6) {
			visibleNormal.x = -fVar17;
			visibleNormal.y = -fVar6;
			visibleNormal.z = -fVar4;
		}
		return true;
	}

	private static float Safe(float v)
	{
		float fVar1;

		fVar1 = 1e-06;
		if (1e-06 <= ABS(v)) {
			fVar1 = v;
		}
		return fVar1;
	}

	public static bool ResolveNearest(Collider c, Vector3 point, Vector3 dir, out Vector3 visiblePoint, out Vector3 visibleNormal, out Collider which)
	{
		bool bVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *x;
		UnityEngine_Transform_o *y;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		UnityEngine_Object_o *x_00;
		int layerMask;
		ulong uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		fVar14 = dir.z;
		fVar13 = dir.y;
		fVar12 = dir.x;
		pMVar4 = which;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		*which = c;
		func_0x026009b8(which,c);
		if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Effects_ImpactVisibleSurface.Resolve(c,point,dir,visiblePoint,visibleNormal,pMVar4);
		fVar15 = fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13;
		if (1e-10 <= fVar15) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar15);
			if (fVar15 <= 1e-05) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar5.zeroVector).x;
				fVar13 = (pUVar5.zeroVector).y;
				fVar14 = (pUVar5.zeroVector).z;
			}
			else {
				fVar12 = fVar12 / fVar15;
				fVar13 = fVar13 / fVar15;
				fVar14 = fVar14 / fVar15;
			}
			fVar15 = 0.0;
			if (bVar1) {
				fVar15 = fVar14 * (visiblePoint.z - point.z) + fVar12 * (visiblePoint.x - point.x) + fVar13 * (visiblePoint.y - point.y);
			}
			if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar6 = Wardraft_Effects_ImpactVisibleSurface.overlap;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(c,null);
			if (bVar2) {
				if ((c == null) || (this = UnityEngine_Component.get_gameObject(c), this == null)) {
		LAB_02891d28:
					ThrowNullReferenceException();
				}
				uVar3 = UnityEngine_GameObject.get_layer(this);
				layerMask = 1 << (ulong)(uVar3 & 0x1f);
			}
			else {
				layerMask = -1;
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = 0x0;
			uVar3 = UnityEngine_Physics.OverlapSphereNonAlloc(point,0.4,pUVar6,layerMask,1);
			if (0 < (int)uVar3) {
				uVar7 = 0;
				do {
					if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar6 = Wardraft_Effects_ImpactVisibleSurface.overlap;
					if (pUVar6 == null) goto LAB_02891d28;
					x_00 = pUVar6[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x_00,c);
						if (!bVar2) {
							method_00 = extraout_x1;
							if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_00;
							}
							bVar2 = Wardraft_Effects_ImpactVisibleSurface.IsCylinderProxy(x_00,method_00);
							if (bVar2) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(c,null);
								if (bVar2) {
									if ((x_00 == null) || (x = UnityEngine_Component.get_transform(x_00), c == null)) goto LAB_02891d28;
									y = UnityEngine_Component.get_transform(c);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar2 = UnityEngine_Object.op_Equality(x,y);
									if (bVar2) goto LAB_02891ce8;
								}
								if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dir_00.y = fVar13;
								dir_00.x = fVar12;
								dir_00.z = fVar14;
								bVar2 = Wardraft_Effects_ImpactVisibleSurface.Resolve(x_00,point,dir_00,&UStack_b0,&UStack_c0, pMVar4);
								if (bVar2) {
									fVar8 = UStack_b0.x - point.x;
									fVar9 = UStack_b0.y - point.y;
									fVar10 = UStack_b0.z - point.z;
									fVar16 = fVar14 * fVar10 + fVar12 * fVar8 + fVar13 * fVar9;
									if ((fVar16 < fVar15 + -0.0001) && (fVar11 = fVar13 * fVar10 - fVar14 * fVar9, fVar10 = fVar14 * fVar8 - fVar12 * fVar10, fVar8 = fVar12 * fVar9 - fVar13 * fVar8, fVar8 * fVar8 + fVar11 * fVar11 + fVar10 * fVar10 <= 1e-06)) {
										visiblePoint.z = UStack_b0.z;
										visiblePoint.x = UStack_b0.x;
										visiblePoint.y = UStack_b0.y;
										visibleNormal.z = UStack_c0.z;
										visibleNormal.x = UStack_c0.x;
										visibleNormal.y = UStack_c0.y;
										*which = x_00;
										func_0x026009b8(which,x_00);
										bVar1 = true;
										fVar15 = fVar16;
									}
								}
							}
						}
					}
		LAB_02891ce8:
					uVar7 = uVar7 + 1;
				} while (uVar3 != uVar7);
			}
		}
		return bVar1;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__bool__o *this;
		Wardraft_Effects_ImpactVisibleSurface_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_bool>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_bool>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_bool>__ctor__);
		Wardraft_Effects_ImpactVisibleSurface.cylinderCache = this;
		pWVar4 = Wardraft_Effects_ImpactVisibleSurface_TypeInfo.static_fields;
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

