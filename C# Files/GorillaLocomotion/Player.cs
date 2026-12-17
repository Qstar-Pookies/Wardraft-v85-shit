// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: GorillaLocomotion
[DefaultExecutionOrder(-5)]
public class Player : MonoBehaviour // TypeDefIndex: 86
{
	// Fields
	private static Player _instance; // 0x0
	public SphereCollider headCollider; // 0x20
	public CapsuleCollider bodyCollider; // 0x28
	public Transform leftHandFollower; // 0x30
	public Transform rightHandFollower; // 0x38
	public Transform rightHandTransform; // 0x40
	public Transform leftHandTransform; // 0x48
	private Vector3 lastLeftHandPosition; // 0x50
	private Vector3 lastRightHandPosition; // 0x5C
	private Vector3 lastHeadPosition; // 0x68
	private Rigidbody playerRigidBody; // 0x78
	public int velocityHistorySize; // 0x80
	public float maxArmLength; // 0x84
	public float unStickDistance; // 0x88
	public float velocityLimit; // 0x8C
	public float maxJumpSpeed; // 0x90
	public float jumpMultiplier; // 0x94
	public float minimumRaycastDistance; // 0x98
	public float defaultSlideFactor; // 0x9C
	public float defaultPrecision; // 0xA0
	private Vector3[] velocityHistory; // 0xA8
	private int velocityIndex; // 0xB0
	private Vector3 currentVelocity; // 0xB4
	private Vector3 denormalizedVelocityAverage; // 0xC0
	private bool jumpHandIsLeft; // 0xCC
	private Vector3 lastPosition; // 0xD0
	public Vector3 rightHandOffset; // 0xDC
	public Vector3 leftHandOffset; // 0xE8
	public LayerMask locomotionEnabledLayers; // 0xF4
	public bool wasLeftHandTouching; // 0xF8
	public bool wasRightHandTouching; // 0xF9
	public bool disableMovement; // 0xFA
	[Tooltip("WARDRAFT: a touching hand with geometry between it and its controller frees itself (passes back to the controller) once they are this far apart (m). Stock unStickDistance still applies to every other case.")]
	public float wrongSideUnStickDistance; // 0xFC
	public Nullable<Vector3> leftGripAnchor; // 0x100
	public Nullable<Vector3> rightGripAnchor; // 0x110

	// Properties
	public static Player Instance { get; }
	public Vector3 LeftHandSpherePosition { get; }
	public Vector3 RightHandSpherePosition { get; }
	public float HandRadius { get; }

	// Methods

	public static Player get_Instance()
	{
		return GorillaLocomotion_Player._instance;
	}

	private void Awake()
	{
		bool bVar1;
		UnityEngine_Object_o *obj;
		UnityEngine_Rigidbody_o *pUVar2;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Component_o *__this_00;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *pGVar5;
		UnityEngine_Vector3_o UVar6;

		pGVar5 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pGVar5,null);
		if (bVar1) {
			pGVar5 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pGVar5,this);
			if (bVar1) {
				obj =  UnityEngine_Component.get_gameObject(this);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(obj);
				goto LAB_026c3780;
			}
		}
		GorillaLocomotion_Player._instance = this;
		func_0x026009b8(GorillaLocomotion_Player_TypeInfo.static_fields,this);
		LAB_026c3780:
		pUVar2 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.playerRigidBody = pUVar2;
		func_0x026009b8();
		pUVar3 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,this.velocityHistorySize);
		this.velocityHistory = pUVar3;
		func_0x026009b8(&this.velocityHistory,pUVar3);
		if ((this.leftHandFollower != null) && (pUVar4 = UnityEngine_Component.get_transform(this.leftHandFollower), pUVar4 != null)) {
			UVar6 = UnityEngine_Transform.get_position(pUVar4);
			pUVar4 = this.rightHandFollower;
			(this.lastLeftHandPosition).x = UVar6.x;
			(this.lastLeftHandPosition).y = UVar6.y;
			(this.lastLeftHandPosition).z = UVar6.z;
			if ((pUVar4 != null) && (pUVar4 = UnityEngine_Component.get_transform(pUVar4), pUVar4 != null)) {
				UVar6 = UnityEngine_Transform.get_position(pUVar4);
				__this_00 = this.headCollider;
				(this.lastRightHandPosition).x = UVar6.x;
				(this.lastRightHandPosition).y = UVar6.y;
				(this.lastRightHandPosition).z = UVar6.z;
				if ((__this_00 != null) && (pUVar4 = UnityEngine_Component.get_transform(__this_00), pUVar4 != null)) {
					UVar6 = UnityEngine_Transform.get_position(pUVar4);
					(this.lastHeadPosition).x = UVar6.x;
					(this.lastHeadPosition).y = UVar6.y;
					(this.lastHeadPosition).z = UVar6.z;
					this.velocityIndex = 0;
					pUVar4 = UnityEngine_Component.get_transform(this);
					if (pUVar4 != null) {
						UVar6 = UnityEngine_Transform.get_position(pUVar4);
						(this.lastPosition).x = UVar6.x;
						(this.lastPosition).y = UVar6.y;
						(this.lastPosition).z = UVar6.z;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void InitializeValues()
	{
		UnityEngine_Rigidbody_o *pUVar1;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Vector3_o UVar4;

		pUVar1 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.playerRigidBody = pUVar1;
		func_0x026009b8();
		pUVar2 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,this.velocityHistorySize);
		this.velocityHistory = pUVar2;
		func_0x026009b8(&this.velocityHistory,pUVar2);
		if ((this.leftHandFollower != null) && (pUVar3 = UnityEngine_Component.get_transform(this.leftHandFollower), pUVar3 != null)) {
			UVar4 = UnityEngine_Transform.get_position(pUVar3);
			pUVar3 = this.rightHandFollower;
			(this.lastLeftHandPosition).x = UVar4.x;
			(this.lastLeftHandPosition).y = UVar4.y;
			(this.lastLeftHandPosition).z = UVar4.z;
			if ((pUVar3 != null) && (pUVar3 = UnityEngine_Component.get_transform(pUVar3), pUVar3 != null)) {
				UVar4 = UnityEngine_Transform.get_position(pUVar3);
				__this_00 = this.headCollider;
				(this.lastRightHandPosition).x = UVar4.x;
				(this.lastRightHandPosition).y = UVar4.y;
				(this.lastRightHandPosition).z = UVar4.z;
				if ((__this_00 != null) && (pUVar3 = UnityEngine_Component.get_transform(__this_00), pUVar3 != null)) {
					UVar4 = UnityEngine_Transform.get_position(pUVar3);
					(this.lastHeadPosition).x = UVar4.x;
					(this.lastHeadPosition).y = UVar4.y;
					(this.lastHeadPosition).z = UVar4.z;
					this.velocityIndex = 0;
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 != null) {
						UVar4 = UnityEngine_Transform.get_position(pUVar3);
						(this.lastPosition).x = UVar4.x;
						(this.lastPosition).y = UVar4.y;
						(this.lastPosition).z = UVar4.z;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Vector3 CurrentLeftHandPosition()
	{
		UnityEngine_Transform_o *pUVar1;
		System_Math_c *__this_00;
		GorillaLocomotion_Player_o *__this_01;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		UVar7 = GorillaLocomotion_Player.PositionWithOffset(this,this.leftHandTransform,this.leftHandOffset,in_x2);
		if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
			UVar8 = UnityEngine_Transform.get_position(pUVar1);
			fVar6 = UVar7.x - UVar8.x;
			fVar5 = UVar7.y - UVar8.y;
			fVar4 = UVar7.z - UVar8.z;
			__this_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				__this_00 = func_0x02600b6c();
			}
			if (SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5) < this.maxArmLength) {
				UVar7 = GorillaLocomotion_Player.PositionWithOffset(__this_00,this.leftHandTransform, this.leftHandOffset,in_x2);
				fVar6 = UVar7.z;
				fVar5 = UVar7.y;
				fVar4 = UVar7.x;
		LAB_026c3ae8:
				UVar7.y = fVar5;
				UVar7.x = fVar4;
				UVar7.z = fVar6;
				return UVar7;
			}
			if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
				UVar7 = UnityEngine_Transform.get_position(pUVar1);
				UVar8 = GorillaLocomotion_Player.PositionWithOffset(__this_01,this.leftHandTransform,this.leftHandOffset,in_x2);
				if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
					UVar9 = UnityEngine_Transform.get_position(pUVar1);
					fVar4 = UVar8.x - UVar9.x;
					fVar5 = UVar8.y - UVar9.y;
					fVar6 = UVar8.z - UVar9.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
					if (fVar3 <= 1e-05) {
						pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar4 = (pUVar2.zeroVector).x;
						fVar5 = (pUVar2.zeroVector).y;
						fVar6 = (pUVar2.zeroVector).z;
					}
					else {
						fVar4 = fVar4 / fVar3;
						fVar5 = fVar5 / fVar3;
						fVar6 = fVar6 / fVar3;
					}
					fVar3 = this.maxArmLength;
					fVar4 = UVar7.x + fVar4 * fVar3;
					fVar5 = UVar7.y + fVar5 * fVar3;
					fVar6 = UVar7.z + fVar6 * fVar3;
					goto LAB_026c3ae8;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Vector3 CurrentRightHandPosition()
	{
		UnityEngine_Transform_o *pUVar1;
		System_Math_c *__this_00;
		GorillaLocomotion_Player_o *__this_01;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		UVar7 = GorillaLocomotion_Player.PositionWithOffset(this,this.rightHandTransform,this.rightHandOffset,in_x2);
		if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
			UVar8 = UnityEngine_Transform.get_position(pUVar1);
			fVar6 = UVar7.x - UVar8.x;
			fVar5 = UVar7.y - UVar8.y;
			fVar4 = UVar7.z - UVar8.z;
			__this_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				__this_00 = func_0x02600b6c();
			}
			if (SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5) < this.maxArmLength) {
				UVar7 = GorillaLocomotion_Player.PositionWithOffset(__this_00,this.rightHandTransform, this.rightHandOffset,in_x2);
				fVar6 = UVar7.z;
				fVar5 = UVar7.y;
				fVar4 = UVar7.x;
		LAB_026c3db4:
				UVar7.y = fVar5;
				UVar7.x = fVar4;
				UVar7.z = fVar6;
				return UVar7;
			}
			if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
				UVar7 = UnityEngine_Transform.get_position(pUVar1);
				UVar8 = GorillaLocomotion_Player.PositionWithOffset(__this_01,this.rightHandTransform,this.rightHandOffset,in_x2);
				if ((this.headCollider != null) && (pUVar1 = UnityEngine_Component.get_transform(this.headCollider), pUVar1 != null)) {
					UVar9 = UnityEngine_Transform.get_position(pUVar1);
					fVar4 = UVar8.x - UVar9.x;
					fVar5 = UVar8.y - UVar9.y;
					fVar6 = UVar8.z - UVar9.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
					if (fVar3 <= 1e-05) {
						pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar4 = (pUVar2.zeroVector).x;
						fVar5 = (pUVar2.zeroVector).y;
						fVar6 = (pUVar2.zeroVector).z;
					}
					else {
						fVar4 = fVar4 / fVar3;
						fVar5 = fVar5 / fVar3;
						fVar6 = fVar6 / fVar3;
					}
					fVar3 = this.maxArmLength;
					fVar4 = UVar7.x + fVar4 * fVar3;
					fVar5 = UVar7.y + fVar5 * fVar3;
					fVar6 = UVar7.z + fVar6 * fVar3;
					goto LAB_026c3db4;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Vector3 PositionWithOffset(Transform transformToModify, Vector3 offsetVector)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Quaternion_o rotation;

		if (transformToModify != null) {
			UVar1 = UnityEngine_Transform.get_position(transformToModify);
			rotation = UnityEngine_Transform.get_rotation(transformToModify);
			UVar2 = UnityEngine_Quaternion.op_Multiply(rotation,offsetVector);
			UVar3.x = UVar1.x + UVar2.x;
			UVar3.y = UVar1.y + UVar2.y;
			UVar3.z = UVar1.z + UVar2.z;
			return UVar3;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Vector3_o *leftHand;
		UnityEngine_Vector3_o *rightHand;
		System_Nullable_Vector3__o *__this_00;
		System_Nullable_Vector3__o *__this_01;
		undefined1 auVar1 [12];
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_08;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *method_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *method_12;
		MethodInfo *method_13;
		MethodInfo *method_14;
		MethodInfo *extraout_x1_16;
		MethodInfo *pMVar9;
		MethodInfo *method_15;
		MethodInfo *method_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *method_17;
		MethodInfo *method_18;
		byte bVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Rigidbody_o *pUVar12;
		float *pfVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		float fVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		float fVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o movementVector;
		UnityEngine_Vector3_o movementVector_00;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o direction_00;
		UnityEngine_RaycastHit_o UStack_e0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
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
		pUVar12 = this.playerRigidBody;
		leftHand = &this.lastLeftHandPosition;
		rightHand = &this.lastRightHandPosition;
		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar18 = (pUVar11.zeroVector).x;
		fVar19 = (pUVar11.zeroVector).y;
		fVar25 = (pUVar11.zeroVector).z;
		if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = rightHand;
		Wardraft_Player_MovingSurface.BeforeLocomotion(this,pUVar12,leftHand,rightHand,&this.lastHeadPosition);
		if (this.bodyCollider == null) goto LAB_026c4f94;
		pUVar6 = UnityEngine_Component.get_transform(this.bodyCollider);
		if ((this.headCollider == null) || (pUVar7 = UnityEngine_Component.get_transform(this.headCollider), pUVar7 == null)) goto LAB_026c4f94;
		UVar34 = UnityEngine_Transform.get_eulerAngles(pUVar7);
		if (pUVar6 == null) goto LAB_026c4f94;
		auVar1._4_8_ = 0;
		auVar1._0_4_ = UVar34.y;
		UnityEngine_Transform.set_eulerAngles(pUVar6,(UnityEngine_Vector3_o)(auVar1 << 0x20));
		UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_00);
		uVar20 = (this.lastLeftHandPosition).x;
		uVar23 = (this.lastLeftHandPosition).y;
		fVar26 = (this.lastLeftHandPosition).z;
		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar27 = (pUVar11.downVector).x;
		uVar30 = (pUVar11.downVector).y;
		fVar32 = (pUVar11.downVector).z;
		fVar14 = UnityEngine_Time.get_deltaTime();
		fVar15 = UnityEngine_Time.get_deltaTime();
		__this_00 = &this.leftGripAnchor;
		if ((this.leftGripAnchor).hasValue == false) {
			UVar35.x = (UVar34.x - (float)uVar20) + ((float)uVar27 + (float)uVar27) * 9.8 * fVar14 * fVar15;
			UVar35.z = (UVar34.z - fVar26) + fVar15 * fVar14 * (fVar32 + fVar32) * 9.8;
			UVar35.y = (UVar34.y - (float)uVar23) + ((float)uVar30 + (float)uVar30) * 9.8 * fVar14 * fVar15;
			bVar3 = GorillaLocomotion_Player.IterativeCollisionSphereCast(this,this.lastLeftHandPosition,this.minimumRaycastDistance,UVar35, this.defaultPrecision,&UStack_b0,true,pMVar9);
			if (bVar3) {
				if (this.wasLeftHandTouching == false) {
					fVar26 = UStack_b0.x;
					fVar14 = UStack_b0.y;
					fVar15 = UStack_b0.z;
				}
				else {
					fVar26 = (this.lastLeftHandPosition).x;
					fVar14 = (this.lastLeftHandPosition).y;
					fVar15 = (this.lastLeftHandPosition).z;
				}
				UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_02);
				pUVar12 = this.playerRigidBody;
				if (pUVar12 == null) goto LAB_026c4f94;
				fVar26 = fVar26 - UVar34.x;
				fVar14 = fVar14 - UVar34.y;
				fVar15 = fVar15 - UVar34.z;
				goto LAB_026c40fc;
			}
			bVar3 = false;
			pMVar8 = method_02;
			fVar14 = fVar19;
			fVar15 = fVar25;
			fVar26 = fVar18;
		}
		else {
			UVar34 = System_Nullable<Vector3>.get_Value(__this_00,Method_System_Nullable<Vector3>_get_Value__);
			UVar35 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_01);
			pUVar12 = this.playerRigidBody;
			if (pUVar12 == null) goto LAB_026c4f94;
			fVar26 = UVar34.x - UVar35.x;
			fVar14 = UVar34.y - UVar35.y;
			fVar15 = UVar34.z - UVar35.z;
		LAB_026c40fc:
			UnityEngine_Rigidbody.set_velocity(pUVar12,UnityEngine_Vector3.zeroVector);
			bVar3 = true;
			pMVar8 = extraout_x1_00;
		}
		UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,pMVar8);
		pfVar13 = &(this.lastRightHandPosition).z;
		fVar32 = *pfVar13;
		uVar21 = (this.lastRightHandPosition).x;
		uVar24 = (this.lastRightHandPosition).y;
		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar28 = (pUVar11.downVector).x;
		uVar31 = (pUVar11.downVector).y;
		fVar33 = (pUVar11.downVector).z;
		fVar16 = UnityEngine_Time.get_deltaTime();
		fVar17 = UnityEngine_Time.get_deltaTime();
		__this_01 = &this.rightGripAnchor;
		if ((this.rightGripAnchor).hasValue == false) {
			UVar36.x = (UVar34.x - (float)uVar21) + ((float)uVar28 + (float)uVar28) * 9.8 * fVar16 * fVar17;
			UVar36.z = (UVar34.z - fVar32) + fVar17 * fVar16 * (fVar33 + fVar33) * 9.8;
			UVar36.y = (UVar34.y - (float)uVar24) + ((float)uVar31 + (float)uVar31) * 9.8 * fVar16 * fVar17;
			bVar4 = GorillaLocomotion_Player.IterativeCollisionSphereCast(this,this.lastRightHandPosition,this.minimumRaycastDistance,UVar36, this.defaultPrecision,&UStack_b0,true,pMVar9);
			if (bVar4) {
				if (this.wasRightHandTouching == false) {
					pfVar13 = &UStack_b0.z;
					fVar18 = UStack_b0.x;
					fVar19 = UStack_b0.y;
				}
				else {
					fVar18 = (this.lastRightHandPosition).x;
					fVar19 = (this.lastRightHandPosition).y;
				}
				fVar25 = *pfVar13;
				UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_04);
				pUVar12 = this.playerRigidBody;
				if (pUVar12 == null) goto LAB_026c4f94;
				fVar18 = fVar18 - UVar34.x;
				fVar19 = fVar19 - UVar34.y;
				fVar25 = fVar25 - UVar34.z;
				goto LAB_026c42dc;
			}
			bVar4 = false;
			if (!bVar3) goto LAB_026c4300;
		LAB_026c4308:
			if ((!bVar4) && (this.wasRightHandTouching == false)) goto LAB_026c4338;
			fVar26 = (fVar26 + fVar18) * 0.5;
			fVar14 = (fVar14 + fVar19) * 0.5;
			fVar15 = (fVar15 + fVar25) * 0.5;
		}
		else {
			UVar34 = System_Nullable<Vector3>.get_Value(__this_01,Method_System_Nullable<Vector3>_get_Value__);
			UVar35 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_03);
			pUVar12 = this.playerRigidBody;
			if (pUVar12 == null) goto LAB_026c4f94;
			fVar18 = UVar34.x - UVar35.x;
			fVar19 = UVar34.y - UVar35.y;
			fVar25 = UVar34.z - UVar35.z;
		LAB_026c42dc:
			UnityEngine_Rigidbody.set_velocity(pUVar12,UnityEngine_Vector3.zeroVector);
			bVar4 = true;
			if (bVar3) goto LAB_026c4308;
		LAB_026c4300:
			if (this.wasLeftHandTouching != false) goto LAB_026c4308;
		LAB_026c4338:
			fVar14 = fVar14 + fVar19;
			fVar15 = fVar15 + fVar25;
			fVar26 = fVar26 + fVar18;
		}
		if (this.headCollider == null) goto LAB_026c4f94;
		UVar34 = this.lastHeadPosition;
		fVar18 = UnityEngine_SphereCollider.get_radius(this.headCollider);
		if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
		UVar35 = UnityEngine_Transform.get_position(pUVar6);
		UVar37.x = (fVar26 + UVar35.x) - (this.lastHeadPosition).x;
		UVar37.y = (fVar14 + UVar35.y) - (this.lastHeadPosition).y;
		UVar37.z = (fVar15 + UVar35.z) - (this.lastHeadPosition).z;
		bVar2 = GorillaLocomotion_Player.IterativeCollisionSphereCast(this,UVar34,fVar18,UVar37,this.defaultPrecision,&UStack_b0,false,pMVar9);
		fVar18 = UStack_b0.z;
		if (bVar2) {
			if (this.headCollider == null) goto LAB_026c4f94;
			fVar26 = UStack_b0.x;
			fVar14 = UStack_b0.y;
			fVar19 = (this.lastHeadPosition).x;
			fVar25 = (this.lastHeadPosition).y;
			fVar15 = (this.lastHeadPosition).z;
			UVar34 = this.lastHeadPosition;
			pUVar6 = UnityEngine_Component.get_transform(this.headCollider);
			if (pUVar6 == null) goto LAB_026c4f94;
			UVar35 = UnityEngine_Transform.get_position(pUVar6);
			if (this.headCollider == null) goto LAB_026c4f94;
			fVar32 = (this.lastHeadPosition).x;
			fVar16 = (this.lastHeadPosition).y;
			fVar17 = (this.lastHeadPosition).z;
			pUVar6 = UnityEngine_Component.get_transform(this.headCollider);
			if (pUVar6 == null) goto LAB_026c4f94;
			UVar36 = UnityEngine_Transform.get_position(pUVar6);
			fVar33 = (this.lastHeadPosition).x;
			fVar29 = (this.lastHeadPosition).y;
			fVar22 = (this.lastHeadPosition).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this.headCollider == null) goto LAB_026c4f94;
			fVar26 = fVar26 - fVar19;
			fVar14 = fVar14 - fVar25;
			fVar15 = fVar18 - fVar15;
			fVar18 = fVar26 + (UVar36.x - fVar33);
			fVar25 = fVar14 + (UVar36.y - fVar29);
			fVar33 = fVar15 + (UVar36.z - fVar22);
			fVar19 = UnityEngine_SphereCollider.get_radius(this.headCollider);
			fVar22 = this.defaultPrecision;
			iVar5 = UnityEngine_LayerMask.get_value(&this.locomotionEnabledLayers);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			UVar38.y = fVar14 + (UVar35.y - fVar16);
			UVar38.x = fVar26 + (UVar35.x - fVar32);
			UVar38.z = fVar15 + (UVar35.z - fVar17);
			bVar2 = UnityEngine_Physics.Raycast(UVar34,UVar38,&UStack_e0, SQRT(fVar18 * fVar18 + fVar25 * fVar25 + fVar33 * fVar33) + fVar19 * fVar22 * 0.999,iVar5);
			if (bVar2) {
				if (this.headCollider == null) goto LAB_026c4f94;
				fVar26 = (this.lastHeadPosition).x;
				fVar14 = (this.lastHeadPosition).y;
				fVar15 = (this.lastHeadPosition).z;
				pUVar6 = UnityEngine_Component.get_transform(this.headCollider);
				if (pUVar6 == null) goto LAB_026c4f94;
				UVar34 = UnityEngine_Transform.get_position(pUVar6);
				fVar26 = fVar26 - UVar34.x;
				fVar14 = fVar14 - UVar34.y;
				fVar15 = fVar15 - UVar34.z;
			}
		}
		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar18 = fVar26 - (pUVar11.zeroVector).x;
		fVar19 = fVar14 - (pUVar11.zeroVector).y;
		fVar25 = fVar15 - (pUVar11.zeroVector).z;
		if (9.9999994e-11 <= fVar25 * fVar25 + fVar18 * fVar18 + fVar19 * fVar19) {
			pUVar6 = UnityEngine_Component.get_transform(this);
			pUVar7 = UnityEngine_Component.get_transform(this);
			if (pUVar7 == null) goto LAB_026c4f94;
			UVar34 = UnityEngine_Transform.get_position(pUVar7);
			if (pUVar6 == null) goto LAB_026c4f94;
			value.z = fVar15 + UVar34.z;
			value.y = fVar14 + UVar34.y;
			value.x = fVar26 + UVar34.x;
			UnityEngine_Transform.set_position(pUVar6,value);
		}
		if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
		UVar34 = UnityEngine_Transform.get_position(pUVar6);
		(this.lastHeadPosition).x = UVar34.x;
		(this.lastHeadPosition).y = UVar34.y;
		(this.lastHeadPosition).z = UVar34.z;
		UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_05);
		if ((this.leftGripAnchor).hasValue == false) {
			movementVector.x = UVar34.x - (this.lastLeftHandPosition).x;
			movementVector.y = UVar34.y - (this.lastLeftHandPosition).y;
			movementVector.z = UVar34.z - (this.lastLeftHandPosition).z;
			if (bVar3) {
				if (!bVar4) {
		LAB_026c4724:
					bVar10 = this.wasRightHandTouching;
					goto LAB_026c4728;
				}
				bVar10 = 0;
			}
			else {
				bVar10 = this.wasLeftHandTouching;
				if ((bool)bVar10 != false && !bVar4) goto LAB_026c4724;
		LAB_026c4728:
				bVar10 = bVar10 ^ 1;
			}
			bVar2 = GorillaLocomotion_Player.IterativeCollisionSphereCast(this,this.lastLeftHandPosition,this.minimumRaycastDistance, movementVector,this.defaultPrecision,&UStack_b0,bVar10 != 0,pMVar9);
			if (bVar2) {
				bVar3 = true;
				(this.lastLeftHandPosition).z = UStack_b0.z;
				leftHand.x = UStack_b0.x;
				leftHand.y = UStack_b0.y;
				pMVar8 = method_06;
			}
			else {
				UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_06);
				(this.lastLeftHandPosition).x = UVar34.x;
				(this.lastLeftHandPosition).y = UVar34.y;
				(this.lastLeftHandPosition).z = UVar34.z;
				pMVar8 = extraout_x1_02;
			}
		}
		else {
			UVar34 = System_Nullable<Vector3>.get_Value(__this_00,Method_System_Nullable<Vector3>_get_Value__);
			(this.lastLeftHandPosition).x = UVar34.x;
			(this.lastLeftHandPosition).y = UVar34.y;
			(this.lastLeftHandPosition).z = UVar34.z;
			bVar3 = true;
			pMVar8 = extraout_x1_01;
		}
		UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,pMVar8);
		if ((this.rightGripAnchor).hasValue == false) {
			movementVector_00.x = UVar34.x - (this.lastRightHandPosition).x;
			movementVector_00.y = UVar34.y - (this.lastRightHandPosition).y;
			movementVector_00.z = UVar34.z - (this.lastRightHandPosition).z;
			if (bVar3) {
				if (!bVar4) {
		LAB_026c47e0:
					bVar10 = this.wasRightHandTouching;
					goto LAB_026c47e4;
				}
				bVar10 = 0;
			}
			else {
				bVar10 = this.wasLeftHandTouching;
				if ((bool)bVar10 != false && !bVar4) goto LAB_026c47e0;
		LAB_026c47e4:
				bVar10 = bVar10 ^ 1;
			}
			bVar2 = GorillaLocomotion_Player.IterativeCollisionSphereCast(this,this.lastRightHandPosition,this.minimumRaycastDistance, movementVector_00,this.defaultPrecision,&UStack_b0,bVar10 != 0,pMVar9);
			if (bVar2) {
				(this.lastRightHandPosition).z = UStack_b0.z;
				rightHand.x = UStack_b0.x;
				rightHand.y = UStack_b0.y;
				pMVar9 = method_07;
				goto LAB_026c4810;
			}
			UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_07);
			(this.lastRightHandPosition).x = UVar34.x;
			(this.lastRightHandPosition).y = UVar34.y;
			(this.lastRightHandPosition).z = UVar34.z;
			GorillaLocomotion_Player.StoreVelocities(this,method_08);
			pMVar9 = extraout_x1_07;
			if ((bool)(bVar4 | bVar3)) goto LAB_026c481c;
			bVar4 = false;
		}
		else {
			UVar34 = System_Nullable<Vector3>.get_Value(__this_01,Method_System_Nullable<Vector3>_get_Value__);
			(this.lastRightHandPosition).x = UVar34.x;
			(this.lastRightHandPosition).y = UVar34.y;
			(this.lastRightHandPosition).z = UVar34.z;
			pMVar9 = extraout_x1_03;
		LAB_026c4810:
			GorillaLocomotion_Player.StoreVelocities(this,pMVar9);
			bVar4 = true;
			pMVar9 = extraout_x1_04;
		LAB_026c481c:
			if (this.disableMovement == false) {
				fVar25 = (this.denormalizedVelocityAverage).x;
				fVar19 = (this.denormalizedVelocityAverage).y;
				fVar18 = (this.denormalizedVelocityAverage).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_06;
				}
				if (this.velocityLimit < SQRT(fVar25 * fVar25 + fVar19 * fVar19 + fVar18 * fVar18)) {
					fVar25 = (this.denormalizedVelocityAverage).x;
					fVar19 = (this.denormalizedVelocityAverage).y;
					fVar18 = (this.denormalizedVelocityAverage).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar26 = this.jumpMultiplier;
					pUVar12 = this.playerRigidBody;
					if (SQRT(fVar25 * fVar25 + fVar19 * fVar19 + fVar18 * fVar18) * fVar26 <= this.maxJumpSpeed) {
						if (pUVar12 == null) goto LAB_026c4f94;
						fVar19 = fVar26 * (this.denormalizedVelocityAverage).z;
						fVar18 = fVar26 * (this.denormalizedVelocityAverage).y;
						fVar26 = fVar26 * (this.denormalizedVelocityAverage).x;
					}
					else {
						fVar26 = (this.denormalizedVelocityAverage).x;
						fVar18 = (this.denormalizedVelocityAverage).y;
						fVar19 = (this.denormalizedVelocityAverage).z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar25 = SQRT(fVar19 * fVar19 + fVar26 * fVar26 + fVar18 * fVar18);
						if (fVar25 <= 1e-05) {
							pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar26 = (pUVar11.zeroVector).x;
							fVar18 = (pUVar11.zeroVector).y;
							fVar19 = (pUVar11.zeroVector).z;
						}
						else {
							fVar26 = fVar26 / fVar25;
							fVar18 = fVar18 / fVar25;
							fVar19 = fVar19 / fVar25;
						}
						if (pUVar12 == null) goto LAB_026c4f94;
						fVar25 = this.maxJumpSpeed;
						fVar19 = fVar19 * fVar25;
						fVar18 = fVar18 * fVar25;
						fVar26 = fVar26 * fVar25;
					}
					UVar34.y = fVar18;
					UVar34.x = fVar26;
					UVar34.z = fVar19;
					UnityEngine_Rigidbody.set_velocity(pUVar12,UVar34);
					pMVar9 = extraout_x1_08;
				}
			}
		}
		if (bVar3 && __this_00.hasValue == false) {
			UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,pMVar9);
			fVar25 = (this.lastLeftHandPosition).x;
			fVar19 = (this.lastLeftHandPosition).y;
			fVar18 = (this.lastLeftHandPosition).z;
			pMVar9 = extraout_x1_09;
			fVar25 = UVar34.x - fVar25;
			fVar19 = UVar34.y - fVar19;
			fVar18 = UVar34.z - fVar18;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar9 = extraout_x1_11;
			}
			if (this.unStickDistance < SQRT(fVar25 * fVar25 + fVar19 * fVar19 + fVar18 * fVar18)) {
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar34 = UnityEngine_Transform.get_position(pUVar6);
				fVar19 = this.minimumRaycastDistance;
				fVar18 = this.defaultPrecision;
				UVar35 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_09);
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar36 = UnityEngine_Transform.get_position(pUVar6);
				UVar37 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_10);
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar38 = UnityEngine_Transform.get_position(pUVar6);
				fVar14 = UVar37.x - UVar38.x;
				fVar26 = UVar37.y - UVar38.y;
				fVar25 = UVar37.z - UVar38.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar15 = this.minimumRaycastDistance;
				iVar5 = UnityEngine_LayerMask.get_value(&this.locomotionEnabledLayers);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				direction.y = UVar35.y - UVar36.y;
				direction.x = UVar35.x - UVar36.x;
				direction.z = UVar35.z - UVar36.z;
				bVar3 = UnityEngine_Physics.SphereCast(UVar34,fVar19 * fVar18,direction,&UStack_e0, SQRT(fVar25 * fVar25 + fVar14 * fVar14 + fVar26 * fVar26) - fVar15,iVar5);
				pMVar9 = method_11;
				if (!bVar3) {
					UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_11);
					bVar3 = false;
					(this.lastLeftHandPosition).x = UVar34.x;
					(this.lastLeftHandPosition).y = UVar34.y;
					(this.lastLeftHandPosition).z = UVar34.z;
					pMVar9 = extraout_x1_12;
					goto LAB_026c4c24;
				}
			}
			bVar3 = true;
		}
		LAB_026c4c24:
		if (bVar4 && __this_01.hasValue == false) {
			UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,pMVar9);
			fVar25 = (this.lastRightHandPosition).x;
			fVar19 = (this.lastRightHandPosition).y;
			fVar18 = (this.lastRightHandPosition).z;
			pMVar9 = extraout_x1_13;
			fVar25 = UVar34.x - fVar25;
			fVar19 = UVar34.y - fVar19;
			fVar18 = UVar34.z - fVar18;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar9 = extraout_x1_15;
			}
			if (this.unStickDistance < SQRT(fVar25 * fVar25 + fVar19 * fVar19 + fVar18 * fVar18)) {
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar34 = UnityEngine_Transform.get_position(pUVar6);
				fVar19 = this.minimumRaycastDistance;
				fVar18 = this.defaultPrecision;
				UVar35 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_12);
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar36 = UnityEngine_Transform.get_position(pUVar6);
				UVar37 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_13);
				if ((this.headCollider == null) || (pUVar6 = UnityEngine_Component.get_transform(this.headCollider), pUVar6 == null)) goto LAB_026c4f94;
				UVar38 = UnityEngine_Transform.get_position(pUVar6);
				fVar14 = UVar37.x - UVar38.x;
				fVar26 = UVar37.y - UVar38.y;
				fVar25 = UVar37.z - UVar38.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar15 = this.minimumRaycastDistance;
				iVar5 = UnityEngine_LayerMask.get_value(&this.locomotionEnabledLayers);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				direction_00.y = UVar35.y - UVar36.y;
				direction_00.x = UVar35.x - UVar36.x;
				direction_00.z = UVar35.z - UVar36.z;
				bVar4 = UnityEngine_Physics.SphereCast(UVar34,fVar19 * fVar18,direction_00,&UStack_e0, SQRT(fVar25 * fVar25 + fVar14 * fVar14 + fVar26 * fVar26) - fVar15,iVar5);
				pMVar9 = method_14;
				if (!bVar4) {
					UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_14);
					bVar4 = false;
					(this.lastRightHandPosition).x = UVar34.x;
					(this.lastRightHandPosition).y = UVar34.y;
					(this.lastRightHandPosition).z = UVar34.z;
					pMVar9 = extraout_x1_16;
					goto LAB_026c4e5c;
				}
			}
			bVar4 = true;
		}
		LAB_026c4e5c:
		if (bVar3 && __this_00.hasValue == false) {
			UVar34 = this.lastLeftHandPosition;
			UVar35 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,pMVar9);
			bVar3 = GorillaLocomotion_Player.HandOnWrongSide(this,UVar34,UVar35,method_15);
			if (bVar3) {
				UVar34 = GorillaLocomotion_Player.CurrentLeftHandPosition(this,method_16);
				bVar3 = false;
				(this.lastLeftHandPosition).x = UVar34.x;
				(this.lastLeftHandPosition).y = UVar34.y;
				(this.lastLeftHandPosition).z = UVar34.z;
				pMVar9 = extraout_x1_17;
			}
			else {
				bVar3 = true;
				pMVar9 = method_16;
			}
		}
		if (bVar4 && __this_01.hasValue == false) {
			UVar34 = this.lastRightHandPosition;
			UVar35 = GorillaLocomotion_Player.CurrentRightHandPosition(this,pMVar9);
			bVar4 = GorillaLocomotion_Player.HandOnWrongSide(this,UVar34,UVar35,method_17);
			if (bVar4) {
				UVar34 = GorillaLocomotion_Player.CurrentRightHandPosition(this,method_18);
				bVar4 = false;
				(this.lastRightHandPosition).x = UVar34.x;
				(this.lastRightHandPosition).y = UVar34.y;
				(this.lastRightHandPosition).z = UVar34.z;
			}
			else {
				bVar4 = true;
			}
		}
		if (this.leftHandFollower != null) {
			UnityEngine_Transform.set_position(this.leftHandFollower,this.lastLeftHandPosition);
			if (this.rightHandFollower != null) {
				UnityEngine_Transform.set_position(this.rightHandFollower,this.lastRightHandPosition);
				this.wasLeftHandTouching = bVar3;
				this.wasRightHandTouching = bVar4;
				return;
			}
		}
		LAB_026c4f94:
		ThrowNullReferenceException();
	}

	private bool IterativeCollisionSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 endPosition, bool singleHand)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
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
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o startPosition_00;
		UnityEngine_Vector3_o movementVector_00;
		UnityEngine_Vector3_o movementVector_01;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar16 = movementVector.z;
		fVar17 = movementVector.y;
		fVar18 = movementVector.x;
		fVar8 = startPosition.z;
		fVar14 = sphereRadius * precision;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		bVar1 = GorillaLocomotion_Player.CollisionsSphereCast(this,startPosition,fVar14,movementVector,precision,endPosition,&UStack_b0, method);
		if (bVar1) {
			fVar5 = endPosition.x;
			fVar14 = endPosition.y;
			fVar15 = endPosition.z;
			__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
			if (__this_00 == null) {
		LAB_026c53cc:
				ThrowNullReferenceException();
			}
			x =  UnityEngine_Component.GetComponent<object>(__this_00, Method_UnityEngine_Component_GetComponent<Surface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto LAB_026c53cc;
				fVar13 = *(float *)&x[1].monitor;
			}
			else if (singleHand) {
				fVar13 = 0.001;
			}
			else {
				fVar13 = this.defaultSlideFactor;
			}
			fVar18 = startPosition.x + fVar18;
			fVar17 = startPosition.y + fVar17;
			UVar19 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
			fVar9 = UVar19.z;
			fVar6 = UVar19.y;
			fVar3 = UVar19.x;
			fVar11 = fVar17 - fVar14;
			fVar7 = fVar9 * fVar9 + fVar3 * fVar3 + fVar6 * fVar6;
			fVar4 = fVar18 - fVar5;
			fVar12 = (fVar8 + fVar16) - fVar15;
			if (UnityEngine_Mathf.Epsilon <= fVar7) {
				fVar10 = fVar12 * fVar9 + fVar4 * fVar3 + fVar11 * fVar6;
				fVar4 = fVar4 - (fVar3 * fVar10) / fVar7;
				fVar11 = fVar11 - (fVar6 * fVar10) / fVar7;
				fVar12 = fVar12 - (fVar9 * fVar10) / fVar7;
			}
			movementVector_00.y = fVar13 * fVar11;
			movementVector_00.x = fVar13 * fVar4;
			movementVector_00.z = fVar13 * fVar12;
			bVar1 = GorillaLocomotion_Player.CollisionsSphereCast(this,*endPosition,sphereRadius,movementVector_00,precision * precision, endPosition,&UStack_b0,method);
			if (bVar1) {
				return true;
			}
			startPosition_00.x = fVar5 + fVar13 * fVar4;
			startPosition_00.y = fVar14 + fVar13 * fVar11;
			movementVector_01.y = fVar17 - startPosition_00.y;
			startPosition_00.z = fVar15 + fVar13 * fVar12;
			movementVector_01.x = fVar18 - startPosition_00.x;
			movementVector_01.z = (fVar8 + fVar16) - startPosition_00.z;
			bVar1 = GorillaLocomotion_Player.CollisionsSphereCast(this,startPosition_00,sphereRadius,movementVector_01, precision * precision * precision,endPosition,&UStack_b0,method);
			if (bVar1) {
				return true;
			}
			endPosition.x = fVar5;
			endPosition.y = fVar14;
			fVar8 = fVar15;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar16 * fVar16 + fVar18 * fVar18 + fVar17 * fVar17);
			if (fVar5 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar18 = (pUVar2.zeroVector).x;
				fVar17 = (pUVar2.zeroVector).y;
				fVar16 = (pUVar2.zeroVector).z;
			}
			else {
				fVar18 = fVar18 / fVar5;
				fVar17 = fVar17 / fVar5;
				fVar16 = fVar16 / fVar5;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = fVar14 * 0.34 + fVar5;
			UVar19.x = fVar5 * fVar18;
			UVar19.y = fVar5 * fVar17;
			UVar19.z = fVar5 * fVar16;
			bVar1 = GorillaLocomotion_Player.CollisionsSphereCast(this,startPosition,fVar14 * 0.66,UVar19,precision * 0.66,endPosition, &UStack_b0,method);
			if (!bVar1) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar2.zeroVector).y;
				fVar18 = (pUVar2.zeroVector).z;
				endPosition.x = (pUVar2.zeroVector).x;
				endPosition.y = fVar8;
				endPosition.z = fVar18;
				return false;
			}
			endPosition.x = startPosition.x;
			endPosition.y = startPosition.y;
		}
		endPosition.z = fVar8;
		return true;
	}

	private bool CollisionsSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 finalPosition, out RaycastHit hitInfo)
	{
		UnityEngine_LayerMask_o *__this_00;
		bool bVar1;
		int iVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar8 = startPosition.z;
		fVar7 = startPosition.y;
		fVar4 = startPosition.x;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = &this.locomotionEnabledLayers;
		fVar13 = SQRT(movementVector.z * movementVector.z + movementVector.x * movementVector.x + movementVector.y * movementVector.y);
		iVar2 = UnityEngine_LayerMask.get_value(__this_00);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		fVar12 = sphereRadius * precision;
		bVar1 = UnityEngine_Physics.SphereCast(startPosition,fVar12,movementVector,hitInfo, (1.0 - precision) * sphereRadius + fVar13,iVar2);
		if (bVar1) {
			UVar15 = UnityEngine_RaycastHit.get_point(hitInfo);
			UVar16 = UnityEngine_RaycastHit.get_normal(hitInfo);
			fVar13 = UVar15.x + UVar16.x * sphereRadius;
			fVar11 = UVar15.y + UVar16.y * sphereRadius;
			fVar14 = UVar15.z + UVar16.z * sphereRadius;
			finalPosition.x = fVar13;
			finalPosition.y = fVar11;
			finalPosition.z = fVar14;
			fVar13 = fVar13 - fVar4;
			fVar11 = fVar11 - fVar7;
			fVar14 = fVar14 - fVar8;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_LayerMask.get_value(__this_00);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			fVar10 = (1.0 - precision * precision) * sphereRadius;
			UVar16.y = fVar11;
			UVar16.x = fVar13;
			UVar16.z = fVar14;
			bVar1 = UnityEngine_Physics.SphereCast(startPosition,fVar12 * precision,UVar16,&UStack_b0, fVar10 + SQRT(fVar14 * fVar14 + fVar13 * fVar13 + fVar11 * fVar11),iVar2);
			uVar5 = finalPosition.x;
			uVar6 = finalPosition.y;
			UVar15.x = (float)uVar5 - fVar4;
			fVar13 = (float)uVar6 - fVar7;
			fVar11 = finalPosition.z - fVar8;
			if (bVar1) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar11 * fVar11 + UVar15.x * UVar15.x + fVar13 * fVar13);
				if (fVar12 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar9._0_4_ = (pUVar3.zeroVector).x;
					uVar9._4_4_ = (pUVar3.zeroVector).y;
					fVar11 = (pUVar3.zeroVector).z;
				}
				else {
					uVar9 = CONCAT44(fVar13 / fVar12,UVar15.x / fVar12);
					fVar11 = fVar11 / fVar12;
				}
				fVar13 = UnityEngine_RaycastHit.get_distance(hitInfo);
				fVar13 = fVar13 - fVar10;
				if (fVar13 <= 0.0) {
					fVar13 = 0.0;
				}
				finalPosition.x = fVar4 + (float)uVar9 * fVar13;
				finalPosition.y = fVar7 + (float)((ulong)uVar9 >> 0x20) * fVar13;
				finalPosition.z = fVar8 + fVar11 * fVar13;
				*(undefined8 *)&(hitInfo.m_Point).z = UStack_b0._8_8_;
				(hitInfo.m_Point).x = UStack_b0.m_Point.x;
				(hitInfo.m_Point).y = UStack_b0.m_Point.y;
				hitInfo.m_FaceID = UStack_b0.m_FaceID;
				hitInfo.m_Distance = UStack_b0.m_Distance;
				(hitInfo.m_Normal).y = UStack_b0.m_Normal.y;
				(hitInfo.m_Normal).z = UStack_b0.m_Normal.z;
				*(undefined8 *)&(hitInfo.m_UV).y = UStack_b0._36_8_;
				hitInfo.m_Distance = UStack_b0.m_Distance;
				(hitInfo.m_UV).x = UStack_b0.m_UV.x;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = UnityEngine_LayerMask.get_value(__this_00);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				UVar15.y = fVar13;
				UVar15.z = fVar11;
				bVar1 = UnityEngine_Physics.Raycast(startPosition,UVar15,&UStack_b0, fVar12 * precision * 0.999 + SQRT(UVar15.x * UVar15.x + fVar13 * fVar13 + fVar11 * fVar11),iVar2);
				if (bVar1) {
					finalPosition.z = fVar8;
					finalPosition.x = fVar4;
					finalPosition.y = fVar7;
					*(undefined8 *)&(hitInfo.m_UV).y = UStack_b0._36_8_;
					hitInfo.m_Distance = UStack_b0.m_Distance;
					(hitInfo.m_UV).x = UStack_b0.m_UV.x;
					*(undefined8 *)&(hitInfo.m_Point).z = UStack_b0._8_8_;
					(hitInfo.m_Point).x = UStack_b0.m_Point.x;
					(hitInfo.m_Point).y = UStack_b0.m_Point.y;
					hitInfo.m_FaceID = UStack_b0.m_FaceID;
					hitInfo.m_Distance = UStack_b0.m_Distance;
					(hitInfo.m_Normal).y = UStack_b0.m_Normal.y;
					(hitInfo.m_Normal).z = UStack_b0.m_Normal.z;
				}
			}
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_LayerMask.get_value(__this_00);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			bVar1 = UnityEngine_Physics.Raycast(startPosition,movementVector,hitInfo,fVar12 * 0.999 + fVar13,iVar2);
			if (!bVar1) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.zeroVector).y;
				fVar7 = (pUVar3.zeroVector).z;
				finalPosition.x = (pUVar3.zeroVector).x;
				finalPosition.y = fVar4;
				finalPosition.z = fVar7;
				return false;
			}
			finalPosition.z = fVar8;
			finalPosition.x = fVar4;
			finalPosition.y = fVar7;
		}
		return true;
	}

	public bool IsHandTouching(bool forLeftHand)
	{
		long lVar1;

		lVar1 = 0xf8;
		if (!forLeftHand) {
			lVar1 = 0xf9;
		}
		return (bool)*(undefined1 *)((long)&this.klass + lVar1);
	}

	public void Turn(float degrees)
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		ulong uVar6;
		long lVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o axis;
		UnityEngine_Quaternion_o UVar9;

		__this_00 = UnityEngine_Component.get_transform(this);
		if ((this.headCollider != null) && (pUVar3 = UnityEngine_Component.get_transform(this.headCollider), pUVar3 != null)) {
			UVar8 = UnityEngine_Transform.get_position(pUVar3);
			pUVar3 = UnityEngine_Component.get_transform(this);
			if ((pUVar3 != null) && (axis = UnityEngine_Transform.get_up(pUVar3), __this_00 != null)) {
				UnityEngine_Transform.RotateAround(__this_00,UVar8,axis,degrees);
				auVar1._4_8_ = 0;
				auVar1._0_4_ = degrees * 0.017453292;
				UVar9 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				UVar8 = UnityEngine_Quaternion.op_Multiply(UVar9,this.denormalizedVelocityAverage);
				pUVar5 = this.velocityHistory;
				(this.denormalizedVelocityAverage).x = UVar8.x;
				(this.denormalizedVelocityAverage).y = UVar8.y;
				(this.denormalizedVelocityAverage).z = UVar8.z;
				if (pUVar5 != null) {
					lVar7 = 0;
					uVar6 = 0;
					do {
						if ((long)(int)pUVar5.Length <= (long)uVar6) {
							return;
						}
						auVar2._4_8_ = 0;
						auVar2._0_4_ = degrees * 0.017453292;
						UVar9 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
						pUVar4 = this.velocityHistory;
						if (pUVar4 == null) break;
						if ((uint)pUVar4.Length <= uVar6) {
		LAB_026c5ec0:
							ThrowIndexOutOfRangeException();
						}
						UVar8 = UnityEngine_Quaternion.op_Multiply(UVar9,*((long)&pUVar4[0].x + lVar7));
						if ((uint)pUVar5.Length <= uVar6) goto LAB_026c5ec0;
						*(float *)((long)&pUVar5[0].x + lVar7) = UVar8.x;
						*(float *)((long)&pUVar5[0].y + lVar7) = UVar8.y;
						*(float *)((long)&pUVar5[0].z + lVar7) = UVar8.z;
						pUVar5 = this.velocityHistory;
						lVar7 = lVar7 + 0xc;
						uVar6 = uVar6 + 1;
					} while (pUVar5 != null);
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void StoreVelocities()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_Vector3_array *pUVar5;
		uint uVar6;
		float fVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;

		iVar3 = this.velocityHistorySize;
		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_DisplayRate_TypeInfo,method);
		}
		iVar3 = Wardraft_Rendering_DisplayRate.ScaledFrames(iVar3);
		pUVar5 = this.velocityHistory;
		if (pUVar5 != null) {
			if (iVar3 == (int)pUVar5.Length) {
				iVar1 = this.velocityIndex + 1;
				iVar2 = 0;
				if (iVar3 != 0) {
					iVar2 = iVar1 / iVar3;
				}
				uVar6 = iVar1 - iVar2 * iVar3;
				this.velocityIndex = uVar6;
			}
			else {
				GorillaLocomotion_Player.ResizeVelocityHistory(this,iVar3,in_x2);
				pUVar5 = this.velocityHistory;
				iVar1 = this.velocityIndex + 1;
				iVar2 = 0;
				if (iVar3 != 0) {
					iVar2 = iVar1 / iVar3;
				}
				uVar6 = iVar1 - iVar2 * iVar3;
				this.velocityIndex = uVar6;
				if (pUVar5 == null) goto LAB_026c557c;
			}
			if ((uint)pUVar5.Length <= uVar6) {
		LAB_026c5580:
				ThrowIndexOutOfRangeException();
			}
			uVar16 = pUVar5[(int)uVar6].x;
			uVar17 = pUVar5[(int)uVar6].y;
			fVar18 = pUVar5[(int)uVar6].z;
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar19 = UnityEngine_Transform.get_position(pUVar4);
				uVar11 = (this.lastPosition).x;
				uVar13 = (this.lastPosition).y;
				fVar14 = (this.lastPosition).z;
				fVar7 = UnityEngine_Time.get_deltaTime();
				uVar9 = (this.denormalizedVelocityAverage).x;
				uVar10 = (this.denormalizedVelocityAverage).y;
				fVar12 = (this.denormalizedVelocityAverage).z;
				fVar14 = (UVar19.z - fVar14) / fVar7;
				fVar15 = (float)iVar3;
				pUVar5 = this.velocityHistory;
				fVar8 = (UVar19.x - (float)uVar11) / fVar7;
				fVar7 = (UVar19.y - (float)uVar13) / fVar7;
				(this.currentVelocity).z = fVar14;
				(this.currentVelocity).x = fVar8;
				(this.currentVelocity).y = fVar7;
				(this.denormalizedVelocityAverage).x = (fVar8 - (float)uVar16) / fVar15 + (float)uVar9;
				(this.denormalizedVelocityAverage).y = (fVar7 - (float)uVar17) / fVar15 + (float)uVar10;
				(this.denormalizedVelocityAverage).z = (fVar14 - fVar18) / fVar15 + fVar12;
				if (pUVar5 != null) {
					uVar6 = this.velocityIndex;
					if ((uint)pUVar5.Length <= uVar6) goto LAB_026c5580;
					pUVar5[(int)uVar6].x = fVar8;
					pUVar5[(int)uVar6].y = fVar7;
					pUVar5[(int)uVar6].z = fVar14;
					pUVar4 = UnityEngine_Component.get_transform(this);
					if (pUVar4 != null) {
						UVar19 = UnityEngine_Transform.get_position(pUVar4);
						(this.lastPosition).x = UVar19.x;
						(this.lastPosition).y = UVar19.y;
						(this.lastPosition).z = UVar19.z;
						return;
					}
				}
			}
		}
		LAB_026c557c:
		ThrowNullReferenceException();
	}

	private void ResizeVelocityHistory(int length)
	{
		undefined8 *puVar1;
		UnityEngine_Vector3_array *pUVar2;
		ulong uVar3;
		long lVar4;
		float fVar5;

		pUVar2 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(ulong)(uint)length);
		this.velocityHistory = pUVar2;
		func_0x026009b8();
		if (0 < length) {
			uVar3 = 0;
			lVar4 = 0x20;
			do {
				pUVar2 = this.velocityHistory;
				fVar5 = (this.denormalizedVelocityAverage).z;
				uVar3 = uVar3 + 1;
				puVar1 = (undefined8 *)((long)pUVar2.m_Items + lVar4 + -0x20);
				lVar4 = lVar4 + 0xc;
				*puVar1 = *(undefined8 *)&this.denormalizedVelocityAverage;
				*(float *)(puVar1 + 1) = fVar5;
			} while ((uint)length != uVar3);
		}
		this.velocityIndex = 0;
		return;
	}

	private bool HandOnWrongSide(Vector3 handSphere, Vector3 controller)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o direction;
		UnityEngine_RaycastHit_o UStack_b0;

		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		fVar7 = controller.x - handSphere.x;
		fVar4 = controller.y - handSphere.y;
		fVar5 = controller.z - handSphere.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = SQRT(fVar5 * fVar5 + fVar7 * fVar7 + fVar4 * fVar4);
		if (this.wrongSideUnStickDistance < fVar6) {
			iVar2 = UnityEngine_LayerMask.get_value(&this.locomotionEnabledLayers);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			UVar9.y = fVar4 / fVar6;
			UVar9.x = fVar7 / fVar6;
			UVar9.z = fVar5 / fVar6;
			bVar1 = UnityEngine_Physics.Raycast(handSphere,UVar9,fVar6,iVar2);
			if (bVar1) {
				if ((this.headCollider != null) && (__this_00 = UnityEngine_Component.get_transform(this.headCollider), __this_00 != null)) {
					UVar9 = UnityEngine_Transform.get_position(__this_00);
					fVar7 = controller.x - UVar9.x;
					fVar5 = controller.y - UVar9.y;
					fVar4 = controller.z - UVar9.z;
					fVar6 = fVar4 * fVar4 + fVar7 * fVar7 + fVar5 * fVar5;
					if (1e-06 <= fVar6) {
						fVar3 = this.minimumRaycastDistance;
						fVar8 = this.defaultPrecision;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = UnityEngine_LayerMask.get_value(&this.locomotionEnabledLayers);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						direction.y = fVar5;
						direction.x = fVar7;
						direction.z = fVar4;
						bVar1 = UnityEngine_Physics.SphereCast(UVar9,fVar3 * fVar8,direction,&UStack_b0,SQRT(fVar6),iVar2);
						return !bVar1;
					}
					return true;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public Vector3 get_LeftHandSpherePosition()
	{
		return this.lastLeftHandPosition;
	}

	public Vector3 get_RightHandSpherePosition()
	{
		return this.lastRightHandPosition;
	}

	public float get_HandRadius()
	{
		return this.minimumRaycastDistance;
	}

	public void .ctor()
	{
		this.defaultPrecision = 0.995;
		this.maxArmLength = 1.5;
		this.unStickDistance = 1.0;
		this.minimumRaycastDistance = 0.05;
		this.defaultSlideFactor = 0.03;
		this.wrongSideUnStickDistance = 0.3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

