// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public static class BloodPuff // TypeDefIndex: 1623
{
	// Fields
	private static ParticleSystem system; // 0x0
	private static Vector3 lastPoint; // 0x8
	private static float lastTime; // 0x14
	[CompilerGenerated]
	private static int <Played>k__BackingField; // 0x18

	// Properties
	public static int Played { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Played()
	{
		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_BloodPuff._Played_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Played(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_BloodPuff_TypeInfo,method);
		}
		Wardraft_Combat_BloodPuff._Played_k__BackingField = value;
		return;
	}

	public static void Play(Vector3 point, Vector3 normal, Vector3 direction)
	{
		int iVar1;
		float fVar2;
		float fVar3;
		bool bVar4;
		Wardraft_Combat_Gore_GoreFx_o *this;
		Wardraft_Combat_CombatSettings_o *s;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_ParticleSystem_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_BloodPuff_StaticFields *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Object_o *pUVar7;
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
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		fVar16 = normal.z;
		fVar17 = normal.y;
		fVar10 = normal.x;
		fVar13 = point.z;
		fVar11 = point.y;
		fVar8 = point.x;
		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = UnityEngine_Time.get_time();
		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
		if (fVar9 - pWVar5.lastTime < 0.04) {
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
			}
			fVar9 = fVar8 - (pWVar5.lastPoint).x;
			fVar12 = fVar11 - (pWVar5.lastPoint).y;
			fVar14 = fVar13 - (pWVar5.lastPoint).z;
			if (fVar9 * fVar9 + fVar12 * fVar12 + fVar14 * fVar14 < 0.09) {
				return;
			}
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Combat_Gore_GoreSystem.get_Active();
		if (bVar4) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreFx.LegacySplash == false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar4) {
					fVar10 = UnityEngine_Time.get_time();
					if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
					(pWVar5.lastPoint).x = fVar8;
					(pWVar5.lastPoint).y = fVar11;
					(pWVar5.lastPoint).z = fVar13;
					pWVar5.lastTime = fVar10;
					if (this == null) goto LAB_02bbebf0;
					Wardraft_Combat_Gore_GoreFx.HitSpray(this,point,normal,direction,-1);
					goto LAB_02bbeb50;
				}
			}
		}
		s = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(s,null);
		if (bVar4) {
			return;
		}
		if (s != null) {
			pUVar7 = s.bloodPuffMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (bVar4) {
				return;
			}
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar7 = Wardraft_Combat_BloodPuff.system;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (bVar4) {
				method_00 = extraout_x1;
				if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				Wardraft_Combat_BloodPuff.Build(s,method_00);
			}
			fVar9 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
			fVar12 = fVar16 * fVar16 + fVar10 * fVar10 + fVar17 * fVar17;
			(pWVar5.lastPoint).x = fVar8;
			(pWVar5.lastPoint).y = fVar11;
			(pWVar5.lastPoint).z = fVar13;
			pWVar5.lastTime = fVar9;
			if (fVar12 <= 0.5) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar16 = SQRT(direction.z * direction.z + direction.x * direction.x + direction.y * direction.y);
				if (fVar16 <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar6.zeroVector).x;
					fVar17 = (pUVar6.zeroVector).y;
					fVar16 = (pUVar6.zeroVector).z;
				}
				else {
					fVar10 = direction.x / fVar16;
					fVar17 = direction.y / fVar16;
					fVar16 = direction.z / fVar16;
				}
				fVar10 = -fVar10;
				fVar17 = -fVar17;
				fVar16 = -fVar16;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar12);
				if (fVar12 <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar6.zeroVector).x;
					fVar17 = (pUVar6.zeroVector).y;
					fVar16 = (pUVar6.zeroVector).z;
				}
				else {
					fVar16 = fVar16 / fVar12;
					fVar10 = fVar10 / fVar12;
					fVar17 = fVar17 / fVar12;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(direction.z * direction.z + direction.x * direction.x + direction.y * direction.y);
			if (fVar9 <= 1e-05) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar6.zeroVector).x;
				fVar14 = (pUVar6.zeroVector).y;
				fVar9 = (pUVar6.zeroVector).z;
			}
			else {
				fVar12 = direction.x / fVar9;
				fVar14 = direction.y / fVar9;
				fVar9 = direction.z / fVar9;
			}
			fVar12 = fVar10 - fVar12 * 0.35;
			fVar14 = fVar17 - fVar14 * 0.35;
			fVar9 = fVar16 - fVar9 * 0.35;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar9 * fVar9 + fVar12 * fVar12 + fVar14 * fVar14);
			if (fVar15 <= 1e-05) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar6.zeroVector).x;
				fVar14 = (pUVar6.zeroVector).y;
				fVar9 = (pUVar6.zeroVector).z;
			}
			else {
				fVar12 = fVar12 / fVar15;
				fVar14 = fVar14 / fVar15;
				fVar9 = fVar9 / fVar15;
			}
			fVar15 = fVar16;
			fVar2 = fVar17;
			fVar3 = fVar10;
			if (0.5 <= fVar12 * fVar12 + fVar14 * fVar14 + fVar9 * fVar9) {
				fVar15 = fVar9;
				fVar2 = fVar14;
				fVar3 = fVar12;
			}
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_BloodPuff.system;
			if (__this_00 != null) {
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				forward.y = fVar2;
				forward.x = fVar3;
				forward.z = fVar15;
				rotation = UnityEngine_Quaternion.LookRotation(forward);
				if (__this_01 != null) {
					position.z = fVar13 + fVar16 * 0.01;
					position.y = fVar11 + fVar17 * 0.01;
					position.x = fVar8 + fVar10 * 0.01;
					UnityEngine_Transform.SetPositionAndRotation(__this_01,position,rotation);
					__this_02 = Wardraft_Combat_BloodPuff.system;
					if (__this_02 != null) {
						iVar1 = s.bloodPuffParticles;
						if (iVar1 < 2) {
							iVar1 = 1;
						}
						UnityEngine_ParticleSystem.Emit(__this_02,iVar1);
		LAB_02bbeb50:
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Combat_BloodPuff._Played_k__BackingField;
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_BloodPuff._Played_k__BackingField = iVar1 + 1;
						return;
					}
				}
			}
		}
		LAB_02bbebf0:
		ThrowNullReferenceException();
	}

	public static void Play(Vector3 point, Vector3 normal, Vector3 direction, int owner)
	{
		int iVar1;
		float fVar2;
		float fVar3;
		bool bVar4;
		Wardraft_Combat_Gore_GoreFx_o *this;
		Wardraft_Combat_CombatSettings_o *s;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_ParticleSystem_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_BloodPuff_StaticFields *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Object_o *pUVar7;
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
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		fVar16 = normal.z;
		fVar17 = normal.y;
		fVar10 = normal.x;
		fVar13 = point.z;
		fVar11 = point.y;
		fVar8 = point.x;
		fVar9 = UnityEngine_Time.get_time();
		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
		if (fVar9 - pWVar5.lastTime < 0.04) {
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
			}
			fVar9 = fVar8 - (pWVar5.lastPoint).x;
			fVar12 = fVar11 - (pWVar5.lastPoint).y;
			fVar14 = fVar13 - (pWVar5.lastPoint).z;
			if (fVar9 * fVar9 + fVar12 * fVar12 + fVar14 * fVar14 < 0.09) {
				return;
			}
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Combat_Gore_GoreSystem.get_Active();
		if (bVar4) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreFx.LegacySplash == false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar4) {
					fVar10 = UnityEngine_Time.get_time();
					if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
					(pWVar5.lastPoint).x = fVar8;
					(pWVar5.lastPoint).y = fVar11;
					(pWVar5.lastPoint).z = fVar13;
					pWVar5.lastTime = fVar10;
					if (this == null) goto LAB_02bbebf0;
					Wardraft_Combat_Gore_GoreFx.HitSpray(this,point,normal,direction,owner);
					goto LAB_02bbeb50;
				}
			}
		}
		s = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(s,null);
		if (bVar4) {
			return;
		}
		if (s != null) {
			pUVar7 = s.bloodPuffMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (bVar4) {
				return;
			}
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar7 = Wardraft_Combat_BloodPuff.system;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (bVar4) {
				method_00 = extraout_x1;
				if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				Wardraft_Combat_BloodPuff.Build(s,method_00);
			}
			fVar9 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_BloodPuff_TypeInfo.static_fields;
			fVar12 = fVar16 * fVar16 + fVar10 * fVar10 + fVar17 * fVar17;
			(pWVar5.lastPoint).x = fVar8;
			(pWVar5.lastPoint).y = fVar11;
			(pWVar5.lastPoint).z = fVar13;
			pWVar5.lastTime = fVar9;
			if (fVar12 <= 0.5) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar16 = SQRT(direction.z * direction.z + direction.x * direction.x + direction.y * direction.y);
				if (fVar16 <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar6.zeroVector).x;
					fVar17 = (pUVar6.zeroVector).y;
					fVar16 = (pUVar6.zeroVector).z;
				}
				else {
					fVar10 = direction.x / fVar16;
					fVar17 = direction.y / fVar16;
					fVar16 = direction.z / fVar16;
				}
				fVar10 = -fVar10;
				fVar17 = -fVar17;
				fVar16 = -fVar16;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar12);
				if (fVar12 <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar6.zeroVector).x;
					fVar17 = (pUVar6.zeroVector).y;
					fVar16 = (pUVar6.zeroVector).z;
				}
				else {
					fVar16 = fVar16 / fVar12;
					fVar10 = fVar10 / fVar12;
					fVar17 = fVar17 / fVar12;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(direction.z * direction.z + direction.x * direction.x + direction.y * direction.y);
			if (fVar9 <= 1e-05) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar6.zeroVector).x;
				fVar14 = (pUVar6.zeroVector).y;
				fVar9 = (pUVar6.zeroVector).z;
			}
			else {
				fVar12 = direction.x / fVar9;
				fVar14 = direction.y / fVar9;
				fVar9 = direction.z / fVar9;
			}
			fVar12 = fVar10 - fVar12 * 0.35;
			fVar14 = fVar17 - fVar14 * 0.35;
			fVar9 = fVar16 - fVar9 * 0.35;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar9 * fVar9 + fVar12 * fVar12 + fVar14 * fVar14);
			if (fVar15 <= 1e-05) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar6.zeroVector).x;
				fVar14 = (pUVar6.zeroVector).y;
				fVar9 = (pUVar6.zeroVector).z;
			}
			else {
				fVar12 = fVar12 / fVar15;
				fVar14 = fVar14 / fVar15;
				fVar9 = fVar9 / fVar15;
			}
			fVar15 = fVar16;
			fVar2 = fVar17;
			fVar3 = fVar10;
			if (0.5 <= fVar12 * fVar12 + fVar14 * fVar14 + fVar9 * fVar9) {
				fVar15 = fVar9;
				fVar2 = fVar14;
				fVar3 = fVar12;
			}
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_BloodPuff.system;
			if (__this_00 != null) {
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				forward.y = fVar2;
				forward.x = fVar3;
				forward.z = fVar15;
				rotation = UnityEngine_Quaternion.LookRotation(forward);
				if (__this_01 != null) {
					position.z = fVar13 + fVar16 * 0.01;
					position.y = fVar11 + fVar17 * 0.01;
					position.x = fVar8 + fVar10 * 0.01;
					UnityEngine_Transform.SetPositionAndRotation(__this_01,position,rotation);
					__this_02 = Wardraft_Combat_BloodPuff.system;
					if (__this_02 != null) {
						iVar1 = s.bloodPuffParticles;
						if (iVar1 < 2) {
							iVar1 = 1;
						}
						UnityEngine_ParticleSystem.Emit(__this_02,iVar1);
		LAB_02bbeb50:
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Combat_BloodPuff._Played_k__BackingField;
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_BloodPuff._Played_k__BackingField = iVar1 + 1;
						return;
					}
				}
			}
		}
		LAB_02bbebf0:
		ThrowNullReferenceException();
	}

	public static int OwnerOf(Collider c)
	{
		byte bVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		long *plVar3;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		x = 0x0;
		if (bVar2) {
			if (c == null) goto LAB_02bbf430;
			x =  UnityEngine_Component.GetComponent<object>(c, Method_UnityEngine_Component_GetComponent<Hitbox>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) {
		LAB_02bbf430:
				ThrowNullReferenceException();
			}
			plVar3 = (long *)x[1].m_CachedPtr;
			if (plVar3 != (long *)0x0) {
				bVar1 = (Wardraft_Combat_PlayerCombatState_TypeInfo._2).naturalAligment;
				if ((bVar1 <= *(byte *)(*plVar3 + 0x130)) && (*(Wardraft_Combat_PlayerCombatState_c **) (*(long *)(*plVar3 + 200) + (ulong)bVar1 * 8 + -8) == Wardraft_Combat_PlayerCombatState_TypeInfo)) {
					if (plVar3 != (long *)0x0) {
						return (int)plVar3[10];
					}
					goto LAB_02bbf430;
				}
			}
		}
		return -1;
	}

	private static void Build(CombatSettings s)
	{
		UnityEngine_Object_o *target;
		UnityEngine_ParticleSystem_o *pUVar1;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_Gradient_o *this;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Renderer_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		undefined1 auStack_320 [40];
		UnityEngine_AnimationCurve_o *pUStack_2f8;
		UnityEngine_AnimationCurve_o *pUStack_2f0;
		UnityEngine_Color_o UStack_2e8;
		UnityEngine_Color_o UStack_2d8;
		UnityEngine_GradientAlphaKey_o UStack_2c8;
		UnityEngine_GradientAlphaKey_o UStack_2c0;
		UnityEngine_GradientAlphaKey_o UStack_2b8;
		UnityEngine_Color_o UStack_2b0;
		float fStack_2a0;
		UnityEngine_GradientColorKey_o UStack_298;
		UnityEngine_Color_o UStack_280;
		float fStack_270;
		UnityEngine_GradientColorKey_o UStack_268;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_250;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_230;
		undefined1 auStack_210 [40];
		UnityEngine_AnimationCurve_o *pUStack_1e8;
		UnityEngine_AnimationCurve_o *pUStack_1e0;
		UnityEngine_Color_o UStack_1d8;
		UnityEngine_Color_o UStack_1c8;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_1b8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_180;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_160;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_140;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_120;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_100;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_80;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_78;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_70;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_68;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_58;

		UStack_58.m_ParticleSystem = 0x0;
		UStack_60.m_ParticleSystem = 0x0;
		UStack_68.m_ParticleSystem = 0x0;
		UStack_70.m_ParticleSystem = 0x0;
		UStack_78.m_ParticleSystem = 0x0;
		UStack_80.m_ParticleSystem = 0x0;
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(target,"[BloodPuff]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pUVar1 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_BloodPuff_TypeInfo);
			}
			Wardraft_Combat_BloodPuff.system = pUVar1;
			func_0x026009b8(Wardraft_Combat_BloodPuff_TypeInfo.static_fields,pUVar1);
			pUVar1 = Wardraft_Combat_BloodPuff.system;
			if (pUVar1 != null) {
				UnityEngine_ParticleSystem.Stop(pUVar1,true,0);
				pUVar1 = Wardraft_Combat_BloodPuff.system;
				if (pUVar1 != null) {
					UStack_58 = UnityEngine_ParticleSystem.get_main(pUVar1);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_58,false);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_58,false);
					UStack_a0.m_CurveMin = 0x0;
					UStack_a0.m_Mode = 0;
					UStack_a0.m_CurveMultiplier = 0.0;
					UStack_a0.m_ConstantMin = 0.0;
					UStack_a0.m_ConstantMax = 0.0;
					UStack_a0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_a0,0.22,0.38);
					UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
					UStack_c0.m_Mode = UStack_a0.m_Mode;
					UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
					UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
					UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
					UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_58,&UStack_c0);
					UStack_e0.m_CurveMin = 0x0;
					UStack_e0.m_Mode = 0;
					UStack_e0.m_CurveMultiplier = 0.0;
					UStack_e0.m_ConstantMin = 0.0;
					UStack_e0.m_ConstantMax = 0.0;
					UStack_e0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_e0,0.25,0.9);
					UStack_100.m_CurveMin = UStack_e0.m_CurveMin;
					UStack_100.m_Mode = UStack_e0.m_Mode;
					UStack_100.m_CurveMultiplier = UStack_e0.m_CurveMultiplier;
					UStack_100.m_ConstantMin = UStack_e0.m_ConstantMin;
					UStack_100.m_ConstantMax = UStack_e0.m_ConstantMax;
					UStack_100.m_CurveMax = UStack_e0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_58,&UStack_100);
					UStack_120.m_CurveMin = 0x0;
					UStack_120.m_Mode = 0;
					UStack_120.m_CurveMultiplier = 0.0;
					UStack_120.m_ConstantMin = 0.0;
					UStack_120.m_ConstantMax = 0.0;
					UStack_120.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_120,0.04,0.09);
					UStack_140.m_CurveMin = UStack_120.m_CurveMin;
					UStack_140.m_Mode = UStack_120.m_Mode;
					UStack_140.m_CurveMultiplier = UStack_120.m_CurveMultiplier;
					UStack_140.m_ConstantMin = UStack_120.m_ConstantMin;
					UStack_140.m_ConstantMax = UStack_120.m_ConstantMax;
					UStack_140.m_CurveMax = UStack_120.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_58,&UStack_140);
					UStack_160.m_CurveMin = 0x0;
					UStack_160.m_Mode = 0;
					UStack_160.m_CurveMultiplier = 0.0;
					UStack_160.m_ConstantMin = 0.0;
					UStack_160.m_ConstantMax = 0.0;
					UStack_160.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_160,0.0,6.2831855);
					UStack_180.m_CurveMin = UStack_160.m_CurveMin;
					UStack_180.m_Mode = UStack_160.m_Mode;
					UStack_180.m_CurveMultiplier = UStack_160.m_CurveMultiplier;
					UStack_180.m_ConstantMin = UStack_160.m_ConstantMin;
					UStack_180.m_ConstantMax = UStack_160.m_ConstantMax;
					UStack_180.m_CurveMax = UStack_160.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_58,&UStack_180);
					if (s != null) {
						UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_1b8,s.bloodPuffColor);
						pUStack_1e8 = UStack_1b8.m_GradientMin;
						auStack_210._32_8_ = UStack_1b8._0_8_;
						UStack_1d8.r = UStack_1b8.m_ColorMin.r;
						UStack_1d8.g = UStack_1b8.m_ColorMin.g;
						pUStack_1e0 = UStack_1b8.m_GradientMax;
						UStack_1c8.r = UStack_1b8.m_ColorMax.r;
						UStack_1c8.g = UStack_1b8.m_ColorMax.g;
						UStack_1d8.b = UStack_1b8.m_ColorMin.b;
						UStack_1d8.a = UStack_1b8.m_ColorMin.a;
						UStack_1c8.b = UStack_1b8.m_ColorMax.b;
						UStack_1c8.a = UStack_1b8.m_ColorMax.a;
						UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_58,(auStack_210 + 0x20));
						UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1b8,0.15);
						auStack_210._8_8_ = UStack_1b8.m_GradientMin;
						auStack_210._0_8_ = UStack_1b8._0_8_;
						auStack_210._24_4_ = UStack_1b8.m_ColorMin.r;
						auStack_210._28_4_ = UStack_1b8.m_ColorMin.g;
						auStack_210._16_8_ = UStack_1b8.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_58,auStack_210);
						UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_58,0x30);
						UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_58,1);
						pUVar1 = Wardraft_Combat_BloodPuff.system;
						if (pUVar1 != null) {
							UStack_60 = UnityEngine_ParticleSystem.get_emission(pUVar1);
							UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_60,false);
							pUVar1 = Wardraft_Combat_BloodPuff.system;
							if (pUVar1 != null) {
								UStack_68 = UnityEngine_ParticleSystem.get_shape(pUVar1);
								UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_68,true);
								UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_68,4);
								UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_68,30.0);
								UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_68,0.01);
								pUVar1 = Wardraft_Combat_BloodPuff.system;
								if (pUVar1 != null) {
									UStack_70 = UnityEngine_ParticleSystem.get_sizeOverLifetime(pUVar1);
									UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_70,true);
									curve = UnityEngine_AnimationCurve.Linear(0.0,0.6,1.0,1.6);
									UStack_230.m_CurveMin = 0x0;
									UStack_230.m_Mode = 0;
									UStack_230.m_CurveMultiplier = 0.0;
									UStack_230.m_ConstantMin = 0.0;
									UStack_230.m_ConstantMax = 0.0;
									UStack_230.m_CurveMax = 0x0;
									UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_230,1.0,curve);
									UStack_250.m_CurveMin = UStack_230.m_CurveMin;
									UStack_250.m_Mode = UStack_230.m_Mode;
									UStack_250.m_CurveMultiplier = UStack_230.m_CurveMultiplier;
									UStack_250.m_ConstantMin = UStack_230.m_ConstantMin;
									UStack_250.m_ConstantMax = UStack_230.m_ConstantMax;
									UStack_250.m_CurveMax = UStack_230.m_CurveMax;
									UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_70,&UStack_250);
									pUVar1 = Wardraft_Combat_BloodPuff.system;
									if (pUVar1 != null) {
										UStack_78 = UnityEngine_ParticleSystem.get_colorOverLifetime(pUVar1);
										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_78,true);
										this = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
										UnityEngine_Gradient.ctor(this);
										colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
										UStack_268.color.r = 0.0;
										UStack_268.color.g = 0.0;
										UStack_268.color.b = 0.0;
										UStack_268.color.a = 0.0;
										UStack_268.time = 0.0;
										col.b = 1.0;
										col.a = 1.0;
										col.r = 1.0;
										col.g = 1.0;
										UnityEngine_GradientColorKey.ctor(&UStack_268,col,0.0);
										if (colorKeys != null) {
											UStack_280.b = UStack_268.color.b;
											UStack_280.a = UStack_268.color.a;
											UStack_280.r = UStack_268.color.r;
											UStack_280.g = UStack_268.color.g;
											fStack_270 = UStack_268.time;
											if (*(int *)(colorKeys + 0x18) != 0) {
												*(undefined8 *)(colorKeys + 0x28) = UStack_268.color._8_8_;
												*(undefined8 *)(colorKeys + 0x20) = UStack_268.color._0_8_;
												*(float *)(colorKeys + 0x30) = UStack_268.time;
												UStack_298.color.r = 0.0;
												UStack_298.color.g = 0.0;
												UStack_298.color.b = 0.0;
												UStack_298.color.a = 0.0;
												UStack_298.time = 0.0;
												col_00.b = 0.6;
												col_00.a = 1.0;
												col_00.r = 0.6;
												col_00.g = 0.6;
												UnityEngine_GradientColorKey.ctor(&UStack_298,col_00,1.0);
												fStack_2a0 = UStack_298.time;
												UStack_2b0.b = UStack_298.color.b;
												UStack_2b0.a = UStack_298.color.a;
												UStack_2b0.r = UStack_298.color.r;
												UStack_2b0.g = UStack_298.color.g;
												if (1 < *(uint *)(colorKeys + 0x18)) {
													*(float *)(colorKeys + 0x44) = UStack_298.time;
													*(undefined8 *)(colorKeys + 0x3c) = UStack_298.color._8_8_;
													*(undefined8 *)(colorKeys + 0x34) = UStack_298.color._0_8_;
													alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
													UStack_2b8.alpha = 0.0;
													UStack_2b8.time = 0.0;
													UnityEngine_GradientAlphaKey.ctor(&UStack_2b8,1.0,0.0);
													if (alphaKeys == null) goto LAB_02bbf314;
													if (*(int *)(alphaKeys + 0x18) != 0) {
														*(alphaKeys + 0x20) = UStack_2b8;
														UStack_2c0.alpha = 0.0;
														UStack_2c0.time = 0.0;
														UnityEngine_GradientAlphaKey.ctor(&UStack_2c0,0.7,0.35);
														if (1 < *(uint *)(alphaKeys + 0x18)) {
															*(alphaKeys + 0x28) = UStack_2c0;
															UStack_2c8.alpha = 0.0;
															UStack_2c8.time = 0.0;
															UnityEngine_GradientAlphaKey.ctor(&UStack_2c8,0.0,1.0);
															if (2 < *(uint *)(alphaKeys + 0x18)) {
																*(alphaKeys + 0x30) = UStack_2c8;
																if (this != null) {
																	UnityEngine_Gradient.SetKeys(this,colorKeys,alphaKeys);
																	UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_1b8,this);
																	pUStack_2f8 =  UStack_1b8.m_GradientMin;
																	auStack_320._32_8_ = UStack_1b8._0_8_;
																	UStack_2e8.r = UStack_1b8.m_ColorMin.r;
																	UStack_2e8.g = UStack_1b8.m_ColorMin.g;
																	pUStack_2f0 =  UStack_1b8.m_GradientMax;
																	UStack_2d8.r = UStack_1b8.m_ColorMax.r;
																	UStack_2d8.g = UStack_1b8.m_ColorMax.g;
																	UStack_2e8.b = UStack_1b8.m_ColorMin.b;
																	UStack_2e8.a = UStack_1b8.m_ColorMin.a;
																	UStack_2d8.b = UStack_1b8.m_ColorMax.b;
																	UStack_2d8.a = UStack_1b8.m_ColorMax.a;
																	UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_78,  (auStack_320 + 0x20));
																	pUVar1 = Wardraft_Combat_BloodPuff.system;
																	if (pUVar1 != null) {
																		UStack_80 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(pUVar1);
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_80,true);
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_dampen(&UStack_80,0.25);
																		UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1b8,0.2);
																		auStack_320._8_8_ = UStack_1b8.m_GradientMin;
																		auStack_320._0_8_ = UStack_1b8._0_8_;
																		auStack_320._24_4_ = UStack_1b8.m_ColorMin.r;
																		auStack_320._28_4_ = UStack_1b8.m_ColorMin.g;
																		auStack_320._16_8_ = UStack_1b8.m_GradientMax;
																		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_limit(&UStack_80, auStack_320);
																		__this_00 =  UnityEngine_GameObject.GetComponent<object>(target, 

																										Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
																		if (__this_00 != null) {
																			UnityEngine_Renderer.set_sharedMaterial(__this_00,s.bloodPuffMaterial);
																			UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
																			UnityEngine_Renderer.set_receiveShadows(__this_00,false);
																			UnityEngine_ParticleSystemRenderer.set_renderMode(__this_00,0);
																			return;
																		}
																	}
																}
																goto LAB_02bbf314;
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
					}
				}
			}
		}
		LAB_02bbf314:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Wardraft_Combat_BloodPuff.lastTime = -10.0;
		return;
	}
}

