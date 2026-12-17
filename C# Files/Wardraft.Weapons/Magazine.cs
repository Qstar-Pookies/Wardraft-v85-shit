// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Grabbable))]
public class Magazine : MonoBehaviour // TypeDefIndex: 122
{
	// Fields
	private static readonly List<Magazine> all; // 0x0
	[SerializeField]
	[Tooltip("Which guns this mag fits (must match the gun's MagazineWell).")]
	private MagazineType type; // 0x20
	[SerializeField]
	private int capacity; // 0x28
	[SerializeField]
	private int startingRounds; // 0x2C
	[CompilerGenerated]
	private int <Rounds>k__BackingField; // 0x30
	[CompilerGenerated]
	private Grabbable <Grabbable>k__BackingField; // 0x38
	[CompilerGenerated]
	private MagazineWell <InsertedInto>k__BackingField; // 0x40
	[CompilerGenerated]
	private BoxCollider <Shape>k__BackingField; // 0x48
	[CompilerGenerated]
	private Action RoundsChanged; // 0x50

	// Properties
	public static IReadOnlyList<Magazine> All { get; }
	public MagazineType Type { get; }
	public int Capacity { get; }
	public int BaseCapacity { get; }
	public int Rounds { get; set; }
	public bool IsEmpty { get; }
	public Grabbable Grabbable { get; set; }
	public MagazineWell InsertedInto { get; set; }
	public BoxCollider Shape { get; set; }

	// Methods

	public static IReadOnlyList<Magazine> get_All()
	{
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Weapons_Magazine.all;
	}

	public MagazineType get_Type()
	{
		return this.type;
	}

	public int get_Capacity()
	{
		return this.capacity;
	}

	public int get_BaseCapacity()
	{
		return this.capacity;
	}

	[CompilerGenerated]
	public int get_Rounds()
	{
		return this._Rounds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Rounds(int value)
	{
		this._Rounds_k__BackingField = value;
		return;
	}

	public bool get_IsEmpty()
	{
		return this._Rounds_k__BackingField < 1;
	}

	[CompilerGenerated]
	public Grabbable get_Grabbable()
	{
		return this._Grabbable_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Grabbable(Grabbable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o **ppWVar4;

		ppWVar4 = &this._Grabbable_k__BackingField;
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
	public MagazineWell get_InsertedInto()
	{
		return this._InsertedInto_k__BackingField;
	}

	[CompilerGenerated]
	public void set_InsertedInto(MagazineWell value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_MagazineWell_o **ppWVar4;

		ppWVar4 = &this._InsertedInto_k__BackingField;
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
	public BoxCollider get_Shape()
	{
		return this._Shape_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Shape(BoxCollider value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_BoxCollider_o **ppUVar4;

		ppUVar4 = &this._Shape_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public void add_RoundsChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.RoundsChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RoundsChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_RoundsChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.RoundsChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RoundsChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	private void Awake()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		UnityEngine_BoxCollider_o *pUVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		this._Grabbable_k__BackingField = pWVar4;
		func_0x026009b8();
		pUVar5 =  UnityEngine_Component.GetComponentInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentInChildren<BoxCollider>__);
		this._Shape_k__BackingField = pUVar5;
		func_0x026009b8(&this._Shape_k__BackingField,pUVar5);
		iVar3 = this.startingRounds;
		iVar1 = this.capacity;
		if (iVar3 <= this.capacity) {
			iVar1 = iVar3;
		}
		iVar2 = 0;
		if (-1 < iVar3) {
			iVar2 = iVar1;
		}
		this._Rounds_k__BackingField = iVar2;
		return;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		Wardraft_Weapons_Magazine_o **ppWVar6;
		System_Collections_Generic_List_Magazine__o *pSVar7;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Magazine_array *pWVar8;

		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Magazine_TypeInfo,method);
		}
		pMVar5 = Method_System_Collections_Generic_List<Magazine>_Add__;
		pSVar7 = Wardraft_Weapons_Magazine.all;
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
					FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pWVar8 = pSVar7._items;
					pSVar7._size = uVar2 + 1;
					ppWVar6 = pWVar8.m_Items + (int)uVar2;
					*ppWVar6 = this;
				}
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int index;
		System_Collections_Generic_List_Magazine__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Magazine_TypeInfo,method);
		}
		__this_00 = Wardraft_Weapons_Magazine.all;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Magazine>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void SetRounds(int rounds)
	{
		int iVar1;
		int iVar2;
		System_Action_o *pSVar3;

		iVar1 = this.capacity;
		if (rounds <= this.capacity) {
			iVar1 = rounds;
		}
		iVar2 = 0;
		if (-1 < rounds) {
			iVar2 = iVar1;
		}
		if (iVar2 != this._Rounds_k__BackingField) {
			pSVar3 = this.RoundsChanged;
			this._Rounds_k__BackingField = iVar2;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				return;
			}
		}
		return;
	}

	public bool TryTakeRound()
	{
		bool bVar1;
		System_Action_o *pSVar2;

		if (this._Rounds_k__BackingField < 1) {
			bVar1 = false;
		}
		else {
			pSVar2 = this.RoundsChanged;
			this._Rounds_k__BackingField = this._Rounds_k__BackingField + -1;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			}
			bVar1 = true;
		}
		return bVar1;
	}

	public void .ctor()
	{
		this.capacity = 0xb;
		this.startingRounds = 0xb;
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
		System_Collections_Generic_List_Magazine__o *this;
		Wardraft_Weapons_Magazine_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Magazine>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<Magazine>__ctor__);
		Wardraft_Weapons_Magazine.all = this;
		pWVar4 = Wardraft_Weapons_Magazine_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

