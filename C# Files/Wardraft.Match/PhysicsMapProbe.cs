// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class PhysicsMapProbe : IMapProbe // TypeDefIndex: 538
{
	// Fields
	public const int WorldMask = 1;
	private readonly Collider ground; // 0x10
	private readonly PlayableArea area; // 0x18
	private static readonly Collider[] overlap; // 0x0
	private static readonly RaycastHit[] hits; // 0x8

	// Properties
	public PlayableArea Area { get; }
	public Collider Ground { get; }
	private float SkyY { get; }

	// Methods

	public PlayableArea get_Area()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		undefined8 uVar5;

		fVar1 = (this.area).ceiling;
		fVar2 = (this.area).tolerance;
		uVar5 = *(undefined8 *)&(this.area).size.y;
		fVar3 = (this.area).center.x;
		fVar4 = (this.area).center.y;
		*(undefined8 *)&(__return_storage_ptr__.center).z = *(undefined8 *)&(this.area).center.z;
		(__return_storage_ptr__.center).x = fVar3;
		(__return_storage_ptr__.center).y = fVar4;
		__return_storage_ptr__.ceiling = fVar1;
		__return_storage_ptr__.tolerance = fVar2;
		*(undefined8 *)&(__return_storage_ptr__.size).y = uVar5;
		return;
	}

	public Collider get_Ground()
	{
		return this.ground;
	}

	public void .ctor(PlayableArea area, Collider ground)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Collider_o **ppUVar8;
		undefined8 uVar9;
		undefined8 uVar10;

		System_Object.ctor(this);
		uVar10 = *(undefined8 *)&(area.center).z;
		fVar6 = (area.center).x;
		fVar7 = (area.center).y;
		fVar4 = area.ceiling;
		fVar5 = area.tolerance;
		uVar9 = *(undefined8 *)&(area.size).y;
		ppUVar8 = &this.ground;
		*ppUVar8 = ground;
		(this.area).ceiling = fVar4;
		(this.area).tolerance = fVar5;
		*(undefined8 *)&(this.area).size.y = uVar9;
		*(undefined8 *)&(this.area).center.z = uVar10;
		(this.area).center.x = fVar6;
		(this.area).center.y = fVar7;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar8 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar8 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static PhysicsMapProbe ForMap(MapDefinition map)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Collider_o *pUVar7;
		MethodInfo *extraout_x1;
		Wardraft_Match_PhysicsMapProbe_o *this;
		undefined8 uVar8;
		undefined8 uVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(map,null);
		this = 0x0;
		if (!bVar5) {
			if ((map == null) || (pUVar6 = UnityEngine_Component.get_transform(map), pUVar6 == null)) {
		LAB_02805f84:
				ThrowNullReferenceException();
			}
			pUVar6 = UnityEngine_Transform.Find(pUVar6,"Ground");
			fVar1 = (map.area).ceiling;
			fVar2 = (map.area).tolerance;
			uVar8 = *(undefined8 *)&(map.area).size.y;
			uVar9 = *(undefined8 *)&(map.area).center.z;
			fVar3 = (map.area).center.x;
			fVar4 = (map.area).center.y;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar5) {
				if (pUVar6 == null) goto LAB_02805f84;
				pUVar7 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<Collider>__);
			}
			else {
				pUVar7 = 0x0;
			}
			this =  func_0x02600c80(Wardraft_Match_PhysicsMapProbe_TypeInfo);
			System_Object.ctor(this);
			(this.area).ceiling = fVar1;
			(this.area).tolerance = fVar2;
			*(undefined8 *)&(this.area).size.y = uVar8;
			*(undefined8 *)&(this.area).center.z = uVar9;
			(this.area).center.x = fVar3;
			(this.area).center.y = fVar4;
			this.ground = pUVar7;
			func_0x026009b8(&this.ground,pUVar7);
		}
		return this;
	}

	private float get_SkyY()
	{
		return (this.area).groundY + (this.area).ceiling + 30.0;
	}

	public bool SpawnSpot(float x, float z, out Vector3 point)
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Collider_array *pUVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Object_o *pUVar7;
		ulong uVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o point0;
		Wardraft_Maps_PlayableArea_o WStack_e0;
		UnityEngine_RaycastHit_o UStack_c0;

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
		WStack_e0.center.z = 0.0;
		WStack_e0.size.x = 0.0;
		WStack_e0.center.x = 0.0;
		WStack_e0.center.y = 0.0;
		WStack_e0.ceiling = 0.0;
		WStack_e0.tolerance = 0.0;
		WStack_e0.size.y = 0.0;
		WStack_e0.groundY = 0.0;
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		point.x = 0.0;
		point.y = 0.0;
		point.z = 0.0;
		fVar18 = (this.area).groundY;
		fVar14 = fVar18 + (this.area).ceiling + 30.0;
		fVar19 = fVar14;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			fVar18 = (this.area).groundY;
			fVar19 = fVar18 + (this.area).ceiling + 30.0;
		}
		UVar20 = UnityEngine_Vector3.downVector;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar21.y = fVar14;
		UVar21.x = x;
		UVar21.z = z;
		bVar1 = UnityEngine_Physics.Raycast(UVar21,UVar20,&UStack_c0,(fVar19 - fVar18) + 5.0,1,1);
		if (bVar1) {
			pUVar6 = this.ground;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				pUVar6 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
				pUVar7 = this.ground;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar6,pUVar7);
				if (bVar1) {
					return false;
				}
			}
			UVar20 = UnityEngine_RaycastHit.get_normal(&UStack_c0);
			fVar18 = UVar20.z;
			fVar14 = UVar20.y;
			fVar19 = UVar20.x;
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar17 = (pUVar4.upVector).x;
			fVar16 = (pUVar4.upVector).y;
			fVar15 = (pUVar4.upVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT((fVar18 * fVar18 + fVar19 * fVar19 + fVar14 * fVar14) * (fVar15 * fVar15 + fVar17 * fVar17 + fVar16 * fVar16));
			fVar11 = 0.0;
			if (1e-15 <= fVar9) {
				fVar9 = (fVar18 * fVar15 + fVar19 * fVar17 + fVar14 * fVar16) / fVar9;
				if (fVar9 < -1.0) {
					fVar9 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar10 = (double)FUN_05699c10((double)fVar9);
				fVar11 = (float)dVar10 * 57.29578;
			}
			if (pWVar3 == null) {
		LAB_028064e8:
				ThrowNullReferenceException();
			}
			if (fVar11 <= pWVar3.spawnMaxSlope) {
				WStack_e0._8_8_ = *(undefined8 *)&(this.area).center.z;
				WStack_e0.center.x = (this.area).center.x;
				WStack_e0.center.y = (this.area).center.y;
				WStack_e0.ceiling = (this.area).ceiling;
				WStack_e0.tolerance = (this.area).tolerance;
				WStack_e0._16_8_ = *(undefined8 *)&(this.area).size.y;
				UVar20 = UnityEngine_RaycastHit.get_point(&UStack_c0);
				fVar19 = Wardraft_Maps_PlayableArea.DistanceToWall(&WStack_e0,UVar20);
				if (pWVar3.spawnWallMargin <= fVar19) {
					fVar19 = pWVar3.spawnClearRadius;
					UVar20 = UnityEngine_RaycastHit.get_point(&UStack_c0);
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = fVar19 + 0.08;
					fVar14 = (pUVar4.upVector).x;
					fVar16 = (pUVar4.upVector).y;
					fVar18 = (pUVar4.upVector).z;
					UVar21 = UnityEngine_RaycastHit.get_point(&UStack_c0);
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = pWVar3.spawnClearHeight - fVar19;
					fVar13 = (pUVar4.upVector).x;
					fVar11 = (pUVar4.upVector).y;
					fVar12 = (pUVar4.upVector).z;
					fVar17 = fVar19 + 0.1;
					if (fVar19 + 0.1 <= fVar9) {
						fVar17 = fVar9;
					}
					if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = Wardraft_Match_PhysicsMapProbe.overlap;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					point0.y = UVar20.y + fVar15 * fVar16;
					point0.x = UVar20.x + fVar15 * fVar14;
					point0.z = UVar20.z + fVar15 * fVar18;
					UVar20.y = UVar21.y + fVar11 * fVar17;
					UVar20.x = UVar21.x + fVar13 * fVar17;
					UVar20.z = UVar21.z + fVar12 * fVar17;
					uVar2 = UnityEngine_Physics.OverlapCapsuleNonAlloc(point0,UVar20,fVar19,pUVar5,1,2);
					if (0 < (int)uVar2) {
						uVar8 = 0;
						do {
							if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar5 = Wardraft_Match_PhysicsMapProbe.overlap;
							if (pUVar5 == null) goto LAB_028064e8;
							pUVar6 = pUVar5[uVar8];
							pUVar7 = this.ground;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar6,pUVar7);
							if (bVar1) {
								return false;
							}
							uVar8 = uVar8 + 1;
						} while (uVar2 != uVar8);
					}
					UVar20 = UnityEngine_RaycastHit.get_point(&UStack_c0);
					point.x = UVar20.x;
					point.y = UVar20.y;
					point.z = UVar20.z;
					return true;
				}
			}
		}
		return false;
	}

	public bool CanSee(Vector3 from, Vector3 to)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		bVar1 = UnityEngine_Physics.Linecast(from,to,1,1);
		return (bool)(~bVar1 & 1);
	}

	public bool DropSpot(float x, float z, float yawIn, out float yaw, out Vector3 point, out Vector3 normal, out Vector3 chutePoint, out Vector3 chuteNormal)
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		UnityEngine_Collider_o *pUVar4;
		Wardraft_Match_PhysicsMapProbe_c *pWVar5;
		Wardraft_Match_PhysicsMapProbe_o *__this_00;
		UnityEngine_Object_o *y;
		Wardraft_Match_PhysicsMapProbe_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Collider_o *same;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *pMVar6;
		UnityEngine_Collider_o *same_00;
		MethodInfo *extraout_x1_14;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar7;
		ulong uVar8;
		int iVar9;
		int side;
		UnityEngine_Collider_array *pUVar10;
		UnityEngine_Object_o *x_00;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		double dVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float yaw_00;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Quaternion_o frame;
		UnityEngine_Quaternion_o frame_00;
		UnityEngine_Vector3_o halfExtents;
		UnityEngine_Vector3_o direction;
		float fStack_184;
		UnityEngine_RaycastHit_o UStack_120;
		Wardraft_Maps_PlayableArea_o WStack_f0;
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
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		*yaw = yawIn;
		chuteNormal.x = 0.0;
		chuteNormal.y = 0.0;
		chuteNormal.z = 0.0;
		chutePoint.z = 0.0;
		chutePoint.x = 0.0;
		chutePoint.y = 0.0;
		normal.z = 0.0;
		normal.x = 0.0;
		normal.y = 0.0;
		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		WStack_f0.ceiling = (this.area).ceiling;
		WStack_f0.tolerance = (this.area).tolerance;
		WStack_f0._16_8_ = *(undefined8 *)&(this.area).size.y;
		WStack_f0._8_8_ = *(undefined8 *)&(this.area).center.z;
		WStack_f0.center.x = (this.area).center.x;
		WStack_f0.center.y = (this.area).center.y;
		fVar23 = (this.area).groundY + (this.area).ceiling + 30.0;
		UVar28.y = fVar23;
		UVar28.x = x;
		UVar28.z = z;
		fVar11 = Wardraft_Maps_PlayableArea.DistanceToWall(&WStack_f0,UVar28);
		if (fVar11 < 3.0) {
			return false;
		}
		fVar25 = (this.area).groundY;
		fVar11 = (this.area).ceiling;
		UVar28 = UnityEngine_Vector3.downVector;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x2;
		UVar29.y = fVar23;
		UVar29.x = x;
		UVar29.z = z;
		bVar1 = UnityEngine_Physics.Raycast(UVar29,UVar28,&UStack_d0,((fVar25 + fVar11 + 30.0) - fVar25) + 5.0,1,2);
		if (bVar1) {
			pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
			if (pUVar4 == null) {
		LAB_02807014:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Collider.get_isTrigger(pUVar4);
			if (!bVar1) {
				pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
				pMVar6 = extraout_x1;
				if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
					pMVar6 = extraout_x1_00;
				}
				bVar1 = Wardraft_Match_PhysicsMapProbe.Excluded(pUVar4,pMVar6);
				if (!bVar1) {
					UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
					fVar25 = UVar28.z;
					fVar23 = UVar28.y;
					fVar11 = UVar28.x;
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar27 = (pUVar7.upVector).x;
					fVar26 = (pUVar7.upVector).y;
					fVar20 = (pUVar7.upVector).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar12 = SQRT((fVar25 * fVar25 + fVar11 * fVar11 + fVar23 * fVar23) * (fVar20 * fVar20 + fVar27 * fVar27 + fVar26 * fVar26));
					fVar16 = 0.0;
					if (1e-15 <= fVar12) {
						fVar12 = (fVar25 * fVar20 + fVar11 * fVar27 + fVar23 * fVar26) / fVar12;
						if (fVar12 < -1.0) {
							fVar12 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar15 = (double)FUN_05699c10((double)fVar12);
						fVar16 = (float)dVar15 * 57.29578;
					}
					if (pWVar3 == null) goto LAB_02807014;
					if (fVar16 <= pWVar3.dropMaxSlope) {
						UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
						fVar25 = UVar28.z;
						fVar23 = UVar28.y;
						fVar11 = UVar28.x;
						UVar29 = UnityEngine_RaycastHit.get_point(&UStack_d0);
						fVar20 = (pWVar3.crateSize).y;
						pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_184 = pWVar3.chuteFootprint * 0.5;
						fVar26 = fVar20 + 0.3 + fStack_184;
						fVar12 = UVar29.y + (pUVar7.upVector).y * fVar26;
						fVar27 = (this.area).groundY + (this.area).ceiling;
						if (fVar12 < fVar27) {
							fVar20 = (pUVar7.upVector).x;
							fVar16 = (pUVar7.upVector).z;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_01 = 0x0;
							UVar30.y = fVar12;
							UVar30.x = UVar29.x + fVar20 * fVar26;
							UVar30.z = UVar29.z + fVar16 * fVar26;
							UVar31.y = fVar27;
							UVar31.x = x;
							UVar31.z = z;
							bVar1 = UnityEngine_Physics.CheckCapsule(UVar30,UVar31,fStack_184,1,2);
							if (bVar1) {
								return false;
							}
							fVar20 = (pWVar3.crateSize).y;
							fStack_184 = pWVar3.chuteFootprint * 0.5;
						}
						fVar27 = (pWVar3.crateSize).z;
						direction.z = -fVar25;
						fVar16 = 0.98;
						fVar26 = (pWVar3.crateSize).x * 0.5;
						fVar12 = fVar20 * 0.5 + 0.03;
						iVar9 = 0;
						do {
							pWVar5 = Wardraft_Match_PhysicsMapProbe_TypeInfo;
							if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
								pWVar5 = func_0x02600b6c();
							}
							yaw_00 = (float)iVar9 * 90.0 + yawIn;
							frame = Wardraft_Match_PhysicsMapProbe.Frame(UVar28,yaw_00,pWVar5);
							UVar29 = UnityEngine_RaycastHit.get_point(&UStack_d0);
							__this_00 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
							bVar1 = Wardraft_Match_PhysicsMapProbe.Supported(__this_00,UVar29,UVar28,frame,fVar16,fVar26 + fVar20 + -0.025,same, method_01);
							if (bVar1) {
								UVar29 = UnityEngine_RaycastHit.get_point(&UStack_d0);
								if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar10 = Wardraft_Match_PhysicsMapProbe.overlap;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Physics_TypeInfo);
								}
								center.x = fVar11 * fVar12 + UVar29.x;
								center.y = fVar23 * fVar12 + UVar29.y;
								center.z = fVar25 * fVar12 + UVar29.z;
								halfExtents.y = fVar20 * 0.5 * 0.98;
								halfExtents.x = fVar26 * 0.98;
								halfExtents.z = fVar27 * 0.5 * 0.98;
								uVar2 = UnityEngine_Physics.OverlapBoxNonAlloc(center,halfExtents,pUVar10,frame,1,2);
								pMVar6 = extraout_x1_01;
								if (0 < (int)uVar2) {
									uVar8 = 0;
									do {
										if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar10 = Wardraft_Match_PhysicsMapProbe.overlap;
										if (pUVar10 == null) goto LAB_02807014;
										x_00 = pUVar10[uVar8];
										y =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										method_01 = 0x0;
										bVar1 = UnityEngine_Object.op_Inequality(x_00,y);
										if (bVar1) goto LAB_02806f98;
										uVar8 = uVar8 + 1;
										pMVar6 = extraout_x1_02;
									} while (uVar2 != uVar8);
								}
								side = 0;
								do {
									if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar6 = extraout_x1_03;
									}
									UVar29 = Wardraft_Match_PhysicsMapProbe.ChuteSide(side,pMVar6);
									UVar29 = UnityEngine_Quaternion.op_Multiply(frame,UVar29);
									UVar30 = UnityEngine_RaycastHit.get_point(&UStack_d0);
									fVar13 = Wardraft_Match_PhysicsMapProbe.ChuteOffset(side,method_00);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									origin.x = fVar11 * 1.5 + UVar30.x + UVar29.x * fVar13;
									origin.y = fVar23 * 1.5 + UVar30.y + UVar29.y * fVar13;
									origin.z = fVar25 * 1.5 + UVar30.z + UVar29.z * fVar13;
									method_01 = 0x2;
									direction.y = -fVar23;
									direction.x = -fVar11;
									bVar1 = UnityEngine_Physics.Raycast(origin,direction,&UStack_120,3.0,1,2);
									pMVar6 = extraout_x1_04;
									if (bVar1) {
										pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_120);
										if (pUVar4 == null) goto LAB_02807014;
										bVar1 = UnityEngine_Collider.get_isTrigger(pUVar4);
										pMVar6 = extraout_x1_05;
										if (!bVar1) {
											pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_120);
											pMVar6 = extraout_x1_06;
											if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
												pMVar6 = extraout_x1_07;
											}
											bVar1 = Wardraft_Match_PhysicsMapProbe.Excluded(pUVar4,pMVar6);
											pMVar6 = extraout_x1_08;
											if (!bVar1) {
												UVar29 = UnityEngine_RaycastHit.get_normal(&UStack_120);
												fVar19 = UVar29.z;
												fVar17 = UVar29.y;
												fVar13 = UVar29.x;
												pMVar6 = extraout_x1_09;
												pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar24 = (pUVar7.upVector).x;
												fVar22 = (pUVar7.upVector).y;
												fVar21 = (pUVar7.upVector).z;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar6 = extraout_x1_12;
												}
												fVar14 = SQRT((fVar19 * fVar19 + fVar13 * fVar13 + fVar17 * fVar17) * (fVar21 * fVar21 + fVar24 * fVar24 + fVar22 * fVar22));
												fVar18 = 0.0;
												if (1e-15 <= fVar14) {
													fVar14 = (fVar19 * fVar21 + fVar13 * fVar24 + fVar17 * fVar22) / fVar14;
													if (fVar14 < -1.0) {
														fVar14 = -1.0;
													}
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													dVar15 = (double)FUN_05699c10((double)fVar14);
													fVar18 = (float)dVar15 * 57.29578;
													pMVar6 = extraout_x1_13;
												}
												if (fVar18 <= pWVar3.dropMaxSlope) {
													UVar29 = UnityEngine_RaycastHit.get_point(&UStack_120);
													UVar30 = UnityEngine_RaycastHit.get_normal(&UStack_120);
													UVar31 = UnityEngine_RaycastHit.get_normal(&UStack_120);
													pWVar5 = Wardraft_Match_PhysicsMapProbe_TypeInfo;
													if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
														pWVar5 = func_0x02600b6c();
													}
													frame_00 = Wardraft_Match_PhysicsMapProbe.Frame(UVar31,yaw_00,pWVar5);
													bVar1 = Wardraft_Match_PhysicsMapProbe.Supported(__this_01,UVar29,UVar30,frame_00,fVar16,fStack_184, same_00,method_01);
													pMVar6 = extraout_x1_14;
													if (bVar1) {
														*yaw = yaw_00;
														UVar28 = UnityEngine_RaycastHit.get_point(&UStack_d0);
														point.x = UVar28.x;
														point.y = UVar28.y;
														point.z = UVar28.z;
														normal.x = fVar11;
														normal.y = fVar23;
														normal.z = fVar25;
														UVar28 = UnityEngine_RaycastHit.get_point(&UStack_120);
														chutePoint.x = UVar28.x;
														chutePoint.y = UVar28.y;
														chutePoint.z = UVar28.z;
														UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_120);
														chuteNormal.x = UVar28.x;
														chuteNormal.y = UVar28.y;
														chuteNormal.z = UVar28.z;
														return true;
													}
												}
											}
										}
									}
									side = side + 1;
								} while (side != 4);
							}
		LAB_02806f98:
							iVar9 = iVar9 + 1;
							if (iVar9 == 4) {
								return false;
							}
						} while( true );
					}
				}
			}
		}
		return false;
	}

	private static Vector3 ChuteSide(int side)
	{
		UnityEngine_Vector3_o *pUVar1;
		float *pfVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float *pfVar4;
		UnityEngine_Vector3_o UVar5;

		if (side == 0) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.leftVector;
			pfVar2 = &(pUVar3.leftVector).y;
			pfVar4 = &(pUVar3.leftVector).z;
		}
		else if (side == 1) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.rightVector;
			pfVar2 = &(pUVar3.rightVector).y;
			pfVar4 = &(pUVar3.rightVector).z;
		}
		else if (side == 2) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.backVector;
			pfVar2 = &(pUVar3.backVector).y;
			pfVar4 = &(pUVar3.backVector).z;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.forwardVector;
			pfVar2 = &(pUVar3.forwardVector).y;
			pfVar4 = &(pUVar3.forwardVector).z;
		}
		UVar5.z = *pfVar4;
		UVar5.y = *pfVar2;
		UVar5.x = pUVar1.x;
		return UVar5;
	}

	public static float ChuteOffset(int side)
	{
		long lVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar2 != null) {
			lVar1 = 0x100;
			if (1 < side) {
				lVar1 = 0x108;
			}
			return *(float *)((long)&pWVar2.klass + lVar1) * 0.5 + (pWVar2.crateSize).y + -0.025 + pWVar2.chuteFootprint * 0.5 + 0.12;
		}
		ThrowNullReferenceException();
	}

	public static Quaternion Frame(Vector3 normal, float yaw)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o rotation;

		fVar7 = normal.z;
		fVar6 = normal.y;
		fVar4 = normal.x;
		auVar1._4_8_ = 0;
		auVar1._0_4_ = yaw * 0.017453292;
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
		UVar12 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
		fVar10 = UVar12.z;
		fVar9 = UVar12.y;
		fVar8 = UVar12.x;
		fVar11 = fVar7 * fVar7 + fVar4 * fVar4 + fVar6 * fVar6;
		if (UnityEngine_Mathf.Epsilon <= fVar11) {
			fVar5 = fVar7 * fVar10 + fVar4 * fVar8 + fVar6 * fVar9;
			fVar8 = fVar8 - (fVar4 * fVar5) / fVar11;
			fVar9 = fVar9 - (fVar6 * fVar5) / fVar11;
			fVar10 = fVar10 - (fVar7 * fVar5) / fVar11;
		}
		if (fVar8 * fVar8 + fVar9 * fVar9 + fVar10 * fVar10 < 0.0001) {
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				bVar2 = cRam0000000005e09131 == '\0';
			}
			else {
				bVar2 = false;
			}
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar3.forwardVector).x;
			fVar9 = (pUVar3.forwardVector).y;
			fVar10 = (pUVar3.forwardVector).z;
			if (bVar2) {
				func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
				cRam0000000005e09131 = '\x01';
			}
			if (UnityEngine_Mathf.Epsilon <= fVar11) {
				fVar5 = fVar7 * fVar10 + fVar4 * fVar8 + fVar6 * fVar9;
				fVar8 = fVar8 - (fVar4 * fVar5) / fVar11;
				fVar9 = fVar9 - (fVar6 * fVar5) / fVar11;
				fVar10 = fVar10 - (fVar7 * fVar5) / fVar11;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((SQRT(fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9) <= 1e-05) && (cRam0000000005e09062 == '\0')) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09062 = '\x01';
		}
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28) (&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
		return (UnityEngine_Quaternion_o)ZEXT816(0);
	}

	private bool Supported(Vector3 p, Vector3 n, Quaternion frame, float hx, float hz, Collider same)
	{
		bool bVar1;
		UnityEngine_Collider_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o direction;
		float in_stack_00000018;
		UnityEngine_RaycastHit_o UStack_a0;

		fVar7 = n.z;
		fVar6 = n.y;
		fVar5 = n.x;
		iVar3 = -2;
		UStack_a0.m_UV.y = 0.0;
		UStack_a0.m_Collider = 0;
		UStack_a0.m_UV.x = 0.0;
		UStack_a0.m_Point.z = 0.0;
		UStack_a0.m_Normal.x = 0.0;
		UStack_a0.m_Point.x = 0.0;
		UStack_a0.m_Point.y = 0.0;
		UStack_a0.m_FaceID = 0;
		UStack_a0.m_Distance = 0.0;
		UStack_a0.m_Normal.y = 0.0;
		UStack_a0.m_Normal.z = 0.0;
		do {
			iVar4 = -2;
			do {
				UVar8.z = (float)iVar4 * in_stack_00000018 * 0.5;
				UVar8.y = 0.0;
				UVar8.x = (float)iVar3 * hz * 0.5;
				UVar8 = UnityEngine_Quaternion.op_Multiply(frame,UVar8);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				origin.x = fVar5 * 0.6 + p.x + UVar8.x;
				origin.z = fVar7 * 0.6 + p.z + UVar8.z;
				origin.y = fVar6 * 0.6 + p.y + UVar8.y;
				direction.y = -fVar6;
				direction.x = -fVar5;
				direction.z = -fVar7;
				bVar1 = UnityEngine_Physics.Raycast(origin,direction,&UStack_a0,1.2,1,2);
				if (!bVar1) {
					return false;
				}
				pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_a0);
				bVar1 = UnityEngine_Collider.get_isTrigger(pUVar2);
				if (bVar1) {
					return false;
				}
				pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_a0);
				method_00 = extraout_x1;
				if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
					method_00 = extraout_x1_00;
				}
				bVar1 = Wardraft_Match_PhysicsMapProbe.Excluded(pUVar2,method_00);
				if (bVar1) {
					return false;
				}
				UVar8 = UnityEngine_RaycastHit.get_point(&UStack_a0);
				if (0.06 < ABS(fVar7 * (UVar8.z - p.z) + fVar5 * (UVar8.x - p.x) + fVar6 * (UVar8.y - p.y))) {
					return false;
				}
				iVar4 = iVar4 + 1;
			} while (iVar4 != 3);
			iVar3 = iVar3 + 1;
			if (iVar3 == 3) {
				return true;
			}
		} while( true );
	}

	private static bool Excluded(Collider c)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Transform_o *this;
		System_String_o *__this_00;
		Il2CppObject *pIVar3;
		int iVar4;

		if (c == null) {
		LAB_028072b0:
			ThrowNullReferenceException();
		}
		this = UnityEngine_Component.get_transform(c);
		iVar4 = 6;
		do {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(this,null);
			if (!bVar1) break;
			if ((this == null) || (__this_00 = UnityEngine_Object.get_name(this), __this_00 == null)) goto LAB_028072b0;
			bVar1 = System_String.StartsWith(__this_00,"Zipline");
			if ((((((bVar1) || (bVar1 = System_String.StartsWith(__this_00,"OuterWall"), bVar1)) || (bVar1 = System_String.StartsWith(__this_00,"Fence"), bVar1)) || ((bVar1 = System_String.StartsWith(__this_00,"Boundary"), bVar1 || (bVar1 = System_String.StartsWith(__this_00,"Door"), bVar1)))) || ((bVar1 = System_String.StartsWith(__this_00,"Tree"), bVar1 || ((bVar1 = System_String.Contains(__this_00,"Glass"), bVar1 || (bVar1 = System_String.Contains(__this_00,"Window"), bVar1)))))) || (bVar1 = System_String.StartsWith(__this_00,"Barbed"), bVar1)) {
				return true;
			}
			this = UnityEngine_Transform.get_parent(this);
			iVar4 = iVar4 + -1;
		} while (iVar4 != 0);
		pIVar3 = UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<BreakableGlass>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = FUN_0546718c(pIVar3,0);
		return (bool)(~bVar2 & 1);
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Match_PhysicsMapProbe_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		Wardraft_Match_PhysicsMapProbe.overlap = pUVar4;
		pWVar5 = Wardraft_Match_PhysicsMapProbe_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

