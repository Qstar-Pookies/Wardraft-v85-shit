// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class GunSlide : MonoBehaviour, IHandInteractable, IHandPoseProvider // TypeDefIndex: 116
{
	// Fields
	[SerializeField]
	private Grabbable gun; // 0x20
	[Tooltip("The point on the slide the off hand grabs (rear of the slide).")]
	[SerializeField]
	private Transform grabPoint; // 0x28
	[Tooltip("How far the slide moves back, in meters.")]
	[SerializeField]
	private float travel; // 0x30
	[Tooltip("How fast the slide springs forward when let go (m/s).")]
	[SerializeField]
	private float returnSpeed; // 0x34
	[Range(0.5, 1)]
	[SerializeField]
	private float rackThreshold; // 0x38
	[SerializeField]
	private int grabPriority; // 0x3C
	[Header("Pump / rifle options")]
	[Tooltip("Moves back and forward on every shot (pistol slide, AK carrier + handle). Off for a pump or an AR-style charging handle (they don't move when the gun fires).")]
	[SerializeField]
	private bool cycleOnShot; // 0x40
	[Tooltip("Springs forward by itself when let go. Off for a pump: it stays where your hand leaves it.")]
	[SerializeField]
	private bool springReturn; // 0x41
	[SerializeField]
	[Tooltip("AR-style charging handle: when the bolt locks back on empty, the HANDLE stays forward (the bolt is a separate part, GunBoltVisual).")]
	private bool staysForwardWhenLocked; // 0x42
	[Tooltip("Pump: the hand on it is also the gun's support hand (two-handed aim, lighter recoil, haptics).")]
	[SerializeField]
	private bool actsAsForegrip; // 0x43
	[SerializeField]
	[Tooltip("Grabbable anywhere along this many meters forward of the Grab Point (a pump). 0 = only at the point.")]
	private float grabLength; // 0x44
	[Tooltip("A handle with a knob on EACH side (P90 bar through the receiver): the grab distance is measured to the knob on the hand's side, this many meters out along the Grab Point's right axis. 0 = at the point.")]
	[SerializeField]
	private float grabSideOffset; // 0x48
	[CompilerGenerated]
	private Action PulledBack; // 0x50
	[CompilerGenerated]
	private Action ReturnedForward; // 0x58
	[CompilerGenerated]
	private bool <IsLockedBack>k__BackingField; // 0x60
	public static bool LegacyNetworkDrive; // 0x0
	private HandGrabber hand; // 0x68
	private Vector3 heldLocalPoint; // 0x70
	private bool networkDriven; // 0x7C
	private float networkTarget; // 0x80
	private Vector3 restLocalPosition; // 0x84
	private float offset; // 0x90
	private float handStartAlongBack; // 0x94
	private float offsetAtGrab; // 0x98
	private bool racked; // 0x9C
	private float cycleTime; // 0xA0
	private float cycleDuration; // 0xA4
	private float networkSpeed; // 0xA8
	private float lastNetworkTargetTime; // 0xAC
	private float networkGapAvg; // 0xB0

	// Properties
	public int GrabPriority { get; }
	public HandGrabber Hand { get; }
	public bool IsLockedBack { get; set; }
	public float Offset01 { get; }
	public bool IsNetworkDriven { get; }
	public bool ActsAsForegrip { get; }
	public bool CyclesOnShot { get; }
	public float Travel { get; }
	public Vector3 HeldGunLocalPoint { get; }
	public Vector3 HeldGunLocalPointAtRest { get; }
	public Vector3 GunLocalShift { get; }

	// Methods

	[CompilerGenerated]
	public void add_PulledBack(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.PulledBack;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.PulledBack,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_PulledBack(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.PulledBack;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.PulledBack,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_ReturnedForward(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.ReturnedForward;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.ReturnedForward,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_ReturnedForward(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.ReturnedForward;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.ReturnedForward,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public int get_GrabPriority()
	{
		return this.grabPriority;
	}

	public HandGrabber get_Hand()
	{
		return this.hand;
	}

	[CompilerGenerated]
	public bool get_IsLockedBack()
	{
		return this._IsLockedBack_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsLockedBack(bool value)
	{
		this._IsLockedBack_k__BackingField = value;
		return;
	}

	public float get_Offset01()
	{
		float fVar1;

		fVar1 = 0.0;
		if (0.0 < this.travel) {
			fVar1 = this.offset / this.travel;
		}
		return fVar1;
	}

	public bool get_IsNetworkDriven()
	{
		return this.networkDriven;
	}

	public bool get_ActsAsForegrip()
	{
		return this.actsAsForegrip;
	}

	public bool get_CyclesOnShot()
	{
		return this.cycleOnShot;
	}

	public float get_Travel()
	{
		return this.travel;
	}

	public Vector3 get_HeldGunLocalPoint()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar2;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		if (this.gun != null) {
			pUVar1 = UnityEngine_Component.get_transform(this.gun);
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UVar2 = UnityEngine_Transform.TransformPoint(__this_00,(this.heldLocalPoint).x,(this.heldLocalPoint).y, (this.heldLocalPoint).z);
				fStack_28 = UVar2.z;
				fStack_2c = UVar2.y;
				fStack_30 = UVar2.x;
				if (pUVar1 != null) {
					fStack_38 = 0.0;
					uStack_40 = 0;
					if (pcRam0000000005e1b3c8 == (code *)0x0) {
						pcRam0000000005e1b3c8 = (code *)func_0x026009d0(&UNK_0118a6cb /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b3c8)(pUVar1,&fStack_30,&uStack_40);
					UVar2.z = fStack_38;
					UVar2.x = (float)(undefined4)uStack_40;
					UVar2.y = (float)uStack_40._4_4_;
					return UVar2;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public Vector3 get_HeldGunLocalPointAtRest()
	{
		MethodInfo *method_00;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;

		UVar1 = Wardraft_Weapons_GunSlide.get_HeldGunLocalPoint(this,method);
		UVar2 = Wardraft_Weapons_GunSlide.get_GunLocalShift(this,method_00);
		UVar3.x = UVar1.x - UVar2.x;
		UVar3.y = UVar1.y - UVar2.y;
		UVar3.z = UVar1.z - UVar2.z;
		return UVar3;
	}

	public Vector3 get_GunLocalShift()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;

		if (this.offset == 0.0) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar3.zeroVector).x;
			fVar5 = (pUVar3.zeroVector).y;
			fVar6 = (pUVar3.zeroVector).z;
		}
		else {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_027cc3e8;
			pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 == null) goto LAB_027cc3e8;
				pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
				if (pUVar2 == null) goto LAB_027cc3e8;
				fVar4 = this.offset;
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar7 = UnityEngine_Transform.TransformVector(pUVar2,fVar4 * (pUVar3.backVector).x,fVar4 * (pUVar3.backVector).y, fVar4 * (pUVar3.backVector).z);
				fVar5 = UVar7.z;
				fVar6 = UVar7.y;
				fVar4 = UVar7.x;
			}
			else {
				fVar5 = this.offset;
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.backVector).x * fVar5;
				fVar6 = (pUVar3.backVector).y * fVar5;
				fVar5 = (pUVar3.backVector).z * fVar5;
			}
			if ((this.gun == null) || (pUVar2 = UnityEngine_Component.get_transform(this.gun), pUVar2 == null)) {
		LAB_027cc3e8:
				ThrowNullReferenceException();
			}
			UVar7.y = fVar6;
			UVar7.x = fVar4;
			UVar7.z = fVar5;
			UVar7 = UnityEngine_Transform.InverseTransformVector(pUVar2,UVar7);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		UVar8.y = fVar5;
		UVar8.x = fVar4;
		UVar8.z = fVar6;
		return UVar8;
	}

	private void Awake()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar1;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_localPosition(__this_00);
			(this.restLocalPosition).x = UVar1.x;
			(this.restLocalPosition).y = UVar1.y;
			(this.restLocalPosition).z = UVar1.z;
			return;
		}
		ThrowNullReferenceException();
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

	public bool TryGetGrabDistance(HandGrabber grabbingHand, out float distance)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;

		*distance = 3.4028235e+38;
		bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
		if (bVar1) {
			if (this.gun == null) {
		LAB_027cc678:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
			if (bVar1) {
				if (this.gun == null) goto LAB_027cc678;
				pWVar3 = this.gun._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,grabbingHand);
				if (!bVar1) {
					pWVar3 = this.hand;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
					if (!bVar1) {
						if ((grabbingHand != null) && (pUVar2 = UnityEngine_Component.get_transform(grabbingHand), pUVar2 != null)) {
							UVar7 = UnityEngine_Transform.get_position(pUVar2);
							pUVar2 = UnityEngine_Component.get_transform(grabbingHand);
							if (pUVar2 != null) {
								UVar8 = UnityEngine_Transform.get_position(pUVar2);
								UVar8 = Wardraft_Weapons_GunSlide.ClosestGrabPoint(this,UVar8,method_00);
								fVar6 = UVar7.x - UVar8.x;
								fVar5 = UVar7.y - UVar8.y;
								fVar4 = UVar7.z - UVar8.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								*distance = SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5);
								return true;
							}
						}
						goto LAB_027cc678;
					}
				}
			}
		}
		return false;
	}

	private Vector3 ClosestGrabPoint(Vector3 world)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;

		if (this.grabPoint == null) goto LAB_027cc80c;
		UVar9 = UnityEngine_Transform.get_position(this.grabPoint);
		fVar8 = UVar9.z;
		fVar6 = UVar9.y;
		fVar7 = UVar9.x;
		if (0.0 < this.grabSideOffset) {
			if (this.grabPoint == null) goto LAB_027cc80c;
			UVar9 = UnityEngine_Transform.get_right(this.grabPoint);
			if (this.grabPoint == null) goto LAB_027cc80c;
			UVar10 = UnityEngine_Transform.get_right(this.grabPoint);
			fVar5 = -this.grabSideOffset;
			if (0.0 <= (world.z - fVar8) * UVar10.z + (world.x - fVar7) * UVar10.x + (world.y - fVar6) * UVar10.y) {
				fVar5 = this.grabSideOffset;
			}
			fVar7 = fVar7 + UVar9.x * fVar5;
			fVar6 = fVar6 + UVar9.y * fVar5;
			fVar8 = fVar8 + UVar9.z * fVar5;
		}
		if (0.0 < this.grabLength) {
			if (this.grabPoint == null) {
		LAB_027cc80c:
				ThrowNullReferenceException();
			}
			UVar9 = UnityEngine_Transform.get_forward(this.grabPoint);
			fVar3 = this.grabLength;
			fVar1 = UVar9.x * fVar3;
			fVar2 = UVar9.y * fVar3;
			fVar3 = UVar9.z * fVar3;
			fVar4 = ((world.z - fVar8) * fVar3 + (world.x - fVar7) * fVar1 + (world.y - fVar6) * fVar2) / (fVar3 * fVar3 + fVar1 * fVar1 + fVar2 * fVar2);
			fVar5 = fVar4;
			if (1.0 < fVar4) {
				fVar5 = 1.0;
			}
			if (fVar4 < 0.0) {
				fVar5 = 0.0;
			}
			fVar7 = fVar7 + fVar1 * fVar5;
			fVar6 = fVar6 + fVar2 * fVar5;
			fVar8 = fVar8 + fVar3 * fVar5;
		}
		UVar9.y = fVar6;
		UVar9.x = fVar7;
		UVar9.z = fVar8;
		return UVar9;
	}

	public void BeginInteract(HandGrabber grabbingHand)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		this.hand = grabbingHand;
		func_0x026009b8();
		__this_00 = UnityEngine_Component.get_transform(this);
		if ((grabbingHand != null) && (__this_01 = UnityEngine_Component.get_transform(grabbingHand), __this_01 != null)) {
			UVar3 = UnityEngine_Transform.get_position(__this_01);
			UVar3 = Wardraft_Weapons_GunSlide.ClosestGrabPoint(this,UVar3,method_00);
			if (__this_00 != null) {
				UVar3 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar3);
				bVar1 = this.actsAsForegrip;
				(this.heldLocalPoint).x = UVar3.x;
				(this.heldLocalPoint).y = UVar3.y;
				(this.heldLocalPoint).z = UVar3.z;
				method_01 = extraout_x1;
				if (bVar1 != false) {
					Wardraft_Interaction_HandGrabber.Haptic(grabbingHand,0.25,0.03);
					method_01 = extraout_x1_00;
				}
				fVar2 = Wardraft_Weapons_GunSlide.HandAlongBack(this,method_01);
				this.cycleTime = -1.0;
				this.handStartAlongBack = fVar2;
				this.offsetAtGrab = this.offset;
				if (this._IsLockedBack_k__BackingField != false) {
					this._IsLockedBack_k__BackingField = false;
					this.racked = true;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void EndInteract(HandGrabber releasingHand, Vector3 throwVelocity, Vector3 throwAngularVelocity)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;
		Wardraft_Interaction_HandGrabber_o *x;

		ppWVar4 = &this.hand;
		x = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,releasingHand);
		if (bVar3) {
			*ppWVar4 = 0x0;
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
		return;
	}

	public bool TryGetHandHold(HandGrabber grabbingHand, out HandHold hold)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_HandGrabPoint_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		Wardraft_Interaction_HandHold_o WStack_128;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_f0;
		UnityEngine_Transform_o *pUStack_e8;
		UnityEngine_Vector3_o aUStack_e0 [2];
		float fStack_c8;
		undefined4 uStack_c4;
		Wardraft_Interaction_HandGrabber_o *pWStack_c0;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_b0;
		UnityEngine_Transform_o *pUStack_a8;
		undefined1 auStack_a0 [12];
		float fStack_94;
		undefined8 uStack_90;
		undefined8 uStack_88;
		Wardraft_Interaction_HandGrabber_o *apWStack_80 [2];
		UnityEngine_Vector3_o UStack_70;

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		apWStack_80[0] = 0x0;
		auStack_a0._8_4_ = 0.0;
		fStack_94 = 0.0;
		auStack_a0._0_4_ = 0.0;
		auStack_a0._4_4_ = 0.0;
		uStack_88._0_4_ = 0.0;
		uStack_88._4_4_ = 0;
		uStack_90._0_4_ = 0.0;
		uStack_90._4_4_ = 0.0;
		pUStack_a8 = 0x0;
		pWStack_b0 = 0x0;
		if (this.grabLength <= 0.0) {
			if (this.grabPoint != null) {
				pWVar3 =  UnityEngine_Component.GetComponent<object>(this.grabPoint,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
				if (this.gun != null) {
					Wardraft_Interaction_HandHold.At(&WStack_128,pWVar3,this.grabPoint,this.gun._Holder_k__BackingField);
					pWStack_c0 = WStack_128.anchor;
					aUStack_e0[0].z = WStack_128.localPosition.z;
					aUStack_e0[1].x = WStack_128.localRotation.x;
					aUStack_e0[0].x = WStack_128.localPosition.x;
					aUStack_e0[0].y = WStack_128.localPosition.y;
					fStack_c8 = WStack_128.localRotation.w;
					uStack_c4 = WStack_128._44_4_;
					aUStack_e0[1].y = WStack_128.localRotation.y;
					aUStack_e0[1].z = WStack_128.localRotation.z;
					pUStack_e8 = WStack_128.reference;
					pWStack_f0 = WStack_128.point;
		LAB_027ccc88:
					hold.anchor = WStack_128.anchor;
					*(undefined8 *)&(hold.localPosition).z = WStack_128._24_8_;
					(hold.localPosition).x = WStack_128.localPosition.x;
					(hold.localPosition).y = WStack_128.localPosition.y;
					*(undefined8 *)&(hold.localRotation).w = WStack_128._40_8_;
					(hold.localRotation).y = WStack_128.localRotation.y;
					(hold.localRotation).z = WStack_128.localRotation.z;
					hold.reference = WStack_128.reference;
					hold.point = WStack_128.point;
					func_0x026009b8(hold,0);
					return true;
				}
			}
		}
		else {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar12 = UnityEngine_Transform.TransformPoint(pUVar2,(this.heldLocalPoint).x,(this.heldLocalPoint).y, (this.heldLocalPoint).z);
				if ((Wardraft_Interaction_HandGrabPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Interaction_HandGrabPoint.FindClosest(this,UVar12,&UStack_70);
				auStack_a0._0_4_ = 0.0;
				auStack_a0._4_4_ = 0.0;
				pUStack_a8 = 0x0;
				uStack_90._0_4_ = 0.0;
				uStack_90._4_4_ = 0.0;
				auStack_a0._8_4_ = 0.0;
				fStack_94 = 0.0;
				apWStack_80[0] = 0x0;
				uStack_88._0_4_ = 0.0;
				uStack_88._4_4_ = 0;
				pWStack_b0 = pWVar3;
				func_0x026009b8(&pWStack_b0,pWVar3);
				pUStack_a8 = UnityEngine_Component.get_transform(this);
				func_0x026009b8((ulong)&pWStack_b0 | 8,pUStack_a8);
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar12.z = UStack_70.z;
					UVar12.x = UStack_70.x;
					UVar12.y = UStack_70.y;
					UVar12 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar12);
					auStack_a0._0_8_ = UVar12._0_8_;
					auStack_a0._8_4_ = UVar12.z;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 != null) {
						UVar13 = UnityEngine_Transform.get_rotation(pUVar2);
						UVar13 = UnityEngine_Quaternion.Inverse(UVar13);
						fVar10 = UVar13.w;
						fVar8 = UVar13.z;
						fVar6 = UVar13.y;
						fVar4 = UVar13.x;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
						if (bVar1) {
							if (pWVar3 == null) goto LAB_027cccc4;
							pUVar2 = UnityEngine_Component.get_transform(pWVar3);
						}
						else {
							pUVar2 = this.grabPoint;
						}
						if (pUVar2 != null) {
							UVar13 = UnityEngine_Transform.get_rotation(pUVar2);
							fVar11 = UVar13.w;
							fVar9 = UVar13.z;
							fVar7 = UVar13.y;
							fVar5 = UVar13.x;
							fStack_94 = (fVar6 * fVar9 + fVar10 * fVar5 + fVar4 * fVar11) - fVar8 * fVar7;
							uStack_90._4_4_ = (fVar4 * fVar7 + fVar10 * fVar9 + fVar8 * fVar11) - fVar6 * fVar5;
							uStack_90._0_4_ = (fVar8 * fVar5 + fVar10 * fVar7 + fVar6 * fVar11) - fVar4 * fVar9;
							uStack_88._0_4_ = ((fVar10 * fVar11 - fVar4 * fVar5) - fVar6 * fVar7) - fVar8 * fVar9;
							if (this.gun != null) {
								apWStack_80[0] = this.gun._Holder_k__BackingField;
								func_0x026009b8(apWStack_80);
								WStack_128.anchor = apWStack_80[0];
								WStack_128.localRotation._4_8_ = uStack_90;
								WStack_128._40_8_ = uStack_88;
								WStack_128.localPosition._0_8_ = auStack_a0._0_8_;
								WStack_128._24_8_ = stack0xffffffffffffff68;
								WStack_128.point = pWStack_b0;
								WStack_128.reference = pUStack_a8;
								goto LAB_027ccc88;
							}
						}
					}
				}
			}
		}
		LAB_027cccc4:
		ThrowNullReferenceException();
	}

	public void Cycle(float duration)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *x;

		if (this.cycleOnShot != false) {
			x = this.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (((!bVar1) && (this.networkDriven == false)) && (this._IsLockedBack_k__BackingField == false)) {
				this.cycleTime = 0.0;
				this.cycleDuration = duration;
			}
		}
		return;
	}

	public void LockBack()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *x;

		x = this.hand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((!bVar1) && (this.networkDriven == false)) {
			this.racked = false;
			this._IsLockedBack_k__BackingField = true;
			this.cycleTime = -1.0;
		}
		return;
	}

	public void ReleaseLock()
	{
		if (this._IsLockedBack_k__BackingField != false) {
			this._IsLockedBack_k__BackingField = false;
			this.racked = true;
		}
		return;
	}

	public void SetNetworkDrive(bool driven, float offset01)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		if (((driven) && (this.networkDriven == false)) && (this.cycleTime = -1.0, this._IsLockedBack_k__BackingField != false)) {
			this._IsLockedBack_k__BackingField = false;
			this.racked = true;
		}
		if (offset01 < 0.0) {
			offset01 = 0.0;
		}
		fVar4 = offset01 * this.travel;
		fVar1 = UnityEngine_Time.get_time();
		if (((driven) && (this.networkDriven != false)) && (Wardraft_Weapons_GunSlide.LegacyNetworkDrive == false)) {
			fVar3 = fVar1 - this.lastNetworkTargetTime;
			if (fVar3 < 0.02) {
				fVar3 = 0.02;
			}
			fVar3 = this.networkGapAvg + (fVar3 - this.networkGapAvg) * 0.3;
			this.networkGapAvg = fVar3;
			fVar3 = fVar3 * 1.35;
			if (fVar3 < 0.03) {
				fVar3 = 0.03;
			}
			fVar3 = ABS(fVar4 - this.offset) / fVar3;
			fVar2 = this.travel * 0.5;
			if (fVar3 <= fVar2) {
				fVar3 = fVar2;
			}
			this.networkSpeed = fVar3;
		}
		else {
			this.networkSpeed = this.travel * 30.0;
			this.networkGapAvg = 0.05;
		}
		this.lastNetworkTargetTime = fVar1;
		this.networkDriven = driven;
		this.networkTarget = fVar4;
		return;
	}

	private float HandAlongBack()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar1;

		if (this.gun != null) {
			__this_00 = UnityEngine_Component.get_transform(this.gun);
			if (((this.hand != null) && (__this_01 = UnityEngine_Component.get_transform(this.hand), __this_01 != null)) && (UVar1 = UnityEngine_Transform.get_position(__this_01), __this_00 != null)) {
				UVar1 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar1);
				return -UVar1.z;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Action_o *pSVar3;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Interaction_HandGrabber_o *y;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		ppWVar4 = &this.hand;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			if (this.gun == null) goto LAB_027cd468;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.gun);
			if (bVar1) {
				if (this.gun == null) goto LAB_027cd468;
				pWVar5 = this.gun._Holder_k__BackingField;
				y = *ppWVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar5,y);
				if (!bVar1) goto LAB_027cd058;
			}
			if (*ppWVar4 == null) goto LAB_027cd468;
			Wardraft_Interaction_HandGrabber.ClearHeld(*ppWVar4,this);
			this.hand = 0x0;
			func_0x026009b8(ppWVar4,0);
		}
		LAB_027cd058:
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if ((bVar1) || (this.networkDriven != false)) {
			pWVar5 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar1) {
				fVar9 = this.offsetAtGrab;
				fVar6 = Wardraft_Weapons_GunSlide.HandAlongBack(this,method_00);
				fVar6 = (fVar9 + fVar6) - this.handStartAlongBack;
				fVar10 = 0.0;
				if ((0.0 <= fVar6) && (fVar10 = this.travel, fVar6 <= this.travel)) {
					fVar10 = fVar6;
				}
			}
			else {
				fVar9 = this.offset;
				fVar6 = this.networkTarget;
				if ((Wardraft_Weapons_GunSlide.LegacyNetworkDrive != false) || (fVar11 = this.networkSpeed, fVar11 <= 0.0)) {
					fVar11 = this.travel * 30.0;
				}
				fVar7 = UnityEngine_Time.get_deltaTime();
				fVar10 = fVar11 * fVar7;
				if (fVar6 - fVar9 < 0.0) {
					fVar10 = -(fVar11 * fVar7);
				}
				fVar10 = fVar9 + fVar10;
				if (ABS(fVar6 - fVar9) <= fVar11 * fVar7) {
					fVar10 = fVar6;
				}
				if (this == null) goto LAB_027cd468;
			}
			this.offset = fVar10;
			pWVar5 = this.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if ((bVar1) && (Wardraft_Weapons_GunSlide.LegacyNetworkDrive == false))
			{
				fVar6 = this.offset;
				if (this.offset <= this.networkTarget) {
					fVar6 = this.networkTarget;
				}
			}
			else {
				fVar6 = this.offset;
			}
			if ((this.racked == false) && (this.travel * this.rackThreshold <= fVar6)) {
				pSVar3 = this.PulledBack;
				this.racked = true;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				}
			}
		}
		else if (this._IsLockedBack_k__BackingField == false) {
			fVar6 = this.cycleTime;
			if (0.0 <= fVar6) {
				fVar9 = UnityEngine_Time.get_deltaTime();
				fVar6 = fVar6 + fVar9;
				fVar9 = fVar6 / this.cycleDuration;
				this.cycleTime = fVar6;
				if (0.35 <= fVar9) {
					fVar11 = (fVar9 + -0.35) / -0.65 + 1.0;
					fVar6 = fVar11;
					if (1.0 < fVar11) {
						fVar6 = 1.0;
					}
					if (fVar11 < 0.0) {
						fVar6 = 0.0;
					}
				}
				else {
					fVar6 = fVar9 / 0.35;
				}
				this.offset = this.travel * fVar6;
				if (1.0 <= fVar9) {
					this.cycleTime = -1.0;
					this.offset = 0.0;
				}
			}
			else if (this.springReturn != false) {
				fVar10 = this.offset;
				fVar7 = this.returnSpeed;
				fVar9 = UnityEngine_Time.get_deltaTime();
				fVar11 = fVar7 * fVar9;
				fVar6 = fVar11;
				if (0.0 - fVar10 < 0.0) {
					fVar6 = -(fVar7 * fVar9);
				}
				fVar6 = fVar10 + fVar6;
				if (ABS(0.0 - fVar10) <= fVar11) {
					fVar6 = 0.0;
				}
				goto LAB_027cd248;
			}
		}
		else {
			fVar6 = this.travel;
			fVar11 = this.offset;
			fVar9 = fVar6;
			if (this.staysForwardWhenLocked != false) {
				fVar9 = 0.0;
			}
			fVar7 = UnityEngine_Time.get_deltaTime();
			fVar6 = fVar6 * 40.0;
			fVar8 = fVar6 * fVar7;
			fVar10 = fVar8;
			if (fVar9 - fVar11 < 0.0) {
				fVar10 = -(fVar6 * fVar7);
			}
			fVar6 = fVar11 + fVar10;
			if (ABS(fVar9 - fVar11) <= fVar8) {
				fVar6 = fVar9;
			}
		LAB_027cd248:
			this.offset = fVar6;
		}
		if (this.networkDriven == false) {
		LAB_027cd294:
			fVar6 = this.offset;
		}
		else {
			pWVar5 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if ((!bVar1) || (Wardraft_Weapons_GunSlide.LegacyNetworkDrive != false)) goto LAB_027cd294;
			fVar6 = this.offset;
			if (this.networkTarget <= this.offset) {
				fVar6 = this.networkTarget;
			}
		}
		if (((this.racked != false) && (this._IsLockedBack_k__BackingField == false)) && (fVar6 <= this.travel * 0.05)) {
			pSVar3 = this.ReturnedForward;
			this.racked = false;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			}
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			if (pcRam0000000005e1b338 == (code *)0x0) {
				pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b338)(pUVar2,&stack0xffffffffffffffd0);
			return;
		}
		LAB_027cd468:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.rackThreshold = 0.9;
		this.grabPriority = 10;
		this.cycleOnShot = true;
		this.springReturn = true;
		this.cycleTime = -1.0;
		this.travel = 0.035;
		this.returnSpeed = 1.2;
		this.lastNetworkTargetTime = -1.0;
		this.networkGapAvg = 0.05;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

