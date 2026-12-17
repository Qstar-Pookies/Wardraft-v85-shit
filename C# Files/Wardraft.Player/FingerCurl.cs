// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct FingerCurl.Chain // TypeDefIndex: 211
{
	// Fields
	public Transform[] bones; // 0x0
	public Quaternion[] bindLocal; // 0x8
	public Vector3[] curlAxisLocal; // 0x10
	public Vector3 sideAxisLocal; // 0x18
	public Vector3 twistAxisLocal; // 0x24
}

// Namespace: Wardraft.Player
[Serializable]
public class FingerCurl // TypeDefIndex: 212
{
	// Fields
	[Tooltip("Thumb joints, from the hand outward (skip the _end bones).")]
	public Transform[] thumb; // 0x10
	[Tooltip("Front finger (rests on the trigger), from the hand outward.")]
	public Transform[] index; // 0x18
	[Tooltip("Back finger (closes with the grip button), from the hand outward.")]
	public Transform[] grip; // 0x20
	[Tooltip("Flip this if the fingers curl backwards.")]
	public bool invertCurl; // 0x28
	[Tooltip("How fast the visual fingers follow the target pose (higher = snappier).")]
	public float smoothing; // 0x2C
	public float targetThumb; // 0x30
	public float targetIndex; // 0x34
	public float targetGrip; // 0x38
	[CompilerGenerated]
	private HandPose <TargetPose>k__BackingField; // 0x40
	[CompilerGenerated]
	private byte <TargetPoseId>k__BackingField; // 0x48
	private FingerPose curThumb; // 0x4C
	private FingerPose curIndex; // 0x60
	private FingerPose curGrip; // 0x74
	private bool hasCurrent; // 0x88
	private FingerCurl.Chain thumbChain; // 0x90
	private FingerCurl.Chain indexChain; // 0xC0
	private FingerCurl.Chain gripChain; // 0xF0

	// Properties
	public HandPose TargetPose { get; set; }
	public byte TargetPoseId { get; set; }

	// Methods

	[CompilerGenerated]
	public HandPose get_TargetPose()
	{
		return this._TargetPose_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TargetPose(HandPose value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_HandPose_o **ppWVar4;

		ppWVar4 = &this._TargetPose_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public byte get_TargetPoseId()
	{
		return this._TargetPoseId_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TargetPoseId(byte value)
	{
		this._TargetPoseId_k__BackingField = value;
		return;
	}

	public void SetEmpty(float thumbCurl, float indexCurl, float gripCurl)
	{
		this._TargetPose_k__BackingField = 0x0;
		func_0x026009b8(&this._TargetPose_k__BackingField,0);
		this._TargetPoseId_k__BackingField = 0;
		this.targetThumb = thumbCurl;
		this.targetIndex = indexCurl;
		this.targetGrip = gripCurl;
		return;
	}

	public void SetHeld(HandPose pose, float trigger)
	{
		byte bVar1;

		this._TargetPose_k__BackingField = pose;
		func_0x026009b8(&this._TargetPose_k__BackingField);
		bVar1 = Wardraft_Interaction_HandPoseLibrary.GetId(pose);
		this._TargetPoseId_k__BackingField = bVar1;
		this.targetIndex = trigger;
		this.targetThumb = 1.0;
		this.targetGrip = 1.0;
		return;
	}

	public void SetFromNetwork(byte poseId, float thumbValue, float indexValue, float gripValue)
	{
		Wardraft_Interaction_HandPose_o *pWVar1;

		this._TargetPoseId_k__BackingField = poseId;
		pWVar1 = Wardraft_Interaction_HandPoseLibrary.GetPose(poseId);
		this._TargetPose_k__BackingField = pWVar1;
		func_0x026009b8(&this._TargetPose_k__BackingField,pWVar1);
		this.targetThumb = thumbValue;
		this.targetIndex = indexValue;
		this.targetGrip = gripValue;
		return;
	}

	public void Init(Transform root, Vector3 palmDirModel, Vector3 thumbSideModel) { /* the decompiler could not read this method */ }

	private FingerCurl.Chain Build(Transform[] bones, Vector3 curlTowardWorld, Vector3 sideTowardWorld)
	{
		UnityEngine_Quaternion_array *pUVar1;
		UnityEngine_Vector3_array *pUVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar6;
		uint uVar7;
		ulong uVar8;
		UnityEngine_Transform_o *__this_00;
		long lVar9;
		long lVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Transform_array *pUStack_100;
		UnityEngine_Quaternion_array *pUStack_f8;
		UnityEngine_Vector3_array *pUStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		UnityEngine_Transform_array *pUStack_d0;
		UnityEngine_Quaternion_array *pUStack_c8;
		UnityEngine_Vector3_array *pUStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		uStack_d8 = 0;
		uStack_b8 = 0;
		pUStack_c0 = 0x0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		pUStack_c8 = 0x0;
		pUStack_d0 = 0x0;
		uStack_e0 = 0;
		uStack_e8 = 0;
		pUStack_f0 = 0x0;
		pUStack_f8 = 0x0;
		if (bones == null) {
			bones = func_0x02600adc(UnityEngine_Transform___TypeInfo,0);
		}
		pUStack_100 = bones;
		func_0x026009b8(&pUStack_100,bones);
		pUStack_c8 = pUStack_f8;
		pUStack_d0 = pUStack_100;
		uStack_b8 = uStack_e8;
		pUStack_c0 = pUStack_f0;
		uStack_a8 = uStack_d8;
		uStack_b0 = uStack_e0;
		if (pUStack_100 != null) {
			uVar8 = pUStack_100.Length;
			pUStack_c8 =  func_0x02600adc(UnityEngine_Quaternion___TypeInfo,uVar8 & 0xffffffff);
			func_0x026009b8((ulong)&pUStack_d0 | 8,pUStack_c8);
			pUStack_c0 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,uVar8 & 0xffffffff);
			func_0x026009b8(&pUStack_c0);
			if (0 < (int)uVar8) {
				lVar9 = 0;
				lVar10 = 0;
				uVar11 = 0;
				do {
					if (pUStack_d0 == null) goto LAB_02aa966c;
					if ((uint)pUStack_d0.Length <= uVar11) goto LAB_02aa9670;
					__this_00 = pUStack_d0[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					pUVar1 = pUStack_c8;
					if (!bVar3) {
						if (__this_00 == null) goto LAB_02aa966c;
						UVar17 = UnityEngine_Transform.get_localRotation(__this_00);
						if (pUVar1 == null) goto LAB_02aa966c;
						if ((uint)pUVar1.Length <= uVar11) goto LAB_02aa9670;
						*(float *)((long)&pUVar1[0].x + lVar10) = UVar17.x;
						*(float *)((long)&pUVar1[0].y + lVar10) = UVar17.y;
						*(float *)((long)&pUVar1[0].z + lVar10) = UVar17.z;
						*(float *)((long)&pUVar1[0].w + lVar10) = UVar17.w;
						iVar4 = UnityEngine_Transform.get_childCount(__this_00);
						if (iVar4 < 1) {
							if (uVar11 != 0) {
								if (pUStack_d0 == null) goto LAB_02aa966c;
								uVar7 = (int)uVar11 - 1;
								if ((uint)pUStack_d0.Length <= uVar7) goto LAB_02aa9670;
								pUVar5 = pUStack_d0[uVar11 - 1];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar3) {
									UVar16 = UnityEngine_Transform.get_position(__this_00);
									fVar13 = UVar16.x;
									if (pUStack_d0 != null) {
										if ((uint)pUStack_d0.Length <= uVar7) goto LAB_02aa9670;
										pUVar5 = pUStack_d0[uVar11 - 1];
										if (pUVar5 != null) goto LAB_02aa9394;
									}
									goto LAB_02aa966c;
								}
							}
							UVar16 = UnityEngine_Transform.get_forward(__this_00);
							fVar14 = UVar16.z;
							fVar15 = UVar16.y;
							fVar13 = UVar16.x;
						}
						else {
							pUVar5 = UnityEngine_Transform.GetChild(__this_00,0);
							if (pUVar5 == null) goto LAB_02aa966c;
							UVar16 = UnityEngine_Transform.get_position(pUVar5);
							fVar13 = UVar16.x;
							pUVar5 = __this_00;
		LAB_02aa9394:
							UVar16 = UnityEngine_Transform.get_position(pUVar5);
							fVar13 = fVar13 - UVar16.x;
							fVar15 = 0.0 - UVar16.y;
							fVar14 = 0.0 - UVar16.z;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = SQRT(fVar14 * fVar14 + fVar13 * fVar13 + fVar15 * fVar15);
						if (fVar12 <= 1e-05) {
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar13 = (pUVar6.zeroVector).x;
							fVar15 = (pUVar6.zeroVector).y;
							fVar14 = (pUVar6.zeroVector).z;
						}
						else {
							fVar13 = fVar13 / fVar12;
							fVar15 = fVar15 / fVar12;
							fVar14 = fVar14 / fVar12;
						}
						pUVar2 = pUStack_c0;
						UVar17 = UnityEngine_Transform.get_rotation(__this_00);
						UVar17 = UnityEngine_Quaternion.Inverse(UVar17);
						UVar16 = UnityEngine_Transform.get_right(__this_00);
						dir.y = fVar15;
						dir.x = fVar13;
						dir.z = fVar14;
						UVar16 = Wardraft_Player_FingerCurl.AxisToward(dir,curlTowardWorld,UVar16,method_00);
						UVar16 = UnityEngine_Quaternion.op_Multiply(UVar17,UVar16);
						if (pUVar2 == null) goto LAB_02aa966c;
						if ((uint)pUVar2.Length <= uVar11) {
		LAB_02aa9670:
							ThrowIndexOutOfRangeException();
						}
						*(float *)((long)&pUVar2[0].x + lVar9) = UVar16.x;
						*(float *)((long)&pUVar2[0].y + lVar9) = UVar16.y;
						*(float *)((long)&pUVar2[0].z + lVar9) = UVar16.z;
						if (uVar11 == 0) {
							UVar17 = UnityEngine_Transform.get_rotation(__this_00);
							UVar17 = UnityEngine_Quaternion.Inverse(UVar17);
							UVar16 = UnityEngine_Transform.get_up(__this_00);
							dir_00.y = fVar15;
							dir_00.x = fVar13;
							dir_00.z = fVar14;
							UVar16 = Wardraft_Player_FingerCurl.AxisToward(dir_00,sideTowardWorld,UVar16,method_01);
							UVar16 = UnityEngine_Quaternion.op_Multiply(UVar17,UVar16);
							uStack_b8 = UVar16._0_8_;
							uStack_b0 = CONCAT44(uStack_b0._4_4_,UVar16.z);
							UVar17 = UnityEngine_Transform.get_rotation(__this_00);
							UVar17 = UnityEngine_Quaternion.Inverse(UVar17);
							UVar16.y = fVar15;
							UVar16.x = fVar13;
							UVar16.z = fVar14;
							UVar16 = UnityEngine_Quaternion.op_Multiply(UVar17,UVar16);
							uStack_b0 = CONCAT44(UVar16.x,(undefined4)uStack_b0);
							uStack_a8 = UVar16._4_8_;
						}
					}
					uVar11 = uVar11 + 1;
					lVar10 = lVar10 + 0x10;
					lVar9 = lVar9 + 0xc;
				} while ((uVar8 & 0xffffffff) != uVar11);
			}
			(__return_storage_ptr__.sideAxisLocal).x = (float)(undefined4)uStack_b8;
			(__return_storage_ptr__.sideAxisLocal).y = (float)uStack_b8._4_4_;
			__return_storage_ptr__.curlAxisLocal = pUStack_c0;
			(__return_storage_ptr__.twistAxisLocal).y = (float)(undefined4)uStack_a8;
			(__return_storage_ptr__.twistAxisLocal).z = (float)uStack_a8._4_4_;
			*(undefined8 *)&(__return_storage_ptr__.sideAxisLocal).z = uStack_b0;
			__return_storage_ptr__.bindLocal = pUStack_c8;
			__return_storage_ptr__.bones = pUStack_d0;
			return;
		}
		LAB_02aa966c:
		ThrowNullReferenceException();
	}

	private static Vector3 AxisToward(Vector3 dir, Vector3 toward, Vector3 fallback)
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		fVar4 = dir.y * toward.z - dir.z * toward.y;
		fVar3 = dir.z * toward.x - dir.x * toward.z;
		fVar2 = dir.x * toward.y - dir.y * toward.x;
		fVar5 = fVar2 * fVar2 + fVar4 * fVar4 + fVar3 * fVar3;
		if (1e-06 <= fVar5) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar5);
			if (fVar5 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fallback.x = (pUVar1.zeroVector).x;
				fallback.y = (pUVar1.zeroVector).y;
				fallback.z = (pUVar1.zeroVector).z;
			}
			else {
				fallback.x = fVar4 / fVar5;
				fallback.y = fVar3 / fVar5;
				fallback.z = fVar2 / fVar5;
			}
		}
		UVar6.y = fallback.y;
		UVar6.x = fallback.x;
		UVar6.z = fallback.z;
		return UVar6;
	}

	public void Apply(float deltaTime, HandPose open, HandPose fist)
	{
		bool bVar1;
		MethodInfo *in_x4;
		Wardraft_Interaction_HandPose_o *pWVar2;
		float fVar3;
		float fVar4;
		Wardraft_Interaction_FingerPose_o WStack_390;
		Wardraft_Player_FingerCurl_Chain_o WStack_370;
		Wardraft_Interaction_FingerPose_o WStack_340;
		Wardraft_Player_FingerCurl_Chain_o WStack_320;
		Wardraft_Interaction_FingerPose_o WStack_2f0;
		Wardraft_Player_FingerCurl_Chain_o WStack_2d0;
		Wardraft_Interaction_FingerPose_o WStack_2a0;
		Wardraft_Interaction_FingerPose_o WStack_280;
		Wardraft_Interaction_FingerPose_o WStack_268;
		Wardraft_Interaction_FingerPose_o WStack_250;
		Wardraft_Interaction_FingerPose_o WStack_230;
		Wardraft_Interaction_FingerPose_o WStack_210;
		Wardraft_Interaction_FingerPose_o WStack_1f0;
		Wardraft_Interaction_FingerPose_o WStack_1d0;
		Wardraft_Interaction_FingerPose_o WStack_1b0;
		Wardraft_Interaction_FingerPose_o WStack_190;
		Wardraft_Interaction_FingerPose_o WStack_170;
		Wardraft_Interaction_FingerPose_o WStack_150;
		Wardraft_Interaction_FingerPose_o WStack_130;
		Wardraft_Interaction_FingerPose_o WStack_110;
		Wardraft_Interaction_FingerPose_o WStack_f0;
		UnityEngine_Vector3_o UStack_d0;
		float fStack_c4;
		float fStack_c0;
		Wardraft_Interaction_FingerPose_o WStack_b0;
		Wardraft_Interaction_FingerPose_o WStack_90;
		UnityEngine_Vector3_o UStack_70;
		float fStack_64;
		float fStack_60;

		pWVar2 = this._TargetPose_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this._TargetPose_k__BackingField;
		}
		else {
			pWVar2 = 0x0;
			if (this._TargetPoseId_k__BackingField != 0) {
				pWVar2 = fist;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if (pWVar2 != null) {
				fStack_60 = (pWVar2.thumb).twist;
				register0x00005008 = *(undefined8 *)&(pWVar2.thumb).curl.z;
				UStack_70.x = (pWVar2.thumb).curl.x;
				UStack_70.y = (pWVar2.thumb).curl.y;
				Wardraft_Interaction_HandPose.Index(&WStack_b0,pWVar2,this.targetIndex);
				WStack_90.curl.z = WStack_b0.curl.z;
				WStack_90.spread = WStack_b0.spread;
				WStack_90.curl.x = WStack_b0.curl.x;
				WStack_90.curl.y = WStack_b0.curl.y;
				WStack_90.twist = WStack_b0.twist;
				WStack_b0.twist = (pWVar2.grip).twist;
				WStack_b0._8_8_ = *(undefined8 *)&(pWVar2.grip).curl.z;
				WStack_b0.curl.x = (pWVar2.grip).curl.x;
				WStack_b0.curl.y = (pWVar2.grip).curl.y;
		LAB_02aa9874:
				if ((deltaTime < 0.0) || (this.hasCurrent == false)) {
					(this.curThumb).twist = fStack_60;
					*(undefined8 *)&(this.curThumb).curl.z = stack0xffffffffffffff98;
					(this.curThumb).curl.x = UStack_70.x;
					(this.curThumb).curl.y = UStack_70.y;
					(this.curIndex).twist = WStack_90.twist;
					*(undefined8 *)&(this.curIndex).curl.z = WStack_90._8_8_;
					(this.curIndex).curl.x = WStack_90.curl.x;
					(this.curIndex).curl.y = WStack_90.curl.y;
					(this.curGrip).twist = WStack_b0.twist;
					*(undefined8 *)&(this.curGrip).curl.z = WStack_b0._8_8_;
					(this.curGrip).curl.x = WStack_b0.curl.x;
					(this.curGrip).curl.y = WStack_b0.curl.y;
					this.hasCurrent = true;
				}
				else {
					fVar3 = (float)func_0x05699b80(-this.smoothing * deltaTime);
					WStack_1d0.twist = (this.curThumb).twist;
					WStack_1d0._8_8_ = *(undefined8 *)&(this.curThumb).curl.z;
					WStack_1d0.curl.x = (this.curThumb).curl.x;
					WStack_1d0.curl.y = (this.curThumb).curl.y;
					fVar3 = 1.0 - fVar3;
					WStack_1f0.curl.z = UStack_70.z;
					WStack_1f0.spread = fStack_64;
					WStack_1f0.curl.x = UStack_70.x;
					WStack_1f0.curl.y = UStack_70.y;
					WStack_1f0.twist = fStack_60;
					Wardraft_Interaction_FingerPose.Lerp(&WStack_170,&WStack_1d0,&WStack_1f0,fVar3);
					fStack_c0 = WStack_170.twist;
					UStack_d0.z = WStack_170.curl.z;
					fStack_c4 = WStack_170.spread;
					UStack_d0.x = WStack_170.curl.x;
					UStack_d0.y = WStack_170.curl.y;
					(this.curThumb).twist = WStack_170.twist;
					*(undefined8 *)&(this.curThumb).curl.z = WStack_170._8_8_;
					(this.curThumb).curl.x = WStack_170.curl.x;
					(this.curThumb).curl.y = WStack_170.curl.y;
					WStack_230.twist = (this.curIndex).twist;
					WStack_230._8_8_ = *(undefined8 *)&(this.curIndex).curl.z;
					WStack_230.curl.x = (this.curIndex).curl.x;
					WStack_230.curl.y = (this.curIndex).curl.y;
					WStack_250.curl.z = WStack_90.curl.z;
					WStack_250.spread = WStack_90.spread;
					WStack_250.curl.x = WStack_90.curl.x;
					WStack_250.curl.y = WStack_90.curl.y;
					WStack_250.twist = WStack_90.twist;
					Wardraft_Interaction_FingerPose.Lerp(&WStack_210,&WStack_230,&WStack_250,fVar3);
					WStack_170.twist = WStack_210.twist;
					WStack_170.curl.z = WStack_210.curl.z;
					WStack_170.spread = WStack_210.spread;
					WStack_170.curl.x = WStack_210.curl.x;
					WStack_170.curl.y = WStack_210.curl.y;
					(this.curIndex).twist = WStack_210.twist;
					*(undefined8 *)&(this.curIndex).curl.z = WStack_210._8_8_;
					(this.curIndex).curl.x = WStack_210.curl.x;
					(this.curIndex).curl.y = WStack_210.curl.y;
					WStack_280.twist = (this.curGrip).twist;
					WStack_280._8_8_ = *(undefined8 *)&(this.curGrip).curl.z;
					WStack_280.curl.x = (this.curGrip).curl.x;
					WStack_280.curl.y = (this.curGrip).curl.y;
					WStack_2a0.curl.z = WStack_b0.curl.z;
					WStack_2a0.spread = WStack_b0.spread;
					WStack_2a0.curl.x = WStack_b0.curl.x;
					WStack_2a0.curl.y = WStack_b0.curl.y;
					WStack_2a0.twist = WStack_b0.twist;
					Wardraft_Interaction_FingerPose.Lerp(&WStack_268,&WStack_280,&WStack_2a0,fVar3);
					WStack_210.twist = WStack_268.twist;
					WStack_210.curl.z = WStack_268.curl.z;
					WStack_210.spread = WStack_268.spread;
					WStack_210.curl.x = WStack_268.curl.x;
					WStack_210.curl.y = WStack_268.curl.y;
					(this.curGrip).twist = WStack_268.twist;
					*(undefined8 *)&(this.curGrip).curl.z = WStack_268._8_8_;
					(this.curGrip).curl.x = WStack_268.curl.x;
					(this.curGrip).curl.y = WStack_268.curl.y;
				}
				WStack_2d0.sideAxisLocal.x = (this.indexChain).sideAxisLocal.x;
				WStack_2d0.sideAxisLocal.y = (this.indexChain).sideAxisLocal.y;
				WStack_2d0.curlAxisLocal = (this.indexChain).curlAxisLocal;
				WStack_2d0.twistAxisLocal.y = (this.indexChain).twistAxisLocal.y;
				WStack_2d0.twistAxisLocal.z = (this.indexChain).twistAxisLocal.z;
				WStack_2d0._32_8_ = *(undefined8 *)&(this.indexChain).sideAxisLocal.z;
				WStack_2d0.bindLocal = (this.indexChain).bindLocal;
				WStack_2d0.bones = (this.indexChain).bones;
				WStack_2f0.twist = (this.curIndex).twist;
				WStack_2f0._8_8_ = *(undefined8 *)&(this.curIndex).curl.z;
				WStack_2f0.curl.x = (this.curIndex).curl.x;
				WStack_2f0.curl.y = (this.curIndex).curl.y;
				Wardraft_Player_FingerCurl.Pose(this,&WStack_2d0,&WStack_2f0,0x0,in_x4);
				WStack_320.sideAxisLocal.x = (this.gripChain).sideAxisLocal.x;
				WStack_320.sideAxisLocal.y = (this.gripChain).sideAxisLocal.y;
				WStack_320.curlAxisLocal = (this.gripChain).curlAxisLocal;
				WStack_320.twistAxisLocal.y = (this.gripChain).twistAxisLocal.y;
				WStack_320.twistAxisLocal.z = (this.gripChain).twistAxisLocal.z;
				WStack_320._32_8_ = *(undefined8 *)&(this.gripChain).sideAxisLocal.z;
				WStack_320.bindLocal = (this.gripChain).bindLocal;
				WStack_320.bones = (this.gripChain).bones;
				WStack_340.twist = (this.curGrip).twist;
				WStack_340._8_8_ = *(undefined8 *)&(this.curGrip).curl.z;
				WStack_340.curl.x = (this.curGrip).curl.x;
				WStack_340.curl.y = (this.curGrip).curl.y;
				Wardraft_Player_FingerCurl.Pose(this,&WStack_320,&WStack_340,0x0,in_x4);
				WStack_370.sideAxisLocal.x = (this.thumbChain).sideAxisLocal.x;
				WStack_370.sideAxisLocal.y = (this.thumbChain).sideAxisLocal.y;
				WStack_370.curlAxisLocal = (this.thumbChain).curlAxisLocal;
				WStack_370.twistAxisLocal.y = (this.thumbChain).twistAxisLocal.y;
				WStack_370.twistAxisLocal.z = (this.thumbChain).twistAxisLocal.z;
				WStack_370._32_8_ = *(undefined8 *)&(this.thumbChain).sideAxisLocal.z;
				WStack_370.bindLocal = (this.thumbChain).bindLocal;
				WStack_370.bones = (this.thumbChain).bones;
				WStack_390.twist = (this.curThumb).twist;
				WStack_390._8_8_ = *(undefined8 *)&(this.curThumb).curl.z;
				WStack_390.curl.x = (this.curThumb).curl.x;
				WStack_390.curl.y = (this.curThumb).curl.y;
				Wardraft_Player_FingerCurl.Pose(this,&WStack_370,&WStack_390,0x0,in_x4);
				return;
			}
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(open,null);
			if (!bVar1) {
				return;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(fist,null);
			if (!bVar1) {
				return;
			}
			if (open != null) {
				WStack_f0.twist = (open.thumb).twist;
				WStack_f0._8_8_ = *(undefined8 *)&(open.thumb).curl.z;
				WStack_f0.curl.x = (open.thumb).curl.x;
				WStack_f0.curl.y = (open.thumb).curl.y;
				UStack_d0._0_8_ = WStack_f0.curl._0_8_;
				unique0x100014e1 = WStack_f0._8_8_;
				fStack_c0 = WStack_f0.twist;
				if (fist != null) {
					WStack_110.twist = (fist.thumb).twist;
					WStack_110._8_8_ = *(undefined8 *)&(fist.thumb).curl.z;
					WStack_110.curl.x = (fist.thumb).curl.x;
					WStack_110.curl.y = (fist.thumb).curl.y;
					fVar4 = this.targetThumb;
					fVar3 = fVar4;
					if (1.0 < fVar4) {
						fVar3 = 1.0;
					}
					if (fVar4 < 0.0) {
						fVar3 = 0.0;
					}
					Wardraft_Interaction_FingerPose.Lerp(&WStack_90,&WStack_f0,&WStack_110,fVar3);
					UStack_70.z = WStack_90.curl.z;
					fStack_64 = WStack_90.spread;
					UStack_70.x = WStack_90.curl.x;
					UStack_70.y = WStack_90.curl.y;
					fStack_60 = WStack_90.twist;
					WStack_130.twist = (open.index).twist;
					WStack_130._8_8_ = *(undefined8 *)&(open.index).curl.z;
					WStack_130.curl.x = (open.index).curl.x;
					WStack_130.curl.y = (open.index).curl.y;
					WStack_150.twist = (fist.index).twist;
					WStack_150._8_8_ = *(undefined8 *)&(fist.index).curl.z;
					WStack_150.curl.x = (fist.index).curl.x;
					WStack_150.curl.y = (fist.index).curl.y;
					fVar4 = this.targetIndex;
					fVar3 = fVar4;
					if (1.0 < fVar4) {
						fVar3 = 1.0;
					}
					if (fVar4 < 0.0) {
						fVar3 = 0.0;
					}
					Wardraft_Interaction_FingerPose.Lerp(&WStack_b0,&WStack_130,&WStack_150,fVar3);
					WStack_90.curl.z = WStack_b0.curl.z;
					WStack_90.spread = WStack_b0.spread;
					WStack_90.curl.x = WStack_b0.curl.x;
					WStack_90.curl.y = WStack_b0.curl.y;
					WStack_90.twist = WStack_b0.twist;
					WStack_190.twist = (open.grip).twist;
					WStack_190._8_8_ = *(undefined8 *)&(open.grip).curl.z;
					WStack_190.curl.x = (open.grip).curl.x;
					WStack_190.curl.y = (open.grip).curl.y;
					WStack_1b0.twist = (fist.grip).twist;
					WStack_1b0._8_8_ = *(undefined8 *)&(fist.grip).curl.z;
					WStack_1b0.curl.x = (fist.grip).curl.x;
					WStack_1b0.curl.y = (fist.grip).curl.y;
					fVar4 = this.targetGrip;
					fVar3 = fVar4;
					if (1.0 < fVar4) {
						fVar3 = 1.0;
					}
					if (fVar4 < 0.0) {
						fVar3 = 0.0;
					}
					Wardraft_Interaction_FingerPose.Lerp(&WStack_170,&WStack_190,&WStack_1b0,fVar3);
					WStack_b0.curl.z = WStack_170.curl.z;
					WStack_b0.spread = WStack_170.spread;
					WStack_b0.curl.x = WStack_170.curl.x;
					WStack_b0.curl.y = WStack_170.curl.y;
					WStack_b0.twist = WStack_170.twist;
					goto LAB_02aa9874;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool PoseRelaxedCopy(Func<Transform, Transform> map, HandPose open, HandPose fist, float curl)
	{
		bool bVar1;
		float fVar2;
		float t;
		Wardraft_Interaction_FingerPose_o WStack_260;
		Wardraft_Player_FingerCurl_Chain_o WStack_240;
		Wardraft_Interaction_FingerPose_o WStack_210;
		Wardraft_Interaction_FingerPose_o WStack_1f0;
		Wardraft_Interaction_FingerPose_o WStack_1d0;
		Wardraft_Player_FingerCurl_Chain_o WStack_1b0;
		Wardraft_Interaction_FingerPose_o WStack_180;
		Wardraft_Interaction_FingerPose_o WStack_160;
		Wardraft_Interaction_FingerPose_o WStack_140;
		Wardraft_Player_FingerCurl_Chain_o WStack_120;
		Wardraft_Interaction_FingerPose_o WStack_f0;
		Wardraft_Interaction_FingerPose_o WStack_d0;
		Wardraft_Interaction_FingerPose_o WStack_b8;
		UnityEngine_Vector3_o UStack_a0;
		float fStack_90;
		UnityEngine_Transform_array *pUStack_80;
		UnityEngine_Quaternion_array *pUStack_78;
		UnityEngine_Vector3_array *pUStack_70;
		UnityEngine_Vector3_o aUStack_68 [2];

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(open,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(fist,null);
			if (map == null) {
				return false;
			}
			if (bVar1) {
				return false;
			}
			if ((this.indexChain).bones != null) {
				aUStack_68[0].x = (this.indexChain).sideAxisLocal.x;
				aUStack_68[0].y = (this.indexChain).sideAxisLocal.y;
				pUStack_70 = (this.indexChain).curlAxisLocal;
				aUStack_68[1].y = (this.indexChain).twistAxisLocal.y;
				aUStack_68[1].z = (this.indexChain).twistAxisLocal.z;
				aUStack_68._8_8_ = *(undefined8 *)&(this.indexChain).sideAxisLocal.z;
				pUStack_78 = (this.indexChain).bindLocal;
				pUStack_80 = (this.indexChain).bones;
				if (open != null) {
					WStack_d0.twist = (open.index).twist;
					WStack_d0._8_8_ = *(undefined8 *)&(open.index).curl.z;
					WStack_d0.curl.x = (open.index).curl.x;
					WStack_d0.curl.y = (open.index).curl.y;
					UStack_a0._0_8_ = WStack_d0.curl._0_8_;
					unique0x10000a01 = WStack_d0._8_8_;
					fStack_90 = WStack_d0.twist;
					if (fist != null) {
						WStack_f0.twist = (fist.index).twist;
						WStack_f0._8_8_ = *(undefined8 *)&(fist.index).curl.z;
						WStack_f0.curl.x = (fist.index).curl.x;
						WStack_f0.curl.y = (fist.index).curl.y;
						Wardraft_Interaction_FingerPose.Lerp(&WStack_b8,&WStack_d0,&WStack_f0,curl);
						WStack_140.curl.z = WStack_b8.curl.z;
						WStack_140.spread = WStack_b8.spread;
						WStack_140.curl.x = WStack_b8.curl.x;
						WStack_140.curl.y = WStack_b8.curl.y;
						WStack_140.twist = WStack_b8.twist;
						WStack_120.bindLocal = pUStack_78;
						WStack_120.bones = pUStack_80;
						WStack_120.sideAxisLocal.x = aUStack_68[0].x;
						WStack_120.sideAxisLocal.y = aUStack_68[0].y;
						WStack_120.curlAxisLocal = pUStack_70;
						WStack_120.twistAxisLocal.y = aUStack_68[1].y;
						WStack_120.twistAxisLocal.z = aUStack_68[1].z;
						WStack_120.sideAxisLocal.z = aUStack_68[0].z;
						WStack_120.twistAxisLocal.x = aUStack_68[1].x;
						Wardraft_Player_FingerCurl.Pose(this,&WStack_120,&WStack_140,map,method);
						WStack_1b0.sideAxisLocal.x = (this.gripChain).sideAxisLocal.x;
						WStack_1b0.sideAxisLocal.y = (this.gripChain).sideAxisLocal.y;
						WStack_1b0.curlAxisLocal = (this.gripChain).curlAxisLocal;
						WStack_1b0.twistAxisLocal.y = (this.gripChain).twistAxisLocal.y;
						WStack_1b0.twistAxisLocal.z = (this.gripChain).twistAxisLocal.z;
						WStack_1b0._32_8_ = *(undefined8 *)&(this.gripChain).sideAxisLocal.z;
						WStack_1b0.bindLocal = (this.gripChain).bindLocal;
						WStack_1b0.bones = (this.gripChain).bones;
						WStack_160.twist = (open.grip).twist;
						WStack_160._8_8_ = *(undefined8 *)&(open.grip).curl.z;
						WStack_160.curl.x = (open.grip).curl.x;
						WStack_160.curl.y = (open.grip).curl.y;
						fVar2 = curl * 1.1;
						WStack_180.twist = (fist.grip).twist;
						WStack_180._8_8_ = *(undefined8 *)&(fist.grip).curl.z;
						WStack_180.curl.x = (fist.grip).curl.x;
						WStack_180.curl.y = (fist.grip).curl.y;
						t = fVar2;
						if (1.0 < fVar2) {
							t = 1.0;
						}
						if (fVar2 < 0.0) {
							t = 0.0;
						}
						Wardraft_Interaction_FingerPose.Lerp(&WStack_b8,&WStack_160,&WStack_180,t);
						WStack_1d0.curl.z = WStack_b8.curl.z;
						WStack_1d0.spread = WStack_b8.spread;
						WStack_1d0.curl.x = WStack_b8.curl.x;
						WStack_1d0.curl.y = WStack_b8.curl.y;
						WStack_1d0.twist = WStack_b8.twist;
						Wardraft_Player_FingerCurl.Pose(this,&WStack_1b0,&WStack_1d0,map,method);
						WStack_240.sideAxisLocal.x = (this.thumbChain).sideAxisLocal.x;
						WStack_240.sideAxisLocal.y = (this.thumbChain).sideAxisLocal.y;
						WStack_240.curlAxisLocal = (this.thumbChain).curlAxisLocal;
						WStack_240.twistAxisLocal.y = (this.thumbChain).twistAxisLocal.y;
						WStack_240.twistAxisLocal.z = (this.thumbChain).twistAxisLocal.z;
						WStack_240._32_8_ = *(undefined8 *)&(this.thumbChain).sideAxisLocal.z;
						WStack_240.bindLocal = (this.thumbChain).bindLocal;
						WStack_240.bones = (this.thumbChain).bones;
						WStack_1f0.twist = (open.thumb).twist;
						WStack_1f0._8_8_ = *(undefined8 *)&(open.thumb).curl.z;
						WStack_1f0.curl.x = (open.thumb).curl.x;
						WStack_1f0.curl.y = (open.thumb).curl.y;
						WStack_210._8_8_ = *(undefined8 *)&(fist.thumb).curl.z;
						WStack_210.curl.x = (fist.thumb).curl.x;
						WStack_210.curl.y = (fist.thumb).curl.y;
						WStack_210.twist = (fist.thumb).twist;
						Wardraft_Interaction_FingerPose.Lerp(&WStack_b8,&WStack_1f0,&WStack_210,curl * 0.6);
						WStack_260.curl.z = WStack_b8.curl.z;
						WStack_260.spread = WStack_b8.spread;
						WStack_260.curl.x = WStack_b8.curl.x;
						WStack_260.curl.y = WStack_b8.curl.y;
						WStack_260.twist = WStack_b8.twist;
						Wardraft_Player_FingerCurl.Pose(this,&WStack_240,&WStack_260,map,method);
						return true;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public bool PoseFingerNow(int which, FingerPose p)
	{
		bool bVar1;
		MethodInfo *in_x4;
		Wardraft_Player_FingerCurl_Chain_o *pWVar2;
		UnityEngine_Quaternion_array **ppUVar3;
		Wardraft_Interaction_FingerPose_o WStack_c0;
		Wardraft_Player_FingerCurl_Chain_o WStack_a0;
		UnityEngine_Quaternion_array *pUStack_70;
		UnityEngine_Vector3_array *pUStack_68;
		UnityEngine_Vector3_o aUStack_60 [2];
		UnityEngine_Quaternion_array *pUStack_40;
		UnityEngine_Vector3_array *pUStack_38;
		UnityEngine_Vector3_o aUStack_30 [2];

		if (which == 0) {
			pWVar2 = &this.thumbChain;
			ppUVar3 = &(this.thumbChain).bindLocal;
		}
		else if (which == 1) {
			pWVar2 = &this.indexChain;
			ppUVar3 = &(this.indexChain).bindLocal;
		}
		else {
			pWVar2 = &this.gripChain;
			ppUVar3 = &(this.gripChain).bindLocal;
		}
		WStack_a0.twistAxisLocal._4_8_ = ppUVar3[4];
		WStack_a0.curlAxisLocal = ppUVar3[1];
		WStack_a0.bindLocal = *ppUVar3;
		WStack_a0._32_8_ = ppUVar3[3];
		WStack_a0.sideAxisLocal.x = ((ppUVar3 + 2)).x;
		WStack_a0.sideAxisLocal.y = ((ppUVar3 + 2)).y;
		WStack_a0.bones = pWVar2.bones;
		if ((WStack_a0.bones == null) || ((WStack_a0.bones).Length == 0)) {
			bVar1 = false;
		}
		else {
			WStack_c0.twist = p.twist;
			WStack_c0._8_8_ = *(undefined8 *)&(p.curl).z;
			WStack_c0.curl.x = (p.curl).x;
			WStack_c0.curl.y = (p.curl).y;
			pUStack_70 = WStack_a0.bindLocal;
			pUStack_68 = WStack_a0.curlAxisLocal;
			aUStack_60[0]._0_8_ = WStack_a0.sideAxisLocal._0_8_;
			aUStack_60._8_8_ = WStack_a0._32_8_;
			aUStack_60[1]._4_8_ = WStack_a0.twistAxisLocal._4_8_;
			pUStack_40 = WStack_a0.bindLocal;
			pUStack_38 = WStack_a0.curlAxisLocal;
			aUStack_30[0]._0_8_ = WStack_a0.sideAxisLocal._0_8_;
			aUStack_30._8_8_ = WStack_a0._32_8_;
			aUStack_30[1]._4_8_ = WStack_a0.twistAxisLocal._4_8_;
			Wardraft_Player_FingerCurl.Pose(this,&WStack_a0,&WStack_c0,0x0,in_x4);
			bVar1 = true;
		}
		return bVar1;
	}

	private void Pose(FingerCurl.Chain c, FingerPose p, Func<Transform, Transform> map)
	{
		float *pfVar1;
		long lVar2;
		long lVar3;
		uint uVar4;
		bool bVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_Quaternion_array *pUVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		long lVar10;
		long lVar11;
		long lVar12;
		ulong uVar13;
		float fVar14;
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
		UnityEngine_Quaternion_o UVar30;
		float fVar15;

		pUVar6 = c.bones;
		if (pUVar6 == null) {
			return;
		}
		fVar14 = 1.0;
		lVar10 = 0;
		lVar11 = 0x2c;
		if (this.invertCurl != false) {
			fVar14 = -1.0;
		}
		lVar12 = 4;
		do {
			uVar4 = (uint)pUVar6.Length;
			uVar13 = lVar12 - 4;
			if ((long)(int)uVar4 <= (long)uVar13) {
				return;
			}
			if (uVar4 <= uVar13) goto LAB_02aa9f80;
			pUVar9 = pUVar6[lVar12 + -4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (!bVar5) {
				pUVar7 = c.bindLocal;
				lVar2 = 4;
				if (lVar11 != 0x3c) {
					lVar2 = 8;
				}
				lVar3 = 0;
				if (lVar11 != 0x2c) {
					lVar3 = lVar2;
				}
				if (pUVar7 == null) break;
				if ((uint)pUVar7.Length <= uVar13) {
		LAB_02aa9f80:
					ThrowIndexOutOfRangeException();
				}
				pfVar1 = (float *)((long)&(((pUVar7.m_Items + -2)).obj). klass + lVar11);
				fVar26 = *(float *)((long)&(p.curl).x + lVar3);
				fVar24 = pfVar1[-3];
				fVar23 = pfVar1[-2];
				fVar20 = pfVar1[-1];
				fVar21 = *pfVar1;
				if (lVar11 == 0x2c) {
					UVar30 = UnityEngine_Quaternion.AngleAxis(fVar14 * p.spread,c.sideAxisLocal);
					fVar25 = UVar30.w;
					fVar22 = UVar30.z;
					fVar15 = UVar30.y;
					fVar18 = UVar30.x;
					fVar29 = fVar24 * fVar18;
					fVar19 = fVar20 * fVar15;
					fVar27 = fVar20 * fVar18;
					fVar16 = fVar23 * fVar15;
					fVar28 = fVar24 * fVar22;
					fVar17 = fVar20 * fVar22;
					fVar20 = (fVar24 * fVar15 + fVar21 * fVar22 + fVar20 * fVar25) - fVar23 * fVar18;
					fVar24 = (fVar23 * fVar22 + fVar21 * fVar18 + fVar24 * fVar25) - fVar19;
					fVar23 = (fVar27 + fVar21 * fVar15 + fVar23 * fVar25) - fVar28;
					fVar21 = ((fVar21 * fVar25 - fVar29) - fVar16) - fVar17;
				}
				pUVar8 = c.curlAxisLocal;
				if (pUVar8 == null) break;
				if ((uint)pUVar8.Length <= uVar13) goto LAB_02aa9f80;
				UVar30 = UnityEngine_Quaternion.AngleAxis(fVar14 * fVar26, *((long)&pUVar8[0].x + lVar10));
				fVar16 = UVar30.w;
				fVar15 = UVar30.z;
				fVar18 = UVar30.y;
				fVar26 = UVar30.x;
				fVar25 = (fVar23 * fVar15 + fVar21 * fVar26 + fVar24 * fVar16) - fVar20 * fVar18;
				fVar17 = (fVar20 * fVar26 + fVar21 * fVar18 + fVar23 * fVar16) - fVar24 * fVar15;
				fVar22 = (fVar24 * fVar18 + fVar21 * fVar15 + fVar20 * fVar16) - fVar23 * fVar26;
				fVar20 = ((fVar21 * fVar16 - fVar24 * fVar26) - fVar23 * fVar18) - fVar20 * fVar15;
				if (lVar11 == 0x2c) {
					UVar30 = UnityEngine_Quaternion.AngleAxis(fVar14 * p.twist,c.twistAxisLocal);
					fVar15 = UVar30.w;
					fVar26 = UVar30.z;
					fVar23 = UVar30.y;
					fVar21 = UVar30.x;
					fVar28 = fVar25 * fVar21;
					fVar16 = fVar22 * fVar23;
					fVar19 = fVar22 * fVar21;
					fVar24 = fVar17 * fVar23;
					fVar27 = fVar25 * fVar26;
					fVar18 = fVar22 * fVar26;
					fVar22 = (fVar25 * fVar23 + fVar20 * fVar26 + fVar22 * fVar15) - fVar17 * fVar21;
					fVar25 = (fVar17 * fVar26 + fVar20 * fVar21 + fVar25 * fVar15) - fVar16;
					fVar17 = (fVar19 + fVar20 * fVar23 + fVar17 * fVar15) - fVar27;
					fVar20 = ((fVar20 * fVar15 - fVar28) - fVar24) - fVar18;
				}
				pUVar6 = c.bones;
				if (pUVar6 == null) break;
				if ((uint)pUVar6.Length <= uVar13) goto LAB_02aa9f80;
				pUVar9 = pUVar6[lVar12 + -4];
				if (map != null) {
					pUVar9 =  (*(code *)map.invoke_impl)(map.method_code,pUVar9,map.method);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar5) {
					if (pUVar9 == null) break;
					UVar30.y = fVar17;
					UVar30.x = fVar25;
					UVar30.w = fVar20;
					UVar30.z = fVar22;
					UnityEngine_Transform.set_localRotation(pUVar9,UVar30);
				}
			}
			pUVar6 = c.bones;
			lVar12 = lVar12 + 1;
			lVar11 = lVar11 + 0x10;
			lVar10 = lVar10 + 0xc;
		} while (pUVar6 != null);
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.smoothing = 25.0;
		return;
	}
}

