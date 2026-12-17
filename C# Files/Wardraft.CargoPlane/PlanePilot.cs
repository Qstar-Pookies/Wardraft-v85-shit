// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum PlanePilot.Kind // TypeDefIndex: 308
{
	// Fields
	public byte value__; // 0x0
	public const PlanePilot.Kind Reach = 0;
	public const PlanePilot.Kind Look = 1;
}

// Namespace: 
private struct PlanePilot.Act // TypeDefIndex: 309
{
	// Fields
	public float start; // 0x0
	public float length; // 0x4
	public PlanePilot.Kind kind; // 0x8
	public byte hand; // 0x9
	public byte target; // 0xA
	public byte presses; // 0xB
	public float yaw; // 0xC
	public float pitch; // 0x10

	// Methods

	public void .ctor(float s, float l, PlanePilot.Kind k, byte h, byte t, byte p, float y = 0, float pi = 0)
	{
		this.start = s;
		this.length = l;
		this.kind = k;
		this.hand = h;
		this.target = t;
		this.presses = p;
		this.yaw = y;
		this.pitch = pi;
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public class PlanePilot : MonoBehaviour // TypeDefIndex: 310
{
	// Fields
	public const float LoopSeconds = 96;
	[Header("Rig + its targets")]
	public PlayerModelRig rig; // 0x20
	public Transform headTarget; // 0x28
	public Transform leftTarget; // 0x30
	public Transform rightTarget; // 0x38
	[Tooltip("Rest pose of the eyes (forward = straight ahead out of the windshield).")]
	public Transform eyesRest; // 0x40
	[Header("Controls")]
	public Transform yoke; // 0x48
	[Header("Controls")]
	public Transform yokeMirror; // 0x50
	[Header("Controls")]
	public Transform gripL; // 0x58
	[Header("Controls")]
	public Transform gripR; // 0x60
	[Tooltip("Reach points (fingertip spots, forward = the press direction): 0 overhead A, 1 overhead B, 2 left console, 3 pedestal, 4 throttles.")]
	public Transform[] reach; // 0x68
	[Tooltip("Fingertip ahead of the 'controller' when pointing (m).")]
	public float fingertipReach; // 0x70
	private static readonly PlanePilot.Act[] Acts; // 0x0
	private Vector3 yokePos; // 0x74
	private Vector3 mirrorPos; // 0x80
	private Quaternion yokeRot; // 0x8C
	private Quaternion mirrorRot; // 0x9C

	// Methods

	private void Awake()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Quaternion_o UVar4;

		pUVar2 = this.yoke;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.yoke == null) goto LAB_02cd0bb4;
			UVar3 = UnityEngine_Transform.get_localPosition(this.yoke);
			pUVar2 = this.yoke;
			(this.yokePos).x = UVar3.x;
			(this.yokePos).y = UVar3.y;
			(this.yokePos).z = UVar3.z;
			if (pUVar2 == null) goto LAB_02cd0bb4;
			UVar4 = UnityEngine_Transform.get_localRotation(pUVar2);
			(this.yokeRot).x = UVar4.x;
			(this.yokeRot).y = UVar4.y;
			(this.yokeRot).z = UVar4.z;
			(this.yokeRot).w = UVar4.w;
		}
		pUVar2 = this.yokeMirror;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		if (this.yokeMirror != null) {
			UVar3 = UnityEngine_Transform.get_localPosition(this.yokeMirror);
			pUVar2 = this.yokeMirror;
			(this.mirrorPos).x = UVar3.x;
			(this.mirrorPos).y = UVar3.y;
			(this.mirrorPos).z = UVar3.z;
			if (pUVar2 != null) {
				UVar4 = UnityEngine_Transform.get_localRotation(pUVar2);
				(this.mirrorRot).x = UVar4.x;
				(this.mirrorRot).y = UVar4.y;
				(this.mirrorRot).z = UVar4.z;
				(this.mirrorRot).w = UVar4.w;
				return;
			}
		}
		LAB_02cd0bb4:
		ThrowNullReferenceException();
	}

	private static float W(float t, float s, float l, float ramp)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar3 = t - s;
		fVar1 = 0.0;
		if ((0.0 < fVar3) && (fVar3 < l)) {
			fVar2 = fVar3 / ramp;
			fVar1 = fVar2;
			if (1.0 < fVar2) {
				fVar1 = 1.0;
			}
			fVar3 = (l - fVar3) / ramp;
			if (fVar2 < 0.0) {
				fVar1 = 0.0;
			}
			fVar2 = fVar3;
			if (1.0 < fVar3) {
				fVar2 = 1.0;
			}
			if (fVar3 < 0.0) {
				fVar2 = 0.0;
			}
			if (fVar2 <= fVar1) {
				fVar1 = fVar2;
			}
			fVar1 = fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
		}
		return fVar1;
	}

	private static float Wave(float t, int cycles, float phase)
	{
		float fVar1;

		fVar1 = (t / 96.0) * (float)cycles * 3.1415927;
		fVar1 = (float)sinf(fVar1 + fVar1 + phase);
		return fVar1;
	}

	private void LateUpdate()
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		undefined1 auVar7 [12];
		undefined1 auVar8 [12];
		ulonglong uVar9;
		uint uVar10;
		bool bVar11;
		Wardraft_CargoPlane_PlanePilot_c *method_00;
		Wardraft_Player_FingerCurl_o *pWVar12;
		MethodInfo *extraout_x1;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_CargoPlane_PlanePilot_Act_array *pWVar14;
		UnityEngine_Transform_array *pUVar15;
		uint uVar16;
		UnityEngine_Transform_o *pUVar17;
		uint uVar18;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o *pUVar19;
		uint uVar20;
		long lVar21;
		ulong uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		double dVar31;
		undefined4 uVar32;
		undefined4 uVar34;
		ulong uVar33;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		undefined8 uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Quaternion_o UVar55;
		UnityEngine_Quaternion_o UVar56;
		UnityEngine_Vector3_o point;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		float fStack_100;
		float fStack_fc;
		float fStack_f4;

		pUVar17 = this.eyesRest;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar11 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar11) {
			return;
		}
		pUVar17 = this.headTarget;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar11) {
			return;
		}
		dVar31 = UnityEngine_Time.get_timeAsDouble();
		dVar31 = (double)FUN_05699bd0(dVar31,0x4058000000000000);
		fVar46 = (float)dVar31;
		if ((Wardraft_CargoPlane_PlanePilot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar35 = fVar46 / 96.0;
		fVar23 = fVar35 * 3.0 * 3.1415927;
		fVar23 = fVar23 + fVar23;
		fVar24 = (float)func_0x05699af0(fVar23 + 0.3);
		fVar25 = fVar35 * 7.0 * 3.1415927;
		fVar25 = (float)func_0x05699af0(fVar25 + fVar25 + 2.1);
		fVar26 = fVar35 * 17.0 * 3.1415927;
		fVar26 = (float)func_0x05699af0(fVar26 + fVar26 + 0.9);
		fVar27 = fVar35 * 4.0 * 3.1415927;
		fVar27 = (float)func_0x05699af0(fVar27 + fVar27 + 1.0);
		fVar28 = fVar35 * 11.0 * 3.1415927;
		fVar28 = (float)func_0x05699af0(fVar28 + fVar28 + 0.2);
		pUVar17 = this.yoke;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar24 = fVar26 * 0.6 + fVar24 * 2.6 + fVar25 * 1.4;
		fVar25 = fVar27 * 0.01 + fVar28 * 0.004;
		bVar11 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar11) {
			pUVar17 = this.yoke;
			fVar40 = (this.yokeRot).x;
			fVar45 = (this.yokeRot).y;
			fVar44 = (this.yokeRot).z;
			fVar47 = (this.yokeRot).w;
			auVar5._4_8_ = 0;
			auVar5._0_4_ = fVar24 * 0.017453292;
			UVar55 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar5 << 0x40));
			fVar41 = UVar55.w;
			fVar28 = UVar55.z;
			fVar27 = UVar55.y;
			fVar26 = UVar55.x;
			if (pUVar17 == null) goto LAB_02cd18b0;
			UVar55.w = ((fVar47 * fVar41 - fVar40 * fVar26) - fVar45 * fVar27) - fVar44 * fVar28;
			UVar55.z = (fVar40 * fVar27 + fVar47 * fVar28 + fVar44 * fVar41) - fVar45 * fVar26;
			UVar55.y = (fVar44 * fVar26 + fVar47 * fVar27 + fVar45 * fVar41) - fVar40 * fVar28;
			UVar55.x = (fVar45 * fVar28 + fVar47 * fVar26 + fVar40 * fVar41) - fVar44 * fVar27;
			UnityEngine_Transform.set_localRotation(pUVar17,UVar55);
			pUVar17 = this.yoke;
			fVar26 = (this.yokePos).x;
			fVar27 = (this.yokePos).y;
			fVar28 = (this.yokePos).z;
			auVar6._4_8_ = 0;
			auVar6._0_4_ = fVar25;
			UVar49 = UnityEngine_Quaternion.op_Multiply(this.yokeRot,(UnityEngine_Vector3_o)(auVar6 << 0x40));
			if (pUVar17 == null) goto LAB_02cd18b0;
			UVar50.z = fVar28 + UVar49.z;
			UVar50.y = fVar27 + UVar49.y;
			UVar50.x = fVar26 + UVar49.x;
			UnityEngine_Transform.set_localPosition(pUVar17,UVar50);
		}
		pUVar17 = this.yokeMirror;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar11) {
			pUVar17 = this.yokeMirror;
			fVar41 = (this.mirrorRot).x;
			fVar44 = (this.mirrorRot).y;
			fVar40 = (this.mirrorRot).z;
			fVar45 = (this.mirrorRot).w;
			auVar7._4_8_ = 0;
			auVar7._0_4_ = fVar24 * 0.017453292;
			UVar55 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar7 << 0x40));
			fVar28 = UVar55.w;
			fVar27 = UVar55.z;
			fVar26 = UVar55.y;
			fVar24 = UVar55.x;
			if (pUVar17 == null) goto LAB_02cd18b0;
			UVar56.w = ((fVar45 * fVar28 - fVar41 * fVar24) - fVar44 * fVar26) - fVar40 * fVar27;
			UVar56.z = (fVar41 * fVar26 + fVar45 * fVar27 + fVar40 * fVar28) - fVar44 * fVar24;
			UVar56.y = (fVar40 * fVar24 + fVar45 * fVar26 + fVar44 * fVar28) - fVar41 * fVar27;
			UVar56.x = (fVar44 * fVar27 + fVar45 * fVar24 + fVar41 * fVar28) - fVar40 * fVar26;
			UnityEngine_Transform.set_localRotation(pUVar17,UVar56);
			pUVar17 = this.yokeMirror;
			fVar24 = (this.mirrorPos).x;
			fVar26 = (this.mirrorPos).y;
			fVar27 = (this.mirrorPos).z;
			auVar8._4_8_ = 0;
			auVar8._0_4_ = fVar25;
			UVar49 = UnityEngine_Quaternion.op_Multiply(this.mirrorRot,(UnityEngine_Vector3_o)(auVar8 << 0x40));
			if (pUVar17 == null) goto LAB_02cd18b0;
			UVar51.z = fVar27 + UVar49.z;
			UVar51.y = fVar26 + UVar49.y;
			UVar51.x = fVar24 + UVar49.x;
			UnityEngine_Transform.set_localPosition(pUVar17,UVar51);
		}
		if ((Wardraft_CargoPlane_PlanePilot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar23 = (float)func_0x05699af0(fVar23 + 0.4);
		fVar24 = fVar35 * 5.0 * 3.1415927;
		fVar25 = fVar35 * 8.0 * 3.1415927;
		fVar26 = fVar25 + fVar25 + 1.3;
		fVar25 = (float)func_0x05699af0(fVar26);
		fVar24 = (float)func_0x05699af0(CONCAT44(fVar26,fVar24 + fVar24 + 0.1));
		fVar26 = fVar35 * 13.0 * 3.1415927;
		fVar27 = fVar35 * 19.0 * 3.1415927;
		fVar28 = fVar27 + fVar27 + 2.6;
		fVar27 = (float)func_0x05699af0(fVar28);
		fVar26 = (float)func_0x05699af0(CONCAT44(fVar28,fVar26 + fVar26 + 1.9));
		if (this.eyesRest != null) {
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_f4 = (pUVar13.zeroVector).y;
			fStack_100 = (pUVar13.zeroVector).z;
			fStack_fc = (pUVar13.zeroVector).x;
			fVar40 = fVar26 * 0.5 + fVar24 * 1.4 + 2.0;
			fVar44 = fVar27 * 0.7 + fVar25 * 1.8 + fVar23 * 3.2;
			UVar49 = UnityEngine_Transform.get_position(this.eyesRest);
			fVar41 = UVar49.z;
			fVar28 = UVar49.y;
			fVar27 = UVar49.x;
			fVar23 = 0.0;
			lVar21 = 0;
			fVar26 = 0.0;
			uVar22 = 0;
			uVar16 = 0xffffffff;
			uVar18 = 0xffffffff;
			fVar25 = 0.0;
			fVar24 = 0.0;
			do {
				if ((Wardraft_CargoPlane_PlanePilot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_CargoPlane_PlanePilot.Acts;
				if (pWVar14 == null) break;
				uVar9 = pWVar14.Length;
				if ((Wardraft_CargoPlane_PlanePilot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((long)(int)uVar9 <= (long)uVar22) {
					pUVar17 = this.eyesRest;
					if (pUVar17 != null) {
						pUVar19 = this.headTarget;
						fVar46 = fVar35 * 24.0 * 3.1415927;
						fVar46 = (float)func_0x05699af0(fVar46 + fVar46 + 0.0);
						UVar49 = UnityEngine_Transform.get_up(pUVar17);
						if (this.eyesRest != null) {
							UVar55 = UnityEngine_Transform.get_rotation(this.eyesRest);
							fVar36 = UVar55.w;
							fVar42 = UVar55.z;
							fVar47 = UVar55.y;
							fVar45 = UVar55.x;
							fVar35 = fVar35 * 6.0 * 3.1415927;
							fVar35 = (float)func_0x05699af0(fVar35 + fVar35 + 0.7);
							UVar52.x = fVar40 * 0.017453292;
							UVar52.z = fVar35 * 1.5 * 0.017453292;
							UVar52.y = fVar44 * 0.017453292;
							UVar55 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar52);
							fVar29 = UVar55.w;
							fVar44 = UVar55.z;
							fVar40 = UVar55.y;
							fVar35 = UVar55.x;
							if (pUVar19 != null) {
								fVar46 = fVar46 * 0.004;
								UVar53.z = fVar41 + fStack_100 + fVar46 * UVar49.z;
								UVar53.x = fVar27 + fStack_fc + fVar46 * UVar49.x;
								rotation.w = ((fVar36 * fVar29 - fVar45 * fVar35) - fVar47 * fVar40) - fVar42 * fVar44;
								rotation.y = (fVar42 * fVar35 + fVar36 * fVar40 + fVar47 * fVar29) - fVar45 * fVar44;
								rotation.z = (fVar45 * fVar40 + fVar36 * fVar44 + fVar42 * fVar29) - fVar47 * fVar35;
								fVar27 = (float)NEON_fminnm(fStack_f4,0x3ca3d70a);
								UVar53.y = fVar28 + fVar27 + fVar46 * UVar49.y;
								rotation.x = (fVar47 * fVar44 + fVar36 * fVar35 + fVar45 * fVar29) - fVar42 * fVar40;
								UnityEngine_Transform.SetPositionAndRotation(pUVar19,UVar53,rotation);
								Wardraft_CargoPlane_PlanePilot.Hand(this,true,this.leftTarget,this.gripL,uVar18,fVar24,fVar26,in_x5);
								pUVar17 = this.rightTarget;
								pUVar19 = this.gripR;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = UnityEngine_Object.op_Equality(pUVar17,null);
								if (bVar11) {
									return;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = UnityEngine_Object.op_Equality(pUVar19,null);
								if (bVar11) {
									return;
								}
								if (pUVar19 == null) goto LAB_02cd1dcc;
								UVar49 = UnityEngine_Transform.get_position(pUVar19);
								fVar26 = UVar49.z;
								UVar55 = UnityEngine_Transform.get_rotation(pUVar19);
								fVar28 = UVar55.w;
								fVar27 = UVar55.z;
								fVar24 = UVar55.y;
								fVar46 = UVar55.x;
								if ((int)uVar16 < 0) {
		LAB_02cd19cc:
									pUVar19 = 0x0;
								}
								else {
									pUVar15 = this.reach;
									if (pUVar15 == null) goto LAB_02cd1dcc;
									uVar18 = (uint)pUVar15.Length;
									if ((int)uVar18 <= (int)uVar16) goto LAB_02cd19cc;
									pUVar19 = pUVar15[uVar16];
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = UnityEngine_Object.op_Inequality(pUVar19,null);
								uVar43 = UVar49._0_8_;
								if ((fVar25 <= 0.0) || (!bVar11)) {
									fVar25 = 0.0;
								}
								else {
									if (pUVar19 == null) goto LAB_02cd1dcc;
									UVar50 = UnityEngine_Transform.get_position(pUVar19);
									UVar51 = UnityEngine_Transform.get_forward(pUVar19);
									UVar52 = UnityEngine_Transform.get_forward(pUVar19);
									fVar46 = this.fingertipReach;
									if (this.eyesRest == null) goto LAB_02cd1dcc;
									pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar27 = (pUVar13.upVector).z;
									uVar30 = (pUVar13.upVector).x;
									uVar32 = (pUVar13.upVector).y;
									UVar53 = UnityEngine_Transform.get_right(this.eyesRest);
									fVar28 = (float)func_0x05699af0(fVar25 * 3.1415927);
									fVar24 = fVar25;
									if (fVar25 < 0.0) {
										fVar24 = 0.0;
									}
									UVar54 = UnityEngine_Transform.get_forward(pUVar19);
									pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar35 = (pUVar13.upVector).x;
									fVar41 = (pUVar13.upVector).y;
									fVar40 = (pUVar13.upVector).z;
									if (0.8 < ABS(UVar54.z * fVar40 + UVar54.x * fVar35 + UVar54.y * fVar41)) {
										if (this.eyesRest == null) goto LAB_02cd1dcc;
										UVar54 = UnityEngine_Transform.get_forward(this.eyesRest);
										fVar40 = UVar54.z;
										fVar41 = UVar54.y;
										fVar35 = UVar54.x;
									}
									fVar23 = 0.012 - fVar23 * 0.012;
									uVar43 = CONCAT44(UVar49.y + (((UVar50.y - UVar51.y * fVar23) - UVar52.y * fVar46) - UVar49.y) * fVar24 + ((float)uVar32 * 0.06 + UVar53.y * 0.05) * fVar28, UVar49.x + (((UVar50.x - UVar51.x * fVar23) - UVar52.x * fVar46) - UVar49.x) * fVar24 + ((float)uVar30 * 0.06 + UVar53.x * 0.05) * fVar28);
									fVar26 = fVar26 + fVar24 * (((UVar50.z - fVar23 * UVar51.z) - UVar52.z * fVar46) - fVar26) + fVar28 * (fVar27 * 0.06 + UVar53.z * 0.05);
									UVar49 = UnityEngine_Transform.get_forward(pUVar19);
									UVar54.y = fVar41;
									UVar54.x = fVar35;
									UVar54.z = fVar40;
									UVar56 = UnityEngine_Quaternion.LookRotation(UVar49,UVar54);
									UVar55 = UnityEngine_Quaternion.Slerp(UVar55,UVar56,fVar25);
									fVar28 = UVar55.w;
									fVar27 = UVar55.z;
									fVar24 = UVar55.y;
									fVar46 = UVar55.x;
								}
								if (pUVar17 != null) {
									UVar49.z = fVar26;
									UVar49.x = (float)(int)uVar43;
									UVar49.y = (float)(int)((ulong)uVar43 >> 0x20);
									rotation_00.y = fVar24;
									rotation_00.x = fVar46;
									rotation_00.w = fVar28;
									rotation_00.z = fVar27;
									UnityEngine_Transform.SetPositionAndRotation(pUVar17,UVar49,rotation_00);
									x = this.rig;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar11) {
										if (this.rig == null) goto LAB_02cd1dcc;
										pWVar12 = Wardraft_Player_PlayerModelRig.Fingers(this.rig,false);
										if (pWVar12 != null) {
											fVar46 = fVar25;
											if (1.0 < fVar25) {
												fVar46 = 1.0;
											}
											if (fVar25 < 0.0) {
												fVar46 = 0.0;
											}
											pWVar12._TargetPose_k__BackingField = 0x0;
											func_0x026009b8(&pWVar12._TargetPose_k__BackingField,0);
											pWVar12._TargetPoseId_k__BackingField = 0;
											pWVar12.targetThumb = fVar46 * -0.39999998 + 1.0;
											pWVar12.targetIndex = 1.0 - fVar46;
											pWVar12.targetGrip = 1.0;
											return;
										}
									}
									return;
								}
		LAB_02cd1dcc:
								ThrowNullReferenceException();
							}
						}
					}
					break;
				}
				pWVar14 = Wardraft_CargoPlane_PlanePilot.Acts;
				if (pWVar14 == null) break;
				if ((uint)pWVar14.Length <= uVar22) goto LAB_02cd18b4;
				fVar45 = *(float *)((long)&pWVar14[0].start + lVar21);
				fVar47 = *(float *)((long)&pWVar14[0].length + lVar21);
				bVar1 = (&pWVar14[0].kind)[lVar21];
				bVar2 = (&pWVar14[0].hand)[lVar21];
				bVar3 = (&pWVar14[0].target)[lVar21];
				bVar4 = (&pWVar14[0].presses)[lVar21];
				uVar43 = *(undefined8 *)((long)&pWVar14[0].yaw + lVar21);
				method_00 = Wardraft_CargoPlane_PlanePilot_TypeInfo;
				if ((Wardraft_CargoPlane_PlanePilot_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				if (bVar1 == 1) {
					fVar45 = Wardraft_CargoPlane_PlanePilot.W(fVar46,fVar45,fVar47,0.7,method_00);
					if (0.0 < fVar45) {
						uVar43 = NEON_rev64(uVar43,4);
						fVar47 = fVar45;
						if (1.0 < fVar45) {
							fVar47 = 1.0;
						}
						if (fVar45 < 0.0) {
							fVar47 = 0.0;
						}
						fVar40 = fVar40 + ((float)uVar43 - fVar40) * fVar47;
						fVar44 = fVar44 + ((float)((ulong)uVar43 >> 0x20) - fVar44) * fVar47;
					}
				}
				else {
					fVar45 = fVar46 - fVar45;
					if ((0.0 < fVar45) && (fVar45 < fVar47)) {
						fVar36 = fVar47 - fVar45;
						fVar42 = fVar45;
						if (fVar45 < 0.0) {
							fVar42 = 0.0;
						}
						if (fVar36 < 0.0) {
							fVar36 = 0.0;
						}
						if (fVar36 <= fVar42) {
							fVar42 = fVar36;
						}
						fVar42 = fVar42 * fVar42 * (3.0 - (fVar42 + fVar42));
						if (0.0 < fVar42) {
							uVar37 = 0;
							fVar45 = (fVar45 + -1.0) / (fVar47 + -2.0);
							fVar36 = 0.0;
							fVar47 = fVar36;
							if (0.0 <= fVar45) {
								uVar37 = 0;
								if (1.0 < fVar45) {
									fVar45 = 1.0;
								}
								fVar47 = 0.0;
								if (((fVar45 < 1.0) && (fVar47 = fVar36, bVar4 != 0)) && (0.0 < fVar45)) {
									uVar37 = 0;
									fVar47 = (float)func_0x05699af0(fVar45 * (float)bVar4 * 3.1415927);
									if (fVar47 <= 0.0) {
										fVar47 = 0.0;
									}
								}
							}
							bVar11 = bVar2 != 0;
							fVar45 = fVar47 * fVar47;
							if (bVar11) {
								fVar23 = fVar47 * fVar47;
								fVar45 = fVar26;
							}
							uVar34 = 0;
							pUVar15 = this.reach;
							fVar26 = fVar42;
							uVar10 = (uint)bVar3;
							if (bVar11) {
								fVar26 = fVar24;
								fVar25 = fVar42;
								uVar10 = uVar18;
								uVar16 = (uint)bVar3;
							}
							uVar18 = uVar10;
							fVar24 = fVar26;
							if (pUVar15 == null) break;
							uVar10 = (uint)pUVar15.Length;
							uVar20 = (uint)bVar3;
							if ((int)uVar20 < (int)uVar10) {
								if (uVar10 <= uVar20) {
		LAB_02cd18b4:
									ThrowIndexOutOfRangeException();
								}
								pUVar17 = pUVar15[uVar20];
							}
							else {
								pUVar17 = 0x0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								uVar34 = 0;
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Inequality(pUVar17,null);
							fVar26 = fVar45;
							if (bVar11) {
								if (this.eyesRest == null) break;
								UVar55 = UnityEngine_Transform.get_rotation(this.eyesRest);
								UVar55 = UnityEngine_Quaternion.Inverse(UVar55);
								if (pUVar17 == null) break;
								UVar49 = UnityEngine_Transform.get_position(pUVar17);
								point.x = UVar49.x - fVar27;
								point.y = UVar49.y - fVar28;
								point.z = UVar49.z - fVar41;
								UVar49 = UnityEngine_Quaternion.op_Multiply(UVar55,point);
								fVar36 = UVar49.z;
								fVar45 = UVar49.x;
								fVar47 = (float)func_0x05699b90(fVar45,CONCAT44(uVar37,fVar36));
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar36 = (float)func_0x05699b90(CONCAT44(uVar34,UVar49.y), SQRT(fVar45 * fVar45 + fVar36 * fVar36));
								fVar29 = fVar42 * 0.85;
								fVar45 = fVar29;
								if (1.0 < fVar29) {
									fVar45 = 1.0;
								}
								if (fVar29 < 0.0) {
									fVar45 = 0.0;
								}
								UVar49 = UnityEngine_Transform.get_position(pUVar17);
								fVar38 = UVar49.x - fVar27;
								fVar39 = UVar49.y - fVar28;
								fVar48 = UVar49.z - fVar41;
								fVar29 = fVar48 * fVar48 + fVar38 * fVar38 + fVar39 * fVar39;
								if (1.0 < fVar29) {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar29 = SQRT(fVar29);
									fVar38 = fVar38 / fVar29;
									fVar39 = fVar39 / fVar29;
									fVar48 = fVar48 / fVar29;
								}
								fVar42 = fVar42 * 0.05;
								uVar33 = NEON_fmin(CONCAT44(fVar47 * 57.29578,fVar36 * -57.29578),0x42a0000042200000,4);
								fStack_fc = fStack_fc + fVar42 * fVar38;
								fStack_f4 = fStack_f4 + fVar42 * fVar39;
								uVar33 = uVar33 ^ (uVar33 ^ 0xc2a00000c2340000) & CONCAT44(-(uint)(fVar47 * 57.29578 < -80.0), -(uint)(fVar36 * -57.29578 < -45.0));
								fVar40 = fVar40 + ((float)uVar33 - fVar40) * fVar45;
								fVar44 = fVar44 + ((float)(uVar33 >> 0x20) - fVar44) * fVar45;
								fStack_100 = fStack_100 + fVar42 * fVar48;
							}
						}
					}
				}
				uVar22 = uVar22 + 1;
				lVar21 = lVar21 + 0x14;
			} while( true );
		}
		LAB_02cd18b0:
		ThrowNullReferenceException();
	}

	private void Hand(bool left, Transform target, Transform grip, int reachIndex, float w, float press)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Player_FingerCurl_o *pWVar3;
		UnityEngine_Transform_array *pUVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o *__this_00;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		undefined4 uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_Quaternion_o b;
		undefined8 uStack_a0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(target,null);
		if (bVar2) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(grip,null);
		if (bVar2) {
			return;
		}
		if (grip == null) goto LAB_02cd1dcc;
		UVar18 = UnityEngine_Transform.get_position(grip);
		fVar14 = UVar18.z;
		UVar24 = UnityEngine_Transform.get_rotation(grip);
		fVar13 = UVar24.w;
		fVar7 = UVar24.z;
		fVar11 = UVar24.y;
		fVar6 = UVar24.x;
		if (reachIndex < 0) {
		LAB_02cd19cc:
			__this_00 = 0x0;
		}
		else {
			pUVar4 = this.reach;
			if (pUVar4 == null) goto LAB_02cd1dcc;
			uVar1 = (uint)pUVar4.Length;
			if ((int)uVar1 <= reachIndex) goto LAB_02cd19cc;
			__this_00 = pUVar4[(uint)reachIndex];
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		uStack_a0 = UVar18._0_8_;
		if ((w <= 0.0) || (!bVar2)) {
			w = 0.0;
		}
		else {
			if (__this_00 == null) goto LAB_02cd1dcc;
			UVar19 = UnityEngine_Transform.get_position(__this_00);
			UVar20 = UnityEngine_Transform.get_forward(__this_00);
			UVar21 = UnityEngine_Transform.get_forward(__this_00);
			fVar6 = this.fingertipReach;
			if (this.eyesRest == null) goto LAB_02cd1dcc;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar5.upVector).z;
			uVar8 = (pUVar5.upVector).x;
			uVar10 = (pUVar5.upVector).y;
			UVar22 = UnityEngine_Transform.get_right(this.eyesRest);
			fVar11 = -0.05;
			if (!left) {
				fVar11 = 0.05;
			}
			fVar9 = (float)func_0x05699af0(w * 3.1415927);
			fVar13 = w;
			if (w < 0.0) {
				fVar13 = 0.0;
			}
			UVar23 = UnityEngine_Transform.get_forward(__this_00);
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar17 = (pUVar5.upVector).x;
			fVar15 = (pUVar5.upVector).y;
			fVar16 = (pUVar5.upVector).z;
			if (0.8 < ABS(UVar23.z * fVar16 + UVar23.x * fVar17 + UVar23.y * fVar15)) {
				if (this.eyesRest == null) goto LAB_02cd1dcc;
				UVar23 = UnityEngine_Transform.get_forward(this.eyesRest);
				fVar16 = UVar23.z;
				fVar15 = UVar23.y;
				fVar17 = UVar23.x;
			}
			fVar12 = 0.012 - press * 0.012;
			uStack_a0 = CONCAT44(UVar18.y + (((UVar19.y - UVar20.y * fVar12) - UVar21.y * fVar6) - UVar18.y) * fVar13 + ((float)uVar10 * 0.06 + UVar22.y * fVar11) * fVar9, UVar18.x + (((UVar19.x - UVar20.x * fVar12) - UVar21.x * fVar6) - UVar18.x) * fVar13 + ((float)uVar8 * 0.06 + UVar22.x * fVar11) * fVar9);
			fVar14 = fVar14 + fVar13 * (((UVar19.z - fVar12 * UVar20.z) - UVar21.z * fVar6) - fVar14) + fVar9 * (fVar7 * 0.06 + fVar11 * UVar22.z);
			UVar18 = UnityEngine_Transform.get_forward(__this_00);
			UVar19.y = fVar15;
			UVar19.x = fVar17;
			UVar19.z = fVar16;
			b = UnityEngine_Quaternion.LookRotation(UVar18,UVar19);
			UVar24 = UnityEngine_Quaternion.Slerp(UVar24,b,w);
			fVar13 = UVar24.w;
			fVar7 = UVar24.z;
			fVar11 = UVar24.y;
			fVar6 = UVar24.x;
		}
		if (target != null) {
			UVar18.z = fVar14;
			UVar18.x = (float)(undefined4)uStack_a0;
			UVar18.y = (float)uStack_a0._4_4_;
			UVar24.y = fVar11;
			UVar24.x = fVar6;
			UVar24.w = fVar13;
			UVar24.z = fVar7;
			UnityEngine_Transform.SetPositionAndRotation(target,UVar18,UVar24);
			x = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (this.rig == null) goto LAB_02cd1dcc;
				pWVar3 = Wardraft_Player_PlayerModelRig.Fingers(this.rig,left);
				if (pWVar3 != null) {
					bVar2 = w < 0.0;
					if (1.0 < w) {
						w = 1.0;
					}
					if (bVar2) {
						w = 0.0;
					}
					pWVar3._TargetPose_k__BackingField = 0x0;
					func_0x026009b8(&pWVar3._TargetPose_k__BackingField,0);
					pWVar3._TargetPoseId_k__BackingField = 0;
					pWVar3.targetThumb = w * -0.39999998 + 1.0;
					pWVar3.targetIndex = 1.0 - w;
					pWVar3.targetGrip = 1.0;
					return;
				}
			}
			return;
		}
		LAB_02cd1dcc:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_Transform_array *pUVar1;

		pUVar1 = func_0x02600adc(UnityEngine_Transform___TypeInfo,5);
		this.reach = pUVar1;
		func_0x026009b8();
		this.fingertipReach = 0.075;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		Wardraft_CargoPlane_PlanePilot_Act_array *pWVar5;
		Wardraft_CargoPlane_PlanePilot_StaticFields *pWVar6;

		pWVar5 =  func_0x02600adc(Wardraft_CargoPlane_PlanePilot_Act___TypeInfo,0xc);
		if (pWVar5 != null) {
			uVar2 = (uint)pWVar5.Length;
			if (uVar2 != 0) {
				pWVar5[0].yaw = 0.0;
				pWVar5[0].pitch = 0.0;
				pWVar5[0].start = 6.0;
				pWVar5[0].length = 4.2;
				pWVar5[0].kind = 0;
				pWVar5[0].hand = 1;
				pWVar5[0].target = 0;
				pWVar5[0].presses = 2;
				if (uVar2 != 1) {
					pWVar5[1].kind = 1;
					pWVar5[1].hand = 0;
					pWVar5[1].target = 0;
					pWVar5[1].presses = 0;
					pWVar5[1].start = 16.5;
					pWVar5[1].length = 3.4;
					pWVar5[1].yaw = -62.0;
					pWVar5[1].pitch = 6.0;
					if (2 < uVar2) {
						pWVar5[2].yaw = 0.0;
						pWVar5[2].pitch = 0.0;
						pWVar5[2].start = 23.0;
						pWVar5[2].length = 3.6;
						pWVar5[2].kind = 0;
						pWVar5[2].hand = 0;
						pWVar5[2].target = 2;
						pWVar5[2].presses = 1;
						if (uVar2 != 3) {
							pWVar5[3].kind = 1;
							pWVar5[3].hand = 0;
							pWVar5[3].target = 0;
							pWVar5[3].presses = 0;
							pWVar5[3].start = 31.0;
							pWVar5[3].length = 2.6;
							pWVar5[3].yaw = 4.0;
							pWVar5[3].pitch = 33.0;
							if (4 < uVar2) {
								pWVar5[4].yaw = 0.0;
								pWVar5[4].pitch = 0.0;
								pWVar5[4].start = 33.2;
								pWVar5[4].length = 3.0;
								pWVar5[4].kind = 0;
								pWVar5[4].hand = 1;
								pWVar5[4].target = 3;
								pWVar5[4].presses = 2;
								if (uVar2 != 5) {
									pWVar5[5].kind = 1;
									pWVar5[5].hand = 0;
									pWVar5[5].target = 0;
									pWVar5[5].presses = 0;
									pWVar5[5].start = 42.5;
									pWVar5[5].length = 3.2;
									pWVar5[5].yaw = 95.0;
									pWVar5[5].pitch = 4.0;
									if (6 < uVar2) {
										pWVar5[6].yaw = 0.0;
										pWVar5[6].pitch = 0.0;
										pWVar5[6].start = 51.0;
										pWVar5[6].length = 4.6;
										pWVar5[6].kind = 0;
										pWVar5[6].hand = 1;
										pWVar5[6].target = 1;
										pWVar5[6].presses = 3;
										if (uVar2 != 7) {
											pWVar5[7].kind = 1;
											pWVar5[7].hand = 0;
											pWVar5[7].target = 0;
											pWVar5[7].presses = 0;
											pWVar5[7].start = 60.5;
											pWVar5[7].length = 2.8;
											pWVar5[7].yaw = 55.0;
											pWVar5[7].pitch = 3.0;
											if (8 < uVar2) {
												pWVar5[8].yaw = 0.0;
												pWVar5[8].pitch = 0.0;
												pWVar5[8].start = 67.0;
												pWVar5[8].length = 3.8;
												pWVar5[8].kind = 0;
												pWVar5[8].hand = 1;
												pWVar5[8].target = 4;
												pWVar5[8].presses = 1;
												if (uVar2 != 9) {
													pWVar5[9].kind = 1;
													pWVar5[9].hand = 0;
													pWVar5[9].target = 0;
													pWVar5[9].presses = 0;
													pWVar5[9].start = 75.5;
													pWVar5[9].length = 2.4;
													pWVar5[9].yaw = -20.0;
													pWVar5[9].pitch = -6.0;
													if (10 < uVar2) {
														pWVar5[10].yaw = 0.0;
														pWVar5[10].pitch = 0.0;
														pWVar5[10].start = 80.0;
														pWVar5[10].length = 3.6;
														pWVar5[10].kind = 0;
														pWVar5[10].hand = 1;
														pWVar5[10].target = 0;
														pWVar5[10].presses = 1;
														if (uVar2 != 0xb) {
															pWVar5[0xb].start = 87.0;
															pWVar5[0xb].length = 3.0;
															pWVar5[0xb].kind = 1;
															pWVar5[0xb].hand = 0;
															pWVar5[0xb].target = 0;
															pWVar5[0xb].presses = 0;
															pWVar5[0xb].yaw = 10.0;
															pWVar5[0xb].pitch = 28.0;
															Wardraft_CargoPlane_PlanePilot.Acts = pWVar5;
															pWVar6 = Wardraft_CargoPlane_PlanePilot_TypeInfo.static_fields;
															if (iRam0000000006032b30 != 0) {
																puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
																do {
																	cVar3 = '\x01';
																	bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
																	if (bVar4) {
																		*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
																		cVar3 = ExclusiveMonitorsStatus();
																	}
																} while (cVar3 != '\0');
															}
															return;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

