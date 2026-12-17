// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
[Serializable]
public class ArmIK // TypeDefIndex: 209
{
	// Fields
	public Transform clavicle; // 0x10
	public Transform upperArm; // 0x18
	public Transform foreArm; // 0x20
	public Transform hand; // 0x28
	[Tooltip("How much the shoulder (clavicle) turns toward the hand. 0 = never, 1 = fully.")]
	[Range(0, 1)]
	public float clavicleFollow; // 0x30
	[Tooltip("Max degrees the clavicle may turn.")]
	public float maxClavicleAngle; // 0x34
	[Tooltip("Max arm length multiplier when the hand is out of reach. Beyond this the hand leaves the arm.")]
	public float maxStretch; // 0x38
	[Tooltip("How straight the arm gets before it starts stretching (0.98 = keep a tiny bend).")]
	[Range(0.9, 1)]
	public float straightness; // 0x3C
	[Tooltip("Share of the wrist twist moved into the forearm (stops candy-wrapping at the wrist).")]
	[Range(0, 1)]
	public float forearmTwist; // 0x40
	private Quaternion clavicleBindLocal; // 0x44
	private Quaternion upperBindLocal; // 0x54
	private Quaternion foreBindLocal; // 0x64
	private Quaternion handBindLocal; // 0x74
	private Vector3 foreBindLocalPos; // 0x84
	private Vector3 handBindLocalPos; // 0x90
	private Quaternion upperBindModel; // 0x9C
	private Quaternion foreBindModel; // 0xAC
	private Vector3 upperDirModel; // 0xBC
	private Vector3 foreDirModel; // 0xC8
	private Vector3 bendNormalModel; // 0xD4
	private Vector3 forearmTwistAxisLocal; // 0xE0
	private float upperLen; // 0xEC
	private float foreLen; // 0xF0
	private bool ready; // 0xF4

	// Properties
	public bool IsReady { get; }
	public Vector3 ForeBindLocalPosition { get; }
	public Vector3 HandBindLocalPosition { get; }
	public Vector3 BendNormalModel { get; }

	// Methods

	public bool get_IsReady()
	{
		return this.ready;
	}

	public Vector3 get_ForeBindLocalPosition()
	{
		return this.foreBindLocalPos;
	}

	public Vector3 get_HandBindLocalPosition()
	{
		return this.handBindLocalPos;
	}

	public Vector3 get_BendNormalModel()
	{
		return this.bendNormalModel;
	}

	public void Init(Transform root, Vector3 bindElbowDirModel)
	{
		char cVar1;
		bool bVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Quaternion_o UVar16;

		pUVar4 = this.clavicle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (!bVar2) {
			pUVar4 = this.upperArm;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar2) {
				pUVar4 = this.foreArm;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar2) {
					pUVar4 = this.hand;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar2) {
						if (this.clavicle != null) {
							UVar15 = UnityEngine_Transform.get_localRotation(this.clavicle);
							pUVar4 = this.upperArm;
							(this.clavicleBindLocal).x = UVar15.x;
							(this.clavicleBindLocal).y = UVar15.y;
							(this.clavicleBindLocal).z = UVar15.z;
							(this.clavicleBindLocal).w = UVar15.w;
							if (pUVar4 != null) {
								UVar15 = UnityEngine_Transform.get_localRotation(pUVar4);
								pUVar4 = this.foreArm;
								(this.upperBindLocal).x = UVar15.x;
								(this.upperBindLocal).y = UVar15.y;
								(this.upperBindLocal).z = UVar15.z;
								(this.upperBindLocal).w = UVar15.w;
								if (pUVar4 != null) {
									UVar15 = UnityEngine_Transform.get_localRotation(pUVar4);
									pUVar4 = this.hand;
									(this.foreBindLocal).x = UVar15.x;
									(this.foreBindLocal).y = UVar15.y;
									(this.foreBindLocal).z = UVar15.z;
									(this.foreBindLocal).w = UVar15.w;
									if (pUVar4 != null) {
										UVar15 = UnityEngine_Transform.get_localRotation(pUVar4);
										pUVar4 = this.foreArm;
										(this.handBindLocal).x = UVar15.x;
										(this.handBindLocal).y = UVar15.y;
										(this.handBindLocal).z = UVar15.z;
										(this.handBindLocal).w = UVar15.w;
										if (pUVar4 != null) {
											UVar13 = UnityEngine_Transform.get_localPosition(pUVar4);
											pUVar4 = this.hand;
											(this.foreBindLocalPos).x = UVar13.x;
											(this.foreBindLocalPos).y = UVar13.y;
											(this.foreBindLocalPos).z = UVar13.z;
											if (pUVar4 != null) {
												UVar13 = UnityEngine_Transform.get_localPosition(pUVar4);
												(this.handBindLocalPos).x = UVar13.x;
												(this.handBindLocalPos).y = UVar13.y;
												(this.handBindLocalPos).z = UVar13.z;
												if (root != null) {
													UVar15 = UnityEngine_Transform.get_rotation(root);
													UVar15 = UnityEngine_Quaternion.Inverse(UVar15);
													fVar5 = UVar15.w;
													fVar8 = UVar15.z;
													fVar9 = UVar15.y;
													fVar12 = UVar15.x;
													if (this.upperArm != null) {
														UVar16 = UnityEngine_Transform.get_rotation(this.upperArm);
														fVar7 = UVar16.w;
														fVar6 = UVar16.z;
														fVar11 = UVar16.y;
														fVar10 = UVar16.x;
														pUVar4 = this.foreArm;
														(this.upperBindModel).x = (fVar9 * fVar6 + fVar5 * fVar10 + fVar12 * fVar7) - fVar8 * fVar11;
														(this.upperBindModel).y = (fVar8 * fVar10 + fVar5 * fVar11 + fVar9 * fVar7) - fVar12 * fVar6;
														(this.upperBindModel).z = (fVar12 * fVar11 + fVar5 * fVar6 + fVar8 * fVar7) - fVar9 * fVar10;
														(this.upperBindModel).w = ((fVar5 * fVar7 - fVar12 * fVar10) - fVar9 * fVar11) - fVar8 * fVar6;
														if (pUVar4 != null) {
															UVar16 = UnityEngine_Transform.get_rotation(pUVar4);
															fVar7 = UVar16.w;
															fVar6 = UVar16.z;
															fVar11 = UVar16.y;
															fVar10 = UVar16.x;
															pUVar4 = this.foreArm;
															(this.foreBindModel).x = (fVar9 * fVar6 + fVar5 * fVar10 + fVar12 * fVar7) - fVar8 * fVar11;
															(this.foreBindModel).y = (fVar8 * fVar10 + fVar5 * fVar11 + fVar9 * fVar7) - fVar12 * fVar6;
															(this.foreBindModel).z = (fVar12 * fVar11 + fVar5 * fVar6 + fVar8 * fVar7) - fVar9 * fVar10;
															(this.foreBindModel).w = ((fVar5 * fVar7 - fVar12 * fVar10) - fVar9 * fVar11) - fVar8 * fVar6;
															if (pUVar4 != null) {
																UVar13 = UnityEngine_Transform.get_position(pUVar4);
																if (this.upperArm != null) {
																	UVar14 = UnityEngine_Transform.get_position(this.upperArm);
																	fVar12 = UVar13.x - UVar14.x;
																	fVar9 = UVar13.y - UVar14.y;
																	fVar8 = UVar13.z - UVar14.z;
																	if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	fVar5 = SQRT(fVar8 * fVar8 + fVar12 * fVar12 + fVar9 * fVar9);
																	if (fVar5 <= 1e-05) {
																		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
																		fVar12 = (pUVar3.zeroVector).x;
																		fVar9 = (pUVar3.zeroVector).y;
																		fVar8 = (pUVar3.zeroVector).z;
																	}
																	else {
																		fVar12 = fVar12 / fVar5;
																		fVar9 = fVar9 / fVar5;
																		fVar8 = fVar8 / fVar5;
																	}
																	UVar13.y = fVar9;
																	UVar13.x = fVar12;
																	UVar13.z = fVar8;
																	UVar13 = UnityEngine_Quaternion.op_Multiply(UVar15,UVar13);
																	pUVar4 = this.hand;
																	(this.upperDirModel).x = UVar13.x;
																	(this.upperDirModel).y = UVar13.y;
																	(this.upperDirModel).z = UVar13.z;
																	if (pUVar4 != null) {
																		UVar13 = UnityEngine_Transform.get_position(pUVar4);
																		if (this.foreArm != null) {
																			UVar14 = UnityEngine_Transform.get_position(this.foreArm);
																			fVar12 = UVar13.x - UVar14.x;
																			fVar9 = UVar13.y - UVar14.y;
																			fVar8 = UVar13.z - UVar14.z;
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			fVar5 = SQRT(fVar8 * fVar8 + fVar12 * fVar12 + fVar9 * fVar9);
																			if (fVar5 <= 1e-05) {
																				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
																				fVar12 = (pUVar3.zeroVector).x;
																				fVar9 = (pUVar3.zeroVector).y;
																				fVar8 = (pUVar3.zeroVector).z;
																			}
																			else {
																				fVar12 = fVar12 / fVar5;
																				fVar9 = fVar9 / fVar5;
																				fVar8 = fVar8 / fVar5;
																			}
																			UVar14.y = fVar9;
																			UVar14.x = fVar12;
																			UVar14.z = fVar8;
																			UVar13 = UnityEngine_Quaternion.op_Multiply(UVar15,UVar14);
																			(this.foreDirModel).x = UVar13.x;
																			(this.foreDirModel).y = UVar13.y;
																			fVar12 = (this.upperDirModel).x;
																			fVar9 = (this.upperDirModel).y;
																			fVar8 = (this.upperDirModel).z;
																			(this.foreDirModel).z = UVar13.z;
																			fVar5 = bindElbowDirModel.z * fVar9 - bindElbowDirModel.y * fVar8;
																			fVar8 = bindElbowDirModel.x * fVar8 - bindElbowDirModel.z * fVar12;
																			fVar12 = bindElbowDirModel.y * fVar12 - bindElbowDirModel.x * fVar9;
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			fVar9 = SQRT(fVar12 * fVar12 + fVar5 * fVar5 + fVar8 * fVar8);
																			if (fVar9 <= 1e-05) {
																				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
																				fVar5 = (pUVar3.zeroVector).x;
																				fVar8 = (pUVar3.zeroVector).y;
																				fVar12 = (pUVar3.zeroVector).z;
																			}
																			else {
																				fVar5 = fVar5 / fVar9;
																				fVar8 = fVar8 / fVar9;
																				fVar12 = fVar12 / fVar9;
																			}
																			(this.bendNormalModel).x = fVar5;
																			(this.bendNormalModel).y = fVar8;
																			(this.bendNormalModel).z = fVar12;
																			fVar8 = (this.foreBindLocalPos).x;
																			fVar9 = (this.foreBindLocalPos).y;
																			fVar12 = (this.foreBindLocalPos).z;
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																				cVar1 = cRam0000000005e0912f;
																				this.upperLen = SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar12 * fVar12);
																				if (cVar1 == '\0') {
																					func_0x02600a0c(&System_Math_TypeInfo);
																					cRam0000000005e0912f = '\x01';
																				}
																			}
																			else {
																				this.upperLen = SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar12 * fVar12);
																			}
																			fVar11 = (this.handBindLocalPos).x;
																			fVar10 = (this.handBindLocalPos).y;
																			fVar5 = (this.handBindLocalPos).z;
																			fVar12 = fVar10;
																			fVar9 = fVar11;
																			fVar8 = fVar5;
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																				fVar9 = (this.handBindLocalPos).x;
																				fVar12 = (this.handBindLocalPos).y;
																				fVar8 = (this.handBindLocalPos).z;
																			}
																			this.foreLen = SQRT(fVar11 * fVar11 + fVar10 * fVar10 + fVar5 * fVar5);
																			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			fVar5 = SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar12 * fVar12);
																			if (fVar5 <= 1e-05) {
																				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
																				fVar9 = (pUVar3.zeroVector).x;
																				fVar12 = (pUVar3.zeroVector).y;
																				fVar8 = (pUVar3.zeroVector).z;
																			}
																			else {
																				fVar9 = fVar9 / fVar5;
																				fVar12 = fVar12 / fVar5;
																				fVar8 = fVar8 / fVar5;
																			}
																			(this.forearmTwistAxisLocal).x = fVar9;
																			(this.forearmTwistAxisLocal).y = fVar12;
																			(this.forearmTwistAxisLocal).z = fVar8;
																			this.ready = true;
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
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		return;
	}

	public void ResetToBind()
	{
		UnityEngine_Transform_o *pUVar1;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		if (this.ready == false) {
			return;
		}
		if (this.clavicle != null) {
			UnityEngine_Transform.set_localRotation(this.clavicle,this.clavicleBindLocal);
			if (this.upperArm != null) {
				UnityEngine_Transform.set_localRotation(this.upperArm,this.upperBindLocal);
				if (this.foreArm != null) {
					UnityEngine_Transform.set_localRotation(this.foreArm,this.foreBindLocal);
					if (this.hand != null) {
						UnityEngine_Transform.set_localRotation(this.hand,this.handBindLocal);
						if (this.foreArm != null) {
							UnityEngine_Transform.set_localPosition(this.foreArm,this.foreBindLocalPos);
							pUVar1 = this.hand;
							if (pUVar1 != null) {
								fStack_2c = (this.handBindLocalPos).y;
								fStack_28 = (this.handBindLocalPos).z;
								fStack_30 = (this.handBindLocalPos).x;
								if (pcRam0000000005e1b338 == (code *)0x0) {
									pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b338)(pUVar1,&fStack_30);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Solve(Transform root, Vector3 targetPos, Quaternion targetRot, Vector3 elbowHint)
	{
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_StaticFields *pUVar1;
		UnityEngine_Transform_o *pUVar2;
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
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Quaternion_o UVar40;
		UnityEngine_Quaternion_o UVar41;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o q;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Vector3_o axis;
		UnityEngine_Vector3_o up;
		UnityEngine_Vector3_o up_00;
		float fStack_98;
		float fStack_88;
		float fStack_84;
		undefined1 auStack_80 [12];
		float fStack_74;
		float fVar17;

		fVar15 = targetRot.w;
		fVar11 = targetRot.z;
		fVar10 = targetRot.y;
		fVar8 = targetRot.x;
		auStack_80._0_4_ = 0.0;
		auStack_80._4_4_ = 0.0;
		stack0xffffffffffffff88 = 0;
		if (this.ready == false) {
			return;
		}
		if (root == null) goto LAB_02aa74a8;
		UVar37 = UnityEngine_Transform.get_lossyScale(root);
		if (0.0 < this.clavicleFollow) {
			if (this.upperArm == null) goto LAB_02aa74a8;
			UVar38 = UnityEngine_Transform.get_position(this.upperArm);
			if (this.clavicle == null) goto LAB_02aa74a8;
			UVar39 = UnityEngine_Transform.get_position(this.clavicle);
			if (this.clavicle == null) goto LAB_02aa74a8;
			fVar30 = UVar38.x - UVar39.x;
			fVar31 = UVar38.y - UVar39.y;
			fVar32 = UVar38.z - UVar39.z;
			UVar38 = UnityEngine_Transform.get_position(this.clavicle);
			if (1e-08 < fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31) {
				UVar39.x = targetPos.x - UVar38.x;
				UVar39.y = targetPos.y - UVar38.y;
				UVar39.z = targetPos.z - UVar38.z;
				if (1e-08 < UVar39.z * UVar39.z + UVar39.x * UVar39.x + UVar39.y * UVar39.y) {
					UVar38.y = fVar31;
					UVar38.x = fVar30;
					UVar38.z = fVar32;
					UVar40 = UnityEngine_Quaternion.FromToRotation(UVar38,UVar39);
					UnityEngine_Quaternion.Internal_ToAxisAngleRad(UVar40,auStack_80,&fStack_74);
					fVar31 = fStack_74 * 57.29578;
					fVar32 = this.maxClavicleAngle;
					fVar30 = fVar31 + -360.0;
					if (fVar31 <= 180.0) {
						fVar30 = fVar31;
					}
					fVar30 = this.clavicleFollow * fVar30;
					fVar31 = fVar32;
					if (fVar30 <= fVar32) {
						fVar31 = fVar30;
					}
					if (fVar30 < -fVar32) {
						fVar31 = -fVar32;
					}
					stack0xffffffffffffff88 = CONCAT44(fVar31,auStack_80._8_4_);
					if ((~auStack_80._0_4_ & 0x7f800000) != 0) {
						pUVar2 = this.clavicle;
						axis.z = (float)auStack_80._8_4_;
						axis.x = (float)auStack_80._0_4_;
						axis.y = (float)auStack_80._4_4_;
						UVar40 = UnityEngine_Quaternion.AngleAxis(fVar31,axis);
						fVar28 = UVar40.w;
						fVar32 = UVar40.z;
						fVar31 = UVar40.y;
						fVar30 = UVar40.x;
						if (this.clavicle == null) goto LAB_02aa74a8;
						UVar40 = UnityEngine_Transform.get_rotation(this.clavicle);
						fVar3 = UVar40.w;
						fVar19 = UVar40.z;
						fVar12 = UVar40.y;
						fVar33 = UVar40.x;
						if (pUVar2 == null) goto LAB_02aa74a8;
						UVar40.w = ((fVar28 * fVar3 - fVar30 * fVar33) - fVar31 * fVar12) - fVar32 * fVar19;
						UVar40.z = (fVar30 * fVar12 + fVar28 * fVar19 + fVar32 * fVar3) - fVar31 * fVar33;
						UVar40.y = (fVar32 * fVar33 + fVar28 * fVar12 + fVar31 * fVar3) - fVar30 * fVar19;
						UVar40.x = (fVar31 * fVar19 + fVar28 * fVar33 + fVar30 * fVar3) - fVar32 * fVar12;
						UnityEngine_Transform.set_rotation(pUVar2,UVar40);
					}
				}
			}
		}
		if (this.upperArm != null) {
			UVar38 = UnityEngine_Transform.get_position(this.upperArm);
			fVar32 = UVar38.z;
			fVar31 = UVar38.y;
			fVar30 = UVar38.x;
			fVar33 = targetPos.x - fVar30;
			fVar28 = targetPos.y - fVar31;
			fStack_84 = targetPos.z - fVar32;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fStack_84 * fStack_84 + fVar33 * fVar33 + fVar28 * fVar28);
			fStack_88 = UVar37.x * this.upperLen;
			fVar26 = UVar37.x * this.foreLen;
			fVar3 = this.straightness * (fStack_88 + fVar26);
			fVar12 = 1.0;
			if ((fVar3 < fVar19) && (fVar12 = 1.0, 1e-05 < fVar3)) {
				fVar12 = fVar19 / fVar3;
				if (this.maxStretch <= fVar19 / fVar3) {
					fVar12 = this.maxStretch;
				}
				fVar26 = fVar26 * fVar12;
				fStack_88 = fStack_88 * fVar12;
			}
			if (this.foreArm != null) {
				UVar37.z = fVar12 * (this.foreBindLocalPos).z;
				UVar37.y = fVar12 * (this.foreBindLocalPos).y;
				UVar37.x = fVar12 * (this.foreBindLocalPos).x;
				UnityEngine_Transform.set_localPosition(this.foreArm,UVar37);
				if (this.hand != null) {
					value.z = fVar12 * (this.handBindLocalPos).z;
					value.y = fVar12 * (this.handBindLocalPos).y;
					value.x = fVar12 * (this.handBindLocalPos).x;
					UnityEngine_Transform.set_localPosition(this.hand,value);
					if (fVar19 <= 1e-05) {
						UVar37 = UnityEngine_Transform.TransformDirection(root,(this.upperDirModel).x,(this.upperDirModel).y, (this.upperDirModel).z);
						fStack_84 = UVar37.z;
						fVar28 = UVar37.y;
						fVar33 = UVar37.x;
					}
					else {
						fVar28 = fVar28 / fVar19;
						fVar33 = fVar33 / fVar19;
						fStack_84 = fStack_84 / fVar19;
					}
					fVar12 = (fVar26 + fStack_88) * this.straightness;
					fVar3 = ABS(fStack_88 - fVar26) + 0.0001;
					if (fVar19 <= fVar12) {
						fVar12 = fVar19;
					}
					if (fVar19 < fVar3) {
						fVar12 = fVar3;
					}
					fVar3 = ((fStack_88 * fStack_88 + fVar12 * fVar12) - fVar26 * fVar26) / ((fStack_88 + fStack_88) * fVar12);
					fVar12 = fVar3;
					if (1.0 < fVar3) {
						fVar12 = 1.0;
					}
					if (fVar3 < -1.0) {
						fVar12 = -1.0;
					}
					fVar3 = fStack_84 * fStack_84 + fVar33 * fVar33 + fVar28 * fVar28;
					if (UnityEngine_Mathf.Epsilon <= fVar3) {
						fVar4 = elbowHint.z * fStack_84 + elbowHint.x * fVar33 + elbowHint.y * fVar28;
						elbowHint.x = elbowHint.x - (fVar33 * fVar4) / fVar3;
						elbowHint.y = elbowHint.y - (fVar28 * fVar4) / fVar3;
						elbowHint.z = elbowHint.z - (fStack_84 * fVar4) / fVar3;
					}
					if (elbowHint.x * elbowHint.x + elbowHint.y * elbowHint.y + elbowHint.z * elbowHint.z < 1e-06) {
						UVar37 = UnityEngine_Transform.get_forward(root);
						elbowHint.x = -UVar37.x;
						elbowHint.y = -UVar37.y;
						elbowHint.z = -UVar37.z;
						if (UnityEngine_Mathf.Epsilon <= fVar3) {
							fVar4 = (fVar28 * elbowHint.y - fVar33 * UVar37.x) - fStack_84 * UVar37.z;
							elbowHint.x = elbowHint.x - (fVar33 * fVar4) / fVar3;
							elbowHint.y = elbowHint.y - (fVar28 * fVar4) / fVar3;
							elbowHint.z = elbowHint.z - (fStack_84 * fVar4) / fVar3;
						}
					}
					if (elbowHint.x * elbowHint.x + elbowHint.y * elbowHint.y + elbowHint.z * elbowHint.z < 1e-06) {
						UVar37 = UnityEngine_Transform.get_up(root);
						elbowHint.x = -UVar37.x;
						elbowHint.y = -UVar37.y;
						elbowHint.z = -UVar37.z;
						if (UnityEngine_Mathf.Epsilon <= fVar3) {
							fVar4 = (fVar28 * elbowHint.y - fVar33 * UVar37.x) - fStack_84 * UVar37.z;
							elbowHint.x = elbowHint.x - (fVar33 * fVar4) / fVar3;
							elbowHint.y = elbowHint.y - (fVar28 * fVar4) / fVar3;
							elbowHint.z = elbowHint.z - (fStack_84 * fVar4) / fVar3;
						}
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar3 = SQRT(elbowHint.z * elbowHint.z + elbowHint.x * elbowHint.x + elbowHint.y * elbowHint.y);
					if (fVar3 <= 1e-05) {
						pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar4 = (pUVar1.zeroVector).x;
						fVar27 = (pUVar1.zeroVector).y;
						fVar3 = (pUVar1.zeroVector).z;
					}
					else {
						fVar4 = elbowHint.x / fVar3;
						fVar27 = elbowHint.y / fVar3;
						fVar3 = elbowHint.z / fVar3;
					}
					fVar5 = fStack_88 * fVar12;
					fVar29 = fStack_88 * SQRT(1.0 - fVar12 * fVar12);
					fVar12 = (fVar26 + fStack_88) * this.straightness;
					if (fVar12 <= fVar19) {
						fVar19 = fVar12;
					}
					fVar12 = fVar33 * fVar27 - fVar28 * fVar4;
					fStack_98 = fVar28 * fVar3 - fStack_84 * fVar27;
					fVar26 = fStack_84 * fVar4 - fVar33 * fVar3;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar12 * fVar12 + fStack_98 * fStack_98 + fVar26 * fVar26);
					fVar34 = fVar30 + fVar33 * fVar5 + fVar29 * fVar4;
					fVar4 = fVar31 + fVar28 * fVar5 + fVar29 * fVar27;
					fVar3 = fVar32 + fStack_84 * fVar5 + fVar29 * fVar3;
					if (fVar6 <= 1e-05) {
						pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_98 = (pUVar1.zeroVector).x;
						fVar26 = (pUVar1.zeroVector).y;
						fVar12 = (pUVar1.zeroVector).z;
					}
					else {
						fStack_98 = fStack_98 / fVar6;
						fVar26 = fVar26 / fVar6;
						fVar12 = fVar12 / fVar6;
					}
					UVar40 = UnityEngine_Transform.get_rotation(root);
					fVar16 = UVar40.w;
					fVar13 = UVar40.z;
					fVar6 = UVar40.y;
					fVar27 = UVar40.x;
					pUVar2 = this.upperArm;
					forward.x = fVar34 - fVar30;
					forward.y = fVar4 - fVar31;
					forward.z = fVar3 - fVar32;
					up.y = fVar26;
					up.x = fStack_98;
					up.z = fVar12;
					UVar41 = Wardraft_Player_ArmIK.Frame(forward,up,method_00);
					fVar17 = UVar41.w;
					fVar24 = UVar41.z;
					fVar20 = UVar41.y;
					fVar5 = UVar41.x;
					UVar37 = UnityEngine_Quaternion.op_Multiply(UVar40,this.upperDirModel);
					UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,this.bendNormalModel);
					UVar41 = Wardraft_Player_ArmIK.Frame(UVar37,UVar38,method_01);
					UVar41 = UnityEngine_Quaternion.Inverse(UVar41);
					fVar18 = UVar41.w;
					fVar14 = UVar41.z;
					fVar22 = UVar41.y;
					fVar29 = UVar41.x;
					if (pUVar2 != null) {
						fVar7 = (fVar5 * fVar22 + fVar17 * fVar14 + fVar24 * fVar18) - fVar20 * fVar29;
						fVar21 = (this.upperBindModel).x;
						fVar23 = (this.upperBindModel).y;
						fVar35 = (this.upperBindModel).z;
						fVar36 = (this.upperBindModel).w;
						fVar9 = ((fVar17 * fVar18 - fVar5 * fVar29) - fVar20 * fVar22) - fVar24 * fVar14;
						fVar25 = (fVar24 * fVar29 + fVar17 * fVar22 + fVar20 * fVar18) - fVar5 * fVar14;
						fVar20 = (fVar20 * fVar14 + fVar17 * fVar29 + fVar5 * fVar18) - fVar24 * fVar22;
						fVar5 = (fVar6 * fVar35 + fVar16 * fVar21 + fVar27 * fVar36) - fVar13 * fVar23;
						fVar24 = (fVar13 * fVar21 + fVar16 * fVar23 + fVar6 * fVar36) - fVar27 * fVar35;
						fVar29 = (fVar27 * fVar23 + fVar16 * fVar35 + fVar13 * fVar36) - fVar6 * fVar21;
						fVar22 = ((fVar16 * fVar36 - fVar27 * fVar21) - fVar6 * fVar23) - fVar13 * fVar35;
						UVar41.w = ((fVar9 * fVar22 - fVar20 * fVar5) - fVar25 * fVar24) - fVar7 * fVar29;
						UVar41.z = (fVar20 * fVar24 + fVar9 * fVar29 + fVar7 * fVar22) - fVar25 * fVar5;
						UVar41.y = (fVar7 * fVar5 + fVar9 * fVar24 + fVar25 * fVar22) - fVar20 * fVar29;
						UVar41.x = (fVar25 * fVar29 + fVar9 * fVar5 + fVar20 * fVar22) - fVar7 * fVar24;
						UnityEngine_Transform.set_rotation(pUVar2,UVar41);
						forward_00.x = (fVar30 + fVar33 * fVar19) - fVar34;
						forward_00.y = (fVar31 + fVar28 * fVar19) - fVar4;
						forward_00.z = (fVar32 + fStack_84 * fVar19) - fVar3;
						up_00.y = fVar26;
						up_00.x = fStack_98;
						up_00.z = fVar12;
						UVar41 = Wardraft_Player_ArmIK.Frame(forward_00,up_00,method_02);
						fVar4 = UVar41.w;
						fVar19 = UVar41.z;
						fVar28 = UVar41.y;
						fVar30 = UVar41.x;
						UVar37 = UnityEngine_Quaternion.op_Multiply(UVar40,this.foreDirModel);
						UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,this.bendNormalModel);
						UVar40 = Wardraft_Player_ArmIK.Frame(UVar37,UVar38,method_03);
						UVar40 = UnityEngine_Quaternion.Inverse(UVar40);
						fVar5 = UVar40.w;
						fVar3 = UVar40.z;
						fVar33 = UVar40.y;
						fVar31 = UVar40.x;
						fVar12 = (this.foreBindModel).x;
						fVar26 = (this.foreBindModel).y;
						fVar32 = (this.foreBindModel).z;
						fVar22 = (this.foreBindModel).w;
						fVar34 = (fVar28 * fVar3 + fVar4 * fVar31 + fVar30 * fVar5) - fVar19 * fVar33;
						fVar20 = (fVar19 * fVar31 + fVar4 * fVar33 + fVar28 * fVar5) - fVar30 * fVar3;
						fVar29 = (fVar30 * fVar33 + fVar4 * fVar3 + fVar19 * fVar5) - fVar28 * fVar31;
						fVar28 = ((fVar4 * fVar5 - fVar30 * fVar31) - fVar28 * fVar33) - fVar19 * fVar3;
						fVar33 = (fVar6 * fVar32 + fVar16 * fVar12 + fVar27 * fVar22) - fVar13 * fVar26;
						fVar3 = (fVar13 * fVar12 + fVar16 * fVar26 + fVar6 * fVar22) - fVar27 * fVar32;
						fVar31 = (fVar27 * fVar26 + fVar16 * fVar32 + fVar13 * fVar22) - fVar6 * fVar12;
						fVar30 = ((fVar16 * fVar22 - fVar27 * fVar12) - fVar6 * fVar26) - fVar13 * fVar32;
						fVar19 = (fVar20 * fVar31 + fVar28 * fVar33 + fVar34 * fVar30) - fVar29 * fVar3;
						fVar12 = (fVar29 * fVar33 + fVar28 * fVar3 + fVar20 * fVar30) - fVar34 * fVar31;
						fVar32 = (fVar34 * fVar3 + fVar28 * fVar31 + fVar29 * fVar30) - fVar20 * fVar33;
						fVar30 = ((fVar28 * fVar30 - fVar34 * fVar33) - fVar20 * fVar3) - fVar29 * fVar31;
						if (0.0 < this.forearmTwist) {
							fVar31 = (this.handBindLocal).x;
							fVar33 = (this.handBindLocal).y;
							fVar3 = (this.handBindLocal).z;
							fVar28 = (this.handBindLocal).w;
							rotation.x = (fVar12 * fVar3 + fVar30 * fVar31 + fVar19 * fVar28) - fVar32 * fVar33;
							rotation.y = (fVar32 * fVar31 + fVar30 * fVar33 + fVar12 * fVar28) - fVar19 * fVar3;
							rotation.z = (fVar19 * fVar33 + fVar30 * fVar3 + fVar32 * fVar28) - fVar12 * fVar31;
							rotation.w = ((fVar30 * fVar28 - fVar19 * fVar31) - fVar12 * fVar33) - fVar32 * fVar3;
							UVar40 = UnityEngine_Quaternion.Inverse(rotation);
							fVar3 = UVar40.w;
							fVar33 = UVar40.z;
							fVar28 = UVar40.y;
							fVar31 = UVar40.x;
							UVar40 = UnityEngine_Quaternion.Inverse(this.handBindLocal);
							UVar37 = UnityEngine_Quaternion.op_Multiply(UVar40,this.forearmTwistAxisLocal);
							q.y = (fVar8 * fVar33 + fVar10 * fVar3 + fVar15 * fVar28) - fVar11 * fVar31;
							q.x = (fVar11 * fVar28 + fVar8 * fVar3 + fVar15 * fVar31) - fVar10 * fVar33;
							q.w = ((fVar15 * fVar3 - fVar8 * fVar31) - fVar10 * fVar28) - fVar11 * fVar33;
							q.z = (fVar10 * fVar31 + fVar11 * fVar3 + fVar15 * fVar33) - fVar8 * fVar28;
							fVar8 = Wardraft_Player_ArmIK.TwistAngle(q,UVar37,method_04);
							UVar40 = UnityEngine_Quaternion.AngleAxis(fVar8 * this.forearmTwist,this.forearmTwistAxisLocal);
							fVar28 = UVar40.w;
							fVar15 = UVar40.z;
							fVar10 = UVar40.y;
							fVar8 = UVar40.x;
							fVar4 = fVar19 * fVar8;
							fVar33 = fVar32 * fVar10;
							fVar3 = fVar32 * fVar8;
							fVar11 = fVar12 * fVar10;
							fVar26 = fVar19 * fVar15;
							fVar31 = fVar32 * fVar15;
							fVar32 = (fVar19 * fVar10 + fVar30 * fVar15 + fVar32 * fVar28) - fVar12 * fVar8;
							fVar19 = (fVar12 * fVar15 + fVar30 * fVar8 + fVar19 * fVar28) - fVar33;
							fVar12 = (fVar3 + fVar30 * fVar10 + fVar12 * fVar28) - fVar26;
							fVar30 = ((fVar30 * fVar28 - fVar4) - fVar11) - fVar31;
						}
						if (this.foreArm != null) {
							value_00.y = fVar12;
							value_00.x = fVar19;
							value_00.w = fVar30;
							value_00.z = fVar32;
							UnityEngine_Transform.set_rotation(this.foreArm,value_00);
							if (this.hand != null) {
								UnityEngine_Transform.set_rotation(this.hand,targetRot);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02aa74a8:
		ThrowNullReferenceException();
	}

	private static Quaternion Frame(Vector3 forward, Vector3 up)
	{
		UnityEngine_Quaternion_o UVar1;
		undefined8 uStack_40;
		undefined8 uStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_20;
		float fStack_1c;
		float fStack_18;

		fStack_28 = up.z;
		fStack_2c = up.y;
		fStack_30 = up.x;
		fStack_18 = forward.z;
		fStack_1c = forward.y;
		fStack_20 = forward.x;
		if (fStack_18 * fStack_18 + fStack_20 * fStack_20 + fStack_1c * fStack_1c < 1e-10) {
			return UnityEngine_Quaternion.identityQuaternion;
		}
		uStack_40 = 0;
		uStack_38 = 0;
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28)(&fStack_20,&fStack_30,&uStack_40);
		UVar1.z = (float)(undefined4)uStack_38;
		UVar1.w = (float)uStack_38._4_4_;
		UVar1.x = (float)(undefined4)uStack_40;
		UVar1.y = (float)uStack_40._4_4_;
		return UVar1;
	}

	private static float TwistAngle(Quaternion q, Vector3 axis)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar4 = q.w;
		fVar2 = q.z * axis.z + q.x * axis.x + q.y * axis.y;
		fVar1 = axis.x * fVar2;
		fVar3 = axis.y * fVar2;
		fVar5 = axis.z * fVar2;
		fVar3 = SQRT(fVar4 * fVar4 + fVar5 * fVar5 + fVar1 * fVar1 + fVar3 * fVar3);
		fVar1 = 0.0;
		if (1e-06 <= fVar3) {
			fVar1 = (float)func_0x05699b90(fVar2 / fVar3,fVar4 / fVar3);
			fVar2 = (fVar1 + fVar1) * 57.29578;
			fVar1 = fVar2 + -360.0;
			if (fVar2 <= 180.0) {
				fVar1 = fVar2;
			}
			if (fVar1 < -180.0) {
				fVar1 = fVar1 + 360.0;
			}
		}
		return fVar1;
	}

	public void .ctor()
	{
		this.forearmTwist = 0.5;
		this.maxStretch = 2.5;
		this.straightness = 0.985;
		this.clavicleFollow = 0.3;
		this.maxClavicleAngle = 25.0;
		return;
	}
}

