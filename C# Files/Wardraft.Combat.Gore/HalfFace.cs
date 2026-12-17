// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public static class HalfFace // TypeDefIndex: 1743
{
	// Fields
	public const int MinBlastDamage = 25;
	[CompilerGenerated]
	private static byte <Local>k__BackingField; // 0x0
	public static int LocalBlowOffs; // 0x4
	public static int Applied; // 0x8
	[CompilerGenerated]
	private static Action<HalfFaceSide> LocalFeedback; // 0x10

	// Properties
	public static byte Local { get; set; }

	// Methods

	[CompilerGenerated]
	public static byte get_Local()
	{
		return Wardraft_Combat_Gore_HalfFace._Local_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Local(byte value)
	{
		Wardraft_Combat_Gore_HalfFace._Local_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_LocalFeedback(Action<HalfFaceSide> value)
	{
		System_Action_HalfFaceSide__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HalfFaceSide__o *pSVar5;
		System_Action_HalfFaceSide__o *a;

		a = Wardraft_Combat_Gore_HalfFace.LocalFeedback;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HalfFaceSide>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HalfFaceSide>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_Gore_HalfFace.LocalFeedback, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_LocalFeedback(Action<HalfFaceSide> value)
	{
		System_Action_HalfFaceSide__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HalfFaceSide__o *pSVar5;
		System_Action_HalfFaceSide__o *source;

		source = Wardraft_Combat_Gore_HalfFace.LocalFeedback;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HalfFaceSide>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HalfFaceSide>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_Gore_HalfFace.LocalFeedback, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static ulong MaskOf(HalfFaceSide s)
	{
		System_Int32_array *regions;
		ulonglong uVar1;
		Wardraft_Combat_Gore_GrenadeFace_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x2;
		uint uVar3;
		long lVar4;
		System_UInt64_array *pSVar5;

		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_04;
		}
		uVar3 = (uint)s;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
		if (Wardraft_Combat_Gore_GrenadeFace.built == false) {
			lVar4 = 5;
			while( true ) {
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
				if (lVar4 == 8) {
					Wardraft_Combat_Gore_GrenadeFace.built = true;
					goto LAB_02c493fc;
				}
				pSVar5 = Wardraft_Combat_Gore_GrenadeFace.canon;
				regions = Wardraft_Combat_Gore_GrenadeFace.RegionsOf((int)lVar4 + -4,method);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
				}
				uVar1 = Wardraft_Combat_Gore_HeadGore.Fill(regions,2,in_x2);
				if (pSVar5 == null) goto LAB_02c49454;
				if ((ulong)(uint)pSVar5.Length <= lVar4 - 4U) break;
				pSVar5[lVar4 + -4] = uVar1 | 0xe000000000;
				lVar4 = lVar4 + 1;
				method = extraout_x1_02;
			}
		LAB_02c49458:
			ThrowIndexOutOfRangeException();
		}
		LAB_02c493fc:
		if (uVar3 - 1 < 3) {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
			}
			pSVar5 = pWVar2.static_fields.canon;
			if (pSVar5 == null) {
		LAB_02c49454:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar5.Length <= uVar3) goto LAB_02c49458;
			uVar1 = pSVar5[uVar3];
		}
		else {
			uVar1 = 0;
		}
		return uVar1;
	}

	public static HalfFaceSide SideFor(Transform head, Vector3 blastPoint)
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		Wardraft_Combat_Gore_GrenadeFace_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		Wardraft_Combat_Gore_GoreHit_o WStack_58;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(head,null);
		if (bVar1) {
			bVar2 = 3;
		}
		else {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar10 = UnityEngine_Transform.TransformPoint(head,(pWVar4.Center).x,(pWVar4.Center).y,(pWVar4.Center).z);
			fVar8 = UVar10.x - blastPoint.x;
			fVar7 = UVar10.y - blastPoint.y;
			fVar6 = UVar10.z - blastPoint.z;
			UVar10 = Wardraft_Combat_Gore_HeadGore.Center;
			fVar9 = fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7;
			if (fVar9 <= 1e-06) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar5.downVector).x;
				fVar7 = (pUVar5.downVector).y;
				fVar6 = (pUVar5.downVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = SQRT(fVar9);
				if (fVar9 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar8 = (pUVar5.zeroVector).x;
					fVar7 = (pUVar5.zeroVector).y;
					fVar6 = (pUVar5.zeroVector).z;
				}
				else {
					fVar8 = fVar8 / fVar9;
					fVar7 = fVar7 / fVar9;
					fVar6 = fVar6 / fVar9;
				}
			}
			UVar11.y = fVar7;
			UVar11.x = fVar8;
			UVar11.z = fVar6;
			UVar11 = UnityEngine_Transform.InverseTransformDirection(head,UVar11);
			WStack_58 = Wardraft_Combat_Gore_GoreHit.Make(4,1.0,UVar10,UVar11,method_01);
			UVar10 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_58,method_02);
			method_00 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_Combat_Gore_GrenadeFace.SideFor(UVar10,method_00);
			bVar2 = (byte)iVar3;
		}
		return bVar2;
	}

	public static HalfFaceSide SideOf(byte v)
	{
		return v & 3;
	}

	public static void OnLocalBlast(PlayerCombatState me, int damage, Vector3 blastPoint)
	{
		bool bVar1;
		UnityEngine_Transform_o *head;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreHit_o WStack_48;

		WStack_48.kind = 0;
		WStack_48.energy = 0;
		WStack_48.px = 0;
		WStack_48.py = 0;
		WStack_48.pz = 0;
		WStack_48.dx = 0;
		WStack_48.dy = 0;
		WStack_48.dz = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(me,null);
		if (!bVar1) {
			if ((0x18 < damage) && (me._IsDead_k__BackingField == false)) {
				if (Wardraft_Combat_Gore_HalfFace._Local_k__BackingField == 0) {
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					head = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(me);
					WStack_48 = Wardraft_Combat_Gore_GoreSystem.BlastHit(head,blastPoint);
					if (((ulong)WStack_48 & 0xff) != 0) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0xffffffffffffffff;
						Wardraft_Combat_Gore_GoreSystem.Apply(me,&WStack_48,-1,true);
					}
					Wardraft_Combat_Gore_HalfFace.OnLocalFaceOff(me,false,method_00);
				}
			}
		}
		return;
	}

	public static void OnLocalFaceOff(PlayerCombatState me, bool killed)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int side;
		System_String_array *values;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_HalfFace_StaticFields *pWVar5;
		System_Action_HalfFaceSide__o *pSVar6;
		ulonglong mask;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(me,null);
		if (!bVar2) {
			pMVar4 = extraout_x1;
			if (Wardraft_Combat_Gore_HalfFace._Local_k__BackingField == 0) {
				if (me != null) {
					mask = me._HeadMask_k__BackingField;
					if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_01;
					}
					side = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(mask,pMVar4);
					if (side == 0) {
						return;
					}
					pWVar5 = Wardraft_Combat_Gore_HalfFace_TypeInfo.static_fields;
					pWVar5._Local_k__BackingField = (byte)side;
					pWVar5.LocalBlowOffs = pWVar5.LocalBlowOffs + 1;
					values = func_0x02600adc(string___TypeInfo,5);
					if (values != null) {
						if ((int)values.Length != 0) {
							values[0] = "[Gore] grenade face-off: ";
							func_0x026009b8();
							pMVar4 = extraout_x1_02;
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_03;
							}
							pSVar3 = Wardraft_Combat_Gore_GrenadeFace.Name(side,pMVar4);
							if (1 < (uint)values.Length) {
								values[1] = pSVar3;
								func_0x026009b8(values.m_Items + 1,pSVar3);
								if (2 < (uint)values.Length) {
									values[2] = " (";
									func_0x026009b8(values.m_Items + 2);
									ppSVar1 = &"killed";
									if (!killed) {
										ppSVar1 = &"survived";
									}
									if (3 < (uint)values.Length) {
										values[3] = *ppSVar1;
										func_0x026009b8(values.m_Items + 3);
										if (4 < (uint)values.Length) {
											values[4] = ")";
											func_0x026009b8();
											pSVar3 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar3);
											Wardraft_Combat_Gore_HalfFace.Apply(me,Wardraft_Combat_Gore_HalfFace. _Local_k__BackingField,method_00);
											if (killed) {
												return;
											}
											pSVar6 = Wardraft_Combat_Gore_HalfFace.LocalFeedback;
											if (pSVar6 == null) {
												return;
											}
											(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,side,pSVar6.method);
											return;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void ResetLocal()
	{
		Wardraft_Combat_Gore_HalfFace._Local_k__BackingField = 0;
		return;
	}

	public static void Apply(PlayerCombatState p, byte value)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int layer;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar7;
		UnityEngine_GameObject_o *pUVar8;
		Il2CppObject *pIVar9;
		UnityEngine_Transform_o *headBone;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar10;
		MethodInfo *pMVar11;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		uint uVar12;
		void *pvVar13;
		Wardraft_Combat_CorpseView_o *corpse;
		UnityEngine_Object_o *pUVar14;
		void **ppvVar15;
		ulonglong uVar16;
		UnityEngine_Object_o *pUVar17;
		ulonglong after;
		Wardraft_Combat_Gore_GoreHit_o hit;
		UnityEngine_Object_c *mask;
		UnityEngine_Object_o *pUVar18;
		longlong *plVar19;
		Wardraft_Combat_PlayerCombatState_o *p_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(p,null);
		if (bVar5) {
			return;
		}
		if ((value & 3) != 0) {
			if (p._HalfFace_k__BackingField == (value & 3)) {
				return;
			}
			p._HalfFace_k__BackingField = value & 3;
			Wardraft_Combat_Gore_HalfFace.Applied = Wardraft_Combat_Gore_HalfFace.Applied + 1;
			Wardraft_Combat_Gore_LiveHeadGore.Refresh(p,method_01);
			if (p._IsDead_k__BackingField == false) {
				return;
			}
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (p == null) {
		LAB_02c45b70:
				ThrowNullReferenceException();
			}
			corpse = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x0;
			bVar5 = UnityEngine_Object.op_Inequality(corpse,null);
			if (bVar5) {
				if (corpse == null) goto LAB_02c45b70;
				if (corpse.active != false) {
					bVar5 = p.PendingGoreFx;
					bVar2 = p._IsLocal_k__BackingField;
					p.PendingGoreFx = false;
					if (bVar5 != false) {
						method_00 = extraout_x1;
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_00;
						}
						Wardraft_Combat_Gore_GoreSystem.PlaySounds(p,method_00);
					}
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
					if (bVar4) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar7 = Wardraft_Combat_Gore_GoreSystem.ViewOf(corpse,p,pMVar11);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Equality(pWVar7,null);
						if (!bVar4) {
							if (pWVar7 == null) goto LAB_02c45b70;
							pWVar7.HideNearCamera = bVar2;
							bVar3 = p._HalfFace_k__BackingField;
							uVar1 = pWVar7.halfFace;
							uVar12 = (uint)bVar3;
							if (3 < uVar12) {
								uVar12 = 0;
							}
							if (uVar12 != uVar1) {
								pWVar7.halfFace = uVar12;
							}
							uVar16 = pWVar7._Shown_k__BackingField;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar7,p._HeadMask_k__BackingField, &stack0xffffffffffffffc8,uVar1 != bVar3, in_x4);
							if (bVar5 != false) {
								after = p._HeadMask_k__BackingField;
								hit = p._LastGore_k__BackingField;
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_Gore_GoreSystem.Effects(p,pWVar7,uVar16,after,hit,in_x5);
							}
						}
					}
					else {
						pWVar7 =  UnityEngine_Component.GetComponent<object>(corpse,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Inequality(pWVar7,null);
						if (bVar5) {
							if (pWVar7 == null) goto LAB_02c45b70;
							pWVar7.halfFace = 0;
							pWVar7.drawSide = 0;
							pWVar7.slicedBits = 0;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar7,0,true,in_x3);
						}
					}
				}
			}
			return;
		}
		p._HalfFace_k__BackingField = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(p,null);
		if (bVar5) {
			return;
		}
		if (p == null) {
		LAB_02c4adc8:
			ThrowNullReferenceException();
		}
		pUVar14 = p.fullRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar5) {
			return;
		}
		pUVar14 =  UnityEngine_Component.GetComponent<object>(p,  Method_UnityEngine_Component_GetComponent<LiveHeadGore>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar5) {
			if (p._HalfFace_k__BackingField == 0) {
				uVar16 = p._HeadMask_k__BackingField;
				pMVar11 = extraout_x1_01;
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_02;
				}
				iVar6 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(uVar16,pMVar11);
				if (iVar6 == 0) {
					return;
				}
			}
			pUVar8 = UnityEngine_Component.get_gameObject(p);
			if ((pUVar8 == null) || (pUVar14 =  UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<LiveHeadGore>__), pUVar14 == null)) goto LAB_02c4adc8;
			pUVar14[1].monitor = p;
			func_0x026009b8(&pUVar14[1].monitor,p);
		}
		else if (pUVar14 == null) goto LAB_02c4adc8;
		ppvVar15 = &pUVar14[1].monitor;
		pUVar17 = *ppvVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x0;
		bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar5) {
			pIVar9 = UnityEngine_Component.GetComponent<object>(pUVar14,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
			pUVar14[1].monitor = pIVar9;
			func_0x026009b8(ppvVar15,pIVar9);
			pUVar17 = pUVar14[1].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x0;
			bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
			if (bVar5) {
				return;
			}
		}
		pvVar13 = *ppvVar15;
		if (pvVar13 == (void *)0x0) goto LAB_02c4b1d8;
		pUVar17 = *(UnityEngine_Object_o **)((long)pvVar13 + 0x38);
		uVar16 = *(ulonglong *)((long)pvVar13 + 0x88);
		bVar3 = *(byte *)((long)pvVar13 + 0xa0);
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar6 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar16,(uint)bVar3,pMVar11);
		if (iVar6 == 0) {
			mask = 0x0;
		}
		else {
			pvVar13 = *ppvVar15;
			if (pvVar13 == (void *)0x0) goto LAB_02c4b1d8;
			if ((*(char *)((long)pvVar13 + 0x54) == '\0') && (*(char *)((long)pvVar13 + 0x5c) == '\0')) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_Combat_Gore_GoreSystem.get_Active();
				if (bVar5) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
					if (bVar5) {
						if (pUVar17 == null) goto LAB_02c4b1d8;
						bVar5 = UnityEngine_Renderer.get_enabled(pUVar17);
						if ((bVar5) && (bVar5 = UnityEngine_Renderer.get_forceRenderingOff(pUVar17), !bVar5)) {
							if (*ppvVar15 == (void *)0x0) goto LAB_02c4b1d8;
							mask = *(UnityEngine_Object_c **)((long)*ppvVar15 + 0x88);
							goto LAB_02c4afa0;
						}
					}
				}
			}
			mask = 0x0;
			iVar6 = 0;
		}
		LAB_02c4afa0:
		if ((mask == pUVar14[2].klass) && (iVar6 == *(int *)&pUVar14[2].monitor)) {
			pUVar18 = pUVar14[1].m_CachedPtr;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar18,null);
			if (iVar6 == 0) {
				return;
			}
			if (bVar5) {
				return;
			}
		}
		plVar19 = &pUVar14[1].m_CachedPtr;
		pUVar18 = *plVar19;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (bVar5) {
			if (iVar6 == 0) {
				return;
			}
			p_00 = *ppvVar15;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headBone = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Equality(headBone,null);
			if (bVar5) {
				return;
			}
			pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar8,"LiveHeadGore");
			if (pUVar8 == null) goto LAB_02c4b1d8;
			this = UnityEngine_GameObject.get_transform(pUVar8);
			if ((((*ppvVar15 == null) || (parent = UnityEngine_Component.get_transform(*ppvVar15), this == null)) || (UnityEngine_Transform.SetParent(this,parent,false), pUVar17 == null)) || (__this_00 = UnityEngine_Component.get_gameObject(pUVar17), __this_00 == null)) goto LAB_02c4b1d8;
			layer = UnityEngine_GameObject.get_layer(__this_00);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			pWVar7 = Wardraft_Combat_Gore_GoreHeadView.Attach(pUVar8,pUVar17,headBone,layer);
			*plVar19 = (longlong)pWVar7;
			func_0x026009b8(plVar19,pWVar7);
		}
		pWVar7 = pUVar14[1].m_CachedPtr;
		pUVar14[2].klass = mask;
		*(int *)&pUVar14[2].monitor = iVar6;
		if (pWVar7 == null) {
		LAB_02c4b1d8:
			ThrowNullReferenceException();
		}
		Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(pWVar7,iVar6,false);
		if (*plVar19 == null) goto LAB_02c4b1d8;
		Wardraft_Combat_Gore_GoreHeadView.Apply(*plVar19,(ulonglong)mask,true);
		if (iVar6 == 0) {
			if (*ppvVar15 == (void *)0x0) goto LAB_02c4b1d8;
			if (*(char *)((long)*ppvVar15 + 0xa0) == '\0') {
				uVar10 = 0;
				goto LAB_02c4b1a0;
			}
		}
		uVar10 = 1;
		LAB_02c4b1a0:
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(pUVar14,uVar10);
		return;
	}
}

