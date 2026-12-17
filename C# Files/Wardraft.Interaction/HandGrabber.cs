// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct HandGrabber.SimulatedInput // TypeDefIndex: 666
{
	// Fields
	public float grip; // 0x0
	public float trigger; // 0x4
	public bool primary; // 0x8
	public bool secondary; // 0x9
	public Vector2 stick; // 0xC
}

// Namespace: Wardraft.Interaction
public class HandGrabber : MonoBehaviour // TypeDefIndex: 667
{
	// Fields
	[SerializeField]
	private XRNode handNode; // 0x20
	[Tooltip("How close (meters) the hand must be to an object to grab it.")]
	[SerializeField]
	private float grabRadius; // 0x24
	[Tooltip("Grip value needed to grab / below which the object is released.")]
	[SerializeField]
	private float gripPressThreshold; // 0x28
	[SerializeField]
	private float gripReleaseThreshold; // 0x2C
	[Header("Throwing")]
	[SerializeField]
	private int velocitySamples; // 0x30
	[SerializeField]
	private float maxThrowAngularSpeed; // 0x34
	[CompilerGenerated]
	private IHandInteractable <Held>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <TriggerValue>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <RawTriggerValue>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <GripValue>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <PrimaryButtonPressedThisFrame>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <SecondaryButtonPressedThisFrame>k__BackingField; // 0x4D
	[CompilerGenerated]
	private Vector2 <Thumbstick>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <StickFlickThisFrame>k__BackingField; // 0x58
	[CompilerGenerated]
	private Vector3 <Velocity>k__BackingField; // 0x5C
	[CompilerGenerated]
	private Vector3 <AngularVelocity>k__BackingField; // 0x68
	[CompilerGenerated]
	private Nullable<HandGrabber.SimulatedInput> <Simulated>k__BackingField; // 0x74
	private InputDevice device; // 0x90
	private bool gripHeld; // 0xA0
	private bool primaryWasDown; // 0xA1
	private bool secondaryWasDown; // 0xA2
	private bool stickArmed; // 0xA3
	private const float FlickOn = 0.7;
	private const float FlickReset = 0.35;
	private Vector3[] velocityHistory; // 0xA8
	private Vector3[] angularHistory; // 0xB0
	private int historyIndex; // 0xB8
	private Vector3 lastPosition; // 0xBC
	private Quaternion lastRotation; // 0xC8
	[CompilerGenerated]
	private static bool <InputBlocked>k__BackingField; // 0x0
	private static bool focusFrozen; // 0x1
	private bool triggerRearm; // 0xD8
	private bool wasLoadFrozen; // 0xD9
	public const float RearmBelow = 0.3;
	[CompilerGenerated]
	private bool <TriggerCaptured>k__BackingField; // 0xDA
	public static readonly List<HandGrabber> All; // 0x8
	private Rigidbody playerBody; // 0xE0
	private bool playerBodySearched; // 0xE8
	[CompilerGenerated]
	private int <HapticsSent>k__BackingField; // 0xEC

	// Properties
	public XRNode HandNode { get; }
	public float GrabRadius { get; }
	public IHandInteractable Held { get; set; }
	public float TriggerValue { get; set; }
	public float RawTriggerValue { get; set; }
	public float GripValue { get; set; }
	public bool PrimaryButtonPressedThisFrame { get; set; }
	public bool SecondaryButtonPressedThisFrame { get; set; }
	public Vector2 Thumbstick { get; set; }
	public int StickFlickThisFrame { get; set; }
	public Vector3 Velocity { get; set; }
	public Vector3 AngularVelocity { get; set; }
	public Nullable<HandGrabber.SimulatedInput> Simulated { get; set; }
	public static bool InputBlocked { get; set; }
	public static bool FocusFrozen { get; set; }
	public bool TriggerRearmPending { get; }
	public bool TriggerCaptured { get; set; }
	public int HapticsSent { get; set; }

	// Methods

	public XRNode get_HandNode()
	{
		return this.handNode;
	}

	public float get_GrabRadius()
	{
		return this.grabRadius;
	}

	[CompilerGenerated]
	public IHandInteractable get_Held()
	{
		return this._Held_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Held(IHandInteractable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_IHandInteractable_o **ppWVar4;

		ppWVar4 = &this._Held_k__BackingField;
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

	[CompilerGenerated]
	public float get_TriggerValue()
	{
		return this._TriggerValue_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TriggerValue(float value)
	{
		this._TriggerValue_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_RawTriggerValue()
	{
		return this._RawTriggerValue_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RawTriggerValue(float value)
	{
		this._RawTriggerValue_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_GripValue()
	{
		return this._GripValue_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GripValue(float value)
	{
		this._GripValue_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_PrimaryButtonPressedThisFrame()
	{
		return this._PrimaryButtonPressedThisFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PrimaryButtonPressedThisFrame(bool value)
	{
		this._PrimaryButtonPressedThisFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_SecondaryButtonPressedThisFrame()
	{
		return this._SecondaryButtonPressedThisFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SecondaryButtonPressedThisFrame(bool value)
	{
		this._SecondaryButtonPressedThisFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector2 get_Thumbstick()
	{
		return this._Thumbstick_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Thumbstick(Vector2 value)
	{
		(this._Thumbstick_k__BackingField).x = value.x;
		(this._Thumbstick_k__BackingField).y = value.y;
		return;
	}

	[CompilerGenerated]
	public int get_StickFlickThisFrame()
	{
		return this._StickFlickThisFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_StickFlickThisFrame(int value)
	{
		this._StickFlickThisFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_Velocity()
	{
		return this._Velocity_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Velocity(Vector3 value)
	{
		(this._Velocity_k__BackingField).x = value.x;
		(this._Velocity_k__BackingField).y = value.y;
		(this._Velocity_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_AngularVelocity()
	{
		return this._AngularVelocity_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AngularVelocity(Vector3 value)
	{
		(this._AngularVelocity_k__BackingField).x = value.x;
		(this._AngularVelocity_k__BackingField).y = value.y;
		(this._AngularVelocity_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public Nullable<HandGrabber.SimulatedInput> get_Simulated()
	{
		float fVar1;
		bool bVar2;
		bool bVar3;
		undefined2 uVar4;
		bool bVar5;
		undefined3 uVar6;
		float fVar7;

		fVar1 = (this._Simulated_k__BackingField).value.trigger;
		bVar2 = (this._Simulated_k__BackingField).value.primary;
		bVar3 = (this._Simulated_k__BackingField).value.secondary;
		uVar4 = *(undefined2 *)&(this._Simulated_k__BackingField).value.field_0xa;
		bVar5 = (this._Simulated_k__BackingField).hasValue;
		uVar6 = *(undefined3 *)&(this._Simulated_k__BackingField).field_0x1;
		fVar7 = (this._Simulated_k__BackingField).value.grip;
		(__return_storage_ptr__.value).stick = (this._Simulated_k__BackingField).value.stick;
		(__return_storage_ptr__.value).trigger = fVar1;
		(__return_storage_ptr__.value).primary = bVar2;
		(__return_storage_ptr__.value).secondary = bVar3;
		*(undefined2 *)&(__return_storage_ptr__.value).field_0xa = uVar4;
		__return_storage_ptr__.hasValue = bVar5;
		*(undefined3 *)&__return_storage_ptr__.field_0x1 = uVar6;
		(__return_storage_ptr__.value).grip = fVar7;
		return;
	}

	[CompilerGenerated]
	public void set_Simulated(Nullable<HandGrabber.SimulatedInput> value)
	{
		float fVar1;
		bool bVar2;
		bool bVar3;
		undefined2 uVar4;
		bool bVar5;
		undefined3 uVar6;
		float fVar7;

		fVar1 = (value.value).trigger;
		bVar2 = (value.value).primary;
		bVar3 = (value.value).secondary;
		uVar4 = *(undefined2 *)&(value.value).field_0xa;
		bVar5 = value.hasValue;
		uVar6 = *(undefined3 *)&value.field_0x1;
		fVar7 = (value.value).grip;
		(this._Simulated_k__BackingField).value.stick = (value.value).stick;
		(this._Simulated_k__BackingField).value.trigger = fVar1;
		(this._Simulated_k__BackingField).value.primary = bVar2;
		(this._Simulated_k__BackingField).value.secondary = bVar3;
		*(undefined2 *)&(this._Simulated_k__BackingField).value.field_0xa = uVar4;
		(this._Simulated_k__BackingField).hasValue = bVar5;
		*(undefined3 *)&(this._Simulated_k__BackingField).field_0x1 = uVar6;
		(this._Simulated_k__BackingField).value.grip = fVar7;
		return;
	}

	[CompilerGenerated]
	public static bool get_InputBlocked()
	{
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField;
	}

	[CompilerGenerated]
	public static void set_InputBlocked(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = value;
		return;
	}

	public static bool get_FocusFrozen()
	{
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Interaction_HandGrabber.focusFrozen;
	}

	public static void set_FocusFrozen(bool value)
	{
		Wardraft_Interaction_HandGrabber_c *pWVar1;
		Il2CppObject *x;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_StaticFields *pWVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar3 = Wardraft_Interaction_HandGrabber_TypeInfo.static_fields;
		if (pWVar3.focusFrozen != value) {
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				pWVar3 = Wardraft_Interaction_HandGrabber_TypeInfo.static_fields;
				method = extraout_x1_01;
			}
			pWVar1 = Wardraft_Interaction_HandGrabber_TypeInfo;
			pWVar3.focusFrozen = value;
			if (!value) {
				if ((pWVar1._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar1,method);
					pWVar3 = Wardraft_Interaction_HandGrabber_TypeInfo.static_fields;
				}
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,pWVar3.All,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_48._current, bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						*(undefined1 *)&(((long)x + 0xd8)).klass = 1;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			}
		}
		return;
	}

	public bool get_TriggerRearmPending()
	{
		return this.triggerRearm;
	}

	[CompilerGenerated]
	public bool get_TriggerCaptured()
	{
		return this._TriggerCaptured_k__BackingField;
	}

	[CompilerGenerated]
	public void set_TriggerCaptured(bool value)
	{
		this._TriggerCaptured_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		Wardraft_Interaction_HandGrabber_o **ppWVar6;
		System_Collections_Generic_List_HandGrabber__o *pSVar7;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_array *pWVar8;

		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		pSVar7 = Wardraft_Interaction_HandGrabber.All;
		if (pSVar7 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(pSVar7,this,  Method_System_Collections_Generic_List<HandGrabber>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<HandGrabber>_Add__;
			pSVar7 = Wardraft_Interaction_HandGrabber.All;
			if (pSVar7 != null) {
				pWVar8 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pWVar8 != null) {
					uVar2 = pSVar7._size;
					if (uVar2 < (uint)pWVar8.Length) {
						pSVar7._size = uVar2 + 1;
						ppWVar6 = pWVar8.m_Items + (int)uVar2;
						*ppWVar6 = this;
					}
					else {
						uVar2 = pSVar7._size;
						FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar8 = pSVar7._items;
						pSVar7._size = uVar2 + 1;
						ppWVar6 = pWVar8.m_Items + (int)uVar2;
						*ppWVar6 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppWVar6 >> 0xc & 0x3f);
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
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<HandGrabber>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void DropHeld()
	{
		byte bVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Interaction_IHandInteractable_o **ppWVar4;
		Il2CppObject *pIVar5;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x0;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Object_c *pUVar8;
		ulong uVar9;
		int *piVar10;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;

		this.gripHeld = false;
		ppWVar4 = &this._Held_k__BackingField;
		x = *ppWVar4;
		if (x == null) {
			return;
		}
		*ppWVar4 = 0x0;
		func_0x026009b8(ppWVar4,0);
		bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
		if (((x.klass._2).naturalAligment < bVar1) || ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Component_TypeInfo)) {
			x_00 = 0x0;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			x_00 = 0x0;
			if (bVar3) {
				x_00 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
			}
		}
		fVar21 = (this._AngularVelocity_k__BackingField).x;
		fVar16 = (this._AngularVelocity_k__BackingField).y;
		fVar17 = (this._AngularVelocity_k__BackingField).z;
		fVar18 = this.maxThrowAngularSpeed;
		fVar19 = fVar17 * fVar17 + fVar21 * fVar21 + fVar16 * fVar16;
		if (fVar18 * fVar18 < fVar19) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar19);
			fVar21 = fVar18 * (fVar21 / fVar19);
			fVar16 = fVar18 * (fVar16 / fVar19);
			fVar17 = fVar18 * (fVar17 / fVar19);
		}
		fVar18 = (this._Velocity_k__BackingField).x;
		fVar20 = (this._Velocity_k__BackingField).y;
		fVar19 = (this._Velocity_k__BackingField).z;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar6 = extraout_x1;
		if (bVar3) {
			if (x_00 == null) goto LAB_028692d8;
			pIVar5 = UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			pMVar6 = extraout_x1_00;
			if (pIVar5 == null) {
				UVar22 = UnityEngine_Rigidbody.get_worldCenterOfMass(x_00);
				__this_00 = UnityEngine_Component.get_transform(this);
				if (__this_00 == null) goto LAB_028692d8;
				UVar23 = UnityEngine_Transform.get_position(__this_00);
				fVar11 = UVar22.x - UVar23.x;
				fVar12 = UVar22.y - UVar23.y;
				fVar14 = UVar22.z - UVar23.z;
				fVar18 = fVar18 + (fVar16 * fVar14 - fVar17 * fVar12);
				fVar20 = fVar20 + (fVar17 * fVar11 - fVar21 * fVar14);
				fVar19 = fVar19 + (fVar21 * fVar12 - fVar16 * fVar11);
				pMVar6 = extraout_x1_01;
			}
		}
		UVar22 = Wardraft_Interaction_HandGrabber.BodyVelocity(this,pMVar6);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar6 = (ulong)bVar3;
		fVar11 = 1.0;
		if (bVar3) {
			if (x_00 == null) {
		LAB_028692d8:
				ThrowNullReferenceException();
			}
			fVar11 = UnityEngine_Rigidbody.get_mass(x_00);
			pMVar6 = extraout_x0;
		}
		UVar23.y = fVar20;
		UVar23.x = fVar18;
		UVar23.z = fVar19;
		uVar15 = 0;
		uVar13 = 0;
		UVar22 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity(UVar23,UVar22,fVar11,pMVar6);
		pUVar8 = x.klass;
		uVar2._0_1_ = (pUVar8._2).rank;
		uVar2._1_1_ = (pUVar8._2).minimumAlignment;
		uVar9 = (ulong)uVar2;
		if (uVar9 != 0) {
			piVar10 = &((pUVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
					pVVar7 = &(pUVar8.vtable)._0_Equals + (*piVar10 + 3);
					goto LAB_02869248;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(x,Wardraft_Interaction_IHandInteractable_TypeInfo,3);
		LAB_02869248:
		(*pVVar7.methodPtr) (UVar22.x,CONCAT44(uVar13,UVar22.y),CONCAT44(uVar15,UVar22.z),fVar21,fVar16,fVar17,x, this,pVVar7.method);
		return;
	}

	private void Awake()
	{
		int iVar1;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_array **ppUVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o UVar6;

		iVar1 = this.velocitySamples;
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar1);
		ppUVar4 = &this.velocityHistory;
		*ppUVar4 = pUVar2;
		func_0x026009b8(ppUVar4,pUVar2);
		if (*ppUVar4 != null) {
			pUVar2 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)(*ppUVar4).Length);
			this.angularHistory = pUVar2;
			func_0x026009b8();
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 != null) {
				UVar5 = UnityEngine_Transform.get_position(pUVar3);
				(this.lastPosition).x = UVar5.x;
				(this.lastPosition).y = UVar5.y;
				(this.lastPosition).z = UVar5.z;
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					UVar6 = UnityEngine_Transform.get_rotation(pUVar3);
					(this.lastRotation).x = UVar6.x;
					(this.lastRotation).y = UVar6.y;
					(this.lastRotation).z = UVar6.z;
					(this.lastRotation).w = UVar6.w;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar3;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		int iVar4;
		Wardraft_Interaction_IHandInteractable_o **ppWVar5;
		UnityEngine_Object_o *x;
		float fVar6;
		float fVar7;
		bool abStack_4c [4];
		MethodInfo aMStack_48 [4];
		float fStack_44;

		fStack_44 = 0.0;
		aMStack_48[0] = (MethodInfo)0x0;
		abStack_4c[0] = false;
		ppWVar5 = &this._Held_k__BackingField;
		x = *ppWVar5;
		if (x != null) {
			bVar1 = (UnityEngine_Object_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_Object_TypeInfo)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
					*ppWVar5 = 0x0;
					func_0x026009b8(ppWVar5,0);
				}
			}
		}
		method_02 = aMStack_48;
		Wardraft_Interaction_HandGrabber.ReadInput(this,&fStack_44,(bool *)method_02,abStack_4c,in_x4);
		fVar6 = this._TriggerValue_k__BackingField;
		this._RawTriggerValue_k__BackingField = fVar6;
		if (this._TriggerCaptured_k__BackingField != false) {
			this._TriggerValue_k__BackingField = 0.0;
		}
		if (this.triggerRearm != false) {
			if (0.3 <= fVar6) {
				this._TriggerValue_k__BackingField = 0.0;
				this._RawTriggerValue_k__BackingField = 0.0;
			}
			else {
				this.triggerRearm = false;
			}
		}
		Wardraft_Interaction_HandGrabber.TrackVelocity(this,method_01);
		method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
		pMVar3 = extraout_x1_00;
		if (bVar2) {
			if ((this.gripPressThreshold <= fStack_44) && (this.gripHeld == false)) {
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_01;
				}
				Wardraft_Loading_PlayerReady.RefusedGrabs = Wardraft_Loading_PlayerReady.RefusedGrabs + 1;
			}
		}
		else if (this.wasLoadFrozen != false) {
			this.triggerRearm = true;
		}
		this.wasLoadFrozen = bVar2;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_02;
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false && !bVar2) {
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_03;
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_05;
			}
			if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
				if (this.gripHeld == false) {
					if (this.gripPressThreshold <= fStack_44) {
						this.gripHeld = true;
						Wardraft_Interaction_HandGrabber.TryGrab(this,pMVar3);
					}
				}
				else if (fStack_44 <= this.gripReleaseThreshold) {
					this.gripHeld = false;
					Wardraft_Interaction_HandGrabber.Release(this,true,method_02);
				}
				if (aMStack_48[0] == (MethodInfo)0x0) {
					bVar2 = false;
				}
				else {
					bVar2 = this.primaryWasDown != true;
				}
				this._PrimaryButtonPressedThisFrame_k__BackingField = bVar2;
				this.primaryWasDown = (bool)aMStack_48[0];
				if (abStack_4c[0] == false) {
					bVar2 = false;
				}
				else {
					bVar2 = this.secondaryWasDown == false;
				}
				fVar7 = (this._Thumbstick_k__BackingField).x;
				fVar6 = (this._Thumbstick_k__BackingField).y;
				this._SecondaryButtonPressedThisFrame_k__BackingField = bVar2;
				this.secondaryWasDown = abStack_4c[0];
				this._StickFlickThisFrame_k__BackingField = 0;
				if (this.stickArmed == false) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.35 < SQRT(fVar7 * fVar7 + fVar6 * fVar6)) {
						return;
					}
					this.stickArmed = true;
					return;
				}
				if (ABS(fVar6) < 0.7) {
					return;
				}
				if (ABS(fVar6) <= ABS(fVar7)) {
					return;
				}
				iVar4 = -1;
				if (0.0 < fVar6) {
					iVar4 = 1;
				}
				this._StickFlickThisFrame_k__BackingField = iVar4;
				this.stickArmed = false;
				return;
			}
			if (*ppWVar5 != null) {
				this.gripHeld = false;
				Wardraft_Interaction_HandGrabber.Release(this,false,method_02);
			}
			this._TriggerValue_k__BackingField = 0.0;
			this._StickFlickThisFrame_k__BackingField = 0;
			this.gripHeld = true;
		}
		else {
			this._TriggerValue_k__BackingField = 0.0;
			this._RawTriggerValue_k__BackingField = 0.0;
			this._StickFlickThisFrame_k__BackingField = 0;
		}
		this._PrimaryButtonPressedThisFrame_k__BackingField = false;
		this._SecondaryButtonPressedThisFrame_k__BackingField = false;
		this.primaryWasDown = (bool)aMStack_48[0];
		this.secondaryWasDown = abStack_4c[0];
		return;
	}

	private void ReadInput(out float grip, out bool primaryDown, out bool secondaryDown)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_XR_InputDevice_o UVar3;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_78;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_60;
		UnityEngine_Vector2_o UStack_48;
		float fStack_34;

		__this_00 = &this.device;
		SStack_60.value.stick.x = 0.0;
		SStack_60.value.stick.y = 0.0;
		UStack_48.x = 0.0;
		UStack_48.y = 0.0;
		SStack_60.hasValue = false;
		SStack_60._1_3_ = 0;
		SStack_60.value.grip = 0.0;
		SStack_60.value.trigger = 0.0;
		SStack_60.value.primary = false;
		SStack_60.value.secondary = false;
		SStack_60.value._10_2_ = 0;
		bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
		if (!bVar1) {
			UVar3 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(this.handNode);
			this.device = UVar3;
		}
		*grip = 0.0;
		fStack_34 = 0.0;
		*primaryDown = false;
		*secondaryDown = false;
		UStack_48 = UnityEngine_Vector2.zeroVector;
		bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
		if (bVar1) {
			if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.grip)._name_k__BackingField, grip);
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.trigger)._name_k__BackingField, &fStack_34);
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.primaryButton). _name_k__BackingField,primaryDown);
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.secondaryButton). _name_k__BackingField,secondaryDown);
			UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.primary2DAxis). _name_k__BackingField,&UStack_48);
		}
		uVar2 = (this._Simulated_k__BackingField).hasValue;
		if ((bool)uVar2 != false) {
			SStack_60.value.stick = (this._Simulated_k__BackingField).value.stick;
			SStack_60.value.trigger = (this._Simulated_k__BackingField).value.trigger;
			SStack_60.value.primary = (this._Simulated_k__BackingField).value.primary;
			SStack_60.value.secondary = (this._Simulated_k__BackingField).value.secondary;
			SStack_60.value._10_2_ = *(undefined2 *)&(this._Simulated_k__BackingField).value.field_0xa;
			SStack_60.hasValue = (this._Simulated_k__BackingField).hasValue;
			SStack_60._1_3_ = *(undefined3 *)&(this._Simulated_k__BackingField).field_0x1;
			SStack_60.value.grip = (this._Simulated_k__BackingField).value.grip;
			System_Nullable<HandGrabber_SimulatedInput>.get_Value(&WStack_78,&SStack_60, Method_System_Nullable<HandGrabber_SimulatedInput>_get_Value__);
			*grip = WStack_78.grip;
			*primaryDown = (bool)(WStack_78.primary & 1);
			*secondaryDown = (bool)(WStack_78.secondary & 1);
			UStack_48 = WStack_78.stick;
			fStack_34 = WStack_78.trigger;
		}
		this._Thumbstick_k__BackingField = UStack_48;
		this._TriggerValue_k__BackingField = fStack_34;
		this._GripValue_k__BackingField = *grip;
		return;
	}

	private void TrackVelocity()
	{
		undefined8 *puVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		ulong uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		long lVar10;
		UnityEngine_Vector3_array *pUVar11;
		UnityEngine_Vector3_array **ppUVar12;
		ulong uVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar18;
		float fVar19;
		float fVar20;
		undefined8 uVar21;
		float fVar23;
		float fVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Quaternion_o UVar31;
		UnityEngine_Vector3_o UStack_70;
		float fStack_64;
		float fVar17;
		float fVar22;
		float fVar24;

		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_70.z = 0.0;
		fStack_64 = 0.0;
		fVar14 = UnityEngine_Time.get_deltaTime();
		if (fVar14 <= 0.0) {
			return;
		}
		iVar2 = this.velocitySamples;
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = Wardraft_Rendering_DisplayRate.ScaledFrames(iVar2);
		ppUVar12 = &this.velocityHistory;
		if (*ppUVar12 != null) {
			uVar13 = (ulong)uVar5;
			if (uVar5 != (uint)(*ppUVar12).Length) {
				pUVar6 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,uVar13);
				this.velocityHistory = pUVar6;
				func_0x026009b8(ppUVar12,pUVar6);
				pUVar6 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,uVar13);
				this.angularHistory = pUVar6;
				func_0x026009b8();
				if (0 < (int)uVar5) {
					uVar8 = 0;
					lVar10 = 0x20;
					do {
						pUVar6 = this.velocityHistory;
						if (pUVar6 == null) goto LAB_02869e60;
						if ((uint)pUVar6.Length <= uVar8) goto LAB_02869e5c;
						fVar16 = (this._Velocity_k__BackingField).z;
						puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar10 + -0x20);
						*puVar1 = *(undefined8 *)&this._Velocity_k__BackingField;
						*(float *)(puVar1 + 1) = fVar16;
						pUVar6 = this.angularHistory;
						if (pUVar6 == null) goto LAB_02869e60;
						if ((uint)pUVar6.Length <= uVar8) goto LAB_02869e5c;
						fVar16 = (this._AngularVelocity_k__BackingField).z;
						uVar8 = uVar8 + 1;
						puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar10 + -0x20);
						lVar10 = lVar10 + 0xc;
						*puVar1 = *(undefined8 *)&this._AngularVelocity_k__BackingField;
						*(float *)(puVar1 + 1) = fVar16;
					} while (uVar13 != uVar8);
				}
				this.historyIndex = 0;
			}
			pUVar7 = UnityEngine_Component.get_transform(this);
			if (pUVar7 != null) {
				UVar30 = UnityEngine_Transform.get_position(pUVar7);
				uVar28 = (this.lastPosition).x;
				uVar29 = (this.lastPosition).y;
				fVar16 = (this.lastPosition).z;
				pUVar7 = UnityEngine_Component.get_transform(this);
				if (pUVar7 != null) {
					UVar31 = UnityEngine_Transform.get_rotation(pUVar7);
					fVar24 = UVar31.w;
					fVar22 = UVar31.z;
					fVar17 = UVar31.y;
					fVar19 = UVar31.x;
					UVar31 = UnityEngine_Quaternion.Inverse(this.lastRotation);
					fVar25 = UVar31.w;
					fVar23 = UVar31.z;
					fVar18 = UVar31.y;
					fVar20 = UVar31.x;
					UVar31.x = (fVar17 * fVar23 + fVar24 * fVar20 + fVar19 * fVar25) - fVar22 * fVar18;
					UVar31.y = (fVar22 * fVar20 + fVar24 * fVar18 + fVar17 * fVar25) - fVar19 * fVar23;
					UVar31.z = (fVar19 * fVar18 + fVar24 * fVar23 + fVar22 * fVar25) - fVar17 * fVar20;
					UVar31.w = ((fVar24 * fVar25 - fVar19 * fVar20) - fVar17 * fVar18) - fVar22 * fVar23;
					UnityEngine_Quaternion.Internal_ToAxisAngleRad(UVar31,&UStack_70,&fStack_64);
					fVar19 = fStack_64 * 57.29578;
					fStack_64 = fVar19 + -360.0;
					if (fVar19 <= 180.0) {
						fStack_64 = fVar19;
					}
					if (ABS(UStack_70.x) == INFINITY) {
						pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar19 = (pUVar9.zeroVector).x;
						uVar21._0_4_ = (pUVar9.zeroVector).y;
						uVar21._4_4_ = (pUVar9.zeroVector).z;
					}
					else {
						fVar20 = (fStack_64 * 0.017453292) / fVar14;
						fVar19 = UStack_70.x * fVar20;
						uVar21 = CONCAT44(UStack_70.z * fVar20,UStack_70.y * fVar20);
					}
					pUVar6 = this.velocityHistory;
					if (pUVar6 != null) {
						uVar5 = this.historyIndex;
						if ((uint)pUVar6.Length <= uVar5) {
		LAB_02869e5c:
							ThrowIndexOutOfRangeException();
						}
						pUVar6[(int)uVar5].x = (UVar30.x - (float)uVar28) / fVar14;
						pUVar6[(int)uVar5].y = (UVar30.y - (float)uVar29) / fVar14;
						pUVar6[(int)uVar5].z = (UVar30.z - fVar16) / fVar14;
						pUVar6 = this.angularHistory;
						if (pUVar6 != null) {
							uVar5 = this.historyIndex;
							if ((uint)pUVar6.Length <= uVar5) goto LAB_02869e5c;
							pUVar6[(int)uVar5].x = fVar19;
							pUVar6[(int)uVar5].y = (float)(int)uVar21;
							pUVar6[(int)uVar5].z = (float)(int)((ulong)uVar21 >> 0x20);
							if (*ppUVar12 != null) {
								iVar3 = (int)(*ppUVar12).Length;
								iVar2 = this.historyIndex + 1;
								iVar4 = 0;
								if (iVar3 != 0) {
									iVar4 = iVar2 / iVar3;
								}
								this.historyIndex = iVar2 - iVar4 * iVar3;
								pUVar6 = *ppUVar12;
								if (pUVar6 != null) {
									pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar5 = (uint)pUVar6.Length;
									uVar15._0_4_ = (pUVar9.zeroVector).x;
									uVar15._4_4_ = (pUVar9.zeroVector).y;
									fVar16 = (pUVar9.zeroVector).z;
									uVar21 = uVar15;
									fVar14 = fVar16;
									if (0 < (long)((ulong)uVar5 << 0x20)) {
										lVar10 = 0;
										uVar13 = 0;
										do {
											if (uVar5 <= uVar13) goto LAB_02869e5c;
											pUVar11 = this.angularHistory;
											if (pUVar11 == null) goto LAB_02869e60;
											if ((uint)pUVar11.Length <= uVar13) goto LAB_02869e5c;
											uVar26 = *(undefined8 *)((long)&pUVar6[0].x + lVar10);
											uVar27 = *(undefined8 *)((long)&pUVar11[0].x + lVar10);
											uVar13 = uVar13 + 1;
											uVar21 = CONCAT44((float)((ulong)uVar21 >> 0x20) + (float)((ulong)uVar26 >> 0x20),(float)uVar21 + (float)uVar26);
											fVar14 = fVar14 + *(float *)((long)&pUVar6[0].z + lVar10);
											uVar15 = CONCAT44((float)((ulong)uVar15 >> 0x20) + (float)((ulong)uVar27 >> 0x20),(float)uVar15 + (float)uVar27);
											fVar16 = fVar16 + *(float *)((long)&pUVar11[0].z + lVar10);
											lVar10 = lVar10 + 0xc;
										} while ((long)uVar13 < (long)(int)uVar5);
									}
									fVar19 = (float)(int)uVar5;
									pUVar6 = this.angularHistory;
									(this._Velocity_k__BackingField).x = (float)uVar21 / fVar19;
									(this._Velocity_k__BackingField).y = (float)((ulong)uVar21 >> 0x20) / fVar19;
									(this._Velocity_k__BackingField).z = fVar14 / fVar19;
									if (pUVar6 != null) {
										fVar14 = (float)(int)pUVar6.Length;
										(this._AngularVelocity_k__BackingField).x = (float)uVar15 / fVar14;
										(this._AngularVelocity_k__BackingField).y = (float)((ulong)uVar15 >> 0x20) / fVar14;
										(this._AngularVelocity_k__BackingField).z = fVar16 / fVar14;
										pUVar7 = UnityEngine_Component.get_transform(this);
										if (pUVar7 != null) {
											UVar30 = UnityEngine_Transform.get_position(pUVar7);
											(this.lastPosition).x = UVar30.x;
											(this.lastPosition).y = UVar30.y;
											(this.lastPosition).z = UVar30.z;
											pUVar7 = UnityEngine_Component.get_transform(this);
											if (pUVar7 != null) {
												UVar31 = UnityEngine_Transform.get_rotation(pUVar7);
												(this.lastRotation).x = UVar31.x;
												(this.lastRotation).y = UVar31.y;
												(this.lastRotation).z = UVar31.z;
												(this.lastRotation).w = UVar31.w;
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
		}
		LAB_02869e60:
		ThrowNullReferenceException();
	}

	private void TryGrab()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		undefined8 *puVar9;
		long *plVar10;
		Wardraft_Interaction_IHandInteractable_o *pWVar11;
		VirtualInvokeData *pVVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		long lVar13;
		Wardraft_Interaction_IHandInteractable_c *pWVar14;
		ulong uVar15;
		int *piVar16;
		Wardraft_Interaction_IHandInteractable_o **ppWVar17;
		System_Collections_Generic_List_IHandInteractable__o *pSVar18;
		Wardraft_Interaction_IHandInteractable_o *pWVar19;
		float fVar20;
		float fStack_54;

		fStack_54 = 0.0;
		ppWVar17 = &this._Held_k__BackingField;
		if (*ppWVar17 != null) {
			return;
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar6 = Wardraft_Interaction_HandZones.TryGrab(this,method);
		if (bVar6) {
			return;
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar18 = Wardraft_Interaction_InteractableRegistry.items;
		lVar13 = *(long *)pSVar18;
		uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
		if (uVar15 != 0) {
			piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_IHandInteractable__c **)(piVar16 + -2) == System_Collections_Generic_IEnumerable<IHandInteractable>_TypeInfo) {
					puVar9 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
					goto LAB_02869fc8;
				}
				uVar15 = uVar15 - 1;
				piVar16 = piVar16 + 4;
			} while (uVar15 != 0);
		}
		puVar9 = (undefined8 *) func_0x025e35b8(pSVar18, System_Collections_Generic_IEnumerable<IHandInteractable>_TypeInfo,0);
		LAB_02869fc8:
		plVar10 = (long *)(*(code *)*puVar9)(pSVar18,puVar9[1]);
		iVar8 = -0x80000000;
		pWVar19 = 0x0;
		fVar20 = 3.4028235e+38;
		LAB_0286a004:
		do {
			lVar13 = *plVar10;
			uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar15 != 0) {
				piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar16 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar9 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
						goto LAB_0286a050;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			puVar9 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0286a050:
			uVar15 = (*(code *)*puVar9)(plVar10,puVar9[1]);
			if ((uVar15 & 1) == 0) {
				if (plVar10 == (long *)0x0) goto LAB_0286a2d8;
				lVar13 = *plVar10;
				uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
				if (uVar15 == 0) goto LAB_0286a2b0;
				piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				goto LAB_0286a298;
			}
			lVar13 = *plVar10;
			uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar15 != 0) {
				piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_IHandInteractable__c **)(piVar16 + -2) == System_Collections_Generic_IEnumerator<IHandInteractable>_TypeInfo) {
						puVar9 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
						goto LAB_0286a0ac;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			puVar9 = (undefined8 *) func_0x025e35b8(plVar10, System_Collections_Generic_IEnumerator<IHandInteractable>_TypeInfo,0);
		LAB_0286a0ac:
			pWVar11 = (*(code *)*puVar9)(plVar10,puVar9[1]);
			pWVar14 = pWVar11.klass;
			uVar1._0_1_ = (pWVar14._2).rank;
			uVar1._1_1_ = (pWVar14._2).minimumAlignment;
			uVar15 = (ulong)uVar1;
			if (uVar15 != 0) {
				piVar16 = &((pWVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
						pVVar12 = pWVar14.vtable + (*piVar16 + 1);
						goto LAB_0286a110;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Interaction_IHandInteractable_TypeInfo,1);
		LAB_0286a110:
			uVar15 = (*pVVar12.methodPtr)(pWVar11,this,&fStack_54,pVVar12.method);
		} while (((uVar15 & 1) == 0) || (this.grabRadius < fStack_54));
		pWVar14 = pWVar11.klass;
		uVar2._0_1_ = (pWVar14._2).rank;
		uVar2._1_1_ = (pWVar14._2).minimumAlignment;
		uVar15 = (ulong)uVar2;
		if (uVar15 != 0) {
			piVar16 = &((pWVar14._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
					pVVar12 = pWVar14.vtable + *piVar16;
					goto LAB_0286a184;
				}
				uVar15 = uVar15 - 1;
				piVar16 = piVar16 + 4;
			} while (uVar15 != 0);
		}
		pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Interaction_IHandInteractable_TypeInfo,0);
		LAB_0286a184:
		iVar7 = (*pVVar12.methodPtr)(pWVar11,pVVar12.method);
		if (iVar7 <= iVar8) {
			pWVar14 = pWVar11.klass;
			uVar3._0_1_ = (pWVar14._2).rank;
			uVar3._1_1_ = (pWVar14._2).minimumAlignment;
			uVar15 = (ulong)uVar3;
			if (uVar15 != 0) {
				piVar16 = &((pWVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
						pVVar12 = pWVar14.vtable + *piVar16;
						goto LAB_0286a1e4;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Interaction_IHandInteractable_TypeInfo,0);
		LAB_0286a1e4:
			iVar7 = (*pVVar12.methodPtr)(pWVar11,pVVar12.method);
			if ((iVar7 != iVar8) || (fVar20 <= fStack_54)) goto LAB_0286a004;
		}
		pWVar14 = pWVar11.klass;
		uVar4._0_1_ = (pWVar14._2).rank;
		uVar4._1_1_ = (pWVar14._2).minimumAlignment;
		uVar15 = (ulong)uVar4;
		if (uVar15 != 0) {
			piVar16 = &((pWVar14._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
					pVVar12 = pWVar14.vtable + *piVar16;
					goto LAB_0286a250;
				}
				uVar15 = uVar15 - 1;
				piVar16 = piVar16 + 4;
			} while (uVar15 != 0);
		}
		pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Interaction_IHandInteractable_TypeInfo,0);
		LAB_0286a250:
		iVar8 = (*pVVar12.methodPtr)(pWVar11,pVVar12.method);
		pWVar19 = pWVar11;
		fVar20 = fStack_54;
		goto LAB_0286a004;
		while( true ) {
			uVar15 = uVar15 - 1;
			piVar16 = piVar16 + 4;
			if (uVar15 == 0) break;
		LAB_0286a298:
			if (*(System_IDisposable_c **)(piVar16 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
				goto LAB_0286a2cc;
			}
		}
		LAB_0286a2b0:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_0286a2cc:
		(*(code *)*puVar9)(plVar10,puVar9[1]);
		LAB_0286a2d8:
		if (pWVar19 != null) {
			*ppWVar17 = pWVar19;
			func_0x026009b8(ppWVar17,pWVar19);
			pWVar14 = pWVar19.klass;
			uVar5._0_1_ = (pWVar14._2).rank;
			uVar5._1_1_ = (pWVar14._2).minimumAlignment;
			uVar15 = (ulong)uVar5;
			if (uVar15 != 0) {
				piVar16 = &((pWVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
						pVVar12 = pWVar14.vtable + (*piVar16 + 2);
						goto LAB_0286a354;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar19,Wardraft_Interaction_IHandInteractable_TypeInfo,2);
		LAB_0286a354:
			(*pVVar12.methodPtr)(pWVar19,this,pVVar12.method);
		}
		return;
	}

	public bool HeldGunPartInReach()
	{
		byte bVar1;
		ushort uVar2;
		Il2CppObject *x;
		int iVar3;
		byte bVar4;
		bool bVar5;
		UnityEngine_Transform_o *pUVar6;
		undefined8 *puVar7;
		long *plVar8;
		UnityEngine_Object_o *pUVar9;
		Wardraft_Weapons_Gun_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *x_00;
		VirtualInvokeData *pVVar10;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		long lVar11;
		UnityEngine_Object_c *pUVar12;
		ulong uVar13;
		int *piVar14;
		System_Collections_Generic_List_IHandInteractable__o *pSVar15;
		UnityEngine_Object_o *pUVar16;
		int iVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		float fStack_94;

		fStack_94 = 0.0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 != null) {
			UVar21 = UnityEngine_Transform.get_position(pUVar6);
			if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Interaction_InteractableRegistry.items;
			if (pSVar15 != null) {
				lVar11 = *(long *)pSVar15;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_IHandInteractable__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<IHandInteractable>_TypeInfo) {
							puVar7 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_0286a7c8;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar7 = (undefined8 *) func_0x025e35b8(pSVar15, System_Collections_Generic_IEnumerable<IHandInteractable>_TypeInfo,0);
		LAB_0286a7c8:
				plVar8 = (long *)(*(code *)*puVar7)(pSVar15,puVar7[1]);
				do {
					do {
						do {
							do {
								do {
									do {
										lVar11 = *plVar8;
										uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
										if (uVar13 != 0) {
											piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
											do {
												if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
													puVar7 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
													goto LAB_0286a858;
												}
												uVar13 = uVar13 - 1;
												piVar14 = piVar14 + 4;
											} while (uVar13 != 0);
										}
										puVar7 = (undefined8 *) func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0286a858:
										bVar4 = (*(code *)*puVar7)(plVar8,puVar7[1]);
										if ((bVar4 & 1) == 0) {
											bVar4 = 0;
											iVar17 = 5;
											iVar3 = 5;
											bVar1 = 0;
											if (plVar8 == (long *)0x0) goto LAB_0286aa80;
											goto LAB_0286aa20;
										}
										lVar11 = *plVar8;
										uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
										if (uVar13 != 0) {
											piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
											do {
												if (*(System_Collections_Generic_IEnumerator_IHandInteractable__c **) (piVar14 + -2) == System_Collections_Generic_IEnumerator<IHandInteractable>_TypeInfo) {
													puVar7 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
													goto LAB_0286a8b8;
												}
												uVar13 = uVar13 - 1;
												piVar14 = piVar14 + 4;
											} while (uVar13 != 0);
										}
										puVar7 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<IHandInteractable>_TypeInfo,0);
		LAB_0286a8b8:
										pUVar9 = (*(code *)*puVar7)(plVar8,puVar7[1]);
									} while (pUVar9 == null);
									bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
								} while (((pUVar9.klass._2).naturalAligment < bVar1) || ((pUVar9.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Component_TypeInfo));
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Equality(pUVar9,null);
							} while (bVar5);
							__this_00 =  UnityEngine_Component.GetComponentInParent<object>(pUVar9,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(__this_00,null);
						} while (bVar5);
						x_00 = Wardraft_Weapons_Gun.get_Holder(__this_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(x_00,null);
					} while (bVar5);
					pUVar12 = pUVar9.klass;
					uVar2._0_1_ = (pUVar12._2).rank;
					uVar2._1_1_ = (pUVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar2;
					if (uVar13 != 0) {
						piVar14 = &((pUVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
								pVVar10 = &(pUVar12.vtable)._0_Equals + (*piVar14 + 1);
								goto LAB_0286a9d8;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pUVar9,Wardraft_Interaction_IHandInteractable_TypeInfo,1);
		LAB_0286a9d8:
					uVar13 = (*pVVar10.methodPtr)(pUVar9,this,&fStack_94,pVVar10.method);
				} while (((uVar13 & 1) == 0) || (this.grabRadius < fStack_94));
				iVar17 = 4;
				iVar3 = 4;
				bVar1 = bVar4;
				if (plVar8 != (long *)0x0) {
		LAB_0286aa20:
					bVar4 = bVar1;
					iVar17 = iVar3;
					lVar11 = *plVar8;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
								puVar7 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_0286aa74;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_0286aa74:
					(*(code *)*puVar7)(plVar8,puVar7[1]);
				}
		LAB_0286aa80:
				if ((iVar17 == 5) || (iVar17 == 0)) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Interaction_HandGrabber.All;
					if (__this_01 == null) goto LAB_0286ad9c;
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_c0._index = SStack_d8._index;
					SStack_c0._version = SStack_d8._version;
					SStack_c0._list = SStack_d8._list;
					SStack_c0._current = SStack_d8._current;
					do {
						do {
							do {
								bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
								x = SStack_c0._current;
								if (!bVar5) {
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
									bVar4 = 0;
									goto LAB_0286ad50;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar5) {
									pUVar16 = (((long)x + 0x30)).monitor;
									pUVar9 = 0x0;
									if (pUVar16 != null) {
										bVar4 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
										if ((bVar4 <= (pUVar16.klass._2).naturalAligment) && ((pUVar16.klass._2).typeHierarchy[(ulong)bVar4 - 1] == UnityEngine_Component_TypeInfo)) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = UnityEngine_Object.op_Inequality(pUVar16,null);
											if (bVar5) {
												pUVar9 =  UnityEngine_Component.GetComponentInParent<object>(pUVar16,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
												goto LAB_0286aba4;
											}
										}
										goto LAB_0286aba0;
									}
								}
								else {
		LAB_0286aba0:
									pUVar9 = 0x0;
								}
		LAB_0286aba4:
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Equality(pUVar9,null);
							} while (bVar5);
							pUVar12 = pUVar9[2].klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar12,null);
							if (bVar5) {
								pUVar6 = UnityEngine_Component.get_transform(pUVar9[2].klass);
								UVar22 = UnityEngine_Transform.get_position(pUVar6);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar18 = UVar22.x - UVar21.x;
								fVar19 = UVar22.y - UVar21.y;
								fVar20 = UVar22.z - UVar21.z;
								if (SQRT(fVar20 * fVar20 + fVar18 * fVar18 + fVar19 * fVar19) <= this.grabRadius * 1.5) goto LAB_0286ad1c;
							}
							pUVar16 = pUVar9[4].m_CachedPtr;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar16,null);
						} while (!bVar5);
						pUVar6 = UnityEngine_Component.get_transform(pUVar9[4].m_CachedPtr);
						UVar22 = UnityEngine_Transform.get_position(pUVar6);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar18 = UVar22.x - UVar21.x;
						fVar19 = UVar22.y - UVar21.y;
						fVar20 = UVar22.z - UVar21.z;
					} while (this.grabRadius * 1.5 < SQRT(fVar20 * fVar20 + fVar18 * fVar18 + fVar19 * fVar19));
		LAB_0286ad1c:
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					bVar4 = 1;
				}
		LAB_0286ad50:
				return (bool)(bVar4 & 1);
			}
		}
		LAB_0286ad9c:
		ThrowNullReferenceException();
	}

	private void Release(bool allowZones = True)
	{
		byte bVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Interaction_IHandInteractable_o **ppWVar4;
		Il2CppObject *pIVar5;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x0;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Object_c *pUVar8;
		ulong uVar9;
		int *piVar10;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;

		ppWVar4 = &this._Held_k__BackingField;
		x = *ppWVar4;
		if (x == null) {
			return;
		}
		*ppWVar4 = 0x0;
		func_0x026009b8(ppWVar4,0);
		if (allowZones) {
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Interaction_HandZones.TryRelease(this,x,method);
			if (bVar3) {
				return;
			}
		}
		bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
		if (((x.klass._2).naturalAligment < bVar1) || ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Component_TypeInfo)) {
			x_00 = 0x0;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			x_00 = 0x0;
			if (bVar3) {
				x_00 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
			}
		}
		fVar21 = (this._AngularVelocity_k__BackingField).x;
		fVar16 = (this._AngularVelocity_k__BackingField).y;
		fVar17 = (this._AngularVelocity_k__BackingField).z;
		fVar18 = this.maxThrowAngularSpeed;
		fVar19 = fVar17 * fVar17 + fVar21 * fVar21 + fVar16 * fVar16;
		if (fVar18 * fVar18 < fVar19) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar19);
			fVar21 = fVar18 * (fVar21 / fVar19);
			fVar16 = fVar18 * (fVar16 / fVar19);
			fVar17 = fVar18 * (fVar17 / fVar19);
		}
		fVar18 = (this._Velocity_k__BackingField).x;
		fVar20 = (this._Velocity_k__BackingField).y;
		fVar19 = (this._Velocity_k__BackingField).z;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar6 = extraout_x1;
		if (bVar3) {
			if (x_00 == null) goto LAB_028692d8;
			pIVar5 = UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			pMVar6 = extraout_x1_00;
			if (pIVar5 == null) {
				UVar22 = UnityEngine_Rigidbody.get_worldCenterOfMass(x_00);
				__this_00 = UnityEngine_Component.get_transform(this);
				if (__this_00 == null) goto LAB_028692d8;
				UVar23 = UnityEngine_Transform.get_position(__this_00);
				fVar11 = UVar22.x - UVar23.x;
				fVar12 = UVar22.y - UVar23.y;
				fVar14 = UVar22.z - UVar23.z;
				fVar18 = fVar18 + (fVar16 * fVar14 - fVar17 * fVar12);
				fVar20 = fVar20 + (fVar17 * fVar11 - fVar21 * fVar14);
				fVar19 = fVar19 + (fVar21 * fVar12 - fVar16 * fVar11);
				pMVar6 = extraout_x1_01;
			}
		}
		UVar22 = Wardraft_Interaction_HandGrabber.BodyVelocity(this,pMVar6);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar6 = (ulong)bVar3;
		fVar11 = 1.0;
		if (bVar3) {
			if (x_00 == null) {
		LAB_028692d8:
				ThrowNullReferenceException();
			}
			fVar11 = UnityEngine_Rigidbody.get_mass(x_00);
			pMVar6 = extraout_x0;
		}
		UVar23.y = fVar20;
		UVar23.x = fVar18;
		UVar23.z = fVar19;
		uVar15 = 0;
		uVar13 = 0;
		UVar22 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity(UVar23,UVar22,fVar11,pMVar6);
		pUVar8 = x.klass;
		uVar2._0_1_ = (pUVar8._2).rank;
		uVar2._1_1_ = (pUVar8._2).minimumAlignment;
		uVar9 = (ulong)uVar2;
		if (uVar9 != 0) {
			piVar10 = &((pUVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
					pVVar7 = &(pUVar8.vtable)._0_Equals + (*piVar10 + 3);
					goto LAB_02869248;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(x,Wardraft_Interaction_IHandInteractable_TypeInfo,3);
		LAB_02869248:
		(*pVVar7.methodPtr) (UVar22.x,CONCAT44(uVar13,UVar22.y),CONCAT44(uVar15,UVar22.z),fVar21,fVar16,fVar17,x, this,pVVar7.method);
		return;
	}

	private Vector3 BodyVelocity()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Rigidbody_o *pUVar3;
		MethodInfo *extraout_x1_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Object_o *x;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if (this.playerBodySearched == false) {
			this.playerBodySearched = true;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_0286b25c;
			pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			pUVar3 = 0x0;
			if (bVar1) {
				pUVar2 = UnityEngine_Component.get_transform(this);
				if ((pUVar2 == null) || (pUVar2 = UnityEngine_Transform.get_parent(pUVar2), pUVar2 == null)) goto LAB_0286b25c;
				pUVar3 =  UnityEngine_Component.GetComponentInParent<object>(pUVar2,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
			}
			this.playerBody = pUVar3;
			func_0x026009b8();
			method = extraout_x1_00;
		}
		x = this.playerBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.playerBody == null) {
		LAB_0286b25c:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.playerBody);
			if (!bVar1) {
				if (this.playerBody == null) goto LAB_0286b25c;
				UVar8 = UnityEngine_Rigidbody.get_velocity(this.playerBody);
				fVar7 = UVar8.z;
				fVar6 = UVar8.y;
				fVar5 = UVar8.x;
				goto LAB_0286b250;
			}
		}
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar5 = (pUVar4.zeroVector).x;
		fVar6 = (pUVar4.zeroVector).y;
		fVar7 = (pUVar4.zeroVector).z;
		LAB_0286b250:
		UVar8.y = fVar6;
		UVar8.x = fVar5;
		UVar8.z = fVar7;
		return UVar8;
	}

	public void ForceGrab(IHandInteractable item)
	{
		ushort uVar1;
		Wardraft_Interaction_IHandInteractable_o **ppWVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Interaction_IHandInteractable_c *pWVar4;
		ulong uVar5;
		int *piVar6;

		if (item != null) {
			ppWVar2 = &this._Held_k__BackingField;
			if (*ppWVar2 == null) {
				*ppWVar2 = item;
				func_0x026009b8(ppWVar2,item);
				pWVar4 = item.klass;
				uVar1._0_1_ = (pWVar4._2).rank;
				uVar1._1_1_ = (pWVar4._2).minimumAlignment;
				uVar5 = (ulong)uVar1;
				if (uVar5 != 0) {
					piVar6 = &((pWVar4._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
							pVVar3 = pWVar4.vtable + (*piVar6 + 2);
							goto LAB_02868100;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				pVVar3 = (VirtualInvokeData *) func_0x025e35b8(item,Wardraft_Interaction_IHandInteractable_TypeInfo,2);
		LAB_02868100:
				(*pVVar3.methodPtr)(item,this,pVVar3.method);
				return;
			}
		}
		return;
	}

	public void ClearHeld(IHandInteractable item)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_IHandInteractable_o **ppWVar4;

		ppWVar4 = &this._Held_k__BackingField;
		if (*ppWVar4 != item) {
			return;
		}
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

	public void Haptic(float amplitude, float duration)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *extraout_x1;
		UnityEngine_XR_InputDevice_o UVar2;

		method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
		if (bVar1) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
		}
		else {
			__this_00 = &this.device;
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (!bVar1) {
				UVar2 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(this.handNode);
				this.device = UVar2;
			}
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (bVar1) {
				UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,amplitude,duration);
			}
			this._HapticsSent_k__BackingField = this._HapticsSent_k__BackingField + 1;
		}
		return;
	}

	[CompilerGenerated]
	public int get_HapticsSent()
	{
		return this._HapticsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HapticsSent(int value)
	{
		this._HapticsSent_k__BackingField = value;
		return;
	}

	public void .ctor()
	{
		this.handNode = 5;
		this.gripReleaseThreshold = 0.35;
		this.velocitySamples = 6;
		this.maxThrowAngularSpeed = 15.0;
		this.grabRadius = 0.1;
		this.gripPressThreshold = 0.55;
		this.stickArmed = true;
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
		System_Collections_Generic_List_HandGrabber__o *this;
		System_Collections_Generic_List_HandGrabber__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<HandGrabber>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<HandGrabber>__ctor__);
		ppSVar4 = &Wardraft_Interaction_HandGrabber.All;
		*ppSVar4 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

