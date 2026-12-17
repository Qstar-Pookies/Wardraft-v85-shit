// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[DisallowMultipleComponent]
public class ItemWorldGuard : MonoBehaviour // TypeDefIndex: 684
{
	// Fields
	private const float CheckInterval = 0.1;
	public static float KillY; // 0x0
	public const float UnderGroundMargin = 0.1;
	public const float DeepPenetration = 0.03;
	public const float ImpactPenetration = 0.06;
	public static int Rescues; // 0x4
	public static string LastRescue; // 0x8
	private Grabbable item; // 0x20
	private Rigidbody body; // 0x28
	private Vector3 lastValid; // 0x30
	private Vector3 lastCheckedCom; // 0x3C
	private Quaternion lastValidRotation; // 0x48
	private bool hasValid; // 0x58
	private bool deepBefore; // 0x59
	private float nextCheck; // 0x5C
	private bool legacy; // 0x60
	private const int MaxPath = 24;
	private readonly Vector3[] path; // 0x68
	private int pathCount; // 0x70
	private RaycastHit entry; // 0x74
	public static int ImpactsResolved; // 0x10
	private static readonly Collider[] pointHits; // 0x18
	private Vector3 legacyLastChecked; // 0xA0
	private bool legacyHasChecked; // 0xAC

	// Methods

	private void Awake()
	{
		Wardraft_Interaction_Grabbable_o *pWVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		Il2CppObject *pIVar3;

		pWVar1 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		this.item = pWVar1;
		func_0x026009b8();
		pUVar2 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.body = pUVar2;
		func_0x026009b8();
		pIVar3 = UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
		this.legacy = pIVar3 != 0x0;
		return;
	}

	public void MarkValid()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar6 = UnityEngine_Transform.get_position(pUVar2);
			(this.lastValid).x = UVar6.x;
			(this.lastValid).y = UVar6.y;
			(this.lastValid).z = UVar6.z;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar7 = UnityEngine_Transform.get_rotation(pUVar2);
				(this.lastValidRotation).x = UVar7.x;
				(this.lastValidRotation).y = UVar7.y;
				(this.lastValidRotation).z = UVar7.z;
				(this.lastValidRotation).w = UVar7.w;
				x = this.body;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (this.body == null) goto LAB_02867ac0;
					UVar6 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
					fVar5 = UVar6.z;
					fVar4 = UVar6.y;
					fVar3 = UVar6.x;
				}
				else {
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 == null) goto LAB_02867ac0;
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					fVar5 = UVar6.z;
					fVar4 = UVar6.y;
					fVar3 = UVar6.x;
				}
				(this.lastCheckedCom).x = fVar3;
				(this.lastCheckedCom).y = fVar4;
				(this.lastCheckedCom).z = fVar5;
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					(this.legacyLastChecked).x = UVar6.x;
					(this.legacyLastChecked).y = UVar6.y;
					(this.legacyLastChecked).z = UVar6.z;
					this.legacyHasChecked = true;
					this.hasValid = true;
					this.deepBefore = false;
					fVar3 = UnityEngine_Time.get_time();
					this.nextCheck = fVar3 + 0.1;
					return;
				}
			}
		}
		LAB_02867ac0:
		ThrowNullReferenceException();
	}

	private void FixedUpdate()
	{
		uint uVar1;
		bool bVar2;
		int mask;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_array *sourceArray;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_array *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		pWVar4 = this.item;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar4,null);
		if (!bVar2) {
			x = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			sourceArray = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				if (this.body == null) {
		LAB_02874aa8:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.body);
				if (!bVar2) {
					if (this.item == null) goto LAB_02874aa8;
					bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this.item,method_01);
					if (!bVar2) {
						pWVar4 = this.item;
						if (pWVar4 == null) goto LAB_02874aa8;
						if ((pWVar4._IsAttached_k__BackingField == false) && (pWVar4._SimulatePhysics_k__BackingField != false)) {
							if (this.body == null) goto LAB_02874aa8;
							bVar2 = UnityEngine_Rigidbody.IsSleeping(this.body);
							if (!bVar2) {
								uVar1 = this.pathCount;
								if ((int)uVar1 < 0x18) {
									pUVar5 = this.path;
									this.pathCount = uVar1 + 1;
									if (this.legacy == false) {
										if (this.body == null) goto LAB_02874aa8;
										UVar9 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
										fVar8 = UVar9.z;
										fVar7 = UVar9.y;
										fVar6 = UVar9.x;
									}
									else {
										pUVar3 = UnityEngine_Component.get_transform(this);
										if (pUVar3 == null) goto LAB_02874aa8;
										UVar9 = UnityEngine_Transform.get_position(pUVar3);
										fVar8 = UVar9.z;
										fVar7 = UVar9.y;
										fVar6 = UVar9.x;
									}
									if (pUVar5 == null) goto LAB_02874aa8;
									if ((uint)pUVar5.Length <= uVar1) goto LAB_02874aac;
									pUVar5[(int)uVar1].x = fVar6;
									pUVar5[(int)uVar1].y = fVar7;
									pUVar5[(int)uVar1].z = fVar8;
								}
								else {
									sourceArray = this.path;
									System_Array.Copy(sourceArray,1,sourceArray,0, 0x17);
									pUVar5 = this.path;
									if (this.legacy == false) {
										if (this.body == null) goto LAB_02874aa8;
										UVar9 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
										fVar8 = UVar9.z;
										fVar7 = UVar9.y;
										fVar6 = UVar9.x;
									}
									else {
										pUVar3 = UnityEngine_Component.get_transform(this);
										if (pUVar3 == null) goto LAB_02874aa8;
										UVar9 = UnityEngine_Transform.get_position(pUVar3);
										fVar8 = UVar9.z;
										fVar7 = UVar9.y;
										fVar6 = UVar9.x;
									}
									if (pUVar5 == null) goto LAB_02874aa8;
									if ((uint)pUVar5.Length < 0x18) {
		LAB_02874aac:
										ThrowIndexOutOfRangeException();
									}
									pUVar5[0x17].x = fVar6;
									pUVar5[0x17].y = fVar7;
									pUVar5[0x17].z = fVar8;
								}
								fVar6 = UnityEngine_Time.get_time();
								if (fVar6 < this.nextCheck) {
									return;
								}
								fVar6 = UnityEngine_Time.get_time();
								this.nextCheck = fVar6 + 0.1;
								method_02 = extraout_x1_00;
								if (this.hasValid == false) {
									Wardraft_Interaction_ItemWorldGuard.MarkValid(this,method_02);
								}
								method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								mask = Wardraft_Interaction_ItemPlacement.get_WorldMask(method_00);
								if (this.legacy == false) {
									Wardraft_Interaction_ItemWorldGuard.CheckNow(this,mask,sourceArray);
								}
								else {
									Wardraft_Interaction_ItemWorldGuard.LegacyCheck(this,mask,sourceArray);
								}
								this.pathCount = 0;
								return;
							}
						}
					}
				}
			}
		}
		this.pathCount = 0;
		return;
	}

	private void ResolveImpact(int mask, bool pivotPath)
	{
		UnityEngine_RaycastHit_o *__this_00;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		System_String_o *pSVar6;
		System_String_o *arg1;
		Il2CppObject *arg2;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar7;
		ulong uVar8;
		System_String_o **ppSVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		Wardraft_Interaction_Grabbable_o *item;
		UnityEngine_Object_o *pUVar11;
		ulong uVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o value;
		undefined8 uStack_130;
		float fStack_110;
		UnityEngine_Bounds_o UStack_b8;

		method_00 = (ulong)pivotPath;
		__this_00 = &this.entry;
		UVar37 = UnityEngine_RaycastHit.get_normal(__this_00);
		if (UVar37.z * UVar37.z + UVar37.x * UVar37.x + UVar37.y * UVar37.y <= 0.5) {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar15._0_4_ = (pUVar7.upVector).x;
			uVar15._4_4_ = (pUVar7.upVector).y;
			fVar30 = (pUVar7.upVector).z;
		}
		else {
			UVar37 = UnityEngine_RaycastHit.get_normal(__this_00);
			fVar30 = UVar37.z;
			fVar16 = UVar37.y;
			fVar13 = UVar37.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar18 = SQRT(fVar30 * fVar30 + fVar13 * fVar13 + fVar16 * fVar16);
			if (fVar18 <= 1e-05) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar15._0_4_ = (pUVar7.zeroVector).x;
				uVar15._4_4_ = (pUVar7.zeroVector).y;
				fVar30 = (pUVar7.zeroVector).z;
			}
			else {
				uVar15 = CONCAT44(fVar16 / fVar18,fVar13 / fVar18);
				fVar30 = fVar30 / fVar18;
			}
		}
		if (this.body == null) goto LAB_028753e8;
		UVar37 = UnityEngine_Rigidbody.get_velocity(this.body);
		fVar18 = UVar37.z;
		fVar16 = UVar37.y;
		fVar13 = UVar37.x;
		fVar23 = (float)uVar15;
		fVar27 = (float)((ulong)uVar15 >> 0x20);
		fVar21 = fVar30 * fVar30 + fVar23 * fVar23 + fVar27 * fVar27;
		if (UnityEngine_Mathf.Epsilon <= fVar21) {
			fStack_110 = fVar30 * fVar18 + fVar13 * fVar23 + fVar16 * fVar27;
			uStack_130 = CONCAT44((fVar27 * fStack_110) / fVar21,(fVar23 * fStack_110) / fVar21);
			fVar21 = (fVar30 * fStack_110) / fVar21;
		}
		else {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_130._0_4_ = (pUVar7.zeroVector).x;
			uStack_130._4_4_ = (pUVar7.zeroVector).y;
			fVar21 = (pUVar7.zeroVector).z;
			fStack_110 = fVar30 * fVar18 + fVar13 * fVar23 + fVar16 * fVar27;
		}
		pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(this,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
		if (pSVar4 == null) goto LAB_028753e8;
		if ((int)pSVar4.Length < 1) {
			bVar2 = false;
			fVar32 = 0.0;
			fVar33 = 0.0;
			fVar29 = 0.0;
		LAB_02875078:
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar31 = (pUVar7.oneVector).x * 0.05;
			fVar28 = (pUVar7.oneVector).y * 0.05;
			fVar25 = (pUVar7.oneVector).z * 0.05;
			if (pivotPath) goto LAB_0287503c;
		LAB_028750c0:
			if (this.body == null) goto LAB_028753e8;
			UVar38 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
			fVar34 = UVar38.z;
			fVar14 = UVar38.y;
			fVar26 = UVar38.x;
		}
		else {
			bVar2 = false;
			uVar12 = 0;
			uVar8 = pSVar4.Length & 0xffffffff;
			fVar25 = 0.0;
			fVar28 = 0.0;
			fVar31 = 0.0;
			fVar29 = 0.0;
			fVar33 = 0.0;
			fVar32 = 0.0;
			do {
				pUVar11 = pSVar4[uVar12];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
				if (!bVar3) {
					if (pUVar11 == null) goto LAB_028753e8;
					bVar3 = UnityEngine_Collider.get_enabled(pUVar11);
					if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(pUVar11), !bVar3)) {
						if (bVar2) {
							UnityEngine_Collider.get_bounds(&UStack_b8,pUVar11);
							fVar34 = UStack_b8.m_Center.x - UStack_b8.m_Extents.x;
							fVar35 = UStack_b8.m_Center.y - UStack_b8.m_Extents.y;
							fVar36 = UStack_b8.m_Center.z - UStack_b8.m_Extents.z;
							fVar14 = UStack_b8.m_Center.x + UStack_b8.m_Extents.x;
							fVar26 = fVar32 - fVar31;
							if (fVar34 <= fVar32 - fVar31) {
								fVar26 = fVar34;
							}
							fVar17 = UStack_b8.m_Center.y + UStack_b8.m_Extents.y;
							fVar20 = fVar33 - fVar28;
							if (fVar35 <= fVar33 - fVar28) {
								fVar20 = fVar35;
							}
							fVar19 = UStack_b8.m_Center.z + UStack_b8.m_Extents.z;
							fVar22 = fVar29 - fVar25;
							if (fVar36 <= fVar29 - fVar25) {
								fVar22 = fVar36;
							}
							fVar24 = fVar31 + fVar32;
							if (fVar31 + fVar32 <= fVar34) {
								fVar24 = fVar34;
							}
							fVar32 = fVar28 + fVar33;
							if (fVar28 + fVar33 <= fVar35) {
								fVar32 = fVar35;
							}
							fVar33 = fVar25 + fVar29;
							if (fVar25 + fVar29 <= fVar36) {
								fVar33 = fVar36;
							}
							fVar25 = (fVar24 - fVar26) * 0.5;
							fVar28 = (fVar32 - fVar20) * 0.5;
							fVar32 = (fVar33 - fVar22) * 0.5;
							fVar33 = (fVar26 + fVar25) - fVar25;
							fVar25 = fVar25 + fVar26 + fVar25;
							fVar26 = (fVar20 + fVar28) - fVar28;
							fVar28 = fVar28 + fVar20 + fVar28;
							fVar29 = (fVar22 + fVar32) - fVar32;
							if (fVar14 <= fVar33) {
								fVar33 = fVar14;
							}
							if (fVar17 <= fVar26) {
								fVar26 = fVar17;
							}
							if (fVar19 <= fVar29) {
								fVar29 = fVar19;
							}
							fVar32 = fVar32 + fVar22 + fVar32;
							if (fVar25 <= fVar14) {
								fVar25 = fVar14;
							}
							if (fVar28 <= fVar17) {
								fVar28 = fVar17;
							}
							if (fVar32 <= fVar19) {
								fVar32 = fVar19;
							}
							fVar31 = (fVar25 - fVar33) * 0.5;
							fVar28 = (fVar28 - fVar26) * 0.5;
							fVar25 = (fVar32 - fVar29) * 0.5;
							fVar32 = fVar33 + fVar31;
							fVar29 = fVar29 + fVar25;
							fVar33 = fVar26 + fVar28;
						}
						else {
							UnityEngine_Collider.get_bounds(&UStack_b8,pUVar11);
							fVar25 = UStack_b8.m_Extents.z;
							fVar28 = UStack_b8.m_Extents.y;
							fVar32 = UStack_b8.m_Center.x;
							fVar29 = UStack_b8.m_Center.z;
							fVar33 = UStack_b8.m_Center.y;
							fVar31 = UStack_b8.m_Extents.x;
						}
						bVar2 = true;
					}
				}
				uVar1 = (uint)pSVar4.Length;
				uVar8 = (ulong)uVar1;
				uVar12 = uVar12 + 1;
			} while ((long)uVar12 < (long)(int)uVar1);
			if (!bVar2) goto LAB_02875078;
			if (!pivotPath) goto LAB_028750c0;
		LAB_0287503c:
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_028753e8;
			UVar38 = UnityEngine_Transform.get_position(pUVar5);
			fVar34 = UVar38.z;
			fVar14 = UVar38.y;
			fVar26 = UVar38.x;
		}
		if (bVar2) {
			fVar32 = fVar32 - fVar26;
			fVar33 = fVar33 - fVar14;
			fVar29 = fVar29 - fVar34;
		}
		else {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar32 = (pUVar7.zeroVector).x;
			fVar33 = (pUVar7.zeroVector).y;
			fVar29 = (pUVar7.zeroVector).z;
		}
		UVar38 = UnityEngine_RaycastHit.get_point(__this_00);
		pUVar5 = UnityEngine_Component.get_transform(this);
		if (pUVar5 != null) {
			fVar25 = ABS(fVar31 * fVar23) + ABS(fVar28 * fVar27) + ABS(fVar30 * fVar25) + 0.01;
			UVar39 = UnityEngine_Transform.get_position(pUVar5);
			value.x = (((fVar23 * fVar25 + UVar38.x) - fVar32) - fVar26) + UVar39.x;
			value.y = (((fVar27 * fVar25 + UVar38.y) - fVar33) - fVar14) + UVar39.y;
			value.z = (((fVar30 * fVar25 + UVar38.z) - fVar29) - fVar34) + UVar39.z;
			UnityEngine_Transform.set_position(pUVar5,value);
			pUVar10 = this.body;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if ((pUVar5 != null) && (UVar38 = UnityEngine_Transform.get_position(pUVar5), pUVar10 != null)) {
				uVar15 = UVar37._0_8_;
				UnityEngine_Rigidbody.set_position(pUVar10,UVar38);
				if (fStack_110 < 0.0) {
					fVar30 = (float)((ulong)uStack_130 >> 0x20);
					uVar15 = CONCAT44((fVar16 - fVar30) * 0.55 + fVar30 * -0.2, (fVar13 - (float)uStack_130) * 0.55 + (float)uStack_130 * -0.2);
					fVar18 = (fVar18 - fVar21) * 0.55 - fVar21 * 0.2;
				}
				if (this.body != null) {
					UVar37.z = fVar18;
					UVar37.x = (float)(int)uVar15;
					UVar37.y = (float)(int)((ulong)uVar15 >> 0x20);
					UnityEngine_Rigidbody.set_velocity(this.body,UVar37);
					pUVar10 = this.body;
					if (pUVar10 != null) {
						UVar37 = UnityEngine_Rigidbody.get_angularVelocity(pUVar10);
						UVar38.x = UVar37.x * 0.5;
						UVar38.y = UVar37.y * 0.5;
						UVar38.z = UVar37.z * 0.5;
						UnityEngine_Rigidbody.set_angularVelocity(pUVar10,UVar38);
						item = this.item;
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Interaction_ItemPlacement.Depenetrate(item,mask,method_00);
						if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Interaction_ItemWorldGuard.ImpactsResolved = Wardraft_Interaction_ItemWorldGuard.ImpactsResolved + 1;
						pSVar6 = UnityEngine_Object.get_name(this);
						pUVar11 =  UnityEngine_RaycastHit.get_collider(__this_00);
						if (pUVar11 != null) {
							arg1 = UnityEngine_Object.get_name(pUVar11);
							UVar37 = UnityEngine_RaycastHit.get_point(__this_00);
							UStack_b8.m_Center.z = UVar37.z;
							UStack_b8.m_Center.y = UVar37.y;
							UStack_b8.m_Center.x = UVar37.x;
							arg2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&UStack_b8);
							pSVar6 = System_String.Format("{0}: impact resolved on {1} at {2}",pSVar6,arg1, arg2);
							ppSVar9 = &Wardraft_Interaction_ItemWorldGuard.LastRescue;
							*ppSVar9 = pSVar6;
							func_0x026009b8(ppSVar9,pSVar6);
							return;
						}
					}
				}
			}
		}
		LAB_028753e8:
		ThrowNullReferenceException();
	}

	private bool PathCrossed(Vector3 a, Vector3 b, int mask, bool legacyTest)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		MethodInfo *method_00;
		int iVar2;
		UnityEngine_Vector3_array *pUVar3;
		uint uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o start;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o end;
		UnityEngine_Vector3_o b_00;
		UnityEngine_RaycastHit_o UStack_d0;

		method_00 = (ulong)legacyTest;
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
		iVar2 = this.pathCount;
		if (-1 < iVar2) {
			uVar4 = 0;
			fVar5 = a.x;
			fVar6 = a.y;
			fVar7 = a.z;
			do {
				fVar9 = b.z;
				fVar10 = b.y;
				fVar8 = b.x;
				if ((int)uVar4 < iVar2) {
					pUVar3 = this.path;
					if (pUVar3 == null) goto LAB_02875684;
					fVar8 = pUVar3[(int)uVar4].x;
					fVar10 = pUVar3[(int)uVar4].y;
					fVar9 = pUVar3[(int)uVar4].z;
				}
				if (1e-08 < (fVar9 - fVar7) * (fVar9 - fVar7) + (fVar10 - fVar6) * (fVar10 - fVar6) + (fVar8 - fVar5) * (fVar8 - fVar5)) {
					if (legacyTest) {
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x1;
						start.y = fVar6;
						start.x = fVar5;
						start.z = fVar7;
						end.y = fVar10;
						end.x = fVar8;
						end.z = fVar9;
						bVar1 = UnityEngine_Physics.Linecast(start,end,&UStack_d0,mask,1);
						if (bVar1) {
							__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
							if (__this_00 == null) {
		LAB_02875684:
								ThrowNullReferenceException();
							}
							__this_01 = UnityEngine_Component.get_transform(__this_00);
							parent = UnityEngine_Component.get_transform(this);
							if (__this_01 == null) goto LAB_02875684;
							method_00 = 0x0;
							bVar1 = UnityEngine_Transform.IsChildOf(__this_01,parent);
							if (!bVar1) {
								UVar11 = UnityEngine_RaycastHit.get_point(&UStack_d0);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar5 = fVar8 - UVar11.x;
								fVar6 = fVar10 - UVar11.y;
								fVar7 = fVar9 - UVar11.z;
								if (0.06 < SQRT(fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6)) {
									*(undefined8 *)&(this.entry).m_UV.y = UStack_d0._36_8_;
									(this.entry).m_Distance = UStack_d0.m_Distance;
									(this.entry).m_UV.x = UStack_d0.m_UV.x;
									(this.entry).m_FaceID = UStack_d0.m_FaceID;
									(this.entry).m_Distance = UStack_d0.m_Distance;
									(this.entry).m_Normal.y = UStack_d0.m_Normal.y;
									(this.entry).m_Normal.z = UStack_d0.m_Normal.z;
									*(undefined8 *)&(this.entry).m_Point.z = UStack_d0._8_8_;
									(this.entry).m_Point.x = UStack_d0.m_Point.x;
									(this.entry).m_Point.y = UStack_d0.m_Point.y;
									return true;
								}
							}
						}
					}
					else {
						UVar11.y = fVar6;
						UVar11.x = fVar5;
						UVar11.z = fVar7;
						b_00.y = fVar10;
						b_00.x = fVar8;
						b_00.z = fVar9;
						bVar1 = Wardraft_Interaction_ItemWorldGuard.CrossedClosedSurface(this,UVar11,b_00,mask,method_00);
						if (bVar1) {
							return true;
						}
					}
				}
				iVar2 = this.pathCount;
				uVar4 = uVar4 + 1;
				fVar5 = fVar8;
				fVar6 = fVar10;
				fVar7 = fVar9;
			} while ((int)uVar4 <= iVar2);
		}
		return false;
	}

	public void Check()
	{
		int mask;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;

		if (this.hasValid == false) {
			Wardraft_Interaction_ItemWorldGuard.MarkValid(this,method);
		}
		method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		mask = Wardraft_Interaction_ItemPlacement.get_WorldMask(method_00);
		if (this.legacy == false) {
			Wardraft_Interaction_ItemWorldGuard.CheckNow(this,mask,in_x2);
		}
		else {
			Wardraft_Interaction_ItemWorldGuard.LegacyCheck(this,mask,in_x2);
		}
		this.pathCount = 0;
		return;
	}

	private void CheckNow(int mask)
	{
		bool bVar1;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		System_String_o *pSVar2;
		Il2CppObject *pIVar3;
		System_String_o **ppSVar4;
		UnityEngine_Transform_o *pUVar5;
		System_String_o *arg1;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		UnityEngine_Rigidbody_o *pUVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o UVar12;
		float fStack_70;
		float fStack_6c;
		float fStack_68;

		if (this.body == null) goto LAB_02876360;
		UVar10 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
		fVar9 = UVar10.y;
		if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		arg1 = "under the ground";
		if (fVar9 < Wardraft_Interaction_ItemWorldGuard.KillY) {
		joined_r0x028762f0:
			if (arg1 == null) {
		LAB_028762f4:
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 != null) {
					UVar11 = UnityEngine_Transform.get_position(pUVar5);
					(this.lastValid).x = UVar11.x;
					(this.lastValid).y = UVar11.y;
					(this.lastValid).z = UVar11.z;
					pUVar5 = UnityEngine_Component.get_transform(this);
					if (pUVar5 != null) {
						UVar12 = UnityEngine_Transform.get_rotation(pUVar5);
						(this.lastValidRotation).y = UVar12.y;
						(this.lastValidRotation).z = UVar12.z;
						(this.lastValidRotation).w = UVar12.w;
						(this.lastCheckedCom).x = UVar10.x;
						(this.lastCheckedCom).y = fVar9;
						(this.lastCheckedCom).z = UVar10.z;
						(this.lastValidRotation).x = UVar12.x;
						return;
					}
				}
				goto LAB_02876360;
			}
			this.deepBefore = false;
			pSVar2 = UnityEngine_Object.get_name(this);
			fStack_70 = UVar10.x;
			fStack_6c = fVar9;
			fStack_68 = UVar10.z;
			pIVar3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_70);
			pSVar2 = System_String.Format("{0}: {1} at {2}",pSVar2,arg1,pIVar3);
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_ItemWorldGuard_TypeInfo);
			}
			ppSVar4 = &Wardraft_Interaction_ItemWorldGuard.LastRescue;
			*ppSVar4 = pSVar2;
			func_0x026009b8(ppSVar4,pSVar2);
			pUVar6 = this.body;
			if (pUVar6 == null) goto LAB_02876360;
			UnityEngine_Rigidbody.set_velocity(pUVar6,UnityEngine_Vector3.zeroVector);
			pUVar6 = this.body;
			if (pUVar6 == null) goto LAB_02876360;
			UnityEngine_Rigidbody.set_angularVelocity(pUVar6,UnityEngine_Vector3.zeroVector);
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02876360;
			UnityEngine_Transform.SetPositionAndRotation(pUVar5,this.lastValid,this.lastValidRotation);
			if (this.body == null) goto LAB_02876360;
			UnityEngine_Rigidbody.set_position(this.body,this.lastValid);
			if (this.body == null) goto LAB_02876360;
			UnityEngine_Rigidbody.set_rotation(this.body,this.lastValidRotation);
			pWVar7 = this.item;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Interaction_ItemPlacement.Depenetrate(pWVar7,mask,arg1);
			Wardraft_Interaction_ItemWorldGuard.Rescues = Wardraft_Interaction_ItemWorldGuard.Rescues + 1;
			pUVar6 = this.body;
		}
		else {
			method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Interaction_ItemPlacement.BelowGround(UVar10,0.1,method_00);
			arg1 = "under the ground";
			if (bVar1) goto joined_r0x028762f0;
			method_01 = 0x0;
			bVar1 = Wardraft_Interaction_ItemWorldGuard.PathCrossed(this,this.lastCheckedCom,UVar10,mask,false,in_x3);
			if (!bVar1) {
				pWVar7 = this.item;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar8 = Wardraft_Interaction_ItemPlacement.MaxPenetration(pWVar7,mask,method_01);
				if (0.03 < fVar8) {
					if (this.deepBefore == false) {
						arg1 = 0x0;
					}
					else {
						fStack_70 = fVar8 * 100.0;
						pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_70);
						arg1 = System_String.Format("stuck inside the world ({0:F1} cm)",pIVar3);
					}
					this.deepBefore = true;
					goto joined_r0x028762f0;
				}
				this.deepBefore = false;
				goto LAB_028762f4;
			}
			Wardraft_Interaction_ItemWorldGuard.ResolveImpact(this,mask,false,in_x3);
			this.deepBefore = false;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02876360;
			UVar10 = UnityEngine_Transform.get_position(pUVar5);
			(this.lastValid).x = UVar10.x;
			(this.lastValid).y = UVar10.y;
			(this.lastValid).z = UVar10.z;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02876360;
			UVar12 = UnityEngine_Transform.get_rotation(pUVar5);
			pUVar6 = this.body;
			(this.lastValidRotation).x = UVar12.x;
			(this.lastValidRotation).y = UVar12.y;
			(this.lastValidRotation).z = UVar12.z;
			(this.lastValidRotation).w = UVar12.w;
		}
		if (pUVar6 != null) {
			UVar10 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar6);
			(this.lastCheckedCom).x = UVar10.x;
			(this.lastCheckedCom).y = UVar10.y;
			(this.lastCheckedCom).z = UVar10.z;
			return;
		}
		LAB_02876360:
		ThrowNullReferenceException();
	}

	private bool CrossedClosedSurface(Vector3 a, Vector3 b, int mask)
	{
		undefined8 *puVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Collider_o *pUVar4;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		UnityEngine_Object_o *pUVar7;
		ulong uVar8;
		long lVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float maxDistance;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_RaycastHit_o UStack_100;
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
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		fVar15 = b.x - a.x;
		fVar13 = b.y - a.y;
		fVar14 = b.z - a.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		maxDistance = SQRT(fVar14 * fVar14 + fVar15 * fVar15 + fVar13 * fVar13);
		if (0.0001 <= maxDistance) {
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar16.y = fVar13 / maxDistance;
			UVar16.x = fVar15 / maxDistance;
			UVar16.z = fVar14 / maxDistance;
			bVar2 = UnityEngine_Physics.Raycast(a,UVar16,&UStack_d0,maxDistance,mask,1);
			if (bVar2) {
				pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
				if (pUVar4 != null) {
					__this_00 = UnityEngine_Component.get_transform(pUVar4);
					parent = UnityEngine_Component.get_transform(this);
					if (__this_00 != null) {
						bVar2 = UnityEngine_Transform.IsChildOf(__this_00,parent);
						if (bVar2) {
							return false;
						}
						pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
						if (pUVar4 != null) {
							if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (pUVar4.klass._2).naturalAligment) && ((pUVar4.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) {
								return false;
							}
						}
						*(undefined8 *)&(this.entry).m_UV.y = UStack_d0._36_8_;
						(this.entry).m_Distance = UStack_d0.m_Distance;
						(this.entry).m_UV.x = UStack_d0.m_UV.x;
						(this.entry).m_FaceID = UStack_d0.m_FaceID;
						(this.entry).m_Distance = UStack_d0.m_Distance;
						(this.entry).m_Normal.y = UStack_d0.m_Normal.y;
						(this.entry).m_Normal.z = UStack_d0.m_Normal.z;
						*(undefined8 *)&(this.entry).m_Point.z = UStack_d0._8_8_;
						(this.entry).m_Point.x = UStack_d0.m_Point.x;
						(this.entry).m_Point.y = UStack_d0.m_Point.y;
						if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar6 = Wardraft_Interaction_ItemWorldGuard.pointHits;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						uVar3 = UnityEngine_Physics.OverlapSphereNonAlloc(b,0.001,pUVar6,mask,1);
						if (0 < (int)uVar3) {
							uVar8 = 0;
							lVar9 = 0x20;
							do {
								if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar6 = Wardraft_Interaction_ItemWorldGuard.pointHits;
								if (pUVar6 == null) goto LAB_02875b80;
								if ((uint)pUVar6.Length <= uVar8) {
		LAB_02875b84:
									ThrowIndexOutOfRangeException();
								}
								pUVar7 = *(UnityEngine_Object_o **)((long)pUVar6.m_Items + lVar9 + -0x20);
								pUVar5 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Equality(pUVar7,pUVar5);
								pUVar6 = Wardraft_Interaction_ItemWorldGuard.pointHits;
								if (pUVar6 == null) goto LAB_02875b80;
								if ((uint)pUVar6.Length <= uVar8) goto LAB_02875b84;
								puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar9 + -0x20);
								*puVar1 = 0;
								func_0x026009b8(puVar1,0);
								if (bVar2) {
									UVar16 = UnityEngine_RaycastHit.get_point(&UStack_d0);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar10 = b.x - UVar16.x;
									fVar11 = b.y - UVar16.y;
									fVar12 = b.z - UVar16.z;
									if (0.06 < SQRT(fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11)) {
										return true;
									}
								}
								uVar8 = uVar8 + 1;
								lVar9 = lVar9 + 8;
							} while (uVar3 != uVar8);
						}
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar17.y = -fVar13 / maxDistance;
						UVar17.x = -fVar15 / maxDistance;
						UVar17.z = -fVar14 / maxDistance;
						bVar2 = UnityEngine_Physics.Raycast(b,UVar17,&UStack_100,maxDistance,mask,1);
						if (!bVar2) {
							return false;
						}
						pUVar5 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
						pUVar7 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar5,pUVar7);
						if (!bVar2) {
							return false;
						}
						UVar16 = UnityEngine_RaycastHit.get_normal(&UStack_100);
						UVar17 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
						if (-0.5 <= UVar16.z * UVar17.z + UVar16.x * UVar17.x + UVar16.y * UVar17.y) {
							return false;
						}
						return true;
					}
				}
		LAB_02875b80:
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private void LegacyCheck(int mask)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		MethodInfo *in_x3;
		UnityEngine_Rigidbody_o *pUVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o UVar12;

		if (this.legacyHasChecked == false) {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_02875f08;
			UVar11 = UnityEngine_Transform.get_position(pUVar2);
			(this.legacyLastChecked).x = UVar11.x;
			(this.legacyLastChecked).y = UVar11.y;
			(this.legacyLastChecked).z = UVar11.z;
			this.legacyHasChecked = true;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 == null) goto LAB_02875f08;
		UVar11 = UnityEngine_Transform.get_position(pUVar2);
		fVar7 = UVar11.z;
		fVar6 = UVar11.y;
		fVar5 = UVar11.x;
		if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Interaction_ItemWorldGuard.KillY <= fVar6) {
			method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Interaction_ItemPlacement.BelowGround(UVar11,0.05,method_00);
			if (!bVar1) {
				fVar8 = fVar5 - (this.legacyLastChecked).x;
				fVar9 = fVar6 - (this.legacyLastChecked).y;
				fVar10 = fVar7 - (this.legacyLastChecked).z;
				if (fVar8 * fVar8 + fVar9 * fVar9 + fVar10 * fVar10 <= 1e-06) {
		LAB_02875e68:
					pWVar4 = this.item;
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Interaction_ItemPlacement.IsInsideWorld(pWVar4,mask,method);
					if (bVar1) {
						pWVar4 = this.item;
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Interaction_ItemPlacement.Depenetrate(pWVar4,mask,method);
						bVar1 = Wardraft_Interaction_ItemPlacement.IsInsideWorld(this.item,mask,method);
						if (bVar1) goto LAB_02875c88;
					}
					(this.legacyLastChecked).x = fVar5;
					(this.legacyLastChecked).y = fVar6;
					(this.legacyLastChecked).z = fVar7;
					(this.lastValid).x = fVar5;
					(this.lastValid).y = fVar6;
					(this.lastValid).z = fVar7;
				}
				else {
					method = 0x1;
					bVar1 = Wardraft_Interaction_ItemWorldGuard.PathCrossed(this,this.legacyLastChecked,UVar11,mask,true,in_x3);
					if (!bVar1) goto LAB_02875e68;
					Wardraft_Interaction_ItemWorldGuard.ResolveImpact(this,mask,true,in_x3);
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 == null) goto LAB_02875f08;
					UVar11 = UnityEngine_Transform.get_position(pUVar2);
					(this.legacyLastChecked).x = UVar11.x;
					(this.legacyLastChecked).y = UVar11.y;
					(this.legacyLastChecked).z = UVar11.z;
					(this.lastValid).x = UVar11.x;
					(this.lastValid).y = UVar11.y;
					(this.lastValid).z = UVar11.z;
				}
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar12 = UnityEngine_Transform.get_rotation(pUVar2);
					(this.lastValidRotation).x = UVar12.x;
					(this.lastValidRotation).y = UVar12.y;
					(this.lastValidRotation).z = UVar12.z;
					(this.lastValidRotation).w = UVar12.w;
					return;
				}
				goto LAB_02875f08;
			}
		}
		LAB_02875c88:
		pUVar3 = this.body;
		if (pUVar3 != null) {
			UnityEngine_Rigidbody.set_velocity(pUVar3,UnityEngine_Vector3.zeroVector);
			pUVar3 = this.body;
			if (pUVar3 != null) {
				UnityEngine_Rigidbody.set_angularVelocity(pUVar3,UnityEngine_Vector3.zeroVector);
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UnityEngine_Transform.SetPositionAndRotation(pUVar2,this.lastValid,this.lastValidRotation);
					if (this.body != null) {
						UnityEngine_Rigidbody.set_position(this.body,this.lastValid);
						if (this.body != null) {
							UnityEngine_Rigidbody.set_rotation(this.body,this.lastValidRotation);
							pWVar4 = this.item;
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Interaction_ItemPlacement.Depenetrate(pWVar4,mask,method);
							if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Interaction_ItemWorldGuard.Rescues = Wardraft_Interaction_ItemWorldGuard.Rescues + 1;
							pUVar2 = UnityEngine_Component.get_transform(this);
							if (pUVar2 != null) {
								UVar11 = UnityEngine_Transform.get_position(pUVar2);
								(this.legacyLastChecked).x = UVar11.x;
								(this.legacyLastChecked).y = UVar11.y;
								(this.legacyLastChecked).z = UVar11.z;
								return;
							}
						}
					}
				}
			}
		}
		LAB_02875f08:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_array *pUVar4;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar5;

		pUVar5 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar5.identityQuaternion).w;
		fVar2 = (pUVar5.identityQuaternion).x;
		fVar3 = (pUVar5.identityQuaternion).y;
		(this.lastValidRotation).z = (pUVar5.identityQuaternion).z;
		(this.lastValidRotation).w = fVar1;
		(this.lastValidRotation).x = fVar2;
		(this.lastValidRotation).y = fVar3;
		pUVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x18);
		this.path = pUVar4;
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
		UnityEngine_Collider_array *pUVar4;
		UnityEngine_Collider_array **ppUVar5;

		Wardraft_Interaction_ItemWorldGuard.KillY = -50.0;
		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,8);
		ppUVar5 = &Wardraft_Interaction_ItemWorldGuard.pointHits;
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

