// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum CameraController.CameraModes // TypeDefIndex: 41
{
	// Fields
	public int value__; // 0x0
	public const CameraController.CameraModes Follow = 0;
	public const CameraController.CameraModes Isometric = 1;
	public const CameraController.CameraModes Free = 2;
}

// Namespace: TMPro.Examples
public class CameraController : MonoBehaviour // TypeDefIndex: 42
{
	// Fields
	private Transform cameraTransform; // 0x20
	private Transform dummyTarget; // 0x28
	public Transform CameraTarget; // 0x30
	public float FollowDistance; // 0x38
	public float MaxFollowDistance; // 0x3C
	public float MinFollowDistance; // 0x40
	public float ElevationAngle; // 0x44
	public float MaxElevationAngle; // 0x48
	public float MinElevationAngle; // 0x4C
	public float OrbitalAngle; // 0x50
	public CameraController.CameraModes CameraMode; // 0x54
	public bool MovementSmoothing; // 0x58
	public bool RotationSmoothing; // 0x59
	private bool previousSmoothing; // 0x5A
	public float MovementSmoothingValue; // 0x5C
	public float RotationSmoothingValue; // 0x60
	public float MoveSensitivity; // 0x64
	private Vector3 currentVelocity; // 0x68
	private Vector3 desiredPosition; // 0x74
	private float mouseX; // 0x80
	private float mouseY; // 0x84
	private Vector3 moveVector; // 0x88
	private float mouseWheel; // 0x94
	private const string event_SmoothingValue = "Slider - Smoothing Value";
	private const string event_FollowDistance = "Slider - Camera Zoom";

	// Methods

	private void Awake()
	{
		int iVar1;
		UnityEngine_Transform_o *pUVar2;
		int value;

		iVar1 = UnityEngine_QualitySettings.get_vSyncCount();
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo);
		}
		value = 0x3c;
		if (iVar1 < 1) {
			value = -1;
		}
		UnityEngine_Application.set_targetFrameRate(value);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = UnityEngine_Application.get_platform();
		if (iVar1 != 8) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = UnityEngine_Application.get_platform();
			if (iVar1 != 0xb) goto LAB_026b54d4;
		}
		UnityEngine_Input.set_simulateMouseWithTouches(false);
		LAB_026b54d4:
		pUVar2 = UnityEngine_Component.get_transform(this);
		this.cameraTransform = pUVar2;
		func_0x026009b8(&this.cameraTransform,pUVar2);
		this.previousSmoothing = this.MovementSmoothing;
		return;
	}

	private void Start()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o **ppUVar4;
		UnityEngine_Transform_o *pUVar5;

		pUVar5 = this.CameraTarget;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar3) {
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"Camera Target");
			if (__this_00 != null) {
				pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
				ppUVar4 = &this.dummyTarget;
				*ppUVar4 = pUVar5;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void LateUpdate()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *extraout_x1_00;
		UnityEngine_Transform_o *extraout_x1_01;
		UnityEngine_Transform_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Quaternion_o b;

		TMPro_Examples_CameraController.GetPlayerInput(this,method);
		pUVar4 = this.CameraTarget;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar3) {
			return;
		}
		if (this.CameraMode == 0) {
			if (this.CameraTarget == null) goto LAB_026b5928;
			UVar11 = UnityEngine_Transform.get_position(this.CameraTarget);
			fVar10 = UVar11.z;
			fVar7 = UVar11.y;
			fVar6 = UVar11.x;
			pUVar4 = this.CameraTarget;
			UVar11.x = this.ElevationAngle * 0.017453292;
			UVar11.y = this.OrbitalAngle * 0.017453292;
			UVar11.z = 0.0;
			UVar13 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar11);
			auVar2._4_8_ = 0;
			auVar2._0_4_ = -this.FollowDistance;
			UVar11 = UnityEngine_Quaternion.op_Multiply(UVar13,(UnityEngine_Vector3_o)(auVar2 << 0x40));
			if (pUVar4 == null) goto LAB_026b5928;
			UVar11 = UnityEngine_Transform.TransformDirection(pUVar4,UVar11.x,UVar11.y,UVar11.z);
			fVar9 = UVar11.z;
			fVar8 = UVar11.y;
			fVar5 = UVar11.x;
		LAB_026b5768:
			(this.desiredPosition).x = fVar6 + fVar5;
			(this.desiredPosition).y = fVar7 + fVar8;
			(this.desiredPosition).z = fVar10 + fVar9;
		}
		else if (this.CameraMode == 1) {
			if (this.CameraTarget == null) goto LAB_026b5928;
			UVar11 = UnityEngine_Transform.get_position(this.CameraTarget);
			fVar10 = UVar11.z;
			fVar7 = UVar11.y;
			fVar6 = UVar11.x;
			UVar12.x = this.ElevationAngle * 0.017453292;
			UVar12.y = this.OrbitalAngle * 0.017453292;
			UVar12.z = 0.0;
			UVar13 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar12);
			auVar1._4_8_ = 0;
			auVar1._0_4_ = -this.FollowDistance;
			UVar11 = UnityEngine_Quaternion.op_Multiply(UVar13,(UnityEngine_Vector3_o)(auVar1 << 0x40));
			fVar9 = UVar11.z;
			fVar8 = UVar11.y;
			fVar5 = UVar11.x;
			goto LAB_026b5768;
		}
		pUVar4 = this.cameraTransform;
		if (this.MovementSmoothing == false) {
			if (pUVar4 == null) goto LAB_026b5928;
			fVar7 = (this.desiredPosition).y;
			fVar10 = (this.desiredPosition).z;
			fVar6 = (this.desiredPosition).x;
		}
		else {
			if (pUVar4 == null) goto LAB_026b5928;
			UVar12 = UnityEngine_Transform.get_position(pUVar4);
			UVar11 = this.desiredPosition;
			fVar10 = this.MovementSmoothingValue;
			fVar6 = UnityEngine_Time.get_fixedDeltaTime();
			fVar7 = UnityEngine_Time.get_deltaTime();
			UVar11 = UnityEngine_Vector3.SmoothDamp(UVar12,UVar11,&this.currentVelocity,fVar10 * fVar6,INFINITY,fVar7);
			fVar10 = UVar11.z;
			fVar7 = UVar11.y;
			fVar6 = UVar11.x;
		}
		value.y = fVar7;
		value.x = fVar6;
		value.z = fVar10;
		UnityEngine_Transform.set_position(pUVar4,value);
		pUVar4 = this.cameraTransform;
		if (this.RotationSmoothing == false) {
			if (pUVar4 != null) {
				__this_00 = this.CameraTarget;
				method_00 = __this_00;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				bVar3 = UnityEngine_Object.op_Implicit(__this_00,method_00);
				if (bVar3) {
					if (__this_00 != null) {
						UnityEngine_Transform.get_position(__this_00,method_01);
						if (pcRam0000000005e1b398 == (code *)0x0) {
							pcRam0000000005e1b398 = (code *)func_0x026009d0(&UNK_0118ef60 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
						}
						(*pcRam0000000005e1b398)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
						return;
					}
					ThrowNullReferenceException();
				}
				return;
			}
		}
		else if (pUVar4 != null) {
			UVar13 = UnityEngine_Transform.get_rotation(pUVar4);
			if (this.CameraTarget != null) {
				UVar11 = UnityEngine_Transform.get_position(this.CameraTarget);
				if (this.cameraTransform != null) {
					UVar12 = UnityEngine_Transform.get_position(this.cameraTransform);
					forward.x = UVar11.x - UVar12.x;
					forward.y = UVar11.y - UVar12.y;
					forward.z = UVar11.z - UVar12.z;
					b = UnityEngine_Quaternion.LookRotation(forward);
					fVar7 = this.RotationSmoothingValue;
					fVar6 = UnityEngine_Time.get_deltaTime();
					UnityEngine_Quaternion.Lerp(UVar13,b,fVar7 * fVar6);
					if (pcRam0000000005e1b348 == (code *)0x0) {
						pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b348)(pUVar4,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_026b5928:
		ThrowNullReferenceException();
	}

	private void GetPlayerInput()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o **ppUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o **ppUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector2_o UVar13;
		UnityEngine_Vector2_o UVar14;
		UnityEngine_Vector2_o UVar15;
		UnityEngine_Vector2_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o translation;
		UnityEngine_Quaternion_o value;
		undefined1 auStack_220 [24];
		undefined1 auStack_208 [24];
		UnityEngine_Touch_o UStack_1f0;
		UnityEngine_Touch_o UStack_1a0;
		UnityEngine_Touch_o UStack_150;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_Touch_o UStack_d0;

		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_d0.m_AzimuthAngle = 0.0;
		UStack_150.m_AzimuthAngle = 0.0;
		UStack_1a0.m_AzimuthAngle = 0.0;
		UStack_d0.m_Type = 0;
		UStack_d0.m_Pressure = 0.0;
		UStack_d0.m_TapCount = 0;
		UStack_d0.m_Phase = 0;
		UStack_d0.m_RadiusVariance = 0.0;
		UStack_d0.m_AltitudeAngle = 0.0;
		UStack_d0.m_maximumPossiblePressure = 0.0;
		UStack_d0.m_Radius = 0.0;
		UStack_d0.m_Position.y = 0.0;
		UStack_d0.m_RawPosition.x = 0.0;
		UStack_d0.m_FingerId = 0;
		UStack_d0.m_Position.x = 0.0;
		UStack_d0.m_PositionDelta.y = 0.0;
		UStack_d0.m_TimeDelta = 0.0;
		UStack_d0.m_RawPosition.y = 0.0;
		UStack_d0.m_PositionDelta.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		UStack_150.m_Type = 0;
		UStack_150.m_Pressure = 0.0;
		UStack_150.m_TapCount = 0;
		UStack_150.m_Phase = 0;
		UStack_150.m_RadiusVariance = 0.0;
		UStack_150.m_AltitudeAngle = 0.0;
		UStack_150.m_maximumPossiblePressure = 0.0;
		UStack_150.m_Radius = 0.0;
		UStack_150.m_Position.y = 0.0;
		UStack_150.m_RawPosition.x = 0.0;
		UStack_150.m_FingerId = 0;
		UStack_150.m_Position.x = 0.0;
		UStack_150.m_PositionDelta.y = 0.0;
		UStack_150.m_TimeDelta = 0.0;
		UStack_150.m_RawPosition.y = 0.0;
		UStack_150.m_PositionDelta.x = 0.0;
		UStack_1a0.m_Type = 0;
		UStack_1a0.m_Pressure = 0.0;
		UStack_1a0.m_TapCount = 0;
		UStack_1a0.m_Phase = 0;
		UStack_1a0.m_RadiusVariance = 0.0;
		UStack_1a0.m_AltitudeAngle = 0.0;
		UStack_1a0.m_maximumPossiblePressure = 0.0;
		UStack_1a0.m_Radius = 0.0;
		UStack_1a0.m_Position.y = 0.0;
		UStack_1a0.m_RawPosition.x = 0.0;
		UStack_1a0.m_FingerId = 0;
		UStack_1a0.m_Position.x = 0.0;
		UStack_1a0.m_PositionDelta.y = 0.0;
		UStack_1a0.m_TimeDelta = 0.0;
		UStack_1a0.m_RawPosition.y = 0.0;
		UStack_1a0.m_PositionDelta.x = 0.0;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar9 = (pUVar5.zeroVector).y;
		fVar10 = (pUVar5.zeroVector).z;
		(this.moveVector).x = (pUVar5.zeroVector).x;
		(this.moveVector).y = fVar9;
		(this.moveVector).z = fVar10;
		fVar9 = UnityEngine_Input.GetAxis("Mouse ScrollWheel");
		this.mouseWheel = fVar9;
		iVar2 = UnityEngine_Input.get_touchCount();
		bVar1 = UnityEngine_Input.GetKey(0x130);
		if (((!bVar1) && (bVar1 = UnityEngine_Input.GetKey(0x12f), iVar2 < 1)) && (!bVar1)) goto LAB_026b6128;
		this.mouseWheel = this.mouseWheel * 10.0;
		bVar1 = UnityEngine_Input.GetKeyDown(0x69);
		if (bVar1) {
			this.CameraMode = 1;
		}
		bVar1 = UnityEngine_Input.GetKeyDown(0x66);
		if (bVar1) {
			this.CameraMode = 0;
		}
		bVar1 = UnityEngine_Input.GetKeyDown(0x73);
		if (bVar1) {
			this.MovementSmoothing = (bool)(this.MovementSmoothing ^ 1);
		}
		bVar1 = UnityEngine_Input.GetMouseButton(1);
		if (bVar1) {
			fVar9 = UnityEngine_Input.GetAxis("Mouse Y");
			this.mouseY = fVar9;
			fVar9 = UnityEngine_Input.GetAxis("Mouse X");
			fVar10 = this.mouseY;
			this.mouseX = fVar9;
			if ((0.01 < fVar10) || (fVar10 < -0.01)) {
				fVar11 = this.ElevationAngle - fVar10 * this.MoveSensitivity;
				fVar10 = this.MaxElevationAngle;
				if (fVar11 <= this.MaxElevationAngle) {
					fVar10 = fVar11;
				}
				if (fVar11 < this.MinElevationAngle) {
					fVar10 = this.MinElevationAngle;
				}
				this.ElevationAngle = fVar10;
			}
			if ((0.01 < fVar9) || (fVar9 < -0.01)) {
				fVar10 = this.OrbitalAngle + fVar9 * this.MoveSensitivity;
				this.OrbitalAngle = fVar10;
				fVar9 = fVar10 + -360.0;
				if ((360.0 < fVar10) || (fVar9 = fVar10, fVar10 < 0.0)) {
					fVar10 = fVar9 + 360.0;
					if (0.0 <= fVar9) {
						fVar10 = fVar9;
					}
					this.OrbitalAngle = fVar10;
				}
			}
		}
		if (iVar2 == 1) {
			UnityEngine_Input.GetTouch(&UStack_1f0,0);
			func_0x05699ae0(&UStack_d0,&UStack_1f0,0x44);
			iVar3 = UnityEngine_Touch.get_phase(&UStack_d0);
			if (iVar3 == 1) {
				UnityEngine_Input.GetTouch(&UStack_1f0,0);
				func_0x05699ae0(&UStack_d0,&UStack_1f0,0x44);
				UVar13 = UnityEngine_Touch.get_deltaPosition(&UStack_d0);
				fVar10 = UVar13.y;
				fVar9 = UVar13.x;
				if ((0.01 < fVar10) || (fVar10 < -0.01)) {
					fVar11 = this.ElevationAngle + fVar10 * -0.1;
					fVar10 = this.MaxElevationAngle;
					if (fVar11 <= this.MaxElevationAngle) {
						fVar10 = fVar11;
					}
					if (fVar11 < this.MinElevationAngle) {
						fVar10 = this.MinElevationAngle;
					}
					this.ElevationAngle = fVar10;
				}
				if ((0.01 < fVar9) || (fVar9 < -0.01)) {
					fVar10 = fVar9 * 0.1 + this.OrbitalAngle;
					this.OrbitalAngle = fVar10;
					fVar9 = fVar10 + -360.0;
					if ((360.0 < fVar10) || (fVar9 = fVar10, fVar10 < 0.0)) {
						fVar10 = fVar9 + 360.0;
						if (0.0 <= fVar9) {
							fVar10 = fVar9;
						}
						this.OrbitalAngle = fVar10;
					}
				}
			}
		}
		bVar1 = UnityEngine_Input.GetMouseButton(0);
		if (bVar1) {
			__this_00 = UnityEngine_Camera.get_main();
			UVar17 = UnityEngine_Input.get_mousePosition();
			if (__this_00 == null) goto LAB_026b6194;
			UnityEngine_Camera.ScreenPointToRay(auStack_208,__this_00,UVar17);
			UStack_1f0.m_Position.y = (float)auStack_208._8_4_;
			UStack_1f0.m_RawPosition.x = (float)auStack_208._12_4_;
			UStack_1f0.m_FingerId = auStack_208._0_4_;
			UStack_1f0.m_Position.x = (float)auStack_208._4_4_;
			UStack_1f0.m_RawPosition.y = (float)auStack_208._16_4_;
			UStack_1f0.m_PositionDelta.x = (float)auStack_208._20_4_;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_220._16_4_ = UStack_1f0.m_RawPosition.y;
			auStack_220._20_4_ = UStack_1f0.m_PositionDelta.x;
			auStack_220._8_4_ = UStack_1f0.m_Position.y;
			auStack_220._12_4_ = UStack_1f0.m_RawPosition.x;
			auStack_220._0_4_ = UStack_1f0.m_FingerId;
			auStack_220._4_4_ = UStack_1f0.m_Position.x;
			bVar1 = UnityEngine_Physics.Raycast(auStack_220,&UStack_100,300.0,0x5c00);
			if (bVar1) {
				pUVar4 = UnityEngine_RaycastHit.get_transform(&UStack_100);
				pUVar7 = this.CameraTarget;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,pUVar7);
				if (bVar1) {
					this.OrbitalAngle = 0.0;
				}
				else {
					pUVar4 = UnityEngine_RaycastHit.get_transform(&UStack_100);
					this.CameraTarget = pUVar4;
					func_0x026009b8(&this.CameraTarget,pUVar4);
					this.OrbitalAngle = 0.0;
					this.MovementSmoothing = this.previousSmoothing;
				}
			}
		}
		bVar1 = UnityEngine_Input.GetMouseButton(2);
		if (bVar1) {
			ppUVar6 = &this.dummyTarget;
			pUVar4 = *ppUVar6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar1) {
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,"Camera Target");
				if (__this_01 == null) goto LAB_026b6194;
				pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
				this.dummyTarget = pUVar4;
				func_0x026009b8(ppUVar6,pUVar4);
				pUVar7 = this.dummyTarget;
				pUVar4 = this.CameraTarget;
				if (pUVar4 == null) goto LAB_026b6194;
		LAB_026b5ec8:
				ppUVar8 = &this.CameraTarget;
				UVar17 = UnityEngine_Transform.get_position(pUVar4);
				if (pUVar7 == null) goto LAB_026b6194;
				UnityEngine_Transform.set_position(pUVar7,UVar17);
				if (*ppUVar8 == null) goto LAB_026b6194;
				pUVar4 = *ppUVar6;
				value = UnityEngine_Transform.get_rotation(*ppUVar8);
				if (pUVar4 == null) goto LAB_026b6194;
				UnityEngine_Transform.set_rotation(pUVar4,value);
				*ppUVar8 = *ppUVar6;
				func_0x026009b8(ppUVar8);
				bVar1 = this.MovementSmoothing;
				this.MovementSmoothing = false;
				this.previousSmoothing = bVar1;
			}
			else {
				pUVar4 = this.CameraTarget;
				pUVar7 = this.dummyTarget;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,pUVar4);
				if (bVar1) {
					pUVar4 = this.CameraTarget;
					if (pUVar4 == null) goto LAB_026b6194;
					pUVar7 = *ppUVar6;
					goto LAB_026b5ec8;
				}
			}
			fVar9 = UnityEngine_Input.GetAxis("Mouse Y");
			this.mouseY = fVar9;
			fVar9 = UnityEngine_Input.GetAxis("Mouse X");
			this.mouseX = fVar9;
			if (this.cameraTransform == null) {
		LAB_026b6194:
				ThrowNullReferenceException();
			}
			UVar17 = UnityEngine_Transform.TransformDirection(this.cameraTransform,fVar9,this.mouseY,0.0);
			pUVar4 = this.dummyTarget;
			(this.moveVector).x = UVar17.x;
			(this.moveVector).y = UVar17.y;
			(this.moveVector).z = UVar17.z;
			if (pUVar4 == null) goto LAB_026b6194;
			translation.z = -UVar17.z;
			translation.y = -UVar17.y;
			translation.x = -UVar17.x;
			UnityEngine_Transform.Translate(pUVar4,translation,0);
		}
		if (iVar2 == 2) {
			UnityEngine_Input.GetTouch(&UStack_1f0,0);
			func_0x05699ae0(&UStack_150,&UStack_1f0,0x44);
			UnityEngine_Input.GetTouch(&UStack_1f0,1);
			func_0x05699ae0(&UStack_1a0,&UStack_1f0,0x44);
			UVar13 = UnityEngine_Touch.get_position(&UStack_150);
			UVar14 = UnityEngine_Touch.get_deltaPosition(&UStack_150);
			UVar15 = UnityEngine_Touch.get_position(&UStack_1a0);
			UVar16 = UnityEngine_Touch.get_deltaPosition(&UStack_1a0);
			fVar10 = (UVar13.x - UVar14.x) - (UVar15.x - UVar16.x);
			fVar9 = (UVar13.y - UVar14.y) - (UVar15.y - UVar16.y);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar13 = UnityEngine_Touch.get_position(&UStack_150);
			UVar14 = UnityEngine_Touch.get_position(&UStack_1a0);
			fVar12 = UVar13.x - UVar14.x;
			fVar11 = UVar13.y - UVar14.y;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar10 * fVar10 + fVar9 * fVar9) - SQRT(fVar12 * fVar12 + fVar11 * fVar11);
			if ((0.01 < fVar9) || (fVar9 < -0.01)) {
				fVar10 = fVar9 * 0.25 + this.FollowDistance;
				fVar9 = this.MaxFollowDistance;
				if (fVar10 <= this.MaxFollowDistance) {
					fVar9 = fVar10;
				}
				if (fVar10 < this.MinFollowDistance) {
					fVar9 = this.MinFollowDistance;
				}
				this.FollowDistance = fVar9;
			}
		}
		LAB_026b6128:
		fVar9 = this.mouseWheel;
		if ((fVar9 < -0.01) || (0.01 < fVar9)) {
			fVar10 = this.FollowDistance + fVar9 * -5.0;
			fVar9 = this.MaxFollowDistance;
			if (fVar10 <= this.MaxFollowDistance) {
				fVar9 = fVar10;
			}
			if (fVar10 < this.MinFollowDistance) {
				fVar9 = this.MinFollowDistance;
			}
			this.FollowDistance = fVar9;
		}
		return;
	}

	public void .ctor()
	{
		float fVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;

		this.MaxElevationAngle = 85.0;
		this.MovementSmoothing = true;
		this.MoveSensitivity = 2.0;
		this.MinFollowDistance = 2.0;
		this.ElevationAngle = 30.0;
		this.FollowDistance = 30.0;
		this.MaxFollowDistance = 100.0;
		this.MovementSmoothingValue = 25.0;
		this.RotationSmoothingValue = 5.0;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar2.zeroVector).y;
		fVar3 = (pUVar2.zeroVector).z;
		(this.currentVelocity).x = (pUVar2.zeroVector).x;
		(this.currentVelocity).y = fVar1;
		(this.currentVelocity).z = fVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

