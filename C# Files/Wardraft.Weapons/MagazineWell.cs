// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class MagazineWell : MonoBehaviour // TypeDefIndex: 125
{
	// Fields
	[Tooltip("Where an inserted magazine sits (its pivot/rotation match this transform).")]
	[SerializeField]
	private Transform socket; // 0x20
	[Tooltip("Only mags of this type fit (e.g. pistol mags don't fit the TEC-9).")]
	[SerializeField]
	private MagazineType acceptedType; // 0x28
	[SerializeField]
	[Tooltip("How close (meters) a held mag must get to the mag well to load. Any angle works.")]
	private float insertDistance; // 0x30
	[Tooltip("How long the mag takes to slide into place, in seconds.")]
	[SerializeField]
	private float seatDuration; // 0x34
	[SerializeField]
	private float ejectSpeed; // 0x38
	[Tooltip("After ejecting, wait this long before another mag can be loaded.")]
	[SerializeField]
	private float reinsertCooldown; // 0x3C
	[Range(0, 1)]
	[SerializeField]
	private float insertHapticStrength; // 0x40
	[SerializeField]
	[Tooltip("How close (meters) a held mag must get to the inserted mag to knock it out.")]
	[Header("Quick swap")]
	private float quickSwapTouchDistance; // 0x44
	[SerializeField]
	[Range(0, 1)]
	private float quickSwapHapticStrength; // 0x48
	[Tooltip("The mag hooks its front lug into the well first, then rocks back into place (and rocks forward out).")]
	[SerializeField]
	[Header("AK-style rock-in (optional)")]
	private bool rockIn; // 0x4C
	[Tooltip("The front lug / hinge point, in the Socket's local space.")]
	[SerializeField]
	private Vector3 rockPivot; // 0x50
	[SerializeField]
	[Tooltip("How far the mag is tilted forward (bottom toward the muzzle) when it hooks in, in degrees.")]
	private float rockAngle; // 0x5C
	[CompilerGenerated]
	private float <CurrentRockAngle>k__BackingField; // 0x60
	[CompilerGenerated]
	private Magazine <Current>k__BackingField; // 0x68
	[CompilerGenerated]
	private Action<Magazine> Inserted; // 0x70
	[CompilerGenerated]
	private Action<Magazine> Ejected; // 0x78
	[CompilerGenerated]
	private Action<Magazine> Seated; // 0x80
	private Grabbable gun; // 0x88
	private float nextInsertTime; // 0x90
	private float seatTimer; // 0x94
	private Vector3 seatStartPosition; // 0x98
	private Quaternion seatStartRotation; // 0xA4
	private BoxCollider seatedCollider; // 0xB8
	private ItemMassPart seatedMass; // 0xC0

	// Properties
	public bool RockIn { get; }
	public float SeatProgress { get; }
	public float SeatDuration { get; }
	private float SeatTime { get; }
	public float CurrentRockAngle { get; set; }
	public Magazine Current { get; set; }
	public Transform Socket { get; }
	public MagazineType AcceptedType { get; }

	// Methods

	public bool get_RockIn()
	{
		return this.rockIn;
	}

	public float get_SeatProgress()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Magazine_o *x;
		float fVar2;
		float fVar3;

		x = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		fVar2 = 0.0;
		if (!bVar1) {
			fVar2 = 1.0;
			if (0.0 <= this.seatTimer) {
				fVar3 = this.seatDuration;
				if (this.seatDuration <= 0.001) {
					fVar3 = 0.001;
				}
				fVar3 = this.seatTimer / fVar3;
				fVar2 = 0.0;
				if (0.0 <= fVar3) {
					fVar2 = fVar3;
				}
			}
		}
		return fVar2;
	}

	public float get_SeatDuration()
	{
		return this.seatDuration;
	}

	private float get_SeatTime()
	{
		return this.seatDuration;
	}

	[CompilerGenerated]
	public float get_CurrentRockAngle()
	{
		return this._CurrentRockAngle_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CurrentRockAngle(float value)
	{
		this._CurrentRockAngle_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Magazine get_Current()
	{
		return this._Current_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Current(Magazine value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Magazine_o **ppWVar4;

		ppWVar4 = &this._Current_k__BackingField;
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

	public Transform get_Socket()
	{
		return this.socket;
	}

	public MagazineType get_AcceptedType()
	{
		return this.acceptedType;
	}

	[CompilerGenerated]
	public void add_Inserted(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *a;

		a = this.Inserted;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Inserted,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Inserted(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *source;

		source = this.Inserted;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Inserted,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_Ejected(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *a;

		a = this.Ejected;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Ejected,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Ejected(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *source;

		source = this.Ejected;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Ejected,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_Seated(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *a;

		a = this.Seated;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Seated,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Seated(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *source;

		source = this.Seated;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Seated,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
		ppWVar5 = &this.gun;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Update()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Weapons_Magazine_o *__this_00;
		VirtualInvokeData *pVVar7;
		UnityEngine_Transform_o *pUVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Magazine__c *pSVar10;
		UnityEngine_Quaternion_StaticFields *pUVar11;
		System_Action_Magazine__o *pSVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Weapons_Magazine_o *pWVar15;
		Wardraft_Interaction_Grabbable_o *pWVar16;
		UnityEngine_Object_o *pUVar17;
		System_Collections_Generic_List_Magazine__o *pSVar18;
		int iVar19;
		UnityEngine_Object_o *pUVar20;
		UnityEngine_Object_c *pUVar21;
		UnityEngine_Object_o *y;
		Wardraft_Interaction_HandGrabber_o *pWVar22;
		UnityEngine_BoxCollider_o *to;
		Wardraft_Weapons_MagazineWell_o *x;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Quaternion_o UVar32;

		pWVar15 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar15,null);
		if (bVar5) {
			Wardraft_Weapons_MagazineWell.AnimateSeating(this,method_00);
			if (0.0 <= this.seatTimer) {
				return;
			}
			pWVar16 = this.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar16,null);
			if (bVar5) {
				return;
			}
			if (this.gun != null) {
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
				if (!bVar5) {
					return;
				}
				if (this._Current_k__BackingField != null) {
					pUVar17 = this._Current_k__BackingField._Shape_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
					if (bVar5) {
						return;
					}
					if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar18 = Wardraft_Weapons_Magazine.all;
					if (pSVar18 != null) {
						iVar19 = 0;
						do {
							pSVar10 = pSVar18.klass;
							uVar3._0_1_ = (pSVar10._2).rank;
							uVar3._1_1_ = (pSVar10._2).minimumAlignment;
							uVar13 = (ulong)uVar3;
							if (uVar13 != 0) {
								piVar14 = &((pSVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo) {
										pVVar7 = &(pSVar10.vtable)._0_Equals + *piVar14;
										goto LAB_027d0044;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar18, System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo,0);
		LAB_027d0044:
							iVar6 = (*pVVar7.methodPtr)(pSVar18,pVVar7.method);
							if (iVar6 <= iVar19) {
								return;
							}
							pSVar10 = pSVar18.klass;
							uVar4._0_1_ = (pSVar10._2).rank;
							uVar4._1_1_ = (pSVar10._2).minimumAlignment;
							uVar13 = (ulong)uVar4;
							if (uVar13 != 0) {
								piVar14 = &((pSVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo) {
										pVVar7 = &(pSVar10.vtable)._0_Equals + *piVar14;
										goto LAB_027d00a4;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar18, System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo,0);
		LAB_027d00a4:
							pUVar17 = (*pVVar7.methodPtr)(pSVar18,iVar19,pVVar7.method);
							pWVar15 = this._Current_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar5 = UnityEngine_Object.op_Equality(pUVar17,pWVar15);
							if (!bVar5) {
								if (pUVar17 == null) break;
								pUVar20 = pUVar17[2].m_CachedPtr;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (!bVar5) {
									pUVar20 = pUVar17[1].monitor;
									y = this.acceptedType;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Inequality(pUVar20,y);
									if (!bVar5) {
										pUVar21 = pUVar17[3].klass;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar5 = UnityEngine_Object.op_Equality(pUVar21,null);
										if (!bVar5) {
											if (pUVar17[2].monitor == null) break;
											bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(pUVar17[2].monitor);
											if (bVar5) {
												if ((pUVar17[2].monitor == (void *)0x0) || (this.gun == null)) break;
												pUVar20 = *(UnityEngine_Object_o **)((long)pUVar17[2].monitor + 0x50);
												pWVar22 = this.gun._Holder_k__BackingField;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar9 = 0x0;
												bVar5 = UnityEngine_Object.op_Equality(pUVar20,pWVar22);
												if (!bVar5) {
													if (this._Current_k__BackingField == null) break;
													pUVar21 = pUVar17[3].klass;
													to = this._Current_k__BackingField._Shape_k__BackingField;
													fVar23 = Wardraft_Weapons_MagazineWell.SampleGap(pUVar21,to,pMVar9);
													fVar24 = Wardraft_Weapons_MagazineWell.SampleGap(to,pUVar21,pMVar9);
													if (fVar24 <= fVar23) {
														fVar23 = fVar24;
													}
													if (fVar23 <= this.quickSwapTouchDistance) goto LAB_027d01fc;
												}
											}
										}
									}
								}
							}
							iVar19 = iVar19 + 1;
						} while( true );
					}
				}
			}
			goto LAB_027d0258;
		}
		fVar23 = UnityEngine_Time.get_time();
		if (fVar23 < this.nextInsertTime) {
			return;
		}
		pWVar16 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
		if (bVar5) {
			pWVar16 = this.gun;
			if (pWVar16 == null) goto LAB_027cfa90;
			if (pWVar16._HeldElsewhere_k__BackingField != false) {
				return;
			}
		}
		else {
			pWVar16 = this.gun;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
		if (bVar5) {
			if (this.gun == null) goto LAB_027cfa90;
			if (this.gun._IsStowed_k__BackingField != false) {
				return;
			}
		}
		fVar23 = this.insertDistance;
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar18 = Wardraft_Weapons_Magazine.all;
		if (pSVar18 != null) {
			pWVar15 = 0x0;
			iVar19 = 0;
			do {
				pSVar10 = pSVar18.klass;
				uVar1._0_1_ = (pSVar10._2).rank;
				uVar1._1_1_ = (pSVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo) {
							pVVar7 = &(pSVar10.vtable)._0_Equals + *piVar14;
							goto LAB_027cf880;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar18, System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo,0);
		LAB_027cf880:
				iVar6 = (*pVVar7.methodPtr)(pSVar18,pVVar7.method);
				if (iVar6 <= iVar19) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar15,null);
					if (!bVar5) {
						return;
					}
					if ((pWVar15 != null) && (pWVar15._Grabbable_k__BackingField != null)) {
						pWVar22 = pWVar15._Grabbable_k__BackingField._Holder_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pWVar22,null);
						if (bVar5) {
							if (pWVar22 == null) goto LAB_027d039c;
							Wardraft_Interaction_HandGrabber.Haptic(pWVar22,this.insertHapticStrength,0.05);
						}
						if (pWVar15._Grabbable_k__BackingField != null) {
							pMVar9 = 0x1;
							Wardraft_Interaction_Grabbable.AttachTo(pWVar15._Grabbable_k__BackingField,this.socket,true);
							pWVar15._InsertedInto_k__BackingField = this;
							func_0x026009b8(&pWVar15._InsertedInto_k__BackingField,this);
							this._Current_k__BackingField = pWVar15;
							func_0x026009b8(&this._Current_k__BackingField,pWVar15);
							Wardraft_Weapons_MagazineWell.ShowSeatedCollider(this,pWVar15,pMVar9);
							pUVar8 = UnityEngine_Component.get_transform(pWVar15);
							if (pUVar8 != null) {
								UVar31 = UnityEngine_Transform.get_localPosition(pUVar8);
								(this.seatStartPosition).x = UVar31.x;
								(this.seatStartPosition).y = UVar31.y;
								(this.seatStartPosition).z = UVar31.z;
								pUVar8 = UnityEngine_Component.get_transform(pWVar15);
								if (pUVar8 != null) {
									UVar32 = UnityEngine_Transform.get_localRotation(pUVar8);
									pSVar12 = this.Inserted;
									(this.seatStartRotation).x = UVar32.x;
									(this.seatStartRotation).y = UVar32.y;
									(this.seatStartRotation).z = UVar32.z;
									(this.seatStartRotation).w = UVar32.w;
									this.seatTimer = 0.0;
									if (pSVar12 == null) {
										return;
									}
									(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,pWVar15,pSVar12.method);
									return;
								}
							}
						}
					}
		LAB_027d039c:
					ThrowNullReferenceException();
				}
				pSVar10 = pSVar18.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar2;
				if (uVar13 != 0) {
					piVar14 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo) {
							pVVar7 = &(pSVar10.vtable)._0_Equals + *piVar14;
							goto LAB_027cf8e0;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar18,System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo,0);
		LAB_027cf8e0:
				__this_00 = (*pVVar7.methodPtr)(pSVar18,iVar19,pVVar7.method);
				if (__this_00 == null) break;
				x = __this_00._InsertedInto_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar5) {
					if (__this_00._Grabbable_k__BackingField == null) break;
					bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00._Grabbable_k__BackingField);
					if (bVar5) {
						pUVar17 = __this_00.type;
						pUVar20 = this.acceptedType;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar17,pUVar20);
						if (!bVar5) {
							pUVar8 = UnityEngine_Component.get_transform(__this_00);
							if (pUVar8 == null) break;
							UVar31 = UnityEngine_Transform.get_position(pUVar8);
							if (this.socket == null) break;
							UVar30 = UnityEngine_Transform.get_position(this.socket);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar24 = UVar31.x - UVar30.x;
							fVar27 = UVar31.y - UVar30.y;
							fVar25 = UVar31.z - UVar30.z;
							fVar24 = SQRT(fVar25 * fVar25 + fVar24 * fVar24 + fVar27 * fVar27);
							if (fVar24 <= fVar23) {
								pWVar15 = __this_00;
								fVar23 = fVar24;
							}
						}
					}
				}
				iVar19 = iVar19 + 1;
			} while( true );
		}
		LAB_027cfa90:
		ThrowNullReferenceException();
		LAB_027d01fc:
		if ((pUVar17[2].monitor == (void *)0x0) || (pWVar22 = *(Wardraft_Interaction_HandGrabber_o **)((long)pUVar17[2].monitor + 0x50), pWVar22 == null)) {
		LAB_027d0258:
			ThrowNullReferenceException();
		}
		Wardraft_Interaction_HandGrabber.Haptic(pWVar22,this.quickSwapHapticStrength,0.04);
		if ((this.gun == null) || (pWVar22 = this.gun._Holder_k__BackingField, pWVar22 == null)) goto LAB_027d0258;
		fVar23 = (pWVar22._Velocity_k__BackingField).x;
		fVar24 = (pWVar22._Velocity_k__BackingField).y;
		fVar27 = (pWVar22._Velocity_k__BackingField).z;
		pWVar15 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pWVar15,null);
		if (bVar5) {
			return;
		}
		pWVar15 = this._Current_k__BackingField;
		this._Current_k__BackingField = 0x0;
		func_0x026009b8(&this._Current_k__BackingField,0);
		Wardraft_Weapons_MagazineWell.HideSeatedCollider(this,method_01);
		this.seatTimer = -1.0;
		fVar25 = UnityEngine_Time.get_time();
		this.nextInsertTime = fVar25 + this.reinsertCooldown;
		if (pWVar15 == null) goto LAB_027d0808;
		pWVar15._InsertedInto_k__BackingField = 0x0;
		func_0x026009b8(&pWVar15._InsertedInto_k__BackingField,0);
		if (this.rockIn == false) {
			pUVar8 = UnityEngine_Component.get_transform(pWVar15);
			if (pUVar8 == null) goto LAB_027d0808;
			UnityEngine_Transform.set_localPosition(pUVar8,UnityEngine_Vector3.zeroVector);
			pUVar8 = UnityEngine_Component.get_transform(pWVar15);
			if (pUVar8 == null) goto LAB_027d0808;
			pUVar11 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar28 = (pUVar11.identityQuaternion).z;
			fVar29 = (pUVar11.identityQuaternion).w;
			fVar25 = (pUVar11.identityQuaternion).x;
			fVar26 = (pUVar11.identityQuaternion).y;
		}
		else {
			Wardraft_Weapons_MagazineWell.RockPose(this,this.rockAngle,&stack0xffffffffffffffa0, &stack0xffffffffffffff90,in_x3);
			pUVar8 = UnityEngine_Component.get_transform(pWVar15);
			if (pUVar8 == null) goto LAB_027d0808;
			UnityEngine_Transform.set_localPosition(pUVar8,(UnityEngine_Vector3_o)ZEXT812(0));
			pUVar8 = UnityEngine_Component.get_transform(pWVar15);
			if (pUVar8 == null) goto LAB_027d0808;
			fVar28 = 0.0;
			fVar29 = 0.0;
			fVar25 = 0.0;
			fVar26 = 0.0;
		}
		UVar32.y = fVar26;
		UVar32.x = fVar25;
		UVar32.w = fVar29;
		UVar32.z = fVar28;
		UnityEngine_Transform.set_localRotation(pUVar8,UVar32);
		pWVar16 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
		pUVar8 = 0x0;
		if (bVar5) {
			if (this.gun == null) goto LAB_027d0808;
			pWVar22 = this.gun._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar22,null);
			pUVar8 = 0x0;
			if (bVar5) {
				if ((this.gun == null) || (pWVar22 = this.gun._Holder_k__BackingField, pWVar22 == null)) goto LAB_027d0808;
				pUVar8 = UnityEngine_Component.get_transform(pWVar22);
			}
		}
		if (this.socket != null) {
			pWVar16 = pWVar15._Grabbable_k__BackingField;
			UVar31 = UnityEngine_Transform.get_up(this.socket);
			if (pWVar16 != null) {
				fVar25 = this.ejectSpeed;
				UVar30.z = fVar27 - UVar31.z * fVar25;
				UVar30.y = fVar24 - UVar31.y * fVar25;
				UVar30.x = fVar23 - UVar31.x * fVar25;
				Wardraft_Interaction_Grabbable.Detach(pWVar16,UVar30,pUVar8);
				pSVar12 = this.Ejected;
				if (pSVar12 == null) {
					return;
				}
				(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,pWVar15,pSVar12.method);
				return;
			}
		}
		LAB_027d0808:
		ThrowNullReferenceException();
	}

	public void InsertFromNetwork(Magazine mag)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		System_Action_Magazine__o *pSVar4;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		Wardraft_Weapons_Magazine_o *pWVar5;
		Wardraft_Weapons_MagazineWell_o *pWVar6;
		UnityEngine_Quaternion_o UVar7;
		UnityEngine_Vector3_o UVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(mag,null);
		if (!bVar1) {
			pWVar5 = this._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,mag);
			if (!bVar1) {
				pWVar5 = this._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar1) {
					pMVar3 = extraout_x1;
					Wardraft_Weapons_MagazineWell.Eject(this,UnityEngine_Vector3.zeroVector,pMVar3);
				}
				if (mag == null) {
		LAB_027d052c:
					ThrowNullReferenceException();
				}
				pWVar6 = mag._InsertedInto_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (bVar1) {
					pWVar6 = mag._InsertedInto_k__BackingField;
					pMVar3 = extraout_x1_01;
					if (pWVar6 == null) goto LAB_027d052c;
					Wardraft_Weapons_MagazineWell.Eject(pWVar6,UnityEngine_Vector3.zeroVector,pMVar3);
				}
				if ((mag != null) && (mag._Grabbable_k__BackingField != null)) {
					__this_00 = mag._Grabbable_k__BackingField._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar1) {
						if (__this_00 == null) goto LAB_027d039c;
						Wardraft_Interaction_HandGrabber.Haptic(__this_00,this.insertHapticStrength,0.05);
					}
					if (mag._Grabbable_k__BackingField != null) {
						pMVar3 = 0x1;
						Wardraft_Interaction_Grabbable.AttachTo(mag._Grabbable_k__BackingField,this.socket,true);
						mag._InsertedInto_k__BackingField = this;
						func_0x026009b8(&mag._InsertedInto_k__BackingField,this);
						this._Current_k__BackingField = mag;
						func_0x026009b8(&this._Current_k__BackingField,mag);
						Wardraft_Weapons_MagazineWell.ShowSeatedCollider(this,mag,pMVar3);
						pUVar2 = UnityEngine_Component.get_transform(mag);
						if (pUVar2 != null) {
							UVar8 = UnityEngine_Transform.get_localPosition(pUVar2);
							(this.seatStartPosition).x = UVar8.x;
							(this.seatStartPosition).y = UVar8.y;
							(this.seatStartPosition).z = UVar8.z;
							pUVar2 = UnityEngine_Component.get_transform(mag);
							if (pUVar2 != null) {
								UVar7 = UnityEngine_Transform.get_localRotation(pUVar2);
								pSVar4 = this.Inserted;
								(this.seatStartRotation).x = UVar7.x;
								(this.seatStartRotation).y = UVar7.y;
								(this.seatStartRotation).z = UVar7.z;
								(this.seatStartRotation).w = UVar7.w;
								this.seatTimer = 0.0;
								if (pSVar4 != null) {
									(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,mag,pSVar4.method);
									return;
								}
								return;
							}
						}
					}
				}
		LAB_027d039c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Insert(Magazine mag)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		System_Action_Magazine__o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		UnityEngine_Quaternion_o UVar4;
		UnityEngine_Vector3_o UVar5;

		if ((mag != null) && (mag._Grabbable_k__BackingField != null)) {
			__this_00 = mag._Grabbable_k__BackingField._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				if (__this_00 == null) goto LAB_027d039c;
				Wardraft_Interaction_HandGrabber.Haptic(__this_00,this.insertHapticStrength,0.05);
			}
			if (mag._Grabbable_k__BackingField != null) {
				method_00 = 0x1;
				Wardraft_Interaction_Grabbable.AttachTo(mag._Grabbable_k__BackingField,this.socket,true);
				mag._InsertedInto_k__BackingField = this;
				func_0x026009b8(&mag._InsertedInto_k__BackingField,this);
				this._Current_k__BackingField = mag;
				func_0x026009b8(&this._Current_k__BackingField,mag);
				Wardraft_Weapons_MagazineWell.ShowSeatedCollider(this,mag,method_00);
				pUVar2 = UnityEngine_Component.get_transform(mag);
				if (pUVar2 != null) {
					UVar5 = UnityEngine_Transform.get_localPosition(pUVar2);
					(this.seatStartPosition).x = UVar5.x;
					(this.seatStartPosition).y = UVar5.y;
					(this.seatStartPosition).z = UVar5.z;
					pUVar2 = UnityEngine_Component.get_transform(mag);
					if (pUVar2 != null) {
						UVar4 = UnityEngine_Transform.get_localRotation(pUVar2);
						pSVar3 = this.Inserted;
						(this.seatStartRotation).x = UVar4.x;
						(this.seatStartRotation).y = UVar4.y;
						(this.seatStartRotation).z = UVar4.z;
						(this.seatStartRotation).w = UVar4.w;
						this.seatTimer = 0.0;
						if (pSVar3 != null) {
							(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,mag,pSVar3.method);
							return;
						}
						return;
					}
				}
			}
		}
		LAB_027d039c:
		ThrowNullReferenceException();
	}

	private void AnimateSeating()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar3;
		System_Action_Magazine__o *pSVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar8;
		undefined8 uVar7;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o UStack_70;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_70.z = 0.0;
		UStack_70.w = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		fVar15 = this.seatTimer;
		if (fVar15 < 0.0) {
			return;
		}
		fVar5 = UnityEngine_Time.get_deltaTime();
		fVar15 = fVar15 + fVar5;
		this.seatTimer = fVar15;
		fVar5 = 1.0;
		if (0.0 < this.seatDuration) {
			fVar15 = fVar15 / this.seatDuration;
			fVar5 = 0.0;
			if ((0.0 <= fVar15) && (fVar5 = fVar15, 1.0 < fVar15)) {
				fVar5 = 1.0;
			}
		}
		if (this.rockIn == false) {
			if (this._Current_k__BackingField != null) {
				fVar5 = 1.0 - (1.0 - fVar5) * (1.0 - fVar5);
				pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
				uVar16 = (this.seatStartPosition).x;
				uVar17 = (this.seatStartPosition).y;
				fVar15 = (this.seatStartPosition).z;
				fVar9 = fVar5;
				if (fVar5 < 0.0) {
					fVar9 = 0.0;
				}
				if (pUVar2 != null) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar11 = (pUVar3.zeroVector).x;
					uVar13 = (pUVar3.zeroVector).y;
					value.x = (float)uVar16 + ((float)uVar11 - (float)uVar16) * fVar9;
					value.z = fVar15 + fVar9 * ((pUVar3.zeroVector).z - fVar15);
					value.y = (float)uVar17 + ((float)uVar13 - (float)uVar17) * fVar9;
					UnityEngine_Transform.set_localPosition(pUVar2,value);
					if (this._Current_k__BackingField != null) {
						pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
						UVar18 = this.seatStartRotation;
						UVar18 = UnityEngine_Quaternion.Slerp(UVar18,UnityEngine_Quaternion. identityQuaternion,fVar5);
						if (pUVar2 != null) {
							UnityEngine_Transform.set_localRotation(pUVar2,UVar18);
							if (fVar5 < 1.0) {
								return;
							}
							this.seatTimer = -1.0;
							return;
						}
					}
				}
			}
		}
		else {
			fVar15 = (fVar5 + -0.4) / 0.6;
			bVar1 = fVar15 < 0.0;
			if (1.0 < fVar15) {
				fVar15 = 1.0;
			}
			if (bVar1) {
				fVar15 = 0.0;
			}
			fVar9 = fVar5 / 0.4;
			bVar1 = fVar9 < 0.0;
			if (1.0 < fVar9) {
				fVar9 = 1.0;
			}
			fVar9 = 1.0 - fVar9;
			fVar15 = (1.0 - fVar15 * fVar15 * (3.0 - (fVar15 + fVar15))) * this.rockAngle;
			if (bVar1) {
				fVar9 = 1.0;
			}
			this._CurrentRockAngle_k__BackingField = fVar15;
			Wardraft_Weapons_MagazineWell.RockPose(this,fVar15,&UStack_60,&UStack_70,in_x3);
			if (this._Current_k__BackingField != null) {
				fVar9 = 1.0 - fVar9 * fVar9;
				pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
				uVar7 = UStack_60._0_8_;
				fVar15 = UStack_60.z;
				if (fVar9 < 1.0) {
					uVar6 = (this.seatStartPosition).x;
					uVar8 = (this.seatStartPosition).y;
					fVar10 = (this.seatStartPosition).z;
					fVar15 = fVar9;
					if (fVar9 < 0.0) {
						fVar15 = 0.0;
					}
					uVar7._0_4_ = (float)uVar6 + (UStack_60.x - (float)uVar6) * fVar15;
					uVar7._4_4_ = (float)uVar8 + (UStack_60.y - (float)uVar8) * fVar15;
					fVar15 = fVar10 + fVar15 * (UStack_60.z - fVar10);
				}
				if (pUVar2 != null) {
					value_00.z = fVar15;
					value_00.x = (float)uVar7;
					value_00.y = SUB84(uVar7,4);
					UnityEngine_Transform.set_localPosition(pUVar2,value_00);
					if (this._Current_k__BackingField != null) {
						pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
						fVar15 = UStack_70.x;
						fVar10 = UStack_70.y;
						fVar12 = UStack_70.z;
						fVar14 = UStack_70.w;
						if (fVar9 < 1.0) {
							UVar18.y = UStack_70.y;
							UVar18.x = UStack_70.x;
							UVar18.z = UStack_70.z;
							UVar18.w = UStack_70.w;
							UVar18 = UnityEngine_Quaternion.Slerp(this.seatStartRotation,UVar18,fVar9);
							fVar15 = UVar18.x;
							fVar10 = UVar18.y;
							fVar12 = UVar18.z;
							fVar14 = UVar18.w;
						}
						if (pUVar2 != null) {
							value_01.y = fVar10;
							value_01.x = fVar15;
							value_01.w = fVar14;
							value_01.z = fVar12;
							UnityEngine_Transform.set_localRotation(pUVar2,value_01);
							if (fVar5 < 1.0) {
								return;
							}
							this.seatTimer = -1.0;
							this._CurrentRockAngle_k__BackingField = 0.0;
							if (this._Current_k__BackingField != null) {
								pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
								if (pUVar2 != null) {
									UnityEngine_Transform.set_localPosition(pUVar2,UnityEngine_Vector3.zeroVector);
									if (this._Current_k__BackingField != null) {
										pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
										if (pUVar2 != null) {
											UnityEngine_Transform.set_localRotation(pUVar2,UnityEngine_Quaternion. identityQuaternion);
											pSVar4 = this.Seated;
											if (pSVar4 == null) {
												return;
											}
											(*(code *)pSVar4.invoke_impl) (pSVar4.method_code,this._Current_k__BackingField,pSVar4.method);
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
		ThrowNullReferenceException();
	}

	private void RockPose(float angle, out Vector3 position, out Quaternion rotation)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o rotation_00;

		rotation_00 = UnityEngine_Quaternion.AngleAxis(-angle,UnityEngine_Vector3.rightVector);
		rotation.x = rotation_00.x;
		rotation.y = rotation_00.y;
		rotation.z = rotation_00.z;
		rotation.w = rotation_00.w;
		fVar1 = (this.rockPivot).x;
		fVar2 = (this.rockPivot).y;
		fVar3 = (this.rockPivot).z;
		UVar4.x = -fVar1;
		UVar4.y = -fVar2;
		UVar4.z = -fVar3;
		UVar4 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar4);
		position.x = fVar1 + UVar4.x;
		position.y = fVar2 + UVar4.y;
		position.z = fVar3 + UVar4.z;
		return;
	}

	public void Eject(Vector3 inheritedVelocity)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		System_Action_Magazine__o *pSVar4;
		Wardraft_Weapons_Magazine_o *pWVar5;
		Wardraft_Interaction_Grabbable_o *pWVar6;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o velocity;
		UnityEngine_Quaternion_o value;
		UnityEngine_Quaternion_o UStack_70;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_70.z = 0.0;
		UStack_70.w = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		pWVar5 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return;
		}
		pWVar5 = this._Current_k__BackingField;
		this._Current_k__BackingField = 0x0;
		func_0x026009b8(&this._Current_k__BackingField,0);
		Wardraft_Weapons_MagazineWell.HideSeatedCollider(this,method_00);
		this.seatTimer = -1.0;
		fVar8 = UnityEngine_Time.get_time();
		this.nextInsertTime = fVar8 + this.reinsertCooldown;
		if (pWVar5 == null) goto LAB_027d0808;
		pWVar5._InsertedInto_k__BackingField = 0x0;
		func_0x026009b8(&pWVar5._InsertedInto_k__BackingField,0);
		if (this.rockIn == false) {
			pUVar2 = UnityEngine_Component.get_transform(pWVar5);
			if (pUVar2 == null) goto LAB_027d0808;
			UnityEngine_Transform.set_localPosition(pUVar2,UnityEngine_Vector3.zeroVector);
			pUVar2 = UnityEngine_Component.get_transform(pWVar5);
			if (pUVar2 == null) goto LAB_027d0808;
			pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar10 = (pUVar3.identityQuaternion).z;
			fVar11 = (pUVar3.identityQuaternion).w;
			fVar8 = (pUVar3.identityQuaternion).x;
			fVar9 = (pUVar3.identityQuaternion).y;
		}
		else {
			Wardraft_Weapons_MagazineWell.RockPose(this,this.rockAngle,&UStack_60,&UStack_70,in_x3);
			pUVar2 = UnityEngine_Component.get_transform(pWVar5);
			if (pUVar2 == null) goto LAB_027d0808;
			UVar12.z = UStack_60.z;
			UVar12.x = UStack_60.x;
			UVar12.y = UStack_60.y;
			UnityEngine_Transform.set_localPosition(pUVar2,UVar12);
			pUVar2 = UnityEngine_Component.get_transform(pWVar5);
			if (pUVar2 == null) goto LAB_027d0808;
			fVar8 = UStack_70.x;
			fVar9 = UStack_70.y;
			fVar10 = UStack_70.z;
			fVar11 = UStack_70.w;
		}
		value.y = fVar9;
		value.x = fVar8;
		value.w = fVar11;
		value.z = fVar10;
		UnityEngine_Transform.set_localRotation(pUVar2,value);
		pWVar6 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if (this.gun == null) goto LAB_027d0808;
			pWVar7 = this.gun._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
			pUVar2 = 0x0;
			if (bVar1) {
				if ((this.gun == null) || (pWVar7 = this.gun._Holder_k__BackingField, pWVar7 == null)) goto LAB_027d0808;
				pUVar2 = UnityEngine_Component.get_transform(pWVar7);
			}
		}
		if (this.socket != null) {
			pWVar6 = pWVar5._Grabbable_k__BackingField;
			UVar12 = UnityEngine_Transform.get_up(this.socket);
			if (pWVar6 != null) {
				fVar8 = this.ejectSpeed;
				velocity.z = inheritedVelocity.z - UVar12.z * fVar8;
				velocity.y = inheritedVelocity.y - UVar12.y * fVar8;
				velocity.x = inheritedVelocity.x - UVar12.x * fVar8;
				Wardraft_Interaction_Grabbable.Detach(pWVar6,velocity,pUVar2);
				pSVar4 = this.Ejected;
				if (pSVar4 == null) {
					return;
				}
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pWVar5,pSVar4.method);
				return;
			}
		}
		LAB_027d0808:
		ThrowNullReferenceException();
	}

	public void FinishSeating()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		Wardraft_Weapons_Magazine_o *x;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		x = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (0.0 <= this.seatTimer)) {
			this.seatTimer = -1.0;
			if (this._Current_k__BackingField != null) {
				pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
				if (pUVar2 != null) {
					UnityEngine_Transform.set_localPosition(pUVar2,UnityEngine_Vector3.zeroVector);
					if (this._Current_k__BackingField != null) {
						pUVar2 = UnityEngine_Component.get_transform(this._Current_k__BackingField);
						if (pUVar2 != null) {
							pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
							fStack_28 = (pUVar3.identityQuaternion).z;
							fStack_24 = (pUVar3.identityQuaternion).w;
							fStack_30 = (pUVar3.identityQuaternion).x;
							fStack_2c = (pUVar3.identityQuaternion).y;
							if (pcRam0000000005e1b358 == (code *)0x0) {
								pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b358)(pUVar2,&fStack_30);
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void ShowSeatedCollider(Magazine mag)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_BoxCollider_o *pUVar7;
		Wardraft_Interaction_ItemMassPart_o *pWVar8;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Rigidbody_o *__this_02;
		long lVar9;
		undefined8 *puVar10;
		Wardraft_Interaction_ItemLanding_o *__this_03;
		undefined8 uVar11;
		System_Object_array *pSVar12;
		System_String_o *name;
		MethodInfo *method_00;
		MethodInfo *pMVar13;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Collider__o *pSVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		UnityEngine_PhysicMaterial_o **ppUVar16;
		Wardraft_Interaction_Grabbable_o *pWVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_BoxCollider_o **ppUVar20;
		UnityEngine_Collider_array **array;
		UnityEngine_Collider_array *pUVar21;
		UnityEngine_Collider_o *__this_04;
		UnityEngine_PhysicMaterial_o *m;
		UnityEngine_Object_o *y;
		uint uVar22;
		float fVar23;
		float fVar24;
		undefined8 uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar37;
		UnityEngine_Vector3_o point;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_T__o *pSStack_b0;
		undefined8 uStack_a8;

		pWVar17 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar17,null);
		if (bVar2) {
			return;
		}
		pUVar18 = this.socket;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (bVar2) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(mag,null);
		if (bVar2) {
			return;
		}
		if (mag == null) goto LAB_027d0db0;
		pUVar19 = mag._Shape_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (bVar2) {
			return;
		}
		ppUVar20 = &this.seatedCollider;
		pUVar19 = *ppUVar20;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (bVar2) {
			pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar5,"SeatedMagazineCollider");
			if (pUVar5 == null) goto LAB_027d0db0;
			UnityEngine_GameObject.SetActive(pUVar5,false);
			if ((this.gun == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.gun), pUVar6 == null)) goto LAB_027d0db0;
			iVar4 = UnityEngine_GameObject.get_layer(pUVar6);
			if (iVar4 == 0) {
				iVar4 = 9;
			}
			else {
				if ((this.gun == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.gun), pUVar6 == null)) goto LAB_027d0db0;
				iVar4 = UnityEngine_GameObject.get_layer(pUVar6);
			}
			UnityEngine_GameObject.set_layer(pUVar5,iVar4);
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar5);
			if (pUVar18 == null) goto LAB_027d0db0;
			in_x3 = 0x0;
			UnityEngine_Transform.SetParent(pUVar18,this.socket,false);
			pUVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
			this.seatedCollider = pUVar7;
			func_0x026009b8(ppUVar20,pUVar7);
			pWVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<ItemMassPart>__);
			this.seatedMass = pWVar8;
			func_0x026009b8();
		}
		pUVar18 = UnityEngine_Component.get_transform(mag);
		if (mag._Shape_k__BackingField == null) {
		LAB_027d0db0:
			ThrowNullReferenceException();
		}
		__this_00 = UnityEngine_Component.get_transform(mag._Shape_k__BackingField);
		if (*ppUVar20 == null) goto LAB_027d0db0;
		__this_01 = UnityEngine_Component.get_transform(*ppUVar20);
		if (__this_01 == null) goto LAB_027d0db0;
		UnityEngine_Transform.set_localPosition(__this_01,UnityEngine_Vector3.zeroVector);
		UnityEngine_Transform.set_localRotation(__this_01,UnityEngine_Quaternion.identityQuaternion);
		UnityEngine_Transform.set_localScale(__this_01,UnityEngine_Vector3.oneVector);
		if (this.socket == null) goto LAB_027d0db0;
		UVar33 = UnityEngine_Transform.get_lossyScale(this.socket);
		if (__this_00 == null) goto LAB_027d0db0;
		UVar34 = UnityEngine_Transform.get_lossyScale(__this_00);
		if (mag._Shape_k__BackingField == null) goto LAB_027d0db0;
		UVar35 = UnityEngine_BoxCollider.get_center(mag._Shape_k__BackingField);
		UVar35 = UnityEngine_Transform.TransformPoint(__this_00,UVar35.x,UVar35.y,UVar35.z);
		if (pUVar18 == null) goto LAB_027d0db0;
		UVar36 = UnityEngine_Transform.get_position(pUVar18);
		UVar37 = UnityEngine_Transform.get_rotation(pUVar18);
		UVar37 = UnityEngine_Quaternion.Inverse(UVar37);
		point.y = UVar35.y - UVar36.y;
		point.x = UVar35.x - UVar36.x;
		point.z = UVar35.z - UVar36.z;
		UVar35 = UnityEngine_Quaternion.op_Multiply(UVar37,point);
		if (*ppUVar20 == null) goto LAB_027d0db0;
		UVar36.z = UVar35.z / UVar33.z;
		UVar36.y = UVar35.y / UVar33.y;
		UVar36.x = UVar35.x / UVar33.x;
		UnityEngine_BoxCollider.set_center(*ppUVar20,UVar36);
		if (mag._Shape_k__BackingField == null) goto LAB_027d0db0;
		UVar35 = UnityEngine_BoxCollider.get_size(mag._Shape_k__BackingField);
		if (*ppUVar20 == null) goto LAB_027d0db0;
		value.z = ABS((UVar34.z * UVar35.z) / UVar33.z);
		value.y = ABS((UVar34.y * UVar35.y) / UVar33.y);
		value.x = ABS((UVar34.x * UVar35.x) / UVar33.x);
		UnityEngine_BoxCollider.set_size(*ppUVar20,value);
		pWVar8 = this.seatedMass;
		pWVar17 = mag._Grabbable_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar17,null);
		fVar26 = 0.3;
		if (bVar3) {
			if (mag._Grabbable_k__BackingField == null) goto LAB_027d0db0;
			pUVar19 = mag._Grabbable_k__BackingField.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar3) {
				if ((mag._Grabbable_k__BackingField == null) || (__this_02 = mag._Grabbable_k__BackingField.body, __this_02 == null)) goto LAB_027d0db0;
				fVar26 = UnityEngine_Rigidbody.get_mass(__this_02);
			}
		}
		if (pWVar8 == null) goto LAB_027d0db0;
		pWVar8.fixedMass = fVar26;
		if ((*ppUVar20 == null) || (pUVar5 = UnityEngine_Component.get_gameObject(*ppUVar20), pUVar5 == null)) goto LAB_027d0db0;
		UnityEngine_GameObject.SetActive(pUVar5,true);
		if (bVar2) {
			pWVar17 = this.gun;
			if (pWVar17 == null) goto LAB_027d0db0;
			pUVar19 = *ppUVar20;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar19,null);
			if (bVar2) {
				return;
			}
			array = &pWVar17.colliders;
			iVar4 = System_Array.IndexOf<object>(*array,pUVar19, Method_System_Array_IndexOf<Collider>__);
			if (-1 < iVar4) {
				return;
			}
			if (*array == null) {
		LAB_028686e4:
				ThrowNullReferenceException();
			}
			System_Array.Resize<object>((System_Object_array **)array,(int)(*array).Length + 1, Method_System_Array_Resize<Collider>__);
			pUVar21 = *array;
			if (pUVar21 == null) goto LAB_028686e4;
			puVar10 = (undefined8 *) ((long)pUVar21.m_Items + ((long)((pUVar21.Length << 0x20) + -0x100000000) >> 0x1d));
			*puVar10 = pUVar19;
			func_0x026009b8(puVar10,pUVar19);
			if (pUVar19 == null) goto LAB_028686e4;
			UnityEngine_Collider.set_enabled(pUVar19,pWVar17.collidersOn);
			__this_03 =  UnityEngine_Component.GetComponent<object>(pWVar17,  Method_UnityEngine_Component_GetComponent<ItemLanding>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_03,null);
			if (!bVar2) {
				return;
			}
			if (__this_03 == null) goto LAB_028686e4;
			pSVar14 = __this_03.colliders;
			if (pSVar14 == null) {
		LAB_0286891c:
				ThrowNullReferenceException();
			}
			iVar4 = pSVar14._size;
			pSVar14._size = 0;
			pSVar14._version = pSVar14._version + 1;
			if (0 < iVar4) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar14._items,0,iVar4);
			}
			pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(__this_03,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if (pSVar12 == null) goto LAB_0286891c;
			uVar1 = (uint)pSVar12.Length;
			if (0 < (int)uVar1) {
				uVar22 = 0;
				do {
					__this_04 = pSVar12[(int)uVar22];
					if (__this_04 == null) goto LAB_0286891c;
					bVar2 = UnityEngine_Collider.get_isTrigger(__this_04);
					if (!bVar2) {
						pUVar19 =  UnityEngine_Component.GetComponentInParent<object>(__this_04,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
						y = __this_03.body;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar19,y);
						pMVar13 = Method_System_Collections_Generic_List<Collider>_Add__;
						if (bVar2) {
							pSVar14 = __this_03.colliders;
							if (pSVar14 == null) goto LAB_0286891c;
							pUVar21 = pSVar14._items;
							pSVar14._version = pSVar14._version + 1;
							if (pUVar21 == null) goto LAB_0286891c;
							uVar1 = pSVar14._size;
							if (uVar1 < (uint)pUVar21.Length) {
								pSVar14._size = uVar1 + 1;
								pUVar21[(int)uVar1] = __this_04;
								func_0x026009b8(pUVar21.m_Items + (int)uVar1,__this_04);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar14, __this_04, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar12.Length;
					uVar22 = uVar22 + 1;
				} while ((int)uVar22 < (int)uVar1);
			}
			ppUVar16 = &__this_03.current;
			pUVar19 = *ppUVar16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar13 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar2) {
				m = *ppUVar16;
			}
			else {
				m = Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)bVar2);
			}
			__this_03.current = 0x0;
			func_0x026009b8(ppUVar16,0);
			Wardraft_Interaction_ItemLanding.SetMaterial(__this_03,m,pMVar13);
		}
		else {
			pWVar17 = this.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar17,null);
			__this_03 = 0x0;
			if (bVar2) {
				if (this.gun == null) goto LAB_027d1138;
				__this_03 =  UnityEngine_Component.GetComponent<object>(this.gun,  Method_UnityEngine_Component_GetComponent<ItemLanding>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_03,null);
			if (!bVar2) {
				return;
			}
			if (__this_03 == null) {
		LAB_027d1138:
				ThrowNullReferenceException();
			}
		}
		pSStack_b0 = 0x0;
		uStack_a8._0_4_ = 0;
		uStack_a8._4_4_ = 0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		pUVar19 = __this_03.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (!bVar2) {
			if (__this_03.colliders == null) {
		LAB_0286df48:
				ThrowNullReferenceException();
			}
			pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar27 = (pUVar15.zeroVector).y;
			fVar31 = (pUVar15.zeroVector).z;
			fVar28 = (pUVar15.zeroVector).x;
			uVar11._0_4_ = (pUVar15.zeroVector).x;
			uVar11._4_4_ = (pUVar15.zeroVector).y;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,__this_03.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
			fVar26 = 0.0;
			uStack_a8._0_4_ = SStack_e0._index;
			uStack_a8._4_4_ = SStack_e0._version;
			pSStack_b0 = SStack_e0._list;
			fVar30 = 0.0;
			fVar29 = fVar31;
		LAB_0286dcd0:
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pSStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
			fVar32 = (float)((ulong)uVar11 >> 0x20);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(SStack_e0._current,null);
				if (!bVar2) {
					pUVar5 = UnityEngine_Component.get_gameObject(SStack_e0._current);
					bVar2 = UnityEngine_GameObject.get_activeInHierarchy(pUVar5);
					if ((bVar2) && (bVar2 = Wardraft_Interaction_ItemLanding.Measure(SStack_e0._current,&UStack_c0,&fStack_c4, in_x3), bVar2)) {
						pUVar18 = UnityEngine_Component.get_transform(__this_03.body);
						UVar33.z = UStack_c0.z;
						UVar33.x = UStack_c0.x;
						UVar33.y = UStack_c0.y;
						UVar33 = UnityEngine_Transform.InverseTransformPoint(pUVar18,UVar33);
						pUVar19 =  UnityEngine_Component.GetComponent<object>(SStack_e0._current,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar19,null);
						fVar24 = fStack_c4;
						if (bVar2) {
							fVar23 = *(float *)((long)&pUVar19[1].monitor + 4);
							if (0.0 < fVar23) {
								fVar30 = fVar30 + fVar23;
								fVar28 = fVar28 + UVar33.x * fVar23;
								fVar27 = fVar27 + UVar33.y * fVar23;
								fVar29 = fVar29 + UVar33.z * fVar23;
								goto LAB_0286dcd0;
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar19,null);
						if (bVar2) {
							fVar23 = *(float *)&pUVar19[1].monitor;
						}
						else {
							name = UnityEngine_Object.get_name(SStack_e0._current);
							fVar23 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
						}
						fVar24 = fVar24 * fVar23;
						fVar26 = fVar26 + fVar24;
						uVar11 = CONCAT44(fVar32 + UVar33.y * fVar24,(float)uVar11 + UVar33.x * fVar24);
						fVar31 = fVar31 + UVar33.z * fVar24;
					}
				}
				goto LAB_0286dcd0;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&pSStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
			if ((0.0 < fVar26) || (0.0 < fVar30)) {
				if (__this_03.body == null) goto LAB_0286df48;
				fVar24 = UnityEngine_Rigidbody.get_mass(__this_03.body);
				if (fVar26 <= 0.0) {
					fVar23 = 0.0;
					pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar25._0_4_ = (pUVar15.zeroVector).x;
					uVar25._4_4_ = (pUVar15.zeroVector).y;
					fVar26 = (pUVar15.zeroVector).z;
				}
				else {
					fVar23 = fVar24 - fVar30;
					if (fVar24 - fVar30 <= 0.0) {
						fVar23 = 0.0;
					}
					uVar25 = CONCAT44((fVar32 / fVar26) * fVar23,((float)uVar11 / fVar26) * fVar23);
					fVar26 = (fVar31 / fVar26) * fVar23;
				}
				fVar30 = fVar30 + fVar23;
				if (0.0 < fVar30) {
					if (__this_03.body == null) goto LAB_0286df48;
					UVar34.z = (fVar29 + fVar26) / fVar30;
					UVar34.y = (fVar27 + (float)((ulong)uVar25 >> 0x20)) / fVar30;
					UVar34.x = (fVar28 + (float)uVar25) / fVar30;
					UnityEngine_Rigidbody.set_centerOfMass(__this_03.body,UVar34);
				}
			}
		}
		return;
	}

	private void HideSeatedCollider()
	{
		Il2CppObject *x;
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		System_String_o *name;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Object_o *pUVar4;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *pUVar5;
		float fVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar16;
		undefined8 uVar15;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		pUVar4 = this.seatedCollider;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if ((this.seatedCollider == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.seatedCollider), pUVar2 == null)) {
		LAB_027d0f24:
			ThrowNullReferenceException();
		}
		bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
		if (!bVar1) {
			return;
		}
		if ((this.seatedCollider == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.seatedCollider), pUVar2 == null)) goto LAB_027d0f24;
		UnityEngine_GameObject.SetActive(pUVar2,false);
		x_00 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		pUVar4 = 0x0;
		if (bVar1) {
			if (this.gun == null) goto LAB_027d1138;
			pUVar4 =  UnityEngine_Component.GetComponent<object>(this.gun,  Method_UnityEngine_Component_GetComponent<ItemLanding>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		if (pUVar4 == null) {
		LAB_027d1138:
			ThrowNullReferenceException();
		}
		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		pUVar5 = pUVar4[1].monitor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (!bVar1) {
			if (pUVar4[1].m_CachedPtr == null) {
		LAB_0286df48:
				ThrowNullReferenceException();
			}
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar3.zeroVector).y;
			fVar14 = (pUVar3.zeroVector).z;
			fVar11 = (pUVar3.zeroVector).x;
			uVar15._0_4_ = (pUVar3.zeroVector).x;
			uVar15._4_4_ = (pUVar3.zeroVector).y;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,pUVar4[1].m_CachedPtr,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
			fVar9 = 0.0;
			SStack_b0._index = SStack_e0._index;
			SStack_b0._version = SStack_e0._version;
			SStack_b0._list = SStack_e0._list;
			SStack_b0._current = SStack_e0._current;
			fVar13 = 0.0;
			fVar12 = fVar14;
		LAB_0286dcd0:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
			x = SStack_b0._current;
			fVar16 = (float)((ulong)uVar15 >> 0x20);
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					pUVar2 = UnityEngine_Component.get_gameObject(x);
					bVar1 = UnityEngine_GameObject.get_activeInHierarchy(pUVar2);
					if ((bVar1) && (bVar1 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4,in_x3), bVar1)) {
						__this_00 = UnityEngine_Component.get_transform(pUVar4[1].monitor);
						UVar17.z = UStack_c0.z;
						UVar17.x = UStack_c0.x;
						UVar17.y = UStack_c0.y;
						UVar17 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar17);
						pUVar5 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
						fVar7 = fStack_c4;
						if (bVar1) {
							fVar6 = *(float *)((long)&pUVar5[1].monitor + 4);
							if (0.0 < fVar6) {
								fVar13 = fVar13 + fVar6;
								fVar11 = fVar11 + UVar17.x * fVar6;
								fVar10 = fVar10 + UVar17.y * fVar6;
								fVar12 = fVar12 + UVar17.z * fVar6;
								goto LAB_0286dcd0;
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar1) {
							fVar6 = *(float *)&pUVar5[1].monitor;
						}
						else {
							name = UnityEngine_Object.get_name(x);
							fVar6 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
						}
						fVar7 = fVar7 * fVar6;
						fVar9 = fVar9 + fVar7;
						uVar15 = CONCAT44(fVar16 + UVar17.y * fVar7,(float)uVar15 + UVar17.x * fVar7);
						fVar14 = fVar14 + UVar17.z * fVar7;
					}
				}
				goto LAB_0286dcd0;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
			if ((0.0 < fVar9) || (0.0 < fVar13)) {
				if (pUVar4[1].monitor == null) goto LAB_0286df48;
				fVar7 = UnityEngine_Rigidbody.get_mass(pUVar4[1].monitor);
				if (fVar9 <= 0.0) {
					fVar6 = 0.0;
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar8._0_4_ = (pUVar3.zeroVector).x;
					uVar8._4_4_ = (pUVar3.zeroVector).y;
					fVar9 = (pUVar3.zeroVector).z;
				}
				else {
					fVar6 = fVar7 - fVar13;
					if (fVar7 - fVar13 <= 0.0) {
						fVar6 = 0.0;
					}
					uVar8 = CONCAT44((fVar16 / fVar9) * fVar6,((float)uVar15 / fVar9) * fVar6);
					fVar9 = (fVar14 / fVar9) * fVar6;
				}
				fVar13 = fVar13 + fVar6;
				if (0.0 < fVar13) {
					if (pUVar4[1].monitor == null) goto LAB_0286df48;
					value.z = (fVar12 + fVar9) / fVar13;
					value.y = (fVar10 + (float)((ulong)uVar8 >> 0x20)) / fVar13;
					value.x = (fVar11 + (float)uVar8) / fVar13;
					UnityEngine_Rigidbody.set_centerOfMass(pUVar4[1].monitor,value);
				}
			}
		}
		return;
	}

	private void RefreshGunMass()
	{
		Il2CppObject *x;
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *name;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *x_01;
		UnityEngine_Object_o *pUVar3;
		float fVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar14;
		undefined8 uVar13;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		x_00 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		x_01 = 0x0;
		if (bVar1) {
			if (this.gun == null) goto LAB_027d1138;
			x_01 =  UnityEngine_Component.GetComponent<object>(this.gun, Method_UnityEngine_Component_GetComponent<ItemLanding>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
		if (!bVar1) {
			return;
		}
		if (x_01 == null) {
		LAB_027d1138:
			ThrowNullReferenceException();
		}
		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		pUVar3 = x_01[1].monitor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			if (x_01[1].m_CachedPtr == null) {
		LAB_0286df48:
				ThrowNullReferenceException();
			}
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar2.zeroVector).y;
			fVar12 = (pUVar2.zeroVector).z;
			fVar9 = (pUVar2.zeroVector).x;
			uVar13._0_4_ = (pUVar2.zeroVector).x;
			uVar13._4_4_ = (pUVar2.zeroVector).y;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,x_01[1].m_CachedPtr,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
			fVar7 = 0.0;
			SStack_b0._index = SStack_e0._index;
			SStack_b0._version = SStack_e0._version;
			SStack_b0._list = SStack_e0._list;
			SStack_b0._current = SStack_e0._current;
			fVar11 = 0.0;
			fVar10 = fVar12;
		LAB_0286dcd0:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
			x = SStack_b0._current;
			fVar14 = (float)((ulong)uVar13 >> 0x20);
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					__this_00 = UnityEngine_Component.get_gameObject(x);
					bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
					if ((bVar1) && (bVar1 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4,in_x3), bVar1)) {
						__this_01 = UnityEngine_Component.get_transform(x_01[1].monitor);
						UVar15.z = UStack_c0.z;
						UVar15.x = UStack_c0.x;
						UVar15.y = UStack_c0.y;
						UVar15 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar15);
						pUVar3 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						fVar5 = fStack_c4;
						if (bVar1) {
							fVar4 = *(float *)((long)&pUVar3[1].monitor + 4);
							if (0.0 < fVar4) {
								fVar11 = fVar11 + fVar4;
								fVar9 = fVar9 + UVar15.x * fVar4;
								fVar8 = fVar8 + UVar15.y * fVar4;
								fVar10 = fVar10 + UVar15.z * fVar4;
								goto LAB_0286dcd0;
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							fVar4 = *(float *)&pUVar3[1].monitor;
						}
						else {
							name = UnityEngine_Object.get_name(x);
							fVar4 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
						}
						fVar5 = fVar5 * fVar4;
						fVar7 = fVar7 + fVar5;
						uVar13 = CONCAT44(fVar14 + UVar15.y * fVar5,(float)uVar13 + UVar15.x * fVar5);
						fVar12 = fVar12 + UVar15.z * fVar5;
					}
				}
				goto LAB_0286dcd0;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
			if ((0.0 < fVar7) || (0.0 < fVar11)) {
				if (x_01[1].monitor == null) goto LAB_0286df48;
				fVar5 = UnityEngine_Rigidbody.get_mass(x_01[1].monitor);
				if (fVar7 <= 0.0) {
					fVar4 = 0.0;
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar6._0_4_ = (pUVar2.zeroVector).x;
					uVar6._4_4_ = (pUVar2.zeroVector).y;
					fVar7 = (pUVar2.zeroVector).z;
				}
				else {
					fVar4 = fVar5 - fVar11;
					if (fVar5 - fVar11 <= 0.0) {
						fVar4 = 0.0;
					}
					uVar6 = CONCAT44((fVar14 / fVar7) * fVar4,((float)uVar13 / fVar7) * fVar4);
					fVar7 = (fVar12 / fVar7) * fVar4;
				}
				fVar11 = fVar11 + fVar4;
				if (0.0 < fVar11) {
					if (x_01[1].monitor == null) goto LAB_0286df48;
					value.z = (fVar10 + fVar7) / fVar11;
					value.y = (fVar8 + (float)((ulong)uVar6 >> 0x20)) / fVar11;
					value.x = (fVar9 + (float)uVar6) / fVar11;
					UnityEngine_Rigidbody.set_centerOfMass(x_01[1].monitor,value);
				}
			}
		}
		return;
	}

	private void CheckQuickSwap()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Magazine__c *pSVar7;
		UnityEngine_Quaternion_StaticFields *pUVar8;
		System_Action_Magazine__o *pSVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Interaction_Grabbable_o *pWVar12;
		UnityEngine_Object_o *pUVar13;
		System_Collections_Generic_List_Magazine__o *pSVar14;
		int iVar15;
		Wardraft_Weapons_Magazine_o *pWVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_Object_c *pUVar18;
		UnityEngine_Object_o *y;
		Wardraft_Interaction_HandGrabber_o *pWVar19;
		UnityEngine_BoxCollider_o *to;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o velocity;
		UnityEngine_Quaternion_o UStack_70;

		pWVar12 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar12,null);
		if (bVar3) {
			return;
		}
		if (this.gun != null) {
			bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
			if (!bVar3) {
				return;
			}
			if (this._Current_k__BackingField != null) {
				pUVar13 = this._Current_k__BackingField._Shape_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar13,null);
				if (bVar3) {
					return;
				}
				if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Weapons_Magazine.all;
				if (pSVar14 != null) {
					iVar15 = 0;
					do {
						pSVar7 = pSVar14.klass;
						uVar1._0_1_ = (pSVar7._2).rank;
						uVar1._1_1_ = (pSVar7._2).minimumAlignment;
						uVar10 = (ulong)uVar1;
						if (uVar10 != 0) {
							piVar11 = &((pSVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo)
								{
									pVVar5 = &(pSVar7.vtable)._0_Equals + *piVar11;
									goto LAB_027d0044;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo,0);
		LAB_027d0044:
						iVar4 = (*pVVar5.methodPtr)(pSVar14,pVVar5.method);
						if (iVar4 <= iVar15) {
							return;
						}
						pSVar7 = pSVar14.klass;
						uVar2._0_1_ = (pSVar7._2).rank;
						uVar2._1_1_ = (pSVar7._2).minimumAlignment;
						uVar10 = (ulong)uVar2;
						if (uVar10 != 0) {
							piVar11 = &((pSVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo) {
									pVVar5 = &(pSVar7.vtable)._0_Equals + *piVar11;
									goto LAB_027d00a4;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo,0);
		LAB_027d00a4:
						pUVar13 = (*pVVar5.methodPtr)(pSVar14,iVar15,pVVar5.method);
						pWVar16 = this._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar13,pWVar16);
						if (!bVar3) {
							if (pUVar13 == null) break;
							pUVar17 = pUVar13[2].m_CachedPtr;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
							if (!bVar3) {
								pUVar17 = pUVar13[1].monitor;
								y = this.acceptedType;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar17,y);
								if (!bVar3) {
									pUVar18 = pUVar13[3].klass;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar18,null);
									if (!bVar3) {
										if (pUVar13[2].monitor == null) break;
										bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pUVar13[2].monitor);
										if (bVar3) {
											if ((pUVar13[2].monitor == (void *)0x0) || (this.gun == null)) break;
											pUVar17 = *(UnityEngine_Object_o **)((long)pUVar13[2].monitor + 0x50);
											pWVar19 = this.gun._Holder_k__BackingField;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											method_01 = 0x0;
											bVar3 = UnityEngine_Object.op_Equality(pUVar17,pWVar19);
											if (!bVar3) {
												if (this._Current_k__BackingField == null) break;
												pUVar18 = pUVar13[3].klass;
												to = this._Current_k__BackingField._Shape_k__BackingField;
												fVar20 = Wardraft_Weapons_MagazineWell.SampleGap(pUVar18,to,method_01);
												fVar21 = Wardraft_Weapons_MagazineWell.SampleGap(to,pUVar18,method_01);
												if (fVar21 <= fVar20) {
													fVar20 = fVar21;
												}
												if (fVar20 <= this.quickSwapTouchDistance) goto LAB_027d01fc;
											}
										}
									}
								}
							}
						}
						iVar15 = iVar15 + 1;
					} while( true );
				}
			}
		}
		LAB_027d0258:
		ThrowNullReferenceException();
		LAB_027d01fc:
		if ((pUVar13[2].monitor == (void *)0x0) || (pWVar19 = *(Wardraft_Interaction_HandGrabber_o **)((long)pUVar13[2].monitor + 0x50), pWVar19 == null)) goto LAB_027d0258;
		Wardraft_Interaction_HandGrabber.Haptic(pWVar19,this.quickSwapHapticStrength,0.04);
		if ((this.gun == null) || (pWVar19 = this.gun._Holder_k__BackingField, pWVar19 == null)) goto LAB_027d0258;
		fVar20 = (pWVar19._Velocity_k__BackingField).x;
		fVar21 = (pWVar19._Velocity_k__BackingField).y;
		fVar24 = (pWVar19._Velocity_k__BackingField).z;
		UStack_70.z = 0.0;
		UStack_70.w = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		pWVar16 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar16,null);
		if (bVar3) {
			return;
		}
		pWVar16 = this._Current_k__BackingField;
		this._Current_k__BackingField = 0x0;
		func_0x026009b8(&this._Current_k__BackingField,0);
		Wardraft_Weapons_MagazineWell.HideSeatedCollider(this,method_00);
		this.seatTimer = -1.0;
		fVar22 = UnityEngine_Time.get_time();
		this.nextInsertTime = fVar22 + this.reinsertCooldown;
		if (pWVar16 == null) goto LAB_027d0808;
		pWVar16._InsertedInto_k__BackingField = 0x0;
		func_0x026009b8(&pWVar16._InsertedInto_k__BackingField,0);
		if (this.rockIn == false) {
			pUVar6 = UnityEngine_Component.get_transform(pWVar16);
			if (pUVar6 == null) goto LAB_027d0808;
			UnityEngine_Transform.set_localPosition(pUVar6,UnityEngine_Vector3.zeroVector);
			pUVar6 = UnityEngine_Component.get_transform(pWVar16);
			if (pUVar6 == null) goto LAB_027d0808;
			pUVar8 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar25 = (pUVar8.identityQuaternion).z;
			fVar26 = (pUVar8.identityQuaternion).w;
			fVar22 = (pUVar8.identityQuaternion).x;
			fVar23 = (pUVar8.identityQuaternion).y;
		}
		else {
			Wardraft_Weapons_MagazineWell.RockPose(this,this.rockAngle,&stack0xffffffffffffffa0,&UStack_70,in_x3);
			pUVar6 = UnityEngine_Component.get_transform(pWVar16);
			if (pUVar6 == null) goto LAB_027d0808;
			UnityEngine_Transform.set_localPosition(pUVar6,(UnityEngine_Vector3_o)ZEXT812(0));
			pUVar6 = UnityEngine_Component.get_transform(pWVar16);
			if (pUVar6 == null) goto LAB_027d0808;
			fVar22 = UStack_70.x;
			fVar23 = UStack_70.y;
			fVar25 = UStack_70.z;
			fVar26 = UStack_70.w;
		}
		value.y = fVar23;
		value.x = fVar22;
		value.w = fVar26;
		value.z = fVar25;
		UnityEngine_Transform.set_localRotation(pUVar6,value);
		pWVar12 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		pUVar6 = 0x0;
		if (bVar3) {
			if (this.gun == null) goto LAB_027d0808;
			pWVar19 = this.gun._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar19,null);
			pUVar6 = 0x0;
			if (bVar3) {
				if ((this.gun == null) || (pWVar19 = this.gun._Holder_k__BackingField, pWVar19 == null)) goto LAB_027d0808;
				pUVar6 = UnityEngine_Component.get_transform(pWVar19);
			}
		}
		if (this.socket != null) {
			pWVar12 = pWVar16._Grabbable_k__BackingField;
			UVar27 = UnityEngine_Transform.get_up(this.socket);
			if (pWVar12 != null) {
				fVar22 = this.ejectSpeed;
				velocity.z = fVar24 - UVar27.z * fVar22;
				velocity.y = fVar21 - UVar27.y * fVar22;
				velocity.x = fVar20 - UVar27.x * fVar22;
				Wardraft_Interaction_Grabbable.Detach(pWVar12,velocity,pUVar6);
				pSVar9 = this.Ejected;
				if (pSVar9 == null) {
					return;
				}
				(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pWVar16,pSVar9.method);
				return;
			}
		}
		LAB_027d0808:
		ThrowNullReferenceException();
	}

	private static float BoxGap(BoxCollider a, BoxCollider b)
	{
		float fVar1;
		float fVar2;

		fVar1 = Wardraft_Weapons_MagazineWell.SampleGap(a,b,method);
		fVar2 = Wardraft_Weapons_MagazineWell.SampleGap(b,a,method);
		if (fVar2 <= fVar1) {
			fVar1 = fVar2;
		}
		return fVar1;
	}

	private static float SampleGap(BoxCollider from, BoxCollider to)
	{
		UnityEngine_Transform_o *this;
		MethodInfo *method_00;
		float fVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		if (from != null) {
			UVar6 = UnityEngine_BoxCollider.get_size(from);
			iVar2 = -1;
			fVar1 = 3.4028235e+38;
			do {
				iVar3 = -1;
				do {
					iVar4 = -1;
					do {
						this = UnityEngine_Component.get_transform(from);
						UVar7 = UnityEngine_BoxCollider.get_center(from);
						if (this == null) goto LAB_027d1278;
						UVar7 = UnityEngine_Transform.TransformPoint(this,UVar6.x * 0.5 * (float)iVar2 + UVar7.x, UVar6.y * 0.5 * (float)iVar3 + UVar7.y, UVar6.z * 0.5 * (float)iVar4 + UVar7.z);
						fVar5 = Wardraft_Weapons_MagazineWell.DistanceToBox(UVar7,to,method_00);
						iVar4 = iVar4 + 1;
						if (fVar5 <= fVar1) {
							fVar1 = fVar5;
						}
					} while (iVar4 != 2);
					iVar3 = iVar3 + 1;
				} while (iVar3 != 2);
				iVar2 = iVar2 + 1;
				if (iVar2 == 2) {
					return fVar1;
				}
			} while( true );
		}
		LAB_027d1278:
		ThrowNullReferenceException();
	}

	private static float DistanceToBox(Vector3 worldPoint, BoxCollider box)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;

		if ((box != null) && (pUVar1 = UnityEngine_Component.get_transform(box), pUVar1 != null)) {
			UVar10 = UnityEngine_Transform.InverseTransformPoint(pUVar1,worldPoint);
			UVar11 = UnityEngine_BoxCollider.get_center(box);
			UVar12 = UnityEngine_BoxCollider.get_size(box);
			pUVar1 = UnityEngine_Component.get_transform(box);
			UVar13 = UnityEngine_BoxCollider.get_center(box);
			if (pUVar1 != null) {
				fVar3 = UVar10.z - UVar11.z;
				fVar7 = UVar12.z * 0.5;
				fVar5 = UVar12.x * 0.5;
				fVar6 = UVar12.y * 0.5;
				fVar8 = -(UVar12.x * 0.5);
				fVar9 = -(UVar12.y * 0.5);
				fVar4 = -(UVar12.z * 0.5);
				fVar2 = UVar10.y - UVar11.y;
				if (fVar3 <= fVar7) {
					fVar7 = fVar3;
				}
				if (fVar3 < fVar4) {
					fVar7 = fVar4;
				}
				fVar3 = UVar10.x - UVar11.x;
				if (fVar2 <= fVar6) {
					fVar6 = fVar2;
				}
				if (fVar2 < fVar9) {
					fVar6 = fVar9;
				}
				if (fVar3 <= fVar5) {
					fVar5 = fVar3;
				}
				if (fVar3 < fVar8) {
					fVar5 = fVar8;
				}
				UVar10 = UnityEngine_Transform.TransformPoint(pUVar1,UVar13.x + fVar5,UVar13.y + fVar6,UVar13.z + fVar7);
				fVar7 = worldPoint.x - UVar10.x;
				fVar6 = worldPoint.y - UVar10.y;
				fVar5 = worldPoint.z - UVar10.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return SQRT(fVar5 * fVar5 + fVar7 * fVar7 + fVar6 * fVar6);
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.ejectSpeed = 1.0;
		this.reinsertCooldown = 0.4;
		this.insertDistance = 0.12;
		this.seatDuration = 0.08;
		this.quickSwapHapticStrength = 0.3;
		this.insertHapticStrength = 0.4;
		this.quickSwapTouchDistance = 0.01;
		*(undefined8 *)&(this.rockPivot).z = 0x41c000003ccccccd;
		(this.rockPivot).x = 0.0;
		(this.rockPivot).y = 0.0;
		this.seatTimer = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

