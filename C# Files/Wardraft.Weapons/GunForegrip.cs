// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class GunForegrip : MonoBehaviour, IHandInteractable, IHandPoseProvider // TypeDefIndex: 112
{
	// Fields
	[SerializeField]
	private Grabbable gun; // 0x20
	[SerializeField]
	[Tooltip("Length of the grabbable area, along this transform's forward (meters).")]
	private float length; // 0x28
	[SerializeField]
	[Tooltip("Same priority as the charging handle, so whichever is closer wins.")]
	private int grabPriority; // 0x2C
	[Range(0, 1)]
	[SerializeField]
	private float grabHapticStrength; // 0x30
	[Tooltip("ON (foregrips, handguards): the gun aims along the line between both hands. OFF = a pistol's support hand cupping the shooting hand (Glock, Stoat A2): it only steadies the recoil (two-hand multipliers), the gun stays exactly where the shooting hand holds it.")]
	[SerializeField]
	private bool steersAim; // 0x34
	[Tooltip("Extra reach (m) on top of the hand's grab radius. Pistol cup grips: 0.05, so the support hand catches it coming from the side, front, below or slightly behind (the shooting hand is in the way of the exact point).")]
	[SerializeField]
	private float grabReach; // 0x38
	[Tooltip("Pistols (2026-11-06, round 5): the support hand can take this grip ONLY from BELOW: the hand at or under this point on the gun's own down axis (+ Below Margin) with its palm facing roughly up. A hand above the gun (e.g. reaching over to rack the slide) never takes it.")]
	[SerializeField]
	private bool fromBelowOnly; // 0x3C
	[SerializeField]
	private float belowMargin; // 0x40
	[Tooltip("Palm-up test: dot(palm normal, gun up) at least this (0 = sideways, 1 = straight up).")]
	[SerializeField]
	private float minPalmUp; // 0x44
	[CompilerGenerated]
	private HandGrabber <Holder>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <HeldLocalPoint>k__BackingField; // 0x50
	private HandGrabPoint gripOverride; // 0x60
	private bool usingOverride; // 0x68

	// Properties
	public int GrabPriority { get; }
	public bool SteersAim { get; }
	public Grabbable Gun { get; }
	public HandGrabber Holder { get; set; }
	public bool IsHeld { get; }
	public Vector3 HeldLocalPoint { get; set; }
	public HandGrabPoint GripOverride { get; set; }
	public bool OnGripAttachment { get; }

	// Methods

	public bool AllowsFrom(HandGrabber hand)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		if (this.fromBelowOnly != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(hand,null);
			if (!bVar2) {
				if ((((this.gun != null) && (__this_00 = UnityEngine_Component.get_transform(this.gun), hand != null)) && (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) && (UVar5 = UnityEngine_Transform.get_position(pUVar3), __this_00 != null)) {
					UVar5 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar5);
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 != null) {
						UVar6 = UnityEngine_Transform.get_position(pUVar3);
						UVar6 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar6);
						if (UVar6.y + this.belowMargin < UVar5.y) {
							return false;
						}
						iVar1 = hand.handNode;
						pUVar3 = UnityEngine_Component.get_transform(hand);
						if (pUVar3 != null) {
							UVar5 = UnityEngine_Transform.get_right(pUVar3);
							fVar4 = 1.0;
							if (iVar1 != 4) {
								fVar4 = -1.0;
							}
							UVar6 = UnityEngine_Transform.get_up(__this_00);
							return this.minPalmUp <= fVar4 * UVar5.z * UVar6.z + fVar4 * UVar5.x * UVar6.x + fVar4 * UVar5.y * UVar6.y;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return true;
	}

	public int get_GrabPriority()
	{
		return this.grabPriority;
	}

	public bool get_SteersAim()
	{
		return this.steersAim;
	}

	public Grabbable get_Gun()
	{
		return this.gun;
	}

	[CompilerGenerated]
	public HandGrabber get_Holder()
	{
		return this._Holder_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Holder(HandGrabber value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;

		ppWVar4 = &this._Holder_k__BackingField;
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

	public bool get_IsHeld()
	{
		byte bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;

		pWVar2 = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(pWVar2,0);
		return (bool)(~bVar1 & 1);
	}

	[CompilerGenerated]
	public Vector3 get_HeldLocalPoint()
	{
		return this._HeldLocalPoint_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeldLocalPoint(Vector3 value)
	{
		(this._HeldLocalPoint_k__BackingField).x = value.x;
		(this._HeldLocalPoint_k__BackingField).y = value.y;
		(this._HeldLocalPoint_k__BackingField).z = value.z;
		return;
	}

	public HandGrabPoint get_GripOverride()
	{
		return this.gripOverride;
	}

	public void set_GripOverride(HandGrabPoint value)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Interaction_HandGrabber_o *x;
		Wardraft_Interaction_HandGrabPoint_o *x_00;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		x_00 = this.gripOverride;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,value);
		if (bVar1) {
			return;
		}
		this.gripOverride = value;
		func_0x026009b8(&this.gripOverride,value);
		x = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			this.usingOverride = false;
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(value,null);
		if (bVar1) {
			if ((this._Holder_k__BackingField == null) || (pUVar2 = UnityEngine_Component.get_transform(this._Holder_k__BackingField), pUVar2 == null)) goto LAB_027c84b4;
			UVar7 = UnityEngine_Transform.get_position(pUVar2);
			bVar1 = Wardraft_Weapons_GunForegrip.PrefersOverride(this,UVar7,method_00);
		}
		else {
			bVar1 = false;
		}
		this.usingOverride = bVar1;
		if (this.gun != null) {
			pUVar2 = UnityEngine_Component.get_transform(this.gun);
			if (this.usingOverride == false) {
				if ((this._Holder_k__BackingField == null) || (pUVar3 = UnityEngine_Component.get_transform(this._Holder_k__BackingField), pUVar3 == null)) goto LAB_027c84b4;
				UVar7 = UnityEngine_Transform.get_position(pUVar3);
				UVar7 = Wardraft_Weapons_GunForegrip.ClosestPointOnGrip(this,UVar7,method_01);
				fVar6 = UVar7.z;
				fVar5 = UVar7.y;
				fVar4 = UVar7.x;
			}
			else {
				if ((value == null) || (pUVar3 = UnityEngine_Component.get_transform(value), pUVar3 == null)) goto LAB_027c84b4;
				UVar7 = UnityEngine_Transform.get_position(pUVar3);
				fVar6 = UVar7.z;
				fVar5 = UVar7.y;
				fVar4 = UVar7.x;
			}
			if (pUVar2 != null) {
				UVar7.y = fVar5;
				UVar7.x = fVar4;
				UVar7.z = fVar6;
				UVar7 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar7);
				(this._HeldLocalPoint_k__BackingField).x = UVar7.x;
				(this._HeldLocalPoint_k__BackingField).y = UVar7.y;
				(this._HeldLocalPoint_k__BackingField).z = UVar7.z;
				return;
			}
		}
		LAB_027c84b4:
		ThrowNullReferenceException();
	}

	public bool get_OnGripAttachment()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabPoint_o *pWVar3;
		Wardraft_Interaction_HandGrabber_o *x;

		x = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((bVar1) && (this.usingOverride != false)) {
			pWVar3 = this.gripOverride;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pWVar3,0);
			return (bool)(~bVar2 & 1);
		}
		return false;
	}

	private bool PrefersOverride(Vector3 handWorld)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabPoint_o *pWVar2;
		byte bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UStack_50;

		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		pWVar2 = this.gripOverride;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (!bVar1) {
			if (this.gripOverride == null) goto LAB_027c8680;
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this.gripOverride);
			if (bVar1) {
				UVar8 = Wardraft_Weapons_GunForegrip.ClosestPointOnGrip(this,handWorld,method_00);
				if ((Wardraft_Interaction_HandGrabPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Interaction_HandGrabPoint.FindClosest(this,UVar8,&UStack_50);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
				if (!bVar1) {
					if (pWVar2 == null) {
		LAB_027c8680:
						ThrowNullReferenceException();
					}
					if (pWVar2.slideLength <= 0.0) {
						if ((this.gripOverride == null) || (__this_00 = UnityEngine_Component.get_transform(this.gripOverride), __this_00 == null)) goto LAB_027c8680;
						UVar8 = UnityEngine_Transform.get_position(__this_00);
						fVar4 = UVar8.x - handWorld.x;
						UStack_50.x = UStack_50.x - handWorld.x;
						fVar5 = UVar8.y - handWorld.y;
						fVar6 = *(float *)((ulong)&UStack_50 | 4) - handWorld.y;
						fVar7 = UVar8.z - handWorld.z;
						UStack_50.z = UStack_50.z - handWorld.z;
						bVar3 = -(fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5 <= UStack_50.z * UStack_50.z + UStack_50.x * UStack_50.x + fVar6 * fVar6);
						goto LAB_027c865c;
					}
				}
				bVar3 = 1;
				goto LAB_027c865c;
			}
		}
		bVar3 = 0;
		LAB_027c865c:
		return (bool)(bVar3 & 1);
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_IHandInteractable__o *pSVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		undefined8 *puVar8;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Interaction_InteractableRegistry.items;
		if (__this_00 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_00,this,  Method_System_Collections_Generic_List<IHandInteractable>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<IHandInteractable>_Add__;
			pSVar6 = Wardraft_Interaction_InteractableRegistry.items;
			if (pSVar6 != null) {
				lVar7 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(pSVar6 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = this;
					}
					else {
						uVar2 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar7 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)puVar8 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)puVar8 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Interaction_InteractableRegistry.items;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<IHandInteractable>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private Vector3 ClosestPointOnGrip(Vector3 worldPoint)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar5;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		float fVar4;
		float fVar6;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar10 = UnityEngine_Transform.get_position(pUVar1);
			fVar6 = UVar10.z;
			fVar4 = UVar10.y;
			fVar2 = UVar10.x;
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar10 = UnityEngine_Transform.get_forward(pUVar1);
				fVar8 = this.length;
				fVar3 = (fVar2 + UVar10.x * fVar8) - fVar2;
				fVar5 = (fVar4 + UVar10.y * fVar8) - fVar4;
				fVar7 = (fVar6 + UVar10.z * fVar8) - fVar6;
				fVar8 = fVar7 * fVar7 + fVar3 * fVar3 + fVar5 * fVar5;
				if (fVar8 <= 1e-06) {
					fVar8 = 1e-06;
				}
				fVar8 = ((worldPoint.z - fVar6) * fVar7 + (worldPoint.x - fVar2) * fVar3 + (worldPoint.y - fVar4) * fVar5) / fVar8;
				fVar9 = fVar8;
				if (1.0 < fVar8) {
					fVar9 = 1.0;
				}
				if (fVar8 < 0.0) {
					fVar9 = 0.0;
				}
				UVar10.x = fVar2 + fVar3 * fVar9;
				UVar10.y = fVar4 + fVar5 * fVar9;
				UVar10.z = fVar6 + fVar7 * fVar9;
				return UVar10;
			}
		}
		ThrowNullReferenceException();
	}

	public bool TryGetGrabDistance(HandGrabber hand, out float distance)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Wardraft_Interaction_HandGrabPoint_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		*distance = 3.4028235e+38;
		bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
		if (bVar1) {
			if (this.gun == null) {
		LAB_027c8bb0:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
			if (bVar1) {
				if (this.gun == null) goto LAB_027c8bb0;
				pWVar3 = this.gun._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,hand);
				if (!bVar1) {
					pWVar3 = this._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
					if ((!bVar1) && (bVar1 = Wardraft_Weapons_GunForegrip.AllowsFrom(this,hand,method_01), bVar1)) {
						if ((hand != null) && (pUVar2 = UnityEngine_Component.get_transform(hand), pUVar2 != null)) {
							UVar8 = UnityEngine_Transform.get_position(pUVar2);
							pUVar2 = UnityEngine_Component.get_transform(hand);
							if (pUVar2 != null) {
								UVar9 = UnityEngine_Transform.get_position(pUVar2);
								UVar9 = Wardraft_Weapons_GunForegrip.ClosestPointOnGrip(this,UVar9,method_00);
								fVar6 = UVar8.x - UVar9.x;
								fVar5 = UVar8.y - UVar9.y;
								fVar4 = UVar8.z - UVar9.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar4 = SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5) - this.grabReach;
								if (fVar4 <= 0.0) {
									fVar4 = 0.0;
								}
								*distance = fVar4;
								x = this.gripOverride;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (!bVar1) {
									return true;
								}
								if (this.gripOverride != null) {
									bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this.gripOverride);
									if (!bVar1) {
										return true;
									}
									fVar4 = *distance;
									pUVar2 = UnityEngine_Component.get_transform(hand);
									if (pUVar2 != null) {
										UVar8 = UnityEngine_Transform.get_position(pUVar2);
										if ((this.gripOverride != null) && (pUVar2 = UnityEngine_Component.get_transform(this.gripOverride), pUVar2 != null)) {
											UVar9 = UnityEngine_Transform.get_position(pUVar2);
											fVar7 = UVar8.x - UVar9.x;
											fVar6 = UVar8.y - UVar9.y;
											fVar5 = UVar8.z - UVar9.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar5 = SQRT(fVar5 * fVar5 + fVar7 * fVar7 + fVar6 * fVar6) - this.grabReach;
											if (fVar5 <= 0.0) {
												fVar5 = 0.0;
											}
											if (fVar5 <= fVar4) {
												fVar4 = fVar5;
											}
											*distance = fVar4;
											return true;
										}
									}
								}
							}
						}
						goto LAB_027c8bb0;
					}
				}
			}
		}
		return false;
	}

	public void BeginInteract(HandGrabber hand)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_HandGrabPoint_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_XR_InputDevice_o UVar8;

		this._Holder_k__BackingField = hand;
		func_0x026009b8(&this._Holder_k__BackingField,hand);
		x = this.gripOverride;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((hand == null) || (pUVar2 = UnityEngine_Component.get_transform(hand), pUVar2 == null)) goto LAB_027c8d08;
			UVar7 = UnityEngine_Transform.get_position(pUVar2);
			bVar1 = Wardraft_Weapons_GunForegrip.PrefersOverride(this,UVar7,method_01);
		}
		else {
			bVar1 = false;
		}
		this.usingOverride = bVar1;
		if (this.gun != null) {
			pUVar2 = UnityEngine_Component.get_transform(this.gun);
			if (this.usingOverride == false) {
				if ((hand == null) || (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 == null)) goto LAB_027c8d08;
				UVar7 = UnityEngine_Transform.get_position(pUVar3);
				UVar7 = Wardraft_Weapons_GunForegrip.ClosestPointOnGrip(this,UVar7,method_02);
				fVar5 = UVar7.z;
				fVar6 = UVar7.y;
				fVar4 = UVar7.x;
			}
			else {
				if ((this.gripOverride == null) || (pUVar3 = UnityEngine_Component.get_transform(this.gripOverride), pUVar3 == null)) goto LAB_027c8d08;
				UVar7 = UnityEngine_Transform.get_position(pUVar3);
				fVar5 = UVar7.z;
				fVar6 = UVar7.y;
				fVar4 = UVar7.x;
			}
			if (pUVar2 != null) {
				UVar7.y = fVar6;
				UVar7.x = fVar4;
				UVar7.z = fVar5;
				UVar7 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar7);
				(this._HeldLocalPoint_k__BackingField).x = UVar7.x;
				(this._HeldLocalPoint_k__BackingField).y = UVar7.y;
				(this._HeldLocalPoint_k__BackingField).z = UVar7.z;
				if (hand != null) {
					fVar5 = this.grabHapticStrength;
					method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
					if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
					if (bVar1) {
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
					}
					else {
						__this_00 = &hand.device;
						bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
						if (!bVar1) {
							UVar8 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(hand.handNode);
							hand.device = UVar8;
						}
						bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
						if (bVar1) {
							UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar5,0.03);
						}
						hand._HapticsSent_k__BackingField = hand._HapticsSent_k__BackingField + 1;
					}
					return;
				}
			}
		}
		LAB_027c8d08:
		ThrowNullReferenceException();
	}

	public void EndInteract(HandGrabber hand, Vector3 throwVelocity, Vector3 throwAngularVelocity)
	{
		bool bVar1;
		Wardraft_Interaction_HandGrabber_o *x;

		x = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,hand);
		if (bVar1) {
			this._Holder_k__BackingField = 0x0;
			func_0x026009b8(&this._Holder_k__BackingField,0);
			this.usingOverride = false;
		}
		return;
	}

	public bool TryGetHandHold(HandGrabber hand, out HandHold hold)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_HandGrabPoint_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Quaternion_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Vector3_o UVar14;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_b0;
		UnityEngine_Transform_o *pUStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		Wardraft_Interaction_HandGrabber_o *apWStack_80 [2];
		UnityEngine_Vector3_o UStack_70;

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		apWStack_80[0] = 0x0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		pUStack_a8 = 0x0;
		pWStack_b0 = 0x0;
		if (this.gun == null) goto LAB_027c91c0;
		pUVar2 = UnityEngine_Component.get_transform(this.gun);
		if (this.usingOverride == false) {
		LAB_027c8f88:
			if (pUVar2 == null) goto LAB_027c91c0;
			UVar14 = UnityEngine_Transform.TransformPoint(pUVar2,(this._HeldLocalPoint_k__BackingField).x, (this._HeldLocalPoint_k__BackingField).y, (this._HeldLocalPoint_k__BackingField).z);
			if ((Wardraft_Interaction_HandGrabPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Interaction_HandGrabPoint.FindClosest(this,UVar14,&UStack_70);
			uStack_a0 = 0;
			pUStack_a8 = 0x0;
			uStack_90 = 0;
			uStack_98 = 0;
			apWStack_80[0] = 0x0;
			uStack_88 = 0;
			pWStack_b0 = pWVar3;
			func_0x026009b8(&pWStack_b0,pWVar3);
			pUStack_a8 = pUVar2;
			func_0x026009b8((ulong)&pWStack_b0 | 8,pUVar2);
			UVar14.z = UStack_70.z;
			UVar14.x = UStack_70.x;
			UVar14.y = UStack_70.y;
			UVar14 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar14);
			uStack_a0 = UVar14._0_8_;
			uStack_98 = CONCAT44(uStack_98._4_4_,UVar14.z);
			UVar12 = UnityEngine_Transform.get_rotation(pUVar2);
			UVar12 = UnityEngine_Quaternion.Inverse(UVar12);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				if (pWVar3 == null) goto LAB_027c91c0;
				pUVar2 = UnityEngine_Component.get_transform(pWVar3);
			}
			else {
				pUVar2 = UnityEngine_Component.get_transform(this);
			}
			if (pUVar2 == null) goto LAB_027c91c0;
			UVar13 = UnityEngine_Transform.get_rotation(pUVar2);
			uStack_90._0_4_ = (UVar12.z * UVar13.x + UVar12.w * UVar13.y + UVar12.y * UVar13.w) - UVar12.x * UVar13.z;
			uStack_88._0_4_ = ((UVar12.w * UVar13.w - UVar12.x * UVar13.x) - UVar12.y * UVar13.y) - UVar12.z * UVar13.z;
		}
		else {
			pWVar3 = this.gripOverride;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (!bVar1) goto LAB_027c8f88;
			if (this.gripOverride == null) goto LAB_027c91c0;
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this.gripOverride);
			if (!bVar1) goto LAB_027c8f88;
			apWStack_80[0] = 0x0;
			uStack_88 = 0;
			uStack_90 = 0;
			uStack_98 = 0;
			uStack_a0 = 0;
			pUStack_a8 = 0x0;
			pWStack_b0 = this.gripOverride;
			func_0x026009b8(&pWStack_b0);
			pUStack_a8 = pUVar2;
			func_0x026009b8((ulong)&pWStack_b0 | 8,pUVar2);
			if (((this.gripOverride == null) || (__this_00 = UnityEngine_Component.get_transform(this.gripOverride), __this_00 == null)) || (UVar14 = UnityEngine_Transform.get_position(__this_00), pUVar2 == null)) goto LAB_027c91c0;
			UVar14 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar14);
			uStack_a0 = UVar14._0_8_;
			uStack_98 = CONCAT44(uStack_98._4_4_,UVar14.z);
			UVar12 = UnityEngine_Transform.get_rotation(pUVar2);
			UVar12 = UnityEngine_Quaternion.Inverse(UVar12);
			fVar10 = UVar12.w;
			fVar8 = UVar12.z;
			fVar6 = UVar12.y;
			fVar4 = UVar12.x;
			if ((this.gripOverride == null) || (pUVar2 = UnityEngine_Component.get_transform(this.gripOverride), pUVar2 == null)) goto LAB_027c91c0;
			UVar12 = UnityEngine_Transform.get_rotation(pUVar2);
			fVar11 = UVar12.w;
			fVar9 = UVar12.z;
			fVar7 = UVar12.y;
			fVar5 = UVar12.x;
			uStack_98 = CONCAT44((fVar6 * fVar9 + fVar10 * fVar5 + fVar4 * fVar11) - fVar8 * fVar7, (undefined4)uStack_98);
			uStack_90 = CONCAT44((fVar4 * fVar7 + fVar10 * fVar9 + fVar8 * fVar11) - fVar6 * fVar5, (fVar8 * fVar5 + fVar10 * fVar7 + fVar6 * fVar11) - fVar4 * fVar9);
			uStack_88 = CONCAT44(uStack_88._4_4_, ((fVar10 * fVar11 - fVar4 * fVar5) - fVar6 * fVar7) - fVar8 * fVar9);
		}
		if (this.gun != null) {
			apWStack_80[0] = this.gun._Holder_k__BackingField;
			func_0x026009b8(apWStack_80);
			hold.anchor = apWStack_80[0];
			*(undefined8 *)&(hold.localPosition).z = uStack_98;
			(hold.localPosition).x = (float)(undefined4)uStack_a0;
			(hold.localPosition).y = (float)uStack_a0._4_4_;
			*(undefined8 *)&(hold.localRotation).w = uStack_88;
			(hold.localRotation).y = (float)uStack_90;
			(hold.localRotation).z = (float)uStack_90._4_4_;
			hold.reference = pUStack_a8;
			hold.point = pWStack_b0;
			func_0x026009b8(hold,0);
			return true;
		}
		LAB_027c91c0:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Interaction_HandGrabber_o *y;

		ppWVar4 = &this._Holder_k__BackingField;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (!bVar3) {
			return;
		}
		if (this.gun != null) {
			bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
			if (bVar3) {
				if (this.gun == null) goto LAB_027c92b0;
				pWVar5 = this.gun._Holder_k__BackingField;
				y = *ppWVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar5,y);
				if (!bVar3) {
					return;
				}
			}
			if (*ppWVar4 != null) {
				Wardraft_Interaction_HandGrabber.ClearHeld(*ppWVar4,this);
				this._Holder_k__BackingField = 0x0;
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
		}
		LAB_027c92b0:
		ThrowNullReferenceException();
	}

	private void OnDrawGizmosSelected()
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o to;

		value.b = 1.0;
		value.a = 1.0;
		value.r = 0.0;
		value.g = 1.0;
		UnityEngine_Gizmos.set_color(value);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar3 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar4 = UnityEngine_Transform.get_position(pUVar1);
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UVar5 = UnityEngine_Transform.get_forward(pUVar1);
					fVar2 = this.length;
					to.x = UVar4.x + UVar5.x * fVar2;
					to.y = UVar4.y + UVar5.y * fVar2;
					to.z = UVar4.z + UVar5.z * fVar2;
					UnityEngine_Gizmos.DrawLine(UVar3,to);
					pUVar1 = UnityEngine_Component.get_transform(this);
					if (pUVar1 != null) {
						UVar3 = UnityEngine_Transform.get_position(pUVar1);
						UnityEngine_Gizmos.DrawWireSphere(UVar3,0.01);
						pUVar1 = UnityEngine_Component.get_transform(this);
						if (pUVar1 != null) {
							UnityEngine_Transform.get_position(pUVar1);
							pUVar1 = UnityEngine_Component.get_transform(this);
							if (pUVar1 != null) {
								UnityEngine_Transform.get_forward(pUVar1);
								if (pcRam0000000005e19eb0 == (code *)0x0) {
									pcRam0000000005e19eb0 = (code *)func_0x026009d0(&UNK_01176290 /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
								}
								(*pcRam0000000005e19eb0)(0x3c23d70a,&stack0xffffffffffffffd0);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.length = 0.12;
		this.grabPriority = 10;
		this.grabHapticStrength = 0.25;
		this.steersAim = true;
		this.belowMargin = 0.01;
		this.minPalmUp = 0.2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

