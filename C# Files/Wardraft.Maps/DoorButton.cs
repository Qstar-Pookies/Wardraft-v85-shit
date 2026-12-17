// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class DoorButton : MonoBehaviour // TypeDefIndex: 593
{
	// Fields
	public RollDoor door; // 0x20
	[Tooltip("Cap radius (m) and how far its front face stands out of the box at rest (m).")]
	public float capRadius; // 0x28
	[Tooltip("Cap radius (m) and how far its front face stands out of the box at rest (m).")]
	public float capFront; // 0x2C
	private Vector3 restLocal; // 0x30
	private float depth; // 0x3C
	private float shown; // 0x40
	private bool latched; // 0x44
	[CompilerGenerated]
	private int <Presses>k__BackingField; // 0x48
	private static readonly List<Collider> colliderBuffer; // 0x0
	private static LocalHandInput localInput; // 0x8
	private static float nextFind; // 0x10

	// Properties
	public int Presses { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Presses()
	{
		return this._Presses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Presses(int value)
	{
		this._Presses_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		UnityEngine_Transform_o *pUVar1;
		float capFront;
		float capRadius;
		UnityEngine_Vector3_o UVar2;

		pUVar1 = UnityEngine_Component.get_transform(this);
		capRadius = this.capRadius;
		capFront = this.capFront;
		if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_PressLabels_TypeInfo);
		}
		Wardraft_Interaction_PressLabels.Adopt(pUVar1,capRadius,capFront);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar2 = UnityEngine_Transform.get_localPosition(pUVar1);
			(this.restLocal).x = UVar2.x;
			(this.restLocal).y = UVar2.y;
			(this.restLocal).z = UVar2.z;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		uint now;
		Wardraft_Maps_DoorSettings_o *s;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Maps_MapDoors_o *__this_02;
		Wardraft_Maps_RollDoor_o *pWVar3;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *__this_03;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o rotation;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_T__o *pSStack_80;
		undefined8 uStack_78;

		s = Wardraft_Maps_DoorSettings.Get(this);
		fVar4 = Wardraft_Maps_DoorButton.PushDepth(this,s,in_x2);
		fVar6 = this.depth;
		if (fVar4 <= fVar6) {
			if (s == null) goto LAB_02832d00;
			fVar7 = s.buttonReturnSpeed;
			fVar8 = UnityEngine_Time.get_deltaTime();
			fVar9 = fVar7 * fVar8;
			fVar5 = fVar9;
			if (fVar4 - fVar6 < 0.0) {
				fVar5 = -(fVar7 * fVar8);
			}
			fVar5 = fVar6 + fVar5;
			if (ABS(fVar4 - fVar6) <= fVar9) {
				fVar5 = fVar4;
			}
			this.depth = fVar5;
		}
		else {
			this.depth = fVar4;
			fVar5 = fVar4;
			if (s == null) goto LAB_02832d00;
		}
		if (s.buttonTravel <= fVar5) {
			fVar5 = s.buttonTravel;
		}
		if (0.0002 < ABS(fVar5 - this.shown)) {
			this.shown = fVar5;
			pUVar2 = UnityEngine_Component.get_transform(this);
			fVar6 = (this.restLocal).x;
			fVar9 = (this.restLocal).y;
			fVar8 = (this.restLocal).z;
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 == null) {
		LAB_02832d00:
				ThrowNullReferenceException();
			}
			rotation = UnityEngine_Transform.get_localRotation(__this_00);
			UVar10 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			if (pUVar2 == null) goto LAB_02832d00;
			UVar11.z = fVar8 - fVar5 * UVar10.z;
			UVar11.y = fVar9 - fVar5 * UVar10.y;
			UVar11.x = fVar6 - fVar5 * UVar10.x;
			UnityEngine_Transform.set_localPosition(pUVar2,UVar11);
		}
		if (this.latched == false) {
			if (s.pressDepth <= fVar4) {
				this.latched = true;
				pSStack_80 = 0x0;
				uStack_78._0_4_ = 0;
				uStack_78._4_4_ = 0;
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = this.door;
				__this_02 = Wardraft_Maps_MapDoors._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
				if (!bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_02,null);
					if (!bVar1) {
						pWVar3 = this.door;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						now = Wardraft_Maps_MapEvents.get_NowMs();
						if (__this_02 != null) {
							bVar1 = Wardraft_Maps_MapDoors.AcceptsPress((ulong)now,pWVar3,now,in_x3);
							if (!bVar1) {
								return;
							}
							this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
							if (s != null) {
								set = s.buttonClick;
								pUVar2 = UnityEngine_Component.get_transform(this);
								if (pUVar2 != null) {
									UVar10 = UnityEngine_Transform.get_position(pUVar2);
									Wardraft_Audio_SfxPool.Play(set,UVar10,1.0,5);
									if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_01 = Wardraft_Interaction_HandGrabber.All;
									if (__this_01 != null) {
										System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
										uStack_78._0_4_ = SStack_98._index;
										uStack_78._4_4_ = SStack_98._version;
										pSStack_80 = SStack_98._list;
										fVar4 = 3.4028235e+38;
										__this_03 = 0x0;
										while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &pSStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar1) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Equality(SStack_98._current, 0x0);
											if (!bVar1) {
												pUVar2 = UnityEngine_Component.get_transform(SStack_98._current);
												UVar10 = UnityEngine_Transform.get_position(pUVar2);
												pUVar2 = UnityEngine_Component.get_transform(this);
												UVar11 = UnityEngine_Transform.get_position(pUVar2);
												fVar6 = UVar10.x - UVar11.x;
												fVar5 = UVar10.y - UVar11.y;
												fVar8 = UVar10.z - UVar11.z;
												fVar6 = fVar8 * fVar8 + fVar6 * fVar6 + fVar5 * fVar5;
												if (fVar6 < fVar4) {
													fVar4 = fVar6;
													__this_03 = SStack_98._current;
												}
											}
										}
										System_Collections_Generic_List_Enumerator<object>.Dispose(&pSStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										method_00 = 0x0;
										bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
										if (bVar1) {
											if (__this_03 == null) goto LAB_02833e04;
											Wardraft_Interaction_HandGrabber.Haptic(__this_03,s.hapticAmplitude,s.hapticDuration);
										}
										Wardraft_Maps_MapDoors.RequestToggle(__this_02,this.door,method_00);
										return;
									}
								}
							}
						}
		LAB_02833e04:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		else if (fVar4 <= s.releaseDepth) {
			this.latched = false;
		}
		return;
	}

	private void Press(DoorSettings s)
	{
		Il2CppObject *x;
		bool bVar1;
		uint now;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Maps_MapDoors_o *__this_01;
		Wardraft_Maps_RollDoor_o *pWVar3;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = this.door;
		__this_01 = Wardraft_Maps_MapDoors._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
			if (!bVar1) {
				pWVar3 = this.door;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				now = Wardraft_Maps_MapEvents.get_NowMs();
				if (__this_01 != null) {
					bVar1 = Wardraft_Maps_MapDoors.AcceptsPress((ulong)now,pWVar3,now,in_x3);
					if (!bVar1) {
						return;
					}
					this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
					if (s != null) {
						set = s.buttonClick;
						pUVar2 = UnityEngine_Component.get_transform(this);
						if (pUVar2 != null) {
							UVar8 = UnityEngine_Transform.get_position(pUVar2);
							Wardraft_Audio_SfxPool.Play(set,UVar8,1.0,5);
							if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Interaction_HandGrabber.All;
							if (__this_00 != null) {
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
								SStack_80._index = SStack_98._index;
								SStack_80._version = SStack_98._version;
								SStack_80._list = SStack_98._list;
								SStack_80._current = SStack_98._current;
								fVar4 = 3.4028235e+38;
								__this_02 = 0x0;
								while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_80._current, bVar1) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Equality(x,null);
									if (!bVar1) {
										pUVar2 = UnityEngine_Component.get_transform(x);
										UVar8 = UnityEngine_Transform.get_position(pUVar2);
										pUVar2 = UnityEngine_Component.get_transform(this);
										UVar9 = UnityEngine_Transform.get_position(pUVar2);
										fVar5 = UVar8.x - UVar9.x;
										fVar6 = UVar8.y - UVar9.y;
										fVar7 = UVar8.z - UVar9.z;
										fVar5 = fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6;
										if (fVar5 < fVar4) {
											fVar4 = fVar5;
											__this_02 = x;
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								method_00 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
								if (bVar1) {
									if (__this_02 == null) goto LAB_02833e04;
									Wardraft_Interaction_HandGrabber.Haptic(__this_02,s.hapticAmplitude,s.hapticDuration);
								}
								Wardraft_Maps_MapDoors.RequestToggle(__this_01,this.door,method_00);
								return;
							}
						}
					}
				}
		LAB_02833e04:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private float PushDepth(DoorSettings s)
	{
		UnityEngine_Transform_o *__this_00;
		byte bVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Maps_DoorButton_c *method_00;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		Wardraft_Player_FingerCurl_o *pWVar5;
		System_Collections_Generic_List_HandGrabber__o *__this_02;
		System_Collections_Generic_List_Collider__o *__this_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		bool bVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		UnityEngine_Transform_array **ppUVar8;
		ulonglong uVar9;
		UnityEngine_Object_o *x;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Transform_array *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		int iVar12;
		int iVar13;
		float fVar14;
		float fVar15;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o tip;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o front;
		UnityEngine_Vector3_o front_00;
		UnityEngine_Vector3_o front_01;
		System_Collections_Generic_List_Enumerator_T__o SStack_118;
		System_Collections_Generic_List_T__o *pSStack_100;
		undefined8 uStack_f8;
		UnityEngine_Object_o *pUStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		float fVar16;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		pSStack_100 = 0x0;
		uStack_f8._0_4_ = 0;
		uStack_f8._4_4_ = 0;
		pUStack_f0 = 0x0;
		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			return 0.0;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar7 != null) && (pWVar7._LocalDead_k__BackingField != false)) {
			return 0.0;
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_028339bc;
		pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_028339bc;
		if (bVar3) {
			pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
			if (pUVar4 == null) goto LAB_028339bc;
			UVar23 = UnityEngine_Transform.TransformPoint(pUVar4,(this.restLocal).x,(this.restLocal).y,(this.restLocal).z);
			fVar21 = UVar23.z;
			fVar22 = UVar23.y;
			fVar14 = UVar23.x;
		}
		else {
			UVar23 = UnityEngine_Transform.get_position(pUVar4);
			fVar21 = UVar23.z;
			fVar22 = UVar23.y;
			fVar14 = UVar23.x;
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_028339bc;
		UVar23 = UnityEngine_Transform.get_forward(pUVar4);
		if (x_00 == null) goto LAB_028339bc;
		fVar19 = this.capFront;
		pUVar4 = x_00.leftHandFollower;
		pUVar11 = x_00.rightHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		point.x = fVar14 + UVar23.x * fVar19;
		fVar22 = fVar22 + UVar23.y * fVar19;
		fVar21 = fVar21 + UVar23.z * fVar19;
		bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar3) {
		LAB_02833190:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
			if (bVar3) {
				return 0.0;
			}
			if (pUVar11 == null) goto LAB_028339bc;
			UVar23 = UnityEngine_Transform.get_position(pUVar11);
			fVar14 = UVar23.x - point.x;
			fVar19 = UVar23.y - fVar22;
			fVar17 = UVar23.z - fVar21;
			if (6.25 < fVar17 * fVar17 + fVar14 * fVar14 + fVar19 * fVar19) {
				return 0.0;
			}
		}
		else {
			if (pUVar4 == null) goto LAB_028339bc;
			UVar23 = UnityEngine_Transform.get_position(pUVar4);
			fVar14 = UVar23.x - point.x;
			fVar19 = UVar23.y - fVar22;
			fVar17 = UVar23.z - fVar21;
			if (6.25 < fVar17 * fVar17 + fVar14 * fVar14 + fVar19 * fVar19) goto LAB_02833190;
		}
		fVar14 = 0.0;
		bVar3 = true;
		do {
			bVar6 = bVar3;
			__this_00 = pUVar4;
			if (!bVar6) {
				__this_00 = pUVar11;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				if (__this_00 == null) goto LAB_028339bc;
				UVar23 = UnityEngine_Transform.get_position(__this_00);
				fVar19 = UVar23.x - point.x;
				fVar17 = UVar23.y - fVar22;
				fVar20 = UVar23.z - fVar21;
				if (fVar20 * fVar20 + fVar19 * fVar19 + fVar17 * fVar17 <= 0.25) {
					if (s == null) goto LAB_028339bc;
					UVar24.y = fVar22;
					UVar24.x = point.x;
					UVar24.z = fVar21;
					fVar19 = Wardraft_Maps_DoorButton.Depth(this,UVar23,s.handRadius,UVar24,method_01);
					if (fVar14 <= fVar19) {
						fVar14 = fVar19;
					}
				}
			}
			bVar3 = false;
		} while (bVar6);
		method_00 = Wardraft_Maps_DoorButton_TypeInfo;
		if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		__this_01 = Wardraft_Maps_DoorButton.LocalRig(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar3) {
			if (__this_01 == null) goto LAB_028339bc;
			iVar12 = 0;
			do {
				pWVar5 = Wardraft_Player_PlayerModelRig.Fingers(__this_01,iVar12 == 0);
				if (pWVar5 != null) {
					iVar13 = 0;
					fVar19 = fVar14;
					do {
						fVar14 = fVar19;
						if ((iVar12 != 1) || (iVar13 == 0)) {
							ppUVar8 = &pWVar5.index;
							if ((iVar13 != 0) && (ppUVar8 = &pWVar5.grip, iVar13 == 1)) {
								ppUVar8 = &pWVar5.thumb;
							}
							pUVar10 = *ppUVar8;
							if ((pUVar10 != null) && (uVar9 = pUVar10.Length, uVar9 != 0)) {
								pUVar4 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((uVar9 << 0x20) + -0x100000000) >> 0x1d));
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
								if (!bVar3) {
									if (pUVar4 == null) goto LAB_028339bc;
									UVar23 = UnityEngine_Transform.get_position(pUVar4);
									fVar17 = UVar23.x - point.x;
									fVar20 = UVar23.y - fVar22;
									fVar18 = UVar23.z - fVar21;
									if (fVar18 * fVar18 + fVar17 * fVar17 + fVar20 * fVar20 <= 0.25) {
										if ((int)pUVar10.Length < 2) {
											pUVar11 = 0x0;
										}
										else {
											pUVar11 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((pUVar10.Length << 0x20) + -0x200000000) >> 0x1d));
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
										UVar23 = UnityEngine_Transform.get_position(pUVar4);
										fVar18 = UVar23.z;
										fVar20 = UVar23.y;
										fVar17 = UVar23.x;
										method_02 = extraout_x1;
										if (bVar3) {
											UVar23 = UnityEngine_Transform.get_position(pUVar4);
											if (pUVar11 == null) goto LAB_028339bc;
											UVar24 = UnityEngine_Transform.get_position(pUVar11);
											fVar17 = fVar17 + (UVar23.x - UVar24.x) * 0.85;
											fVar20 = fVar20 + (UVar23.y - UVar24.y) * 0.85;
											fVar18 = fVar18 + (UVar23.z - UVar24.z) * 0.85;
											method_02 = extraout_x1_00;
										}
										if (s == null) goto LAB_028339bc;
										UVar23.y = fVar20;
										UVar23.x = fVar17;
										UVar23.z = fVar18;
										front.y = fVar22;
										front.x = point.x;
										front.z = fVar21;
										fVar15 = Wardraft_Maps_DoorButton.Depth(this,UVar23,s.fingertipRadius,front,method_02);
										UVar23 = UnityEngine_Transform.get_position(pUVar4);
										p.x = UVar23.x + (fVar17 - UVar23.x) * 0.5;
										p.y = UVar23.y + (fVar20 - UVar23.y) * 0.5;
										p.z = UVar23.z + (fVar18 - UVar23.z) * 0.5;
										front_00.y = fVar22;
										front_00.x = point.x;
										front_00.z = fVar21;
										fVar16 = Wardraft_Maps_DoorButton.Depth(this,p,s.fingertipRadius,front_00,method_03);
										if (fVar15 <= fVar16) {
											fVar15 = fVar16;
										}
										if (fVar19 < fVar15) {
											if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											tip.y = fVar20;
											tip.x = fVar17;
											tip.z = fVar18;
											bVar3 = Wardraft_Player_VisibleHands.TipReachable(__this_01,iVar12 == 0,tip,0.045);
											fVar14 = fVar15;
											if (!bVar3) {
												fVar14 = fVar19;
											}
										}
									}
								}
							}
						}
						iVar13 = iVar13 + 1;
						fVar19 = fVar14;
					} while (iVar13 != 3);
				}
				iVar12 = iVar12 + 1;
			} while (iVar12 != 2);
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Interaction_HandGrabber.All;
		if (__this_02 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,__this_02,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_c0._index = SStack_118._index;
			SStack_c0._version = SStack_118._version;
			SStack_c0._list = SStack_118._list;
			SStack_c0._current = SStack_118._current;
			while( true ) {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					pIVar2 = SStack_c0._current;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						return fVar14;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
				} while (bVar3);
				if (pIVar2 == null) break;
				x = (((long)pIVar2 + 0x30)).monitor;
				if (x != null) {
					bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if ((bVar1 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_Component_TypeInfo)) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar3) {
							pUVar4 = UnityEngine_Component.get_transform(x);
							UVar23 = UnityEngine_Transform.get_position(pUVar4);
							fVar19 = UVar23.x - point.x;
							fVar20 = UVar23.z - fVar21;
							fVar17 = UVar23.y - fVar22;
							if (fVar20 * fVar20 + fVar19 * fVar19 + fVar17 * fVar17 <= 4.0) {
								if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Component.GetComponentsInChildren<object>(x,  Wardraft_Maps_DoorButton.colliderBuffer,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
								__this_03 = Wardraft_Maps_DoorButton.colliderBuffer;
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,__this_03,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
								SStack_e0._index = SStack_118._index;
								SStack_e0._version = SStack_118._version;
								SStack_e0._list = SStack_118._list;
								SStack_e0._current = SStack_118._current;
								while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), pIVar2 = SStack_e0._current, bVar3) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
									if (!bVar3) {
										bVar3 = UnityEngine_Collider.get_enabled(pIVar2);
										if (bVar3) {
											bVar1 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
											if (((((pIVar2.klass)._2).naturalAligment < bVar1) || (((pIVar2.klass)._2).typeHierarchy [(ulong)bVar1 - 1] != UnityEngine_MeshCollider_TypeInfo)) || (bVar3 = UnityEngine_MeshCollider.get_convex(pIVar2), bVar3)) {
												UnityEngine_Collider.get_bounds(&SStack_118, pIVar2);
												uStack_f8._0_4_ = SStack_118._index;
												uStack_f8._4_4_ = SStack_118._version;
												pSStack_100 = SStack_118._list;
												pUStack_f0 = SStack_118._current;
												point.y = fVar22;
												point.z = fVar21;
												UVar23 = UnityEngine_Bounds.ClosestPoint(&pSStack_100,point);
												fVar19 = UVar23.x - point.x;
												fVar17 = UVar23.y - fVar22;
												fVar20 = UVar23.z - fVar21;
												if (fVar20 * fVar20 + fVar19 * fVar19 + fVar17 * fVar17 <= 0.04) {
													pUVar4 = UnityEngine_Component.get_transform(this);
													UVar23 = UnityEngine_Transform.get_forward(pUVar4);
													position.x = point.x + UVar23.x * 0.02;
													position.y = fVar22 + UVar23.y * 0.02;
													position.z = fVar21 + UVar23.z * 0.02;
													UVar23 = UnityEngine_Collider.ClosestPoint(pIVar2,position);
													front_01.y = fVar22;
													front_01.x = point.x;
													front_01.z = fVar21;
													fVar19 = Wardraft_Maps_DoorButton.Depth(this,UVar23,0.0,front_01,method_04);
													if (fVar14 <= fVar19) {
														fVar14 = fVar19;
													}
												}
											}
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_028339bc:
		ThrowNullReferenceException();
	}

	private static PlayerModelRig LocalRig()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Player_LocalHandInput_o **ppWVar3;
		System_Object_array *pSVar4;
		Wardraft_Player_PlayerModelRig_o *pWVar5;
		Wardraft_Player_LocalHandInput_o *pWVar6;
		uint uVar7;
		float fVar8;

		if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Maps_DoorButton.localInput;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar2) {
		LAB_02834388:
			if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar3 = &Wardraft_Maps_DoorButton.localInput;
			*ppWVar3 = 0x0;
			func_0x026009b8(ppWVar3,0);
			fVar8 = UnityEngine_Time.get_time();
			if (fVar8 < Wardraft_Maps_DoorButton.nextFind) {
				return 0x0;
			}
			fVar8 = UnityEngine_Time.get_time();
			if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Maps_DoorButton.nextFind = fVar8 + 1.0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LocalHandInput>__);
			if (pSVar4 == null) goto LAB_02834514;
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					pWVar6 = pSVar4[(int)uVar7];
					if (pWVar6 == null) goto LAB_02834514;
					bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pWVar6);
					if (bVar2) {
						if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppWVar3 = &Wardraft_Maps_DoorButton.localInput;
						*ppWVar3 = pWVar6;
						func_0x026009b8(ppWVar3,pWVar6);
						break;
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
		}
		else {
			if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Maps_DoorButton.localInput;
			if (pWVar6 == null) goto LAB_02834514;
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pWVar6);
			if (!bVar2) goto LAB_02834388;
		}
		if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Maps_DoorButton.localInput;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		pWVar5 = 0x0;
		if (bVar2) {
			if ((Wardraft_Maps_DoorButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Maps_DoorButton.localInput;
			if (pWVar6 == null) {
		LAB_02834514:
				ThrowNullReferenceException();
			}
			pWVar5 = pWVar6.rig;
		}
		return pWVar5;
	}

	private float Depth(Vector3 p, float radius, Vector3 front)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar6 = UnityEngine_Transform.get_forward(__this_00);
			fVar5 = p.x - front.x;
			fVar3 = p.y - front.y;
			fVar4 = p.z - front.z;
			fVar2 = fVar4 * UVar6.z + fVar5 * UVar6.x + fVar3 * UVar6.y;
			fVar5 = fVar5 - UVar6.x * fVar2;
			fVar3 = fVar3 - UVar6.y * fVar2;
			fVar4 = fVar4 - UVar6.z * fVar2;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = 0.0;
			if (((SQRT(fVar4 * fVar4 + fVar5 * fVar5 + fVar3 * fVar3) <= radius * 0.6 + this.capRadius) && (fVar2 = radius - fVar2, 0.0 < fVar2)) && (fVar1 = fVar2, this.capFront + 0.04 < fVar2)) {
				fVar1 = 0.0;
			}
			return fVar1;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.capRadius = 0.035;
		this.capFront = 0.03;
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
		System_Collections_Generic_List_Collider__o *this;
		Wardraft_Maps_DoorButton_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,0x10, Method_System_Collections_Generic_List<Collider>__ctor__);
		Wardraft_Maps_DoorButton.colliderBuffer = this;
		pWVar4 = Wardraft_Maps_DoorButton_TypeInfo.static_fields;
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

