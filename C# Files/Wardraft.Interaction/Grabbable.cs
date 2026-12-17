// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[RequireComponent(typeof(Rigidbody))]
public class Grabbable : MonoBehaviour, IHandInteractable, IHandPoseProvider // TypeDefIndex: 665
{
	// Fields
	[SerializeField]
	[Tooltip("Optional. If set, the object snaps so this point lines up with the hand (e.g. a gun grip). If empty, the object is held wherever you grabbed it.")]
	private Transform snapPoint; // 0x20
	[SerializeField]
	[Tooltip("Optional. Snap point for the LEFT hand (empty = Snap Point for both hands). RULE for loose items (mags, shells, ...): the ITEM snaps into the hand's grip, the hand stays exactly at the controller: put each snap point where that hand's grip is and leave its Hand Grab Point offsets at zero.")]
	private Transform leftSnapPoint; // 0x28
	[SerializeField]
	private int grabPriority; // 0x30
	[Tooltip("Optional. Only these colliders count for grabbing (e.g. a gun's grip), so the object is only picked up when the hand is on them. Empty = all of this object's colliders.")]
	[SerializeField]
	private Collider[] grabZones; // 0x38
	[Tooltip("Can the other hand take this out of the hand holding it? Off for guns: to switch hands, drop it and pick it back up (the free hand grabs nearby mags etc. instead).")]
	[SerializeField]
	private bool allowHandToHandSwap; // 0x40
	[Tooltip("Limits how fast physics pushes this object out of walls/tables (stops it from shooting off).")]
	[SerializeField]
	private float maxDepenetrationVelocity; // 0x44
	[SerializeField]
	[Tooltip("What this item sounds like when it hits something (dropped, thrown, ejected). The sound also depends on the surface it hits. Clips + volumes: Assets/Resources/ItemImpactAudio.asset. None = silent.")]
	private ItemSoundType impactSound; // 0x48
	[CompilerGenerated]
	private HandGrabber <Holder>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <CanBeGrabbed>k__BackingField; // 0x58
	public Func<HandGrabber, bool> GrabCheck; // 0x60
	[CompilerGenerated]
	private bool <IsAttached>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <HeldElsewhere>k__BackingField; // 0x69
	[CompilerGenerated]
	private bool <SimulatePhysics>k__BackingField; // 0x6A
	private bool holdStill; // 0x6B
	[CompilerGenerated]
	private Action<HandGrabber> Grabbed; // 0x70
	[CompilerGenerated]
	private Action<HandGrabber> Released; // 0x78
	private Rigidbody body; // 0x80
	private Collider[] colliders; // 0x88
	private Bounds localBounds; // 0x90
	private Transform originalParent; // 0xA8
	private RigidbodyInterpolation originalInterpolation; // 0xB0
	[CompilerGenerated]
	private ItemImpactSounds <ImpactSounds>k__BackingField; // 0xB8
	private ItemWorldGuard guard; // 0xC0
	[CompilerGenerated]
	private bool <IsStowed>k__BackingField; // 0xC8
	[CompilerGenerated]
	private Action<HandGrabber, int> Stowed; // 0xD0
	private bool collidersOn; // 0xD8

	// Properties
	public ItemSoundType ImpactSound { get; set; }
	public HandGrabber Holder { get; set; }
	public bool IsHeld { get; }
	public Rigidbody Body { get; }
	public Transform SnapPoint { get; }
	public Transform LeftSnapPoint { get; }
	public bool CanBeGrabbed { get; set; }
	public bool IsAttached { get; set; }
	public bool HeldElsewhere { get; set; }
	public bool SimulatePhysics { get; set; }
	public bool HoldStill { get; set; }
	public int GrabPriority { get; }
	public Bounds LocalBounds { get; }
	public ItemImpactSounds ImpactSounds { get; set; }
	public bool IsStowed { get; set; }
	public bool StowedLocally { get; }

	// Methods

	public ItemSoundType get_ImpactSound()
	{
		return this.impactSound;
	}

	public void set_ImpactSound(ItemSoundType value)
	{
		this.impactSound = value;
		return;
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

	public Rigidbody get_Body()
	{
		return this.body;
	}

	public Transform get_SnapPoint()
	{
		return this.snapPoint;
	}

	public Transform get_LeftSnapPoint()
	{
		return this.leftSnapPoint;
	}

	public Transform SnapPointFor(bool leftHand)
	{
		bool bVar1;
		UnityEngine_Transform_o *x;
		UnityEngine_Transform_o **ppUVar2;

		if (leftHand) {
			ppUVar2 = &this.leftSnapPoint;
			x = *ppUVar2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) goto LAB_028656d8;
		}
		ppUVar2 = &this.snapPoint;
		LAB_028656d8:
		return *ppUVar2;
	}

	public Transform SnapPointFor(HandGrabber hand)
	{
		bool bVar1;
		UnityEngine_Transform_o *x;
		UnityEngine_Transform_o **ppUVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			if (hand == null) goto LAB_02865778;
			bVar1 = hand.handNode == 4;
		}
		else {
			bVar1 = false;
		}
		if (this == null) {
		LAB_02865778:
			ThrowNullReferenceException();
		}
		if (bVar1) {
			ppUVar2 = &this.leftSnapPoint;
			x = *ppUVar2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) goto LAB_028656d8;
		}
		ppUVar2 = &this.snapPoint;
		LAB_028656d8:
		return *ppUVar2;
	}

	[CompilerGenerated]
	public bool get_CanBeGrabbed()
	{
		return this._CanBeGrabbed_k__BackingField;
	}

	[CompilerGenerated]
	public void set_CanBeGrabbed(bool value)
	{
		this._CanBeGrabbed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_IsAttached()
	{
		return this._IsAttached_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsAttached(bool value)
	{
		this._IsAttached_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_HeldElsewhere()
	{
		return this._HeldElsewhere_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeldElsewhere(bool value)
	{
		this._HeldElsewhere_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_SimulatePhysics()
	{
		return this._SimulatePhysics_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SimulatePhysics(bool value)
	{
		this._SimulatePhysics_k__BackingField = value;
		return;
	}

	public bool get_HoldStill()
	{
		return this.holdStill;
	}

	public void set_HoldStill(bool value)
	{
		uint uVar1;
		bool bVar2;
		Il2CppObject *pIVar3;
		MethodInfo *method_00;
		int value_00;
		ulong uVar4;
		Wardraft_Interaction_HandGrabber_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Rigidbody_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		ulong uVar7;

		if (this.holdStill == value) {
			return;
		}
		this.holdStill = value;
		x = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			return;
		}
		if (this._IsAttached_k__BackingField != false) {
			return;
		}
		if (this._HeldElsewhere_k__BackingField != false) {
			return;
		}
		if ((this._SimulatePhysics_k__BackingField == false) || (this.holdStill != false)) {
			if (this.body == null) goto LAB_02865a84;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar2) {
				pUVar5 = this.body;
				if (pUVar5 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_velocity(pUVar5,UnityEngine_Vector3.zeroVector);
				pUVar5 = this.body;
				if (pUVar5 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_angularVelocity(pUVar5,UnityEngine_Vector3.zeroVector);
			}
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,0);
			Wardraft_Interaction_Grabbable.MakeKinematic(this,method_00);
		}
		else {
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_isKinematic(this.body,false);
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,this.originalInterpolation);
			pUVar5 = this.body;
			pIVar3 = UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			if (pUVar5 == null) goto LAB_02865a84;
			value_00 = 2;
			if (pIVar3 == null) {
				value_00 = 3;
			}
			UnityEngine_Rigidbody.set_collisionDetectionMode(pUVar5,value_00);
		}
		pUVar6 = this.colliders;
		this.collidersOn = true;
		if (pUVar6 != null) {
			if (0 < (int)pUVar6.Length) {
				uVar7 = 0;
				uVar4 = pUVar6.Length & 0xffffffff;
				do {
					x_00 = pUVar6[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar2) {
						if (x_00 == null) goto LAB_02865a84;
						UnityEngine_Collider.set_enabled(x_00,true);
					}
					uVar1 = (uint)pUVar6.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02865a84:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public void add_Grabbed(Action<HandGrabber> value)
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *a;

		a = this.Grabbed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HandGrabber>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Grabbed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Grabbed(Action<HandGrabber> value)
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *source;

		source = this.Grabbed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HandGrabber>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Grabbed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_Released(Action<HandGrabber> value)
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *a;

		a = this.Released;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HandGrabber>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Released,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Released(Action<HandGrabber> value)
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *source;

		source = this.Released;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HandGrabber>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Released,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public int get_GrabPriority()
	{
		return this.grabPriority;
	}

	public Bounds get_LocalBounds()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		undefined8 uVar4;

		fVar1 = (this.localBounds).m_Extents.z;
		uVar4 = *(undefined8 *)&(this.localBounds).m_Center.z;
		fVar2 = (this.localBounds).m_Center.x;
		fVar3 = (this.localBounds).m_Center.y;
		(__return_storage_ptr__.m_Extents).y = (this.localBounds).m_Extents.y;
		(__return_storage_ptr__.m_Extents).z = fVar1;
		*(undefined8 *)&(__return_storage_ptr__.m_Center).z = uVar4;
		(__return_storage_ptr__.m_Center).x = fVar2;
		(__return_storage_ptr__.m_Center).y = fVar3;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Rigidbody_o *pUVar4;
		UnityEngine_Rigidbody_o **ppUVar5;

		pUVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		ppUVar5 = &this.body;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public ItemImpactSounds get_ImpactSounds()
	{
		return this._ImpactSounds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ImpactSounds(ItemImpactSounds value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_ItemImpactSounds_o **ppWVar4;

		ppWVar4 = &this._ImpactSounds_k__BackingField;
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
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar7;
		undefined8 *puVar8;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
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
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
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

	private Bounds CalculateLocalBounds()
	{
		bool bVar1;
		undefined8 uVar2;
		float fVar3;
		undefined8 uVar4;
		float fVar5;
		bool bVar6;
		System_Object_array *pSVar7;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Vector3_StaticFields *pUVar8;
		uint uVar9;
		UnityEngine_MeshFilter_o *__this_03;
		uint uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		ulong uVar14;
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
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Bounds_o UStack_b8;

		pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
		if (pSVar7 != null) {
			uVar9 = (uint)pSVar7.Length;
			if ((int)uVar9 < 1) {
				fVar22 = 0.0;
				fVar23 = 0.0;
				fVar24 = 0.0;
				fVar26 = 0.0;
				fVar27 = 0.0;
				fVar25 = 0.0;
			}
			else {
				uVar10 = 0;
				bVar1 = false;
				fVar25 = 0.0;
				fVar27 = 0.0;
				fVar26 = 0.0;
				fVar24 = 0.0;
				fVar23 = 0.0;
				fVar22 = 0.0;
				do {
					__this_03 = pSVar7[(int)uVar10];
					if (__this_03 == null) goto LAB_0286669c;
					x =  UnityEngine_MeshFilter.get_sharedMesh(__this_03);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar6 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar6) {
						__this_00 = UnityEngine_MeshFilter.get_sharedMesh(__this_03);
						if (__this_00 == null) goto LAB_0286669c;
						UnityEngine_Mesh.get_bounds(&UStack_b8,__this_00);
						fVar5 = UStack_b8.m_Extents.z;
						uVar4 = UStack_b8.m_Extents._0_8_;
						fVar3 = UStack_b8.m_Center.z;
						uVar2 = UStack_b8.m_Center._0_8_;
						uVar9 = 0;
						fVar11 = -UStack_b8.m_Extents.z;
						fVar15 = UStack_b8.m_Extents.x;
						fVar18 = UStack_b8.m_Extents.y;
						do {
							__this_01 = UnityEngine_Component.get_transform(this);
							__this_02 = UnityEngine_Component.get_transform(__this_03);
							if (__this_02 == null) goto LAB_0286669c;
							uVar14 = CONCAT44(uVar9,uVar9) & 0x200000001;
							fVar12 = fVar11;
							if ((uVar9 & 4) != 0) {
								fVar12 = fVar5;
							}
							uVar14 = uVar4 ^ (uVar4 ^ CONCAT44(-fVar18,-fVar15)) & CONCAT44(-(uint)((int)(uVar14 >> 0x20) == 0),-(uint)((int)uVar14 == 0));
							UVar28 = UnityEngine_Transform.TransformPoint(__this_02,(float)uVar2 + (float)uVar14, SUB84(uVar2,4) + (float)(uVar14 >> 0x20),fVar3 + fVar12);
							if (__this_01 == null) goto LAB_0286669c;
							UVar28 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar28);
							fVar19 = UVar28.z;
							fVar16 = UVar28.y;
							fVar12 = UVar28.x;
							if (bVar1) {
								fVar13 = fVar22 - fVar26;
								if (fVar12 <= fVar22 - fVar26) {
									fVar13 = fVar12;
								}
								fVar17 = fVar23 - fVar27;
								if (fVar16 <= fVar23 - fVar27) {
									fVar17 = fVar16;
								}
								fVar20 = fVar24 - fVar25;
								if (fVar19 <= fVar24 - fVar25) {
									fVar20 = fVar19;
								}
								fVar21 = fVar26 + fVar22;
								if (fVar26 + fVar22 <= fVar12) {
									fVar21 = fVar12;
								}
								fVar22 = fVar27 + fVar23;
								if (fVar27 + fVar23 <= fVar16) {
									fVar22 = fVar16;
								}
								fVar23 = fVar25 + fVar24;
								if (fVar25 + fVar24 <= fVar19) {
									fVar23 = fVar19;
								}
								fVar26 = (fVar21 - fVar13) * 0.5;
								fVar27 = (fVar22 - fVar17) * 0.5;
								fVar25 = (fVar23 - fVar20) * 0.5;
								fVar24 = fVar20 + fVar25;
								fVar22 = fVar13 + fVar26;
								fVar23 = fVar17 + fVar27;
							}
							else {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar26 = (pUVar8.zeroVector).x * 0.5;
								fVar27 = (pUVar8.zeroVector).y * 0.5;
								fVar25 = (pUVar8.zeroVector).z * 0.5;
								fVar24 = fVar19;
								fVar22 = fVar12;
								fVar23 = fVar16;
							}
							uVar9 = uVar9 + 1;
							bVar1 = true;
						} while (uVar9 != 8);
					}
					uVar9 = (uint)pSVar7.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar9);
			}
			(__return_storage_ptr__.m_Center).x = fVar22;
			(__return_storage_ptr__.m_Center).y = fVar23;
			(__return_storage_ptr__.m_Center).z = fVar24;
			(__return_storage_ptr__.m_Extents).x = fVar26;
			(__return_storage_ptr__.m_Extents).y = fVar27;
			(__return_storage_ptr__.m_Extents).z = fVar25;
			return;
		}
		LAB_0286669c:
		ThrowNullReferenceException();
	}

	public bool TryGetGrabDistance(HandGrabber hand, out float distance)
	{
		bool bVar1;
		ulong uVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *method_00;
		System_Func_HandGrabber__bool__o *pSVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o handPosition;
		UnityEngine_Vector3_o UVar9;

		*distance = 3.4028235e+38;
		bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
		if (((bVar1) && (this._CanBeGrabbed_k__BackingField != false)) && (this._HeldElsewhere_k__BackingField == false)) {
			pWVar5 = this._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,hand);
			if (!bVar1) {
				pWVar5 = this._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if ((!bVar1) || (this.allowHandToHandSwap != false)) {
					pSVar4 = this.GrabCheck;
					if (pSVar4 != null) {
						method_00 = pSVar4.method;
						uVar2 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,hand);
						if ((uVar2 & 1) == 0) {
							return false;
						}
					}
					if ((hand != null) && (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) {
						handPosition = UnityEngine_Transform.get_position(pUVar3);
						bVar1 = Wardraft_Interaction_Grabbable.TryGetSurfaceDistance(this,handPosition,distance,method_00);
						if (bVar1) {
							return true;
						}
						pUVar3 = UnityEngine_Component.get_transform(this);
						if (pUVar3 != null) {
							UVar9 = UnityEngine_Transform.InverseTransformPoint(pUVar3,handPosition);
							UVar9 = UnityEngine_Bounds.ClosestPoint(&this.localBounds,UVar9);
							pUVar3 = UnityEngine_Component.get_transform(this);
							if (pUVar3 != null) {
								UVar9 = UnityEngine_Transform.TransformPoint(pUVar3,UVar9.x,UVar9.y,UVar9.z);
								fVar8 = handPosition.x - UVar9.x;
								fVar7 = handPosition.y - UVar9.y;
								fVar6 = handPosition.z - UVar9.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								*distance = SQRT(fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7);
								return true;
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return false;
	}

	private bool TryGetSurfaceDistance(Vector3 handPosition, out float distance)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		ulong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_array *pUVar4;
		ulong uVar5;
		bool bVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Bounds_o UStack_b8;

		*distance = 3.4028235e+38;
		pUVar4 = this.grabZones;
		if (((pUVar4 == null) || (pUVar4.Length == 0)) && (pUVar4 = this.colliders, pUVar4 == null)) {
		LAB_02866d98:
			ThrowNullReferenceException();
		}
		if ((int)pUVar4.Length < 1) {
			bVar6 = false;
		}
		else {
			bVar6 = false;
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			do {
				x = pUVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (x == null) goto LAB_02866d98;
					bVar2 = UnityEngine_Collider.get_enabled(x);
					if (bVar2) {
						__this_00 = UnityEngine_Component.get_gameObject(x);
						if (__this_00 == null) goto LAB_02866d98;
						bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
						if (bVar2) {
							UVar10 = UnityEngine_Collider.ClosestPoint(x,handPosition);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar7 = handPosition.x - UVar10.x;
							fVar8 = handPosition.y - UVar10.y;
							fVar9 = handPosition.z - UVar10.z;
							fVar7 = SQRT(fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8);
							if (fVar7 < 1e-05) {
								UnityEngine_Collider.get_bounds(&UStack_b8,x);
								fVar9 = UStack_b8.m_Center.z;
								fVar8 = UStack_b8.m_Center.y;
								fVar7 = UStack_b8.m_Center.x;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar7 = handPosition.x - fVar7;
								fVar8 = handPosition.y - fVar8;
								fVar9 = handPosition.z - fVar9;
								fVar7 = SQRT(fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8) / 0.1;
								if (1.0 < fVar7) {
									fVar7 = 1.0;
								}
								fVar7 = fVar7 * 0.001;
							}
							if (fVar7 < *distance) {
								*distance = fVar7;
							}
							bVar6 = true;
						}
					}
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return bVar6;
	}

	public void BeginInteract(HandGrabber hand)
	{
		bool bVar1;
		Wardraft_Interaction_IHandInteractable_o **ppWVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *pMVar6;
		System_Action_HandGrabber__o *pSVar7;
		Wardraft_Interaction_HandGrabber_o **ppWVar8;
		Wardraft_Interaction_HandGrabber_o *x;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_Quaternion_o value_00;

		ppWVar8 = &this._Holder_k__BackingField;
		x = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (*ppWVar8 == null) goto LAB_02867128;
			ppWVar2 = &(*ppWVar8)._Held_k__BackingField;
			if (*ppWVar2 == this) {
				*ppWVar2 = 0x0;
				func_0x026009b8(ppWVar2,0);
			}
		}
		this.holdStill = false;
		this._Holder_k__BackingField = hand;
		func_0x026009b8(ppWVar8,hand);
		Wardraft_Interaction_Grabbable.SetPhysicsActive(this,false,pMVar6);
		pUVar3 = UnityEngine_Component.get_transform(this);
		if ((hand != null) && (pUVar4 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) {
			pMVar6 = 0x1;
			UnityEngine_Transform.SetParent(pUVar3,pUVar4,true);
			pUVar3 = Wardraft_Interaction_Grabbable.SnapPointFor(this,hand,pMVar6);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
		LAB_028670d0:
				pSVar7 = this.Grabbed;
				if (pSVar7 != null) {
					(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,hand,pSVar7.method);
					return;
				}
				return;
			}
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar24 = UnityEngine_Transform.get_rotation(pUVar4);
				UVar24 = UnityEngine_Quaternion.Inverse(UVar24);
				fVar18 = UVar24.w;
				fVar15 = UVar24.z;
				fVar12 = UVar24.y;
				fVar9 = UVar24.x;
				if (pUVar3 != null) {
					UVar24 = UnityEngine_Transform.get_rotation(pUVar3);
					fVar19 = UVar24.w;
					fVar16 = UVar24.z;
					fVar13 = UVar24.y;
					fVar10 = UVar24.x;
					pUVar4 = UnityEngine_Component.get_transform(this);
					pUVar5 = UnityEngine_Component.get_transform(hand);
					if (pUVar5 != null) {
						UVar24 = UnityEngine_Transform.get_rotation(pUVar5);
						fVar20 = UVar24.w;
						fVar17 = UVar24.z;
						fVar14 = UVar24.y;
						fVar11 = UVar24.x;
						UVar24.y = (fVar15 * fVar10 + fVar18 * fVar13 + fVar12 * fVar19) - fVar9 * fVar16;
						UVar24.x = (fVar12 * fVar16 + fVar18 * fVar10 + fVar9 * fVar19) - fVar15 * fVar13;
						UVar24.w = ((fVar18 * fVar19 - fVar9 * fVar10) - fVar12 * fVar13) - fVar15 * fVar16;
						UVar24.z = (fVar9 * fVar13 + fVar18 * fVar16 + fVar15 * fVar19) - fVar12 * fVar10;
						UVar24 = UnityEngine_Quaternion.Inverse(UVar24);
						fVar18 = UVar24.w;
						fVar15 = UVar24.z;
						fVar12 = UVar24.y;
						fVar9 = UVar24.x;
						if (pUVar4 != null) {
							value_00.w = ((fVar20 * fVar18 - fVar11 * fVar9) - fVar14 * fVar12) - fVar17 * fVar15;
							value_00.z = (fVar11 * fVar12 + fVar20 * fVar15 + fVar17 * fVar18) - fVar14 * fVar9;
							value_00.y = (fVar17 * fVar9 + fVar20 * fVar12 + fVar14 * fVar18) - fVar11 * fVar15;
							value_00.x = (fVar14 * fVar15 + fVar20 * fVar9 + fVar11 * fVar18) - fVar17 * fVar12;
							UnityEngine_Transform.set_rotation(pUVar4,value_00);
							pUVar4 = UnityEngine_Component.get_transform(this);
							if (pUVar4 != null) {
								UVar21 = UnityEngine_Transform.get_position(pUVar4);
								pUVar5 = UnityEngine_Component.get_transform(hand);
								if (pUVar5 != null) {
									UVar22 = UnityEngine_Transform.get_position(pUVar5);
									UVar23 = UnityEngine_Transform.get_position(pUVar3);
									value.x = UVar21.x + (UVar22.x - UVar23.x);
									value.y = UVar21.y + (UVar22.y - UVar23.y);
									value.z = UVar21.z + (UVar22.z - UVar23.z);
									UnityEngine_Transform.set_position(pUVar4,value);
									goto LAB_028670d0;
								}
							}
						}
					}
				}
			}
		}
		LAB_02867128:
		ThrowNullReferenceException();
	}

	public bool TryGetHandHold(HandGrabber hand, out HandHold hold)
	{
		bool bVar1;
		UnityEngine_Transform_o *reference;
		Wardraft_Interaction_HandGrabPoint_o *pWVar2;
		Wardraft_Interaction_HandHold_o *method_00;
		Wardraft_Interaction_HandHold_o WStack_a8;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_70;
		UnityEngine_Transform_o *pUStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		Wardraft_Interaction_HandGrabber_o *apWStack_40 [2];

		method_00 = hold;
		apWStack_40[0] = 0x0;
		uStack_58 = 0;
		uStack_60 = 0;
		uStack_48 = 0;
		uStack_50 = 0;
		pUStack_68 = 0x0;
		pWStack_70 = 0x0;
		reference = Wardraft_Interaction_Grabbable.SnapPointFor(this,hand,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(reference,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Component.GetComponent<object>(reference,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
			Wardraft_Interaction_HandHold.At(&WStack_a8,pWVar2,reference,hand,method);
			hold.anchor = WStack_a8.anchor;
			*(undefined8 *)&(hold.localPosition).z = WStack_a8._24_8_;
			(hold.localPosition).x = WStack_a8.localPosition.x;
			(hold.localPosition).y = WStack_a8.localPosition.y;
			*(undefined8 *)&(hold.localRotation).w = WStack_a8._40_8_;
			(hold.localRotation).y = WStack_a8.localRotation.y;
			(hold.localRotation).z = WStack_a8.localRotation.z;
			hold.reference = WStack_a8.reference;
			hold.point = WStack_a8.point;
			func_0x026009b8(hold,0);
			bVar1 = true;
		}
		else {
			pWVar2 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
			uStack_60 = 0;
			pUStack_68 = 0x0;
			uStack_50 = 0;
			uStack_58 = 0;
			apWStack_40[0] = 0x0;
			uStack_48 = 0;
			pWStack_70 = pWVar2;
			func_0x026009b8(&pWStack_70,pWVar2);
			apWStack_40[0] = hand;
			func_0x026009b8(apWStack_40,hand);
			hold.anchor = apWStack_40[0];
			*(undefined8 *)&(hold.localPosition).z = uStack_58;
			(hold.localPosition).x = (float)(undefined4)uStack_60;
			(hold.localPosition).y = (float)uStack_60._4_4_;
			*(undefined8 *)&(hold.localRotation).w = uStack_48;
			(hold.localRotation).y = (float)(undefined4)uStack_50;
			(hold.localRotation).z = (float)uStack_50._4_4_;
			hold.reference = pUStack_68;
			hold.point = pWStack_70;
			func_0x026009b8(hold,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		}
		return bVar1;
	}

	public void EndInteract(HandGrabber hand, Vector3 throwVelocity, Vector3 throwAngularVelocity)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		System_Action_HandGrabber__o *pSVar4;
		Wardraft_Interaction_HandGrabber_o *x;

		x = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,hand);
		if (bVar1) {
			return;
		}
		this._Holder_k__BackingField = 0x0;
		func_0x026009b8(&this._Holder_k__BackingField,0);
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			pMVar3 = 0x1;
			UnityEngine_Transform.SetParent(pUVar2,this.originalParent,true);
			Wardraft_Interaction_Grabbable.SetPhysicsActive(this,true,pMVar3);
			if (this._SimulatePhysics_k__BackingField != false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar3 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(hand,null);
				pUVar2 = 0x0;
				if (bVar1) {
					if (hand == null) goto LAB_028675d0;
					pUVar2 = UnityEngine_Component.get_transform(hand);
				}
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_ItemPlacement.ResolveRelease(this,pUVar2,pMVar3);
			}
			if (this.body != null) {
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
				pMVar3 = extraout_x1;
				if (!bVar1) {
					if (this.body == null) goto LAB_028675d0;
					UnityEngine_Rigidbody.set_velocity(this.body,throwVelocity);
					if (this.body == null) goto LAB_028675d0;
					UnityEngine_Rigidbody.set_angularVelocity(this.body,throwAngularVelocity);
					pMVar3 = extraout_x1_00;
				}
				if (this.guard != null) {
					Wardraft_Interaction_ItemWorldGuard.MarkValid(this.guard,pMVar3);
					pSVar4 = this.Released;
					if (pSVar4 == null) {
						return;
					}
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,hand,pSVar4.method);
					return;
				}
			}
		}
		LAB_028675d0:
		ThrowNullReferenceException();
	}

	public void ForceRelease()
	{
		bool bVar1;
		Wardraft_Interaction_IHandInteractable_o **ppWVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_HandGrabber__o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		Wardraft_Interaction_HandGrabber_o **ppWVar5;

		ppWVar5 = &this._Holder_k__BackingField;
		pWVar4 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
		if (bVar1) {
			return;
		}
		pWVar4 = *ppWVar5;
		*ppWVar5 = 0x0;
		func_0x026009b8(ppWVar5,0);
		if (pWVar4 != null) {
			ppWVar2 = &pWVar4._Held_k__BackingField;
			if (*ppWVar2 == this) {
				*ppWVar2 = 0x0;
				func_0x026009b8(ppWVar2,0);
			}
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UnityEngine_Transform.SetParent(__this_00,this.originalParent,true);
				pSVar3 = this.Released;
				if (pSVar3 == null) {
					return;
				}
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pWVar4,pSVar3.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void AttachTo(Transform parent, bool keepWorldPose = False)
	{
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *method_00;
		UnityEngine_Quaternion_StaticFields *pUVar2;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		method_00 = (ulong)keepWorldPose;
		this.holdStill = false;
		Wardraft_Interaction_Grabbable.ForceRelease(this,parent);
		Wardraft_Interaction_Grabbable.SetPhysicsActive(this,false,method_00);
		this._CanBeGrabbed_k__BackingField = false;
		this._IsAttached_k__BackingField = true;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UnityEngine_Transform.SetParent(pUVar1,parent,keepWorldPose);
			if (keepWorldPose) {
				return;
			}
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,UnityEngine_Vector3.zeroVector);
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					pUVar2 = UnityEngine_Quaternion_TypeInfo.static_fields;
					fStack_28 = (pUVar2.identityQuaternion).z;
					fStack_24 = (pUVar2.identityQuaternion).w;
					fStack_30 = (pUVar2.identityQuaternion).x;
					fStack_2c = (pUVar2.identityQuaternion).y;
					if (pcRam0000000005e1b358 == (code *)0x0) {
						pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b358)(pUVar1,&fStack_30);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_IsStowed()
	{
		return this._IsStowed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsStowed(bool value)
	{
		this._IsStowed_k__BackingField = value;
		return;
	}

	public bool get_StowedLocally()
	{
		if (this._IsStowed_k__BackingField != false) {
			return this._IsAttached_k__BackingField != false;
		}
		return false;
	}

	[CompilerGenerated]
	public void add_Stowed(Action<HandGrabber, int> value)
	{
		System_Action_HandGrabber__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__int__o *pSVar5;
		System_Action_HandGrabber__int__o *a;

		a = this.Stowed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HandGrabber,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Stowed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Stowed(Action<HandGrabber, int> value)
	{
		System_Action_HandGrabber__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__int__o *pSVar5;
		System_Action_HandGrabber__int__o *source;

		source = this.Stowed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HandGrabber,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Stowed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void Stow(int slot)
	{
		bool bVar1;
		Wardraft_Interaction_IHandInteractable_o **ppWVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		System_Action_HandGrabber__int__o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *x;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;

		ppWVar4 = &this._Holder_k__BackingField;
		x = *ppWVar4;
		this.holdStill = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			*ppWVar4 = 0x0;
			func_0x026009b8(ppWVar4,0);
			if (x == null) goto LAB_02867f80;
			ppWVar2 = &x._Held_k__BackingField;
			if (*ppWVar2 == this) {
				*ppWVar2 = 0x0;
				func_0x026009b8(ppWVar2,0);
			}
		}
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			method_00 = 0x1;
			UnityEngine_Transform.SetParent(__this_00,this.originalParent,true);
			Wardraft_Interaction_Grabbable.SetPhysicsActive(this,false,method_00);
			pSVar3 = this.Stowed;
			this._CanBeGrabbed_k__BackingField = false;
			this._IsAttached_k__BackingField = true;
			this._IsStowed_k__BackingField = true;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,x,slot,pSVar3.method);
				return;
			}
			return;
		}
		LAB_02867f80:
		ThrowNullReferenceException();
	}

	public void Draw(HandGrabber hand)
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Interaction_IHandInteractable_o **ppWVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Interaction_Grabbable_c *pWVar5;
		ulong uVar6;
		int *piVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar2) {
			if (hand._Held_k__BackingField == null) {
				if (this._IsStowed_k__BackingField != false) {
					this._IsStowed_k__BackingField = false;
					this._IsAttached_k__BackingField = false;
					this._CanBeGrabbed_k__BackingField = true;
				}
				if (this != null) {
					ppWVar3 = &hand._Held_k__BackingField;
					if (*ppWVar3 == null) {
						*ppWVar3 = this;
						func_0x026009b8(ppWVar3,this);
						pWVar5 = this.klass;
						uVar1._0_1_ = (pWVar5._2).rank;
						uVar1._1_1_ = (pWVar5._2).minimumAlignment;
						uVar6 = (ulong)uVar1;
						if (uVar6 != 0) {
							piVar7 = &((pWVar5._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
									pVVar4 = &(pWVar5.vtable)._0_Equals + (*piVar7 + 2);
									goto LAB_02868100;
								}
								uVar6 = uVar6 - 1;
								piVar7 = piVar7 + 4;
							} while (uVar6 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(this,Wardraft_Interaction_IHandInteractable_TypeInfo,2);
		LAB_02868100:
						(*pVVar4.methodPtr)(this,hand,pVVar4.method);
						return;
					}
				}
				return;
			}
		}
		return;
	}

	public void DropFromStow(Vector3 velocity, Transform pathFrom)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Action_HandGrabber__o *pSVar2;
		UnityEngine_Rigidbody_o *__this_00;

		if (this._IsStowed_k__BackingField != false) {
			this._IsStowed_k__BackingField = false;
			this._IsAttached_k__BackingField = false;
			this._CanBeGrabbed_k__BackingField = true;
		}
		Wardraft_Interaction_Grabbable.SetPhysicsActive(this,true,method);
		if (this._SimulatePhysics_k__BackingField != false) {
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Interaction_ItemPlacement.ResolveRelease(this,pathFrom,method);
		}
		if (this.body == null) goto LAB_02868274;
		bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
		method_00 = extraout_x1;
		if (!bVar1) {
			if (this.body == null) goto LAB_02868274;
			UnityEngine_Rigidbody.set_velocity(this.body,velocity);
			__this_00 = this.body;
			if (__this_00 == null) goto LAB_02868274;
			UnityEngine_Rigidbody.set_angularVelocity(__this_00,UnityEngine_Vector3.zeroVector);
			method_00 = extraout_x1_00;
		}
		if (this.guard != null) {
			Wardraft_Interaction_ItemWorldGuard.MarkValid(this.guard,method_00);
			pSVar2 = this.Released;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,0,pSVar2.method);
				return;
			}
			return;
		}
		LAB_02868274:
		ThrowNullReferenceException();
	}

	private void LeaveStow()
	{
		if (this._IsStowed_k__BackingField != false) {
			this._IsStowed_k__BackingField = false;
			this._IsAttached_k__BackingField = false;
			this._CanBeGrabbed_k__BackingField = true;
		}
		return;
	}

	public void ShowStowedView()
	{
		if (this._IsAttached_k__BackingField != false) {
			return;
		}
		this._IsStowed_k__BackingField = true;
		return;
	}

	public void HideStowedView()
	{
		if (this._IsAttached_k__BackingField != false) {
			return;
		}
		this._IsStowed_k__BackingField = false;
		return;
	}

	public void Detach(Vector3 velocity, Transform localHand)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_ItemWorldGuard_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *__this_01;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;

		this._IsAttached_k__BackingField = false;
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 == null) goto LAB_0286841c;
		method_00 = 0x1;
		UnityEngine_Transform.SetParent(pUVar2,this.originalParent,true);
		Wardraft_Interaction_Grabbable.SetPhysicsActive(this,true,method_00);
		this._CanBeGrabbed_k__BackingField = true;
		if (this._SimulatePhysics_k__BackingField == false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(localHand,null);
			if (bVar1) goto LAB_02868360;
		}
		else {
		LAB_02868360:
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Interaction_ItemPlacement.ResolveRelease(this,localHand,method_00);
		}
		if (this.body == null) goto LAB_0286841c;
		bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
		if (!bVar1) {
			if (this.body == null) goto LAB_0286841c;
			UnityEngine_Rigidbody.set_velocity(this.body,velocity);
			__this_01 = this.body;
			if (__this_01 == null) goto LAB_0286841c;
			UnityEngine_Rigidbody.set_angularVelocity(__this_01,UnityEngine_Vector3.zeroVector);
		}
		__this_00 = this.guard;
		if (__this_00 == null) {
		LAB_0286841c:
			ThrowNullReferenceException();
		}
		pUVar2 = UnityEngine_Component.get_transform(__this_00);
		if (pUVar2 != null) {
			UVar6 = UnityEngine_Transform.get_position(pUVar2);
			(__this_00.lastValid).x = UVar6.x;
			(__this_00.lastValid).y = UVar6.y;
			(__this_00.lastValid).z = UVar6.z;
			pUVar2 = UnityEngine_Component.get_transform(__this_00);
			if (pUVar2 != null) {
				UVar7 = UnityEngine_Transform.get_rotation(pUVar2);
				(__this_00.lastValidRotation).x = UVar7.x;
				(__this_00.lastValidRotation).y = UVar7.y;
				(__this_00.lastValidRotation).z = UVar7.z;
				(__this_00.lastValidRotation).w = UVar7.w;
				x = __this_00.body;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (__this_00.body == null) goto LAB_02867ac0;
					UVar6 = UnityEngine_Rigidbody.get_worldCenterOfMass(__this_00.body);
					fVar5 = UVar6.z;
					fVar4 = UVar6.y;
					fVar3 = UVar6.x;
				}
				else {
					pUVar2 = UnityEngine_Component.get_transform(__this_00);
					if (pUVar2 == null) goto LAB_02867ac0;
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					fVar5 = UVar6.z;
					fVar4 = UVar6.y;
					fVar3 = UVar6.x;
				}
				(__this_00.lastCheckedCom).x = fVar3;
				(__this_00.lastCheckedCom).y = fVar4;
				(__this_00.lastCheckedCom).z = fVar5;
				pUVar2 = UnityEngine_Component.get_transform(__this_00);
				if (pUVar2 != null) {
					UVar6 = UnityEngine_Transform.get_position(pUVar2);
					(__this_00.legacyLastChecked).x = UVar6.x;
					(__this_00.legacyLastChecked).y = UVar6.y;
					(__this_00.legacyLastChecked).z = UVar6.z;
					__this_00.legacyHasChecked = true;
					__this_00.hasValid = true;
					__this_00.deepBefore = false;
					fVar3 = UnityEngine_Time.get_time();
					__this_00.nextCheck = fVar3 + 0.1;
					return;
				}
			}
		}
		LAB_02867ac0:
		ThrowNullReferenceException();
	}

	public void SetNetworkState(bool simulatePhysics, bool heldElsewhere)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		Il2CppObject *pIVar4;
		MethodInfo *method_00;
		int value;
		ulong uVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *pUVar6;
		UnityEngine_Collider_array *pUVar7;
		Wardraft_Interaction_HandGrabber_o *x_00;
		ulong uVar8;

		if (((this._SimulatePhysics_k__BackingField != false) == simulatePhysics) && ((this._HeldElsewhere_k__BackingField != false) == heldElsewhere)) {
			return;
		}
		this._SimulatePhysics_k__BackingField = simulatePhysics;
		this._HeldElsewhere_k__BackingField = heldElsewhere;
		x_00 = this._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar3) {
			return;
		}
		if (this._IsAttached_k__BackingField != false) {
			return;
		}
		bVar3 = (bool)(~heldElsewhere & 1);
		if (((bVar3 == false) || (this._SimulatePhysics_k__BackingField == false)) || (this.holdStill != false)) {
			if (this.body == null) goto LAB_02865a84;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar2) {
				pUVar6 = this.body;
				if (pUVar6 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_velocity(pUVar6,UnityEngine_Vector3.zeroVector);
				pUVar6 = this.body;
				if (pUVar6 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_angularVelocity(pUVar6,UnityEngine_Vector3.zeroVector);
			}
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,0);
			Wardraft_Interaction_Grabbable.MakeKinematic(this,method_00);
		}
		else {
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_isKinematic(this.body,false);
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,this.originalInterpolation);
			pUVar6 = this.body;
			pIVar4 = UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			if (pUVar6 == null) goto LAB_02865a84;
			value = 2;
			if (pIVar4 == null) {
				value = 3;
			}
			UnityEngine_Rigidbody.set_collisionDetectionMode(pUVar6,value);
		}
		pUVar7 = this.colliders;
		this.collidersOn = bVar3;
		if (pUVar7 != null) {
			if (0 < (int)pUVar7.Length) {
				uVar8 = 0;
				uVar5 = pUVar7.Length & 0xffffffff;
				do {
					x = pUVar7[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02865a84;
						UnityEngine_Collider.set_enabled(x,bVar3);
					}
					uVar1 = (uint)pUVar7.Length;
					uVar5 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02865a84:
		ThrowNullReferenceException();
	}

	private void SetPhysicsActive(bool active)
	{
		uint uVar1;
		bool bVar2;
		Il2CppObject *pIVar3;
		MethodInfo *method_00;
		int value;
		ulong uVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		ulong uVar7;

		if (((active) && (this._SimulatePhysics_k__BackingField != false)) && (this.holdStill == false)) {
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_isKinematic(this.body,false);
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,this.originalInterpolation);
			pUVar5 = this.body;
			pIVar3 = UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			if (pUVar5 == null) goto LAB_02865a84;
			value = 2;
			if (pIVar3 == null) {
				value = 3;
			}
			UnityEngine_Rigidbody.set_collisionDetectionMode(pUVar5,value);
		}
		else {
			if (this.body == null) goto LAB_02865a84;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar2) {
				pUVar5 = this.body;
				if (pUVar5 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_velocity(pUVar5,UnityEngine_Vector3.zeroVector);
				pUVar5 = this.body;
				if (pUVar5 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_angularVelocity(pUVar5,UnityEngine_Vector3.zeroVector);
			}
			if (this.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(this.body,0);
			Wardraft_Interaction_Grabbable.MakeKinematic(this,method_00);
		}
		pUVar6 = this.colliders;
		this.collidersOn = active;
		if (pUVar6 != null) {
			if (0 < (int)pUVar6.Length) {
				uVar7 = 0;
				uVar4 = pUVar6.Length & 0xffffffff;
				do {
					x = pUVar6[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02865a84;
						UnityEngine_Collider.set_enabled(x,active);
					}
					uVar1 = (uint)pUVar6.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02865a84:
		ThrowNullReferenceException();
	}

	public void AddCollider(Collider c)
	{
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		int iVar3;
		long lVar4;
		undefined8 *puVar5;
		Wardraft_Interaction_ItemLanding_o *__this_00;
		undefined8 uVar6;
		System_Object_array *pSVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		System_String_o *name;
		MethodInfo *method_00;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Collider__o *pSVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_PhysicMaterial_o **ppUVar12;
		UnityEngine_Collider_array **array;
		UnityEngine_Collider_array *pUVar13;
		UnityEngine_Collider_o *__this_03;
		UnityEngine_PhysicMaterial_o *m;
		UnityEngine_Object_o *y;
		uint uVar14;
		float fVar15;
		float fVar16;
		undefined8 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar2) {
			array = &this.colliders;
			iVar3 = System_Array.IndexOf<object>(*array,c, Method_System_Array_IndexOf<Collider>__);
			if (iVar3 < 0) {
				if (*array != null) {
					System_Array.Resize<object>((System_Object_array **)array,(int)(*array).Length + 1, Method_System_Array_Resize<Collider>__);
					pUVar13 = *array;
					if (pUVar13 != null) {
						puVar5 = (undefined8 *) ((long)pUVar13.m_Items + ((long)((pUVar13.Length << 0x20) + -0x100000000) >> 0x1d));
						*puVar5 = c;
						func_0x026009b8(puVar5,c);
						if (c != null) {
							UnityEngine_Collider.set_enabled(c,this.collidersOn);
							__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<ItemLanding>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
							if (!bVar2) {
								return;
							}
							if (__this_00 != null) {
								pSVar10 = __this_00.colliders;
								if (pSVar10 != null) {
									iVar3 = pSVar10._size;
									pSVar10._size = 0;
									pSVar10._version = pSVar10._version + 1;
									if (0 < iVar3) {
										in_x3 = 0x0;
										System_Array.Clear(pSVar10._items,0,iVar3);
									}
									pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
									if (pSVar7 != null) {
										uVar1 = (uint)pSVar7.Length;
										if (0 < (int)uVar1) {
											uVar14 = 0;
											do {
												__this_03 = pSVar7[(int)uVar14];
												if (__this_03 == null) goto LAB_0286891c;
												bVar2 = UnityEngine_Collider.get_isTrigger(__this_03);
												if (!bVar2) {
													pUVar8 =  UnityEngine_Component.GetComponentInParent<object>(__this_03,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
													y = __this_00.body;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar2 = UnityEngine_Object.op_Equality(pUVar8,y);
													pMVar9 = Method_System_Collections_Generic_List<Collider>_Add__;
													if (bVar2) {
														pSVar10 = __this_00.colliders;
														if (pSVar10 == null) goto LAB_0286891c;
														pUVar13 = pSVar10._items;
														pSVar10._version = pSVar10._version + 1;
														if (pUVar13 == null) goto LAB_0286891c;
														uVar1 = pSVar10._size;
														if (uVar1 < (uint)pUVar13.Length) {
															pSVar10._size = uVar1 + 1;
															pUVar13[(int)uVar1] = __this_03;
															func_0x026009b8(pUVar13.m_Items + (int)uVar1,__this_03);
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(pSVar10, __this_03, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
														}
													}
												}
												uVar1 = (uint)pSVar7.Length;
												uVar14 = uVar14 + 1;
											} while ((int)uVar14 < (int)uVar1);
										}
										ppUVar12 = &__this_00.current;
										pUVar8 = *ppUVar12;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar9 = 0x0;
										bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
										if (bVar2) {
											m = *ppUVar12;
										}
										else {
											m = Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)bVar2);
										}
										__this_00.current = 0x0;
										func_0x026009b8(ppUVar12,0);
										Wardraft_Interaction_ItemLanding.SetMaterial(__this_00,m,pMVar9);
										SStack_b0._list = 0x0;
										SStack_b0._index = 0;
										SStack_b0._version = 0;
										SStack_b0._current = 0x0;
										UStack_c0.z = 0.0;
										UStack_c0.x = 0.0;
										UStack_c0.y = 0.0;
										fStack_c4 = 0.0;
										pUVar8 = __this_00.body;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
										if (!bVar2) {
											if (__this_00.colliders == null)
											{
		LAB_0286df48:
												ThrowNullReferenceException();
											}
											pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar19 = (pUVar11.zeroVector).y;
											fVar23 = (pUVar11.zeroVector).z;
											fVar20 = (pUVar11.zeroVector).x;
											uVar6._0_4_ = (pUVar11.zeroVector).x;
											uVar6._4_4_ = (pUVar11.zeroVector).y;
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0, __this_00.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
											fVar18 = 0.0;
											SStack_b0._index = SStack_e0._index;
											SStack_b0._version = SStack_e0._version;
											SStack_b0._list = SStack_e0._list;
											SStack_b0._current = SStack_e0._current;
											fVar22 = 0.0;
											fVar21 = fVar23;
		LAB_0286dcd0:
											bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
											x = SStack_b0._current;
											fVar24 = (float)((ulong)uVar6 >> 0x20);
											if (bVar2) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Equality(x,null);
												if (!bVar2) {
													__this_01 = UnityEngine_Component.get_gameObject(x);
													bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
													if ((bVar2) && (bVar2 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4, in_x3), bVar2)) {
														__this_02 = UnityEngine_Component.get_transform(__this_00.body);
														UVar25.z = UStack_c0.z;
														UVar25.x = UStack_c0.x;
														UVar25.y = UStack_c0.y;
														UVar25 = UnityEngine_Transform.InverseTransformPoint(__this_02,UVar25);
														pUVar8 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
														fVar16 = fStack_c4;
														if (bVar2) {
															fVar15 = *(float *)((long)&pUVar8[1].monitor + 4);
															if (0.0 < fVar15) {
																fVar22 = fVar22 + fVar15;
																fVar20 = fVar20 + UVar25.x * fVar15;
																fVar19 = fVar19 + UVar25.y * fVar15;
																fVar21 = fVar21 + UVar25.z * fVar15;
																goto LAB_0286dcd0;
															}
														}
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
														if (bVar2) {
															fVar15 = *(float *)&pUVar8[1].monitor;
														}
														else {
															name = UnityEngine_Object.get_name(x);
															fVar15 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
														}
														fVar16 = fVar16 * fVar15;
														fVar18 = fVar18 + fVar16;
														uVar6 = CONCAT44(fVar24 + UVar25.y * fVar16, (float)uVar6 + UVar25.x * fVar16);
														fVar23 = fVar23 + UVar25.z * fVar16;
													}
												}
												goto LAB_0286dcd0;
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
											if ((0.0 < fVar18) || (0.0 < fVar22)) {
												if (__this_00.body == null) goto LAB_0286df48;
												fVar16 = UnityEngine_Rigidbody.get_mass(__this_00.body);
												if (fVar18 <= 0.0) {
													fVar15 = 0.0;
													pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
													uVar17._0_4_ = (pUVar11.zeroVector).x;
													uVar17._4_4_ = (pUVar11.zeroVector).y;
													fVar18 = (pUVar11.zeroVector).z;
												}
												else {
													fVar15 = fVar16 - fVar22;
													if (fVar16 - fVar22 <= 0.0) {
														fVar15 = 0.0;
													}
													uVar17 = CONCAT44((fVar24 / fVar18) * fVar15, ((float)uVar6 / fVar18) * fVar15);
													fVar18 = (fVar23 / fVar18) * fVar15;
												}
												fVar22 = fVar22 + fVar15;
												if (0.0 < fVar22) {
													if (__this_00.body == null) goto LAB_0286df48;
													value.z = (fVar21 + fVar18) / fVar22;
													value.y = (fVar19 + (float)((ulong)uVar17 >> 0x20)) / fVar22;
													value.x = (fVar20 + (float)uVar17) / fVar22;
													UnityEngine_Rigidbody.set_centerOfMass(__this_00.body,value);
												}
											}
										}
										return;
									}
								}
		LAB_0286891c:
								ThrowNullReferenceException();
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void MakeKinematic()
	{
		int iVar1;
		UnityEngine_Rigidbody_o *pUVar2;

		if (this.body == null) goto LAB_0286855c;
		iVar1 = UnityEngine_Rigidbody.get_collisionDetectionMode(this.body);
		if (iVar1 == 2) {
		LAB_02868530:
			if (this.body == null) goto LAB_0286855c;
			UnityEngine_Rigidbody.set_collisionDetectionMode(this.body,3);
		}
		else {
			if (this.body == null) goto LAB_0286855c;
			iVar1 = UnityEngine_Rigidbody.get_collisionDetectionMode(this.body);
			if (iVar1 == 1) goto LAB_02868530;
		}
		pUVar2 = this.body;
		if (pUVar2 != null) {
			if (pcRam0000000005e1c4b8 == (code *)0x0) {
				pcRam0000000005e1c4b8 = (code *)func_0x026009d0(&UNK_01168149 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
			}
			(*pcRam0000000005e1c4b8)(pUVar2,1);
			return;
		}
		LAB_0286855c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.allowHandToHandSwap = true;
		this.maxDepenetrationVelocity = 1.5;
		this.impactSound = 1;
		this._CanBeGrabbed_k__BackingField = true;
		this._SimulatePhysics_k__BackingField = true;
		this.collidersOn = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

