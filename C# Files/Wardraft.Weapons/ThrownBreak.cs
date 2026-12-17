// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public static class ThrownBreak // TypeDefIndex: 132
{
	// Fields
	public const float ThroughPane = 0.75;
	private static readonly RaycastHit[] copyHits; // 0x0

	// Methods

	public static bool TryBreak(Collision c, Transform item, Rigidbody body, Vector3 flightVelocity, bool panesOnly, out bool throughPane)
	{
		byte bVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Object_o *x;
		System_Math_c *method_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar5;
		UnityEngine_Collider_o *pUVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		VirtualInvokeData *pVVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Il2CppClass *pIVar11;
		ulong uVar12;
		int *piVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar18;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_ContactPoint_o UStack_100;
		UnityEngine_ContactPoint_o UStack_d0;
		float fVar17;
		float fVar19;

		fVar18 = flightVelocity.z;
		fVar16 = flightVelocity.y;
		fVar14 = flightVelocity.x;
		UStack_d0.m_Impulse.x = 0.0;
		UStack_d0.m_Impulse.y = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_OtherColliderInstanceID = 0;
		UStack_d0.m_Separation = 0.0;
		UStack_d0.m_Impulse.z = 0.0;
		UStack_d0.m_ThisColliderInstanceID = 0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		*throughPane = false;
		if (c != null) {
			x = UnityEngine_Collision.get_collider(c);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(body,null);
				if (!bVar3) {
					if (body != null) {
						bVar3 = UnityEngine_Rigidbody.get_isKinematic(body);
						if (bVar3) {
							return false;
						}
						method_00 = System_Math_TypeInfo;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pWVar5 = Wardraft_Weapons_KnifeSettings.Get(method_00);
						if (pWVar5 != null) {
							fVar20 = SQRT(fVar18 * fVar18 + fVar14 * fVar14 + fVar16 * fVar16);
							if (fVar20 < pWVar5.minThrowSpeed) {
								return false;
							}
							pUVar6 = UnityEngine_Collision.get_collider(c);
							if (pUVar6 != null) {
								pIVar7 = UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<IMeleeBreakable>__);
								if (pIVar7 == null) {
									return false;
								}
								pUVar6 = UnityEngine_Collision.get_collider(c);
								if (pUVar6 != null) {
									pIVar8 = UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<IShotReactive>__);
									if (pIVar8 == null) {
										bVar3 = false;
										if (panesOnly) {
											return false;
										}
									}
									else {
										bVar1 = (Wardraft_Maps_CctvHitPart_TypeInfo._2).naturalAligment;
										if ((pIVar8.klass._2).naturalAligment < bVar1) {
											bVar3 = true;
										}
										else {
											bVar3 = (pIVar8.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Maps_CctvHitPart_TypeInfo;
											if ((!bVar3) && (panesOnly)) {
												return false;
											}
										}
									}
									iVar4 = UnityEngine_Collision.get_contactCount(c);
									if (iVar4 < 1) {
										pUVar6 = UnityEngine_Collision.get_collider(c);
										if ((item == null) || (UVar23 = UnityEngine_Transform.get_position(item), pUVar6 == null)) goto LAB_028c21a0;
										UVar23 = UnityEngine_Collider.ClosestPoint(pUVar6,UVar23);
										fVar19 = UVar23.z;
										fVar17 = UVar23.y;
										fVar15 = UVar23.x;
									}
									else {
										UnityEngine_Collision.GetContact(&UStack_100,c,0);
										UStack_d0.m_Point.z = UStack_100.m_Point.z;
										UStack_d0.m_Normal.x = UStack_100.m_Normal.x;
										UStack_d0.m_Point.x = UStack_100.m_Point.x;
										UStack_d0.m_Point.y = UStack_100.m_Point.y;
										UStack_d0.m_Impulse.x = UStack_100.m_Impulse.x;
										UStack_d0.m_Impulse.y = UStack_100.m_Impulse.y;
										UStack_d0.m_Normal.y = UStack_100.m_Normal.y;
										UStack_d0.m_Normal.z = UStack_100.m_Normal.z;
										UStack_d0.m_OtherColliderInstanceID = UStack_100.m_OtherColliderInstanceID;
										UStack_d0.m_Separation = UStack_100.m_Separation;
										UStack_d0.m_Impulse.z = UStack_100.m_Impulse.z;
										UStack_d0.m_ThisColliderInstanceID = UStack_100.m_ThisColliderInstanceID;
										UVar23 = UnityEngine_ContactPoint.get_point(&UStack_d0);
										fVar19 = UVar23.z;
										fVar17 = UVar23.y;
										fVar15 = UVar23.x;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (fVar20 <= 1e-05) {
										pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar21 = (pUVar10.zeroVector).x;
										fVar22 = (pUVar10.zeroVector).y;
										fVar20 = (pUVar10.zeroVector).z;
									}
									else {
										fVar21 = fVar14 / fVar20;
										fVar22 = fVar16 / fVar20;
										fVar20 = fVar18 / fVar20;
									}
									pIVar11 = pIVar7.klass;
									uVar2._0_1_ = (pIVar11._2).rank;
									uVar2._1_1_ = (pIVar11._2).minimumAlignment;
									uVar12 = (ulong)uVar2;
									if (uVar12 != 0) {
										piVar13 = &((pIVar11._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Effects_IMeleeBreakable_TypeInfo) {
												pVVar9 = pIVar11.vtable + *piVar13;
												goto LAB_028c214c;
											}
											uVar12 = uVar12 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar12 != 0);
									}
									pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pIVar7,Wardraft_Effects_IMeleeBreakable_TypeInfo,0);
		LAB_028c214c:
									(*pVVar9.methodPtr) (fVar15,fVar17,fVar19,fVar21,fVar22,fVar20,pIVar7,1,pVVar9.method);
									if (bVar3) {
										UVar23.x = fVar14 * 0.75;
										UVar23.y = fVar16 * 0.75;
										UVar23.z = fVar18 * 0.75;
										UnityEngine_Rigidbody.set_velocity(body,UVar23);
										*throughPane = true;
										return true;
									}
									return true;
								}
							}
						}
					}
		LAB_028c21a0:
					ThrowNullReferenceException();
				}
			}
		}
		return false;
	}

	public static bool CopyMoved(Transform item, Vector3 from, Vector3 to, float dt, bool panesOnly)
	{
		ushort uVar1;
		bool bVar2;
		uint uVar3;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *this;
		VirtualInvokeData *pVVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Il2CppClass *pIVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_RaycastHit_array *pUVar10;
		Il2CppObject *pIVar11;
		ulong uVar12;
		long lVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		ulong uVar17;
		undefined4 uVar18;
		float fVar19;
		float fVar20;
		ulong uVar21;
		ulong uVar22;
		float fVar23;
		float maxDistance;
		float fVar24;
		UnityEngine_Vector3_o UVar25;

		if (0.0 < dt) {
			fVar24 = to.x - from.x;
			fVar20 = to.y - from.y;
			fVar19 = to.z - from.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			maxDistance = SQRT(fVar19 * fVar19 + fVar24 * fVar24 + fVar20 * fVar20);
			if (maxDistance < 0.0001) {
				return false;
			}
			if (6.0 < maxDistance) {
				return false;
			}
			pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar4 == null) {
		LAB_028c25d4:
				ThrowNullReferenceException();
			}
			if (pWVar4.minThrowSpeed <= maxDistance / dt) {
				if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = Wardraft_Weapons_ThrownBreak.copyHits;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				uVar17 = register0x00005040 & 0xffffffff00000000;
				uVar8 = from._4_8_ & 0xffffffff00000000;
				UVar25.y = fVar20 / maxDistance;
				UVar25.x = fVar24 / maxDistance;
				UVar25.z = fVar19 / maxDistance;
				uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,UVar25,pUVar10,maxDistance,1,1);
				if (0 < (int)uVar3) {
					uVar12 = 0;
					pIVar11 = 0x0;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = 3.4028235e+38;
					lVar13 = 0x20;
					uVar22 = (ulong)(uint)(pUVar6.zeroVector).y;
					uVar21 = (ulong)(uint)(pUVar6.zeroVector).z;
					fVar23 = (pUVar6.zeroVector).x;
					do {
						if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar10 = Wardraft_Weapons_ThrownBreak.copyHits;
						if (pUVar10 == null) goto LAB_028c25d4;
						if ((uint)pUVar10.Length <= uVar12) goto LAB_028c25d8;
						x =  UnityEngine_RaycastHit.get_collider(((long)pUVar10.m_Items + lVar13 + -0x20));
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							if ((x == null) || (this = UnityEngine_Component.get_transform(x), this == null)) goto LAB_028c25d4;
							bVar2 = UnityEngine_Transform.IsChildOf(this,item);
							if (!bVar2) {
								if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar10 = Wardraft_Weapons_ThrownBreak.copyHits;
								if (pUVar10 == null) goto LAB_028c25d4;
								if ((uint)pUVar10.Length <= uVar12) goto LAB_028c25d8;
								fVar14 = UnityEngine_RaycastHit.get_distance( ((long)pUVar10.m_Items + lVar13 + -0x20));
								uVar18 = (undefined4)(uVar17 >> 0x20);
								uVar16 = (undefined4)(uVar8 >> 0x20);
								if (fVar14 < fVar15) {
									if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar10 = Wardraft_Weapons_ThrownBreak.copyHits;
									if (pUVar10 == null) goto LAB_028c25d4;
									if ((uint)pUVar10.Length <= uVar12) {
		LAB_028c25d8:
										ThrowIndexOutOfRangeException();
									}
									fVar15 = UnityEngine_RaycastHit.get_distance( ((long)pUVar10.m_Items + lVar13 + -0x20));
									pIVar11 = UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<IThrownCopyBreakable>__);
									pUVar10 = Wardraft_Weapons_ThrownBreak.copyHits;
									if (pUVar10 == null) goto LAB_028c25d4;
									if ((uint)pUVar10.Length <= uVar12) goto LAB_028c25d8;
									UVar25 = UnityEngine_RaycastHit.get_point( ((long)pUVar10.m_Items + lVar13 + -0x20));
									uVar17 = CONCAT44(uVar18,UVar25.z);
									uVar8 = CONCAT44(uVar16,UVar25.y);
									fVar23 = UVar25.x;
									uVar21 = uVar17;
									uVar22 = uVar8;
								}
							}
						}
						uVar12 = uVar12 + 1;
						lVar13 = lVar13 + 0x2c;
					} while (uVar3 != uVar12);
					if (pIVar11 != null) {
						pIVar7 = pIVar11.klass;
						uVar1._0_1_ = (pIVar7._2).rank;
						uVar1._1_1_ = (pIVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar1;
						if (uVar8 != 0) {
							piVar9 = &((pIVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Effects_IThrownCopyBreakable_TypeInfo) {
									pVVar5 = pIVar7.vtable + *piVar9;
									goto LAB_028c25a4;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pIVar11,Wardraft_Effects_IThrownCopyBreakable_TypeInfo,0);
		LAB_028c25a4:
						(*pVVar5.methodPtr) (fVar23,uVar22,uVar21,fVar24 / maxDistance,fVar20 / maxDistance, fVar19 / maxDistance,pIVar11,panesOnly,pVVar5.method);
						return true;
					}
				}
			}
		}
		return false;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		Wardraft_Weapons_ThrownBreak_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,8);
		Wardraft_Weapons_ThrownBreak.copyHits = pUVar4;
		pWVar5 = Wardraft_Weapons_ThrownBreak_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

