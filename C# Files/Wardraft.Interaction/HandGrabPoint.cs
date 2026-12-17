// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public class HandGrabPoint : MonoBehaviour // TypeDefIndex: 668
{
	// Fields
	[Tooltip("Finger shape while holding this. Empty = a generic closed fist.")]
	public HandPose pose; // 0x20
	[Tooltip("Moves the hand, in this transform's space (meters). X = right, Y = up, Z = forward.")]
	[Header("Right hand placement (left is mirrored)")]
	public Vector3 positionOffset; // 0x28
	[Tooltip("Rotates the hand, in this transform's space (degrees).")]
	public Vector3 rotationOffset; // 0x34
	[Min(0)]
	[Tooltip("0 = the hand always sits exactly here. > 0 = the hand may sit anywhere along this transform's forward (blue arrow) up to this many meters, wherever it grabbed (e.g. along a handguard). Only used by grabs that can happen anywhere along a line, like GunForegrip; snap points (gun grips, mags) always sit exactly here.")]
	public float slideLength; // 0x40
	[Tooltip("Off = the left hand uses the mirrored right-hand values. On = use the values below instead.")]
	[Header("Left hand (optional)")]
	public bool customLeftHand; // 0x44
	public HandPose leftPose; // 0x48
	[Tooltip("Left hand offsets (NOT mirrored, use the real left-hand values).")]
	public Vector3 leftPositionOffset; // 0x50
	public Vector3 leftRotationOffset; // 0x5C
	[Header("Pinch that follows the controller (charging handles)")]
	[Tooltip("On = the hand keeps (close to) the CONTROLLER's rotation and only its pinch point (between thumb and index pads) is put on the part: Position Offset / Left Position Offset = where that pinch point goes (this transform's space), Rotation Offset = only the typical rotation used by the fit / tests. No 180 flips, no snapping: it starts exactly at the controller's rotation and follows it.")]
	public bool keepControllerRotation; // 0x68
	[Range(0, 180)]
	[Tooltip("How far (degrees) the hand may turn away from the rotation it had when it grabbed (keeps it on the part).")]
	public float maxTurnFromGrab; // 0x6C
	[Tooltip("The pinch point in the hand's 'virtual controller' space (right hand). Filled in by Fit Long Gun Hand Poses.")]
	public Vector3 pinchPoint; // 0x70
	[Tooltip("Same for the left hand (real left-hand values).")]
	public Vector3 leftPinchPoint; // 0x7C
	[Tooltip("Thickness of the part between the thumb and index pads (meters). Used by the fit and the self-test.")]
	public float pinchWidth; // 0x88
	private static readonly List<HandGrabPoint> buffer; // 0x0

	// Methods

	public Vector3 GetPinchPoint(bool leftHand)
	{
		float *pfVar1;
		float *pfVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		if (leftHand) {
			if (this.customLeftHand == false) {
				pfVar1 = &(this.pinchPoint).y;
				pfVar2 = &(this.pinchPoint).z;
				fVar3 = -(this.pinchPoint).x;
			}
			else {
				fVar3 = (this.leftPinchPoint).x;
				pfVar1 = &(this.leftPinchPoint).y;
				pfVar2 = &(this.leftPinchPoint).z;
			}
		}
		else {
			fVar3 = (this.pinchPoint).x;
			pfVar1 = &(this.pinchPoint).y;
			pfVar2 = &(this.pinchPoint).z;
		}
		UVar4.z = *pfVar2;
		UVar4.y = *pfVar1;
		UVar4.x = fVar3;
		return UVar4;
	}

	public void PinchPose(bool leftHand, Vector3 pinchWorld, Quaternion controllerRotation, Quaternion grabRotation, float scale, out Vector3 position, out Quaternion rotation)
	{
		float *pfVar1;
		float *pfVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Quaternion_o UVar10;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar8 = controllerRotation.w;
		fVar7 = controllerRotation.z;
		fVar6 = controllerRotation.y;
		fVar4 = controllerRotation.x;
		fVar3 = (float)NEON_fminnm(ABS(fVar8 * grabRotation.w + fVar7 * grabRotation.z + fVar4 * grabRotation.x + fVar6 * grabRotation.y),0x3f800000);
		if (fVar3 <= 0.999999) {
			fVar5 = this.maxTurnFromGrab;
			fVar3 = (float)func_0x05699b20();
			fVar3 = (fVar3 + fVar3) * 57.29578;
			if (fVar3 != 0.0) {
				fVar5 = fVar5 / fVar3;
				if (1.0 < fVar5) {
					fVar5 = 1.0;
				}
				UVar10 = UnityEngine_Quaternion.SlerpUnclamped(grabRotation,controllerRotation,fVar5);
				fVar8 = UVar10.w;
				fVar7 = UVar10.z;
				fVar6 = UVar10.y;
				fVar4 = UVar10.x;
			}
		}
		rotation.x = fVar4;
		rotation.y = fVar6;
		rotation.z = fVar7;
		rotation.w = fVar8;
		if (leftHand) {
			if (this.customLeftHand == false) {
				pfVar1 = &(this.pinchPoint).y;
				pfVar2 = &(this.pinchPoint).z;
				fVar3 = -(this.pinchPoint).x;
			}
			else {
				fVar3 = (this.leftPinchPoint).x;
				pfVar1 = &(this.leftPinchPoint).y;
				pfVar2 = &(this.leftPinchPoint).z;
			}
		}
		else {
			fVar3 = (this.pinchPoint).x;
			pfVar1 = &(this.pinchPoint).y;
			pfVar2 = &(this.pinchPoint).z;
		}
		UVar9.x = fVar3 * scale;
		UVar9.y = *pfVar1 * scale;
		UVar9.z = *pfVar2 * scale;
		UVar10.y = fVar6;
		UVar10.x = fVar4;
		UVar10.w = fVar8;
		UVar10.z = fVar7;
		UVar9 = UnityEngine_Quaternion.op_Multiply(UVar10,UVar9);
		position.x = pinchWorld.x - UVar9.x;
		position.y = pinchWorld.y - UVar9.y;
		position.z = pinchWorld.z - UVar9.z;
		return;
	}

	public HandPose GetPose(bool leftHand)
	{
		bool bVar1;
		Wardraft_Interaction_HandPose_o *x;
		Wardraft_Interaction_HandPose_o **ppWVar2;

		if ((leftHand) && (this.customLeftHand != false)) {
			ppWVar2 = &this.leftPose;
			x = *ppWVar2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) goto LAB_0286b8a8;
		}
		ppWVar2 = &this.pose;
		LAB_0286b8a8:
		return *ppWVar2;
	}

	public Vector3 GetPosition(bool leftHand)
	{
		float *pfVar1;
		float *pfVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		if (leftHand) {
			if (this.customLeftHand == false) {
				pfVar1 = &(this.positionOffset).y;
				pfVar2 = &(this.positionOffset).z;
				fVar3 = -(this.positionOffset).x;
			}
			else {
				fVar3 = (this.leftPositionOffset).x;
				pfVar1 = &(this.leftPositionOffset).y;
				pfVar2 = &(this.leftPositionOffset).z;
			}
		}
		else {
			fVar3 = (this.positionOffset).x;
			pfVar1 = &(this.positionOffset).y;
			pfVar2 = &(this.positionOffset).z;
		}
		UVar4.z = *pfVar2;
		UVar4.y = *pfVar1;
		UVar4.x = fVar3;
		return UVar4;
	}

	public Quaternion GetRotation(bool leftHand)
	{
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar5;
		float fVar1;
		float fVar4;

		if ((leftHand) && (this.customLeftHand != false)) {
			euler.x = (this.leftRotationOffset).x * 0.017453292;
			euler.y = (this.leftRotationOffset).y * 0.017453292;
			euler.z = (this.leftRotationOffset).z * 0.017453292;
			UVar5 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			fVar4 = UVar5.w;
			fVar3 = UVar5.z;
			fVar2 = UVar5.y;
			fVar1 = UVar5.x;
		}
		else {
			euler_00.x = (this.rotationOffset).x * 0.017453292;
			euler_00.y = (this.rotationOffset).y * 0.017453292;
			euler_00.z = (this.rotationOffset).z * 0.017453292;
			UVar5 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
			fVar4 = UVar5.w;
			fVar3 = UVar5.z;
			fVar2 = UVar5.y;
			fVar1 = UVar5.x;
			if (leftHand) {
				fVar2 = -fVar2;
				fVar3 = -fVar3;
			}
		}
		UVar5.y = fVar2;
		UVar5.x = fVar1;
		UVar5.w = fVar4;
		UVar5.z = fVar3;
		return UVar5;
	}

	public Vector3 ClosestPoint(Vector3 worldPoint)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		fVar4 = this.slideLength;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar6 = UnityEngine_Transform.get_position(pUVar1);
			fVar5 = UVar6.z;
			fVar3 = UVar6.y;
			fVar2 = UVar6.x;
			if (fVar4 <= 0.0) {
		LAB_0286ba64:
				UVar6.y = fVar3;
				UVar6.x = fVar2;
				UVar6.z = fVar5;
				return UVar6;
			}
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar6 = UnityEngine_Transform.get_forward(pUVar1);
				fVar2 = (worldPoint.z - fVar5) * UVar6.z + (worldPoint.x - fVar2) * UVar6.x + (worldPoint.y - fVar3) * UVar6.y;
				fVar4 = this.slideLength;
				if (fVar2 <= this.slideLength) {
					fVar4 = fVar2;
				}
				if (fVar2 < 0.0) {
					fVar4 = 0.0;
				}
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UVar6 = UnityEngine_Transform.get_position(pUVar1);
					pUVar1 = UnityEngine_Component.get_transform(this);
					if (pUVar1 != null) {
						UVar7 = UnityEngine_Transform.get_forward(pUVar1);
						fVar2 = UVar6.x + fVar4 * UVar7.x;
						fVar3 = UVar6.y + fVar4 * UVar7.y;
						fVar5 = UVar6.z + fVar4 * UVar7.z;
						goto LAB_0286ba64;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static HandGrabPoint FindClosest(Component owner, Vector3 worldPoint, out Vector3 handWorldPoint)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabPoint_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;

		SStack_68._list = 0x0;
		SStack_68._index = 0;
		SStack_68._version = 0;
		SStack_68._current = 0x0;
		handWorldPoint.x = worldPoint.x;
		handWorldPoint.y = worldPoint.y;
		handWorldPoint.z = worldPoint.z;
		if ((Wardraft_Interaction_HandGrabPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (owner != null) {
			UnityEngine_Component.GetComponentsInChildren<object>(owner, Wardraft_Interaction_HandGrabPoint.buffer,  Method_UnityEngine_Component_GetComponentsInChildren<HandGrabPoint>__);
			this =  Wardraft_Interaction_HandGrabPoint.buffer;
			if (this != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,this,  Method_System_Collections_Generic_List<HandGrabPoint>_GetEnumerator__);
				pWVar3 = 0x0;
				fVar7 = 3.4028235e+38;
				while( true ) {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_68,  Method_System_Collections_Generic_List_Enumerator<HandGrabPoint>_MoveNext__);
					pIVar1 = SStack_68._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_68,  Method_System_Collections_Generic_List_Enumerator<HandGrabPoint>_Dispose__);
						return pWVar3;
					}
					if (SStack_68._current == null) break;
					UVar8 = Wardraft_Interaction_HandGrabPoint.ClosestPoint(SStack_68._current,worldPoint, method_00);
					fVar4 = UVar8.x - worldPoint.x;
					fVar5 = UVar8.y - worldPoint.y;
					fVar6 = UVar8.z - worldPoint.z;
					fVar4 = fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5;
					if (fVar4 < fVar7) {
						handWorldPoint.x = UVar8.x;
						handWorldPoint.y = UVar8.y;
						handWorldPoint.z = UVar8.z;
						pWVar3 = pIVar1;
						fVar7 = fVar4;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDrawGizmosSelected()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o to_00;
		UnityEngine_Vector3_o to_01;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		if (0.0 < this.slideLength) {
			value.b = 1.0;
			value.a = 1.0;
			value.r = 1.0;
			value.g = 0.0;
			UnityEngine_Gizmos.set_color(value);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 == null) goto LAB_0286c0d0;
			UVar11 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 == null) goto LAB_0286c0d0;
			UVar12 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 == null) goto LAB_0286c0d0;
			UVar13 = UnityEngine_Transform.get_forward(pUVar1);
			fVar8 = this.slideLength;
			to.x = UVar12.x + UVar13.x * fVar8;
			to.y = UVar12.y + UVar13.y * fVar8;
			to.z = UVar12.z + UVar13.z * fVar8;
			UnityEngine_Gizmos.DrawLine(UVar11,to);
		}
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar11 = UnityEngine_Transform.TransformPoint(pUVar1,(this.positionOffset).x,(this.positionOffset).y, (this.positionOffset).z);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar14 = UnityEngine_Transform.get_rotation(pUVar1);
				fVar9 = UVar14.w;
				fVar6 = UVar14.z;
				fVar4 = UVar14.y;
				fVar8 = UVar14.x;
				UVar12.x = (this.rotationOffset).x * 0.017453292;
				UVar12.y = (this.rotationOffset).y * 0.017453292;
				UVar12.z = (this.rotationOffset).z * 0.017453292;
				UVar14 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar12);
				fVar10 = UVar14.w;
				fVar7 = UVar14.z;
				fVar5 = UVar14.y;
				fVar3 = UVar14.x;
				UVar14.y = (fVar6 * fVar3 + fVar9 * fVar5 + fVar4 * fVar10) - fVar8 * fVar7;
				UVar14.x = (fVar4 * fVar7 + fVar9 * fVar3 + fVar8 * fVar10) - fVar6 * fVar5;
				UVar14.w = ((fVar9 * fVar10 - fVar8 * fVar3) - fVar4 * fVar5) - fVar6 * fVar7;
				UVar14.z = (fVar8 * fVar5 + fVar9 * fVar7 + fVar6 * fVar10) - fVar4 * fVar3;
				UnityEngine_Matrix4x4.TRS(&UStack_a0,UVar11,UVar14,UnityEngine_Vector3.oneVector);
				UStack_e0.m20 = UStack_a0.m20;
				UStack_e0.m30 = UStack_a0.m30;
				UStack_e0.m00 = UStack_a0.m00;
				UStack_e0.m10 = UStack_a0.m10;
				UStack_e0.m21 = UStack_a0.m21;
				UStack_e0.m31 = UStack_a0.m31;
				UStack_e0.m01 = UStack_a0.m01;
				UStack_e0.m11 = UStack_a0.m11;
				UStack_e0.m22 = UStack_a0.m22;
				UStack_e0.m32 = UStack_a0.m32;
				UStack_e0.m02 = UStack_a0.m02;
				UStack_e0.m12 = UStack_a0.m12;
				UStack_e0.m23 = UStack_a0.m23;
				UStack_e0.m33 = UStack_a0.m33;
				UStack_e0.m03 = UStack_a0.m03;
				UStack_e0.m13 = UStack_a0.m13;
				UnityEngine_Gizmos.set_matrix(&UStack_e0);
				UnityEngine_Gizmos.set_color((UnityEngine_Color_o)(ZEXT816(0x3f8000003f800000) << 0x40));
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar11 = pUVar2.zeroVector;
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar13.x = (pUVar2.forwardVector).x * 0.08;
				UVar13.y = (pUVar2.forwardVector).y * 0.08;
				UVar13.z = (pUVar2.forwardVector).z * 0.08;
				UnityEngine_Gizmos.DrawLine(UVar11,UVar13);
				value_00.b = 0.0;
				value_00.a = 1.0;
				value_00.r = 0.0;
				value_00.g = 1.0;
				UnityEngine_Gizmos.set_color(value_00);
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar11 = pUVar2.zeroVector;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				to_00.x = (pUVar2.upVector).x * 0.05;
				to_00.y = (pUVar2.upVector).y * 0.05;
				to_00.z = (pUVar2.upVector).z * 0.05;
				UnityEngine_Gizmos.DrawLine(UVar11,to_00);
				value_01.b = 0.0;
				value_01.a = 1.0;
				value_01.r = 1.0;
				value_01.g = 0.0;
				UnityEngine_Gizmos.set_color(value_01);
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar11 = pUVar2.zeroVector;
				if (cRam0000000005e091e6 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e091e6 = '\x01';
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				to_01.x = (pUVar2.rightVector).x * 0.03;
				to_01.y = (pUVar2.rightVector).y * 0.03;
				to_01.z = (pUVar2.rightVector).z * 0.03;
				UnityEngine_Gizmos.DrawLine(UVar11,to_01);
				return;
			}
		}
		LAB_0286c0d0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.maxTurnFromGrab = 55.0;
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
		System_Collections_Generic_List_object__o *this;
		Wardraft_Interaction_HandGrabPoint_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<HandGrabPoint>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<HandGrabPoint>__ctor__);
		Wardraft_Interaction_HandGrabPoint.buffer = this;
		pWVar4 = Wardraft_Interaction_HandGrabPoint_TypeInfo.static_fields;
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

