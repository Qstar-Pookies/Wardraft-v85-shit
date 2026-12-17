// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class GunAttachments.Mount // TypeDefIndex: 171
{
	// Fields
	public AttachmentSlot slot; // 0x10
	[Tooltip("Where the attachment's origin goes (+Z = along the sight line, +Y = up).")]
	public Transform point; // 0x18
	[Tooltip("Model variant (pistol / rifle / heavy / shotgun ...).")]
	public string variant; // 0x20
	public float scale; // 0x28
	[Tooltip("Optional: only this attachment of the slot uses this mount (None = all).")]
	public AttachmentId only; // 0x2C

	// Methods

	public void .ctor()
	{
		this.variant = "";
		func_0x026009b8();
		this.scale = 1.0;
		return;
	}
}

// Namespace: Wardraft.Weapons.Attachments
[DisallowMultipleComponent]
public sealed class GunAttachments : MonoBehaviour // TypeDefIndex: 172
{
	// Fields
	[SerializeField]
	private List<GunAttachments.Mount> mounts; // 0x20
	[CompilerGenerated]
	private Loadout <Current>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <Dressed>k__BackingField; // 0x2A
	[CompilerGenerated]
	private bool <DressedHere>k__BackingField; // 0x2B
	public const ushort DressedBit = 16384;
	[CompilerGenerated]
	private GunSpec <Spec>k__BackingField; // 0x30
	[CompilerGenerated]
	private Action Changed; // 0x38
	private Gun gun; // 0x40
	private Grabbable grabbable; // 0x48
	private readonly GameObject[] instances; // 0x50
	private MuzzleEffects fx; // 0x58
	private Vector3 fxLocal; // 0x60
	private bool fxSaved; // 0x6C
	private bool started; // 0x6D
	private readonly Dictionary<MeshFilter, Mesh> strippedOriginals; // 0x70

	// Properties
	public IReadOnlyList<GunAttachments.Mount> Mounts { get; }
	public Loadout Current { get; set; }
	public ushort Code { get; }
	public bool Dressed { get; set; }
	public bool DressedHere { get; set; }
	public ushort NetCode { get; }
	public GunSpec Spec { get; set; }

	// Methods

	public IReadOnlyList<GunAttachments.Mount> get_Mounts()
	{
		return this.mounts;
	}

	[CompilerGenerated]
	public Loadout get_Current()
	{
		return (Wardraft_Weapons_Attachments_Loadout_o)(this._Current_k__BackingField).code;
	}

	[CompilerGenerated]
	private void set_Current(Loadout value)
	{
		(this._Current_k__BackingField).code = value.code;
		return;
	}

	public ushort get_Code()
	{
		return (this._Current_k__BackingField).code;
	}

	[CompilerGenerated]
	public bool get_Dressed()
	{
		return this._Dressed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Dressed(bool value)
	{
		this._Dressed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_DressedHere()
	{
		return this._DressedHere_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DressedHere(bool value)
	{
		this._DressedHere_k__BackingField = value;
		return;
	}

	public ushort get_NetCode()
	{
		return (this._Current_k__BackingField).code | (ushort)this._Dressed_k__BackingField << 0xe;
	}

	[CompilerGenerated]
	public GunSpec get_Spec()
	{
		return this._Spec_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Spec(GunSpec value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_GunSpec_o **ppWVar4;

		ppWVar4 = &this._Spec_k__BackingField;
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
	public void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.Changed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Changed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.Changed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Changed,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public void SetMounts(List<GunAttachments.Mount> m)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_GunAttachments_Mount__o **ppSVar4;

		ppSVar4 = &this.mounts;
		*ppSVar4 = m;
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

	public GunAttachments.Mount MountFor(AttachmentSlot slot, AttachmentId id)
	{
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar5;
		UnityEngine_Transform_o *x;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;

		SStack_68._list = 0x0;
		SStack_68._index = 0;
		SStack_68._version = 0;
		SStack_68._current = 0x0;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Weapons_Attachments_Loadout.IsMagnified(id);
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,this.mounts,  Method_System_Collections_Generic_List<GunAttachments_Mount>_GetEnumerator__);
		pWVar1 = 0x0;
		while (pWVar5 = pWVar1, bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_68,  Method_System_Collections_Generic_List_Enumerator<GunAttachments_Mount>_MoveNext__), pIVar2 = SStack_68._current, pWVar6 = pWVar5, bVar4) {
			pWVar1 = pWVar5;
			if (SStack_68._current != null) {
				x = *(UnityEngine_Transform_o **)((long)SStack_68._current + 0x18);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if ((!bVar4) && (*(byte *)((long)pIVar2 + 0x10) == slot)) {
					if ((id != 0) && (pWVar6 = pIVar2, *(byte *)((long)pIVar2 + 0x2c) == id)) break;
					if (!bVar3) {
						pWVar1 = pIVar2;
					}
					if (*(byte *)((long)pIVar2 + 0x2c) != 0 || pWVar5 != null) {
						pWVar1 = pWVar5;
					}
				}
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_68,  Method_System_Collections_Generic_List_Enumerator<GunAttachments_Mount>_Dispose__);
		return pWVar6;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Gun_o *pWVar4;
		Wardraft_Weapons_Gun_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Gun>__);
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

	private void OnEnable()
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_string__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_string__o *a;

		pWVar7 = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar2) {
			pWVar7 = this.grabbable;
			pSVar3 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnGrabbed__, 0x0);
			if (pWVar7 != null) {
				Wardraft_Interaction_Grabbable.add_Grabbed(pWVar7,pSVar3);
				pWVar7 = this.grabbable;
				pSVar3 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
				System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnReleased__, 0x0);
				if (pWVar7 != null) {
					Wardraft_Interaction_Grabbable.add_Released(pWVar7,pSVar3);
					goto LAB_029b4d68;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_029b4d68:
		__this_00 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnStoreChanged__, 0x0);
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
		do {
			pSVar4 = System_Delegate.Combine(a,__this_00);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x02600b70(pSVar4,System_Action<string>_TypeInfo);
				if (lVar5 == 0) {
					ThrowInvalidCastException(pSVar4,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 =  func_0x025c3720(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields,lVar5,a);
			bVar2 = a != pSVar6;
			a = pSVar6;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Action_HandGrabber__o *pSVar2;
		System_Action_string__o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Interaction_Grabbable_o *pWVar3;

		pWVar3 = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = this.grabbable;
			pSVar2 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnGrabbed__, 0x0);
			if (pWVar3 != null) {
				Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar3,pSVar2);
				pWVar3 = this.grabbable;
				pSVar2 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
				System_Action<object>.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnReleased__, 0x0);
				if (pWVar3 != null) {
					Wardraft_Interaction_Grabbable.remove_Released(pWVar3,pSVar2);
					goto LAB_029b4fe8;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_029b4fe8:
		value = func_0x02600c80(System_Action<string>_TypeInfo);
		method_01 = Method_Wardraft_Weapons_Attachments_GunAttachments_OnStoreChanged__;
		System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Weapons_Attachments_GunAttachments_OnStoreChanged__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Weapons_Attachments_LoadoutStore.remove_Changed(value,method_00);
		if (this.started != false) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_GunAttachments.Apply(this,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code, method_01);
		}
		this._Dressed_k__BackingField = false;
		this._DressedHere_k__BackingField = false;
		return;
	}

	private void Start()
	{
		this.started = true;
		return;
	}

	private void OnGrabbed(HandGrabber hand)
	{
		ushort uVar1;
		byte slot;
		bool bVar2;
		byte id;
		byte bVar3;
		Wardraft_Weapons_Attachments_Loadout_o WVar4;
		UnityEngine_GameObject_o *gunRoot;
		Wardraft_Weapons_GunData_o *pWVar5;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		UnityEngine_GameObject_array *pUVar7;
		System_Action_o *pSVar8;
		ulong uVar9;
		System_String_o *gunData;
		Wardraft_Weapons_Gun_o *pWVar10;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [8];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		if (this._Spec_k__BackingField == null) {
			return;
		}
		this._Dressed_k__BackingField = true;
		this._DressedHere_k__BackingField = true;
		gunData = this._Spec_k__BackingField.dataName;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			hand = extraout_x1_00;
		}
		WVar4 = Wardraft_Weapons_Attachments_LoadoutStore.Get(gunData,hand);
		aWStack_38[0] = WVar4;
		aWStack_48[0].code = 0;
		pWVar10 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar2) {
			return;
		}
		if (this._Spec_k__BackingField == null) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
			}
			aWStack_38[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		}
		else {
			aWStack_38[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this._Spec_k__BackingField,WVar4);
		}
		pWVar10 = this.gun;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
		}
		pMVar6 = 0x0;
		bVar2 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_38,0x12);
		if (pWVar10 != null) {
			pWVar10._FireSwitch_k__BackingField = bVar2;
			uVar1 = (this._Current_k__BackingField).code;
			if (aWStack_38[0].code == uVar1) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
				if (bVar2) {
					return;
				}
				Wardraft_Weapons_Attachments_GunAttachments.EnsureMounted(this,aWStack_38[0],pMVar6);
				return;
			}
			pUVar7 = this.instances;
			(this._Current_k__BackingField).code = aWStack_38[0].code;
			aWStack_48[0].code = uVar1;
			if (pUVar7 != null) {
				uVar9 = 0;
				do {
					if ((long)(int)pUVar7.Length <= (long)uVar9) {
						gunRoot = UnityEngine_Component.get_gameObject(this);
						Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(gunRoot,this._Spec_k__BackingField,aWStack_38[0],this.strippedOriginals, in_x4);
						pWVar10 = this.gun;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
						pWVar5 = 0x0;
						if (!bVar2) {
							if (this.gun == null) break;
							pWVar5 = Wardraft_Weapons_Gun.get_BaseData(this.gun);
							WVar4.code = aWStack_38[0].code;
							if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
							}
							pWVar5 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar5,WVar4);
						}
						if (pWVar10 != null) {
							Wardraft_Weapons_Gun.SetEffectiveData(pWVar10,pWVar5);
							if (this.gun != null) {
								Wardraft_Weapons_Gun.RefreshSights(this.gun);
								pSVar8 = this.Changed;
								if (pSVar8 == null) {
									return;
								}
								(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
								return;
							}
						}
						break;
					}
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					slot = (byte)uVar9;
					id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,slot);
					pMVar6 = 0x0;
					bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,slot);
					if (bVar3 == id) {
						pUVar7 = this.instances;
						if (pUVar7 == null) break;
						x = pUVar7[uVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar6 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if ((id != 0) && (!bVar2)) {
							Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
		LAB_029b5398:
							Wardraft_Weapons_Attachments_GunAttachments.Add(this,slot,id,in_x3);
						}
					}
					else {
						Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
						if (id != 0) goto LAB_029b5398;
					}
					pUVar7 = this.instances;
					uVar9 = uVar9 + 1;
				} while (pUVar7 != null);
			}
		}
		ThrowNullReferenceException();
	}

	private void OnReleased(HandGrabber hand)
	{
		return;
	}

	private void OnStoreChanged(string gunData)
	{
		ushort uVar1;
		byte slot;
		byte id;
		byte bVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_Loadout_o WVar4;
		UnityEngine_GameObject_o *gunRoot;
		Wardraft_Weapons_GunData_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		UnityEngine_GameObject_array *pUVar7;
		System_Action_o *pSVar8;
		ulong uVar9;
		Wardraft_Interaction_Grabbable_o *x;
		System_String_o *gunData_00;
		Wardraft_Weapons_Gun_o *pWVar10;
		UnityEngine_Object_o *x_00;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [8];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		if ((this._Spec_k__BackingField != null) && (bVar3 = System_String.op_Inequality(gunData,this._Spec_k__BackingField.dataName), !bVar3)) {
			x = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if (this.grabbable != null) {
					bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
					if (!bVar3) {
						return;
					}
					if (this._Spec_k__BackingField != null) {
						gunData_00 = this._Spec_k__BackingField.dataName;
						pMVar6 = extraout_x1;
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar6 = extraout_x1_00;
						}
						WVar4 = Wardraft_Weapons_Attachments_LoadoutStore.Get(gunData_00,pMVar6);
						aWStack_38[0] = WVar4;
						aWStack_48[0].code = 0;
						pWVar10 = this.gun;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar10,null);
						if (bVar3) {
							return;
						}
						if (this._Spec_k__BackingField == null) {
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
							}
							aWStack_38[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
						}
						else {
							aWStack_38[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this._Spec_k__BackingField,WVar4);
						}
						pWVar10 = this.gun;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
						}
						pMVar6 = 0x0;
						bVar3 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_38,0x12);
						if (pWVar10 != null) {
							pWVar10._FireSwitch_k__BackingField = bVar3;
							uVar1 = (this._Current_k__BackingField).code;
							if (aWStack_38[0].code == uVar1) {
								if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
								if (bVar3) {
									return;
								}
								Wardraft_Weapons_Attachments_GunAttachments.EnsureMounted(this,aWStack_38[0],pMVar6);
								return;
							}
							pUVar7 = this.instances;
							(this._Current_k__BackingField).code = aWStack_38[0].code;
							aWStack_48[0].code = uVar1;
							if (pUVar7 != null) {
								uVar9 = 0;
								do {
									if ((long)(int)pUVar7.Length <= (long)uVar9) {
										gunRoot = UnityEngine_Component.get_gameObject(this);
										Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(gunRoot,this._Spec_k__BackingField,aWStack_38[0], this.strippedOriginals,in_x4);
										pWVar10 = this.gun;
										if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
										pWVar5 = 0x0;
										if (!bVar3) {
											if (this.gun == null) break;
											pWVar5 = Wardraft_Weapons_Gun.get_BaseData(this.gun);
											WVar4.code = aWStack_38[0].code;
											if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
											}
											pWVar5 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar5,WVar4);
										}
										if (pWVar10 != null) {
											Wardraft_Weapons_Gun.SetEffectiveData(pWVar10,pWVar5);
											if (this.gun != null) {
												Wardraft_Weapons_Gun.RefreshSights(this.gun);
												pSVar8 = this.Changed;
												if (pSVar8 == null) {
													return;
												}
												(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
												return;
											}
										}
										break;
									}
									if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									slot = (byte)uVar9;
									id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,slot);
									pMVar6 = 0x0;
									bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,slot);
									if (bVar2 == id) {
										pUVar7 = this.instances;
										if (pUVar7 == null) break;
										x_00 = pUVar7[uVar9];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar6 = 0x0;
										bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
										if ((id != 0) && (!bVar3)) {
											Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
		LAB_029b5398:
											Wardraft_Weapons_Attachments_GunAttachments.Add(this,slot,id,in_x3);
										}
									}
									else {
										Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
										if (id != 0) goto LAB_029b5398;
									}
									pUVar7 = this.instances;
									uVar9 = uVar9 + 1;
								} while (pUVar7 != null);
							}
						}
						ThrowNullReferenceException();
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void ApplyFromNetwork(ushort netCode)
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_28 [4];

		x = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
		LAB_029b58fc:
			if (((netCode >> 0xe & 1) != 0) && (this._Dressed_k__BackingField == false)) {
				this._DressedHere_k__BackingField = false;
			}
			method_00 = 0x0;
			this._Dressed_k__BackingField = SUB41((netCode & 0x4000) >> 0xe,0);
			aWStack_28[0].code = 0;
			Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_28,netCode & 0x3fff);
			Wardraft_Weapons_Attachments_GunAttachments.Apply(this,aWStack_28[0],method_00);
			return;
		}
		if (this.grabbable != null) {
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
			if (bVar1) {
				return;
			}
			if (this.grabbable != null) {
				bVar1 = Wardraft_Interaction_Grabbable.get_StowedLocally(this.grabbable);
				if (bVar1) {
					return;
				}
				goto LAB_029b58fc;
			}
		}
		ThrowNullReferenceException();
	}

	public void TestUndress()
	{
		ushort uVar1;
		Wardraft_Weapons_Attachments_Loadout_o WVar2;
		byte slot;
		bool bVar3;
		byte id;
		byte bVar4;
		UnityEngine_GameObject_o *gunRoot;
		Wardraft_Weapons_GunData_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		UnityEngine_GameObject_array *pUVar7;
		System_Action_o *pSVar8;
		ulong uVar9;
		Wardraft_Weapons_Gun_o *pWVar10;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [8];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		this._Dressed_k__BackingField = false;
		this._DressedHere_k__BackingField = false;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
		}
		WVar2.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		aWStack_38[0].code = WVar2.code;
		aWStack_48[0].code = 0;
		pWVar10 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar3) {
			return;
		}
		if (this._Spec_k__BackingField == null) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
			}
			aWStack_38[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		}
		else {
			aWStack_38[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this._Spec_k__BackingField,WVar2);
		}
		pWVar10 = this.gun;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
		}
		pMVar6 = 0x0;
		bVar3 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_38,0x12);
		if (pWVar10 != null) {
			pWVar10._FireSwitch_k__BackingField = bVar3;
			uVar1 = (this._Current_k__BackingField).code;
			if (aWStack_38[0].code == uVar1) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
				if (bVar3) {
					return;
				}
				Wardraft_Weapons_Attachments_GunAttachments.EnsureMounted(this,aWStack_38[0],pMVar6);
				return;
			}
			pUVar7 = this.instances;
			(this._Current_k__BackingField).code = aWStack_38[0].code;
			aWStack_48[0].code = uVar1;
			if (pUVar7 != null) {
				uVar9 = 0;
				do {
					if ((long)(int)pUVar7.Length <= (long)uVar9) {
						gunRoot = UnityEngine_Component.get_gameObject(this);
						Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(gunRoot,this._Spec_k__BackingField,aWStack_38[0],this.strippedOriginals, in_x4);
						pWVar10 = this.gun;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
						pWVar5 = 0x0;
						if (!bVar3) {
							if (this.gun == null) break;
							pWVar5 = Wardraft_Weapons_Gun.get_BaseData(this.gun);
							WVar2.code = aWStack_38[0].code;
							if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
							}
							pWVar5 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar5,WVar2);
						}
						if (pWVar10 != null) {
							Wardraft_Weapons_Gun.SetEffectiveData(pWVar10,pWVar5);
							if (this.gun != null) {
								Wardraft_Weapons_Gun.RefreshSights(this.gun);
								pSVar8 = this.Changed;
								if (pSVar8 == null) {
									return;
								}
								(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
								return;
							}
						}
						break;
					}
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					slot = (byte)uVar9;
					id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,slot);
					pMVar6 = 0x0;
					bVar4 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,slot);
					if (bVar4 == id) {
						pUVar7 = this.instances;
						if (pUVar7 == null) break;
						x = pUVar7[uVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar6 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if ((id != 0) && (!bVar3)) {
							Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
		LAB_029b5398:
							Wardraft_Weapons_Attachments_GunAttachments.Add(this,slot,id,in_x3);
						}
					}
					else {
						Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar6);
						if (id != 0) goto LAB_029b5398;
					}
					pUVar7 = this.instances;
					uVar9 = uVar9 + 1;
				} while (pUVar7 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public void Apply(Loadout l)
	{
		ushort uVar1;
		byte slot;
		Wardraft_Weapons_Attachments_Loadout_o l_00;
		bool bVar2;
		byte id;
		byte bVar3;
		UnityEngine_GameObject_o *gunRoot;
		Wardraft_Weapons_GunData_o *pWVar4;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		UnityEngine_GameObject_array *pUVar6;
		System_Action_o *pSVar7;
		ulong uVar8;
		Wardraft_Weapons_Gun_o *pWVar9;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		aWStack_38[0].code = l.code;
		aWStack_48[0].code = 0;
		pWVar9 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar2) {
			return;
		}
		if (this._Spec_k__BackingField == null) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
			}
			aWStack_38[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		}
		else {
			aWStack_38[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this._Spec_k__BackingField,l);
		}
		pWVar9 = this.gun;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
		}
		pMVar5 = 0x0;
		bVar2 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_38,0x12);
		if (pWVar9 != null) {
			pWVar9._FireSwitch_k__BackingField = bVar2;
			uVar1 = (this._Current_k__BackingField).code;
			if (aWStack_38[0].code == uVar1) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
				if (bVar2) {
					return;
				}
				Wardraft_Weapons_Attachments_GunAttachments.EnsureMounted(this,aWStack_38[0],pMVar5);
				return;
			}
			pUVar6 = this.instances;
			(this._Current_k__BackingField).code = aWStack_38[0].code;
			aWStack_48[0].code = uVar1;
			if (pUVar6 != null) {
				uVar8 = 0;
				do {
					if ((long)(int)pUVar6.Length <= (long)uVar8) {
						gunRoot = UnityEngine_Component.get_gameObject(this);
						Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(gunRoot,this._Spec_k__BackingField,aWStack_38[0],this.strippedOriginals, in_x4);
						pWVar9 = this.gun;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_38);
						pWVar4 = 0x0;
						if (!bVar2) {
							if (this.gun == null) break;
							pWVar4 = Wardraft_Weapons_Gun.get_BaseData(this.gun);
							l_00.code = aWStack_38[0].code;
							if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
							}
							pWVar4 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar4,l_00);
						}
						if (pWVar9 != null) {
							Wardraft_Weapons_Gun.SetEffectiveData(pWVar9,pWVar4);
							if (this.gun != null) {
								Wardraft_Weapons_Gun.RefreshSights(this.gun);
								pSVar7 = this.Changed;
								if (pSVar7 == null) {
									return;
								}
								(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
								return;
							}
						}
						break;
					}
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					slot = (byte)uVar8;
					id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,slot);
					pMVar5 = 0x0;
					bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,slot);
					if (bVar3 == id) {
						pUVar6 = this.instances;
						if (pUVar6 == null) break;
						x = pUVar6[uVar8];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar5 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if ((id != 0) && (!bVar2)) {
							Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar5);
		LAB_029b5398:
							Wardraft_Weapons_Attachments_GunAttachments.Add(this,slot,id,in_x3);
						}
					}
					else {
						Wardraft_Weapons_Attachments_GunAttachments.Remove(this,slot,pMVar5);
						if (id != 0) goto LAB_029b5398;
					}
					pUVar6 = this.instances;
					uVar8 = uVar8 + 1;
				} while (pUVar6 != null);
			}
		}
		ThrowNullReferenceException();
	}

	private void EnsureMounted(Loadout l)
	{
		byte id;
		bool bVar1;
		MethodInfo *in_x3;
		UnityEngine_GameObject_array *pUVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [4];

		aWStack_48[0].code = l.code;
		pUVar2 = this.instances;
		if (pUVar2 != null) {
			uVar3 = 0;
			do {
				if ((long)(int)pUVar2.Length <= (long)uVar3) {
					return;
				}
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,(byte)uVar3);
				if (id != 0) {
					pUVar2 = this.instances;
					if (pUVar2 == null) break;
					x = pUVar2[uVar3];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
						if (bVar1) {
							Wardraft_Weapons_Attachments_GunAttachments.Add(this,(byte)uVar3,id,in_x3);
						}
					}
				}
				pUVar2 = this.instances;
				uVar3 = uVar3 + 1;
			} while (pUVar2 != null);
		}
		ThrowNullReferenceException();
	}

	private void Add(AttachmentSlot slot, AttachmentId id)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		int layer;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *__this_00;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Object_o *__this_01;
		System_String_o *value;
		UnityEngine_GameObject_o *pUVar6;
		Wardraft_Weapons_Attachments_ReticleEyeGate_o *__this_02;
		Wardraft_Weapons_OpticZero_o *__this_03;
		Wardraft_Weapons_ScopeView_o *__this_04;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *x;
		System_Object_array *pSVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		UnityEngine_GameObject_array *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		uint uVar13;
		Wardraft_Weapons_Gun_o *pWVar14;
		Wardraft_Weapons_MuzzleEffects_o *x_00;
		Wardraft_Weapons_GunRecoil_o *pWVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Bounds_o UStack_78;

		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
		if (bVar2) {
			__this_00 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
			pWVar4 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(this,slot,id,method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if ((pWVar4 != null) && (!bVar2)) {
				if (__this_00 != null) {
					pUVar5 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Prefab(__this_00,id,pWVar4.variant);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (bVar2) {
						return;
					}
					pUVar12 = pWVar4.point;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar9 = Method_UnityEngine_Object_Instantiate<GameObject>__;
					__this_01 =  UnityEngine_Object.Instantiate<object>(pUVar5,pUVar12,false,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					if ((pUVar5 != null) && (value = UnityEngine_Object.get_name(pUVar5), __this_01 != null)) {
						method_01 = 0x0;
						UnityEngine_Object.set_name(__this_01,value);
						pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
						if (pUVar12 != null) {
							UnityEngine_Transform.set_localPosition(pUVar12,UnityEngine_Vector3.zeroVector);
							pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
							if (pUVar12 != null) {
								UnityEngine_Transform.set_localRotation(pUVar12,UnityEngine_Quaternion.identityQuaternion);
								pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
								fVar16 = pWVar4.scale;
								if (fVar16 <= 0.0) {
									fVar16 = 1.0;
								}
								if (pUVar12 != null) {
									pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
									UVar18.z = fVar16 * (pUVar10.oneVector).z;
									UVar18.y = fVar16 * (pUVar10.oneVector).y;
									UVar18.x = fVar16 * (pUVar10.oneVector).x;
									UnityEngine_Transform.set_localScale(pUVar12,UVar18);
									pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
									pUVar6 = UnityEngine_Component.get_gameObject(this);
									if (pUVar6 != null) {
										layer = UnityEngine_GameObject.get_layer(pUVar6);
										Wardraft_Weapons_Attachments_GunAttachments.SetLayer(pUVar12,layer,method_01);
										pUVar11 = this.instances;
										if (pUVar11 != null) {
											if ((uint)slot < (uint)pUVar11.Length) {
												pUVar11[slot] = __this_01;
												func_0x026009b8(pUVar11.m_Items + slot,__this_01);
												if (slot == 2) {
													Wardraft_Weapons_Attachments_GunAttachments.SetupGripHold(this,__this_01,method_01);
												}
												else if (slot == 1) {
													pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
													if (pUVar12 == null) goto LAB_029b66a8;
													pUVar12 = UnityEngine_Transform.Find(pUVar12,"MuzzleEnd");
													x_00 = this.fx;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
													if (bVar2) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar12, 0x0);
														if (bVar2) {
															if (this.fxSaved == false) {
																if ((this.fx == null) || (pUVar7 = UnityEngine_Component.get_transform(this.fx), pUVar7 == null)) goto LAB_029b66a8;
																UVar18 = UnityEngine_Transform.get_localPosition(pUVar7);
																(this.fxLocal).x = UVar18.x;
																(this.fxLocal).y = UVar18.y;
																(this.fxLocal).z = UVar18.z;
																this.fxSaved = true;
															}
															if (((this.fx == null) || (pUVar7 = UnityEngine_Component.get_transform(this.fx), pUVar12 == null)) || (UVar18 = UnityEngine_Transform.get_position(pUVar12), pUVar7 == null)) goto LAB_029b66a8;
															UnityEngine_Transform.set_position(pUVar7,UVar18);
														}
													}
												}
												else if (slot == 0) {
													pWVar14 = this.gun;
													pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
													if ((pUVar12 == null) || (pUVar12 = UnityEngine_Transform.Find(pUVar12,"AxisRear"), pWVar14 == null)) goto LAB_029b66a8;
													pWVar14._OpticRear_k__BackingField = pUVar12;
													func_0x026009b8(&pWVar14._OpticRear_k__BackingField);
													pWVar14 = this.gun;
													pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
													if ((pUVar12 == null) || (pUVar12 = UnityEngine_Transform.Find(pUVar12,"AxisFront"), pWVar14 == null)) goto LAB_029b66a8;
													pWVar14._OpticFront_k__BackingField = pUVar12;
													func_0x026009b8(&pWVar14._OpticFront_k__BackingField);
													pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
													if (pUVar12 == null) goto LAB_029b66a8;
													pUVar12 = UnityEngine_Transform.Find(pUVar12,"Lens");
													pWVar14 = this.gun;
													bVar3 = Wardraft_Weapons_Attachments_GunAttachments.OpticKindOf(id,method_00);
													if (pWVar14 == null) goto LAB_029b66a8;
													pWVar14._OpticKind_k__BackingField = bVar3;
													pWVar14 = this.gun;
													if (pWVar14 == null) goto LAB_029b66a8;
													pWVar14._OpticReticle_k__BackingField = pUVar12;
													func_0x026009b8(&pWVar14._OpticReticle_k__BackingField,pUVar12);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Object.op_Inequality(pUVar12, 0x0);
													pUVar5 = 0x0;
													if (bVar2) {
														if (pUVar12 == null) goto LAB_029b66a8;
														pUVar5 =  UnityEngine_Component.GetComponent<object>(pUVar12,  Method_UnityEngine_Component_GetComponent<Renderer>__);
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
													if (bVar2) {
														if (this.gun == null) goto LAB_029b66a8;
														if (this.gun._OpticKind_k__BackingField == 1) {
															if (((pUVar12 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pUVar12), pUVar6 == null)) || (__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<ReticleEyeGate>__), __this_02 == null)) goto LAB_029b66a8;
															Wardraft_Weapons_Attachments_ReticleEyeGate.Setup(__this_02,this.gun,pUVar5,pMVar9);
														}
													}
													__this_03 =  UnityEngine_GameObject.GetComponentInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentInChildren<OpticZero>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar2 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
													if (bVar2) {
														if (__this_03 == null) goto LAB_029b66a8;
														Wardraft_Weapons_OpticZero.Setup(__this_03,this.gun,pUVar5);
													}
													__this_04 =  UnityEngine_GameObject.GetComponentInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar2 = UnityEngine_Object.op_Inequality(__this_04, 0x0);
													if (bVar2) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
														if (bVar2) {
															if (pUVar5 == null) goto LAB_029b66a8;
															UnityEngine_Renderer.get_bounds(&UStack_78,pUVar5);
															pUVar12 = UnityEngine_Component.get_transform(pUVar5);
															if (pUVar12 == null) goto LAB_029b66a8;
															UVar18 = UnityEngine_Transform.get_lossyScale(pUVar12);
															pUVar12 = UnityEngine_Component.get_transform(pUVar5);
															if (pUVar12 == null) goto LAB_029b66a8;
															fVar16 = UVar18.x;
															if (UVar18.x <= 0.0001) {
																fVar16 = 0.0001;
															}
															UVar18 = UnityEngine_Transform.get_lossyScale(pUVar12);
															fVar16 = (UStack_78.m_Extents.x / fVar16) * UVar18.x;
														}
														else {
															fVar16 = 0.012;
														}
														x =  UnityEngine_GameObject.GetComponent<object>(__this_01,  Method_UnityEngine_GameObject_GetComponent<AttachmentInfo>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar2 = UnityEngine_Object.op_Inequality(x,null);
														if (bVar2) {
															if (x == null) goto LAB_029b66a8;
															fVar17 = *(float *)((long)&x[1].monitor + 4);
															if (0.0 < fVar17) {
																pUVar12 = UnityEngine_GameObject.get_transform(__this_01);
																if (pUVar12 == null) goto LAB_029b66a8;
																UVar18 = UnityEngine_Transform.get_lossyScale(pUVar12);
																fVar16 = fVar17 * UVar18.x;
															}
														}
														if (__this_04 == null) goto LAB_029b66a8;
														Wardraft_Weapons_ScopeView.Setup(__this_04,this.gun,pUVar5, __this_03,fVar16);
														if (this.gun == null) goto LAB_029b66a8;
														pWVar15 = this.gun.recoil;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pWVar15, 0x0);
														if (bVar2) {
															if (this.gun == null) goto LAB_029b66a8;
															pWVar15 = this.gun.recoil;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
															pUVar12 = 0x0;
															if (bVar2) {
																if (pUVar5 == null) goto LAB_029b66a8;
																pUVar12 = UnityEngine_Component.get_transform(pUVar5);
															}
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar2 = UnityEngine_Object.op_Inequality(x,null);
															if (bVar2) {
																if (x == null) goto LAB_029b66a8;
																fVar16 = *(float *)&x[1].m_CachedPtr;
															}
															else {
																fVar16 = 0.2;
															}
															if (pWVar15 == null) goto LAB_029b66a8;
															Wardraft_Weapons_GunRecoil.SetScope(pWVar15,__this_04,pUVar12,fVar16);
														}
													}
												}
												pMVar9 = Method_UnityEngine_GameObject_GetComponentsInChildren<GunLaser>__;
												pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<GunLaser>__);
												if (pSVar8 == null) goto LAB_029b66a8;
												uVar1 = (uint)pSVar8.Length;
												if ((int)uVar1 < 1) {
													return;
												}
												uVar13 = 0;
												while (uVar13 < uVar1) {
													if (pSVar8[(int)uVar13] == null) goto LAB_029b66a8;
													Wardraft_Weapons_Attachments_GunLaser.Setup( pSVar8[(int)uVar13],this.gun,pMVar9);
													uVar1 = (uint)pSVar8.Length;
													uVar13 = uVar13 + 1;
													if ((int)uVar1 <= (int)uVar13) {
														return;
													}
												}
											}
											ThrowIndexOutOfRangeException();
										}
									}
								}
							}
						}
					}
				}
		LAB_029b66a8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Remove(AttachmentSlot slot)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o **ppUVar3;
		UnityEngine_Object_o *x;
		System_Object_array *pSVar4;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_array *pUVar5;
		UnityEngine_Object_o *x_00;
		uint uVar6;
		Wardraft_Weapons_Gun_o *pWVar7;
		Wardraft_Weapons_GunRecoil_o *pWVar8;
		Wardraft_Weapons_MuzzleEffects_o *x_01;

		pUVar5 = this.instances;
		if (pUVar5 == null) goto LAB_029b5db4;
		if ((uint)pUVar5.Length <= (uint)slot) {
		LAB_029b5db8:
			ThrowIndexOutOfRangeException();
		}
		ppUVar3 = pUVar5.m_Items + slot;
		x_00 = *ppUVar3;
		*ppUVar3 = 0x0;
		func_0x026009b8(ppUVar3,0);
		if (slot == 2) {
			pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<GunForegrip>__);
			if (pSVar4 == null) goto LAB_029b5db4;
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					if (uVar1 <= uVar6) goto LAB_029b5db8;
					if (pSVar4[(int)uVar6] == null) goto LAB_029b5db4;
					Wardraft_Weapons_GunForegrip.set_GripOverride(pSVar4[(int)uVar6], 0x0);
					uVar1 = (uint)pSVar4.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
		}
		else if (slot == 1) {
			x_01 = this.fx;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
			if ((bVar2) && (this.fxSaved != false)) {
				if ((this.fx == null) || (__this_00 = UnityEngine_Component.get_transform(this.fx), __this_00 == null)) goto LAB_029b5db4;
				UnityEngine_Transform.set_localPosition(__this_00,this.fxLocal);
			}
		}
		else if (slot == 0) {
			pWVar7 = this.gun;
			if (pWVar7 == null) goto LAB_029b5db4;
			pWVar7._OpticReticle_k__BackingField = 0x0;
			func_0x026009b8(&pWVar7._OpticReticle_k__BackingField,0);
			pWVar7._OpticFront_k__BackingField = 0x0;
			func_0x026009b8(&pWVar7._OpticFront_k__BackingField,0);
			pWVar7._OpticRear_k__BackingField = 0x0;
			func_0x026009b8(&pWVar7._OpticRear_k__BackingField,0);
			if (this.gun == null) goto LAB_029b5db4;
			pWVar8 = this.gun.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar2) {
					if (x_00 == null) goto LAB_029b5db4;
					x =  UnityEngine_GameObject.GetComponentInChildren<object>(x_00,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if ((this.gun == null) || (pWVar8 = this.gun.recoil, pWVar8 == null)) goto LAB_029b5db4;
						Wardraft_Weapons_GunRecoil.SetScope(pWVar8,0x0,0x0,0.0);
					}
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar2) {
			return;
		}
		if (x_00 != null) {
			UnityEngine_GameObject.SetActive(x_00,false);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,x_00);
			return;
		}
		LAB_029b5db4:
		ThrowNullReferenceException();
	}

	public static void SetMuzzleStripped(GameObject gunRoot, GunSpec spec, bool on, Dictionary<MeshFilter, Mesh> originals)
	{
		UnityEngine_Object_o *y;
		int iVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *this;
		System_Object_array *pSVar5;
		UnityEngine_Object_o *y_00;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;
		System_String_o *part;
		MethodInfo *method_00;
		System_Collections_Generic_List_AttachmentLibrary_IronsEntry__o *pSVar7;
		ulong uVar8;
		ulong uVar9;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Object_o *pUStack_68;
		System_Object_array *pSVar6;

		pUStack_68 = 0x0;
		if (spec == null) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(gunRoot,null);
		if (bVar3) {
			return;
		}
		this = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(this,null);
		if (bVar3) {
			return;
		}
		if (this == null) goto LAB_029b718c;
		if (this.muzzleStripped == null) {
			pSVar7 = this.ironsFolded;
			if (pSVar7 == null) {
				return;
			}
			bVar3 = false;
		LAB_029b6e54:
			if ((bVar3 == false) && (pSVar7._size < 1)) {
				return;
			}
		}
		else {
			iVar1 = this.muzzleStripped._size;
			pSVar7 = this.ironsFolded;
			bVar3 = 0 < iVar1;
			if (pSVar7 != null) goto LAB_029b6e54;
			if (iVar1 < 1) {
				return;
			}
			bVar3 = true;
		}
		if ((gunRoot != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(gunRoot,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar5 != null)) {
			if (0 < (int)pSVar5.Length) {
				uVar9 = 0;
				uVar8 = pSVar5.Length & 0xffffffff;
				pSVar6 = pSVar5;
				do {
					if (uVar8 <= uVar9) {
						ThrowIndexOutOfRangeException(pSVar6);
					}
					x = pSVar5[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(x,null);
					pSVar6 = (ulong)bVar4;
					if (!bVar4) {
						if (originals == null) goto LAB_029b718c;
						method_00 = &pUStack_68;
						bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(originals, x,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TryGetValue__);
						y_00 = pUStack_68;
						if (!bVar4) {
							if (x == null) goto LAB_029b718c;
							y_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
						}
						pUVar10 = y_00;
						if (on) {
							if (x == null) goto LAB_029b718c;
							t = UnityEngine_Component.get_transform(x);
							root = UnityEngine_GameObject.get_transform(gunRoot);
							part = Wardraft_Weapons_Attachments_GunAttachments.PathUnder(t,root,method_00);
							pUVar10 = 0x0;
							if ((bVar3 & on) != 0) {
								pUVar10 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Stripped(this,spec.dataName,part);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
							if (!bVar4) {
								pUVar10 = y_00;
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar10,null);
						y = y_00;
						if (!bVar4) {
							y = pUVar10;
						}
						if (x == null) goto LAB_029b718c;
						pUVar10 =  UnityEngine_MeshFilter.get_sharedMesh(x);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar10,y);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						if (!bVar4) {
							bVar4 = UnityEngine_Object.op_Inequality(y,y_00);
							if ((bVar4) && (bVar4 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( originals,x,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_ContainsKey__), !bVar4)) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(originals, x,y_00,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
							}
							UnityEngine_MeshFilter.set_sharedMesh(x,y);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
						}
						bVar4 = UnityEngine_Object.op_Equality(y,y_00);
						pSVar6 = (ulong)bVar4;
						if (bVar4) {
							bVar4 = System_Collections_Generic_Dictionary<object,_object>.Remove(originals, x,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_Remove__);
							pSVar6 = (ulong)bVar4;
						}
					}
					uVar2 = (uint)pSVar5.Length;
					uVar8 = (ulong)uVar2;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar2);
			}
			return;
		}
		LAB_029b718c:
		ThrowNullReferenceException();
	}

	public static void SetBodyVariant(GameObject gunRoot, GunSpec spec, Loadout l, Dictionary<MeshFilter, Mesh> originals)
	{
		byte bVar1;
		byte bVar2;
		MethodInfo *in_x5;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		aWStack_38[0].code = l.code;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,1);
		bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,0);
		Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(gunRoot,spec,bVar1 != 0,bVar2 != 0,originals,in_x5);
		return;
	}

	public static void SetBodyVariant(GameObject gunRoot, GunSpec spec, bool muzzle, bool ironsDown, Dictionary<MeshFilter, Mesh> originals)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *this;
		System_Object_array *pSVar5;
		UnityEngine_Object_o *y;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;
		System_String_o *part;
		Wardraft_Weapons_Attachments_AttachmentLibrary_IronsEntry_o *pWVar7;
		MethodInfo *method_00;
		System_Collections_Generic_List_AttachmentLibrary_IronsEntry__o *pSVar8;
		ulong uVar9;
		UnityEngine_Object_o *pUVar10;
		ulong uVar11;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *pUVar12;
		bool bVar13;
		UnityEngine_Object_o *pUStack_68;
		System_Object_array *pSVar6;

		pUStack_68 = 0x0;
		if (spec == null) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(gunRoot,null);
		if (bVar3) {
			return;
		}
		this = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(this,null);
		if (bVar3) {
			return;
		}
		if (this == null) goto LAB_029b718c;
		if (this.muzzleStripped == null) {
			pSVar8 = this.ironsFolded;
			if (pSVar8 == null) {
				return;
			}
			bVar3 = false;
		LAB_029b6e54:
			bVar13 = 0 < pSVar8._size;
			if ((bVar3 == false) && (pSVar8._size < 1)) {
				return;
			}
		}
		else {
			iVar1 = this.muzzleStripped._size;
			pSVar8 = this.ironsFolded;
			bVar3 = 0 < iVar1;
			if (pSVar8 != null) goto LAB_029b6e54;
			if (iVar1 < 1) {
				return;
			}
			bVar13 = false;
			bVar3 = true;
		}
		if ((gunRoot != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(gunRoot,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar5 != null)) {
			if (0 < (int)pSVar5.Length) {
				uVar11 = 0;
				uVar9 = pSVar5.Length & 0xffffffff;
				pSVar6 = pSVar5;
				do {
					if (uVar9 <= uVar11) {
						ThrowIndexOutOfRangeException(pSVar6);
					}
					x = pSVar5[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(x,null);
					pSVar6 = (ulong)bVar4;
					if (!bVar4) {
						if (originals == null) goto LAB_029b718c;
						method_00 = &pUStack_68;
						bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(originals, x,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TryGetValue__);
						y = pUStack_68;
						if (!bVar4) {
							if (x == null) goto LAB_029b718c;
							y =  UnityEngine_MeshFilter.get_sharedMesh(x);
						}
						pUVar12 = y;
						if (muzzle || ironsDown) {
							if (x == null) goto LAB_029b718c;
							t = UnityEngine_Component.get_transform(x);
							root = UnityEngine_GameObject.get_transform(gunRoot);
							part = Wardraft_Weapons_Attachments_GunAttachments.PathUnder(t,root,method_00);
							pUVar12 = 0x0;
							if ((bVar3 & muzzle) != 0) {
								pUVar12 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Stripped(this,spec.dataName,part);
							}
							if (((bVar13 & ironsDown) == 0) || (pWVar7 = Wardraft_Weapons_Attachments_AttachmentLibrary.Irons(this,spec.dataName,part), pWVar7 == null)) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
								if (!bVar4) {
									pUVar12 = y;
								}
							}
							else {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
								if (bVar4) {
									pUVar10 = pWVar7.both;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
									if (bVar4) {
										pUVar12 = pWVar7.both;
									}
								}
								else {
									pUVar12 = pWVar7.mesh;
								}
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
						pUVar10 = y;
						if (!bVar4) {
							pUVar10 = pUVar12;
						}
						if (x == null) goto LAB_029b718c;
						pUVar12 =  UnityEngine_MeshFilter.get_sharedMesh(x);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar12,pUVar10);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						if (!bVar4) {
							bVar4 = UnityEngine_Object.op_Inequality(pUVar10,y);
							if ((bVar4) && (bVar4 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( originals,x,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_ContainsKey__), !bVar4)) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(originals, x,y,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
							}
							UnityEngine_MeshFilter.set_sharedMesh(x,pUVar10);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
						}
						bVar4 = UnityEngine_Object.op_Equality(pUVar10,y);
						pSVar6 = (ulong)bVar4;
						if (bVar4) {
							bVar4 = System_Collections_Generic_Dictionary<object,_object>.Remove(originals, x,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_Remove__);
							pSVar6 = (ulong)bVar4;
						}
					}
					uVar2 = (uint)pSVar5.Length;
					uVar9 = (ulong)uVar2;
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar2);
			}
			return;
		}
		LAB_029b718c:
		ThrowNullReferenceException();
	}

	public static SightKind OpticKindOf(AttachmentId id)
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
		}
		bVar1 = Wardraft_Weapons_Attachments_Loadout.IsMagnified(id);
		if (bVar1) {
			bVar2 = 3;
		}
		else {
			bVar2 = 1;
			if (id == 2) {
				bVar2 = 2;
			}
		}
		return bVar2;
	}

	public static string PathUnder(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *str2;
		System_String_o *str0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(t,root);
			if (!bVar1) {
				if (t != null) {
					str2 = UnityEngine_Object.get_name(t);
					while( true ) {
						t = UnityEngine_Transform.get_parent(t);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(t,null);
						if (!bVar1) {
							return str2;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(t,root);
						if (!bVar1) {
							return str2;
						}
						if (t == null) break;
						str0 = UnityEngine_Object.get_name(t);
						str2 = System_String.Concat(str0,"/",str2);
					}
				}
				ThrowNullReferenceException();
			}
		}
		return "";
	}

	private void SetupGripHold(GameObject inst)
	{
		uint uVar1;
		int value;
		System_Object_array *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *parent;
		Wardraft_Interaction_HandGrabPoint_o *value_00;
		Wardraft_Interaction_HandPose_o *pWVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		long lVar5;
		UnityEngine_Quaternion_o value_01;

		pSVar2 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<GunForegrip>__);
		if (pSVar2 != null) {
			if (pSVar2.Length == 0) {
				return;
			}
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"SupportGripPoint");
			if ((inst != null) && (value = UnityEngine_GameObject.get_layer(inst), __this_00 != null)) {
				UnityEngine_GameObject.set_layer(__this_00,value);
				pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
				parent = UnityEngine_GameObject.get_transform(inst);
				if (pUVar3 != null) {
					UnityEngine_Transform.SetParent(pUVar3,parent,false);
					value_00 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<HandGrabPoint>__);
					pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar3 != null) {
						UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(ZEXT412(0xbbc49ba6) << 0x20));
						pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
						value_01 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3fc90fdb));
						if (pUVar3 != null) {
							UnityEngine_Transform.set_localRotation(pUVar3,value_01);
							pWVar4 = Wardraft_Weapons_Attachments_GunAttachments.PoseNamed("Support_WrenPDWVerticalGrip",method_00);
							if (value_00 != null) {
								value_00.pose = pWVar4;
								func_0x026009b8();
								value_00.customLeftHand = true;
								*(undefined8 *)&(value_00.positionOffset).z = 0x439891ec3ce94ee4;
								(value_00.positionOffset).x = 0.0215;
								(value_00.positionOffset).y = 0.03599;
								(value_00.rotationOffset).y = 162.77;
								(value_00.rotationOffset).z = 199.89;
								pWVar4 = Wardraft_Weapons_Attachments_GunAttachments.PoseNamed("Support_WrenPDWVerticalGrip_Left",method_01);
								value_00.leftPose = pWVar4;
								func_0x026009b8(&value_00.leftPose,pWVar4);
								*(undefined8 *)&(value_00.leftPositionOffset).z = 0x43924ccd3d1ba5e3;
								(value_00.leftPositionOffset).x = -0.02;
								(value_00.leftPositionOffset).y = 0.038;
								(value_00.leftRotationOffset).y = 197.21;
								(value_00.leftRotationOffset).z = 163.23;
								uVar1 = (uint)pSVar2.Length;
								if ((int)uVar1 < 1) {
									return;
								}
								lVar5 = 0;
								while( true ) {
									if (pSVar2[lVar5] == null) break;
									Wardraft_Weapons_GunForegrip.set_GripOverride(pSVar2[lVar5],value_00);
									uVar1 = (uint)pSVar2.Length;
									lVar5 = lVar5 + 1;
									if ((int)uVar1 <= (int)lVar5) {
										return;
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

	private static HandPose PoseNamed(string n)
	{
		bool bVar1;
		Wardraft_Interaction_HandPoseLibrary_o *x;
		System_String_o *a;
		Wardraft_Interaction_HandPose_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		x = Wardraft_Interaction_HandPoseLibrary.get_Instance();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		x_00 = 0x0;
		if (!bVar1) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,x.poses,  Method_System_Collections_Generic_List<HandPose>_GetEnumerator__);
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._list = SStack_68._list;
			SStack_50._current = SStack_68._current;
			do {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<HandPose>_MoveNext__);
					x_00 = SStack_50._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<HandPose>_Dispose__);
						return 0x0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				} while (!bVar1);
				a = UnityEngine_Object.get_name(x_00);
				bVar1 = System_String.op_Equality(a,n);
			} while (!bVar1);
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<HandPose>_Dispose__);
		}
		return x_00;
	}

	public GameObject Instance(AttachmentSlot slot)
	{
		UnityEngine_GameObject_array *pUVar1;

		pUVar1 = this.instances;
		if ((uint)slot < (uint)pUVar1.Length) {
			return pUVar1[slot];
		}
		ThrowIndexOutOfRangeException();
	}

	private static void SetLayer(Transform t, int layer)
	{
		int iVar1;
		int iVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *t_00;
		MethodInfo *method_00;

		if ((t != null) && (this = UnityEngine_Component.get_gameObject(t), this != null)) {
			UnityEngine_GameObject.set_layer(this,layer);
			iVar1 = UnityEngine_Transform.get_childCount(t);
			if (0 < iVar1) {
				iVar1 = 0;
				do {
					method_00 = 0x0;
					t_00 = UnityEngine_Transform.GetChild(t,iVar1);
					Wardraft_Weapons_Attachments_GunAttachments.SetLayer(t_00,layer,method_00);
					iVar1 = iVar1 + 1;
					iVar2 = UnityEngine_Transform.get_childCount(t);
				} while (iVar1 < iVar2);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GunAttachments_Mount__o *__this_00;
		UnityEngine_GameObject_array *pUVar1;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GunAttachments_Mount>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<GunAttachments_Mount>__ctor__);
		this.mounts = __this_00;
		func_0x026009b8(&this.mounts,__this_00);
		pUVar1 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,5);
		this.instances = pUVar1;
		func_0x026009b8();
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>__ctor__);
		this.strippedOriginals = __this_01;
		func_0x026009b8(&this.strippedOriginals,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

