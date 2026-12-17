// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class HoloPoke.Button // TypeDefIndex: 330
{
	// Fields
	public int id; // 0x10
	public Vector3 center; // 0x14
	public Vector3 normal; // 0x20
	public Vector3 right; // 0x2C
	public Vector3 up; // 0x38
	public float hx; // 0x44
	public float hy; // 0x48
	public bool enabled; // 0x4C
	public float hover; // 0x50
	public float depth; // 0x54
	public float lastPress; // 0x58
	public int presses; // 0x5C
	internal readonly bool[] armed; // 0x60
	internal readonly Vector3[] prev; // 0x68
	internal readonly bool[] hasPrev; // 0x70

	// Methods

	public void .ctor()
	{
		System_Boolean_array *pSVar1;
		UnityEngine_Vector3_array *pUVar2;

		this.enabled = true;
		this.lastPress = -10.0;
		pSVar1 = func_0x02600adc(bool___TypeInfo,0xc);
		this.armed = pSVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.prev = pUVar2;
		func_0x026009b8();
		pSVar1 = func_0x02600adc(bool___TypeInfo,0xc);
		this.hasPrev = pSVar1;
		func_0x026009b8();
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class HoloPoke // TypeDefIndex: 331
{
	// Fields
	public const int MaxTips = 12;
	public const float Cooldown = 0.15;
	public readonly List<HoloPoke.Button> buttons; // 0x10
	[CompilerGenerated]
	private Action<HoloPoke.Button> Pressed; // 0x18
	private readonly Vector3[] tips; // 0x20
	private readonly bool[] tipOn; // 0x28
	private readonly bool[] tipLeft; // 0x30
	public static Nullable<Vector3> TestTip; // 0x0

	// Methods

	[CompilerGenerated]
	public void add_Pressed(Action<HoloPoke.Button> value)
	{
		System_Action_HoloPoke_Button__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HoloPoke_Button__o *pSVar5;
		System_Action_HoloPoke_Button__o *a;

		a = this.Pressed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HoloPoke_Button>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HoloPoke_Button>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Pressed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Pressed(Action<HoloPoke.Button> value)
	{
		System_Action_HoloPoke_Button__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HoloPoke_Button__o *pSVar5;
		System_Action_HoloPoke_Button__o *source;

		source = this.Pressed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HoloPoke_Button>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HoloPoke_Button>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Pressed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public HoloPoke.Button Add(int id)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_CargoPlane_HoloPoke_Button_o *__this_00;
		System_Collections_Generic_List_HoloPoke_Button__o *__this_01;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar3;
		undefined1 auVar4 [16];

		auVar4 = func_0x02600c80(Wardraft_CargoPlane_HoloPoke_Button_TypeInfo);
		__this_00 = auVar4._0_8_;
		Wardraft_CargoPlane_HoloPoke_Button.ctor(__this_00,auVar4._8_8_);
		if (__this_00 != null) {
			__this_00.id = id;
			pMVar2 = Method_System_Collections_Generic_List<HoloPoke_Button>_Add__;
			__this_01 = this.buttons;
			if (__this_01 != null) {
				pWVar3 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pWVar3 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pWVar3.Length) {
						__this_01._size = uVar1 + 1;
						pWVar3[(int)uVar1] = __this_00;
						func_0x026009b8(pWVar3.m_Items + (int)uVar1,__this_00);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Tick()
	{
		Wardraft_Maps_DoorSettings_o *s;
		System_Collections_Generic_List_HoloPoke_Button__o *__this_00;
		Wardraft_CargoPlane_HoloPoke_Button_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		int index;
		float fVar1;

		Wardraft_CargoPlane_HoloPoke.Gather(this,method);
		s = Wardraft_Maps_DoorSettings.Get();
		fVar1 = UnityEngine_Time.get_deltaTime();
		__this_00 = this.buttons;
		if (__this_00 != null) {
			index = 0;
			fVar1 = (float)NEON_fminnm(fVar1,0x3d4ccccd);
			do {
				if (__this_00._size <= index) {
					return;
				}
				b =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<HoloPoke_Button>_get_Item__);
				Wardraft_CargoPlane_HoloPoke.TickButton(this,b,s,fVar1,in_x3);
				__this_00 = this.buttons;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private void Gather()
	{
		ulong uVar1;
		bool bVar2;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		Wardraft_Player_FingerCurl_o *pWVar3;
		System_Boolean_array *pSVar4;
		System_Boolean_array *pSVar5;
		ulong uVar6;
		UnityEngine_Transform_array **ppUVar7;
		ulonglong uVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		System_Boolean_array *pSVar10;
		UnityEngine_Vector3_array *pUVar11;
		System_Boolean_array *pSVar12;
		int iVar13;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_array *pUVar14;
		UnityEngine_Transform_o *__this_02;
		long lVar15;
		long lVar16;
		UnityEngine_Vector3_o *pUVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o *pUStack_e8;
		long lStack_c8;

		pSVar4 = this.tipOn;
		if (pSVar4 != null) {
			uVar8 = pSVar4.Length;
			uVar6 = 0;
			do {
				if ((uint)uVar8 <= uVar6) goto LAB_026e14a0;
				uVar1 = uVar6 + 1;
				pSVar4[uVar6] = false;
				uVar6 = uVar1;
			} while (uVar1 != 0xc);
			pUVar11 = this.tips;
			if ((Wardraft_CargoPlane_HoloPoke.TestTip).hasValue == false) {
				pSVar5 = this.tipLeft;
				if (pSVar4 != null) {
					uVar8 = pSVar4.Length;
					uVar6 = 0;
					do {
						if ((uint)uVar8 <= uVar6) {
		LAB_026e1e38:
							ThrowIndexOutOfRangeException();
						}
						pSVar4[uVar6] = false;
						uVar6 = uVar6 + 1;
					} while (uVar6 != 0xc);
					x = GorillaLocomotion_Player._instance;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if ((!bVar2) && ((pWVar9 == 0x0 || (pWVar9._LocalDead_k__BackingField == false)))) {
						if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = Wardraft_CargoPlane_PlaneButton.LocalRig();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar2) {
							if (__this_00 == null) goto LAB_026e1e3c;
							pUStack_e8 = pUVar11.m_Items;
							lVar16 = 0;
							lStack_c8 = 0;
							pSVar10 = pSVar5;
							pSVar12 = pSVar4;
							do {
								pWVar3 = Wardraft_Player_PlayerModelRig.Fingers(__this_00,lVar16 == 0);
								if (pWVar3 != null) {
									iVar13 = 0;
									lVar15 = 0;
									pUVar17 = pUStack_e8;
									do {
										if ((lVar16 != 1) || (lVar15 == 0)) {
											ppUVar7 = &pWVar3.index;
											if ((iVar13 != 0) && (ppUVar7 = &pWVar3.grip, iVar13 == 1)) {
												ppUVar7 = &pWVar3.thumb;
											}
											pUVar14 = *ppUVar7;
											if ((pUVar14 != null) && (uVar8 = pUVar14.Length, uVar8 != 0)) {
												if ((int)uVar8 == 0) goto LAB_026e1e38;
												__this_01 = *(UnityEngine_Transform_o **) ((long)pUVar14.m_Items + ((long)((uVar8 << 0x20) + -0x100000000) >> 0x1d));
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Equality(__this_01, 0x0);
												if (!bVar2) {
													if ((int)pUVar14.Length < 2) {
														__this_02 = 0x0;
													}
													else {
														__this_02 = *(UnityEngine_Transform_o **) ((long)pUVar14.m_Items + ((long)((pUVar14.Length << 0x20) + -0x200000000) >> 0x1d));
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Object.op_Inequality(__this_02, 0x0);
													if (__this_01 == null) goto LAB_026e1e3c;
													UVar21 = UnityEngine_Transform.get_position(__this_01);
													fVar20 = UVar21.z;
													fVar18 = UVar21.y;
													fVar19 = UVar21.x;
													if (bVar2) {
														UVar21 = UnityEngine_Transform.get_position(__this_01);
														if (__this_02 == null) goto LAB_026e1e3c;
														UVar22 = UnityEngine_Transform.get_position(__this_02);
														fVar19 = fVar19 + (UVar21.x - UVar22.x) * 0.85;
														fVar18 = fVar18 + (UVar21.y - UVar22.y) * 0.85;
														fVar20 = fVar20 + (UVar21.z - UVar22.z) * 0.85;
													}
													if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UVar21.y = fVar18;
													UVar21.x = fVar19;
													UVar21.z = fVar20;
													bVar2 = Wardraft_Player_VisibleHands.TipReachable(__this_00,lVar16 == 0,UVar21,0.045);
													if (bVar2) {
														if (pUVar11 == null) goto LAB_026e1e3c;
														uVar6 = lStack_c8 + lVar15;
														if ((uint)pUVar11.Length <= uVar6) goto LAB_026e1e38;
														pUVar17.z = fVar20;
														pUVar17.x = fVar19;
														pUVar17.y = fVar18;
														if ((uint)pSVar4.Length <= uVar6) goto LAB_026e1e38;
														pSVar12[lVar15] = true;
														if (pSVar5 == null) goto LAB_026e1e3c;
														if ((uint)pSVar5.Length <= uVar6) goto LAB_026e1e38;
														pSVar10[lVar15] = lVar16 == 0;
														UVar21 = UnityEngine_Transform.get_position(__this_01);
														uVar6 = lStack_c8 + lVar15 + 1;
														if ((uint)pUVar11.Length <= uVar6) goto LAB_026e1e38;
														pUVar17[1].x = UVar21.x + (fVar19 - UVar21.x) * 0.5;
														pUVar17[1].y = UVar21.y + (fVar18 - UVar21.y) * 0.5;
														pUVar17[1].z = UVar21.z + (fVar20 - UVar21.z) * 0.5;
														if (((uint)pSVar4.Length <= uVar6) || (pSVar12[lVar15 + 1] = true, (uint)pSVar5.Length <= uVar6)) goto LAB_026e1e38;
														pSVar10[lVar15 + 1] = lVar16 == 0;
													}
												}
											}
										}
										lVar15 = lVar15 + 2;
										iVar13 = iVar13 + 1;
										pUVar17 = pUVar17 + 2;
									} while (lVar15 != 6);
								}
								lVar16 = lVar16 + 1;
								pSVar12 = ((long)&(pSVar12.obj).klass + 6);
								lStack_c8 = lStack_c8 + 6;
								pSVar10 = ((long)&(pSVar10.obj).klass + 6);
								pUStack_e8 = pUStack_e8 + 6;
							} while (lVar16 != 2);
						}
					}
					return;
				}
		LAB_026e1e3c:
				ThrowNullReferenceException();
			}
			UVar21 = System_Nullable<Vector3>.get_Value(&Wardraft_CargoPlane_HoloPoke.TestTip, Method_System_Nullable<Vector3>_get_Value__);
			if (pUVar11 != null) {
				if ((int)pUVar11.Length != 0) {
					pUVar11[0].x = UVar21.x;
					pUVar11[0].y = UVar21.y;
					pUVar11[0].z = UVar21.z;
					pSVar4 = this.tipOn;
					if (pSVar4 == null) goto LAB_026e14a4;
					if ((int)pSVar4.Length != 0) {
						pSVar4[0] = true;
						return;
					}
				}
		LAB_026e14a0:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026e14a4:
		ThrowNullReferenceException();
	}

	public static void GatherTips(Vector3[] tips, bool[] tipOn, bool[] tipLeft)
	{
		bool bVar1;
		Wardraft_Player_PlayerModelRig_o *this;
		Wardraft_Player_FingerCurl_o *pWVar2;
		ulong uVar3;
		UnityEngine_Transform_array **ppUVar4;
		ulonglong uVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		System_Boolean_array *pSVar7;
		System_Boolean_array *pSVar8;
		int iVar9;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_array *pUVar10;
		UnityEngine_Transform_o *__this_01;
		long lVar11;
		long lVar12;
		UnityEngine_Vector3_o *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o *pUStack_e8;
		long lStack_c8;

		if (tipOn != null) {
			uVar5 = tipOn.Length;
			uVar3 = 0;
			do {
				if ((uint)uVar5 <= uVar3) {
		LAB_026e1e38:
					ThrowIndexOutOfRangeException();
				}
				tipOn[uVar3] = false;
				uVar3 = uVar3 + 1;
			} while (uVar3 != 0xc);
			x = GorillaLocomotion_Player._instance;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if ((!bVar1) && ((pWVar6 == 0x0 || (pWVar6._LocalDead_k__BackingField == false)))) {
				if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this = Wardraft_CargoPlane_PlaneButton.LocalRig();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar1) {
					if (this == null) goto LAB_026e1e3c;
					pUStack_e8 = tips.m_Items;
					lVar12 = 0;
					lStack_c8 = 0;
					pSVar7 = tipLeft;
					pSVar8 = tipOn;
					do {
						pWVar2 = Wardraft_Player_PlayerModelRig.Fingers(this,lVar12 == 0);
						if (pWVar2 != null) {
							iVar9 = 0;
							lVar11 = 0;
							pUVar13 = pUStack_e8;
							do {
								if ((lVar12 != 1) || (lVar11 == 0)) {
									ppUVar4 = &pWVar2.index;
									if ((iVar9 != 0) && (ppUVar4 = &pWVar2.grip, iVar9 == 1)) {
										ppUVar4 = &pWVar2.thumb;
									}
									pUVar10 = *ppUVar4;
									if ((pUVar10 != null) && (uVar5 = pUVar10.Length, uVar5 != 0)) {
										if ((int)uVar5 == 0) goto LAB_026e1e38;
										__this_00 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((uVar5 << 0x20) + -0x100000000) >> 0x1d));
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
										if (!bVar1) {
											if ((int)pUVar10.Length < 2) {
												__this_01 = 0x0;
											}
											else {
												__this_01 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((pUVar10.Length << 0x20) + -0x200000000) >> 0x1d));
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
											if (__this_00 == null) goto LAB_026e1e3c;
											UVar17 = UnityEngine_Transform.get_position(__this_00);
											fVar16 = UVar17.z;
											fVar14 = UVar17.y;
											fVar15 = UVar17.x;
											if (bVar1) {
												UVar17 = UnityEngine_Transform.get_position(__this_00);
												if (__this_01 == null) goto LAB_026e1e3c;
												UVar18 = UnityEngine_Transform.get_position(__this_01);
												fVar15 = fVar15 + (UVar17.x - UVar18.x) * 0.85;
												fVar14 = fVar14 + (UVar17.y - UVar18.y) * 0.85;
												fVar16 = fVar16 + (UVar17.z - UVar18.z) * 0.85;
											}
											if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UVar17.y = fVar14;
											UVar17.x = fVar15;
											UVar17.z = fVar16;
											bVar1 = Wardraft_Player_VisibleHands.TipReachable(this,lVar12 == 0,UVar17,0.045);
											if (bVar1) {
												if (tips == null) goto LAB_026e1e3c;
												uVar3 = lStack_c8 + lVar11;
												if ((uint)tips.Length <= uVar3) goto LAB_026e1e38;
												pUVar13.z = fVar16;
												pUVar13.x = fVar15;
												pUVar13.y = fVar14;
												if ((uint)tipOn.Length <= uVar3) goto LAB_026e1e38;
												pSVar8[lVar11] = true;
												if (tipLeft == null) goto LAB_026e1e3c;
												if ((uint)tipLeft.Length <= uVar3) goto LAB_026e1e38;
												pSVar7[lVar11] = lVar12 == 0;
												UVar17 = UnityEngine_Transform.get_position(__this_00);
												uVar3 = lStack_c8 + lVar11 + 1;
												if ((uint)tips.Length <= uVar3) goto LAB_026e1e38;
												pUVar13[1].x = UVar17.x + (fVar15 - UVar17.x) * 0.5;
												pUVar13[1].y = UVar17.y + (fVar14 - UVar17.y) * 0.5;
												pUVar13[1].z = UVar17.z + (fVar16 - UVar17.z) * 0.5;
												if (((uint)tipOn.Length <= uVar3) || (pSVar8[lVar11 + 1] = true, (uint)tipLeft.Length <= uVar3)) goto LAB_026e1e38;
												pSVar7[lVar11 + 1] = lVar12 == 0;
											}
										}
									}
								}
								lVar11 = lVar11 + 2;
								iVar9 = iVar9 + 1;
								pUVar13 = pUVar13 + 2;
							} while (lVar11 != 6);
						}
						lVar12 = lVar12 + 1;
						pSVar8 = ((long)&(pSVar8.obj).klass + 6);
						lStack_c8 = lStack_c8 + 6;
						pSVar7 = ((long)&(pSVar7.obj).klass + 6);
						pUStack_e8 = pUStack_e8 + 6;
					} while (lVar12 != 2);
				}
			}
			return;
		}
		LAB_026e1e3c:
		ThrowNullReferenceException();
	}

	public static void GatherTips(Vector3[] tips, bool[] tipOn, bool[] tipLeft, bool evenWhenDead)
	{
		bool bVar1;
		Wardraft_Player_PlayerModelRig_o *this;
		Wardraft_Player_FingerCurl_o *pWVar2;
		ulong uVar3;
		UnityEngine_Transform_array **ppUVar4;
		ulonglong uVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		System_Boolean_array *pSVar7;
		System_Boolean_array *pSVar8;
		int iVar9;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_array *pUVar10;
		UnityEngine_Transform_o *__this_01;
		long lVar11;
		long lVar12;
		UnityEngine_Vector3_o *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o *pUStack_e8;
		long lStack_c8;

		if (tipOn == null) {
		LAB_026e1e3c:
			ThrowNullReferenceException();
		}
		uVar5 = tipOn.Length;
		uVar3 = 0;
		do {
			if ((uint)uVar5 <= uVar3) {
		LAB_026e1e38:
				ThrowIndexOutOfRangeException();
			}
			tipOn[uVar3] = false;
			uVar3 = uVar3 + 1;
		} while (uVar3 != 0xc);
		x = GorillaLocomotion_Player._instance;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (((pWVar6 == 0x0 || (pWVar6._LocalDead_k__BackingField == false)) || (evenWhenDead)))) {
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_CargoPlane_PlaneButton.LocalRig();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(this,null);
			if (!bVar1) {
				if (this == null) goto LAB_026e1e3c;
				pUStack_e8 = tips.m_Items;
				lVar12 = 0;
				lStack_c8 = 0;
				pSVar7 = tipLeft;
				pSVar8 = tipOn;
				do {
					pWVar2 = Wardraft_Player_PlayerModelRig.Fingers(this,lVar12 == 0);
					if (pWVar2 != null) {
						iVar9 = 0;
						lVar11 = 0;
						pUVar13 = pUStack_e8;
						do {
							if ((lVar12 != 1) || (lVar11 == 0)) {
								ppUVar4 = &pWVar2.index;
								if ((iVar9 != 0) && (ppUVar4 = &pWVar2.grip, iVar9 == 1)) {
									ppUVar4 = &pWVar2.thumb;
								}
								pUVar10 = *ppUVar4;
								if ((pUVar10 != null) && (uVar5 = pUVar10.Length, uVar5 != 0)) {
									if ((int)uVar5 == 0) goto LAB_026e1e38;
									__this_00 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((uVar5 << 0x20) + -0x100000000) >> 0x1d));
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
									if (!bVar1) {
										if ((int)pUVar10.Length < 2) {
											__this_01 = 0x0;
										}
										else {
											__this_01 = *(UnityEngine_Transform_o **) ((long)pUVar10.m_Items + ((long)((pUVar10.Length << 0x20) + -0x200000000) >> 0x1d));
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
										if (__this_00 == null) goto LAB_026e1e3c;
										UVar17 = UnityEngine_Transform.get_position(__this_00);
										fVar16 = UVar17.z;
										fVar14 = UVar17.y;
										fVar15 = UVar17.x;
										if (bVar1) {
											UVar17 = UnityEngine_Transform.get_position(__this_00);
											if (__this_01 == null) goto LAB_026e1e3c;
											UVar18 = UnityEngine_Transform.get_position(__this_01);
											fVar15 = fVar15 + (UVar17.x - UVar18.x) * 0.85;
											fVar14 = fVar14 + (UVar17.y - UVar18.y) * 0.85;
											fVar16 = fVar16 + (UVar17.z - UVar18.z) * 0.85;
										}
										if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar17.y = fVar14;
										UVar17.x = fVar15;
										UVar17.z = fVar16;
										bVar1 = Wardraft_Player_VisibleHands.TipReachable(this,lVar12 == 0,UVar17,0.045);
										if (bVar1) {
											if (tips == null) goto LAB_026e1e3c;
											uVar3 = lStack_c8 + lVar11;
											if ((uint)tips.Length <= uVar3) goto LAB_026e1e38;
											pUVar13.z = fVar16;
											pUVar13.x = fVar15;
											pUVar13.y = fVar14;
											if ((uint)tipOn.Length <= uVar3) goto LAB_026e1e38;
											pSVar8[lVar11] = true;
											if (tipLeft == null) goto LAB_026e1e3c;
											if ((uint)tipLeft.Length <= uVar3) goto LAB_026e1e38;
											pSVar7[lVar11] = lVar12 == 0;
											UVar17 = UnityEngine_Transform.get_position(__this_00);
											uVar3 = lStack_c8 + lVar11 + 1;
											if ((uint)tips.Length <= uVar3) goto LAB_026e1e38;
											pUVar13[1].x = UVar17.x + (fVar15 - UVar17.x) * 0.5;
											pUVar13[1].y = UVar17.y + (fVar14 - UVar17.y) * 0.5;
											pUVar13[1].z = UVar17.z + (fVar16 - UVar17.z) * 0.5;
											if (((uint)tipOn.Length <= uVar3) || (pSVar8[lVar11 + 1] = true, (uint)tipLeft.Length <= uVar3)) goto LAB_026e1e38;
											pSVar7[lVar11 + 1] = lVar12 == 0;
										}
									}
								}
							}
							lVar11 = lVar11 + 2;
							iVar9 = iVar9 + 1;
							pUVar13 = pUVar13 + 2;
						} while (lVar11 != 6);
					}
					lVar12 = lVar12 + 1;
					pSVar8 = ((long)&(pSVar8.obj).klass + 6);
					lStack_c8 = lStack_c8 + 6;
					pSVar7 = ((long)&(pSVar7.obj).klass + 6);
					pUStack_e8 = pUStack_e8 + 6;
				} while (lVar12 != 2);
			}
		}
		return;
	}

	private void TickButton(HoloPoke.Button b, DoorSettings s, float dt)
	{
		float *pfVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Action_HoloPoke_Button__o *pSVar3;
		long lVar4;
		long lVar5;
		bool bVar6;
		ulong uVar7;
		System_Boolean_array *pSVar8;
		UnityEngine_Vector3_array *pUVar9;
		System_Boolean_array *pSVar10;
		bool bVar11;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		float fVar12;
		float fVar13;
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
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o aSStack_60 [2];

		if (s == null) {
		LAB_026e190c:
			ThrowNullReferenceException();
		}
		fVar13 = s.fingertipRadius;
		bVar2 = false;
		fVar12 = 0.0;
		lVar4 = 0x20;
		lVar5 = 0x28;
		fVar15 = fVar13 * 0.6;
		fVar14 = 0.0;
		do {
			pSVar8 = this.tipOn;
			if (pSVar8 == null) goto LAB_026e190c;
			uVar7 = lVar4 - 0x20;
			if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
			if (pSVar8[lVar4 + -0x20] == false) {
				if (b == null) goto LAB_026e190c;
		LAB_026e15a4:
				pSVar8 = b.hasPrev;
				if (pSVar8 == null) goto LAB_026e190c;
				if ((uint)pSVar8.Length <= uVar7) {
		LAB_026e1910:
					ThrowIndexOutOfRangeException();
				}
				pSVar8[lVar4 + -0x20] = false;
				pSVar8 = b.armed;
				if (pSVar8 == null) goto LAB_026e190c;
				if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
				bVar6 = false;
			}
			else {
				if (b == null) goto LAB_026e190c;
				if (b.enabled == false) goto LAB_026e15a4;
				pUVar9 = this.tips;
				if (pUVar9 == null) goto LAB_026e190c;
				if ((uint)pUVar9.Length <= uVar7) goto LAB_026e1910;
				pfVar1 = (float *)((long)pUVar9.m_Items + lVar5 + -0x20);
				fVar18 = pfVar1[-2];
				fVar16 = pfVar1[-1];
				fVar17 = *pfVar1;
				fVar20 = fVar18 - (b.center).x;
				fVar22 = fVar16 - (b.center).y;
				fVar23 = fVar17 - (b.center).z;
				fVar19 = fVar15 + b.hx;
				if (ABS(fVar23 * (b.right).z + fVar20 * (b.right).x + fVar22 * (b.right).y) <= fVar19) {
					bVar6 = ABS(fVar23 * (b.up).z + fVar20 * (b.up).x + fVar22 * (b.up).y) <= fVar15 + b.hy;
				}
				else {
					bVar6 = false;
				}
				fVar20 = fVar23 * (b.normal).z + fVar20 * (b.normal).x + fVar22 * (b.normal).y;
				if (((fVar20 < 0.07) && (-0.05 < fVar20)) && (bVar6 != false)) {
					fVar23 = (fVar20 - fVar13) / 0.06;
					fVar22 = fVar23;
					if (1.0 < fVar23) {
						fVar22 = 1.0;
					}
					fVar22 = 1.0 - fVar22;
					if (fVar23 < 0.0) {
						fVar22 = 1.0;
					}
					if (fVar14 <= fVar22) {
						fVar14 = fVar22;
					}
				}
				fVar23 = fVar13 - fVar20;
				fVar22 = fVar12;
				if (fVar12 <= fVar23) {
					fVar22 = fVar23;
				}
				if (0.05 <= fVar23 || (fVar23 <= 0.0 || bVar6 == false)) {
					fVar22 = fVar12;
				}
				if (fVar20 <= fVar13 + s.releaseDepth) {
					pSVar8 = b.armed;
					if ((fVar20 < 0.0) && (bVar6 == false)) {
						if (pSVar8 != null) {
							if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
							bVar11 = false;
							goto LAB_026e16d8;
						}
						goto LAB_026e190c;
					}
					if (pSVar8 == null) goto LAB_026e190c;
				}
				else {
					pSVar8 = b.armed;
					if (pSVar8 == null) goto LAB_026e190c;
					if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
					bVar11 = true;
		LAB_026e16d8:
					pSVar8[lVar4 + -0x20] = bVar11;
				}
				if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
				if ((((bVar6 & pSVar8[lVar4 + -0x20]) == 0) || (0.05 <= fVar23)) || (fVar23 < s.pressDepth)) {
					if (pSVar8[lVar4 + -0x20] != false) {
						pSVar10 = b.hasPrev;
						if (pSVar10 == null) goto LAB_026e190c;
						if ((uint)pSVar10.Length <= uVar7) goto LAB_026e1910;
						if (pSVar10[lVar4 + -0x20] != false) {
							pUVar9 = b.prev;
							if (pUVar9 == null) goto LAB_026e190c;
							if ((uint)pUVar9.Length <= uVar7) goto LAB_026e1910;
							pfVar1 = (float *)((long)pUVar9.m_Items + lVar5 + -0x20);
							fVar12 = (b.center).x;
							fVar23 = (b.center).y;
							fVar26 = pfVar1[-2];
							fVar27 = pfVar1[-1];
							fVar24 = (b.center).z;
							fVar25 = *pfVar1;
							fVar28 = (fVar25 - fVar24) * (b.normal).z + (fVar26 - fVar12) * (b.normal).x + (fVar27 - fVar23) * (b.normal).y;
							if ((fVar13 < fVar28) && (fVar29 = fVar13 - s.pressDepth, fVar20 <= fVar29)) {
								fVar21 = fVar28 - fVar20;
								if (fVar28 - fVar20 <= 1e-06) {
									fVar21 = 1e-06;
								}
								fVar21 = (fVar28 - fVar29) / fVar21;
								fVar12 = (fVar26 + (fVar18 - fVar26) * fVar21) - fVar12;
								fVar23 = (fVar27 + (fVar16 - fVar27) * fVar21) - fVar23;
								fVar24 = (fVar25 + (fVar17 - fVar25) * fVar21) - fVar24;
								if ((ABS(fVar24 * (b.right).z + fVar12 * (b.right).x + fVar23 * (b.right).y) <= fVar19) && (ABS(fVar24 * (b.up).z + fVar12 * (b.up).x + fVar23 * (b.up).y) <= fVar15 + b.hy)) goto LAB_026e1710;
							}
						}
					}
				}
				else {
		LAB_026e1710:
					bVar2 = true;
					pSVar8[lVar4 + -0x20] = false;
				}
				pUVar9 = b.prev;
				if (pUVar9 == null) goto LAB_026e190c;
				if ((uint)pUVar9.Length <= uVar7) goto LAB_026e1910;
				pfVar1 = (float *)((long)pUVar9.m_Items + lVar5 + -0x20);
				pfVar1[-2] = fVar18;
				pfVar1[-1] = fVar16;
				*pfVar1 = fVar17;
				pSVar8 = b.hasPrev;
				if (pSVar8 == null) goto LAB_026e190c;
				if ((uint)pSVar8.Length <= uVar7) goto LAB_026e1910;
				bVar6 = true;
				fVar12 = fVar22;
			}
			lVar5 = lVar5 + 0xc;
			pSVar8[lVar4 + -0x20] = bVar6;
			lVar4 = lVar4 + 1;
		} while (lVar5 != 0xb8);
		fVar16 = b.hover;
		fVar15 = b.depth;
		fVar13 = dt * 8.0;
		if (fVar14 - fVar16 < 0.0) {
			fVar13 = -(dt * 8.0);
		}
		fVar13 = fVar16 + fVar13;
		if (ABS(fVar14 - fVar16) <= dt * 8.0) {
			fVar13 = fVar14;
		}
		b.hover = fVar13;
		fVar14 = fVar12;
		if (fVar12 <= fVar15) {
			fVar13 = s.buttonReturnSpeed * dt;
			fVar14 = fVar13;
			if (fVar12 - fVar15 < 0.0) {
				fVar14 = -(s.buttonReturnSpeed * dt);
			}
			fVar14 = fVar15 + fVar14;
			if (ABS(fVar12 - fVar15) <= fVar13) {
				fVar14 = fVar12;
			}
		}
		b.depth = fVar14;
		if (!bVar2) {
			return;
		}
		aSStack_60[0]._list = 0x0;
		aSStack_60[0]._index = 0;
		aSStack_60[0]._version = 0;
		aSStack_60[0]._current = 0x0;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		if (b == null) goto LAB_026e20dc;
		if (0.15 <= fVar14 - b.lastPress) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			if (!bVar2) {
				fVar14 = UnityEngine_Time.get_unscaledTime();
				b.lastPress = fVar14;
				b.presses = b.presses + 1;
				if (s != null) {
					fVar14 = b.depth;
					if (b.depth <= s.buttonTravel) {
						fVar14 = s.buttonTravel;
					}
					b.depth = fVar14;
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Interaction_HandGrabber.All;
					if (__this_00 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
						aSStack_60[0]._index = SStack_78._index;
						aSStack_60[0]._version = SStack_78._version;
						aSStack_60[0]._list = SStack_78._list;
						aSStack_60[0]._current = SStack_78._current;
						fVar14 = 3.4028235e+38;
						__this_02 = 0x0;
						while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = aSStack_60[0]._current, bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar2) {
								__this_01 = UnityEngine_Component.get_transform(x);
								UVar30 = UnityEngine_Transform.get_position(__this_01);
								fVar12 = UVar30.x - (b.center).x;
								fVar13 = UVar30.y - (b.center).y;
								fVar15 = UVar30.z - (b.center).z;
								fVar12 = fVar12 * fVar12 + fVar13 * fVar13 + fVar15 * fVar15;
								if (fVar12 < fVar14) {
									fVar14 = fVar12;
									__this_02 = x;
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
						if (bVar2) {
							if (__this_02 == null) goto LAB_026e20dc;
							Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
						}
						pSVar3 = this.Pressed;
						if (pSVar3 == null) {
							return;
						}
						(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,b,pSVar3.method);
						return;
					}
				}
		LAB_026e20dc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Press(HoloPoke.Button b, DoorSettings s)
	{
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Action_HoloPoke_Button__o *pSVar2;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (b == null) goto LAB_026e20dc;
		if (0.15 <= fVar3 - b.lastPress) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			if (!bVar1) {
				fVar3 = UnityEngine_Time.get_unscaledTime();
				b.lastPress = fVar3;
				b.presses = b.presses + 1;
				if (s != null) {
					fVar3 = b.depth;
					if (b.depth <= s.buttonTravel) {
						fVar3 = s.buttonTravel;
					}
					b.depth = fVar3;
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Interaction_HandGrabber.All;
					if (__this_00 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
						SStack_60._index = SStack_78._index;
						SStack_60._version = SStack_78._version;
						SStack_60._list = SStack_78._list;
						SStack_60._current = SStack_78._current;
						fVar3 = 3.4028235e+38;
						__this_02 = 0x0;
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar1) {
								__this_01 = UnityEngine_Component.get_transform(x);
								UVar7 = UnityEngine_Transform.get_position(__this_01);
								fVar4 = UVar7.x - (b.center).x;
								fVar5 = UVar7.y - (b.center).y;
								fVar6 = UVar7.z - (b.center).z;
								fVar4 = fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6;
								if (fVar4 < fVar3) {
									fVar3 = fVar4;
									__this_02 = x;
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
						if (bVar1) {
							if (__this_02 == null) goto LAB_026e20dc;
							Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
						}
						pSVar2 = this.Pressed;
						if (pSVar2 == null) {
							return;
						}
						(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,b,pSVar2.method);
						return;
					}
				}
		LAB_026e20dc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void TestSweep(HoloPoke.Button b, float startInFront = 0.05, float endBehind = 0.03)
	{
		ulong uVar1;
		float *pfVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Maps_DoorSettings_o *pWVar4;
		System_Action_HoloPoke_Button__o *pSVar5;
		UnityEngine_Vector3_array *pUVar6;
		long lVar7;
		long lVar8;
		System_Boolean_array *pSVar9;
		ulong uVar10;
		bool bVar11;
		System_Boolean_array *pSVar12;
		bool bVar13;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		undefined4 in_register_00005024;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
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
		float fVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		undefined8 uStack_40;

		uStack_40 = CONCAT44(in_register_00005024,endBehind);
		pWVar4 = Wardraft_Maps_DoorSettings.Get();
		if (b != null) {
			pSVar9 = b.armed;
			uVar10 = 0;
			do {
				if (pSVar9 == null) goto LAB_026e236c;
				if ((uint)pSVar9.Length <= uVar10) goto LAB_026e2368;
				pSVar9[uVar10] = uVar10 == 0;
				pSVar12 = b.hasPrev;
				if (pSVar12 == null) goto LAB_026e236c;
				if ((uint)pSVar12.Length <= uVar10) goto LAB_026e2368;
				uVar1 = uVar10 + 1;
				pSVar12[uVar10] = false;
				uVar10 = uVar1;
			} while (uVar1 != 0xc);
			pUVar6 = b.prev;
			if (pUVar6 != null) {
				if ((int)pUVar6.Length != 0) {
					uVar14 = (b.normal).x;
					uVar16 = (b.normal).y;
					fVar18 = (b.normal).z;
					uVar20 = (b.center).x;
					uVar22 = (b.center).y;
					fVar24 = (b.center).z;
					pUVar6[0].x = (float)uVar20 + (float)uVar14 * startInFront;
					pUVar6[0].y = (float)uVar22 + (float)uVar16 * startInFront;
					pUVar6[0].z = fVar24 + fVar18 * startInFront;
					pSVar9 = b.hasPrev;
					if (pSVar9 == null) goto LAB_026e236c;
					if ((int)pSVar9.Length != 0) {
						pSVar9[0] = true;
						pUVar6 = this.tips;
						if (pUVar6 == null) goto LAB_026e236c;
						if ((int)pUVar6.Length != 0) {
							uVar15 = (b.normal).x;
							uVar17 = (b.normal).y;
							fVar18 = (b.normal).z;
							uVar21 = (b.center).x;
							uVar23 = (b.center).y;
							fVar24 = (b.center).z;
							fVar19 = (float)uStack_40;
							pUVar6[0].x = (float)uVar21 - (float)uVar15 * fVar19;
							pUVar6[0].y = (float)uVar23 - (float)uVar17 * fVar19;
							pUVar6[0].z = fVar24 - fVar18 * fVar19;
							pSVar9 = this.tipOn;
							if (pSVar9 == null) goto LAB_026e236c;
							uVar10 = pSVar9.Length;
							if ((int)uVar10 != 0) {
								lVar7 = 0;
								pSVar9[0] = true;
								do {
									if ((uVar10 & 0xffffffff) - 1 == lVar7) goto LAB_026e2368;
									pSVar9[lVar7 + 1] = false;
									lVar7 = lVar7 + 1;
								} while (lVar7 != 0xb);
								if (pWVar4 == null) {
		LAB_026e190c:
									ThrowNullReferenceException();
								}
								fVar19 = pWVar4.fingertipRadius;
								bVar3 = false;
								fVar24 = 0.0;
								lVar8 = 0x20;
								lVar7 = 0x28;
								fVar25 = fVar19 * 0.6;
								fVar18 = 0.0;
								do {
									pSVar9 = this.tipOn;
									if (pSVar9 == null) goto LAB_026e190c;
									uVar10 = lVar8 - 0x20;
									if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
									if (pSVar9[lVar8 + -0x20] == false) {
										if (b == null) goto LAB_026e190c;
		LAB_026e15a4:
										pSVar9 = b.hasPrev;
										if (pSVar9 == null) goto LAB_026e190c;
										if ((uint)pSVar9.Length <= uVar10) {
		LAB_026e1910:
											ThrowIndexOutOfRangeException();
										}
										pSVar9[lVar8 + -0x20] = false;
										pSVar9 = b.armed;
										if (pSVar9 == null) goto LAB_026e190c;
										if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
										bVar11 = false;
									}
									else {
										if (b == null) goto LAB_026e190c;
										if (b.enabled == false) goto LAB_026e15a4;
										pUVar6 = this.tips;
										if (pUVar6 == null) goto LAB_026e190c;
										if ((uint)pUVar6.Length <= uVar10) goto LAB_026e1910;
										pfVar2 = (float *)((long)pUVar6.m_Items + lVar7 + -0x20);
										fVar28 = pfVar2[-2];
										fVar26 = pfVar2[-1];
										fVar27 = *pfVar2;
										fVar30 = fVar28 - (b.center).x;
										fVar32 = fVar26 - (b.center).y;
										fVar33 = fVar27 - (b.center).z;
										fVar29 = fVar25 + b.hx;
										if (ABS(fVar33 * (b.right).z + fVar30 * (b.right).x + fVar32 * (b.right).y) <= fVar29) {
											bVar11 = ABS(fVar33 * (b.up).z + fVar30 * (b.up).x + fVar32 * (b.up).y) <= fVar25 + b.hy;
										}
										else {
											bVar11 = false;
										}
										fVar30 = fVar33 * (b.normal).z + fVar30 * (b.normal).x + fVar32 * (b.normal).y;
										if (((fVar30 < 0.07) && (-0.05 < fVar30)) && (bVar11 != false)) {
											fVar33 = (fVar30 - fVar19) / 0.06;
											fVar32 = fVar33;
											if (1.0 < fVar33) {
												fVar32 = 1.0;
											}
											fVar32 = 1.0 - fVar32;
											if (fVar33 < 0.0) {
												fVar32 = 1.0;
											}
											if (fVar18 <= fVar32) {
												fVar18 = fVar32;
											}
										}
										fVar33 = fVar19 - fVar30;
										fVar32 = fVar24;
										if (fVar24 <= fVar33) {
											fVar32 = fVar33;
										}
										if (0.05 <= fVar33 || (fVar33 <= 0.0 || bVar11 == false)) {
											fVar32 = fVar24;
										}
										if (fVar30 <= fVar19 + pWVar4.releaseDepth) {
											pSVar9 = b.armed;
											if ((fVar30 < 0.0) && (bVar11 == false)) {
												if (pSVar9 != null) {
													if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
													bVar13 = false;
													goto LAB_026e16d8;
												}
												goto LAB_026e190c;
											}
											if (pSVar9 == null) goto LAB_026e190c;
										}
										else {
											pSVar9 = b.armed;
											if (pSVar9 == null) goto LAB_026e190c;
											if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
											bVar13 = true;
		LAB_026e16d8:
											pSVar9[lVar8 + -0x20] = bVar13;
										}
										if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
										if ((((bVar11 & pSVar9[lVar8 + -0x20]) == 0) || (0.05 <= fVar33)) || (fVar33 < pWVar4.pressDepth)) {
											if (pSVar9[lVar8 + -0x20] != false) {
												pSVar12 = b.hasPrev;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar10) goto LAB_026e1910;
												if (pSVar12[lVar8 + -0x20] != false) {
													pUVar6 = b.prev;
													if (pUVar6 == null) goto LAB_026e190c;
													if ((uint)pUVar6.Length <= uVar10) goto LAB_026e1910;
													pfVar2 = (float *)((long)pUVar6.m_Items + lVar7 + -0x20);
													fVar24 = (b.center).x;
													fVar33 = (b.center).y;
													fVar36 = pfVar2[-2];
													fVar37 = pfVar2[-1];
													fVar34 = (b.center).z;
													fVar35 = *pfVar2;
													fVar38 = (fVar35 - fVar34) * (b.normal).z + (fVar36 - fVar24) * (b.normal).x + (fVar37 - fVar33) * (b.normal).y;
													if ((fVar19 < fVar38) && (fVar39 = fVar19 - pWVar4.pressDepth, fVar30 <= fVar39)) {
														fVar31 = fVar38 - fVar30;
														if (fVar38 - fVar30 <= 1e-06) {
															fVar31 = 1e-06;
														}
														fVar31 = (fVar38 - fVar39) / fVar31;
														fVar24 = (fVar36 + (fVar28 - fVar36) * fVar31) - fVar24;
														fVar33 = (fVar37 + (fVar26 - fVar37) * fVar31) - fVar33;
														fVar34 = (fVar35 + (fVar27 - fVar35) * fVar31) - fVar34;
														if ((ABS(fVar34 * (b.right).z + fVar24 * (b.right).x + fVar33 * (b.right).y) <= fVar29) && (ABS(fVar34 * (b.up).z + fVar24 * (b.up).x + fVar33 * (b.up).y) <= fVar25 + b.hy)) goto LAB_026e1710;
													}
												}
											}
										}
										else {
		LAB_026e1710:
											bVar3 = true;
											pSVar9[lVar8 + -0x20] = false;
										}
										pUVar6 = b.prev;
										if (pUVar6 == null) goto LAB_026e190c;
										if ((uint)pUVar6.Length <= uVar10) goto LAB_026e1910;
										pfVar2 = (float *)((long)pUVar6.m_Items + lVar7 + -0x20);
										pfVar2[-2] = fVar28;
										pfVar2[-1] = fVar26;
										*pfVar2 = fVar27;
										pSVar9 = b.hasPrev;
										if (pSVar9 == null) goto LAB_026e190c;
										if ((uint)pSVar9.Length <= uVar10) goto LAB_026e1910;
										bVar11 = true;
										fVar24 = fVar32;
									}
									lVar7 = lVar7 + 0xc;
									pSVar9[lVar8 + -0x20] = bVar11;
									lVar8 = lVar8 + 1;
								} while (lVar7 != 0xb8);
								fVar26 = b.hover;
								fVar25 = b.depth;
								fVar19 = 0.088;
								if (fVar18 - fVar26 < 0.0) {
									fVar19 = -0.088;
								}
								fVar19 = fVar26 + fVar19;
								if (ABS(fVar18 - fVar26) <= 0.088) {
									fVar19 = fVar18;
								}
								b.hover = fVar19;
								fVar18 = fVar24;
								if (fVar24 <= fVar25) {
									fVar19 = pWVar4.buttonReturnSpeed * 0.011;
									fVar18 = fVar19;
									if (fVar24 - fVar25 < 0.0) {
										fVar18 = -(pWVar4.buttonReturnSpeed * 0.011);
									}
									fVar18 = fVar25 + fVar18;
									if (ABS(fVar24 - fVar25) <= fVar19) {
										fVar18 = fVar24;
									}
								}
								b.depth = fVar18;
								if (!bVar3) {
									return;
								}
								SStack_60._list = 0x0;
								SStack_60._index = 0;
								SStack_60._version = 0;
								SStack_60._current = 0x0;
								fVar18 = UnityEngine_Time.get_unscaledTime();
								if (b == null) goto LAB_026e20dc;
								if (0.15 <= fVar18 - b.lastPress) {
									if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
									if (!bVar3) {
										fVar18 = UnityEngine_Time.get_unscaledTime();
										b.lastPress = fVar18;
										b.presses = b.presses + 1;
										if (pWVar4 != null) {
											fVar18 = b.depth;
											if (b.depth <= pWVar4.buttonTravel) {
												fVar18 = pWVar4.buttonTravel;
											}
											b.depth = fVar18;
											if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_00 = Wardraft_Interaction_HandGrabber.All;
											if (__this_00 != null) {
												System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
												SStack_60._index = SStack_78._index;
												SStack_60._version = SStack_78._version;
												SStack_60._list = SStack_78._list;
												SStack_60._current = SStack_78._current;
												fVar18 = 3.4028235e+38;
												__this_02 = 0x0;
												while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar3) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar3 = UnityEngine_Object.op_Equality(x,null);
													if (!bVar3) {
														__this_01 = UnityEngine_Component.get_transform(x);
														UVar40 = UnityEngine_Transform.get_position(__this_01);
														fVar24 = UVar40.x - (b.center).x;
														fVar19 = UVar40.y - (b.center).y;
														fVar25 = UVar40.z - (b.center).z;
														fVar24 = fVar24 * fVar24 + fVar19 * fVar19 + fVar25 * fVar25;
														if (fVar24 < fVar18) {
															fVar18 = fVar24;
															__this_02 = x;
														}
													}
												}
												System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = UnityEngine_Object.op_Inequality(__this_02, 0x0);
												if (bVar3) {
													if (__this_02 == null) goto LAB_026e20dc;
													Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
												}
												pSVar5 = this.Pressed;
												if (pSVar5 == null) {
													return;
												}
												(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,b,pSVar5.method);
												return;
											}
										}
		LAB_026e20dc:
										ThrowNullReferenceException();
									}
								}
								return;
							}
						}
					}
				}
		LAB_026e2368:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026e236c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HoloPoke_Button__o *__this_00;
		UnityEngine_Vector3_array *pUVar1;
		System_Boolean_array *pSVar2;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HoloPoke_Button>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<HoloPoke_Button>__ctor__);
		this.buttons = __this_00;
		func_0x026009b8(&this.buttons,__this_00);
		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.tips = pUVar1;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipOn = pSVar2;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipLeft = pSVar2;
		func_0x026009b8();
		return;
	}
}

