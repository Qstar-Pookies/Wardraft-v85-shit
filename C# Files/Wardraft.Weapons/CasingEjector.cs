// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class CasingEjector : MonoBehaviour // TypeDefIndex: 93
{
	// Fields
	private const float FloorProbeDistance = 3;
	private const float FloorClearance = 0.02;
	[Tooltip("Where casings come out. Its blue (forward) axis points the way they fly.")]
	[SerializeField]
	private Transform ejectionPort; // 0x20
	[SerializeField]
	[Tooltip("Gun velocity is added so casings don't hang in the air when you move.")]
	private Rigidbody gunBody; // 0x28
	private static int floorMask; // 0x0

	// Methods

	public void Prewarm(GunData data)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Effects_PrefabPool_Pool_o *pool;
		UnityEngine_Component_o *item;
		Wardraft_Weapons_AmmoType_o *x;
		Wardraft_Weapons_Casing_o *pWVar3;
		System_Collections_Generic_Queue_Component__o *__this_00;

		if (data != null) {
			x = data.ammo;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			this = (ulong)bVar2;
			if (!bVar2) {
				if (x == null) goto LAB_026c9c74;
				pWVar3 = x.spentCasingPrefab;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar2) {
					pWVar3 = x.spentCasingPrefab;
					iVar1 = x.maxOnGround;
					if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Effects_PrefabPool.Prewarm<object>(pWVar3,iVar1,iVar1, Method_Wardraft_Effects_PrefabPool_Prewarm<Casing>__);
				}
				pWVar3 = x.liveRoundPrefab;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar2) {
					pWVar3 = x.liveRoundPrefab;
					iVar1 = x.maxOnGround;
					if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pool = Wardraft_Effects_PrefabPool.GetPool(pWVar3,iVar1);
					if (pool != null) {
						__this_00 = pool.free;
						while (__this_00 != null) {
							if (pool.live == null) break;
							iVar1 = 8;
							if (pool.maxCount < 9) {
								iVar1 = pool.maxCount;
							}
							if (iVar1 <= pool.live._size + __this_00._size) {
								return;
							}
							if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							item = Wardraft_Effects_PrefabPool.Create(pool);
							System_Collections_Generic_Queue<object>.Enqueue(__this_00,item,  Method_System_Collections_Generic_Queue<Component>_Enqueue__);
							__this_00 = pool.free;
						}
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		LAB_026c9c74:
		ThrowNullReferenceException(this);
	}

	public void EjectSpent(GunData data, Vector3 holderVelocity)
	{
		int maxCount;
		bool bVar1;
		Wardraft_Weapons_Casing_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Weapons_Casing_o *pWVar2;
		Wardraft_Weapons_AmmoType_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Object_o *x;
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
		UnityEngine_Vector2_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Vector3_o startAngularVelocity;
		float fStack_38;

		fVar9 = holderVelocity.z;
		fVar8 = holderVelocity.y;
		fStack_38 = holderVelocity.x;
		if (data != null) {
			pWVar3 = data.ammo;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			pWVar2 = 0x0;
			if (bVar1) {
				if (data.ammo == null) goto LAB_026c9d30;
				pWVar2 = data.ammo.spentCasingPrefab;
			}
			if (this != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
				if (!bVar1) {
					pUVar4 = this.ejectionPort;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar1) {
						if (data != null) {
							pWVar3 = data.ammo;
							UVar15 = UnityEngine_Random.get_insideUnitCircle();
							if (this.ejectionPort != null) {
								fVar10 = data.casingEjectSpread;
								UVar20 = UnityEngine_Transform.get_rotation(this.ejectionPort);
								fVar7 = UVar20.w;
								fVar12 = UVar20.z;
								fVar6 = UVar20.y;
								fVar5 = UVar20.x;
								UVar16.x = UVar15.x * fVar10 * 0.017453292;
								UVar16.y = UVar15.y * fVar10 * 0.017453292;
								UVar16.z = 0.0;
								UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar16);
								fVar11 = UVar20.w;
								fVar13 = UVar20.z;
								fVar14 = UVar20.y;
								fVar10 = UVar20.x;
								UVar20.y = (fVar12 * fVar10 + fVar7 * fVar14 + fVar6 * fVar11) - fVar5 * fVar13;
								UVar20.x = (fVar6 * fVar13 + fVar7 * fVar10 + fVar5 * fVar11) - fVar12 * fVar14;
								UVar20.w = ((fVar7 * fVar11 - fVar5 * fVar10) - fVar6 * fVar14) - fVar12 * fVar13;
								UVar20.z = (fVar5 * fVar14 + fVar7 * fVar13 + fVar12 * fVar11) - fVar6 * fVar10;
								UVar16 = UnityEngine_Quaternion.op_Multiply(UVar20,UnityEngine_Vector3.forwardVector);
								fVar10 = data.casingEjectSpeed;
								fVar5 = UnityEngine_Random.Range(1.0 - data.casingEjectSpeedRandom, data.casingEjectSpeedRandom + 1.0);
								x = this.gunBody;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar1) {
									if (this.gunBody == null) goto LAB_026ca1f4;
									bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.gunBody);
									if (!bVar1) {
										if (this.gunBody == null) goto LAB_026ca1f4;
										UVar17 = UnityEngine_Rigidbody.get_velocity(this.gunBody);
										fVar9 = UVar17.z;
										fVar8 = UVar17.y;
										fStack_38 = UVar17.x;
									}
								}
								pUVar4 = UnityEngine_Component.get_transform(this);
								if (pUVar4 != null) {
									UVar17 = UnityEngine_Transform.get_forward(pUVar4);
									pUVar4 = UnityEngine_Component.get_transform(this);
									if (pUVar4 != null) {
										UVar18 = UnityEngine_Transform.get_up(pUVar4);
										UVar20 = UnityEngine_Quaternion.LookRotation(UVar17,UVar18);
										pUVar4 = UnityEngine_Component.get_transform(this);
										if (pUVar4 != null) {
											UVar17 = UnityEngine_Transform.get_up(pUVar4);
											fVar6 = UnityEngine_Random.Range(0.6,1.0);
											UVar18 = UnityEngine_Random.get_insideUnitSphere();
											if (this.ejectionPort != null) {
												fVar14 = data.casingEjectSpin;
												UVar19 = UnityEngine_Transform.get_position(this.ejectionPort);
												if (pWVar3 != null) {
													maxCount = pWVar3.maxOnGround;
													if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar2,UVar19,UVar20,maxCount,  Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
													fVar13 = pWVar3.airTime;
													fVar12 = pWVar3.vanishTime;
													pWVar2 = __this_00;
													if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
														pWVar2 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
													}
													fVar7 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar19,pWVar2);
													if (__this_00 != null) {
														fVar10 = fVar10 * fVar5;
														UVar19.y = UVar16.y * fVar10 * 1.0 + fVar8;
														startAngularVelocity.x = fVar14 * (UVar17.x * fVar6 + UVar18.x * 0.4) * 1.0;
														startAngularVelocity.y = fVar14 * (UVar17.y * fVar6 + UVar18.y * 0.4) * 1.0;
														startAngularVelocity.z = fVar14 * (UVar17.z * fVar6 + UVar18.z * 0.4) * 1.0;
														UVar19.z = UVar16.z * fVar10 * 1.0 + fVar9;
														UVar19.x = UVar16.x * fVar10 * 1.0 + fStack_38;
														Wardraft_Weapons_Casing.Launch(__this_00,UVar19,startAngularVelocity,fVar13,fVar12,fVar7, method_00);
														return;
													}
												}
											}
										}
									}
								}
							}
						}
		LAB_026ca1f4:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		LAB_026c9d30:
		ThrowNullReferenceException();
	}

	public void EjectLive(GunData data, Vector3 holderVelocity)
	{
		int maxCount;
		bool bVar1;
		Wardraft_Weapons_Casing_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Weapons_Casing_o *pWVar2;
		Wardraft_Weapons_AmmoType_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Object_o *x;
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
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Quaternion_o UVar19;
		UnityEngine_Vector3_o startAngularVelocity;
		UnityEngine_Vector2_o UVar20;
		float fStack_38;

		fVar10 = holderVelocity.z;
		fVar8 = holderVelocity.y;
		fStack_38 = holderVelocity.x;
		if (data != null) {
			pWVar3 = data.ammo;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			pWVar2 = 0x0;
			if (bVar1) {
				if (data.ammo == null) goto LAB_026ca2b4;
				pWVar2 = data.ammo.liveRoundPrefab;
			}
			if (this != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
				if (!bVar1) {
					pUVar4 = this.ejectionPort;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar1) {
						if (data != null) {
							pWVar3 = data.ammo;
							UVar20 = UnityEngine_Random.get_insideUnitCircle();
							if (this.ejectionPort != null) {
								fVar9 = data.casingEjectSpread;
								UVar19 = UnityEngine_Transform.get_rotation(this.ejectionPort);
								fVar7 = UVar19.w;
								fVar12 = UVar19.z;
								fVar6 = UVar19.y;
								fVar5 = UVar19.x;
								UVar15.x = UVar20.x * fVar9 * 0.017453292;
								UVar15.y = UVar20.y * fVar9 * 0.017453292;
								UVar15.z = 0.0;
								UVar19 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar15);
								fVar11 = UVar19.w;
								fVar13 = UVar19.z;
								fVar14 = UVar19.y;
								fVar9 = UVar19.x;
								UVar19.y = (fVar12 * fVar9 + fVar7 * fVar14 + fVar6 * fVar11) - fVar5 * fVar13;
								UVar19.x = (fVar6 * fVar13 + fVar7 * fVar9 + fVar5 * fVar11) - fVar12 * fVar14;
								UVar19.w = ((fVar7 * fVar11 - fVar5 * fVar9) - fVar6 * fVar14) - fVar12 * fVar13;
								UVar19.z = (fVar5 * fVar14 + fVar7 * fVar13 + fVar12 * fVar11) - fVar6 * fVar9;
								UVar15 = UnityEngine_Quaternion.op_Multiply(UVar19,UnityEngine_Vector3.forwardVector);
								fVar9 = data.casingEjectSpeed;
								fVar5 = UnityEngine_Random.Range(1.0 - data.casingEjectSpeedRandom, data.casingEjectSpeedRandom + 1.0);
								x = this.gunBody;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar1) {
									if (this.gunBody == null) goto LAB_026ca1f4;
									bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.gunBody);
									if (!bVar1) {
										if (this.gunBody == null) goto LAB_026ca1f4;
										UVar16 = UnityEngine_Rigidbody.get_velocity(this.gunBody);
										fVar10 = UVar16.z;
										fVar8 = UVar16.y;
										fStack_38 = UVar16.x;
									}
								}
								pUVar4 = UnityEngine_Component.get_transform(this);
								if (pUVar4 != null) {
									UVar16 = UnityEngine_Transform.get_forward(pUVar4);
									pUVar4 = UnityEngine_Component.get_transform(this);
									if (pUVar4 != null) {
										UVar17 = UnityEngine_Transform.get_up(pUVar4);
										UVar19 = UnityEngine_Quaternion.LookRotation(UVar16,UVar17);
										pUVar4 = UnityEngine_Component.get_transform(this);
										if (pUVar4 != null) {
											UVar16 = UnityEngine_Transform.get_up(pUVar4);
											fVar6 = UnityEngine_Random.Range(0.6,1.0);
											UVar17 = UnityEngine_Random.get_insideUnitSphere();
											if (this.ejectionPort != null) {
												fVar14 = data.casingEjectSpin;
												UVar18 = UnityEngine_Transform.get_position(this.ejectionPort);
												if (pWVar3 != null) {
													maxCount = pWVar3.maxOnGround;
													if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar2,UVar18,UVar19,maxCount,  Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
													fVar13 = pWVar3.airTime;
													fVar12 = pWVar3.vanishTime;
													pWVar2 = __this_00;
													if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
														pWVar2 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
													}
													fVar7 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar18,pWVar2);
													if (__this_00 != null) {
														fVar9 = fVar9 * fVar5;
														UVar18.y = UVar15.y * fVar9 * 0.35 + fVar8;
														startAngularVelocity.x = fVar14 * (UVar16.x * fVar6 + UVar17.x * 0.4) * 0.35;
														startAngularVelocity.y = fVar14 * (UVar16.y * fVar6 + UVar17.y * 0.4) * 0.35;
														startAngularVelocity.z = fVar14 * (UVar16.z * fVar6 + UVar17.z * 0.4) * 0.35;
														UVar18.z = UVar15.z * fVar9 * 0.35 + fVar10;
														UVar18.x = UVar15.x * fVar9 * 0.35 + fStack_38;
														Wardraft_Weapons_Casing.Launch(__this_00,UVar18,startAngularVelocity,fVar13,fVar12,fVar7, method_00);
														return;
													}
												}
											}
										}
									}
								}
							}
						}
		LAB_026ca1f4:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		LAB_026ca2b4:
		ThrowNullReferenceException();
	}

	private void Eject(GunData data, Casing prefab, Vector3 holderVelocity, float speedScale)
	{
		int maxCount;
		bool bVar1;
		Wardraft_Weapons_Casing_o *__this_00;
		Wardraft_Weapons_Casing_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_AmmoType_o *pWVar3;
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
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector2_o UVar19;
		UnityEngine_Vector3_o startAngularVelocity;
		float fStack_38;

		fVar8 = holderVelocity.z;
		fVar7 = holderVelocity.y;
		fStack_38 = holderVelocity.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(prefab,null);
		if (!bVar1) {
			pUVar2 = this.ejectionPort;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (data != null) {
					pWVar3 = data.ammo;
					UVar19 = UnityEngine_Random.get_insideUnitCircle();
					if (this.ejectionPort != null) {
						fVar9 = data.casingEjectSpread;
						UVar14 = UnityEngine_Transform.get_rotation(this.ejectionPort);
						fVar6 = UVar14.w;
						fVar11 = UVar14.z;
						fVar5 = UVar14.y;
						fVar4 = UVar14.x;
						UVar15.x = UVar19.x * fVar9 * 0.017453292;
						UVar15.y = UVar19.y * fVar9 * 0.017453292;
						UVar15.z = 0.0;
						UVar14 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar15);
						fVar10 = UVar14.w;
						fVar12 = UVar14.z;
						fVar13 = UVar14.y;
						fVar9 = UVar14.x;
						UVar14.y = (fVar11 * fVar9 + fVar6 * fVar13 + fVar5 * fVar10) - fVar4 * fVar12;
						UVar14.x = (fVar5 * fVar12 + fVar6 * fVar9 + fVar4 * fVar10) - fVar11 * fVar13;
						UVar14.w = ((fVar6 * fVar10 - fVar4 * fVar9) - fVar5 * fVar13) - fVar11 * fVar12;
						UVar14.z = (fVar4 * fVar13 + fVar6 * fVar12 + fVar11 * fVar10) - fVar5 * fVar9;
						UVar15 = UnityEngine_Quaternion.op_Multiply(UVar14,UnityEngine_Vector3.forwardVector);
						fVar9 = data.casingEjectSpeed;
						fVar4 = UnityEngine_Random.Range(1.0 - data.casingEjectSpeedRandom,data.casingEjectSpeedRandom + 1.0);
						x = this.gunBody;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							if (this.gunBody == null) goto LAB_026ca1f4;
							bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.gunBody);
							if (!bVar1) {
								if (this.gunBody == null) goto LAB_026ca1f4;
								UVar16 = UnityEngine_Rigidbody.get_velocity(this.gunBody);
								fVar8 = UVar16.z;
								fVar7 = UVar16.y;
								fStack_38 = UVar16.x;
							}
						}
						pUVar2 = UnityEngine_Component.get_transform(this);
						if (pUVar2 != null) {
							UVar16 = UnityEngine_Transform.get_forward(pUVar2);
							pUVar2 = UnityEngine_Component.get_transform(this);
							if (pUVar2 != null) {
								UVar17 = UnityEngine_Transform.get_up(pUVar2);
								UVar14 = UnityEngine_Quaternion.LookRotation(UVar16,UVar17);
								pUVar2 = UnityEngine_Component.get_transform(this);
								if (pUVar2 != null) {
									UVar16 = UnityEngine_Transform.get_up(pUVar2);
									fVar5 = UnityEngine_Random.Range(0.6,1.0);
									UVar17 = UnityEngine_Random.get_insideUnitSphere();
									if (this.ejectionPort != null) {
										fVar13 = data.casingEjectSpin;
										UVar18 = UnityEngine_Transform.get_position(this.ejectionPort);
										if (pWVar3 != null) {
											maxCount = pWVar3.maxOnGround;
											if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(prefab,UVar18,UVar14,maxCount,  Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
											fVar12 = pWVar3.airTime;
											fVar11 = pWVar3.vanishTime;
											method_00 = __this_00;
											if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
												method_00 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
											}
											fVar6 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar18,method_00);
											if (__this_00 != null) {
												fVar9 = fVar9 * fVar4;
												UVar18.y = UVar15.y * fVar9 * speedScale + fVar7;
												startAngularVelocity.x = fVar13 * (UVar16.x * fVar5 + UVar17.x * 0.4) * speedScale;
												startAngularVelocity.y = fVar13 * (UVar16.y * fVar5 + UVar17.y * 0.4) * speedScale;
												startAngularVelocity.z = fVar13 * (UVar16.z * fVar5 + UVar17.z * 0.4) * speedScale;
												UVar18.z = UVar15.z * fVar9 * speedScale + fVar8;
												UVar18.x = UVar15.x * fVar9 * speedScale + fStack_38;
												Wardraft_Weapons_Casing.Launch(__this_00,UVar18,startAngularVelocity,fVar12,fVar11,fVar6,method_01);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
		LAB_026ca1f4:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static float FloorBelow(Vector3 from)
	{
		bool bVar1;
		int iVar2;
		uint layer2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Weapons_CasingEjector.floorMask == -1) {
			iVar2 = UnityEngine_LayerMask.NameToLayer("Debris");
			if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
			}
			if (iVar2 < 0) {
				Wardraft_Weapons_CasingEjector.floorMask = -5;
			}
			else {
				layer2 = 0;
				Wardraft_Weapons_CasingEjector.floorMask = 0;
				do {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar2,layer2);
					if (!bVar1) {
						if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_CasingEjector.floorMask = Wardraft_Weapons_CasingEjector.floorMask | 1 << (ulong)(layer2 & 0x1f);
					}
					layer2 = layer2 + 1;
				} while (layer2 != 0x20);
			}
		}
		UVar4 = UnityEngine_Vector3.downVector;
		if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Weapons_CasingEjector.floorMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		bVar1 = UnityEngine_Physics.Raycast(from,UVar4,&UStack_90,3.0,iVar2,1);
		if (bVar1) {
			UVar4 = UnityEngine_RaycastHit.get_point(&UStack_90);
			fVar3 = UVar4.y + 0.02;
		}
		else {
			fVar3 = -INFINITY;
		}
		return fVar3;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Weapons_CasingEjector.floorMask = -1;
		return;
	}
}

