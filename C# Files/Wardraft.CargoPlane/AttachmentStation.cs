// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct AttachmentStation.Entry // TypeDefIndex: 326
{
	// Fields
	public GunSpec spec; // 0x0
	public GameObject prefab; // 0x8
	public GameObject mag; // 0x10
	public AttachmentStats.GunInfo info; // 0x18
	public int magRounds; // 0x34
}

// Namespace: 
[CompilerGenerated]
private struct AttachmentStation.<>c__DisplayClass80_0 // TypeDefIndex: 327
{
	// Fields
	public float from; // 0x0
	public float t; // 0x4
}

// Namespace: 
[CompilerGenerated]
private sealed class AttachmentStation.<IdleGuns>d__54 : IEnumerable<ValueTuple<GameObject, GameObject, GunSpec>>, IEnumerable, IEnumerator<ValueTuple<GameObject, GameObject, GunSpec>>, IEnumerator, IDisposable // TypeDefIndex: 328
{
	// Fields
	private int <>1__state; // 0x10
	[TupleElementNames(new[] { "prefab", "mag", "spec" })]
	private ValueTuple<GameObject, GameObject, GunSpec> <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x30
	public AttachmentStation <>4__this; // 0x38
	private List.Enumerator<AttachmentStation.Entry> <>7__wrap1; // 0x40

	// Properties
	private ValueTuple<GameObject, GameObject, GunSpec> System.Collections.Generic.IEnumerator<(UnityEngine.GameObjectprefab,UnityEngine.GameObjectmag,Wardraft.Weapons.Attachments.GunSpecspec)>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		System_Collections_Generic_List_Enumerator_AttachmentStation_Entry__o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		MethodInfo *method_00;
		undefined1 auVar3 [16];
		System_Collections_Generic_List_Enumerator_T__o aSStack_c0 [3];
		System_ValueTuple_object__object__object__o aSStack_78 [3];
		Wardraft_CargoPlane_AttachmentStation__IdleGuns_d__54_o **ppWStack_28;
		Wardraft_CargoPlane_AttachmentStation__IdleGuns_d__54_o *pWStack_18;

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWStack_18 = this;
		ppWStack_28 = &pWStack_18;
		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (this.__4__this == null) {
				ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
			}
			__this_00 = this.__4__this.guns;
			if (__this_00 == null) {
				ThrowNullReferenceException(0,auVar3._8_8_);
			}
			System_Collections_Generic_List<AttachmentStation_Entry>.GetEnumerator(aSStack_c0,__this_00,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_GetEnumerator__);
			func_0x05699ae0(aSStack_78,aSStack_c0,0x48);
			pSVar1 = &pWStack_18.__7__wrap1;
			func_0x05699ae0(pSVar1,aSStack_78,0x48);
			func_0x026009b8(pSVar1,0);
			this = pWStack_18;
		}
		this.__1__state = -3;
		bVar2 = System_Collections_Generic_List_Enumerator<AttachmentStation_Entry>.MoveNext(&this.__7__wrap1,  Method_System_Collections_Generic_List_Enumerator<AttachmentStation_Entry>_MoveNext__);
		if (!bVar2) {
			Wardraft_CargoPlane_AttachmentStation_<IdleGuns>d__54.<>m__Finally1(pWStack_18,method_00);
			*(undefined8 *)&(pWStack_18.__7__wrap1)._current.info.seat = 0;
			(pWStack_18.__7__wrap1)._current.info.mass = 0.0;
			(pWStack_18.__7__wrap1)._current.info.length = 0.0;
			(pWStack_18.__7__wrap1)._current.mag = 0x0;
			(pWStack_18.__7__wrap1)._current.info.rockIn = false;
			(pWStack_18.__7__wrap1)._current.info.revolver = false;
			(pWStack_18.__7__wrap1)._current.info.bolt = false;
			(pWStack_18.__7__wrap1)._current.info.pump = false;
			(pWStack_18.__7__wrap1)._current.info.chamberPlusOne = false;
			*(undefined3 *)&(pWStack_18.__7__wrap1)._current.info.field_0x15 = 0;
			(pWStack_18.__7__wrap1)._current.info.magRounds = 0;
			(pWStack_18.__7__wrap1)._current.info.tube = 0;
			(pWStack_18.__7__wrap1)._index = 0;
			(pWStack_18.__7__wrap1)._version = 0;
			(pWStack_18.__7__wrap1)._list = 0x0;
			(pWStack_18.__7__wrap1)._current.prefab = 0x0;
			(pWStack_18.__7__wrap1)._current.spec = 0x0;
		}
		else {
			aSStack_78[0].Item1 = 0x0;
			aSStack_78[0].Item2 = 0x0;
			aSStack_78[0].Item3 = 0x0;
			System_ValueTuple<object,_object,_object>.ctor(aSStack_78,(pWStack_18.__7__wrap1)._current.prefab, (pWStack_18.__7__wrap1)._current.mag, (pWStack_18.__7__wrap1)._current.spec,  Method_System_ValueTuple<GameObject,_GameObject,_GunSpec>__ctor__);
			(pWStack_18.__2__current).Item3 = aSStack_78[0].Item3;
			(pWStack_18.__2__current).Item2 = aSStack_78[0].Item2;
			(pWStack_18.__2__current).Item1 = aSStack_78[0].Item1;
			func_0x026009b8(&pWStack_18.__2__current,0);
			pWStack_18.__1__state = 1;
		}
		return bVar2;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
	}

	[DebuggerHidden]
	private ValueTuple<GameObject, GameObject, GunSpec> System.Collections.Generic.IEnumerator<(UnityEngine.GameObjectprefab,UnityEngine.GameObjectmag,Wardraft.Weapons.Attachments.GunSpecspec)>.get_Current()
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_GameObject_o *pUVar2;

		pUVar2 = (this.__2__current).Item2;
		pUVar1 = (this.__2__current).Item1;
		__return_storage_ptr__.Item3 = (this.__2__current).Item3;
		__return_storage_ptr__.Item2 = pUVar2;
		__return_storage_ptr__.Item1 = pUVar1;
		return;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_AttachmentStation_<IdleGuns>d__54_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		UnityEngine_GameObject_o *pUStack_40;
		UnityEngine_GameObject_o *pUStack_38;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_30;

		pWStack_30 = (this.__2__current).Item3;
		pUStack_38 = (this.__2__current).Item2;
		pUStack_40 = (this.__2__current).Item1;
		pIVar1 =  func_0x02600b74(System_ValueTuple<GameObject,_GameObject,_GunSpec>_TypeInfo,&pUStack_40);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<ValueTuple<GameObject, GameObject, GunSpec>> System.Collections.Generic.IEnumerable<(UnityEngine.GameObjectprefab,UnityEngine.GameObjectmag,Wardraft.Weapons.Attachments.GunSpecspec)>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_CargoPlane_AttachmentStation__IdleGuns_d__54_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_AttachmentStation_<IdleGuns>d__54_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_CargoPlane_AttachmentStation__IdleGuns_d__54_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_AttachmentStation_<IdleGuns>d__54_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class AttachmentStation : MonoBehaviour // TypeDefIndex: 329
{
	// Fields
	public StationZone zone; // 0x20
	public StationHologram hologram; // 0x28
	public StationPanel panel; // 0x30
	public StationUi ui; // 0x38
	public StationProjector projector; // 0x40
	public GameObject localUi; // 0x48
	public AudioSource sfx; // 0x50
	public AudioClip clickClip; // 0x58
	public AudioClip buildClip; // 0x60
	public AudioClip deniedClip; // 0x68
	[Header("(2026-11-17) Deploy sounds, one per stage (synthesized by PlaneBuilder.AttachmentStation; local only)")]
	public AudioClip powerUpClip; // 0x70
	public AudioClip coneClip; // 0x78
	public AudioClip ringsClip; // 0x80
	public AudioClip panelClip; // 0x88
	public AudioClip rowClip; // 0x90
	public AudioClip idleClip; // 0x98
	public AudioClip powerDownClip; // 0xA0
	public AudioClip switchClip; // 0xA8
	public AudioClip changeClip; // 0xB0
	[Tooltip("The soft idle hum while open (a second, looping source).")]
	public AudioSource idleSource; // 0xB8
	public const float IdleVolume = 0.16;
	[Tooltip("The text's mesh (baked from TextMeshPro by the builder; local frame = the text, it faces local -Z).")]
	[Header("(v65 plane revamp) "PICK YOUR GUN ATTACHMENTS" hologram text over the idle display (PlaneBuilder.Revamp)")]
	public Mesh idleTextMesh; // 0xC0
	public Material idleTextMaterial; // 0xC8
	[Tooltip("Direction toward the readers (world, flat): the text faces it.")]
	public Vector3 idleTextFacing; // 0xD0
	public static readonly string[] Order; // 0x0
	private readonly List<AttachmentStation.Entry> guns; // 0xE0
	private string[] names; // 0xE8
	private int index; // 0xF0
	private AttachmentId focus; // 0xF4
	private bool shown; // 0xF5
	[CompilerGenerated]
	private static AttachmentStation <Instance>k__BackingField; // 0x8
	[CompilerGenerated]
	private AttachmentStats.Sheet <LastBare>k__BackingField; // 0xF8
	[CompilerGenerated]
	private AttachmentStats.Sheet <LastNow>k__BackingField; // 0x120
	[CompilerGenerated]
	private StationIdleDisplay <IdleDisplay>k__BackingField; // 0x148
	private bool selfSet; // 0x150
	[CompilerGenerated]
	private readonly StationSequence <Sequence>k__BackingField; // 0x158
	private Vector3 panelScale; // 0x160
	private bool gunOut; // 0x16C
	private float lastDeploy; // 0x170
	private float stageT; // 0x174
	private float idleLevel; // 0x178
	public const float PowerDownPitch = 0.72;
	[CompilerGenerated]
	private int <PressFrame>k__BackingField; // 0x17C
	[CompilerGenerated]
	private int <DeployStartFrame>k__BackingField; // 0x180
	[TupleElementNames(new[] { "name", "t", "frame" })]
	public readonly List<ValueTuple<string, float, int>> SoundLog; // 0x188
	private AudioSource pitchSource; // 0x190

	// Properties
	public int Index { get; }
	public GunSpec CurrentSpec { get; }
	public static AttachmentStation Instance { get; set; }
	public AttachmentStats.Sheet LastBare { get; set; }
	public AttachmentStats.Sheet LastNow { get; set; }
	public StationIdleDisplay IdleDisplay { get; set; }
	public StationSequence Sequence { get; }
	public int PressFrame { get; set; }
	public int DeployStartFrame { get; set; }
	public bool IdleHumOn { get; }
	public int GunCount { get; }
	public bool Shown { get; }
	public string CurrentGunData { get; }

	// Methods

	public int get_Index()
	{
		return this.index;
	}

	public GunSpec get_CurrentSpec()
	{
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_58;

		__this_00 = this.guns;
		if (__this_00 != null) {
			if (__this_00._size < 1) {
				WStack_58.spec = 0x0;
			}
			else {
				System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_58,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
			}
			return WStack_58.spec;
		}
		ThrowNullReferenceException(0,method);
	}

	[CompilerGenerated]
	public static AttachmentStation get_Instance()
	{
		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_AttachmentStation._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(AttachmentStation value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_CargoPlane_AttachmentStation. _Instance_k__BackingField;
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
	public AttachmentStats.Sheet get_LastBare()
	{
		int iVar1;
		int iVar2;
		System_String_array *pSVar3;
		System_Single_array *pSVar4;
		System_Single_array *pSVar5;

		iVar1 = (this._LastBare_k__BackingField).mag;
		iVar2 = (this._LastBare_k__BackingField).reserve;
		pSVar3 = (this._LastBare_k__BackingField).text;
		pSVar5 = (this._LastBare_k__BackingField).bar;
		pSVar4 = (this._LastBare_k__BackingField).value;
		__return_storage_ptr__.magText = (this._LastBare_k__BackingField).magText;
		__return_storage_ptr__.bar = pSVar5;
		__return_storage_ptr__.value = pSVar4;
		__return_storage_ptr__.mag = iVar1;
		__return_storage_ptr__.reserve = iVar2;
		__return_storage_ptr__.text = pSVar3;
		return;
	}

	[CompilerGenerated]
	private void set_LastBare(AttachmentStats.Sheet value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_String_o *pSVar6;
		System_String_array *pSVar7;
		System_Single_array *pSVar8;

		pSVar8 = value.value;
		iVar4 = value.mag;
		iVar5 = value.reserve;
		pSVar7 = value.text;
		pSVar6 = value.magText;
		(this._LastBare_k__BackingField).bar = value.bar;
		(this._LastBare_k__BackingField).value = pSVar8;
		(this._LastBare_k__BackingField).magText = pSVar6;
		(this._LastBare_k__BackingField).mag = iVar4;
		(this._LastBare_k__BackingField).reserve = iVar5;
		(this._LastBare_k__BackingField).text = pSVar7;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._LastBare_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._LastBare_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public AttachmentStats.Sheet get_LastNow()
	{
		int iVar1;
		int iVar2;
		System_String_array *pSVar3;
		System_Single_array *pSVar4;
		System_Single_array *pSVar5;

		pSVar5 = (this._LastNow_k__BackingField).bar;
		pSVar4 = (this._LastNow_k__BackingField).value;
		iVar1 = (this._LastNow_k__BackingField).mag;
		iVar2 = (this._LastNow_k__BackingField).reserve;
		pSVar3 = (this._LastNow_k__BackingField).text;
		__return_storage_ptr__.magText = (this._LastNow_k__BackingField).magText;
		__return_storage_ptr__.bar = pSVar5;
		__return_storage_ptr__.value = pSVar4;
		__return_storage_ptr__.mag = iVar1;
		__return_storage_ptr__.reserve = iVar2;
		__return_storage_ptr__.text = pSVar3;
		return;
	}

	[CompilerGenerated]
	private void set_LastNow(AttachmentStats.Sheet value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_String_array *pSVar6;
		System_Single_array *pSVar7;
		System_Single_array *pSVar8;

		pSVar8 = value.bar;
		pSVar7 = value.value;
		iVar4 = value.mag;
		iVar5 = value.reserve;
		pSVar6 = value.text;
		(this._LastNow_k__BackingField).magText = value.magText;
		(this._LastNow_k__BackingField).bar = pSVar8;
		(this._LastNow_k__BackingField).value = pSVar7;
		(this._LastNow_k__BackingField).mag = iVar4;
		(this._LastNow_k__BackingField).reserve = iVar5;
		(this._LastNow_k__BackingField).text = pSVar6;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._LastNow_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._LastNow_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_CargoPlane_AttachmentStation. _Instance_k__BackingField;
		*ppWVar4 = this;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_AttachmentStation_o *x;

		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_AttachmentStation._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar4 = &Wardraft_CargoPlane_AttachmentStation. _Instance_k__BackingField;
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

	private void Start()
	{
		uint uVar1;
		uint uVar2;
		Wardraft_CargoPlane_AttachmentStation_Entry_o *pWVar3;
		bool bVar4;
		uint uVar5;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar6;
		System_String_o *a;
		Wardraft_Weapons_Gun_o *gun;
		System_Action_int__o *__this_00;
		System_Action_T1__T2__o *__this_01;
		System_Action_o *__this_02;
		System_Action_string__o *value;
		UnityEngine_Transform_o *pUVar7;
		System_Action_T__o *__this_03;
		Wardraft_CargoPlane_StationIdleDisplay_o *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar9;
		MethodInfo *in_x5;
		ulong uVar10;
		ulong uVar11;
		Wardraft_CargoPlane_AttachmentStation_Entry_array *pWVar12;
		undefined8 *puVar13;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar14;
		System_String_array *pSVar15;
		System_String_array **ppSVar16;
		Wardraft_CargoPlane_StationUi_o *pWVar17;
		Wardraft_CargoPlane_StationPanel_o *pWVar18;
		Wardraft_CargoPlane_StationHologram_o *pWVar19;
		Wardraft_CargoPlane_StationSequence_o *__this_04;
		Wardraft_CargoPlane_StationProjector_o *x_00;
		ulong uVar20;
		System_String_o *dataName;
		UnityEngine_Object_o *pUVar21;
		UnityEngine_Object_o *pUVar22;
		Wardraft_Weapons_MagazineWell_o *x_01;
		System_Collections_Generic_List_AttachmentStation_Entry__o *pSVar23;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar24;
		UnityEngine_Object_o *x_02;
		UnityEngine_GameObject_o *pUVar25;
		int iVar26;
		UnityEngine_Object_o *y;
		long lVar27;
		UnityEngine_Vector3_o UVar28;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_120;
		UnityEngine_Object_o *pUStack_118;
		UnityEngine_GameObject_o *pUStack_110;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_108;
		int iStack_100;
		int iStack_fc;
		undefined8 uStack_f8;
		float fStack_f0;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_e0;
		UnityEngine_Object_o *pUStack_d8;
		UnityEngine_GameObject_o *pUStack_d0;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_c8;
		int iStack_c0;
		int iStack_bc;
		bool bStack_b8;
		bool bStack_b7;
		bool bStack_b6;
		bool bStack_b5;
		bool bStack_b4;
		undefined3 uStack_b3;
		undefined8 uStack_b0;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_a0;

		fStack_f0 = 0.0;
		unique0x100005c2 = 0;
		pWStack_108 = 0x0;
		pUStack_110 = 0x0;
		uStack_f8._0_1_ = false;
		uStack_f8._1_1_ = false;
		uStack_f8._2_1_ = false;
		uStack_f8._3_1_ = false;
		uStack_f8._4_1_ = false;
		uStack_f8._5_3_ = 0;
		iStack_100 = 0;
		iStack_fc = 0;
		pUStack_118 = 0x0;
		pWStack_120 = 0x0;
		x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo);
		}
		pSVar15 = Wardraft_CargoPlane_AttachmentStation.Order;
		if (pSVar15 != null) {
			if (0 < (int)pSVar15.Length) {
				uVar20 = 0;
				uVar10 = pSVar15.Length & 0xffffffff;
				puVar13 = (undefined8 *)((ulong)&pWStack_120 | 8);
				do {
					if (uVar10 <= uVar20) goto LAB_026dc804;
					dataName = pSVar15[uVar20];
					if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(dataName);
					if (pWVar6 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar4) {
							if ((x == null) || (pWVar24 = x.items, pWVar24 == null)) goto LAB_026dc800;
							if (0 < (int)pWVar24.Length) {
								uVar10 = 0;
								uVar11 = pWVar24.Length & 0xffffffff;
								do {
									if (uVar11 <= uVar10) goto LAB_026dc804;
									pWVar14 = pWVar24[uVar10];
									if (pWVar14 == null) {
										pUVar21 = 0x0;
									}
									else {
										pUVar21 = pWVar14.prefab;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar21,null);
										pUVar21 = 0x0;
										if (bVar4) {
											if (pWVar14.prefab == null) goto LAB_026dc800;
											pUVar21 =  UnityEngine_GameObject.GetComponent<object>(pWVar14.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
										}
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar21,null);
									if (bVar4) {
										if (pUVar21 == null) goto LAB_026dc800;
										pUVar22 = pUVar21[1].monitor;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
										if (bVar4) {
											if (pUVar21[1].monitor == null) goto LAB_026dc800;
											a = UnityEngine_Object.get_name(pUVar21[1].monitor);
											bVar4 = System_String.op_Equality(a,dataName);
											if (bVar4) {
												if (pWVar14 == null) goto LAB_026dc800;
												pUVar21 = pWVar14.prefab;
												goto LAB_026dc040;
											}
										}
									}
									uVar5 = (uint)pWVar24.Length;
									uVar11 = (ulong)uVar5;
									uVar10 = uVar10 + 1;
								} while ((long)uVar10 < (long)(int)uVar5);
							}
							pUVar21 = 0x0;
		LAB_026dc040:
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Equality(pUVar21,null);
							if (!bVar4) {
								if ((pUVar21 == null) || (gun =  UnityEngine_GameObject.GetComponent<object>(pUVar21,  Method_UnityEngine_GameObject_GetComponent<Gun>__), gun == null)) goto LAB_026dc800;
								x_01 = gun.magazineWell;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(x_01,null);
								if (bVar4) {
									pWVar24 = x.items;
									if (pWVar24 == null) goto LAB_026dc800;
									if (0 < (int)pWVar24.Length) {
										uVar10 = 0;
										uVar11 = pWVar24.Length & 0xffffffff;
										do {
											if (uVar11 <= uVar10) goto LAB_026dc804;
											pWVar14 = pWVar24[uVar10];
											if (pWVar14 == null) {
												pUVar22 = 0x0;
											}
											else {
												pUVar22 = pWVar14.prefab;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
												pUVar22 = 0x0;
												if (bVar4) {
													if (pWVar14.prefab == null) goto LAB_026dc800;
													pUVar22 =  UnityEngine_GameObject.GetComponent<object>(pWVar14.prefab,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
												}
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
											if (bVar4) {
												if ((pUVar22 == null) || (gun.magazineWell == null)) goto LAB_026dc800;
												x_02 = pUVar22[1].monitor;
												y = gun.magazineWell.acceptedType;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Equality(x_02,y);
												if ((bVar4) && (iVar26 = (int)pUVar22[1].m_CachedPtr, 1 < iVar26)) {
													if (pWVar14 == null) goto LAB_026dc800;
													pUVar25 = pWVar14.prefab;
													goto LAB_026dc1e4;
												}
											}
											uVar5 = (uint)pWVar24.Length;
											uVar11 = (ulong)uVar5;
											uVar10 = uVar10 + 1;
										} while ((long)uVar10 < (long)(int)uVar5);
									}
									iVar26 = 0;
									pUVar25 = 0x0;
								}
								else {
									iVar26 = 0;
									pUVar25 = 0x0;
								}
		LAB_026dc1e4:
								pSVar23 = this.guns;
								puVar13[3] = 0;
								puVar13[2] = 0;
								puVar13[5] = 0;
								puVar13[4] = 0;
								puVar13[1] = 0;
								*puVar13 = 0;
								pWStack_120 = pWVar6;
								func_0x026009b8(&pWStack_120,pWVar6);
								pUStack_118 = pUVar21;
								func_0x026009b8(puVar13);
								pUStack_110 = pUVar25;
								func_0x026009b8(&pUStack_110,pUVar25);
								if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Weapons_Attachments_AttachmentStats.InfoOf(&WStack_a0,gun);
								pWVar6 = WStack_a0.spec;
								pMVar9 = Method_System_Collections_Generic_List<AttachmentStation_Entry>_Add__;
								pWStack_108 = WStack_a0.spec;
								unique0x100005ca = iVar26;
								if (pSVar23 == null) goto LAB_026dc800;
								pUStack_d8 = pUStack_118;
								pWStack_e0 = pWStack_120;
								pWStack_c8 = WStack_a0.spec;
								pUStack_d0 = pUStack_110;
								bStack_b8 = uStack_f8._0_1_;
								bStack_b7 = uStack_f8._1_1_;
								bStack_b6 = uStack_f8._2_1_;
								bStack_b5 = uStack_f8._3_1_;
								bStack_b4 = uStack_f8._4_1_;
								uStack_b3 = uStack_f8._5_3_;
								iStack_c0 = iStack_100;
								iStack_bc = iStack_fc;
								pWVar12 = pSVar23._items;
								pSVar23._version = pSVar23._version + 1;
								uStack_b0 = _fStack_f0;
								if (pWVar12 == null) goto LAB_026dc800;
								uVar5 = pSVar23._size;
								if (uVar5 < (uint)pWVar12.Length) {
									pSVar23._size = uVar5 + 1;
									*(undefined8 *)&pWVar12[(int)uVar5].info.seat = _fStack_f0;
									*(Wardraft_Weapons_Attachments_GunSpec_o **)&pWVar12[(int)uVar5].info = WStack_a0.spec;
									pWVar12[(int)uVar5].mag = pUStack_110;
									pWVar3 = pWVar12.m_Items + (int)uVar5;
									(pWVar3.info).rockIn = uStack_f8._0_1_;
									(pWVar3.info).revolver = uStack_f8._1_1_;
									(pWVar3.info).bolt = uStack_f8._2_1_;
									(pWVar3.info).pump = uStack_f8._3_1_;
									(pWVar3.info).chamberPlusOne = uStack_f8._4_1_;
									*(undefined3 *)&(pWVar3.info).field_0x15 = uStack_f8._5_3_;
									pWVar12[(int)uVar5].info.magRounds = iStack_100;
									pWVar12[(int)uVar5].info.tube = iStack_fc;
									pWVar12[(int)uVar5].prefab = pUStack_118;
									pWVar12[(int)uVar5].spec = pWStack_120;
									func_0x026009b8(pWVar12.m_Items + (int)uVar5,0);
								}
								else {
									WStack_a0.prefab._0_4_ = SUB84(pUStack_118,0);
									WStack_a0.prefab._4_4_ = (undefined4)((ulong)pUStack_118 >> 0x20);
									WStack_a0.spec = pWStack_120;
									WStack_a0.info.mass = SUB84(pWVar6,0);
									WStack_a0.info.length = (float)((ulong)pWVar6 >> 0x20);
									WStack_a0.mag._0_4_ = SUB84(pUStack_110,0);
									WStack_a0.mag._4_4_ = (undefined4)((ulong)pUStack_110 >> 0x20);
									WStack_a0.info.rockIn = uStack_f8._0_1_;
									WStack_a0.info.revolver = uStack_f8._1_1_;
									WStack_a0.info.bolt = uStack_f8._2_1_;
									WStack_a0.info.pump = uStack_f8._3_1_;
									WStack_a0.info.chamberPlusOne = uStack_f8._4_1_;
									WStack_a0.info._21_3_ = uStack_f8._5_3_;
									WStack_a0.info.magRounds = iStack_100;
									WStack_a0.info.tube = iStack_fc;
									WStack_a0._48_8_ = _fStack_f0;
									System_Collections_Generic_List<AttachmentStation_Entry>.AddWithResize(pSVar23,&WStack_a0, *(MethodInfo_35E3F18 **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
					}
					uVar5 = (uint)pSVar15.Length;
					uVar10 = (ulong)uVar5;
					uVar20 = uVar20 + 1;
				} while ((long)uVar20 < (long)(int)uVar5);
			}
			if (this.guns != null) {
				pSVar15 = func_0x02600adc(string___TypeInfo,this.guns._size);
				ppSVar16 = &this.names;
				*ppSVar16 = pSVar15;
				func_0x026009b8(ppSVar16,pSVar15);
				pSVar23 = this.guns;
				if (pSVar23 != null) {
					uVar20 = 0;
					lVar27 = 0x20;
					while ((long)uVar20 < (long)pSVar23._size) {
						pSVar15 = *ppSVar16;
						System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_a0,pSVar23,(int)uVar20,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
						if ((WStack_a0.spec == null) || (pSVar15 == null)) goto LAB_026dc800;
						if ((uint)pSVar15.Length <= uVar20) {
		LAB_026dc804:
							ThrowIndexOutOfRangeException();
						}
						*(System_String_o **)((long)pSVar15.m_Items + lVar27 + -0x20) = (WStack_a0.spec).display;
						func_0x026009b8();
						uVar20 = uVar20 + 1;
						lVar27 = lVar27 + 8;
						pSVar23 = this.guns;
						if (pSVar23 == null) goto LAB_026dc800;
					}
					uVar5 = UnityEngine_PlayerPrefs.GetInt("wd_station_gun",3);
					if (this.guns != null) {
						pWVar17 = this.ui;
						uVar2 = this.guns._size - 1;
						uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
						if ((int)uVar5 <= (int)uVar2) {
							uVar2 = uVar5;
						}
						uVar1 = 0;
						if (-1 < (int)uVar5) {
							uVar1 = uVar2;
						}
						this.index = uVar1;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar17,null);
						if (bVar4) {
							pWVar17 = this.ui;
							__this_00 = func_0x02600c80(System_Action<int>_TypeInfo);
							System_Action<int>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_SelectGun__, 0x0);
							if (pWVar17 == null) goto LAB_026dc800;
							Wardraft_CargoPlane_StationUi.add_GunPressed(pWVar17,__this_00);
							pWVar17 = this.ui;
							__this_01 =  func_0x02600c80(System_Action<AttachmentSlot,_int>_TypeInfo);
							System_Action<ByteEnum,_int>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_<Start>b__49_0__, 0x0);
							if (pWVar17 == null) goto LAB_026dc800;
							Wardraft_CargoPlane_StationUi.add_SlotPressed(pWVar17,__this_01);
							pWVar17 = this.ui;
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							System_Action.ctor(__this_02,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_OnTogglePressed__);
							if (pWVar17 == null) goto LAB_026dc800;
							Wardraft_CargoPlane_StationUi.add_OpenPressed(pWVar17,__this_02);
						}
						value = func_0x02600c80(System_Action<string>_TypeInfo);
						pMVar9 = 0x0;
						System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_OnStoreChanged__, 0x0);
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_LoadoutStore.add_Changed(value);
						pUVar21 = this.localUi;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar21,null);
						if (bVar4) {
							if (this.localUi == null) goto LAB_026dc800;
							bVar4 = UnityEngine_GameObject.get_activeSelf(this.localUi);
							if (!bVar4) {
								if (this.localUi == null) goto LAB_026dc800;
								UnityEngine_GameObject.SetActive(this.localUi,true);
							}
						}
						pWVar18 = this.panel;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar18,null);
						if (bVar4) {
							if ((this.panel == null) || (pUVar7 = UnityEngine_Component.get_transform(this.panel), pUVar7 == null)) goto LAB_026dc800;
							UVar28 = UnityEngine_Transform.get_localScale(pUVar7);
							(this.panelScale).x = UVar28.x;
							(this.panelScale).y = UVar28.y;
							(this.panelScale).z = UVar28.z;
						}
						Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,pMVar9);
						pWVar19 = this.hologram;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar9 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pWVar19,null);
						if (bVar4) {
							if (this.hologram == null) goto LAB_026dc800;
							Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,false,pMVar9);
						}
						pWVar18 = this.panel;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar18,null);
						if (bVar4) {
							if ((this.panel == null) || (pUVar25 = UnityEngine_Component.get_gameObject(this.panel), pUVar25 == null)) goto LAB_026dc800;
							UnityEngine_GameObject.SetActive(pUVar25,false);
						}
						__this_04 = this._Sequence_k__BackingField;
						__this_03 = func_0x02600c80(System_Action<StationPhase>_TypeInfo);
						System_Action<Int32Enum>.ctor(__this_03,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_OnPhase__, 0x0);
						if (__this_04 != null) {
							Wardraft_CargoPlane_StationSequence.add_Changed(__this_04,__this_03);
							this.lastDeploy = -1.0;
							pWVar19 = this.hologram;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar19,null);
							pMVar9 = extraout_x1;
							if (bVar4) {
								x_00 = this.projector;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
								pMVar9 = extraout_x1_00;
								if (bVar4) {
									if (this._Sequence_k__BackingField != null) {
										this._Sequence_k__BackingField.OpenHoldSeconds = 0.42;
										pUVar25 = UnityEngine_Component.get_gameObject(this);
										if (pUVar25 != null) {
											pWVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar25, Method_UnityEngine_GameObject_AddComponent<StationIdleDisplay>__);
											this._IdleDisplay_k__BackingField = pWVar8;
											func_0x026009b8(&this._IdleDisplay_k__BackingField);
											if (this.hologram != null) {
												pWVar8 = this._IdleDisplay_k__BackingField;
												pUVar7 = UnityEngine_Component.get_transform(this.hologram);
												if ((this.hologram != null) && (pWVar8 != null)) {
													Wardraft_CargoPlane_StationIdleDisplay.Init(pWVar8,this,pUVar7,this.projector,this.hologram.material,in_x5);
													pMVar9 = extraout_x1_01;
													goto LAB_026dc7d8;
												}
											}
										}
									}
									goto LAB_026dc800;
								}
							}
		LAB_026dc7d8:
							Wardraft_CargoPlane_AttachmentStation.Apply(this,pMVar9);
							return;
						}
					}
				}
			}
		}
		LAB_026dc800:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public StationIdleDisplay get_IdleDisplay()
	{
		return this._IdleDisplay_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IdleDisplay(StationIdleDisplay value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._IdleDisplay_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._IdleDisplay_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._IdleDisplay_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[IteratorStateMachine(typeof(AttachmentStation.<IdleGuns>d__54))]
	public IEnumerable<ValueTuple<GameObject, GameObject, GunSpec>> IdleGuns()
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_ValueTuple_GameObject__GameObject__GunSpec___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 = func_0x02600c80(Wardraft_CargoPlane_AttachmentStation_<IdleGuns>d__54_TypeInfo, method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)&__this_00[2].klass = iVar1;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		return __this_00;
	}

	private void OnDisable()
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		__this_00 = func_0x02600c80(System_Action<string>_TypeInfo,method);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_AttachmentStation_OnStoreChanged__, 0x0);
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		source = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,__this_00);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private void OnStoreChanged(string gunData)
	{
		bool bVar1;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_58;

		if (this.selfSet == false) {
			__this_00 = this.guns;
			if (__this_00 == null) {
		LAB_026dea7c:
				ThrowNullReferenceException();
			}
			if (0 < __this_00._size) {
				System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_58,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
				if (WStack_58.spec == null) goto LAB_026dea7c;
				bVar1 = System_String.op_Equality((WStack_58.spec).dataName,gunData);
				if (bVar1) {
					Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,in_x3);
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public StationSequence get_Sequence()
	{
		return this._Sequence_k__BackingField;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_StationZone_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_AudioClip_o *x_01;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		x = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.zone == null) goto LAB_026deb50;
			bVar1 = this.zone._On_k__BackingField != false;
		}
		else {
			bVar1 = false;
		}
		fVar3 = UnityEngine_Time.get_deltaTime();
		if (this._Sequence_k__BackingField == null) {
		LAB_026deb50:
			ThrowNullReferenceException();
		}
		fVar3 = (float)NEON_fminnm(fVar3,0x3d4ccccd);
		Wardraft_CargoPlane_StationSequence.Tick(this._Sequence_k__BackingField,fVar3,bVar1);
		Wardraft_CargoPlane_AttachmentStation.Apply(this,method_00);
		x_00 = this.idleSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		x_01 = this.idleClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_01,null);
		if (bVar1) {
			return;
		}
		if (this._Sequence_k__BackingField == null) goto LAB_026ded14;
		fVar4 = 0.16;
		fVar6 = this.idleLevel;
		if (this._Sequence_k__BackingField._Phase_k__BackingField != 2) {
			fVar4 = 0.0;
		}
		fVar5 = (fVar3 * 0.16) / 0.4;
		fVar3 = fVar5;
		if (fVar4 - fVar6 < 0.0) {
			fVar3 = -fVar5;
		}
		fVar3 = fVar6 + fVar3;
		if (ABS(fVar4 - fVar6) <= fVar5) {
			fVar3 = fVar4;
		}
		this.idleLevel = fVar3;
		if (0.001 < fVar3) {
			if (this.idleSource == null) goto LAB_026ded14;
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.idleSource);
			if (!bVar1) {
				if (this.idleSource == null) goto LAB_026ded14;
				UnityEngine_AudioSource.set_clip(this.idleSource,this.idleClip);
				if (this.idleSource == null) goto LAB_026ded14;
				method_01 = 0x0;
				UnityEngine_AudioSource.set_loop(this.idleSource,true);
				if (this.idleSource == null) goto LAB_026ded14;
				UnityEngine_AudioSource.Play(this.idleSource);
				Wardraft_CargoPlane_AttachmentStation.Log(this,"idle",method_01);
			}
		}
		if (this.idleSource != null) {
			UnityEngine_AudioSource.set_volume(this.idleSource,this.idleLevel);
			if (0.001 < this.idleLevel) {
				return;
			}
			if (this.idleSource != null) {
				bVar1 = UnityEngine_AudioSource.get_isPlaying(this.idleSource);
				if (!bVar1) {
					return;
				}
				pUVar2 = this.idleSource;
				if (pUVar2 != null) {
					if (pcRam0000000005e19738 == (code *)0x0) {
						pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
					}
					(*pcRam0000000005e19738)(pUVar2,1);
					return;
				}
			}
		}
		LAB_026ded14:
		ThrowNullReferenceException();
	}

	private void OnTogglePressed()
	{
		System_String_o *pSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_CargoPlane_StationSequence_o *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar8;
		System_Action_StationPhase__o *pSVar9;
		Wardraft_CargoPlane_StationZone_o *pWVar10;
		Wardraft_CargoPlane_StationProjector_o *pWVar11;
		Wardraft_CargoPlane_StationHologram_o *pWVar12;
		Wardraft_CargoPlane_StationPanel_o *x;
		Wardraft_CargoPlane_StationUi_o *x_00;
		float fVar13;
		float fVar14;
		float fVar15;
		float from;

		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar8 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (!bVar3) {
			return;
		}
		if (this.zone == null) {
		LAB_026dee2c:
			ThrowNullReferenceException();
		}
		if (this.zone._On_k__BackingField == false) {
			return;
		}
		Wardraft_CargoPlane_AttachmentStation.Play(this,this.clickClip,0.45,pMVar8);
		Wardraft_CargoPlane_AttachmentStation.Log(this,"click",pMVar8);
		pSVar1 = "button";
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026dee2c;
		if (pWVar7._Phase_k__BackingField - 1U < 2) {
			if (pWVar7._Phase_k__BackingField - 1U < 2) {
				pWVar7._LastCloseWhy_k__BackingField = "button";
				pWVar7._Closes_k__BackingField = pWVar7._Closes_k__BackingField + 1;
				func_0x026009b8(&pWVar7._LastCloseWhy_k__BackingField,pSVar1,0);
				pSVar9 = pWVar7.Changed;
				pWVar7._CollapseT_k__BackingField = 0.0;
				pWVar7.outScale = 1.0;
				pWVar7._CollapseFrom_k__BackingField = pWVar7._DeployTime_k__BackingField;
				pWVar7._Phase_k__BackingField = 3;
				pWVar7._T_k__BackingField = 0.0;
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,3,pSVar9.method);
				}
			}
			return;
		}
		bVar3 = Wardraft_CargoPlane_StationSequence.OpenNow(pWVar7);
		if (!bVar3) {
			return;
		}
		iVar4 = UnityEngine_Time.get_frameCount();
		this._PressFrame_k__BackingField = iVar4;
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026de858;
		fVar13 = pWVar7._DeployTime_k__BackingField;
		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar3) {
			if (this.zone == null) goto LAB_026de858;
			bVar3 = this.zone._On_k__BackingField != false;
		}
		else {
			bVar3 = false;
		}
		iVar4 = pWVar7._Phase_k__BackingField;
		x_00 = this.ui;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			fVar15 = -1.0;
			fVar14 = fVar13;
			if (iVar4 == 3) {
				fVar14 = pWVar7._CollapseFrom_k__BackingField;
				fVar15 = pWVar7._CollapseT_k__BackingField;
			}
			if (this.ui == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationUi.Drive(this.ui,pWVar7._Phase_k__BackingField,pWVar7._T_k__BackingField,fVar14,bVar3, fVar15);
		}
		pWVar11 = this.projector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		pMVar8 = extraout_x1;
		if (bVar3) {
			pWVar11 = this.projector;
			if (iVar4 == 3) {
				from = pWVar7._CollapseFrom_k__BackingField;
				fVar14 = Wardraft_CargoPlane_StationSequence.get_RingsOut(pWVar7);
				fVar15 = Wardraft_CargoPlane_StationSequence.get_ConeOut(pWVar7);
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.DriveClose(pWVar11,from,fVar14,fVar15);
				pMVar8 = extraout_x1_00;
			}
			else {
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.Drive(pWVar11,fVar13,0.0);
				pMVar8 = extraout_x1_01;
			}
		}
		Wardraft_CargoPlane_AttachmentStation.StageSounds(this,fVar13,pMVar8);
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if ((iVar4 == 3) && (bVar3)) {
			pWVar12 = this.hologram;
			fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
			if (pWVar12 == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,1.0 - fVar14,method_00);
		}
		if ((iVar4 != 3) && (fVar13 == this.lastDeploy)) {
			return;
		}
		this.lastDeploy = fVar13;
		if (iVar4 == 3) {
			if (this.gunOut == false) {
				bVar3 = false;
			}
			else {
				fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
				bVar3 = 0.0 < fVar14;
			}
		}
		else {
			bVar3 = 0.08 <= fVar13;
		}
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar2) {
			if (this.gunOut == bVar3) {
				pMVar8 = method_01;
				if (bVar3 == false) {
		LAB_026de694:
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,pMVar8);
					}
				}
				else if (pWVar7._Phase_k__BackingField == 1) {
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,method_01);
						pMVar8 = extraout_x1_02;
						goto LAB_026de684;
					}
				}
			}
			else {
				if (this.hologram == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,bVar3,pMVar8);
				pMVar8 = extraout_x1_03;
				if (bVar3 == false) goto LAB_026de694;
				if (pWVar7._Phase_k__BackingField == 1) {
		LAB_026de684:
					if (this.hologram == null) goto LAB_026de858;
					Wardraft_CargoPlane_StationHologram.BuildIn(this.hologram,pMVar8);
				}
			}
		}
		this.gunOut = bVar3;
		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		if (iVar4 == 3) {
			fVar14 = (pWVar7._CollapseFrom_k__BackingField + -0.72) / 0.28;
			fVar13 = fVar14;
			if (1.0 < fVar14) {
				fVar13 = 1.0;
			}
			if (fVar14 < 0.0) {
				fVar13 = 0.0;
			}
			fVar14 = Wardraft_CargoPlane_StationSequence.UiOut(pWVar7._CollapseT_k__BackingField,5);
			fVar13 = fVar14 * fVar13;
		}
		else {
			fVar14 = (fVar13 + -0.72) / 0.28;
			fVar13 = 0.0;
			if ((0.0 <= fVar14) && (fVar13 = fVar14, 1.0 < fVar14)) {
				fVar13 = 1.0;
			}
		}
		if ((this.panel != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 != null)) {
			bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
			if (0.01 < fVar13 != bVar3) {
				if ((this.panel == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 == null)) goto LAB_026de858;
				UnityEngine_GameObject.SetActive(pUVar5,0.01 < fVar13);
			}
			if ((this.panel != null) && (pUVar6 = UnityEngine_Component.get_transform(this.panel), pUVar6 != null)) {
				if (pcRam0000000005e1b368 == (code *)0x0) {
					pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b368)(pUVar6,&stack0xffffffffffffffd0);
				return;
			}
		}
		LAB_026de858:
		ThrowNullReferenceException();
	}

	private void OnPhase(StationPhase p)
	{
		uint uVar1;
		System_ValueTuple_object__float__int__o item;
		int iVar2;
		Wardraft_CargoPlane_AttachmentStation_c *method_00;
		System_String_o *item1;
		MethodInfo *pMVar3;
		MethodInfo *in_x3;
		System_ValueTuple_string__float__int__array *pSVar4;
		System_String_o **ppSVar5;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *pSVar6;
		float fVar7;
		System_ValueTuple_object__float__int__o SStack_40;

		switch(p) {
		case 0:
			if (this.shown != false) {
				this.shown = false;
				if (pcRam0000000005e1ac40 == (code *)0x0) {
					pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
				}
				(*pcRam0000000005e1ac40)();
				return;
			}
			break;
		case 1:
			pMVar3 = 0x0;
			Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,in_x3);
			method_00 = Wardraft_CargoPlane_AttachmentStation_TypeInfo;
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_CargoPlane_AttachmentStation.HapticBoth(0.35,0.06,method_00);
			this.shown = true;
			iVar2 = UnityEngine_Time.get_frameCount();
			this._DeployStartFrame_k__BackingField = iVar2;
			fVar7 = this._Sequence_k__BackingField._DeployTime_k__BackingField + -0.0001;
			this.stageT = fVar7;
			if (fVar7 < 0.0) {
				Wardraft_CargoPlane_AttachmentStation.Play(this,this.powerUpClip,0.55,pMVar3);
				ppSVar5 = &"power-up";
				goto Wardraft_CargoPlane_AttachmentStation__Log;
			}
			break;
		case 2:
			ppSVar5 = &"deployed";
			goto Wardraft_CargoPlane_AttachmentStation__Log;
		case 3:
			Wardraft_CargoPlane_AttachmentStation.PlayPitched(this,this.powerDownClip,0.55,0.72,method);
			ppSVar5 = &"power-down";
		Wardraft_CargoPlane_AttachmentStation__Log:
			item1 = *ppSVar5;
			if (this._Sequence_k__BackingField != null) {
				pSVar6 = this.SoundLog;
				fVar7 = this._Sequence_k__BackingField._DeployTime_k__BackingField;
				iVar2 = UnityEngine_Time.get_frameCount();
				SStack_40.Item1 = 0x0;
				SStack_40.Item2 = 0.0;
				SStack_40.Item3 = 0;
				System_ValueTuple<object,_float,_int>.ctor(&SStack_40,item1,fVar7,iVar2, Method_System_ValueTuple<string,_float,_int>__ctor__);
				pMVar3 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_Add__;
				if (pSVar6 != null) {
					item.Item2 = SStack_40.Item2;
					item.Item3 = SStack_40.Item3;
					item.Item1 = SStack_40.Item1;
					pSVar4 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					if (pSVar4 != null) {
						uVar1 = pSVar6._size;
						if (uVar1 < (uint)pSVar4.Length) {
							pSVar6._size = uVar1 + 1;
							pSVar4[(int)uVar1].Item1 = SStack_40.Item1;
							pSVar4[(int)uVar1].Item2 = SStack_40.Item2;
							pSVar4[(int)uVar1].Item3 = SStack_40.Item3;
							func_0x026009b8(pSVar4.m_Items + (int)uVar1,0);
						}
						else {
							System_Collections_Generic_List<ValueTuple<object,_float,_int>>.AddWithResize(pSVar6,item, *(MethodInfo_3489060 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pSVar6 = this.SoundLog;
						if (pSVar6 != null) {
							if (4000 < pSVar6._size) {
								System_Collections_Generic_List<ValueTuple<object,_float,_int>>.RemoveRange(pSVar6,0,2000,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_RemoveRange__);
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	[CompilerGenerated]
	public int get_PressFrame()
	{
		return this._PressFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PressFrame(int value)
	{
		this._PressFrame_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_DeployStartFrame()
	{
		return this._DeployStartFrame_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DeployStartFrame(int value)
	{
		this._DeployStartFrame_k__BackingField = value;
		return;
	}

	private void Log(string n)
	{
		uint uVar1;
		System_ValueTuple_object__float__int__o item;
		MethodInfo *pMVar2;
		int item3;
		System_ValueTuple_string__float__int__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *pSVar4;
		float item2;
		System_ValueTuple_object__float__int__o SStack_40;

		if (this._Sequence_k__BackingField != null) {
			pSVar4 = this.SoundLog;
			item2 = this._Sequence_k__BackingField._DeployTime_k__BackingField;
			item3 = UnityEngine_Time.get_frameCount();
			SStack_40.Item1 = 0x0;
			SStack_40.Item2 = 0.0;
			SStack_40.Item3 = 0;
			System_ValueTuple<object,_float,_int>.ctor(&SStack_40,n,item2,item3, Method_System_ValueTuple<string,_float,_int>__ctor__);
			pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_Add__;
			if (pSVar4 != null) {
				item.Item2 = SStack_40.Item2;
				item.Item3 = SStack_40.Item3;
				item.Item1 = SStack_40.Item1;
				pSVar3 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pSVar3 != null) {
					uVar1 = pSVar4._size;
					if (uVar1 < (uint)pSVar3.Length) {
						pSVar4._size = uVar1 + 1;
						pSVar3[(int)uVar1].Item1 = SStack_40.Item1;
						pSVar3[(int)uVar1].Item2 = SStack_40.Item2;
						pSVar3[(int)uVar1].Item3 = SStack_40.Item3;
						func_0x026009b8(pSVar3.m_Items + (int)uVar1,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_float,_int>>.AddWithResize(pSVar4,item, *(MethodInfo_3489060 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					pSVar4 = this.SoundLog;
					if (pSVar4 != null) {
						if (4000 < pSVar4._size) {
							System_Collections_Generic_List<ValueTuple<object,_float,_int>>.RemoveRange(pSVar4,0,2000,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_RemoveRange__);
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void StageSounds(float t)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		int iVar3;
		Wardraft_CargoPlane_StationUi_o *x;
		float fVar4;
		float fVar5;
		int iStack_24;

		if (this._Sequence_k__BackingField != null) {
			if (this._Sequence_k__BackingField._Phase_k__BackingField - 1U < 2) {
				fVar5 = this.stageT;
				this.stageT = t;
				if (fVar5 < t) {
					if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_AttachmentStation_TypeInfo,method);
					}
					if ((1e-05 <= t) && (fVar5 < 1e-05)) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.coneClip,0.4,in_x2);
						Wardraft_CargoPlane_AttachmentStation.Log(this,"cone",in_x2);
					}
					if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((0.02 <= t) && (fVar5 < 0.02)) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.ringsClip,0.4,in_x2);
						Wardraft_CargoPlane_AttachmentStation.Log(this,"rings",in_x2);
					}
					if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((0.08 <= t) && (fVar5 < 0.08)) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.buildClip,0.45,in_x2);
						Wardraft_CargoPlane_AttachmentStation.Log(this,"gun",in_x2);
					}
					iStack_24 = 0;
					x = this.ui;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						iVar3 = 0;
						do {
							if (this.ui == null) goto LAB_026df9b8;
							method_00 = 0x0;
							bVar1 = Wardraft_CargoPlane_StationUi.SlotShown(this.ui,(byte)iVar3);
							if (bVar1) {
								fVar4 = Wardraft_CargoPlane_StationSequence.PanelAt(iStack_24);
								if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((fVar5 < fVar4) && (fVar4 <= t)) {
									Wardraft_CargoPlane_AttachmentStation.PlayPitched(this,this.panelClip,0.32,(float)iStack_24 * 0.06 + 1.0,method_00);
									pSVar2 = System_Int32.ToString((int)&iStack_24);
									method_00 = 0x0;
									pSVar2 = System_String.Concat("panel",pSVar2);
									Wardraft_CargoPlane_AttachmentStation.Log(this,pSVar2,method_00);
								}
								iStack_24 = iStack_24 + 1;
							}
							iVar3 = iVar3 + 1;
						} while (iVar3 != 5);
					}
					if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((0.72 <= t) && (fVar5 < 0.72)) {
						Wardraft_CargoPlane_AttachmentStation.PlayPitched(this,this.panelClip,0.3,0.86,method_00);
						Wardraft_CargoPlane_AttachmentStation.Log(this,"stats",method_00);
					}
					if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((0.84 <= t) && (fVar5 < 0.84)) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.rowClip,0.35,method_00);
						Wardraft_CargoPlane_AttachmentStation.Log(this,"row",method_00);
					}
				}
			}
			else {
				this.stageT = t;
			}
			return;
		}
		LAB_026df9b8:
		ThrowNullReferenceException();
	}

	private void TickIdleHum(float dt)
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *x_00;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		x = this.idleSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		x_00 = this.idleClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		if (this._Sequence_k__BackingField == null) goto LAB_026ded14;
		fVar3 = 0.16;
		fVar6 = this.idleLevel;
		if (this._Sequence_k__BackingField._Phase_k__BackingField != 2) {
			fVar3 = 0.0;
		}
		fVar4 = (dt * 0.16) / 0.4;
		fVar5 = fVar4;
		if (fVar3 - fVar6 < 0.0) {
			fVar5 = -fVar4;
		}
		fVar5 = fVar6 + fVar5;
		if (ABS(fVar3 - fVar6) <= fVar4) {
			fVar5 = fVar3;
		}
		this.idleLevel = fVar5;
		if (0.001 < fVar5) {
			if (this.idleSource == null) goto LAB_026ded14;
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.idleSource);
			if (!bVar1) {
				if (this.idleSource == null) goto LAB_026ded14;
				UnityEngine_AudioSource.set_clip(this.idleSource,this.idleClip);
				if (this.idleSource == null) goto LAB_026ded14;
				method_00 = 0x0;
				UnityEngine_AudioSource.set_loop(this.idleSource,true);
				if (this.idleSource == null) goto LAB_026ded14;
				UnityEngine_AudioSource.Play(this.idleSource);
				Wardraft_CargoPlane_AttachmentStation.Log(this,"idle",method_00);
			}
		}
		if (this.idleSource != null) {
			UnityEngine_AudioSource.set_volume(this.idleSource,this.idleLevel);
			if (0.001 < this.idleLevel) {
				return;
			}
			if (this.idleSource != null) {
				bVar1 = UnityEngine_AudioSource.get_isPlaying(this.idleSource);
				if (!bVar1) {
					return;
				}
				pUVar2 = this.idleSource;
				if (pUVar2 != null) {
					if (pcRam0000000005e19738 == (code *)0x0) {
						pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
					}
					(*pcRam0000000005e19738)(pUVar2,1);
					return;
				}
			}
		}
		LAB_026ded14:
		ThrowNullReferenceException();
	}

	public bool get_IdleHumOn()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;

		x = this.idleSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (this.idleSource != null) {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.idleSource);
			if (!bVar1) {
				return false;
			}
			if (this.idleSource != null) {
				fVar2 = UnityEngine_AudioSource.get_volume(this.idleSource);
				return 0.001 < fVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private static void HapticBoth(float a, float d)
	{
		Il2CppObject *this;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			while( true ) {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					this = SStack_58._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						return;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(this,null);
				} while (!bVar1);
				if (this == null) break;
				Wardraft_Interaction_HandGrabber.Haptic(this,a,d);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void Apply()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar6;
		Wardraft_CargoPlane_StationSequence_o *__this_00;
		Wardraft_CargoPlane_StationZone_o *x;
		Wardraft_CargoPlane_StationProjector_o *pWVar7;
		Wardraft_CargoPlane_StationHologram_o *pWVar8;
		Wardraft_CargoPlane_StationPanel_o *x_00;
		Wardraft_CargoPlane_StationUi_o *x_01;
		float fVar9;
		float fVar10;
		float fVar11;
		float from;

		__this_00 = this._Sequence_k__BackingField;
		if (__this_00 == null) goto LAB_026de858;
		fVar9 = __this_00._DeployTime_k__BackingField;
		x = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this.zone == null) goto LAB_026de858;
			bVar2 = this.zone._On_k__BackingField != false;
		}
		else {
			bVar2 = false;
		}
		iVar1 = __this_00._Phase_k__BackingField;
		x_01 = this.ui;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar3) {
			fVar11 = -1.0;
			fVar10 = fVar9;
			if (iVar1 == 3) {
				fVar10 = __this_00._CollapseFrom_k__BackingField;
				fVar11 = __this_00._CollapseT_k__BackingField;
			}
			if (this.ui == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationUi.Drive(this.ui,__this_00._Phase_k__BackingField,__this_00._T_k__BackingField,fVar10, bVar2,fVar11);
		}
		pWVar7 = this.projector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		pMVar6 = extraout_x1_00;
		if (bVar2) {
			pWVar7 = this.projector;
			if (iVar1 == 3) {
				from = __this_00._CollapseFrom_k__BackingField;
				fVar10 = Wardraft_CargoPlane_StationSequence.get_RingsOut(__this_00);
				fVar11 = Wardraft_CargoPlane_StationSequence.get_ConeOut(__this_00);
				if (pWVar7 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.DriveClose(pWVar7,from,fVar10,fVar11);
				pMVar6 = extraout_x1_01;
			}
			else {
				if (pWVar7 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.Drive(pWVar7,fVar9,0.0);
				pMVar6 = extraout_x1_02;
			}
		}
		Wardraft_CargoPlane_AttachmentStation.StageSounds(this,fVar9,pMVar6);
		pWVar8 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if ((iVar1 == 3) && (bVar2)) {
			pWVar8 = this.hologram;
			fVar10 = Wardraft_CargoPlane_StationSequence.get_GunOut(__this_00);
			if (pWVar8 == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar8,1.0 - fVar10,method_00);
		}
		if ((iVar1 != 3) && (fVar9 == this.lastDeploy)) {
			return;
		}
		this.lastDeploy = fVar9;
		if (iVar1 == 3) {
			if (this.gunOut == false) {
				bVar2 = false;
			}
			else {
				fVar10 = Wardraft_CargoPlane_StationSequence.get_GunOut(__this_00);
				bVar2 = 0.0 < fVar10;
			}
		}
		else {
			bVar2 = 0.08 <= fVar9;
		}
		pWVar8 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar3) {
			if (this.gunOut == bVar2) {
				pMVar6 = method_01;
				if (bVar2 == false) {
		LAB_026de694:
					pWVar8 = this.hologram;
					if (pWVar8 == null) goto LAB_026de858;
					if (0.0 < pWVar8._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar8,0.0,pMVar6);
					}
				}
				else if (__this_00._Phase_k__BackingField == 1) {
					pWVar8 = this.hologram;
					if (pWVar8 == null) goto LAB_026de858;
					if (0.0 < pWVar8._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar8,0.0,method_01);
						pMVar6 = extraout_x1_03;
						goto LAB_026de684;
					}
				}
			}
			else {
				if (this.hologram == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,bVar2,pMVar6);
				pMVar6 = extraout_x1_04;
				if (bVar2 == false) goto LAB_026de694;
				if (__this_00._Phase_k__BackingField == 1) {
		LAB_026de684:
					if (this.hologram == null) goto LAB_026de858;
					Wardraft_CargoPlane_StationHologram.BuildIn(this.hologram,pMVar6);
				}
			}
		}
		this.gunOut = bVar2;
		x_00 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar2) {
			return;
		}
		if (iVar1 == 3) {
			fVar10 = (__this_00._CollapseFrom_k__BackingField + -0.72) / 0.28;
			fVar9 = fVar10;
			if (1.0 < fVar10) {
				fVar9 = 1.0;
			}
			if (fVar10 < 0.0) {
				fVar9 = 0.0;
			}
			fVar10 = Wardraft_CargoPlane_StationSequence.UiOut(__this_00._CollapseT_k__BackingField,5);
			fVar9 = fVar10 * fVar9;
		}
		else {
			fVar10 = (fVar9 + -0.72) / 0.28;
			fVar9 = 0.0;
			if ((0.0 <= fVar10) && (fVar9 = fVar10, 1.0 < fVar10)) {
				fVar9 = 1.0;
			}
		}
		if ((this.panel != null) && (pUVar4 = UnityEngine_Component.get_gameObject(this.panel), pUVar4 != null)) {
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
			if (0.01 < fVar9 != bVar2) {
				if ((this.panel == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.panel), pUVar4 == null)) goto LAB_026de858;
				UnityEngine_GameObject.SetActive(pUVar4,0.01 < fVar9);
			}
			if ((this.panel != null) && (pUVar5 = UnityEngine_Component.get_transform(this.panel), pUVar5 != null)) {
				if (pcRam0000000005e1b368 == (code *)0x0) {
					pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b368)(pUVar5,&stack0xffffffffffffffd0);
				return;
			}
		}
		LAB_026de858:
		ThrowNullReferenceException();
	}

	private void Play(AudioClip c, float v)
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		UnityEngine_Object_o *x;
		undefined4 in_register_00005004;

		x = this.sfx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(c,null);
			if (bVar2) {
				if (this.sfx != null) {
					UnityEngine_AudioSource.set_pitch(this.sfx,1.0);
					pUVar3 = this.sfx;
					if (pUVar3 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(c,null);
						if (!bVar2) {
							if (pcRam0000000005e19730 == (code *)0x0) {
								pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam0000000005e19730)(CONCAT44(in_register_00005004,v),pUVar3,c);
							return;
						}
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar1 = "PlayOneShot was called with a null AudioClip.";
						uVar5 = 0;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							uVar5 = extraout_x1_00;
						}
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar9 = UnityEngine_Debug.s_Logger;
						lVar6 = *(long *)pUVar9;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
									puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
									goto LAB_05439808;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
						(*(code *)*puVar4)(pUVar9,2,pSVar1,puVar4[1]);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void PlayPitched(AudioClip c, float v, float pitch)
	{
		UnityEngine_AudioSource_o **ppUVar1;
		System_String_o *pSVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_AudioSource_o *pUVar5;
		UnityEngine_Audio_AudioMixerGroup_o *value;
		undefined8 *puVar6;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		UnityEngine_ILogger_o *pUVar11;
		UnityEngine_Object_o *pUVar12;
		float fVar13;
		undefined4 in_register_00005004;

		pUVar12 = this.sfx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar3) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(c,null);
		if (bVar3) {
			return;
		}
		pUVar12 = this.pitchSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppUVar1 = &this.pitchSource;
		bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar3) {
			if ((this.sfx == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.sfx), __this_00 == null)) goto LAB_026df614;
			pUVar5 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			*ppUVar1 = pUVar5;
			func_0x026009b8(ppUVar1,pUVar5);
			if (*ppUVar1 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_playOnAwake(*ppUVar1,false);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			fVar13 = UnityEngine_AudioSource.get_spatialBlend(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_spatialBlend(pUVar5,fVar13);
			if (*ppUVar1 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_dopplerLevel(*ppUVar1,0.0);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			iVar4 = UnityEngine_AudioSource.get_rolloffMode(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_rolloffMode(pUVar5,iVar4);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			fVar13 = UnityEngine_AudioSource.get_minDistance(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_minDistance(pUVar5,fVar13);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			fVar13 = UnityEngine_AudioSource.get_maxDistance(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_maxDistance(pUVar5,fVar13);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			value = UnityEngine_AudioSource.get_outputAudioMixerGroup(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_outputAudioMixerGroup(pUVar5,value);
			if (this.sfx == null) goto LAB_026df614;
			pUVar5 = this.pitchSource;
			iVar4 = UnityEngine_AudioSource.get_priority(this.sfx);
			if (pUVar5 == null) goto LAB_026df614;
			UnityEngine_AudioSource.set_priority(pUVar5,iVar4);
		}
		if (*ppUVar1 != null) {
			UnityEngine_AudioSource.set_pitch(*ppUVar1,pitch);
			pUVar5 = *ppUVar1;
			if (pUVar5 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(c,null);
				if (!bVar3) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(CONCAT44(in_register_00005004,v),pUVar5,c);
					return;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = "PlayOneShot was called with a null AudioClip.";
				uVar7 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar7 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar11 = UnityEngine_Debug.s_Logger;
				lVar8 = *(long *)pUVar11;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 != 0) {
					piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
							goto LAB_05439808;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
				(*(code *)*puVar6)(pUVar11,2,pSVar2,puVar6[1]);
				return;
			}
		}
		LAB_026df614:
		ThrowNullReferenceException();
	}

	public void SelectGun(int i)
	{
		int value;
		uint uVar1;
		System_ValueTuple_object__float__int__o item;
		System_String_o *pSVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_AudioSource_o *pUVar5;
		undefined8 *puVar6;
		UnityEngine_AudioClip_o *x;
		MethodInfo *method_00;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *pMVar8;
		MethodInfo *in_x3;
		System_ValueTuple_string__float__int__array *pSVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *pSVar13;
		Wardraft_CargoPlane_StationHologram_o *x_00;
		UnityEngine_ILogger_o *pUVar14;
		UnityEngine_Object_o *x_01;
		float item2;
		System_ValueTuple_object__float__int__o SStack_40;

		if (this.guns != null) {
			if (this.guns._size != 0) {
				if (this.index == i) {
					x = this.clickClip;
					x_01 = this.sfx;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
					if (bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar3) {
							if (this.sfx != null) {
								UnityEngine_AudioSource.set_pitch(this.sfx,1.0);
								pUVar5 = this.sfx;
								if (pUVar5 != null) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(x,null);
									if (!bVar3) {
										if (pcRam0000000005e19730 == (code *)0x0) {
											pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
										}
										(*pcRam0000000005e19730)(0x3ecccccd,pUVar5,x);
										return;
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar2 = "PlayOneShot was called with a null AudioClip.";
									uVar7 = 0;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										uVar7 = extraout_x1_00;
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar14 = UnityEngine_Debug.s_Logger;
									lVar10 = *(long *)pUVar14;
									uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar11 != 0) {
										piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar12 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar6 = (undefined8 *)(lVar10 + (long)(*piVar12 + 3) * 0x10 + 0x138);
												goto LAB_05439808;
											}
											uVar11 = uVar11 - 1;
											piVar12 = piVar12 + 4;
										} while (uVar11 != 0);
									}
									puVar6 = (undefined8 *)func_0x025e35b8(pUVar14,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
									(*(code *)*puVar6)(pUVar14,2,pSVar2,puVar6[1]);
									return;
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
				Wardraft_CargoPlane_AttachmentStation.Play(this,this.switchClip,0.4,method);
				Wardraft_CargoPlane_AttachmentStation.Log(this,"switch",method);
				if (this.guns == null) goto LAB_026dfddc;
				iVar4 = this.guns._size + -1;
				if (i <= iVar4) {
					iVar4 = i;
				}
				value = 0;
				if (-1 < i) {
					value = iVar4;
				}
				this.index = value;
				UnityEngine_PlayerPrefs.SetInt("wd_station_gun",value);
				this.focus = 0;
				Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,in_x3);
				if (this.gunOut != false) {
					x_00 = this.hologram;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar8 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar3) {
						if (this.hologram == null) goto LAB_026dfddc;
						bVar3 = Wardraft_CargoPlane_StationHologram.get_Visible(this.hologram,method_00);
						if (bVar3) {
							if (this.hologram == null) goto LAB_026dfddc;
							if (this.hologram.build < 1.0) {
								if (this._Sequence_k__BackingField == null) goto LAB_026dfddc;
								if (this._Sequence_k__BackingField._Phase_k__BackingField != 3) {
									Wardraft_CargoPlane_AttachmentStation.Play(this,this.buildClip,0.45,pMVar8);
									pSVar2 = "gun";
									if (this._Sequence_k__BackingField != null) {
										pSVar13 = this.SoundLog;
										item2 = this._Sequence_k__BackingField._DeployTime_k__BackingField;
										iVar4 = UnityEngine_Time.get_frameCount();
										SStack_40.Item1 = 0x0;
										SStack_40.Item2 = 0.0;
										SStack_40.Item3 = 0;
										System_ValueTuple<object,_float,_int>.ctor(&SStack_40,pSVar2,item2,iVar4,  Method_System_ValueTuple<string,_float,_int>__ctor__);
										pMVar8 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_Add__;
										if (pSVar13 != null) {
											item.Item2 = SStack_40.Item2;
											item.Item3 = SStack_40.Item3;
											item.Item1 = SStack_40.Item1;
											pSVar9 = pSVar13._items;
											pSVar13._version = pSVar13._version + 1;
											if (pSVar9 != null) {
												uVar1 = pSVar13._size;
												if (uVar1 < (uint)pSVar9.Length) {
													pSVar13._size = uVar1 + 1;
													pSVar9[(int)uVar1].Item1 = SStack_40.Item1;
													pSVar9[(int)uVar1].Item2 = SStack_40.Item2;
													pSVar9[(int)uVar1].Item3 = SStack_40.Item3;
													func_0x026009b8(pSVar9.m_Items + (int)uVar1,0);
												}
												else {
													System_Collections_Generic_List<ValueTuple<object,_float,_int>>.AddWithResize(pSVar13,item, *(MethodInfo_3489060 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
												}
												pSVar13 = this.SoundLog;
												if (pSVar13 != null)
												{
													if (4000 < pSVar13._size) {
														System_Collections_Generic_List<ValueTuple<object,_float,_int>>.RemoveRange(pSVar13,0,2000,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_RemoveRange__);
													}
													return;
												}
											}
										}
									}
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
			return;
		}
		LAB_026dfddc:
		ThrowNullReferenceException();
	}

	public void Cycle(int slot, int dir)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		byte bVar5;
		Wardraft_Weapons_Attachments_Loadout_o l;
		uint uVar6;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar7;
		System_Collections_Generic_List_T__o *__this_01;
		byte slot_00;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		System_Object_array *pSVar9;
		ulong uVar10;
		Wardraft_CargoPlane_StationZone_o *x;
		System_String_o *pSVar11;
		ulong uVar12;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_a0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];

		aWStack_68[0].code = 0;
		__this_00 = this.guns;
		if (__this_00 != null) {
			if (__this_00._size == 0) {
				return;
			}
			System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_a0,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
			if (WStack_a0.spec != null) {
				pMVar8 = 0x0;
				slot_00 = (byte)slot;
				pWVar7 = Wardraft_Weapons_Attachments_GunSpec.Options(WStack_a0.spec,slot_00);
				if (pWVar7 != null) {
					if (pWVar7.Length == 0) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.deniedClip,0.7,pMVar8);
						x = this.zone;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							if (this.zone == null) goto LAB_026e0298;
							Wardraft_CargoPlane_StationZone.Flash(this.zone);
						}
						return;
					}
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<AttachmentId>_TypeInfo);
					System_Collections_Generic_List<ByteEnum>.ctor(__this_01,  Method_System_Collections_Generic_List<AttachmentId>__ctor__);
					pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
					if (__this_01 != null) {
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 != null) {
							uVar6 = __this_01._size;
							if (uVar6 < (uint)pSVar9.Length) {
								__this_01._size = uVar6 + 1;
								*(undefined1 *)((long)pSVar9.m_Items + (long)(int)uVar6) = 0;
							}
							else {
								System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,0, *(MethodInfo_34BFE28 **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
							}
							if (0 < (int)pWVar7.Length) {
								uVar12 = 0;
								uVar10 = pWVar7.Length & 0xffffffff;
								do {
									bVar5 = pWVar7[uVar12];
									if ((Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = Wardraft_Weapons_Attachments_AttachmentsUnlocked.IsUnlocked(bVar5);
									pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
									if (bVar4) {
										pSVar9 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar9 == null) goto LAB_026e0298;
										uVar6 = __this_01._size;
										if (uVar6 < (uint)pSVar9.Length) {
											__this_01._size = uVar6 + 1;
											*(byte *)((long)pSVar9.m_Items + (long)(int)uVar6) = bVar5;
										}
										else {
											System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,bVar5, *(MethodInfo_34BFE28 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
										}
									}
									uVar6 = (uint)pWVar7.Length;
									uVar10 = (ulong)uVar6;
									uVar12 = uVar12 + 1;
								} while ((long)uVar12 < (long)(int)uVar6);
							}
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							aWStack_68[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar11);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
							}
							bVar5 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,slot_00);
							uVar6 = System_Collections_Generic_List<ByteEnum>.IndexOf(__this_01,bVar5,  Method_System_Collections_Generic_List<AttachmentId>_IndexOf__);
							iVar2 = __this_01._size;
							iVar1 = iVar2 + dir + (uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU));
							iVar3 = 0;
							if (iVar2 != 0) {
								iVar3 = iVar1 / iVar2;
							}
							bVar5 = System_Collections_Generic_List<ByteEnum>.get_Item(__this_01,iVar1 - iVar3 * iVar2,  Method_System_Collections_Generic_List<AttachmentId>_get_Item__);
							this.focus = bVar5;
							this.selfSet = true;
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar8 = 0x0;
							l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_68,slot_00,bVar5);
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_00 = 0x0;
							Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar11,l);
							this.selfSet = false;
							Wardraft_CargoPlane_AttachmentStation.Play(this,this.changeClip,0.4,method_00);
							Wardraft_CargoPlane_AttachmentStation.Log(this,"change",method_00);
							Wardraft_CargoPlane_AttachmentStation.Refresh(this,slot,false,pMVar8);
							return;
						}
					}
				}
			}
		}
		LAB_026e0298:
		ThrowNullReferenceException();
	}

	private void Refresh(int flashSlot, bool rebuildGun = False)
	{
		int reserveMags;
		Wardraft_Weapons_Attachments_Loadout_o l;
		undefined8 __this_00;
		undefined8 __this_01;
		bool bVar1;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_02;
		Il2CppObject *pIVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		System_String_array *magPrefab;
		MethodInfo *method_00;
		byte focus;
		Wardraft_CargoPlane_StationUi_o *x;
		Wardraft_CargoPlane_StationPanel_o *x_00;
		Wardraft_CargoPlane_StationHologram_o *x_01;
		System_String_o *gunData;
		Il2CppClass *baseData;
		undefined1 auStack_1f0 [32];
		System_String_o *pSStack_1d0;
		undefined1 auStack_1c0 [48];
		System_Single_array *pSStack_190;
		int iStack_188;
		int iStack_184;
		bool bStack_180;
		bool bStack_17f;
		bool bStack_17e;
		bool bStack_17d;
		undefined4 uStack_17c;
		float fStack_178;
		undefined4 uStack_174;
		System_String_o *pSStack_170;
		System_Single_array *apSStack_160 [4];
		System_Single_array *apSStack_140 [4];
		undefined1 auStack_120 [32];
		int iStack_100;
		int iStack_fc;
		bool bStack_f8;
		bool bStack_f7;
		bool bStack_f6;
		bool bStack_f5;
		bool bStack_f4;
		undefined3 uStack_f3;
		float fStack_f0;
		int iStack_ec;
		System_Single_array *pSStack_e0;
		System_Single_array *pSStack_d8;
		System_String_array *pSStack_d0;
		System_Single_array *pSStack_c8;
		System_String_o *pSStack_c0;
		System_Single_array *pSStack_b0;
		System_Single_array *pSStack_a8;
		System_String_array *pSStack_a0;
		System_Single_array *pSStack_98;
		System_String_o *pSStack_90;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_88 [4];
		System_Single_array *pSStack_80;
		int iStack_78;
		int iStack_74;
		bool bStack_70;
		bool bStack_6f;
		bool bStack_6e;
		bool bStack_6d;
		bool bStack_6c;
		undefined3 uStack_6b;
		float fStack_68;

		aWStack_88[0].code = 0;
		__this_02 = this.guns;
		if (__this_02 == null) goto LAB_026dcbfc;
		if (__this_02._size == 0) {
			return;
		}
		System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(auStack_120,__this_02,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
		magPrefab = auStack_120._16_8_;
		__this_01 = auStack_120._8_8_;
		__this_00 = auStack_120._0_8_;
		iStack_78 = iStack_100;
		pSStack_80 = auStack_120._24_8_;
		bStack_6c = bStack_f4;
		uStack_6b = uStack_f3;
		fStack_68 = fStack_f0;
		iStack_74 = iStack_fc;
		bStack_70 = bStack_f8;
		bStack_6f = bStack_f7;
		bStack_6e = bStack_f6;
		bStack_6d = bStack_f5;
		if (auStack_120._0_8_ == null) goto LAB_026dcbfc;
		gunData = *(System_String_o **)(auStack_120._0_8_ + 0x10);
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aWStack_88[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get(gunData);
		if ((__this_01 == null) || (pIVar2 = UnityEngine_GameObject.GetComponent<object>(__this_01, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar2 == null)) goto LAB_026dcbfc;
		baseData = pIVar2[2].klass;
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		reserveMags = pWVar3.dropMags;
		iStack_188 = iStack_78;
		pSStack_190 = pSStack_80;
		uStack_17c = (undefined4)_bStack_6c;
		fStack_178 = SUB84(_bStack_6c,4);
		iStack_184 = iStack_74;
		bStack_180 = bStack_70;
		bStack_17f = bStack_6f;
		bStack_17e = bStack_6e;
		bStack_17d = bStack_6d;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		l.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
		}
		apSStack_140[3]._0_4_ = fStack_178;
		apSStack_140[2]._4_4_ = uStack_17c;
		apSStack_140[0] = pSStack_190;
		Wardraft_Weapons_Attachments_AttachmentStats.Compute(auStack_120, baseData, apSStack_140,iStack_ec, reserveMags,l);
		pSStack_90 = CONCAT44(iStack_fc,iStack_100);
		method_00 = 0x0;
		pSStack_a8 = auStack_120._8_8_;
		pSStack_b0 = auStack_120._0_8_;
		pSStack_98 = auStack_120._24_8_;
		pSStack_a0 = auStack_120._16_8_;
		apSStack_160[0] = pSStack_80;
		apSStack_160._20_8_ = _bStack_6c;
		Wardraft_Weapons_Attachments_AttachmentStats.Compute(auStack_120, baseData, apSStack_160,iStack_ec, reserveMags,aWStack_88[0]);
		pSStack_c0 = CONCAT44(iStack_fc,iStack_100);
		pSStack_d8 = auStack_120._8_8_;
		pSStack_e0 = auStack_120._0_8_;
		pSStack_c8 = auStack_120._24_8_;
		pSStack_d0 = auStack_120._16_8_;
		(this._LastBare_k__BackingField).magText = pSStack_90;
		*(System_Single_array **)&(this._LastBare_k__BackingField).mag = pSStack_98;
		(this._LastBare_k__BackingField).text = pSStack_a0;
		(this._LastBare_k__BackingField).bar = pSStack_a8;
		(this._LastBare_k__BackingField).value = pSStack_b0;
		func_0x026009b8(&this._LastBare_k__BackingField,0);
		(this._LastNow_k__BackingField).magText = pSStack_c0;
		(this._LastNow_k__BackingField).bar = pSStack_d8;
		(this._LastNow_k__BackingField).value = pSStack_e0;
		*(System_Single_array **)&(this._LastNow_k__BackingField).mag = pSStack_c8;
		(this._LastNow_k__BackingField).text = pSStack_d0;
		func_0x026009b8(&this._LastNow_k__BackingField,0);
		x_01 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar1) {
			if (this.hologram == null) goto LAB_026dcbfc;
			Wardraft_CargoPlane_StationHologram.Show(this.hologram,__this_01, magPrefab,aWStack_88[0],flashSlot,method_00);
			if (this.gunOut == false) {
				if (this.hologram == null) goto LAB_026dcbfc;
				Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,false,magPrefab);
			}
		}
		if (this.focus == 0) {
		LAB_026dcadc:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_88,0x12);
			focus = 0x12;
			if (!bVar1) {
				focus = 0;
			}
		}
		else {
			bVar1 = Wardraft_Weapons_Attachments_GunSpec.Allows(__this_00,this.focus);
			if (!bVar1) {
				this.focus = 0;
				goto LAB_026dcadc;
			}
			focus = this.focus;
			if (focus == 0) goto LAB_026dcadc;
		}
		x_00 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar1) {
			auStack_120._8_8_ = pSStack_a8;
			auStack_120._0_8_ = pSStack_b0;
			auStack_120._24_8_ = pSStack_98;
			auStack_120._16_8_ = pSStack_a0;
			iStack_100 = (int)pSStack_90;
			iStack_fc = (int)((ulong)pSStack_90 >> 0x20);
			iStack_188 = (int)pSStack_d8;
			iStack_184 = (int)((ulong)pSStack_d8 >> 0x20);
			pSStack_190 = pSStack_e0;
			fStack_178 = SUB84(pSStack_c8,0);
			uStack_174 = (undefined4)((ulong)pSStack_c8 >> 0x20);
			_bStack_180 = SUB84(pSStack_d0,0);
			uStack_17c = (undefined4)((ulong)pSStack_d0 >> 0x20);
			pSStack_170 = pSStack_c0;
			if (this.panel == null) goto LAB_026dcbfc;
			auStack_1f0._8_8_ = pSStack_d8;
			auStack_1f0._24_8_ = pSStack_c8;
			auStack_1f0._16_8_ = pSStack_d0;
			auStack_1c0._8_8_ = pSStack_a8;
			auStack_1c0._0_8_ = pSStack_b0;
			auStack_1c0._24_8_ = pSStack_98;
			auStack_1c0._16_8_ = pSStack_a0;
			auStack_1f0._0_8_ = pSStack_e0;
			pSStack_1d0 = pSStack_c0;
			Wardraft_CargoPlane_StationPanel.Show(this.panel,*(System_String_o **)(__this_00 + 0x18), auStack_1c0, auStack_1f0, __this_00,focus);
		}
		x = this.ui;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.ui == null) {
		LAB_026dcbfc:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_StationUi.Show(this.ui,this.names,this.index, __this_00,aWStack_88[0]);
		}
		return;
	}

	public void TestSelectGun(string dataName)
	{
		bool bVar1;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		MethodInfo *in_x3;
		int index;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_68;

		__this_00 = this.guns;
		if (__this_00 != null) {
			index = 0;
			do {
				if (__this_00._size <= index) {
					return;
				}
				System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_68,__this_00,index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
				if (WStack_68.spec == null) break;
				bVar1 = System_String.op_Equality((WStack_68.spec).dataName,dataName);
				if (bVar1) {
					this.index = index;
					Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,in_x3);
					return;
				}
				__this_00 = this.guns;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public int get_GunCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.guns != null) {
			return this.guns._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public bool get_Shown()
	{
		if (this._Sequence_k__BackingField != null) {
			return this._Sequence_k__BackingField._Phase_k__BackingField == 2;
		}
		ThrowNullReferenceException();
	}

	public string GunDataAt(int i)
	{
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_58;

		if (this.guns != null) {
			System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_58,this.guns,i,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
			if (WStack_58.spec != null) {
				return (WStack_58.spec).dataName;
			}
		}
		ThrowNullReferenceException();
	}

	public void TestDeployNow()
	{
		int iVar1;
		float *pfVar2;
		UnityEngine_Vector2_o s;
		UnityEngine_Vector2_o s_00;
		UnityEngine_Vector2_o s_01;
		UnityEngine_Vector2_o s_02;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o q;
		UnityEngine_Quaternion_o q_00;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o q_01;
		bool bVar3;
		bool bVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_08;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		System_Collections_Generic_List_Vector2__o *pSVar6;
		System_Collections_Generic_List_Vector4__o *pSVar7;
		System_Collections_Generic_List_Color32__o *pSVar8;
		System_Collections_Generic_List_int__o *pSVar9;
		System_Single_array *pSVar10;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar11;
		UnityEngine_Transform_array *pUVar12;
		System_Boolean_array *pSVar13;
		Wardraft_CargoPlane_StationUi_o *pWVar14;
		ulong uVar15;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar16;
		ulong uVar17;
		float fVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o c_04;
		UnityEngine_Quaternion_o UVar27;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		UnityEngine_Bounds_o UStack_110;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		UnityEngine_Quaternion_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		if (this._Sequence_k__BackingField != null) {
			Wardraft_CargoPlane_StationSequence.TestDeployNow(this._Sequence_k__BackingField);
			Wardraft_CargoPlane_AttachmentStation.Refresh(this,-1,false,in_x3);
			Wardraft_CargoPlane_AttachmentStation.Apply(this,method_00);
			pWVar14 = this.ui;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (!bVar4) {
				return;
			}
			pWVar14 = this.ui;
			if (pWVar14 != null) {
				Wardraft_CargoPlane_StationUi.Layout(pWVar14);
				method_08 = extraout_x1_04;
				UStack_b0.z = 0.0;
				UStack_c0.z = 0.0;
				UStack_c0.w = 0.0;
				UStack_b0.x = 0.0;
				UStack_b0.y = 0.0;
				UStack_c0.x = 0.0;
				UStack_c0.y = 0.0;
				uStack_d0 = 0;
				uStack_e8 = 0;
				uStack_f0 = 0;
				uStack_d8 = 0;
				uStack_e0 = 0;
				pSVar5 = pWVar14.v;
				if (pSVar5 != null) {
					pSVar5._size = 0;
					pSVar5._version = pSVar5._version + 1;
					pSVar6 = pWVar14.uv;
					if (pSVar6 != null) {
						pSVar6._size = 0;
						pSVar6._version = pSVar6._version + 1;
						pSVar7 = pWVar14.r1;
						if (pSVar7 != null) {
							pSVar7._size = 0;
							pSVar7._version = pSVar7._version + 1;
							pSVar7 = pWVar14.r2;
							if (pSVar7 != null) {
								pSVar7._size = 0;
								pSVar7._version = pSVar7._version + 1;
								pSVar8 = pWVar14.col;
								if (pSVar8 != null) {
									pSVar8._size = 0;
									pSVar8._version = pSVar8._version + 1;
									pSVar9 = pWVar14.tri;
									if (pSVar9 != null) {
										pSVar9._size = 0;
										pSVar9._version = pSVar9._version + 1;
										iVar1 = pWVar14.phase;
										fVar21 = pWVar14.sweep;
										if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											method_08 = extraout_x1_00;
										}
										fStack_114 = 0.01;
										bVar4 = fVar21 < 0.0;
										if (1.0 < fVar21) {
											fVar21 = 1.0;
										}
										fVar21 = 1.0 - fVar21;
										if (bVar4) {
											fVar21 = 1.0;
										}
										uVar15 = 0;
										do {
											pSVar10 = pWVar14.gunAppear;
											if (pSVar10 == null) goto LAB_026f7188;
											if ((uint)pSVar10.Length <= uVar15) goto LAB_026f718c;
											fVar22 = pSVar10[uVar15];
											if (fStack_114 < fVar22) {
												if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_CargoPlane_StationUi.ArcPose((int)uVar15,&UStack_b0,&UStack_c0,1.0 - fVar21 * fVar21 * fVar21, in_x3);
												pWVar11 = pWVar14.gunButtons;
												if (pWVar11 == null) goto LAB_026f7188;
												if ((uint)pWVar11.Length <= uVar15) goto LAB_026f718c;
												pWVar16 = pWVar11[uVar15];
												q_01.z = UStack_c0.z;
												q_01.w = UStack_c0.w;
												q_01.x = UStack_c0.x;
												q_01.y = UStack_c0.y;
												rotation_00.z = UStack_c0.z;
												rotation_00.w = UStack_c0.w;
												rotation_00.x = UStack_c0.x;
												rotation_00.y = UStack_c0.y;
												q_00.z = UStack_c0.z;
												q_00.w = UStack_c0.w;
												q_00.x = UStack_c0.x;
												q_00.y = UStack_c0.y;
												q.z = UStack_c0.z;
												q.w = UStack_c0.w;
												q.x = UStack_c0.x;
												q.y = UStack_c0.y;
												rotation.z = UStack_c0.z;
												rotation.w = UStack_c0.w;
												rotation.x = UStack_c0.x;
												rotation.y = UStack_c0.y;
												UVar27.z = UStack_c0.z;
												UVar27.w = UStack_c0.w;
												UVar27.x = UStack_c0.x;
												UVar27.y = UStack_c0.y;
												fStack_118 = fVar22;
												UVar26 = UnityEngine_Quaternion.op_Multiply(UVar27,UnityEngine_Vector3. forwardVector);
												fVar22 = UStack_b0.z;
												fStack_124 = UVar26.z;
												fStack_120 = UVar26.y;
												fStack_11c = UVar26.x;
												if (pWVar16 == null) goto LAB_026f7188;
												fVar18 = pWVar16.depth;
												uVar17 = (ulong)(uint)pWVar14.selected;
												fVar25 = UStack_b0.x;
												fVar23 = UStack_b0.y;
												UVar26 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o) (ZEXT412(0x3be56042) << 0x40));
												c.x = fVar25 + UVar26.x;
												c.y = fVar23 + UVar26.y;
												c.z = fVar22 + UVar26.z;
												fStack_128 = fVar25;
												Wardraft_CargoPlane_StationUi.Quad(pWVar14,c,q,(UnityEngine_Vector2_o)0x3d6d91693e03126e,0.0,0.25,0.0, 0.0,0.015,fStack_118,method_01);
												fVar25 = fStack_118;
												pSVar10 = pWVar14.btnFlash;
												if (pSVar10 == null) goto LAB_026f7188;
												if ((uint)pSVar10.Length <= uVar15) goto LAB_026f718c;
												fVar18 = (float)NEON_fminnm(fVar18,0x3c656042);
												fVar24 = fStack_128 + fStack_11c * fVar18;
												fVar23 = fVar23 + fStack_120 * fVar18;
												fVar22 = fStack_124 * fVar18 + fVar22;
												UVar26.y = fVar23;
												UVar26.x = fVar24;
												UVar26.z = fVar22;
												Wardraft_CargoPlane_StationUi.Quad(pWVar14,UVar26,q_00,(UnityEngine_Vector2_o)0x3d4ccccd3df5c28f,2.0, *(float *)(&UNK_011566c8 /* constant table: float[] {0.7, 1.4, -1, -10} or int[] {1060320051, 1068708659, -1082130432, -1054867456} */ + (ulong)(uVar15 == uVar17) * 4), pWVar16.hover,pSVar10[uVar15], *(float *)(&UNK_01157650 /* constant table: float[] {0.05, 0.3, 0, -0.005} or int[] {1028443341, 1050253722, 0, -1146890486} */ + (ulong)(uVar15 == uVar17) * 4), fStack_118,method_02);
												method_08 = extraout_x1_01;
												if (uVar15 == uVar17) {
													UVar26 = UnityEngine_Quaternion.op_Multiply(rotation_00, (UnityEngine_Vector3_o) (ZEXT812(0xba83126fbcb43958) << 0x20));
													c_00.x = fVar24 + UVar26.x;
													c_00.y = fVar23 + UVar26.y;
													c_00.z = fVar22 + UVar26.z;
													Wardraft_CargoPlane_StationUi.Quad(pWVar14,c_00,q_01,(UnityEngine_Vector2_o)0x3b03126f3dac0831,0.0, 1.2,0.0,0.0,0.9,fVar25,method_03);
													method_08 = extraout_x1_02;
												}
											}
											uVar15 = uVar15 + 1;
										} while (uVar15 != 10);
										uVar15 = 0;
										fStack_124 = 0.10400001;
										fStack_128 = -0.10400001;
										do {
											pSVar10 = pWVar14.slotAppear;
											if (pSVar10 == null) goto LAB_026f7188;
											if ((uint)pSVar10.Length <= uVar15) goto LAB_026f718c;
											pSVar13 = pWVar14.slotOn;
											if (pSVar13 == null) goto LAB_026f7188;
											if ((uint)pSVar13.Length <= uVar15) goto LAB_026f718c;
											fStack_118 = pSVar10[uVar15];
											if ((fStack_114 < fStack_118) && (pSVar13[uVar15] != false)) {
												pUVar12 = pWVar14.slotRoots;
												if (pUVar12 == null) goto LAB_026f7188;
												if ((uint)pUVar12.Length <= uVar15) {
		LAB_026f718c:
													ThrowIndexOutOfRangeException();
												}
												__this_00 = pUVar12[uVar15];
												if (__this_00 == null) goto LAB_026f7188;
												UVar26 = UnityEngine_Transform.get_localPosition(__this_00);
												c_02.z = UVar26.z;
												fStack_120 = UVar26.y;
												fStack_11c = UVar26.x;
												uStack_f0 = UVar26._0_8_;
												uStack_e8 = CONCAT44(uStack_e8._4_4_,c_02.z);
												UVar27 = UnityEngine_Transform.get_localRotation(__this_00);
												uStack_e8 = CONCAT44(UVar27.x,(undefined4)uStack_e8);
												uStack_e0 = UVar27._4_8_;
												uStack_d8 = CONCAT44(uStack_d8._4_4_,UVar27.w);
												UVar26 = UnityEngine_Transform.get_localScale(__this_00);
												fVar21 = UVar26.x;
												uStack_d8 = CONCAT44(fVar21,(undefined4)uStack_d8);
												uStack_d0 = UVar26._4_8_;
												if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												uVar19 = 0xbba3d70a;
												uVar17 = (ulong)(uint)fStack_114;
												c_01.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0x3ba3d70a,&uStack_f0);
												fVar22 = fStack_118;
												fVar25 = UVar26.y * 0.1;
												s.y = fVar25;
												s.x = fVar21 * 0.27;
												c_01.y = (undefined4)uVar19;
												c_01.z = (float)uVar17;
												Wardraft_CargoPlane_StationUi.Quad(pWVar14,c_01,UVar27,s,0.0,0.22,0.0,0.0,0.01,fStack_118,method_04);
												s_00.y = fVar25;
												s_00.x = fVar21 * 0.27;
												c_02.y = fStack_120;
												c_02.x = fStack_11c;
												Wardraft_CargoPlane_StationUi.Quad(pWVar14,c_02,UVar27,s_00,2.0,0.85,0.0,0.0,0.035,fVar22,method_05);
												uVar20 = 0xba9d4952;
												uVar19 = 0x3c9ba5e4;
												c_03.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0,&uStack_f0);
												s_01.y = 0.0014;
												s_01.x = fVar21 * 0.23000002;
												c_03.y = (undefined4)uVar19;
												c_03.z = (float)uVar20;
												Wardraft_CargoPlane_StationUi.Quad(pWVar14,c_03,UVar27,s_01,0.0,0.6,0.0,0.0,0.35,fVar22,method_06);
												uVar17 = 0;
												fStack_11c = fVar21 * 0.05;
												fStack_120 = UVar26.y * 0.066;
												bVar4 = true;
												do {
													bVar3 = bVar4;
													if (bVar3) {
														pWVar11 = pWVar14.prevButtons;
													}
													else {
														pWVar11 = pWVar14.nextButtons;
													}
													if (pWVar11 == null) goto LAB_026f7188;
													if ((uint)pWVar11.Length <= uVar15) goto LAB_026f718c;
													pWVar16 = pWVar11[uVar15];
													UVar26 = UnityEngine_Quaternion.op_Multiply(UVar27,UnityEngine_Vector3. forwardVector);
													if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if (pWVar16 == null) goto LAB_026f7188;
													fVar21 = -0.0015;
													fVar22 = pWVar16.depth;
													pfVar2 = &fStack_128;
													if (!bVar3) {
														pfVar2 = &fStack_124;
													}
													fVar23 = -0.012;
													fVar25 = (float)Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(*pfVar2,&uStack_f0);
													fVar18 = 0.0;
													if (iVar1 == 2) {
														fVar18 = pWVar16.hover;
													}
													pSVar10 = pWVar14.btnFlash;
													if (pSVar10 == null) goto LAB_026f7188;
													uVar17 = uVar15 * 2 + 10 | uVar17;
													if ((uint)pSVar10.Length <= uVar17) goto LAB_026f718c;
													fVar22 = (float)NEON_fminnm(fVar22,fStack_114);
													c_04.z = fVar21 + UVar26.z * fVar22;
													c_04.x = fVar25 + UVar26.x * fVar22;
													c_04.y = fVar23 + UVar26.y * fVar22;
													s_02.y = fStack_120;
													s_02.x = fStack_11c;
													Wardraft_CargoPlane_StationUi.Quad(pWVar14,c_04,UVar27,s_02,0.0,0.9,fVar18,pSVar10[uVar17], 0.08,fStack_118,method_07);
													uVar17 = 1;
													method_08 = extraout_x1_03;
													bVar4 = false;
												} while (bVar3);
											}
											uVar15 = uVar15 + 1;
										} while (uVar15 != 5);
										Wardraft_CargoPlane_StationUi.DrawOpen(pWVar14,method_08);
										if (pWVar14.uiMesh != null) {
											UnityEngine_Mesh.Clear(pWVar14.uiMesh);
											if (pWVar14.uiMesh != null) {
												UnityEngine_Mesh.SetVertices(pWVar14.uiMesh,pWVar14.v);
												if (pWVar14.uiMesh != null) {
													UnityEngine_Mesh.SetUVs(pWVar14.uiMesh,0,pWVar14.uv);
													if (pWVar14.uiMesh != null) {
														UnityEngine_Mesh.SetUVs(pWVar14.uiMesh,1,pWVar14.r1);
														if (pWVar14.uiMesh != null) {
															UnityEngine_Mesh.SetUVs(pWVar14.uiMesh,2,pWVar14.r2);
															if (pWVar14.uiMesh != null) {
																UnityEngine_Mesh.SetColors(pWVar14.uiMesh,pWVar14.col);
																if (pWVar14.uiMesh != null) {
																	UnityEngine_Mesh.SetTriangles(pWVar14.uiMesh,pWVar14.tri,0);
																	if (pWVar14.uiMesh != null) {
																		UStack_110.m_Center.z = -0.45;
																		UStack_110.m_Extents.x = 1.0;
																		UStack_110.m_Center.x = 0.0;
																		UStack_110.m_Center.y = 0.6;
																		UStack_110.m_Extents.y = 0.7;
																		UStack_110.m_Extents.z = 0.7;
																		UnityEngine_Mesh.set_bounds(pWVar14.uiMesh,&UStack_110);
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
							}
						}
					}
				}
		LAB_026f7188:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public string get_CurrentGunData()
	{
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		System_String_o **ppSVar1;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_58;

		__this_00 = this.guns;
		if (__this_00 != null) {
			if (__this_00._size < 1) {
				ppSVar1 = &"";
			}
			else {
				System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_58,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
				if (WStack_58.spec == null) goto LAB_026e07a4;
				ppSVar1 = &(WStack_58.spec).dataName;
			}
			return *ppSVar1;
		}
		LAB_026e07a4:
		ThrowNullReferenceException();
	}

	public void TestOpen()
	{
		System_String_o *pSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_CargoPlane_StationSequence_o *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar8;
		System_Action_StationPhase__o *pSVar9;
		Wardraft_CargoPlane_StationZone_o *pWVar10;
		Wardraft_CargoPlane_StationProjector_o *pWVar11;
		Wardraft_CargoPlane_StationHologram_o *pWVar12;
		Wardraft_CargoPlane_StationPanel_o *x;
		Wardraft_CargoPlane_StationUi_o *x_00;
		float fVar13;
		float fVar14;
		float fVar15;
		float from;

		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar8 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (!bVar3) {
			return;
		}
		if (this.zone == null) {
		LAB_026dee2c:
			ThrowNullReferenceException();
		}
		if (this.zone._On_k__BackingField == false) {
			return;
		}
		Wardraft_CargoPlane_AttachmentStation.Play(this,this.clickClip,0.45,pMVar8);
		Wardraft_CargoPlane_AttachmentStation.Log(this,"click",pMVar8);
		pSVar1 = "button";
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026dee2c;
		if (pWVar7._Phase_k__BackingField - 1U < 2) {
			if (pWVar7._Phase_k__BackingField - 1U < 2) {
				pWVar7._LastCloseWhy_k__BackingField = "button";
				pWVar7._Closes_k__BackingField = pWVar7._Closes_k__BackingField + 1;
				func_0x026009b8(&pWVar7._LastCloseWhy_k__BackingField,pSVar1,0);
				pSVar9 = pWVar7.Changed;
				pWVar7._CollapseT_k__BackingField = 0.0;
				pWVar7.outScale = 1.0;
				pWVar7._CollapseFrom_k__BackingField = pWVar7._DeployTime_k__BackingField;
				pWVar7._Phase_k__BackingField = 3;
				pWVar7._T_k__BackingField = 0.0;
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,3,pSVar9.method);
				}
			}
			return;
		}
		bVar3 = Wardraft_CargoPlane_StationSequence.OpenNow(pWVar7);
		if (!bVar3) {
			return;
		}
		iVar4 = UnityEngine_Time.get_frameCount();
		this._PressFrame_k__BackingField = iVar4;
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026de858;
		fVar13 = pWVar7._DeployTime_k__BackingField;
		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar3) {
			if (this.zone == null) goto LAB_026de858;
			bVar3 = this.zone._On_k__BackingField != false;
		}
		else {
			bVar3 = false;
		}
		iVar4 = pWVar7._Phase_k__BackingField;
		x_00 = this.ui;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			fVar15 = -1.0;
			fVar14 = fVar13;
			if (iVar4 == 3) {
				fVar14 = pWVar7._CollapseFrom_k__BackingField;
				fVar15 = pWVar7._CollapseT_k__BackingField;
			}
			if (this.ui == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationUi.Drive(this.ui,pWVar7._Phase_k__BackingField,pWVar7._T_k__BackingField,fVar14,bVar3, fVar15);
		}
		pWVar11 = this.projector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		pMVar8 = extraout_x1;
		if (bVar3) {
			pWVar11 = this.projector;
			if (iVar4 == 3) {
				from = pWVar7._CollapseFrom_k__BackingField;
				fVar14 = Wardraft_CargoPlane_StationSequence.get_RingsOut(pWVar7);
				fVar15 = Wardraft_CargoPlane_StationSequence.get_ConeOut(pWVar7);
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.DriveClose(pWVar11,from,fVar14,fVar15);
				pMVar8 = extraout_x1_00;
			}
			else {
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.Drive(pWVar11,fVar13,0.0);
				pMVar8 = extraout_x1_01;
			}
		}
		Wardraft_CargoPlane_AttachmentStation.StageSounds(this,fVar13,pMVar8);
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if ((iVar4 == 3) && (bVar3)) {
			pWVar12 = this.hologram;
			fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
			if (pWVar12 == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,1.0 - fVar14,method_00);
		}
		if ((iVar4 != 3) && (fVar13 == this.lastDeploy)) {
			return;
		}
		this.lastDeploy = fVar13;
		if (iVar4 == 3) {
			if (this.gunOut == false) {
				bVar3 = false;
			}
			else {
				fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
				bVar3 = 0.0 < fVar14;
			}
		}
		else {
			bVar3 = 0.08 <= fVar13;
		}
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar2) {
			if (this.gunOut == bVar3) {
				pMVar8 = method_01;
				if (bVar3 == false) {
		LAB_026de694:
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,pMVar8);
					}
				}
				else if (pWVar7._Phase_k__BackingField == 1) {
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,method_01);
						pMVar8 = extraout_x1_02;
						goto LAB_026de684;
					}
				}
			}
			else {
				if (this.hologram == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,bVar3,pMVar8);
				pMVar8 = extraout_x1_03;
				if (bVar3 == false) goto LAB_026de694;
				if (pWVar7._Phase_k__BackingField == 1) {
		LAB_026de684:
					if (this.hologram == null) goto LAB_026de858;
					Wardraft_CargoPlane_StationHologram.BuildIn(this.hologram,pMVar8);
				}
			}
		}
		this.gunOut = bVar3;
		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		if (iVar4 == 3) {
			fVar14 = (pWVar7._CollapseFrom_k__BackingField + -0.72) / 0.28;
			fVar13 = fVar14;
			if (1.0 < fVar14) {
				fVar13 = 1.0;
			}
			if (fVar14 < 0.0) {
				fVar13 = 0.0;
			}
			fVar14 = Wardraft_CargoPlane_StationSequence.UiOut(pWVar7._CollapseT_k__BackingField,5);
			fVar13 = fVar14 * fVar13;
		}
		else {
			fVar14 = (fVar13 + -0.72) / 0.28;
			fVar13 = 0.0;
			if ((0.0 <= fVar14) && (fVar13 = fVar14, 1.0 < fVar14)) {
				fVar13 = 1.0;
			}
		}
		if ((this.panel != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 != null)) {
			bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
			if (0.01 < fVar13 != bVar3) {
				if ((this.panel == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 == null)) goto LAB_026de858;
				UnityEngine_GameObject.SetActive(pUVar5,0.01 < fVar13);
			}
			if ((this.panel != null) && (pUVar6 = UnityEngine_Component.get_transform(this.panel), pUVar6 != null)) {
				if (pcRam0000000005e1b368 == (code *)0x0) {
					pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b368)(pUVar6,&stack0xffffffffffffffd0);
				return;
			}
		}
		LAB_026de858:
		ThrowNullReferenceException();
	}

	public void TestClose()
	{
		System_String_o *pSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_CargoPlane_StationSequence_o *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar8;
		System_Action_StationPhase__o *pSVar9;
		Wardraft_CargoPlane_StationZone_o *pWVar10;
		Wardraft_CargoPlane_StationProjector_o *pWVar11;
		Wardraft_CargoPlane_StationHologram_o *pWVar12;
		Wardraft_CargoPlane_StationPanel_o *x;
		Wardraft_CargoPlane_StationUi_o *x_00;
		float fVar13;
		float fVar14;
		float fVar15;
		float from;

		if (1 < this._Sequence_k__BackingField._Phase_k__BackingField - 1U) {
			return;
		}
		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar8 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (!bVar3) {
			return;
		}
		if (this.zone == null) {
		LAB_026dee2c:
			ThrowNullReferenceException();
		}
		if (this.zone._On_k__BackingField == false) {
			return;
		}
		Wardraft_CargoPlane_AttachmentStation.Play(this,this.clickClip,0.45,pMVar8);
		Wardraft_CargoPlane_AttachmentStation.Log(this,"click",pMVar8);
		pSVar1 = "button";
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026dee2c;
		if (pWVar7._Phase_k__BackingField - 1U < 2) {
			if (pWVar7._Phase_k__BackingField - 1U < 2) {
				pWVar7._LastCloseWhy_k__BackingField = "button";
				pWVar7._Closes_k__BackingField = pWVar7._Closes_k__BackingField + 1;
				func_0x026009b8(&pWVar7._LastCloseWhy_k__BackingField,pSVar1,0);
				pSVar9 = pWVar7.Changed;
				pWVar7._CollapseT_k__BackingField = 0.0;
				pWVar7.outScale = 1.0;
				pWVar7._CollapseFrom_k__BackingField = pWVar7._DeployTime_k__BackingField;
				pWVar7._Phase_k__BackingField = 3;
				pWVar7._T_k__BackingField = 0.0;
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,3,pSVar9.method);
				}
			}
			return;
		}
		bVar3 = Wardraft_CargoPlane_StationSequence.OpenNow(pWVar7);
		if (!bVar3) {
			return;
		}
		iVar4 = UnityEngine_Time.get_frameCount();
		this._PressFrame_k__BackingField = iVar4;
		pWVar7 = this._Sequence_k__BackingField;
		if (pWVar7 == null) goto LAB_026de858;
		fVar13 = pWVar7._DeployTime_k__BackingField;
		pWVar10 = this.zone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar3) {
			if (this.zone == null) goto LAB_026de858;
			bVar3 = this.zone._On_k__BackingField != false;
		}
		else {
			bVar3 = false;
		}
		iVar4 = pWVar7._Phase_k__BackingField;
		x_00 = this.ui;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			fVar15 = -1.0;
			fVar14 = fVar13;
			if (iVar4 == 3) {
				fVar14 = pWVar7._CollapseFrom_k__BackingField;
				fVar15 = pWVar7._CollapseT_k__BackingField;
			}
			if (this.ui == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationUi.Drive(this.ui,pWVar7._Phase_k__BackingField,pWVar7._T_k__BackingField,fVar14,bVar3, fVar15);
		}
		pWVar11 = this.projector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		pMVar8 = extraout_x1;
		if (bVar3) {
			pWVar11 = this.projector;
			if (iVar4 == 3) {
				from = pWVar7._CollapseFrom_k__BackingField;
				fVar14 = Wardraft_CargoPlane_StationSequence.get_RingsOut(pWVar7);
				fVar15 = Wardraft_CargoPlane_StationSequence.get_ConeOut(pWVar7);
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.DriveClose(pWVar11,from,fVar14,fVar15);
				pMVar8 = extraout_x1_00;
			}
			else {
				if (pWVar11 == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationProjector.Drive(pWVar11,fVar13,0.0);
				pMVar8 = extraout_x1_01;
			}
		}
		Wardraft_CargoPlane_AttachmentStation.StageSounds(this,fVar13,pMVar8);
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if ((iVar4 == 3) && (bVar3)) {
			pWVar12 = this.hologram;
			fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
			if (pWVar12 == null) goto LAB_026de858;
			Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,1.0 - fVar14,method_00);
		}
		if ((iVar4 != 3) && (fVar13 == this.lastDeploy)) {
			return;
		}
		this.lastDeploy = fVar13;
		if (iVar4 == 3) {
			if (this.gunOut == false) {
				bVar3 = false;
			}
			else {
				fVar14 = Wardraft_CargoPlane_StationSequence.get_GunOut(pWVar7);
				bVar3 = 0.0 < fVar14;
			}
		}
		else {
			bVar3 = 0.08 <= fVar13;
		}
		pWVar12 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar2) {
			if (this.gunOut == bVar3) {
				pMVar8 = method_01;
				if (bVar3 == false) {
		LAB_026de694:
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,pMVar8);
					}
				}
				else if (pWVar7._Phase_k__BackingField == 1) {
					pWVar12 = this.hologram;
					if (pWVar12 == null) goto LAB_026de858;
					if (0.0 < pWVar12._Dissolve_k__BackingField) {
						Wardraft_CargoPlane_StationHologram.SetDissolve(pWVar12,0.0,method_01);
						pMVar8 = extraout_x1_02;
						goto LAB_026de684;
					}
				}
			}
			else {
				if (this.hologram == null) goto LAB_026de858;
				Wardraft_CargoPlane_StationHologram.SetVisible(this.hologram,bVar3,pMVar8);
				pMVar8 = extraout_x1_03;
				if (bVar3 == false) goto LAB_026de694;
				if (pWVar7._Phase_k__BackingField == 1) {
		LAB_026de684:
					if (this.hologram == null) goto LAB_026de858;
					Wardraft_CargoPlane_StationHologram.BuildIn(this.hologram,pMVar8);
				}
			}
		}
		this.gunOut = bVar3;
		x = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		if (iVar4 == 3) {
			fVar14 = (pWVar7._CollapseFrom_k__BackingField + -0.72) / 0.28;
			fVar13 = fVar14;
			if (1.0 < fVar14) {
				fVar13 = 1.0;
			}
			if (fVar14 < 0.0) {
				fVar13 = 0.0;
			}
			fVar14 = Wardraft_CargoPlane_StationSequence.UiOut(pWVar7._CollapseT_k__BackingField,5);
			fVar13 = fVar14 * fVar13;
		}
		else {
			fVar14 = (fVar13 + -0.72) / 0.28;
			fVar13 = 0.0;
			if ((0.0 <= fVar14) && (fVar13 = fVar14, 1.0 < fVar14)) {
				fVar13 = 1.0;
			}
		}
		if ((this.panel != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 != null)) {
			bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
			if (0.01 < fVar13 != bVar3) {
				if ((this.panel == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.panel), pUVar5 == null)) goto LAB_026de858;
				UnityEngine_GameObject.SetActive(pUVar5,0.01 < fVar13);
			}
			if ((this.panel != null) && (pUVar6 = UnityEngine_Component.get_transform(this.panel), pUVar6 != null)) {
				if (pcRam0000000005e1b368 == (code *)0x0) {
					pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b368)(pUVar6,&stack0xffffffffffffffd0);
				return;
			}
		}
		LAB_026de858:
		ThrowNullReferenceException();
	}

	public void TestCycle(AttachmentSlot slot, int dir)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		byte bVar5;
		Wardraft_Weapons_Attachments_Loadout_o l;
		uint uVar6;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar7;
		System_Collections_Generic_List_T__o *__this_01;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		System_Object_array *pSVar9;
		ulong uVar10;
		Wardraft_CargoPlane_StationZone_o *x;
		System_String_o *pSVar11;
		ulong uVar12;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_a0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];

		aWStack_68[0].code = 0;
		__this_00 = this.guns;
		if (__this_00 != null) {
			if (__this_00._size == 0) {
				return;
			}
			System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_a0,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
			if (WStack_a0.spec != null) {
				pMVar8 = 0x0;
				pWVar7 = Wardraft_Weapons_Attachments_GunSpec.Options(WStack_a0.spec,slot);
				if (pWVar7 != null) {
					if (pWVar7.Length == 0) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.deniedClip,0.7,pMVar8);
						x = this.zone;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							if (this.zone == null) goto LAB_026e0298;
							Wardraft_CargoPlane_StationZone.Flash(this.zone);
						}
						return;
					}
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<AttachmentId>_TypeInfo);
					System_Collections_Generic_List<ByteEnum>.ctor(__this_01,  Method_System_Collections_Generic_List<AttachmentId>__ctor__);
					pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
					if (__this_01 != null) {
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 != null) {
							uVar6 = __this_01._size;
							if (uVar6 < (uint)pSVar9.Length) {
								__this_01._size = uVar6 + 1;
								*(undefined1 *)((long)pSVar9.m_Items + (long)(int)uVar6) = 0;
							}
							else {
								System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,0, *(MethodInfo_34BFE28 **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
							}
							if (0 < (int)pWVar7.Length) {
								uVar12 = 0;
								uVar10 = pWVar7.Length & 0xffffffff;
								do {
									bVar5 = pWVar7[uVar12];
									if ((Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = Wardraft_Weapons_Attachments_AttachmentsUnlocked.IsUnlocked(bVar5);
									pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
									if (bVar4) {
										pSVar9 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar9 == null) goto LAB_026e0298;
										uVar6 = __this_01._size;
										if (uVar6 < (uint)pSVar9.Length) {
											__this_01._size = uVar6 + 1;
											*(byte *)((long)pSVar9.m_Items + (long)(int)uVar6) = bVar5;
										}
										else {
											System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,bVar5, *(MethodInfo_34BFE28 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
										}
									}
									uVar6 = (uint)pWVar7.Length;
									uVar10 = (ulong)uVar6;
									uVar12 = uVar12 + 1;
								} while ((long)uVar12 < (long)(int)uVar6);
							}
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							aWStack_68[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar11);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
							}
							bVar5 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,slot);
							uVar6 = System_Collections_Generic_List<ByteEnum>.IndexOf(__this_01,bVar5,  Method_System_Collections_Generic_List<AttachmentId>_IndexOf__);
							iVar2 = __this_01._size;
							iVar1 = iVar2 + dir + (uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU));
							iVar3 = 0;
							if (iVar2 != 0) {
								iVar3 = iVar1 / iVar2;
							}
							bVar5 = System_Collections_Generic_List<ByteEnum>.get_Item(__this_01,iVar1 - iVar3 * iVar2,  Method_System_Collections_Generic_List<AttachmentId>_get_Item__);
							this.focus = bVar5;
							this.selfSet = true;
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar8 = 0x0;
							l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_68,slot,bVar5);
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_00 = 0x0;
							Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar11,l);
							this.selfSet = false;
							Wardraft_CargoPlane_AttachmentStation.Play(this,this.changeClip,0.4,method_00);
							Wardraft_CargoPlane_AttachmentStation.Log(this,"change",method_00);
							Wardraft_CargoPlane_AttachmentStation.Refresh(this,(uint)slot,false,pMVar8);
							return;
						}
					}
				}
			}
		}
		LAB_026e0298:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		Wardraft_CargoPlane_StationSequence_o *__this_01;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		undefined8 uVar3;
		float fVar4;
		float fVar5;

		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar2.leftVector).y;
		fVar4 = (pUVar2.leftVector).z;
		(this.idleTextFacing).x = (pUVar2.leftVector).x;
		(this.idleTextFacing).y = fVar1;
		(this.idleTextFacing).z = fVar4;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<AttachmentStation_Entry>_TypeInfo);
		System_Collections_Generic_List<AttachmentStation_Entry>.ctor(__this_00,  Method_System_Collections_Generic_List<AttachmentStation_Entry>__ctor__);
		this.guns = __this_00;
		func_0x026009b8(&this.guns,__this_00);
		__this_01 =  func_0x02600c80(Wardraft_CargoPlane_StationSequence_TypeInfo);
		Wardraft_CargoPlane_StationSequence.ctor(__this_01);
		this._Sequence_k__BackingField = __this_01;
		func_0x026009b8(&this._Sequence_k__BackingField,__this_01);
		uVar3 = NEON_fmov(0xbf800000,4);
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar2.oneVector).x;
		fVar4 = (pUVar2.oneVector).y;
		fVar5 = (pUVar2.oneVector).z;
		this.lastDeploy = (float)(int)uVar3;
		this.stageT = (float)(int)((ulong)uVar3 >> 0x20);
		(this.panelScale).x = fVar1;
		(this.panelScale).y = fVar4;
		(this.panelScale).z = fVar5;
		this._PressFrame_k__BackingField = -1;
		this._DeployStartFrame_k__BackingField = -2;
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_float,_int>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_float,_int>>.ctor(__this_02,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>__ctor__);
		this.SoundLog = __this_02;
		func_0x026009b8(&this.SoundLog,__this_02);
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
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,10);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "PistolData";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <Start>b__49_0(AttachmentSlot s, int d)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		bool bVar4;
		byte bVar5;
		Wardraft_Weapons_Attachments_Loadout_o l;
		uint uVar6;
		System_Collections_Generic_List_AttachmentStation_Entry__o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar7;
		System_Collections_Generic_List_T__o *__this_01;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		System_Object_array *pSVar9;
		ulong uVar10;
		Wardraft_CargoPlane_StationZone_o *x;
		System_String_o *pSVar11;
		ulong uVar12;
		Wardraft_CargoPlane_AttachmentStation_Entry_o WStack_a0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];

		aWStack_68[0].code = 0;
		__this_00 = this.guns;
		if (__this_00 != null) {
			if (__this_00._size == 0) {
				return;
			}
			System_Collections_Generic_List<AttachmentStation_Entry>.get_Item(&WStack_a0,__this_00,this.index,  Method_System_Collections_Generic_List<AttachmentStation_Entry>_get_Item__);
			if (WStack_a0.spec != null) {
				pMVar8 = 0x0;
				pWVar7 = Wardraft_Weapons_Attachments_GunSpec.Options(WStack_a0.spec,s);
				if (pWVar7 != null) {
					if (pWVar7.Length == 0) {
						Wardraft_CargoPlane_AttachmentStation.Play(this,this.deniedClip,0.7,pMVar8);
						x = this.zone;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							if (this.zone == null) goto LAB_026e0298;
							Wardraft_CargoPlane_StationZone.Flash(this.zone);
						}
						return;
					}
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<AttachmentId>_TypeInfo);
					System_Collections_Generic_List<ByteEnum>.ctor(__this_01,  Method_System_Collections_Generic_List<AttachmentId>__ctor__);
					pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
					if (__this_01 != null) {
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 != null) {
							uVar6 = __this_01._size;
							if (uVar6 < (uint)pSVar9.Length) {
								__this_01._size = uVar6 + 1;
								*(undefined1 *)((long)pSVar9.m_Items + (long)(int)uVar6) = 0;
							}
							else {
								System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,0, *(MethodInfo_34BFE28 **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
							}
							if (0 < (int)pWVar7.Length) {
								uVar12 = 0;
								uVar10 = pWVar7.Length & 0xffffffff;
								do {
									bVar5 = pWVar7[uVar12];
									if ((Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = Wardraft_Weapons_Attachments_AttachmentsUnlocked.IsUnlocked(bVar5);
									pMVar8 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
									if (bVar4) {
										pSVar9 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar9 == null) goto LAB_026e0298;
										uVar6 = __this_01._size;
										if (uVar6 < (uint)pSVar9.Length) {
											__this_01._size = uVar6 + 1;
											*(byte *)((long)pSVar9.m_Items + (long)(int)uVar6) = bVar5;
										}
										else {
											System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_01,bVar5, *(MethodInfo_34BFE28 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
										}
									}
									uVar6 = (uint)pWVar7.Length;
									uVar10 = (ulong)uVar6;
									uVar12 = uVar12 + 1;
								} while ((long)uVar12 < (long)(int)uVar6);
							}
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							aWStack_68[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar11);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
							}
							bVar5 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,s);
							uVar6 = System_Collections_Generic_List<ByteEnum>.IndexOf(__this_01,bVar5,  Method_System_Collections_Generic_List<AttachmentId>_IndexOf__);
							iVar2 = __this_01._size;
							iVar1 = iVar2 + d + (uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU));
							iVar3 = 0;
							if (iVar2 != 0) {
								iVar3 = iVar1 / iVar2;
							}
							bVar5 = System_Collections_Generic_List<ByteEnum>.get_Item(__this_01,iVar1 - iVar3 * iVar2,  Method_System_Collections_Generic_List<AttachmentId>_get_Item__);
							this.focus = bVar5;
							this.selfSet = true;
							pSVar11 = (WStack_a0.spec).dataName;
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar8 = 0x0;
							l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_68,s,bVar5);
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_00 = 0x0;
							Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar11,l);
							this.selfSet = false;
							Wardraft_CargoPlane_AttachmentStation.Play(this,this.changeClip,0.4,method_00);
							Wardraft_CargoPlane_AttachmentStation.Log(this,"change",method_00);
							Wardraft_CargoPlane_AttachmentStation.Refresh(this,(uint)s,false,pMVar8);
							return;
						}
					}
				}
			}
		}
		LAB_026e0298:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <StageSounds>g__Crossed|80_0(float at, ref AttachmentStation.<>c__DisplayClass80_0 )
	{
		if (*param_2 < param_1) {
			return param_1 <= param_2[1];
		}
		return false;
	}
}

