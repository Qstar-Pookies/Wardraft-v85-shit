// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class SightEye.EyePick // TypeDefIndex: 148
{
	// Fields
	[CompilerGenerated]
	private int <Eye>k__BackingField; // 0x10
	[CompilerGenerated]
	private Vector3 <AimEye>k__BackingField; // 0x14
	[CompilerGenerated]
	private Vector3 <OtherEye>k__BackingField; // 0x20
	[CompilerGenerated]
	private float <Angle>k__BackingField; // 0x2C
	[CompilerGenerated]
	private Vector3 <Dir>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Switches>k__BackingField; // 0x3C

	// Properties
	public int Eye { get; set; }
	public Vector3 AimEye { get; set; }
	public Vector3 OtherEye { get; set; }
	public float Angle { get; set; }
	public Vector3 Dir { get; set; }
	public int Switches { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Eye()
	{
		return this._Eye_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Eye(int value)
	{
		this._Eye_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_AimEye()
	{
		return this._AimEye_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AimEye(Vector3 value)
	{
		(this._AimEye_k__BackingField).x = value.x;
		(this._AimEye_k__BackingField).y = value.y;
		(this._AimEye_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_OtherEye()
	{
		return this._OtherEye_k__BackingField;
	}

	[CompilerGenerated]
	private void set_OtherEye(Vector3 value)
	{
		(this._OtherEye_k__BackingField).x = value.x;
		(this._OtherEye_k__BackingField).y = value.y;
		(this._OtherEye_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public float get_Angle()
	{
		return this._Angle_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Angle(float value)
	{
		this._Angle_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_Dir()
	{
		return this._Dir_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Dir(Vector3 value)
	{
		(this._Dir_k__BackingField).x = value.x;
		(this._Dir_k__BackingField).y = value.y;
		(this._Dir_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public int get_Switches()
	{
		return this._Switches_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Switches(int value)
	{
		this._Switches_k__BackingField = value;
		return;
	}

	public void Reset()
	{
		this._Eye_k__BackingField = -1;
		return;
	}

	public int Update(Vector3 rear, Vector3 point, Vector3 axis)
	{
		bool bVar1;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		bool bVar9;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar10;
		int iVar11;
		float fVar12;
		double dVar13;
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
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;

		fVar19 = point.z;
		fVar21 = point.y;
		fVar23 = point.x;
		fVar20 = axis.z * axis.z + axis.x * axis.x + axis.y * axis.y;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((fVar20 < 1e-08) || (bVar9 = Wardraft_Weapons_SightEye.Get(&UStack_90,&UStack_a0,in_x2), !bVar9)) {
			this._Eye_k__BackingField = -1;
			return -1;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar20 = SQRT(fVar20);
		if (fVar20 <= 1e-05) {
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar26 = (pUVar10.zeroVector).x;
			fVar25 = (pUVar10.zeroVector).y;
			fVar20 = (pUVar10.zeroVector).z;
		}
		else {
			fVar26 = axis.x / fVar20;
			fVar25 = axis.y / fVar20;
			fVar20 = axis.z / fVar20;
		}
		fVar3 = UStack_90.z;
		fVar8 = UStack_a0.z;
		fVar5 = UStack_90.x;
		fVar4 = UStack_90.y;
		fVar6 = UStack_a0.x;
		fVar7 = UStack_a0.y;
		fVar14 = fVar20 * (rear.z - UStack_90.z) + fVar26 * (rear.x - UStack_90.x) + fVar25 * (rear.y - UStack_90.y);
		fVar16 = fVar20 * (rear.z - UStack_a0.z) + fVar26 * (rear.x - UStack_a0.x) + fVar25 * (rear.y - UStack_a0.y);
		bVar9 = 1.0 < fVar14;
		bVar1 = fVar16 <= 1.0;
		if (fVar14 <= 0.005 || bVar9) {
			if (fVar16 <= 0.005 || !bVar1) {
		LAB_028cdea4:
				this._Eye_k__BackingField = -1;
				this._Angle_k__BackingField = 180.0;
				return -1;
			}
			fVar18 = 180.0;
		LAB_028cdda4:
			fVar24 = fVar23 - fVar6;
			fVar22 = fVar21 - fVar7;
			fVar17 = fVar19 - fVar8;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT((fVar20 * fVar20 + fVar26 * fVar26 + fVar25 * fVar25) * (fVar17 * fVar17 + fVar24 * fVar24 + fVar22 * fVar22));
			fVar12 = 0.0;
			if (1e-15 <= fVar15) {
				fVar15 = (fVar20 * fVar17 + fVar26 * fVar24 + fVar25 * fVar22) / fVar15;
				if (fVar15 < -1.0) {
					fVar15 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar13 = (double)FUN_05699c10((double)fVar15);
				fVar12 = (float)dVar13 * 57.29578;
			}
		}
		else {
			fVar24 = fVar23 - UStack_90.x;
			fVar22 = fVar21 - UStack_90.y;
			fVar17 = fVar19 - UStack_90.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar12 = SQRT((fVar20 * fVar20 + fVar26 * fVar26 + fVar25 * fVar25) * (fVar17 * fVar17 + fVar24 * fVar24 + fVar22 * fVar22));
			fVar18 = 0.0;
			if (1e-15 <= fVar12) {
				fVar12 = (fVar20 * fVar17 + fVar26 * fVar24 + fVar25 * fVar22) / fVar12;
				if (fVar12 < -1.0) {
					fVar12 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar13 = (double)FUN_05699c10((double)fVar12);
				fVar18 = (float)dVar13 * 57.29578;
			}
			if (0.005 < fVar16 && bVar1) goto LAB_028cdda4;
			if (fVar14 <= 0.005 || bVar9) goto LAB_028cdea4;
			fVar12 = 180.0;
		}
		iVar2 = this._Eye_k__BackingField;
		if ((fVar14 <= 0.005 || bVar9) || iVar2 != 0) {
			fVar20 = fVar18;
			if ((fVar16 <= 0.005 || !bVar1) || iVar2 != 1) goto joined_r0x028cdf24;
			if (fVar18 < fVar12 + -1.5) goto LAB_028cdf28;
		}
		else {
			fVar20 = fVar18 + -1.5;
		joined_r0x028cdf24:
			if (fVar20 <= fVar12) {
		LAB_028cdf28:
				iVar11 = 0;
				bVar9 = true;
				goto LAB_028cdf30;
			}
		}
		bVar9 = false;
		iVar11 = 1;
		LAB_028cdf30:
		if ((-1 < iVar2) && (iVar11 != iVar2)) {
			this._Switches_k__BackingField = this._Switches_k__BackingField + 1;
		}
		fVar20 = fVar8;
		fVar25 = fVar7;
		fVar26 = fVar6;
		if (!bVar9) {
			fVar20 = fVar3;
			fVar25 = fVar4;
			fVar26 = fVar5;
			fVar3 = fVar8;
			fVar4 = fVar7;
			fVar5 = fVar6;
			fVar18 = fVar12;
		}
		this._Eye_k__BackingField = iVar11;
		(this._AimEye_k__BackingField).x = fVar5;
		(this._AimEye_k__BackingField).y = fVar4;
		(this._AimEye_k__BackingField).z = fVar3;
		(this._OtherEye_k__BackingField).x = fVar26;
		(this._OtherEye_k__BackingField).y = fVar25;
		(this._OtherEye_k__BackingField).z = fVar20;
		this._Angle_k__BackingField = fVar18;
		fVar23 = fVar23 - fVar5;
		fVar19 = fVar19 - fVar3;
		fVar21 = fVar21 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar20 = SQRT(fVar19 * fVar19 + fVar23 * fVar23 + fVar21 * fVar21);
		if (fVar20 <= 1e-05) {
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar10.zeroVector).x;
			fVar21 = (pUVar10.zeroVector).y;
			fVar19 = (pUVar10.zeroVector).z;
		}
		else {
			fVar23 = fVar23 / fVar20;
			fVar21 = fVar21 / fVar20;
			fVar19 = fVar19 / fVar20;
		}
		iVar2 = this._Eye_k__BackingField;
		(this._Dir_k__BackingField).x = fVar23;
		(this._Dir_k__BackingField).y = fVar21;
		(this._Dir_k__BackingField).z = fVar19;
		return iVar2;
	}

	private static bool Behind(Vector3 e, Vector3 rear, Vector3 axis)
	{
		float fVar1;

		fVar1 = (rear.z - e.z) * axis.z + (rear.x - e.x) * axis.x + (rear.y - e.y) * axis.y;
		return 0.005 < fVar1 && fVar1 <= 1.0;
	}

	public void .ctor()
	{
		this._Eye_k__BackingField = -1;
		this._Angle_k__BackingField = 180.0;
		return;
	}
}

// Namespace: Wardraft.Weapons
public static class SightEye // TypeDefIndex: 149
{
	// Fields
	public const float MaxAngle = 4;
	public const float FullAngle = 2.5;
	public const float MaxEyeDistance = 1;
	public const float DefaultHalfIpd = 0.032;
	public const float EyeBlendDegrees = 1;
	public const float FixedFull = 4;
	public const float FixedMax = 6;
	public const float HoloFull = 5;
	public const float HoloMax = 8;
	public static Nullable<Vector3> TestLeft; // 0x0
	public static Nullable<Vector3> TestRight; // 0x10
	public const float PickHysteresisDegrees = 1.5;

	// Methods

	public static void ConeOf(SightKind k, out float full, out float max)
	{
		float fVar1;
		float fVar2;

		if (k == 1) {
			fVar1 = 6.0;
			fVar2 = 4.0;
		}
		else if (k == 2) {
			fVar1 = 8.0;
			fVar2 = 5.0;
		}
		else {
			fVar1 = 4.0;
			fVar2 = 2.5;
		}
		*full = fVar2;
		*max = fVar1;
		return;
	}

	public static bool Get(out Vector3 left, out Vector3 right)
	{
		bool bVar1;
		Wardraft_Weapons_SightEye_StaticFields *pWVar2;
		UnityEngine_Transform_o *this;
		UnityEngine_Camera_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *__;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		__ = right;
		UStack_a0.m22 = 0.0;
		UStack_a0.m32 = 0.0;
		UStack_a0.m02 = 0.0;
		UStack_a0.m12 = 0.0;
		UStack_a0.m23 = 0.0;
		UStack_a0.m33 = 0.0;
		UStack_a0.m03 = 0.0;
		UStack_a0.m13 = 0.0;
		UStack_a0.m20 = 0.0;
		UStack_a0.m30 = 0.0;
		UStack_a0.m00 = 0.0;
		UStack_a0.m10 = 0.0;
		UStack_a0.m21 = 0.0;
		UStack_a0.m31 = 0.0;
		UStack_a0.m01 = 0.0;
		UStack_a0.m11 = 0.0;
		pWVar2 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
		if ((pWVar2.TestLeft).hasValue == false) {
			if ((pWVar2.TestRight).hasValue == false) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.zeroVector).x;
				fVar5 = (pUVar3.zeroVector).y;
				fVar6 = (pUVar3.zeroVector).z;
				right.x = fVar4;
				right.y = fVar5;
				right.z = fVar6;
				left.x = fVar4;
				left.y = fVar5;
				left.z = fVar6;
				this = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(this,null);
				if (bVar1) {
					return false;
				}
				if (this == null) {
		LAB_028cf078:
					ThrowNullReferenceException();
				}
				__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Camera>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_028cf078;
					bVar1 = UnityEngine_Camera.get_stereoEnabled(__this_00);
					if (bVar1) {
						UnityEngine_Camera.GetStereoViewMatrix(&UStack_e0,__this_00,0);
						UStack_a0.m20 = UStack_e0.m20;
						UStack_a0.m30 = UStack_e0.m30;
						UStack_a0.m00 = UStack_e0.m00;
						UStack_a0.m10 = UStack_e0.m10;
						UStack_a0.m21 = UStack_e0.m21;
						UStack_a0.m31 = UStack_e0.m31;
						UStack_a0.m01 = UStack_e0.m01;
						UStack_a0.m11 = UStack_e0.m11;
						UStack_a0.m22 = UStack_e0.m22;
						UStack_a0.m32 = UStack_e0.m32;
						UStack_a0.m02 = UStack_e0.m02;
						UStack_a0.m12 = UStack_e0.m12;
						UStack_a0.m23 = UStack_e0.m23;
						UStack_a0.m33 = UStack_e0.m33;
						UStack_a0.m03 = UStack_e0.m03;
						UStack_a0.m13 = UStack_e0.m13;
						UnityEngine_Matrix4x4.get_inverse(&UStack_e0,&UStack_a0);
						UStack_a0.m20 = UStack_e0.m20;
						UStack_a0.m30 = UStack_e0.m30;
						UStack_a0.m00 = UStack_e0.m00;
						UStack_a0.m10 = UStack_e0.m10;
						UStack_a0.m21 = UStack_e0.m21;
						UStack_a0.m31 = UStack_e0.m31;
						UStack_a0.m01 = UStack_e0.m01;
						UStack_a0.m11 = UStack_e0.m11;
						UStack_a0.m22 = UStack_e0.m22;
						UStack_a0.m32 = UStack_e0.m32;
						UStack_a0.m02 = UStack_e0.m02;
						UStack_a0.m12 = UStack_e0.m12;
						UStack_a0.m23 = UStack_e0.m23;
						UStack_a0.m33 = UStack_e0.m33;
						UStack_a0.m03 = UStack_e0.m03;
						UStack_a0.m13 = UStack_e0.m13;
						UVar7 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_a0,UnityEngine_Vector3.zeroVector);
						left.x = UVar7.x;
						left.y = UVar7.y;
						left.z = UVar7.z;
						UnityEngine_Camera.GetStereoViewMatrix(&UStack_e0,__this_00,1);
						UStack_a0.m20 = UStack_e0.m20;
						UStack_a0.m30 = UStack_e0.m30;
						UStack_a0.m00 = UStack_e0.m00;
						UStack_a0.m10 = UStack_e0.m10;
						UStack_a0.m21 = UStack_e0.m21;
						UStack_a0.m31 = UStack_e0.m31;
						UStack_a0.m01 = UStack_e0.m01;
						UStack_a0.m11 = UStack_e0.m11;
						UStack_a0.m22 = UStack_e0.m22;
						UStack_a0.m32 = UStack_e0.m32;
						UStack_a0.m02 = UStack_e0.m02;
						UStack_a0.m12 = UStack_e0.m12;
						UStack_a0.m23 = UStack_e0.m23;
						UStack_a0.m33 = UStack_e0.m33;
						UStack_a0.m03 = UStack_e0.m03;
						UStack_a0.m13 = UStack_e0.m13;
						UnityEngine_Matrix4x4.get_inverse(&UStack_e0,&UStack_a0);
						UStack_a0.m20 = UStack_e0.m20;
						UStack_a0.m30 = UStack_e0.m30;
						UStack_a0.m00 = UStack_e0.m00;
						UStack_a0.m10 = UStack_e0.m10;
						UStack_a0.m21 = UStack_e0.m21;
						UStack_a0.m31 = UStack_e0.m31;
						UStack_a0.m01 = UStack_e0.m01;
						UStack_a0.m11 = UStack_e0.m11;
						UStack_a0.m22 = UStack_e0.m22;
						UStack_a0.m32 = UStack_e0.m32;
						UStack_a0.m02 = UStack_e0.m02;
						UStack_a0.m12 = UStack_e0.m12;
						UStack_a0.m23 = UStack_e0.m23;
						UStack_a0.m33 = UStack_e0.m33;
						UStack_a0.m03 = UStack_e0.m03;
						UStack_a0.m13 = UStack_e0.m13;
						UVar7 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_a0,UnityEngine_Vector3.zeroVector);
						right.x = UVar7.x;
						right.y = UVar7.y;
						right.z = UVar7.z;
						fVar4 = left.x;
						fVar5 = left.y;
						fVar6 = left.z;
						UVar7 = UnityEngine_Transform.get_position(this);
						fVar4 = fVar4 - UVar7.x;
						fVar5 = fVar5 - UVar7.y;
						fVar6 = fVar6 - UVar7.z;
						if ((fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < 0.01) && (fVar4 = right.x, fVar5 = right.y, fVar6 = right.z, UVar7 = UnityEngine_Transform.get_position(this), fVar4 = fVar4 - UVar7.x, fVar5 = fVar5 - UVar7.y, fVar6 = fVar6 - UVar7.z, fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < 0.01)) {
							return true;
						}
					}
				}
				UVar7 = UnityEngine_Transform.get_position(this);
				UVar8 = UnityEngine_Transform.get_right(this);
				left.x = UVar7.x - UVar8.x * 0.032;
				left.y = UVar7.y - UVar8.y * 0.032;
				left.z = UVar7.z - UVar8.z * 0.032;
				UVar7 = UnityEngine_Transform.get_position(this);
				UVar8 = UnityEngine_Transform.get_right(this);
				fVar4 = UVar7.x + UVar8.x * 0.032;
				fVar5 = UVar7.y + UVar8.y * 0.032;
				fVar6 = UVar7.z + UVar8.z * 0.032;
				goto LAB_028ced54;
			}
			UVar7 = System_Nullable<Vector3>.get_Value(&pWVar2.TestRight, Method_System_Nullable<Vector3>_get_Value__);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		else {
			fVar5 = (pWVar2.TestLeft).value.y;
			fVar6 = (pWVar2.TestLeft).value.z;
			fVar4 = (pWVar2.TestLeft).value.x;
		}
		left.x = fVar4;
		left.y = fVar5;
		left.z = fVar6;
		pWVar2 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
		if ((pWVar2.TestRight).hasValue == false) {
			UVar7 = System_Nullable<Vector3>.get_Value(&pWVar2.TestLeft, Method_System_Nullable<Vector3>_get_Value__);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		else {
			fVar5 = (pWVar2.TestRight).value.y;
			fVar6 = (pWVar2.TestRight).value.z;
			fVar4 = (pWVar2.TestRight).value.x;
		}
		LAB_028ced54:
		right.x = fVar4;
		right.y = fVar5;
		right.z = fVar6;
		return true;
	}

	public static float Weight(Vector3 rear, Vector3 point, float fullAngle, float maxAngle, out Vector3 eye, out Vector3 eyeDir)
	{
		UnityEngine_Vector3_o axis;
		float fVar1;

		axis.y = point.y - rear.y;
		axis.x = point.x - rear.x;
		axis.z = point.z - rear.z;
		fVar1 = Wardraft_Weapons_SightEye.Weight(rear,point,axis,maxAngle,fullAngle,eye,eyeDir,method);
		return fVar1;
	}

	public static float Weight(Vector3 rear, Vector3 point, Vector3 axis, float fullAngle, float maxAngle, out Vector3 eye, out Vector3 eyeDir)
	{
		UnityEngine_Vector3_o axis_00;
		UnityEngine_Vector3_o axis_01;
		UnityEngine_Vector3_o e;
		undefined8 uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o e_00;
		float in_stack_00000018;
		UnityEngine_Vector3_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		float afStack_48 [2];

		afStack_48[0] = 0.0;
		afStack_48[1] = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar14 = axis.z * axis.z + axis.x * axis.x + axis.y * axis.y;
		fVar7 = (pUVar4.zeroVector).x;
		fVar9 = (pUVar4.zeroVector).y;
		fVar12 = (pUVar4.zeroVector).z;
		eyeDir.x = fVar7;
		eyeDir.y = fVar9;
		eyeDir.z = fVar12;
		eye.x = fVar7;
		eye.y = fVar9;
		eye.z = fVar12;
		fVar7 = 0.0;
		if ((1e-08 <= fVar14) && (bVar2 = Wardraft_Weapons_SightEye.Get(&UStack_a0,&UStack_b0,method), fVar7 = 0.0, bVar2)) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar14 = SQRT(fVar14);
			if (fVar14 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar7 = (pUVar4.zeroVector).x;
				fVar9 = (pUVar4.zeroVector).y;
				fVar14 = (pUVar4.zeroVector).z;
			}
			else {
				fVar7 = axis.x / fVar14;
				fVar9 = axis.y / fVar14;
				fVar14 = axis.z / fVar14;
			}
			fVar15 = UStack_a0.z;
			uVar1 = UStack_a0._0_8_;
			eyeDir.x = fVar7;
			eyeDir.y = fVar9;
			eyeDir.z = fVar14;
			axis_00.y = fVar9;
			axis_00.x = fVar7;
			axis_00.z = fVar14;
			e_00.z = UStack_a0.z;
			e_00.x = UStack_a0.x;
			e_00.y = UStack_a0.y;
			bVar2 = Wardraft_Weapons_SightEye.Eye(e_00,rear,point,axis_00,in_stack_00000018,afStack_48 + 1,&UStack_c0,method);
			fVar12 = UStack_b0.z;
			uVar8 = UStack_b0._0_8_;
			e.z = UStack_b0.z;
			e.x = UStack_b0.x;
			e.y = UStack_b0.y;
			axis_01.y = fVar9;
			axis_01.x = fVar7;
			axis_01.z = fVar14;
			bVar3 = Wardraft_Weapons_SightEye.Eye(e,rear,point,axis_01,in_stack_00000018,afStack_48,&UStack_d0,method);
			if ((bVar2) || (fVar7 = 0.0, bVar3)) {
				fVar14 = afStack_48[0];
				fVar7 = afStack_48[1];
				if (!bVar2) {
					fVar7 = 180.0;
				}
				fVar9 = afStack_48[0];
				if (!bVar3) {
					fVar9 = 180.0;
				}
				if (fVar9 <= fVar7) {
					fVar7 = fVar9;
				}
				fVar9 = 0.0;
				fVar10 = 0.0;
				if (afStack_48[1] < in_stack_00000018 && ((bVar2 ^ 0xffU) & 1) == 0) {
					fVar10 = (in_stack_00000018 - afStack_48[1]) / (in_stack_00000018 - maxAngle);
					if (fVar10 < 0.0) {
						fVar10 = 0.0;
					}
					fVar10 = fVar10 * fVar10 * (3.0 - (fVar10 + fVar10));
				}
				if (afStack_48[0] < in_stack_00000018 && ((bVar3 ^ 0xffU) & 1) == 0) {
					fVar9 = in_stack_00000018 - maxAngle;
					if (in_stack_00000018 - maxAngle <= 0.0001) {
						fVar9 = 0.0001;
					}
					fVar9 = (in_stack_00000018 - afStack_48[0]) / fVar9;
					if (fVar9 < 0.0) {
						fVar9 = 0.0;
					}
					fVar9 = fVar9 * fVar9 * (3.0 - (fVar9 + fVar9));
				}
				fVar5 = (float)func_0x05699b80(-(afStack_48[1] - fVar7));
				fVar7 = (float)func_0x05699b80(-(fVar14 - fVar7));
				fVar14 = fVar5 * fVar10 + fVar7 * fVar9;
				fVar7 = 0.0;
				if (1e-06 < fVar14) {
					fVar14 = (fVar5 * fVar10) / fVar14;
					fVar13 = 1.0 - fVar14;
					eye.x = (float)uVar1 * fVar14 + (float)uVar8 * fVar13;
					eye.y = SUB84(uVar1,4) * fVar14 + SUB84(uVar8,4) * fVar13;
					eye.z = fVar15 * fVar14 + fVar12 * fVar13;
					fVar12 = UStack_c0.x;
					fVar5 = UStack_c0.y;
					fVar15 = fVar14 * UStack_c0.z;
					fVar6 = UStack_d0.x;
					fVar11 = UStack_d0.y;
					fVar16 = fVar13 * UStack_d0.z;
					fVar12 = fVar12 * fVar14 + fVar6 * fVar13;
					fVar5 = fVar5 * fVar14 + fVar11 * fVar13;
					fVar15 = fVar15 + fVar16;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar15 * fVar15 + fVar12 * fVar12 + fVar5 * fVar5);
					if (fVar6 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar8._0_4_ = (pUVar4.zeroVector).x;
						uVar8._4_4_ = (pUVar4.zeroVector).y;
						fVar15 = (pUVar4.zeroVector).z;
					}
					else {
						uVar8 = CONCAT44(fVar5 / fVar6,fVar12 / fVar6);
						fVar15 = fVar15 / fVar6;
					}
					eyeDir.x = (float)(int)uVar8;
					eyeDir.y = (float)(int)((ulong)uVar8 >> 0x20);
					fVar14 = fVar10 * fVar14 + fVar9 * fVar13;
					eyeDir.z = fVar15;
					if ((0.0 <= fVar14) && (fVar7 = fVar14, 1.0 < fVar14)) {
						fVar7 = 1.0;
					}
				}
			}
		}
		return fVar7;
	}

	public static float Weight(SightEye.EyePick pick, Vector3 rear, Vector3 point, Vector3 axis, float fullAngle, float maxAngle, out Vector3 eye, out Vector3 eyeDir)
	{
		UnityEngine_Vector3_o axis_00;
		UnityEngine_Vector3_o axis_01;
		UnityEngine_Vector3_o e;
		UnityEngine_Vector3_o axis_02;
		undefined1 auVar1 [8];
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Vector3_o *extraout_x1;
		UnityEngine_Vector3_o *extraout_x1_00;
		UnityEngine_Vector3_o *extraout_x1_01;
		UnityEngine_Vector3_o *extraout_x1_02;
		UnityEngine_Vector3_o *extraout_x1_03;
		UnityEngine_Vector3_o *method_00;
		UnityEngine_Vector3_o *method_01;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o e_00;
		float in_stack_00000018;
		UnityEngine_Vector3_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		float fVar18;
		undefined1 auStack_a0 [8];
		ulong uStack_98;
		ulong uStack_90;
		undefined8 uStack_88;

		uStack_90 = (ulong)(uint)axis.y;
		auStack_a0 = (undefined1  [8])(ulong)(uint)axis.x;
		uStack_98 = 0;
		uStack_88 = 0;
		method_00 = eye;
		method_01 = eyeDir;
		fVar14 = axis.z * axis.z + auStack_a0._0_4_ * auStack_a0._0_4_ + (float)uStack_90 * (float)uStack_90;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar6 = (pUVar5.zeroVector).y;
		fVar12 = (pUVar5.zeroVector).z;
		eye.x = (pUVar5.zeroVector).x;
		eye.y = fVar6;
		eye.z = fVar12;
		if (fVar14 <= 0.0) {
			fVar6 = auStack_a0._0_4_;
			fVar12 = (float)uStack_90;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar7._0_4_ = (pUVar5.forwardVector).x;
			uVar7._4_4_ = (pUVar5.forwardVector).y;
			fVar14 = (pUVar5.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			fVar6 = auStack_a0._0_4_;
			fVar12 = (float)uStack_90;
			fVar14 = SQRT(fVar14);
			if (fVar14 <= 1e-05) {
				fVar6 = auStack_a0._0_4_;
				fVar12 = (float)uStack_90;
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar7._0_4_ = (pUVar5.zeroVector).x;
				uVar7._4_4_ = (pUVar5.zeroVector).y;
				fVar14 = (pUVar5.zeroVector).z;
			}
			else {
				uVar7 = CONCAT44(fVar12 / fVar14,fVar6 / fVar14);
				fVar14 = axis.z / fVar14;
			}
		}
		eyeDir.x = (float)(int)uVar7;
		eyeDir.y = (float)(int)((ulong)uVar7 >> 0x20);
		eyeDir.z = fVar14;
		if (pick != null) {
			axis_02.y = fVar12;
			axis_02.x = fVar6;
			axis_02.z = axis.z;
			iVar4 = Wardraft_Weapons_SightEye_EyePick.Update(pick,rear,point,axis_02,method_00);
			fVar6 = 0.0;
			if ((-1 < iVar4) && (fVar6 = 0.0, pick._Angle_k__BackingField < in_stack_00000018)) {
				fVar14 = (pick._AimEye_k__BackingField).y;
				fVar12 = (pick._AimEye_k__BackingField).z;
				eye.x = (pick._AimEye_k__BackingField).x;
				eye.y = fVar14;
				eye.z = fVar12;
				fVar14 = (pick._Dir_k__BackingField).y;
				fVar12 = (pick._Dir_k__BackingField).z;
				eyeDir.x = (pick._Dir_k__BackingField).x;
				eyeDir.y = fVar14;
				eyeDir.z = fVar12;
				if (pick._Angle_k__BackingField < in_stack_00000018) {
					fVar14 = (in_stack_00000018 - pick._Angle_k__BackingField) / (in_stack_00000018 - maxAngle);
					fVar6 = fVar14;
					if (1.0 < fVar14) {
						fVar6 = 1.0;
					}
					if (fVar14 < 0.0) {
						fVar6 = 0.0;
					}
					fVar6 = fVar6 * fVar6 * (3.0 - (fVar6 + fVar6));
				}
			}
			return fVar6;
		}
		uStack_98 = uStack_98 & 0xffffffff00000000;
		auStack_a0._0_4_ = 0.0;
		auStack_a0._4_4_ = 0.0;
		fVar18 = 0.0;
		fVar14 = 0.0;
		fVar16 = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar15 = axis.z * axis.z + fVar6 * fVar6 + fVar12 * fVar12;
		fVar8 = (pUVar5.zeroVector).x;
		fVar10 = (pUVar5.zeroVector).y;
		fVar11 = (pUVar5.zeroVector).z;
		eyeDir.x = fVar8;
		eyeDir.y = fVar10;
		eyeDir.z = fVar11;
		eye.x = fVar8;
		eye.y = fVar10;
		eye.z = fVar11;
		fVar8 = 0.0;
		if ((1e-08 <= fVar15) && (bVar2 = Wardraft_Weapons_SightEye.Get(auStack_a0, &stack0xffffffffffffff50,method_01), fVar8 = 0.0, bVar2)) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar15);
			if (fVar15 <= 1e-05) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar6 = (pUVar5.zeroVector).x;
				fVar12 = (pUVar5.zeroVector).y;
				fVar15 = (pUVar5.zeroVector).z;
			}
			else {
				fVar6 = fVar6 / fVar15;
				fVar12 = fVar12 / fVar15;
				fVar15 = axis.z / fVar15;
			}
			auVar1 = auStack_a0;
			eyeDir.x = fVar6;
			eyeDir.y = fVar12;
			eyeDir.z = fVar15;
			fVar10 = (float)uStack_98;
			axis_00.y = fVar12;
			axis_00.x = fVar6;
			axis_00.z = fVar15;
			e_00.z = (float)uStack_98;
			e_00.x = (float)auStack_a0._0_4_;
			e_00.y = (float)auStack_a0._4_4_;
			bVar2 = Wardraft_Weapons_SightEye.Eye(e_00,rear,point,axis_00,in_stack_00000018,(float *)&stack0xffffffffffffffbc, &UStack_c0,method_01);
			e.y = fVar16;
			e.x = fVar14;
			e.z = fVar18;
			axis_01.y = fVar12;
			axis_01.x = fVar6;
			axis_01.z = fVar15;
			bVar3 = Wardraft_Weapons_SightEye.Eye(e,rear,point,axis_01,in_stack_00000018,(float *)&stack0xffffffffffffffb8, &UStack_d0,method_01);
			if ((bVar2) || (fVar8 = 0.0, bVar3)) {
				fVar6 = 0.0;
				if (!bVar2) {
					fVar6 = 180.0;
				}
				fVar12 = 0.0;
				if (!bVar3) {
					fVar12 = 180.0;
				}
				if (fVar12 <= fVar6) {
					fVar6 = fVar12;
				}
				fVar12 = 0.0;
				fVar15 = 0.0;
				if (0.0 < in_stack_00000018 && ((bVar2 ^ 0xffU) & 1) == 0) {
					fVar8 = (in_stack_00000018 - 0.0) / (in_stack_00000018 - maxAngle);
					if (fVar8 < 0.0) {
						fVar8 = 0.0;
					}
					fVar15 = fVar8 * fVar8 * (3.0 - (fVar8 + fVar8));
				}
				if (0.0 < in_stack_00000018 && ((bVar3 ^ 0xffU) & 1) == 0) {
					fVar12 = in_stack_00000018 - maxAngle;
					if (in_stack_00000018 - maxAngle <= 0.0001) {
						fVar12 = 0.0001;
					}
					fVar12 = (in_stack_00000018 - 0.0) / fVar12;
					if (fVar12 < 0.0) {
						fVar12 = 0.0;
					}
					fVar12 = fVar12 * fVar12 * (3.0 - (fVar12 + fVar12));
				}
				fVar11 = (float)func_0x05699b80(-(0.0 - fVar6));
				fVar6 = (float)func_0x05699b80(-(0.0 - fVar6));
				fVar6 = fVar11 * fVar15 + fVar6 * fVar12;
				fVar8 = 0.0;
				if (1e-06 < fVar6) {
					fVar6 = (fVar11 * fVar15) / fVar6;
					fVar13 = 1.0 - fVar6;
					eye.x = auVar1._0_4_ * fVar6 + fVar14 * fVar13;
					eye.y = auVar1._4_4_ * fVar6 + fVar16 * fVar13;
					eye.z = fVar10 * fVar6 + fVar18 * fVar13;
					fVar14 = UStack_c0.x;
					fVar18 = UStack_c0.y;
					fVar16 = fVar6 * UStack_c0.z;
					fVar10 = UStack_d0.x;
					fVar11 = UStack_d0.y;
					fVar17 = fVar13 * UStack_d0.z;
					fVar14 = fVar14 * fVar6 + fVar10 * fVar13;
					fVar18 = fVar18 * fVar6 + fVar11 * fVar13;
					fVar16 = fVar16 + fVar17;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar10 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar18 * fVar18);
					if (fVar10 <= 1e-05) {
						pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar9._0_4_ = (pUVar5.zeroVector).x;
						uVar9._4_4_ = (pUVar5.zeroVector).y;
						fVar16 = (pUVar5.zeroVector).z;
					}
					else {
						uVar9 = CONCAT44(fVar18 / fVar10,fVar14 / fVar10);
						fVar16 = fVar16 / fVar10;
					}
					eyeDir.x = (float)(int)uVar9;
					eyeDir.y = (float)(int)((ulong)uVar9 >> 0x20);
					fVar6 = fVar15 * fVar6 + fVar12 * fVar13;
					eyeDir.z = fVar16;
					if ((0.0 <= fVar6) && (fVar8 = fVar6, 1.0 < fVar6)) {
						fVar8 = 1.0;
					}
				}
			}
		}
		return fVar8;
	}

	public static bool AimThroughSights(Vector3 rear, Vector3 front, out Vector3 eye, out Vector3 direction)
	{
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float t;
		undefined8 uVar2;
		float fVar3;
		float in_s7;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o a;

		fVar4 = front.x - rear.x;
		fVar5 = front.y - rear.y;
		fVar6 = front.z - rear.z;
		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UVar7.y = fVar5;
		UVar7.x = fVar4;
		UVar7.z = fVar6;
		t = Wardraft_Weapons_SightEye.Weight(rear,front,UVar7,in_s7,2.5,eye,&UStack_60,method);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
		if (fVar3 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar1.zeroVector).x;
			fVar5 = (pUVar1.zeroVector).y;
			fVar6 = (pUVar1.zeroVector).z;
		}
		else {
			fVar4 = fVar4 / fVar3;
			fVar5 = fVar5 / fVar3;
			fVar6 = fVar6 / fVar3;
		}
		if (0.0 < t) {
			b.z = UStack_60.z;
			b.x = UStack_60.x;
			b.y = UStack_60.y;
			a.y = fVar5;
			a.x = fVar4;
			a.z = fVar6;
			UVar7 = UnityEngine_Vector3.Slerp(a,b,t);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
			if (1e-05 < fVar3) {
				uVar2 = CONCAT44(fVar5 / fVar3,fVar4 / fVar3);
				fVar6 = fVar6 / fVar3;
				goto LAB_028cfd10;
			}
		}
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar2._0_4_ = (pUVar1.zeroVector).x;
		uVar2._4_4_ = (pUVar1.zeroVector).y;
		fVar6 = (pUVar1.zeroVector).z;
		LAB_028cfd10:
		direction.x = (float)(int)uVar2;
		direction.y = (float)(int)((ulong)uVar2 >> 0x20);
		direction.z = fVar6;
		return 0.0 < t;
	}

	public static float Cone(float ang, float full, float max)
	{
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if (ang < max) {
			fVar2 = max - full;
			if (max - full <= 0.0001) {
				fVar2 = 0.0001;
			}
			fVar2 = (max - ang) / fVar2;
			fVar1 = fVar2;
			if (1.0 < fVar2) {
				fVar1 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar1 = 0.0;
			}
			fVar2 = fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
		}
		return fVar2;
	}

	private static bool Eye(Vector3 e, Vector3 rear, Vector3 point, Vector3 axis, float maxAngle, out float ang, out Vector3 dir)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		*ang = 180.0;
		fVar6 = (rear.z - e.z) * axis.z + (rear.x - e.x) * axis.x + (rear.y - e.y) * axis.y;
		bVar1 = false;
		dir.x = axis.x;
		dir.y = axis.y;
		dir.z = axis.z;
		if ((0.005 < fVar6) && (fVar6 <= 1.0)) {
			fVar6 = point.x - e.x;
			fVar8 = point.y - e.y;
			fVar7 = point.z - e.z;
			fVar9 = fVar7 * fVar7 + fVar6 * fVar6 + fVar8 * fVar8;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = SQRT(fVar9 * (axis.z * axis.z + axis.x * axis.x + axis.y * axis.y));
			fVar5 = 0.0;
			if (1e-15 <= fVar3) {
				fVar3 = (fVar7 * axis.z + fVar6 * axis.x + fVar8 * axis.y) / fVar3;
				if (fVar3 < -1.0) {
					fVar3 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar4 = (double)FUN_05699c10((double)fVar3);
				fVar5 = (float)dVar4 * 57.29578;
			}
			*ang = fVar5;
			if (maxAngle <= fVar5) {
				bVar1 = false;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = SQRT(fVar9);
				if (fVar9 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar6 = (pUVar2.zeroVector).x;
					fVar8 = (pUVar2.zeroVector).y;
					fVar7 = (pUVar2.zeroVector).z;
				}
				else {
					fVar6 = fVar6 / fVar9;
					fVar8 = fVar8 / fVar9;
					fVar7 = fVar7 / fVar9;
				}
				bVar1 = true;
				dir.x = fVar6;
				dir.y = fVar8;
				dir.z = fVar7;
			}
		}
		return bVar1;
	}
}

