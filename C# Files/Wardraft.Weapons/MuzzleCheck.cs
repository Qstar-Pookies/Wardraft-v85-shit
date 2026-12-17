// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct MuzzleCheck.Record // TypeDefIndex: 134
{
	// Fields
	public bool Valid; // 0x0
	public float Time; // 0x4
	public Vector3 Head; // 0x8
	public Vector3 Shoulder; // 0x14
	public Vector3 Grip; // 0x20
	public Vector3 Muzzle; // 0x2C
	public bool ShoulderClamped; // 0x38
	public bool ShoulderToGripBlocked; // 0x39
	public bool GripToMuzzleBlocked; // 0x3A
	public bool MuzzleInside; // 0x3B
	public bool HasBlockPoint; // 0x3C
	public Vector3 BlockPoint; // 0x40

	// Properties
	public bool Clear { get; }

	// Methods

	public bool get_Clear()
	{
		if ((this.ShoulderToGripBlocked == false) && (this.GripToMuzzleBlocked == false)) {
			return this.MuzzleInside == false;
		}
		return false;
	}
}

// Namespace: Wardraft.Weapons
public static class MuzzleCheck // TypeDefIndex: 135
{
	// Fields
	public static MuzzleCheck.Record Last; // 0x0
	[CompilerGenerated]
	private static int <CheckCount>k__BackingField; // 0x4C
	[CompilerGenerated]
	private static int <BlockedCount>k__BackingField; // 0x50
	private static readonly Collider[] overlapBuffer; // 0x58
	public const float ShoulderWallGap = 0.01;

	// Properties
	public static int CheckCount { get; set; }
	public static int BlockedCount { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_CheckCount()
	{
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_CheckCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo,method);
		}
		Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_BlockedCount()
	{
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_MuzzleCheck._BlockedCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BlockedCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo,method);
		}
		Wardraft_Weapons_MuzzleCheck._BlockedCount_k__BackingField = value;
		return;
	}

	public static Vector3 ShoulderPosition(Vector3 headPosition, Quaternion headRotation, bool rightHand, MuzzleCheckSettings settings)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o point;

		UVar9 = UnityEngine_Quaternion.op_Multiply(headRotation,UnityEngine_Vector3.forwardVector);
		fVar6 = UVar9.z;
		fVar8 = UVar9.x;
		fVar7 = 0.0;
		if (fVar6 * fVar6 + fVar8 * fVar8 + 0.0 < 0.0001) {
			if (0.0 <= UVar9.y) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar3 = &pUVar4.downVector;
				pUVar1 = &pUVar4.downVector;
				pUVar2 = &pUVar4.downVector;
			}
			else {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar3 = &pUVar4.upVector;
				pUVar1 = &pUVar4.upVector;
				pUVar2 = &pUVar4.upVector;
			}
			UVar9.z = pUVar2.z;
			UVar9.y = pUVar1.y;
			UVar9.x = pUVar3.x;
			UVar9 = UnityEngine_Quaternion.op_Multiply(headRotation,UVar9);
			fVar6 = UVar9.z;
			fVar8 = UVar9.x;
			fVar7 = 0.0;
			if (fVar6 * fVar6 + fVar8 * fVar8 + 0.0 < 0.0001) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar4.forwardVector).x;
				fVar7 = (pUVar4.forwardVector).y;
				fVar6 = (pUVar4.forwardVector).z;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar5 = SQRT(fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7);
		if (fVar5 <= 1e-05) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar4.zeroVector).x;
			fVar7 = (pUVar4.zeroVector).y;
			fVar6 = (pUVar4.zeroVector).z;
		}
		else {
			fVar8 = fVar8 / fVar5;
			fVar7 = fVar7 / fVar5;
			fVar6 = fVar6 / fVar5;
		}
		forward.y = fVar7;
		forward.x = fVar8;
		forward.z = fVar6;
		rotation = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
		if (settings != null) {
			fVar8 = (settings.rightShoulderOffset).x;
			point.y = (settings.rightShoulderOffset).y;
			point.z = (settings.rightShoulderOffset).z;
			if (!rightHand) {
				fVar8 = -fVar8;
			}
			point.x = fVar8;
			UVar9 = UnityEngine_Quaternion.op_Multiply(rotation,point);
			UVar10.x = headPosition.x + UVar9.x;
			UVar10.y = headPosition.y + UVar9.y;
			UVar10.z = headPosition.z + UVar9.z;
			return UVar10;
		}
		ThrowNullReferenceException();
	}

	public static bool Check(Vector3 headPosition, Quaternion headRotation, bool rightHand, Vector3 gripPosition, Vector3 muzzlePosition, MuzzleCheckSettings settings, out RaycastHit blockHit, out bool hasBlockHit)
	{
		bool bVar1;

		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Weapons_MuzzleCheck.Check(headPosition,headRotation,rightHand,gripPosition,muzzlePosition,muzzlePosition, settings,blockHit,hasBlockHit,method);
		return bVar1;
	}

	public static bool Check(Vector3 headPosition, Quaternion headRotation, bool rightHand, Vector3 gripPosition, Vector3 boreTip, Vector3 shotStart, MuzzleCheckSettings settings, out RaycastHit blockHit, out bool hasBlockHit)
	{
		undefined8 *puVar1;
		bool bVar2;
		bool bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		uint uVar10;
		Wardraft_Weapons_MuzzleCheck_c *pWVar11;
		MethodInfo *pMVar12;
		Wardraft_Weapons_MuzzleCheck_StaticFields *pWVar13;
		bool bVar14;
		ulong uVar15;
		UnityEngine_Collider_array *pUVar16;
		long lVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o muzzle;
		UnityEngine_Vector3_o UStack_a0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar12 = 0x0;
		bVar7 = UnityEngine_Object.op_Equality(settings,null);
		if (bVar7) {
			settings = Wardraft_Weapons_MuzzleCheckSettings.Get(0x1);
		}
		if (settings == null) goto LAB_028c38e0;
		iVar9 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(settings.worldLayers).m_Mask);
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
		}
		UVar22 = Wardraft_Weapons_MuzzleCheck.ShoulderPosition(headPosition,headRotation,rightHand,settings,pMVar12);
		UStack_a0.z = UVar22.z;
		UStack_a0.y = UVar22.y;
		UStack_a0.x = UVar22.x;
		bVar7 = Wardraft_Weapons_MuzzleCheck.ClampToHeadSide(headPosition,&UStack_a0,iVar9,pMVar12);
		fVar18 = UnityEngine_Time.get_time();
		fVar6 = UStack_a0.z;
		fVar5 = UStack_a0.y;
		fVar4 = UStack_a0.x;
		*hasBlockHit = false;
		*(undefined8 *)&(blockHit.m_UV).y = 0;
		blockHit.m_Distance = 0.0;
		(blockHit.m_UV).x = 0.0;
		*(undefined8 *)&(blockHit.m_Point).z = 0;
		(blockHit.m_Point).x = 0.0;
		(blockHit.m_Point).y = 0.0;
		blockHit.m_FaceID = 0;
		blockHit.m_Distance = 0.0;
		(blockHit.m_Normal).y = 0.0;
		(blockHit.m_Normal).z = 0.0;
		UVar22.y = UStack_a0.y;
		UVar22.x = UStack_a0.x;
		UVar22.z = UStack_a0.z;
		bVar8 = Wardraft_Weapons_MuzzleCheck.Linecast(UVar22,gripPosition,iVar9,blockHit,pMVar12);
		if (bVar8) {
			bVar8 = false;
			bVar3 = true;
		LAB_028c34a4:
			bVar2 = false;
			*hasBlockHit = true;
		}
		else {
			fVar21 = (boreTip.z - shotStart.z) * (boreTip.z - shotStart.z) + (boreTip.x - shotStart.x) * (boreTip.x - shotStart.x) + (boreTip.y - shotStart.y) * (boreTip.y - shotStart.y);
			if (1e-08 < fVar21) {
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_Weapons_MuzzleCheck.Linecast(gripPosition,boreTip,iVar9,blockHit,pMVar12);
				if (!bVar8) {
					if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Weapons_MuzzleCheck.Linecast(boreTip,shotStart,iVar9,blockHit,pMVar12);
					if (!bVar8) goto LAB_028c345c;
				}
		LAB_028c3490:
				bVar3 = false;
				bVar8 = true;
				goto LAB_028c34a4;
			}
		LAB_028c345c:
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = Wardraft_Weapons_MuzzleCheck.Linecast(gripPosition,shotStart,iVar9,blockHit,pMVar12);
			if (bVar8) goto LAB_028c3490;
			if (fVar21 <= 1e-08) {
		LAB_028c3770:
				fVar21 = settings.muzzleCheckRadius;
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar16 = Wardraft_Weapons_MuzzleCheck.overlapBuffer;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				pMVar12 = 0x1;
				uVar10 = UnityEngine_Physics.OverlapSphereNonAlloc(shotStart,fVar21,pUVar16,iVar9,1);
				boreTip.y = shotStart.y;
				boreTip.x = shotStart.x;
				boreTip.z = shotStart.z;
			}
			else {
				fVar21 = settings.muzzleCheckRadius;
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar16 = Wardraft_Weapons_MuzzleCheck.overlapBuffer;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				pMVar12 = 0x1;
				uVar10 = UnityEngine_Physics.OverlapSphereNonAlloc(boreTip,fVar21,pUVar16,iVar9,1);
				if (uVar10 == 0) goto LAB_028c3770;
			}
			if ((int)uVar10 < 1) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar16 = Wardraft_Weapons_MuzzleCheck.overlapBuffer;
				if (pUVar16 == null) {
		LAB_028c38e0:
					ThrowNullReferenceException();
				}
				if ((int)pUVar16.Length == 0) {
		LAB_028c38e4:
					ThrowIndexOutOfRangeException();
				}
				muzzle.y = boreTip.y;
				muzzle.x = boreTip.x;
				muzzle.z = boreTip.z;
				bVar8 = Wardraft_Weapons_MuzzleCheck.FindSurface(pUVar16[0],gripPosition,muzzle,settings.muzzleCheckRadius, blockHit,pMVar12);
				uVar15 = 0;
				lVar17 = 0x20;
				*hasBlockHit = bVar8;
				do {
					if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar16 = Wardraft_Weapons_MuzzleCheck.overlapBuffer;
					if (pUVar16 == null) goto LAB_028c38e0;
					if ((uint)pUVar16.Length <= uVar15) goto LAB_028c38e4;
					puVar1 = (undefined8 *)((long)pUVar16.m_Items + lVar17 + -0x20);
					*puVar1 = 0;
					func_0x026009b8(puVar1,0);
					uVar15 = uVar15 + 1;
					lVar17 = lVar17 + 8;
				} while (uVar10 != uVar15);
				bVar2 = true;
			}
			bVar8 = false;
			if (*hasBlockHit == false) {
				fVar21 = 0.0;
				bVar3 = false;
				bVar14 = false;
				fVar19 = 0.0;
				fVar20 = 0.0;
				goto LAB_028c34cc;
			}
			bVar3 = false;
		}
		UVar22 = UnityEngine_RaycastHit.get_point(blockHit);
		fVar20 = UVar22.z;
		fVar19 = UVar22.y;
		fVar21 = UVar22.x;
		bVar14 = true;
		LAB_028c34cc:
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar9 = Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField;
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
		Wardraft_Weapons_MuzzleCheck._CheckCount_k__BackingField = iVar9 + 1;
		if ((bool)(bVar3 | bVar8 | bVar2)) {
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_Weapons_MuzzleCheck._BlockedCount_k__BackingField;
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
			Wardraft_Weapons_MuzzleCheck._BlockedCount_k__BackingField = iVar9 + 1;
		}
		else {
			bVar8 = false;
		}
		if ((pWVar11._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar11 = Wardraft_Weapons_MuzzleCheck_TypeInfo;
		}
		pWVar13 = pWVar11.static_fields;
		(pWVar13.Last).Valid = true;
		(pWVar13.Last).Time = fVar18;
		(pWVar13.Last).Head.x = headPosition.x;
		(pWVar13.Last).Head.y = headPosition.y;
		(pWVar13.Last).Head.z = headPosition.z;
		(pWVar13.Last).field_0x3 = 0;
		*(undefined2 *)&(pWVar13.Last).field_0x1 = 0;
		(pWVar13.Last).Grip.z = gripPosition.z;
		(pWVar13.Last).Muzzle.x = shotStart.x;
		(pWVar13.Last).ShoulderClamped = bVar7;
		(pWVar13.Last).Grip.x = gripPosition.x;
		(pWVar13.Last).Grip.y = gripPosition.y;
		(pWVar13.Last).Muzzle.y = shotStart.y;
		(pWVar13.Last).Muzzle.z = shotStart.z;
		(pWVar13.Last).ShoulderToGripBlocked = bVar3;
		(pWVar13.Last).GripToMuzzleBlocked = bVar8;
		(pWVar13.Last).MuzzleInside = bVar2;
		(pWVar13.Last).HasBlockPoint = bVar14;
		(pWVar13.Last).Shoulder.z = fVar6;
		(pWVar13.Last).Shoulder.x = fVar4;
		(pWVar13.Last).Shoulder.y = fVar5;
		(pWVar13.Last).BlockPoint.x = fVar21;
		(pWVar13.Last).BlockPoint.y = fVar19;
		(pWVar13.Last).BlockPoint.z = fVar20;
		(pWVar13.Last).field_0x3f = 0;
		*(undefined2 *)&(pWVar13.Last).field_0x3d = 0;
		return !(bool)(bVar8 | bVar3 | bVar2);
	}

	public static bool ClampToHeadSide(Vector3 head, ref Vector3 point, int mask)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float maxDistance;
		UnityEngine_Vector3_o direction;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		fVar3 = point.x;
		fVar4 = point.y;
		fVar5 = point.z;
		fVar3 = fVar3 - head.x;
		fVar4 = fVar4 - head.y;
		fVar5 = fVar5 - head.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		maxDistance = SQRT(fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5);
		if (1e-05 <= maxDistance) {
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			direction.y = fVar4 / maxDistance;
			direction.x = fVar3 / maxDistance;
			direction.z = fVar5 / maxDistance;
			bVar1 = UnityEngine_Physics.Raycast(head,direction,&UStack_90,maxDistance,mask,1);
			if (bVar1) {
				fVar2 = UnityEngine_RaycastHit.get_distance(&UStack_90);
				fVar2 = fVar2 + -0.01;
				if (fVar2 <= 0.0) {
					fVar2 = 0.0;
				}
				point.x = head.x + (fVar3 / maxDistance) * fVar2;
				point.y = head.y + (fVar4 / maxDistance) * fVar2;
				point.z = head.z + (fVar5 / maxDistance) * fVar2;
				return true;
			}
		}
		return false;
	}

	public static bool ReachableFromShooter(Vector3 point, MuzzleCheckSettings settings)
	{
		bool bVar1;
		int mask;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_o UStack_70;

		UStack_70.m_UV.y = 0.0;
		UStack_70.m_Collider = 0;
		UStack_70.m_UV.x = 0.0;
		UStack_70.m_Point.z = 0.0;
		UStack_70.m_Normal.x = 0.0;
		UStack_70.m_Point.x = 0.0;
		UStack_70.m_Point.y = 0.0;
		UStack_70.m_FaceID = 0;
		UStack_70.m_Distance = 0.0;
		UStack_70.m_Normal.y = 0.0;
		UStack_70.m_Normal.z = 0.0;
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Weapons_MuzzleCheck.Last).Valid != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(settings,null);
			if (bVar1) {
				settings = Wardraft_Weapons_MuzzleCheckSettings.Get(0x1);
			}
			mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(settings.worldLayers).m_Mask);
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
			}
			bVar1 = Wardraft_Weapons_MuzzleCheck.Linecast((Wardraft_Weapons_MuzzleCheck.Last).Head,point,mask, &UStack_70,method_00);
			if (bVar1) {
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Weapons_MuzzleCheck.Linecast((Wardraft_Weapons_MuzzleCheck.Last).Shoulder,point,mask,&UStack_70,method_00);
				return !bVar1;
			}
		}
		return true;
	}

	private static bool Linecast(Vector3 from, Vector3 to, int mask, out RaycastHit hit)
	{
		byte bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		undefined4 auStack_68 [2];

		fVar3 = to.x - from.x;
		fVar4 = to.y - from.y;
		fVar5 = to.z - from.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4);
		if (fVar2 < 1e-05) {
			*(undefined8 *)&(hit.m_UV).y = 0;
			hit.m_Distance = 0.0;
			(hit.m_UV).x = 0.0;
			*(undefined8 *)&(hit.m_Point).z = 0;
			(hit.m_Point).x = 0.0;
			(hit.m_Point).y = 0.0;
			hit.m_FaceID = 0;
			hit.m_Distance = 0.0;
			(hit.m_Normal).y = 0.0;
			(hit.m_Normal).z = 0.0;
			return false;
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_68[0] = FUN_054a8f40();
		bVar1 = FUN_054a96ec(from.x,from.y,from.z,fVar3 / fVar2,fVar4 / fVar2,fVar5 / fVar2,fVar2, auStack_68,hit,mask,1);
		return (bool)(bVar1 & 1);
	}

	private static bool FindSurface(Collider collider, Vector3 grip, Vector3 muzzle, float radius, out RaycastHit hit)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar9;
		undefined8 uVar8;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Ray_o UStack_f0;
		UnityEngine_Ray_o UStack_d8;
		UnityEngine_Bounds_o UStack_c0;
		UnityEngine_Ray_o UStack_a8;

		fVar5 = muzzle.z;
		fVar4 = muzzle.y;
		fVar3 = muzzle.x;
		fVar10 = fVar3 - grip.x;
		fVar6 = fVar4 - grip.y;
		fVar14 = fVar5 - grip.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar11 = SQRT(fVar14 * fVar14 + fVar10 * fVar10 + fVar6 * fVar6);
		if (fVar11 <= 1e-05) {
			if (collider == null) goto LAB_028c421c;
		}
		else {
			fVar15 = fVar14 / fVar11;
			fVar17 = fVar10 / fVar11;
			fVar16 = fVar6 / fVar11;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_a8.m_Direction.z = SQRT(fVar15 * fVar15 + fVar17 * fVar17 + fVar16 * fVar16);
			if (UStack_a8.m_Direction.z <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				UStack_a8.m_Direction.x = (pUVar2.zeroVector).x;
				UStack_a8.m_Direction.y = (pUVar2.zeroVector).y;
				UStack_a8.m_Direction.z = (pUVar2.zeroVector).z;
			}
			else {
				UStack_a8.m_Direction.x = fVar17 / UStack_a8.m_Direction.z;
				UStack_a8.m_Direction.y = fVar16 / UStack_a8.m_Direction.z;
				UStack_a8.m_Direction.z = fVar15 / UStack_a8.m_Direction.z;
			}
			if (collider == null) {
		LAB_028c421c:
				ThrowNullReferenceException();
			}
			UStack_a8.m_Origin.x = grip.x;
			UStack_a8.m_Origin.y = grip.y;
			UStack_a8.m_Origin.z = grip.z;
			bVar1 = UnityEngine_Collider.Raycast(collider,&UStack_a8,hit,radius + radius + fVar11);
			if (bVar1) {
				return true;
			}
		}
		UnityEngine_Collider.get_bounds(&UStack_c0,collider);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar15 = SQRT(UStack_c0.m_Extents.x * UStack_c0.m_Extents.x + UStack_c0.m_Extents.y * UStack_c0.m_Extents.y + UStack_c0.m_Extents.z * UStack_c0.m_Extents.z);
		if (fVar11 <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar2.upVector).x;
			fVar16 = (pUVar2.upVector).y;
			fVar11 = (pUVar2.upVector).z;
		}
		else {
			fVar16 = -fVar6 / fVar11;
			fVar6 = -fVar10 / fVar11;
			fVar11 = -fVar14 / fVar11;
		}
		fVar10 = fVar15 + fVar15 + 1.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UStack_d8.m_Direction.z = SQRT(fVar11 * fVar11 + fVar6 * fVar6 + fVar16 * fVar16);
		if (UStack_d8.m_Direction.z <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			UStack_d8.m_Direction.x = (pUVar2.zeroVector).x;
			UStack_d8.m_Direction.y = (pUVar2.zeroVector).y;
			UStack_d8.m_Direction.z = (pUVar2.zeroVector).z;
		}
		else {
			UStack_d8.m_Direction.x = -fVar6 / UStack_d8.m_Direction.z;
			UStack_d8.m_Direction.y = -fVar16 / UStack_d8.m_Direction.z;
			UStack_d8.m_Direction.z = -fVar11 / UStack_d8.m_Direction.z;
		}
		UStack_d8.m_Origin.x = fVar3 + fVar10 * fVar6;
		UStack_d8.m_Origin.y = fVar4 + fVar10 * fVar16;
		UStack_d8.m_Origin.z = fVar5 + fVar10 * fVar11;
		bVar1 = UnityEngine_Collider.Raycast(collider,&UStack_d8,hit,fVar10);
		if (!bVar1) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar7 = (pUVar2.upVector).x;
			uVar9 = (pUVar2.upVector).y;
			fVar6 = (pUVar2.upVector).z;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			uVar12 = (pUVar2.downVector).x;
			uVar13 = (pUVar2.downVector).y;
			fVar14 = (pUVar2.downVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar8._0_4_ = fVar3 + (float)uVar7 * fVar10;
			uVar8._4_4_ = fVar4 + (float)uVar9 * fVar10;
			UStack_f0.m_Direction.z = SQRT(fVar14 * fVar14 + (float)uVar12 * (float)uVar12 + (float)uVar13 * (float)uVar13);
			if (UStack_f0.m_Direction.z <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				UStack_f0.m_Direction.x = (pUVar2.zeroVector).x;
				UStack_f0.m_Direction.y = (pUVar2.zeroVector).y;
				UStack_f0.m_Direction.z = (pUVar2.zeroVector).z;
			}
			else {
				UStack_f0.m_Direction.x = (float)uVar12 / UStack_f0.m_Direction.z;
				UStack_f0.m_Direction.y = (float)uVar13 / UStack_f0.m_Direction.z;
				UStack_f0.m_Direction.z = fVar14 / UStack_f0.m_Direction.z;
			}
			UStack_f0.m_Origin._0_8_ = uVar8;
			UStack_f0.m_Origin.z = fVar5 + fVar10 * fVar6;
			bVar1 = UnityEngine_Collider.Raycast(collider,&UStack_f0,hit,fVar10);
			if (!bVar1) {
				*(undefined8 *)&(hit.m_UV).y = 0;
				hit.m_Distance = 0.0;
				(hit.m_UV).x = 0.0;
				*(undefined8 *)&(hit.m_Point).z = 0;
				(hit.m_Point).x = 0.0;
				(hit.m_Point).y = 0.0;
				hit.m_FaceID = 0;
				hit.m_Distance = 0.0;
				(hit.m_Normal).y = 0.0;
				(hit.m_Normal).z = 0.0;
				return false;
			}
		}
		return true;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_array *pUVar4;
		UnityEngine_Collider_array **ppUVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,8);
		ppUVar5 = &Wardraft_Weapons_MuzzleCheck.overlapBuffer;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

