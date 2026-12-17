// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct HandContact.Digit // TypeDefIndex: 1018
{
	// Fields
	public float minGap; // 0x0
	public float sink; // 0x4
	public string where; // 0x8
}

// Namespace: 
public struct HandContact.Result // TypeDefIndex: 1019
{
	// Fields
	public HandContact.Digit[] d; // 0x0
	public bool[] must; // 0x8

	// Properties
	public bool Ok { get; }

	// Methods

	public bool get_Ok()
	{
		ulong uVar1;
		Wardraft_Dev_HandContact_Digit_array *pWVar2;
		float *pfVar3;
		System_Boolean_array *pSVar4;

		pWVar2 = this.d;
		if (pWVar2 == null) {
		LAB_02985b04:
			ThrowNullReferenceException();
		}
		uVar1 = 0;
		pfVar3 = &pWVar2[0].sink;
		do {
			if ((uint)pWVar2.Length <= uVar1) {
		LAB_02985b00:
				ThrowIndexOutOfRangeException();
			}
			if (2.0 < *pfVar3) {
				return false;
			}
			pSVar4 = this.must;
			if (pSVar4 == null) goto LAB_02985b04;
			if ((uint)pSVar4.Length <= uVar1) goto LAB_02985b00;
			if ((pSVar4[uVar1] != false) && (4.0 < ((pfVar3 + -1)).minGap)) {
				return false;
			}
			uVar1 = uVar1 + 1;
			pfVar3 = pfVar3 + 4;
			if (uVar1 == 4) {
				return true;
			}
		} while( true );
	}

	public override string ToString()
	{
		System_Text_StringBuilder_o *__this_00;
		System_Object_array *args;
		long lVar1;
		Il2CppObject *pIVar2;
		undefined8 uVar3;
		MethodInfo *extraout_x1;
		Wardraft_Dev_HandContact_Digit_array *pWVar4;
		System_Boolean_array *pSVar5;
		System_String_array *pSVar6;
		System_String_o **ppSVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		ulong uVar10;
		long lVar11;
		undefined4 uStack_78;
		undefined4 uStack_74;

		__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(__this_00);
		uVar10 = 0;
		lVar11 = 0x24;
		while (pWVar4 = this.d, pWVar4 != null) {
			if ((uint)pWVar4.Length <= uVar10) {
		LAB_02985ed8:
				ThrowIndexOutOfRangeException();
			}
			ppSVar7 = &"SINKS";
			if ((*(float *)((long)&(((pWVar4.m_Items + -2)).obj). klass + lVar11) <= 2.0) && (ppSVar7 = &"touch", 4.0 < *(float *)((long)pWVar4.m_Items + lVar11 + -0x24)))
			{
				pSVar5 = this.must;
				if (pSVar5 == null) break;
				if ((uint)pSVar5.Length <= uVar10) goto LAB_02985ed8;
				ppSVar7 = &"free";
				if (pSVar5[uVar10] != false) {
					ppSVar7 = &"HANGS";
				}
			}
			pSVar8 = *ppSVar7;
			args = func_0x02600adc(object___TypeInfo,5);
			if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HandContact_TypeInfo);
			}
			pSVar6 = Wardraft_Dev_HandContact.Names;
			if (pSVar6 == null) break;
			if ((uint)pSVar6.Length <= uVar10) goto LAB_02985ed8;
			if (args == null) break;
			pSVar9 = pSVar6[uVar10];
			if ((pSVar9 != null) && (lVar1 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar1 == 0)) {
		LAB_02985ee0:
				uVar3 = func_0x02600cac();
				FUN_02600b5c(uVar3,0);
			}
			if ((int)args.Length == 0) goto LAB_02985ed8;
			args[0] = pSVar9;
			func_0x026009b8(args.m_Items,pSVar9);
			if ((pSVar8 != null) && (lVar1 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar1 == 0)) goto LAB_02985ee0;
			if ((uint)args.Length < 2) goto LAB_02985ed8;
			args[1] = pSVar8;
			func_0x026009b8(args.m_Items + 1,pSVar8);
			pWVar4 = this.d;
			if (pWVar4 == null) break;
			if ((uint)pWVar4.Length <= uVar10) goto LAB_02985ed8;
			uStack_74 = *(undefined4 *)((long)pWVar4.m_Items + lVar11 + -0x24);
			pIVar2 = func_0x02600b74(float_TypeInfo,&uStack_74);
			if ((pIVar2 != null) && (lVar1 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar1 == 0)) goto LAB_02985ee0;
			if ((uint)args.Length < 3) goto LAB_02985ed8;
			args[2] = pIVar2;
			func_0x026009b8(args.m_Items + 2,pIVar2);
			pWVar4 = this.d;
			if (pWVar4 == null) break;
			if ((uint)pWVar4.Length <= uVar10) goto LAB_02985ed8;
			uStack_78 = *(undefined4 *) ((long)&(((pWVar4.m_Items + -2)).obj). klass + lVar11);
			pIVar2 = func_0x02600b74(float_TypeInfo,&uStack_78);
			if ((pIVar2 != null) && (lVar1 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar1 == 0)) goto LAB_02985ee0;
			if ((uint)args.Length < 4) goto LAB_02985ed8;
			args[3] = pIVar2;
			func_0x026009b8(args.m_Items + 3,pIVar2);
			pSVar8 = "{0} {1} gap {2:F1} sink {3:F1}{4}; ";
			pSVar5 = this.must;
			if (pSVar5 == null) break;
			if ((uint)pSVar5.Length <= uVar10) goto LAB_02985ed8;
			ppSVar7 = &" (may be free)";
			if (pSVar5[uVar10] != false) {
				ppSVar7 = &"";
			}
			pSVar9 = *ppSVar7;
			if ((pSVar9 != null) && (lVar1 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar1 == 0)) goto LAB_02985ee0;
			if ((uint)args.Length < 5) goto LAB_02985ed8;
			args[4] = pSVar9;
			func_0x026009b8(args.m_Items + 4,pSVar9);
			pSVar8 = System_String.Format(pSVar8,args);
			if (__this_00 == null) break;
			System_Text_StringBuilder.Append(__this_00,pSVar8);
			lVar11 = lVar11 + 0x10;
			uVar10 = uVar10 + 1;
			if (lVar11 == 100) {
				pSVar8 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
				return pSVar8;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Dev
public static class HandContact // TypeDefIndex: 1020
{
	// Fields
	public const float ContactMm = 4;
	public const float MaxSinkMm = 2;
	public static readonly string[] Names; // 0x0

	// Methods

	public static bool[] MustTouch(GrabKind kind)
	{
		int iVar1;
		System_Boolean_array *array;

		array = func_0x02600adc(bool___TypeInfo,4);
		if (kind == 2) {
			iVar1 = (int)array.Length;
			array[1] = true;
		}
		else {
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_27ECD0A598E76F8A2FD264D427DF0A119903E8EAE384E478902541756F089DD1);
		}
		return array;
	}

	public static HandContact.Result Measure(HandPoseFit fit, HandPoseFit.Hands h, bool left, GrabKind kind)
	{
		uint uVar1;
		uint uVar2;
		System_String_o *pSVar3;
		Wardraft_Dev_HandContact_Digit_array *pWVar4;
		System_Boolean_array *pSVar5;
		bool bVar6;
		Wardraft_Player_FingerCurl_o *pWVar7;
		Wardraft_Player_ArmIK_o *pWVar8;
		long *plVar9;
		long lVar10;
		UnityEngine_Transform_o *pUVar11;
		Il2CppObject *arg0;
		System_String_o **ppSVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar14;
		MethodInfo *method_00;
		uint uVar15;
		int iVar16;
		UnityEngine_Transform_o *this;
		undefined8 *puVar17;
		UnityEngine_Transform_array *pUVar18;
		uint uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		Wardraft_Dev_HandContact_Result_o WVar26;
		uint uStack_d8;
		float fStack_d4;
		undefined8 uStack_d0;
		System_String_o *pSStack_c8;
		undefined8 uStack_c0;
		System_String_o *pSStack_b8;
		Wardraft_Dev_HandContact_Digit_array *pWStack_b0;
		System_Boolean_array *pSStack_a8;

		uStack_c0 = 0;
		pSStack_b8 = 0x0;
		uStack_d0 = 0;
		pSStack_c8 = 0x0;
		fStack_d4 = 0.0;
		if ((h != null) && (h.rig != null)) {
			pWVar7 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left);
			if ((h.rig != null) && (pWVar8 = Wardraft_Player_PlayerModelRig.Arm(h.rig,left), pWVar8 != null)) {
				this = pWVar8.hand;
				pSStack_a8 = 0x0;
				pWStack_b0 =  func_0x02600adc(Wardraft_Dev_HandContact_Digit___TypeInfo,4);
				func_0x026009b8(&pWStack_b0,pWStack_b0);
				pMVar14 = extraout_x1;
				if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar14 = extraout_x1_00;
				}
				pSStack_a8 = Wardraft_Dev_HandContact.MustTouch(kind,pMVar14);
				func_0x026009b8(&pSStack_a8);
				pSVar5 = pSStack_a8;
				pWVar4 = pWStack_b0;
				plVar9 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
				if ((pWVar7 != null) && (plVar9 != (long *)0x0)) {
					pUVar18 = pWVar7.thumb;
					if ((pUVar18 != null) && (lVar10 = func_0x02600b70(pUVar18,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) {
		LAB_02985794:
						uVar13 = func_0x02600cac();
						FUN_02600b5c(uVar13,0);
					}
					if ((int)plVar9[3] != 0) {
						plVar9[4] = (long)pUVar18;
						func_0x026009b8(plVar9 + 4,pUVar18);
						pUVar18 = pWVar7.index;
						if ((pUVar18 != null) && (lVar10 = func_0x02600b70(pUVar18,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) goto LAB_02985794;
						if (1 < *(uint *)(plVar9 + 3)) {
							plVar9[5] = (long)pUVar18;
							func_0x026009b8(plVar9 + 5,pUVar18);
							pUVar18 = pWVar7.grip;
							if ((pUVar18 != null) && (lVar10 = func_0x02600b70(pUVar18,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) goto LAB_02985794;
							if (2 < *(uint *)(plVar9 + 3)) {
								plVar9[6] = (long)pUVar18;
								func_0x026009b8(plVar9 + 6,pUVar18);
								uVar15 = 0;
								do {
									uStack_d0 = 0x7f7fffff;
									pSStack_c8 = "-";
									func_0x026009b8(&pSStack_c8);
									pSStack_b8 = pSStack_c8;
									uStack_c0 = uStack_d0;
									if (*(uint *)(plVar9 + 3) <= uVar15) goto LAB_02985790;
									lVar10 = plVar9[(long)(int)uVar15 + 4];
									if (lVar10 == 0) goto LAB_0298578c;
									uVar2 = *(uint *)(lVar10 + 0x18);
									uVar19 = (uint)(uVar15 == 0);
									if ((int)(uint)(uVar15 == 0) < (int)uVar2) {
										do {
											if (uVar2 <= uVar19) goto LAB_02985790;
											puVar17 = (undefined8 *)(lVar10 + (long)(int)uVar19 * 8 + 0x20);
											if (*puVar17 == null) goto LAB_0298578c;
											UVar24 = UnityEngine_Transform.get_position(*puVar17);
											uVar2 = *(uint *)(lVar10 + 0x18);
											uVar1 = uVar19 + 1;
											if ((int)uVar1 < (int)uVar2) {
												if (uVar2 <= uVar1) goto LAB_02985790;
												pUVar11 = *(UnityEngine_Transform_o **)(lVar10 + (long)(int)uVar1 * 8 + 0x20);
											}
											else {
												if (uVar2 <= uVar19) goto LAB_02985790;
												pUVar11 = *puVar17;
												pMVar14 = extraout_x1_01;
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar14 = extraout_x1_02;
												}
												pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar14);
											}
											if (pUVar11 == null) goto LAB_0298578c;
											UVar25 = UnityEngine_Transform.get_position(pUVar11);
											if (*(uint *)(lVar10 + 0x18) <= uVar19) goto LAB_02985790;
											if (h.radius == null) goto LAB_0298578c;
											bVar6 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( h.radius,*puVar17,&fStack_d4,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
											fVar23 = fStack_d4;
											if (!bVar6) {
												fVar23 = 0.008;
											}
											if (fit == null) goto LAB_0298578c;
											iVar16 = 0;
											pMVar14 = extraout_x1_03;
											do {
												fVar20 = (float)iVar16 * 0.25;
												if (fVar20 < 0.0) {
													fVar20 = 0.0;
												}
												p.z = UVar24.z + (UVar25.z - UVar24.z) * fVar20;
												p.y = UVar24.y + (UVar25.y - UVar24.y) * fVar20;
												p.x = UVar24.x + (UVar25.x - UVar24.x) * fVar20;
												fVar20 = Wardraft_Dev_HandPoseFit.SignedDistance(fit,p,pMVar14);
												fVar20 = (fVar20 - fVar23) * 1000.0;
												pMVar14 = extraout_x1_04;
												if (fVar20 < (float)uStack_c0) {
													uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar20);
													uStack_d8 = uVar19;
													arg0 = func_0x02600b74(int_TypeInfo,&uStack_d8);
													pSStack_b8 = System_String.Format("seg {0}",arg0);
													func_0x026009b8((ulong)&uStack_c0 | 8,pSStack_b8);
													pMVar14 = extraout_x1_05;
												}
												iVar16 = iVar16 + 1;
												fVar22 = uStack_c0._4_4_;
												if (uStack_c0._4_4_ <= -fVar20) {
													fVar22 = -fVar20;
												}
												uStack_c0 = CONCAT44(fVar22,(float)uStack_c0);
											} while (iVar16 != 5);
											uVar2 = *(uint *)(lVar10 + 0x18);
											uVar19 = uVar1;
										} while ((int)uVar1 < (int)uVar2);
									}
									if (pWVar4 == null) goto LAB_0298578c;
									if ((uint)pWVar4.Length <= uVar15) goto LAB_02985790;
									pWVar4[(int)uVar15].where = pSStack_b8;
									pWVar4[(int)uVar15].minGap = (float)uStack_c0;
									pWVar4[(int)uVar15].sink = uStack_c0._4_4_;
									func_0x026009b8(&pWVar4[(int)uVar15].where,0);
									uVar15 = uVar15 + 1;
									uStack_d0 = 0x7f7fffff;
								} while (uVar15 != 3);
								pSStack_c8 = "palm";
								func_0x026009b8(&pSStack_c8);
								pSVar3 = pSStack_c8;
								fVar23 = (float)uStack_d0;
								fVar20 = uStack_d0._4_4_;
								plVar9 = (long *)func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
								pUVar18 = pWVar7.index;
								if (pUVar18 == null) goto LAB_0298578c;
								if ((int)pUVar18.Length != 0) {
									if (plVar9 == (long *)0x0) goto LAB_0298578c;
									pUVar11 = pUVar18[0];
									if ((pUVar11 != null) && (lVar10 = func_0x02600b70(pUVar11,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) goto LAB_02985794;
									if ((int)plVar9[3] != 0) {
										plVar9[4] = (long)pUVar11;
										func_0x026009b8(plVar9 + 4,pUVar11);
										pUVar18 = pWVar7.grip;
										if (pUVar18 == null) goto LAB_0298578c;
										if ((int)pUVar18.Length != 0) {
											pUVar11 = pUVar18[0];
											if ((pUVar11 != null) && (lVar10 = func_0x02600b70(pUVar11,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) goto LAB_02985794;
											if (1 < *(uint *)(plVar9 + 3)) {
												plVar9[5] = (long)pUVar11;
												func_0x026009b8(plVar9 + 5,pUVar11);
												lVar10 = plVar9[3];
												if (0 < (int)lVar10) {
													uVar15 = 0;
													do {
														if ((uint)lVar10 <= uVar15) goto LAB_02985790;
														if (this == null) goto LAB_0298578c;
														pUVar11 = plVar9[(long)(int)uVar15 + 4];
														iVar16 = 1;
														do {
															UVar24 = UnityEngine_Transform.get_position(this);
															if (pUVar11 == null) goto LAB_0298578c;
															UVar25 = UnityEngine_Transform.get_position(pUVar11);
															fVar21 = (float)iVar16 * 0.25;
															fVar22 = fVar21;
															if (1.0 < fVar21) {
																fVar22 = 1.0;
															}
															if (fVar21 < 0.0) {
																fVar22 = 0.0;
															}
															if (fit == null) goto LAB_0298578c;
															p_00.z = UVar24.z + fVar22 * (UVar25.z - UVar24.z);
															p_00.y = UVar24.y + fVar22 * (UVar25.y - UVar24.y);
															p_00.x = UVar24.x + fVar22 * (UVar25.x - UVar24.x);
															fVar22 = Wardraft_Dev_HandPoseFit.SignedDistance(fit,p_00,method_00);
															iVar16 = iVar16 + 1;
															fVar22 = fVar22 - h.palmRadius;
															fVar21 = fVar22 * 1000.0;
															fVar22 = -(fVar22 * 1000.0);
															if (fVar21 <= fVar23) {
																fVar23 = fVar21;
															}
															if (fVar20 <= fVar22) {
																fVar20 = fVar22;
															}
														} while (iVar16 != 4);
														lVar10 = plVar9[3];
														uVar15 = uVar15 + 1;
													} while ((int)uVar15 < (int)lVar10);
												}
												if (3 < (uint)pWVar4.Length) {
													pWVar4[3].minGap = fVar23;
													pWVar4[3].sink = fVar20;
													ppSVar12 = &pWVar4[3].where;
													*ppSVar12 = pSVar3;
													func_0x026009b8(ppSVar12,0);
													WVar26.must = pSVar5;
													WVar26.d = pWVar4;
													return WVar26;
												}
											}
										}
									}
								}
							}
						}
					}
		LAB_02985790:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0298578c:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,4);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "thumb";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

