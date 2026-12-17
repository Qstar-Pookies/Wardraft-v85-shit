// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class CctvHitPart : MonoBehaviour, IShotReactive, IMeleeBreakable, IThrownCopyBreakable // TypeDefIndex: 572
{
	// Fields
	private CctvCamera cam; // 0x20

	// Properties
	private CctvCamera Cam { get; }

	// Methods

	private CctvCamera get_Cam()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Maps_CctvCamera_o **ppWVar2;
		Wardraft_Maps_CctvCamera_o *pWVar3;

		ppWVar2 = &this.cam;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = *ppWVar2;
		}
		else {
			pWVar3 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<CctvCamera>__);
			this.cam = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		return pWVar3;
	}

	public bool OnBulletHit(in RaycastHit hit, Vector3 direction, bool authoritative)
	{
		bool bVar1;
		Wardraft_Maps_CctvCamera_o *pWVar2;
		UnityEngine_RaycastHit_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Maps_MapBreakables_o *pWVar3;

		pWVar2 = Wardraft_Maps_CctvHitPart.get_Cam(this,hit);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = Wardraft_Maps_CctvHitPart.get_Cam(this,method_00);
			if (pWVar2 == null) {
		LAB_02825360:
				ThrowNullReferenceException();
			}
			if (pWVar2._Broken_k__BackingField == false) {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_02 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar1) {
					method_01 = extraout_x1_00;
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_01 = extraout_x1_01;
					}
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_01 = extraout_x1_03;
					}
					pWVar3 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
					pWVar2 = Wardraft_Maps_CctvHitPart.get_Cam(this,method_01);
					if (pWVar3 == null) goto LAB_02825360;
					if (authoritative) {
						Wardraft_Maps_MapBreakables.BreakCameraLocal(pWVar3,pWVar2,direction,0,method);
					}
					else {
						Wardraft_Maps_MapBreakables.PredictCamera(pWVar3,pWVar2,direction,method_02);
					}
				}
			}
		}
		return false;
	}

	public void OnMeleeHit(Vector3 point, Vector3 direction, bool thrown)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		int atMs;
		Wardraft_Maps_MapEvents_c *pWVar4;
		Wardraft_Maps_CctvCamera_o *pWVar5;
		VirtualInvokeData *pVVar6;
		System_Byte_array *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar8;
		MethodInfo *in_x5;
		byte cause;
		Wardraft_Maps_IMapEventTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Maps_MapBreakables_o *pWVar12;
		Wardraft_Maps_IMapEventTransport_o *pWVar13;

		pMVar8 = (ulong)thrown;
		pWVar5 = Wardraft_Maps_CctvHitPart.get_Cam(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			pWVar5 = Wardraft_Maps_CctvHitPart.get_Cam(this,method_00);
			if (pWVar5 == null) {
		LAB_0282580c:
				ThrowNullReferenceException();
			}
			if (pWVar5._Broken_k__BackingField == false) {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
				if (bVar3) {
					pMVar8 = extraout_x1_00;
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar8 = extraout_x1_01;
					}
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar8 = extraout_x1_03;
					}
					pWVar12 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
					pWVar5 = Wardraft_Maps_CctvHitPart.get_Cam(this,pMVar8);
					if (pWVar12 != null) {
						cause = 1;
						if (thrown) {
							cause = 2;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
						if (!bVar3) {
							if (pWVar5._Broken_k__BackingField == false) {
								pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									pWVar4 = func_0x02600b6c();
								}
								atMs = Wardraft_Maps_MapEvents.get_NowMs(pWVar4);
								iVar1 = pWVar5.id;
								if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
								}
								Wardraft_Maps_CctvCamera.SetBroken(pWVar5,true,atMs,iVar1 * 0xcde7 + 0xa538U & 0xfffe | 1,direction,true,in_x5);
								pMVar8 = 0x0;
								pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									pWVar4 = func_0x02600b6c();
								}
								bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar4);
								if (!bVar3) {
									return;
								}
								if (pWVar12.writer != null) {
									Wardraft_Network_Items_NetWriter.Clear(pWVar12.writer);
									Wardraft_Maps_MapBreakables.WriteCamera(pWVar12,pWVar5,cause,direction,pMVar8);
									if (pWVar12.writer != null) {
										pSVar7 = Wardraft_Network_Items_NetWriter.ToArray(pWVar12.writer);
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
										}
										pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											pWVar4 = func_0x02600b6c();
										}
										bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar4);
										if (!bVar3) {
											return;
										}
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar13 = Wardraft_Maps_MapEvents.Transport;
										Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
										pWVar9 = pWVar13.klass;
										uVar2._0_1_ = (pWVar9._2).rank;
										uVar2._1_1_ = (pWVar9._2).minimumAlignment;
										uVar10 = (ulong)uVar2;
										if (uVar10 != 0) {
											piVar11 = &((pWVar9._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
													pVVar6 = pWVar9.vtable + (*piVar11 + 4);
													goto LAB_0282c8b8;
												}
												uVar10 = uVar10 - 1;
												piVar11 = piVar11 + 4;
											} while (uVar10 != 0);
										}
										pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
										(*pVVar6.methodPtr)(pWVar13,0xac,pSVar7,0,pVVar6.method);
										return;
									}
								}
								ThrowNullReferenceException();
							}
						}
						return;
					}
					goto LAB_0282580c;
				}
			}
		}
		return;
	}

	public void OnThrownCopyHit(Vector3 point, Vector3 direction, bool panesOnly)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		int iVar4;
		int iVar5;
		MethodInfo *method_00;
		Wardraft_Maps_CctvSettings_o *s;
		System_Random_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		System_Object_array *pSVar6;
		Wardraft_Maps_MapEvents_c *method_01;
		Wardraft_Maps_CctvCamera_o *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		ulong uVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Wardraft_Maps_MapBreakables_o *pWVar11;
		UnityEngine_Transform_o *__this_02;
		uint uVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_GameObject_array *pUVar15;
		UnityEngine_Collider_array *pUVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		double dVar21;
		double dVar22;
		double dVar23;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined8 uVar29;
		float fVar30;
		float fVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Quaternion_o UVar36;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_78;
		float fVar24;
		float fVar25;

		fVar26 = direction.z;
		fVar20 = direction.y;
		fVar19 = direction.x;
		pMVar8 = (ulong)panesOnly;
		if (panesOnly) {
			return;
		}
		pWVar7 = Wardraft_Maps_CctvHitPart.get_Cam(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar3) {
			return;
		}
		pWVar7 = Wardraft_Maps_CctvHitPart.get_Cam(this,method_03);
		if (pWVar7 == null) {
		LAB_028259cc:
			ThrowNullReferenceException();
		}
		if (pWVar7._Broken_k__BackingField != false) {
			return;
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar3) {
			return;
		}
		pMVar8 = extraout_x1_07;
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar8 = extraout_x1_08;
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar8 = extraout_x1_10;
		}
		pWVar11 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
		pWVar7 = Wardraft_Maps_CctvHitPart.get_Cam(this,pMVar8);
		if (pWVar11 == null) goto LAB_028259cc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar3) {
			return;
		}
		if (pWVar7 == null) {
		LAB_02825638:
			ThrowNullReferenceException();
		}
		if (pWVar7._Broken_k__BackingField != false) {
			return;
		}
		if (pWVar11._Ready_k__BackingField == false) {
			return;
		}
		if (pWVar11.predictedCams == null) goto LAB_02825638;
		System_Collections_Generic_HashSet<int>.Add(pWVar11.predictedCams,pWVar7.id, Method_System_Collections_Generic_HashSet<int>_Add__);
		pWVar11._Predicted_k__BackingField = pWVar11._Predicted_k__BackingField + 1;
		method_01 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		iVar5 = Wardraft_Maps_MapEvents.get_NowMs(method_01);
		iVar4 = pWVar7.id;
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
		}
		uVar1 = iVar4 * 0xcde7 + 0xa538U & 0xfffe | 1;
		pMVar8 = 0x1;
		UStack_78.m_ParticleSystem = 0x0;
		Wardraft_Maps_CctvCamera.Init(pWVar7,pMVar8);
		if ((pWVar7._Broken_k__BackingField != false) && (pWVar7._BrokenAtMs_k__BackingField == iVar5))
		{
			return;
		}
		pWVar7._BrokenAtMs_k__BackingField = iVar5;
		pWVar7._Seed_k__BackingField = uVar1;
		pWVar7._Broken_k__BackingField = true;
		(pWVar7._HitDir_k__BackingField).x = fVar19;
		(pWVar7._HitDir_k__BackingField).y = fVar20;
		(pWVar7._HitDir_k__BackingField).z = fVar26;
		s = Wardraft_Maps_CctvSettings.get_Active(method_00);
		pWVar7._Breaks_k__BackingField = pWVar7._Breaks_k__BackingField + 1;
		pUVar14 = pWVar7.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if ((bVar3) && (fVar27 = pWVar7.panAmplitude, 0.0 < fVar27)) {
			fVar18 = 0.0;
			if ((0.0 < fVar27) && (fVar18 = 0.0, 0.1 < pWVar7.panPeriod)) {
				dVar21 = (double)FUN_05699bd0(((double)iVar5 / 1000.0) / (double)pWVar7.panPeriod + (double)pWVar7.panPhase,0x3ff0000000000000);
				fVar18 = (float)func_0x05699af0((float)dVar21 * 3.1415927 + (float)dVar21 * 3.1415927);
				fVar18 = fVar27 * fVar18;
			}
			pUVar14 = pWVar7.pan;
			fVar28 = (pWVar7.panBase).x;
			fVar31 = (pWVar7.panBase).y;
			fVar30 = (pWVar7.panBase).z;
			fVar34 = (pWVar7.panBase).w;
			pWVar7._PanYaw_k__BackingField = fVar18;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = fVar18 * 0.017453292;
			UVar36 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
			fVar25 = UVar36.w;
			fVar24 = UVar36.z;
			fVar18 = UVar36.y;
			fVar27 = UVar36.x;
			if (pUVar14 == null) goto LAB_02821cf8;
			UVar36.w = ((fVar34 * fVar25 - fVar28 * fVar27) - fVar31 * fVar18) - fVar30 * fVar24;
			UVar36.z = (fVar28 * fVar18 + fVar34 * fVar24 + fVar30 * fVar25) - fVar31 * fVar27;
			UVar36.y = (fVar30 * fVar27 + fVar34 * fVar18 + fVar31 * fVar25) - fVar28 * fVar24;
			UVar36.x = (fVar31 * fVar24 + fVar34 * fVar27 + fVar28 * fVar25) - fVar30 * fVar18;
			UnityEngine_Transform.set_localRotation(pUVar14,UVar36);
		}
		pUVar15 = pWVar7.intact;
		if (pUVar15 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar15.Length) {
			uVar17 = 0;
			uVar9 = pUVar15.Length & 0xffffffff;
			do {
				if (uVar9 <= uVar17) goto LAB_02821cf4;
				pUVar13 = pUVar15[uVar17];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar3) {
					if (pUVar13 == null) goto LAB_02821cf8;
					UnityEngine_GameObject.SetActive(pUVar13,false);
				}
				uVar12 = (uint)pUVar15.Length;
				uVar9 = (ulong)uVar12;
				uVar17 = uVar17 + 1;
			} while ((long)uVar17 < (long)(int)uVar12);
		}
		pUVar16 = pWVar7.intactCols;
		if (pUVar16 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar16.Length) {
			uVar17 = 0;
			uVar9 = pUVar16.Length & 0xffffffff;
			do {
				if (uVar9 <= uVar17) goto LAB_02821cf4;
				pUVar13 = pUVar16[uVar17];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar3) {
					if (pUVar13 == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pUVar13,false);
				}
				uVar12 = (uint)pUVar16.Length;
				uVar9 = (ulong)uVar12;
				uVar17 = uVar17 + 1;
			} while ((long)uVar17 < (long)(int)uVar12);
		}
		pUVar13 = pWVar7.broken;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar3) {
			if (pWVar7.broken == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(pWVar7.broken,true);
		}
		pUVar13 = pWVar7.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar3) {
			if (pWVar7.led == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(pWVar7.led,false);
		}
		pUVar13 = pWVar7.ledGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar3) {
			if (pWVar7.ledGlow == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(pWVar7.ledGlow,false);
		}
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar1);
		if (__this_00 == null) goto LAB_02821cf8;
		iVar4 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,3,(__this_00.klass.vtable)._7_Next.method);
		pWVar7._FrontFell_k__BackingField = iVar4 == 0;
		dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		fVar27 = -1.0;
		if (0.5 <= dVar21) {
			fVar27 = 1.0;
		}
		pWVar7.swingDir = fVar27;
		dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		pWVar7.swingTarget = (float)dVar21 * 18.0 + 96.0;
		dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		pWVar7.swingAmp = (float)dVar21 * 20.0 + 35.0;
		Wardraft_Maps_CctvCamera.ResetFront(pWVar7,method_02);
		pUVar13 = pWVar7.cable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar8 = extraout_x1_00;
		if (bVar3) {
			if (pWVar7.cable == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(pWVar7.cable,pWVar7._FrontFell_k__BackingField == false);
			pMVar8 = extraout_x1_01;
		}
		if (pWVar7._FrontFell_k__BackingField == false) {
		LAB_02821964:
			pWVar7.swingT = 0.0;
			pWVar7.swinging = true;
			Wardraft_Maps_CctvCamera.SetHinge(pWVar7,0.0,pMVar8);
		}
		else {
			pUVar14 = pWVar7.frontHalf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			pMVar8 = extraout_x1_02;
			if (!bVar3) goto LAB_02821964;
			fVar27 = fVar26 * fVar26 + fVar19 * fVar19 + fVar20 * fVar20;
			if (fVar27 <= 0.0001) {
				pUVar14 = UnityEngine_Component.get_transform(pWVar7);
				if (pUVar14 == null) goto LAB_02821cf8;
				UVar35 = UnityEngine_Transform.get_forward(pUVar14);
				fVar26 = -UVar35.z;
				uVar29 = CONCAT44(-UVar35.y,-UVar35.x);
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar27 = SQRT(fVar27);
				if (fVar27 <= 1e-05) {
					pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar29._0_4_ = (pUVar10.zeroVector).x;
					uVar29._4_4_ = (pUVar10.zeroVector).y;
					fVar26 = (pUVar10.zeroVector).z;
				}
				else {
					fVar26 = fVar26 / fVar27;
					uVar29 = CONCAT44(fVar20 / fVar27,fVar19 / fVar27);
				}
			}
			dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar19 = (float)dVar21 * 0.8 + 0.6;
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar32 = (pUVar10.upVector).x;
			uVar33 = (pUVar10.upVector).y;
			fVar27 = (pUVar10.upVector).z;
			dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar20 = (float)dVar21 * 0.6 + 0.4;
			(pWVar7.fallV).x = (float)uVar29 * fVar19 + (float)uVar32 * fVar20;
			(pWVar7.fallV).y = (float)((ulong)uVar29 >> 0x20) * fVar19 + (float)uVar33 * fVar20;
			(pWVar7.fallV).z = fVar26 * fVar19 + fVar27 * fVar20;
			dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar22 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar23 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			uVar29 = NEON_fmov(0x41400000,4);
			(pWVar7.fallW).x = ((float)dVar21 + -0.5) * (float)uVar29;
			(pWVar7.fallW).y = ((float)dVar22 + -0.5) * (float)((ulong)uVar29 >> 0x20);
			(pWVar7.fallW).z = ((float)dVar23 + -0.5) * 12.0;
			__this_02 = pWVar7.frontHalf;
			pWVar7.fallT = 0.0;
			pUVar14 = UnityEngine_Component.get_transform(pWVar7);
			if (__this_02 == null) goto LAB_02821cf8;
			UnityEngine_Transform.SetParent(__this_02,pUVar14,true);
			if ((pWVar7.frontHalf == null) || (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar7.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar6 == null)) goto LAB_02821cf8;
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar12 = 0;
				do {
					if (uVar1 <= uVar12) {
		LAB_02821cf4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar6[(int)uVar12] == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pSVar6[(int)uVar12],false);
					uVar1 = (uint)pSVar6.Length;
					uVar12 = uVar12 + 1;
				} while ((int)uVar12 < (int)uVar1);
			}
			pWVar7.falling = true;
		}
		fVar19 = UnityEngine_Time.get_time();
		if (s != null) {
			fVar20 = UnityEngine_Random.Range((s.sparkInterval).x,(s.sparkInterval).y);
			pWVar7.nextSpark = fVar19 + fVar20;
			pUVar13 = pWVar7.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
			pMVar8 = extraout_x1_03;
			if (!bVar3) {
		LAB_02821a2c:
				UVar35 = Wardraft_Maps_CctvCamera.get_SparkAt(pWVar7,pMVar8);
				pMVar8 = 0x0;
				Wardraft_Audio_SfxPool.Play(s.breakSound,UVar35,1.0,5);
				pWVar7._SparkBursts_k__BackingField = pWVar7._SparkBursts_k__BackingField + 1;
				fVar19 = UnityEngine_Time.get_time();
				pWVar7.nextSpark = fVar19 + 0.25;
				Wardraft_Maps_CctvCamera.StartSizzle(pWVar7,s,UVar35,pMVar8);
				return;
			}
			if (pWVar7.smoke != null) {
				UStack_78 = UnityEngine_ParticleSystem.get_emission(pWVar7.smoke);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,s.smokeRate);
				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
				UStack_c0.m_Mode = UStack_a0.m_Mode;
				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_78,&UStack_c0);
				__this_01 = pWVar7.smoke;
				if (__this_01 != null) {
					if (0.0 < s.smokeRate) {
						UnityEngine_ParticleSystem.Play(__this_01);
						pMVar8 = extraout_x1_04;
					}
					else {
						UnityEngine_ParticleSystem.Stop(__this_01);
						pMVar8 = extraout_x1_05;
					}
					goto LAB_02821a2c;
				}
			}
		}
		LAB_02821cf8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private bool Wardraft.Effects.IShotReactive.OnBulletHit(in RaycastHit hit, Vector3 direction, bool authoritative)
	{
		Wardraft_Maps_CctvHitPart.OnBulletHit(this,hit,direction,authoritative,method);
		return false;
	}
}

