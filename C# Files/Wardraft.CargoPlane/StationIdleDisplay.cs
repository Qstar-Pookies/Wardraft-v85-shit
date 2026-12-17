// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum StationIdleDisplay.State // TypeDefIndex: 340
{
	// Fields
	public int value__; // 0x0
	public const StationIdleDisplay.State Hidden = 0;
	public const StationIdleDisplay.State Emitting = 1;
	public const StationIdleDisplay.State Out = 2;
	public const StationIdleDisplay.State Retracting = 3;
}

// Namespace: 
private sealed class StationIdleDisplay.GunCopy // TypeDefIndex: 341
{
	// Fields
	public GameObject prefab; // 0x10
	public GameObject mag; // 0x18
	public GunSpec spec; // 0x20
	public GameObject root; // 0x28
	public GameObject copy; // 0x30
	public readonly Dictionary<AttachmentId, GameObject> parts; // 0x38
	public Renderer[] rs; // 0x40

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_TypeInfo,method);
		System_Collections_Generic_Dictionary<ByteEnum,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>__ctor__);
		this.parts = __this_00;
		func_0x026009b8(&this.parts,__this_00);
		return;
	}
}

// Namespace: 
private sealed class StationIdleDisplay.Combo // TypeDefIndex: 342
{
	// Fields
	public StationIdleDisplay.GunCopy gun; // 0x10
	public Loadout l; // 0x18
	public float half; // 0x1C
	public float radius; // 0x20
	public float height; // 0x24

	// Properties
	public string Key { get; }

	// Methods

	public string get_Key()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		bool bVar7;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar8;
		System_String_o *pSVar9;
		undefined1 auVar10 [16];

		auVar10._8_8_ = method;
		auVar10._0_8_ = this;
		uVar4 = auVar10._0_8_;
		pWVar8 = this.gun;
		if (pWVar8 != null) {
			if (pWVar8.spec == null) {
				uVar4 = 0;
				if (pWVar8.prefab == null) goto LAB_026eee70;
				pSVar9 = UnityEngine_Object.get_name(pWVar8.prefab);
			}
			else {
				pSVar9 = pWVar8.spec.display;
			}
			pSVar3 = System_UInt16.ToString((short)this + 0x18);
			pSVar2 = " ";
			pSVar6 = " ";
			pSVar5 = pSVar3;
			if (((((pSVar9 != null) && (pSVar9._stringLength != 0)) && (pSVar6 = pSVar9, " " != null)) && ((" "._stringLength != 0 && (pSVar5 = " ", pSVar3 != null)))) && (pSVar3._stringLength != 0)) {
				pSVar5 =  func_0x026167fc(" "._stringLength + pSVar9._stringLength + pSVar3._stringLength);
				FUN_049b0c54(pSVar5,0,pSVar9);
				FUN_049b0c54(pSVar5,pSVar9._stringLength,pSVar2);
				FUN_049b0c54(pSVar5,pSVar2._stringLength + pSVar9._stringLength,pSVar3);
				return pSVar5;
			}
			if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
				bVar7 = true;
			}
			else {
				bVar7 = false;
			}
			if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
				pSVar5 = pSVar6;
				if (bVar7) {
					pSVar5 = string.Empty;
				}
			}
			else if (!bVar7) {
				iVar1 = pSVar6._stringLength;
				pSVar9 = func_0x026167fc(pSVar5._stringLength + iVar1);
				FUN_049b0c54(pSVar9,0,pSVar6);
				FUN_049b0c54(pSVar9,iVar1,pSVar5);
				pSVar5 = pSVar9;
			}
			return pSVar5;
		}
		LAB_026eee70:
		ThrowNullReferenceException(uVar4,auVar10._8_8_);
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class StationIdleDisplay : MonoBehaviour // TypeDefIndex: 343
{
	// Fields
	public const float ShowSeconds = 3.4;
	public const float FadeSeconds = 0.9;
	public const float OldStartsGoingAt = 0.35;
	public const float EmitSeconds = 0.9;
	public const float RetractSeconds = 0.42;
	public const float IdleBeamAlpha = 0.32;
	public const float TurnDegPerSec = 24;
	public const float Margin = 0.04;
	public const float MaxRadius = 0.34;
	public const float MaxHeight = 0.26;
	[CompilerGenerated]
	private StationIdleDisplay.State <Now>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <Swaps>k__BackingField; // 0x24
	[CompilerGenerated]
	private int <Emits>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <Retracts>k__BackingField; // 0x2C
	[CompilerGenerated]
	private float <ClearRadius>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <ClearUp>k__BackingField; // 0x34
	[CompilerGenerated]
	private float <ClearDown>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Formed>k__BackingField; // 0x3C
	[CompilerGenerated]
	private static StationIdleDisplay <Instance>k__BackingField; // 0x0
	private readonly List<StationIdleDisplay.GunCopy> guns; // 0x40
	private AttachmentStation station; // 0x48
	private StationProjector projector; // 0x50
	private Transform root; // 0x58
	private Transform spin; // 0x60
	private Vector3 showPos; // 0x68
	private Vector3 emitPos; // 0x74
	private StationIdleDisplay.Combo cur; // 0x80
	private StationIdleDisplay.Combo incoming; // 0x88
	private float stateT; // 0x90
	private float sinceSwap; // 0x94
	private float yaw; // 0x98
	private float fadeT; // 0x9C
	private AudioSource src; // 0xA0
	private AudioClip emitClip; // 0xA8
	private AudioClip retractClip; // 0xB0
	private MaterialPropertyBlock mpb; // 0xB8
	private Random rnd; // 0xC0
	private static readonly int AlphaId; // 0x8
	private static readonly int LocalId; // 0xC
	private static readonly int BuildId; // 0x10
	[TupleElementNames(new[] { "key", "radius", "height" })]
	public readonly List<ValueTuple<string, float, float>> Log; // 0xC8
	public const float TextLift = 0.34;
	private Transform textT; // 0xD0
	private Renderer textR; // 0xD8
	private MaterialPropertyBlock textMpb; // 0xE0
	private float textHalfLocal; // 0xE8
	[CompilerGenerated]
	private float <TextAlpha>k__BackingField; // 0xEC
	[CompilerGenerated]
	private Vector4 <TextLocal>k__BackingField; // 0xF0

	// Properties
	public StationIdleDisplay.State Now { get; set; }
	public string Showing { get; }
	public int Swaps { get; set; }
	public int Emits { get; set; }
	public int Retracts { get; set; }
	public float StateT { get; }
	public Transform Root { get; }
	public float ClearRadius { get; set; }
	public float ClearUp { get; set; }
	public float ClearDown { get; set; }
	public bool Crossfading { get; }
	public float Formed { get; set; }
	public static StationIdleDisplay Instance { get; set; }
	public Renderer TextRenderer { get; }
	public float TextAlpha { get; set; }
	public Vector4 TextLocal { get; set; }
	private float TextHalf { get; }

	// Methods

	[CompilerGenerated]
	public StationIdleDisplay.State get_Now()
	{
		return this._Now_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Now(StationIdleDisplay.State value)
	{
		this._Now_k__BackingField = value;
		return;
	}

	public string get_Showing()
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		bool bVar7;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar8;
		System_String_o *pSVar9;

		pWVar3 = this.cur;
		if (pWVar3 == null) {
			return "";
		}
		pWVar8 = pWVar3.gun;
		if (pWVar8 != null) {
			if (pWVar8.spec == null) {
				if (pWVar8.prefab == null) goto LAB_026eee70;
				pSVar9 = UnityEngine_Object.get_name(pWVar8.prefab);
			}
			else {
				pSVar9 = pWVar8.spec.display;
			}
			pSVar4 = System_UInt16.ToString((short)pWVar3 + 0x18);
			pSVar2 = " ";
			pSVar6 = " ";
			pSVar5 = pSVar4;
			if (((((pSVar9 != null) && (pSVar9._stringLength != 0)) && (pSVar6 = pSVar9, " " != null)) && ((" "._stringLength != 0 && (pSVar5 = " ", pSVar4 != null)))) && (pSVar4._stringLength != 0)) {
				pSVar5 =  func_0x026167fc(" "._stringLength + pSVar9._stringLength + pSVar4._stringLength);
				FUN_049b0c54(pSVar5,0,pSVar9);
				FUN_049b0c54(pSVar5,pSVar9._stringLength,pSVar2);
				FUN_049b0c54(pSVar5,pSVar2._stringLength + pSVar9._stringLength,pSVar4);
				return pSVar5;
			}
			if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
				bVar7 = true;
			}
			else {
				bVar7 = false;
			}
			if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
				pSVar5 = pSVar6;
				if (bVar7) {
					pSVar5 = string.Empty;
				}
			}
			else if (!bVar7) {
				iVar1 = pSVar6._stringLength;
				pSVar9 = func_0x026167fc(pSVar5._stringLength + iVar1);
				FUN_049b0c54(pSVar9,0,pSVar6);
				FUN_049b0c54(pSVar9,iVar1,pSVar5);
				pSVar5 = pSVar9;
			}
			return pSVar5;
		}
		LAB_026eee70:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_Swaps()
	{
		return this._Swaps_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Swaps(int value)
	{
		this._Swaps_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Emits()
	{
		return this._Emits_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Emits(int value)
	{
		this._Emits_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Retracts()
	{
		return this._Retracts_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Retracts(int value)
	{
		this._Retracts_k__BackingField = value;
		return;
	}

	public float get_StateT()
	{
		return this.stateT;
	}

	public Transform get_Root()
	{
		return this.root;
	}

	[CompilerGenerated]
	public float get_ClearRadius()
	{
		return this._ClearRadius_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ClearRadius(float value)
	{
		this._ClearRadius_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ClearUp()
	{
		return this._ClearUp_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ClearUp(float value)
	{
		this._ClearUp_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ClearDown()
	{
		return this._ClearDown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ClearDown(float value)
	{
		this._ClearDown_k__BackingField = value;
		return;
	}

	public bool get_Crossfading()
	{
		return this.incoming != 0x0;
	}

	[CompilerGenerated]
	public float get_Formed()
	{
		return this._Formed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Formed(float value)
	{
		this._Formed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static StationIdleDisplay get_Instance()
	{
		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_StationIdleDisplay._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(StationIdleDisplay value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_StationIdleDisplay_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationIdleDisplay_TypeInfo,method);
		}
		Wardraft_CargoPlane_StationIdleDisplay._Instance_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_StationIdleDisplay_TypeInfo.static_fields;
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

	public void Init(AttachmentStation st, Transform showAt, StationProjector proj, Material holo)
	{
		byte key;
		ushort uVar1;
		Wardraft_Weapons_Attachments_GunSpec_o *__this_00;
		bool bVar2;
		int layer;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		longlong lVar3;
		System_Random_o *__this_02;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *x;
		System_Collections_Generic_IEnumerable_ValueTuple_GameObject__GameObject__GunSpec___o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *__this_03;
		System_String_o *pSVar10;
		UnityEngine_Object_o *x_00;
		UnityEngine_Transform_o *copyRoot;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar11;
		System_Object_array *pSVar12;
		UnityEngine_Renderer_array *pUVar13;
		System_Collections_Generic_List_StationIdleDisplay_GunCopy__o *__this_04;
		UnityEngine_AudioSource_o *pUVar14;
		UnityEngine_AudioClip_o *pUVar15;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar16;
		Il2CppObject *pIVar17;
		undefined8 uVar18;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar19;
		uint uVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		System_Collections_Generic_IEnumerable_ValueTuple_GameObject__GameObject__GunSpec___c *pSVar22;
		long lVar23;
		ulong uVar24;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_array *pWVar25;
		ulong uVar26;
		int *piVar27;
		UnityEngine_Object_o *pUVar28;
		UnityEngine_Transform_o **ppUVar29;
		UnityEngine_Renderer_array **ppUVar30;
		UnityEngine_Renderer_o *__this_05;
		UnityEngine_AudioSource_o **ppUVar31;
		uint uVar32;
		UnityEngine_Transform_o *pUVar33;
		UnityEngine_GameObject_o **ppUVar34;
		UnityEngine_Object_c *x_01;
		UnityEngine_GameObject_o **ppUVar35;
		int iVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Object_o *pUStack_b0;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		int iStack_9c;
		UnityEngine_Bounds_o UStack_98;
		System_DateTime_o SStack_78;

		SStack_78._dateData = 0;
		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_StationIdleDisplay._Instance_k__BackingField = this;
		func_0x026009b8(Wardraft_CargoPlane_StationIdleDisplay_TypeInfo.static_fields,this);
		this.station = st;
		func_0x026009b8();
		this.projector = proj;
		func_0x026009b8(&this.projector,proj);
		__this_01 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_01);
		this.mpb = __this_01;
		func_0x026009b8(&this.mpb,__this_01);
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_78 = System_DateTime.get_UtcNow();
		lVar3 = System_DateTime.get_Ticks(&SStack_78);
		__this_02 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_02,(uint)lVar3 & 0x7fffffff);
		this.rnd = __this_02;
		func_0x026009b8(&this.rnd,__this_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(showAt,null);
		if (bVar2) {
			if (showAt == null) goto LAB_026de15c;
			UVar43 = UnityEngine_Transform.get_position(showAt);
			fVar42 = UVar43.z;
			fVar38 = UVar43.y;
			fVar37 = UVar43.x;
		}
		else {
			if ((st == null) || (pUVar5 = UnityEngine_Component.get_transform(st), pUVar5 == null)) goto LAB_026de15c;
			UVar43 = UnityEngine_Transform.get_position(pUVar5);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar37 = UVar43.x + (pUVar21.upVector).x * 1.2;
			fVar38 = UVar43.y + (pUVar21.upVector).y * 1.2;
			fVar42 = UVar43.z + (pUVar21.upVector).z * 1.2;
		}
		(this.showPos).x = fVar37;
		(this.showPos).y = fVar38;
		(this.showPos).z = fVar42;
		pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar40 = (pUVar21.downVector).x;
		uVar41 = (pUVar21.downVector).y;
		fVar39 = (pUVar21.downVector).z;
		(this.emitPos).x = fVar37 + (float)uVar40 * 0.35;
		(this.emitPos).y = fVar38 + (float)uVar41 * 0.35;
		(this.emitPos).z = fVar42 + fVar39 * 0.35;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(proj,null);
		if (bVar2) {
			if (proj == null) goto LAB_026de15c;
			pUVar28 = proj.cone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar28,null);
			if (bVar2) {
				if (proj.cone == null) goto LAB_026de15c;
				UnityEngine_Renderer.get_bounds(&UStack_98,proj.cone);
				(this.emitPos).x = UStack_98.m_Center.x;
				(this.emitPos).y = UStack_98.m_Center.y - UStack_98.m_Extents.y;
				(this.emitPos).z = UStack_98.m_Center.z;
			}
		}
		pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar4,"IdleDisplay");
		if (pUVar4 == null) goto LAB_026de15c;
		pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
		ppUVar29 = &this.root;
		*ppUVar29 = pUVar5;
		func_0x026009b8(ppUVar29,pUVar5);
		if (st == null) goto LAB_026de15c;
		pUVar33 = *ppUVar29;
		pUVar5 = UnityEngine_Component.get_transform(st);
		if (pUVar33 == null) goto LAB_026de15c;
		UnityEngine_Transform.SetParent(pUVar33,pUVar5,true);
		if (*ppUVar29 == null) goto LAB_026de15c;
		UnityEngine_Transform.set_position(*ppUVar29,this.showPos);
		pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar4,"Spin");
		if (pUVar4 == null) goto LAB_026de15c;
		pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
		ppUVar29 = &this.spin;
		*ppUVar29 = pUVar5;
		func_0x026009b8(ppUVar29,pUVar5);
		if (*ppUVar29 == null) goto LAB_026de15c;
		pMVar19 = 0x0;
		UnityEngine_Transform.SetParent(*ppUVar29,this.root,false);
		Wardraft_CargoPlane_StationIdleDisplay.MeasureClearance(this,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(showAt,null);
		if (bVar2) {
			if (showAt == null) goto LAB_026de15c;
			pUVar4 = UnityEngine_Component.get_gameObject(showAt);
		}
		else {
			pUVar4 = UnityEngine_Component.get_gameObject(this);
		}
		if (pUVar4 == null) goto LAB_026de15c;
		layer = UnityEngine_GameObject.get_layer(pUVar4);
		Wardraft_CargoPlane_StationIdleDisplay.MakeText(this,st,layer,pMVar19);
		x = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		pUStack_b0 = holo;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(holo,null);
			if (bVar2) {
				if (x == null) goto LAB_026de15c;
				pUStack_b0 = x.hologram;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUStack_b0,null);
		if (bVar2) {
			pSVar6 = Wardraft_CargoPlane_AttachmentStation.IdleGuns(st,method_01);
			if (pSVar6 != null) {
				pSVar22 = pSVar6.klass;
				uVar1._0_1_ = (pSVar22._2).rank;
				uVar1._1_1_ = (pSVar22._2).minimumAlignment;
				uVar26 = (ulong)uVar1;
				if (uVar26 != 0) {
					piVar27 = &((pSVar22._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType ==  System_Collections_Generic_IEnumerable<ValueTuple<GameObject,_GameObject,_GunSpec>>_TypeInfo) {
							pVVar7 = pSVar22.vtable + *piVar27;
							goto LAB_026dd584;
						}
						uVar26 = uVar26 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar26 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar6, System_Collections_Generic_IEnumerable<ValueTuple<GameObject,_GameObject,_GunSpec>>_TypeInfo,0);
		LAB_026dd584:
				plVar8 = (long *)(*pVVar7.methodPtr)(pSVar6,pVVar7.method);
				do {
					lVar23 = *plVar8;
					uVar26 = (ulong)*(ushort *)(lVar23 + 0x12e);
					if (uVar26 != 0) {
						piVar27 = (int *)(*(long *)(lVar23 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar27 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar9 = (undefined8 *)(lVar23 + (long)*piVar27 * 0x10 + 0x138);
								goto LAB_026dd600;
							}
							uVar26 = uVar26 - 1;
							piVar27 = piVar27 + 4;
						} while (uVar26 != 0);
					}
					puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_026dd600:
					uVar26 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					if ((uVar26 & 1) == 0) {
						if (plVar8 == (long *)0x0) goto LAB_026ddd14;
						lVar23 = *plVar8;
						uVar26 = (ulong)*(ushort *)(lVar23 + 0x12e);
						if (uVar26 == 0) goto LAB_026ddce0;
						piVar27 = (int *)(*(long *)(lVar23 + 0xb0) + 8);
						goto LAB_026ddcc8;
					}
					lVar23 = *plVar8;
					uVar26 = (ulong)*(ushort *)(lVar23 + 0x12e);
					if (uVar26 != 0) {
						piVar27 = (int *)(*(long *)(lVar23 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_ValueTuple_GameObject__GameObject__GunSpec___c **)(piVar27 + -2) == System_Collections_Generic_IEnumerator<ValueTuple<GameObject,_GameObject,_GunSpec>>_TypeInfo) {
								puVar9 = (undefined8 *)(lVar23 + (long)*piVar27 * 0x10 + 0x138);
								goto LAB_026dd65c;
							}
							uVar26 = uVar26 - 1;
							piVar27 = piVar27 + 4;
						} while (uVar26 != 0);
					}
					puVar9 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<ValueTuple<GameObject,_GameObject,_GunSpec>>_TypeInfo,0);
		LAB_026dd65c:
					(*(code *)*puVar9)(&UStack_98,plVar8,puVar9[1]);
					uVar18 = UStack_98.m_Center._0_8_;
					pUVar28 = CONCAT44(UStack_98.m_Extents.x,UStack_98.m_Center.z);
					__this_00 =  CONCAT44(UStack_98.m_Extents.z,UStack_98.m_Extents.y);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(uVar18,null);
					if (!bVar2) {
						__this_03 =  func_0x02600c80(Wardraft_CargoPlane_StationIdleDisplay_GunCopy_TypeInfo);
						Wardraft_CargoPlane_StationIdleDisplay_GunCopy.ctor(__this_03);
						__this_03.prefab = uVar18;
						func_0x026009b8(&__this_03.prefab,uVar18);
						__this_03.mag = pUVar28;
						func_0x026009b8(&__this_03.mag,pUVar28);
						__this_03.spec = __this_00;
						func_0x026009b8();
						pSVar10 = UnityEngine_Object.get_name(uVar18);
						pSVar10 = System_String.Concat("Idle_",pSVar10);
						pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar4,pSVar10);
						pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
						pUVar4 = UnityEngine_Component.get_gameObject(pUVar5);
						ppUVar35 = &__this_03.root;
						*ppUVar35 = pUVar4;
						func_0x026009b8(ppUVar35);
						pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar35);
						UnityEngine_Transform.SetParent(pUVar5,*ppUVar29,false);
						pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar35);
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar4 = Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(uVar18,pUVar5, pUStack_b0);
						ppUVar34 = &__this_03.copy;
						*ppUVar34 = pUVar4;
						func_0x026009b8(ppUVar34);
						x_00 =  UnityEngine_GameObject.GetComponent<object>(uVar18, Method_UnityEngine_GameObject_GetComponent<Gun>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar28,null);
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
							if (bVar2) {
								x_01 = x_00[2].klass;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
								if (bVar2) {
									pUVar33 = ((x_00[2].klass)._1).byval_arg.data;
									pUVar5 = UnityEngine_GameObject.get_transform(uVar18);
									copyRoot = UnityEngine_GameObject.get_transform(*ppUVar34);
									if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar5 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(pUVar33,pUVar5,copyRoot);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
									if (bVar2) {
										if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(pUVar28,pUVar5, pUStack_b0);
									}
								}
							}
						}
						if (__this_00 != null) {
							iVar36 = 0;
							do {
								pWVar11 = Wardraft_Weapons_Attachments_GunSpec.Options(__this_00,(byte)iVar36);
								if (0 < (int)pWVar11.Length) {
									uVar26 = 0;
									uVar24 = pWVar11.Length & 0xffffffff;
									do {
										key = pWVar11[uVar26];
										bVar2 = System_Collections_Generic_Dictionary<ByteEnum,_object>.ContainsKey( __this_03.parts,key,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_ContainsKey__);
										if (!bVar2) {
											pUVar4 = *ppUVar34;
											if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pUVar28 =  Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(uVar18,pUVar4,(byte)iVar36,key, pUStack_b0);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Equality(pUVar28,null);
											if (!bVar2) {
												UnityEngine_GameObject.SetActive(pUVar28,false);
												System_Collections_Generic_Dictionary<ByteEnum,_object>.set_Item( __this_03.parts,key,pUVar28,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_set_Item__);
											}
										}
										uVar20 = (uint)pWVar11.Length;
										uVar24 = (ulong)uVar20;
										uVar26 = uVar26 + 1;
									} while ((long)uVar26 < (long)(int)uVar20);
								}
								iVar36 = iVar36 + 1;
							} while (iVar36 != 5);
						}
						pSVar12 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar35,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
						if (0 < (int)pSVar12.Length) {
							uVar26 = 0;
							uVar24 = pSVar12.Length & 0xffffffff;
							do {
								pUVar28 = pSVar12[uVar26];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pUVar28);
								uVar20 = (uint)pSVar12.Length;
								uVar24 = (ulong)uVar20;
								uVar26 = uVar26 + 1;
							} while ((long)uVar26 < (long)(int)uVar20);
						}
						pSVar12 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar35,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
						uVar20 = (uint)pSVar12.Length;
						if (0 < (int)uVar20) {
							uVar32 = 0;
							do {
								pUVar4 = UnityEngine_Component.get_gameObject(pSVar12[(int)uVar32]);
								UnityEngine_GameObject.set_layer(pUVar4,layer);
								uVar20 = (uint)pSVar12.Length;
								uVar32 = uVar32 + 1;
							} while ((int)uVar32 < (int)uVar20);
						}
						pUVar13 =  UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar35,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
						ppUVar30 = &__this_03.rs;
						*ppUVar30 = pUVar13;
						func_0x026009b8(ppUVar30);
						pUVar13 = *ppUVar30;
						uVar20 = (uint)pUVar13.Length;
						if (0 < (int)uVar20) {
							uVar32 = 0;
							do {
								__this_05 = pUVar13[(int)uVar32];
								UnityEngine_Renderer.set_shadowCastingMode(__this_05,0);
								UnityEngine_Renderer.set_receiveShadows(__this_05,false);
								UnityEngine_Renderer.set_lightProbeUsage(__this_05,0);
								UnityEngine_Renderer.set_reflectionProbeUsage(__this_05,0);
								uVar20 = (uint)pUVar13.Length;
								uVar32 = uVar32 + 1;
							} while ((int)uVar32 < (int)uVar20);
						}
						UnityEngine_GameObject.SetActive(*ppUVar35,false);
						pMVar19 = Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_Add__;
						__this_04 = this.guns;
						pWVar25 = __this_04._items;
						__this_04._version = __this_04._version + 1;
						uVar20 = __this_04._size;
						if (uVar20 < (uint)pWVar25.Length) {
							__this_04._size = uVar20 + 1;
							pWVar25[(int)uVar20] = __this_03;
							func_0x026009b8(pWVar25.m_Items + (int)uVar20,__this_03);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_04, __this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
						}
					}
				} while( true );
			}
			goto LAB_026de15c;
		}
		goto LAB_026ddd14;
		while( true ) {
			uVar26 = uVar26 - 1;
			piVar27 = piVar27 + 4;
			if (uVar26 == 0) break;
		LAB_026ddcc8:
			if (*(System_IDisposable_c **)(piVar27 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar23 + (long)*piVar27 * 0x10 + 0x138);
				goto LAB_026ddd04;
			}
		}
		LAB_026ddce0:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_026ddd04:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_026ddd14:
		pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar4,"IdleDisplaySfx");
		if (pUVar4 != null) {
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
			pUVar33 = UnityEngine_Component.get_transform(st);
			if (pUVar5 != null) {
				UnityEngine_Transform.SetParent(pUVar5,pUVar33,false);
				pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
				if (pUVar5 != null) {
					UnityEngine_Transform.set_position(pUVar5,this.showPos);
					pUVar14 =  UnityEngine_GameObject.AddComponent<object>(pUVar4, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					ppUVar31 = &this.src;
					*ppUVar31 = pUVar14;
					func_0x026009b8(ppUVar31,pUVar14);
					if (*ppUVar31 != null) {
						UnityEngine_AudioSource.set_playOnAwake(*ppUVar31,false);
						if (*ppUVar31 != null) {
							UnityEngine_AudioSource.set_spatialBlend(*ppUVar31,1.0);
							if (*ppUVar31 != null) {
								UnityEngine_AudioSource.set_dopplerLevel(*ppUVar31,0.0);
								if (*ppUVar31 != null) {
									UnityEngine_AudioSource.set_rolloffMode(*ppUVar31,0);
									if (*ppUVar31 != null) {
										UnityEngine_AudioSource.set_minDistance(*ppUVar31,0.8);
										if (*ppUVar31 != null) {
											UnityEngine_AudioSource.set_maxDistance(*ppUVar31,10.0);
											pUVar14 = *ppUVar31;
											if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar19 = 0x0;
											Wardraft_Audio_AudioMix.Route(pUVar14,2);
											pUVar15 =  UnityEngine_Resources.Load<object>("Station/holo_emit",  Method_UnityEngine_Resources_Load<AudioClip>__);
											this.emitClip = pUVar15;
											func_0x026009b8();
											pUVar15 =  UnityEngine_Resources.Load<object>("Station/holo_retract",  Method_UnityEngine_Resources_Load<AudioClip>__);
											this.retractClip = pUVar15;
											func_0x026009b8(&this.retractClip,pUVar15);
											if (this.guns != null) {
												if (this.guns._size < 1) {
													pWVar16 = 0x0;
												}
												else {
													pWVar16 = Wardraft_CargoPlane_StationIdleDisplay.NextCombo(this,0x0,pMVar19);
												}
												this.cur = pWVar16;
												func_0x026009b8(&this.cur);
												pSVar12 = func_0x02600adc(object___TypeInfo,5);
												if (this.guns != null) {
													iStack_9c = this.guns._size;
													pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_9c);
													if (pSVar12 != null) {
														if ((pIVar17 != null) && (lVar23 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar23 == 0)) {
		LAB_026de1a4:
															uVar18 = func_0x02600cac();
															FUN_02600b5c(uVar18,0);
														}
														if ((int)pSVar12.Length != 0) {
															pSVar12[0] = pIVar17;
															func_0x026009b8(pSVar12.m_Items,pIVar17);
															fStack_a0 = this._ClearRadius_k__BackingField;
															pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_a0);
															if ((pIVar17 != null) && (lVar23 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_026de1a4;
															if (1 < (uint)pSVar12.Length) {
																pSVar12[1] = pIVar17;
																func_0x026009b8(pSVar12.m_Items + 1,pIVar17);
																fStack_a4 = this._ClearUp_k__BackingField;
																pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_a4);
																if ((pIVar17 != null) && (lVar23 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_026de1a4;
																if (2 < (uint)pSVar12.Length) {
																	pSVar12[2] = pIVar17;
																	func_0x026009b8(pSVar12.m_Items + 2,pIVar17);
																	fStack_a8 = this._ClearDown_k__BackingField;
																	pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_a8);
																	if ((pIVar17 != null) && (lVar23 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_026de1a4;
																	if (3 < (uint)pSVar12.Length) {
																		pSVar12[3] = pIVar17;
																		func_0x026009b8(pSVar12.m_Items + 3,pIVar17);
																		UStack_98.m_Center.z = (this.showPos).z;
																		UStack_98.m_Center._0_8_ = *(undefined8 *)&this.showPos;
																		pIVar17 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&UStack_98);
																		if ((pIVar17 != null) && (lVar23 = func_0x02600b70(pIVar17,(((pSVar12.obj).klass)._1). element_class), lVar23 == 0)) goto LAB_026de1a4;
																		if (4 < (uint)pSVar12.Length) {
																			pSVar12[4] = pIVar17;
																			func_0x026009b8(pSVar12.m_Items + 4,pIVar17);
																			pMVar19 = 0x0;
																			pSVar10 = System_String.Format("[Station] idle display: {0} guns with random attachment sets, clear radius {1:F2} m, up {2:F2}, down {3:F2}, display {4}",pSVar12);
																			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																			}
																			UnityEngine_Debug.Log(pSVar10);
																			Wardraft_CargoPlane_StationIdleDisplay.Emit(this,false,pMVar19);
																			return;
																		}
																	}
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
						}
					}
				}
			}
		}
		LAB_026de15c:
		ThrowNullReferenceException();
	}

	private void MeasureClearance()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		long lVar3;
		uint uVar4;
		ulong uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		int iVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		fVar17 = 0.38;
		iVar7 = 0;
		while( true ) {
			auVar1._4_8_ = 0;
			auVar1._0_4_ = (float)iVar7 * 22.5 * 0.017453292;
			rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
			UVar18 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			lVar3 = func_0x02600adc(float___TypeInfo,3);
			uVar4 = (uint)*(ulong *)(lVar3 + 0x18);
			if ((uVar4 == 0) || (*(undefined4 *)(lVar3 + 0x20) = 0xbdf5c28f, uVar4 < 3)) break;
			*(undefined4 *)(lVar3 + 0x28) = 0x3df5c28f;
			if (0 < (int)uVar4) {
				uVar8 = 0;
				uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
				do {
					if (uVar5 <= uVar8) goto LAB_026ebc80;
					fVar9 = *(float *)(lVar3 + 0x20 + uVar8 * 4);
					uVar11 = (this.showPos).x;
					uVar12 = (this.showPos).y;
					fVar15 = (this.showPos).z;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar13 = (pUVar6.upVector).x;
					uVar14 = (pUVar6.upVector).y;
					fVar16 = (pUVar6.upVector).z;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar19.x = (float)uVar11 + (float)uVar13 * fVar9;
					UVar19.z = fVar15 + fVar9 * fVar16;
					UVar19.y = (float)uVar12 + (float)uVar14 * fVar9;
					bVar2 = UnityEngine_Physics.Raycast(UVar19,UVar18,&UStack_130,2.0,-0x7901,1);
					if ((bVar2) && (fVar9 = UnityEngine_RaycastHit.get_distance(&UStack_130), fVar9 <= fVar17)) {
						fVar17 = fVar9;
					}
					uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)*(uint *)(lVar3 + 0x18));
			}
			iVar7 = iVar7 + 1;
			if (iVar7 == 0x10) {
				fVar15 = (this.emitPos).y;
				fVar9 = (this.showPos).y;
				UVar18 = this.showPos;
				UVar19 = UnityEngine_Vector3.upVector;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Physics.Raycast(UVar18,UVar19,&UStack_d0,2.0,-0x7901,1);
				if (bVar2) {
					fVar16 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
					if (0.6 < fVar16) {
						fVar16 = 0.6;
					}
					fVar16 = fVar16 + -0.04;
				}
				else {
					fVar16 = 0.56;
				}
				UVar18 = this.showPos;
				fVar10 = 0.05;
				fVar9 = fVar9 - fVar15;
				UVar19 = UnityEngine_Vector3.downVector;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (fVar9 <= 0.05) {
					fVar9 = fVar10;
				}
				bVar2 = UnityEngine_Physics.Raycast(UVar18,UVar19,&UStack_100,2.0,-0x7901,1);
				if ((bVar2) && (fVar15 = UnityEngine_RaycastHit.get_distance(&UStack_100), fVar15 <= fVar9)) {
					fVar9 = fVar15;
				}
				if (fVar16 <= 0.05) {
					fVar16 = fVar10;
				}
				fVar15 = fVar9 + -0.04;
				if (fVar9 + -0.04 <= 0.05) {
					fVar15 = fVar10;
				}
				this._ClearRadius_k__BackingField = fVar17 + -0.04;
				this._ClearUp_k__BackingField = fVar16;
				this._ClearDown_k__BackingField = fVar15;
				return;
			}
		}
		LAB_026ebc80:
		ThrowIndexOutOfRangeException();
	}

	private StationIdleDisplay.Combo NextCombo(StationIdleDisplay.Combo not)
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Weapons_Attachments_Loadout_o WVar3;
		int index;
		uint uVar4;
		int iVar5;
		System_Random_o *pSVar6;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar7;
		Wardraft_Weapons_Attachments_GunSpec_o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar8;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *__this_01;
		System_Collections_Generic_List_StationIdleDisplay_GunCopy__o *__this_02;
		double dVar9;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_58 [4];

		aWStack_58[0].code = 0;
		if (this.guns != null) {
			System_Collections_Generic_List<object>.get_Item(this.guns,0,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_get_Item__);
			__this_02 = this.guns;
			iVar5 = 7;
			while( true ) {
				if ((__this_02 == null) || (pSVar6 = this.rnd, pSVar6 == null)) goto LAB_026ec4a0;
				index = (*(pSVar6.klass.vtable)._7_Next.methodPtr) (pSVar6,__this_02._size,(pSVar6.klass.vtable)._7_Next.method);
				pWVar7 =  System_Collections_Generic_List<object>.get_Item(__this_02,index,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_get_Item__);
				if ((not == null) || (pWVar7 != not.gun)) break;
				__this_02 = this.guns;
				if (__this_02 == null) goto LAB_026ec4a0;
				if ((__this_02._size < 2) || (bVar2 = iVar5 == 0, iVar5 = iVar5 + -1, bVar2)) break;
			}
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_58[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if (pWVar7 != null) {
				__this_00 = pWVar7.spec;
				if (__this_00 != null) {
					bVar2 = false;
					iVar5 = 0;
					do {
						if (bVar2) goto LAB_026ec4a0;
						pWVar8 = Wardraft_Weapons_Attachments_GunSpec.Options(__this_00,(byte)iVar5);
						if (pWVar8 == null) goto LAB_026ec4a0;
						if (pWVar8.Length != 0) {
							pSVar6 = this.rnd;
							if (pSVar6 == null) goto LAB_026ec4a0;
							dVar9 = (double)(*(pSVar6.klass.vtable)._8_NextDouble.methodPtr) (pSVar6,(pSVar6.klass.vtable)._8_NextDouble.method);
							if (dVar9 <= 0.75) {
								pSVar6 = this.rnd;
								if (pSVar6 == null) goto LAB_026ec4a0;
								uVar4 = (*(pSVar6.klass.vtable)._7_Next.methodPtr) (pSVar6,(int)pWVar8.Length, (pSVar6.klass.vtable)._7_Next.method);
								if ((uint)pWVar8.Length <= uVar4) goto LAB_026ec4a4;
								if (pWVar7.parts == null) goto LAB_026ec4a0;
								bVar1 = pWVar8[(int)uVar4];
								bVar2 = System_Collections_Generic_Dictionary<ByteEnum,_object>.ContainsKey( pWVar7.parts,bVar1,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_ContainsKey__);
								if (bVar2) {
									if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									aWStack_58[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_58,(byte)iVar5,bVar1);
								}
							}
						}
						__this_00 = pWVar7.spec;
						iVar5 = iVar5 + 1;
						bVar2 = __this_00 == 0x0;
					} while (iVar5 != 5);
					if (__this_00 == null) goto LAB_026ec4a0;
					WVar3 = Wardraft_Weapons_Attachments_GunSpec.Clean(__this_00,aWStack_58[0]);
					aWStack_58[0] = WVar3;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
					}
					if ((Wardraft_Weapons_Attachments_Loadout.Bare).code == WVar3.code)
					{
						if (pWVar7.parts == null) goto LAB_026ec4a0;
						iVar5 = System_Collections_Generic_Dictionary<ByteEnum,_object>.get_Count(pWVar7.parts,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_get_Count__);
						if (0 < iVar5) {
							iVar5 = 0;
							do {
								WVar3.code = aWStack_58[0].code;
								if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (WVar3.code != (Wardraft_Weapons_Attachments_Loadout.Bare).code) break;
								if (pWVar7.spec == null) goto LAB_026ec4a0;
								pWVar8 = Wardraft_Weapons_Attachments_GunSpec.Options(pWVar7.spec,(byte)iVar5);
								if (pWVar8 == null) goto LAB_026ec4a0;
								if (pWVar8.Length != 0) {
									if ((int)pWVar8.Length == 0) goto LAB_026ec4a4;
									if (pWVar7.parts == null) goto LAB_026ec4a0;
									bVar2 = System_Collections_Generic_Dictionary<ByteEnum,_object>.ContainsKey( pWVar7.parts,pWVar8[0],  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_ContainsKey__);
									if (bVar2) {
										pSVar6 = this.rnd;
										if (pSVar6 == null) goto LAB_026ec4a0;
										uVar4 = (*(pSVar6.klass.vtable)._7_Next.methodPtr) (pSVar6,(int)pWVar8.Length, (pSVar6.klass.vtable)._7_Next.method);
										if ((uint)pWVar8.Length <= uVar4) {
		LAB_026ec4a4:
											ThrowIndexOutOfRangeException();
										}
										bVar1 = pWVar8[(int)uVar4];
										if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										aWStack_58[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_58,(byte)iVar5,bVar1);
									}
								}
								iVar5 = iVar5 + 1;
							} while (iVar5 != 5);
							if (pWVar7.spec == null) goto LAB_026ec4a0;
							aWStack_58[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(pWVar7.spec,aWStack_58[0]);
						}
					}
				}
				__this_01 =  func_0x02600c80(Wardraft_CargoPlane_StationIdleDisplay_Combo_TypeInfo);
				Wardraft_CargoPlane_StationIdleDisplay_Combo.ctor(__this_01);
				if (__this_01 != null) {
					__this_01.gun = pWVar7;
					func_0x026009b8(&__this_01.gun,pWVar7);
					(__this_01.l).code = aWStack_58[0].code;
					return __this_01;
				}
			}
		}
		LAB_026ec4a0:
		ThrowNullReferenceException();
	}

	private void Dress(StationIdleDisplay.Combo c)
	{
		Wardraft_Weapons_Attachments_Loadout_o l;
		System_ValueTuple_object__float__float__o item;
		MethodInfo *pMVar1;
		undefined8 uVar2;
		undefined4 uVar3;
		bool bVar4;
		bool bVar5;
		byte key;
		bool bVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *item1;
		ulong uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		System_ValueTuple_string__float__float__array *pSVar10;
		int iVar11;
		Wardraft_Weapons_Attachments_GunSpec_o *spec;
		System_Collections_Generic_List_ValueTuple_string__float__float___o *pSVar12;
		UnityEngine_Object_o *x_01;
		UnityEngine_GameObject_o *pUVar13;
		uint uVar14;
		UnityEngine_Renderer_array *pUVar15;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar23;
		ulong uVar22;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o value;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		undefined1 auStack_100 [20];
		float fStack_ec;
		UnityEngine_GameObject_o *pUStack_e8;
		int iStack_e0;
		undefined4 uStack_dc;
		UnityEngine_GameObject_o *pUStack_d8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;

		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		pUStack_d8 = 0x0;
		if (((c != null) && (pWVar16 = c.gun, pWVar16 != null)) && (pWVar16.root != null)) {
			UnityEngine_GameObject.SetActive(pWVar16.root,true);
			pUVar13 = pWVar16.copy;
			spec = pWVar16.spec;
			l.code = (c.l).code;
			if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar13,spec,l);
			if (pWVar16.parts != null) {
				System_Collections_Generic_Dictionary<ByteEnum,_object>.GetEnumerator(auStack_100, pWVar16.parts,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_GetEnumerator__);
				SStack_d0._index = auStack_100._12_4_;
				SStack_d0._version = auStack_100._8_4_;
				SStack_d0._current.key = CONCAT44(fStack_ec,auStack_100._16_4_);
				SStack_d0._dictionary = auStack_100._0_8_;
				SStack_d0._current.value = pUStack_e8;
				SStack_d0._getEnumeratorRetType = iStack_e0;
				SStack_d0._36_4_ = uStack_dc;
				while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<ByteEnum,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<AttachmentId,_GameObject>_MoveNext__), bVar5) {
					if (SStack_d0._current.value == null)
					{
						ThrowNullReferenceException();
					}
					UnityEngine_GameObject.SetActive(SStack_d0._current.value,false);
				}
				System_Collections_Generic_Dictionary_Enumerator<ByteEnum,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<AttachmentId,_GameObject>_Dispose__);
				iVar11 = 0;
				do {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					key = Wardraft_Weapons_Attachments_Loadout.Get(&c.l,(byte)iVar11);
					if (key != 0) {
						if (pWVar16.parts == null) goto LAB_026ed020;
						bVar5 = System_Collections_Generic_Dictionary<ByteEnum,_object>.TryGetValue(pWVar16.parts,key,(Il2CppObject **)&pUStack_d8,  Method_System_Collections_Generic_Dictionary<AttachmentId,_GameObject>_TryGetValue__);
						if (bVar5) {
							if (pUStack_d8 == null) goto LAB_026ed020;
							UnityEngine_GameObject.SetActive(pUStack_d8,true);
						}
					}
					iVar11 = iVar11 + 1;
				} while (iVar11 != 5);
				if (pWVar16.root != null) {
					pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root);
					if (pUVar7 != null) {
						UnityEngine_Transform.set_localScale(pUVar7,UnityEngine_Vector3.oneVector);
						if (pWVar16.root != null) {
							pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root);
							if (pUVar7 != null) {
								UnityEngine_Transform.set_localPosition(pUVar7,UnityEngine_Vector3.zeroVector);
								if (pWVar16.root != null) {
									pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root);
									if (pUVar7 != null) {
										UnityEngine_Transform.set_localRotation(pUVar7,UnityEngine_Quaternion. identityQuaternion);
										if (pWVar16.copy != null) {
											pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.copy);
											if (pUVar7 != null) {
												UnityEngine_Transform.set_localPosition(pUVar7,UnityEngine_Vector3.zeroVector);
												if (pWVar16.copy != null) {
													pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.copy);
													if (pUVar7 != null) {
														UnityEngine_Transform.set_localRotation(pUVar7,UnityEngine_Quaternion. identityQuaternion);
														if (pWVar16.copy != null) {
															pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.copy);
															if (pUVar7 != null) {
																UnityEngine_Transform.set_localScale(pUVar7,UnityEngine_Vector3. oneVector);
																pUVar15 = pWVar16.rs;
																if (pUVar15 != null) {
																	if ((int)pUVar15.Length < 1) {
																		fStack_104 = 0.0;
																		fStack_108 = 0.0;
																		fStack_10c = 0.0;
																		fVar32 = 0.0;
																		fVar31 = 0.0;
																		fVar30 = 0.0;
																	}
																	else {
																		uVar17 = 0;
																		uVar8 = pUVar15.Length & 0xffffffff;
																		fStack_10c = 0.0;
																		fVar30 = 0.0;
																		fVar31 = 0.0;
																		fVar32 = 0.0;
																		fStack_108 = 0.0;
																		bVar5 = true;
																		fStack_104 = 0.0;
																		do {
																			x_01 = pUVar15[uVar17];
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			bVar6 = UnityEngine_Object.op_Equality(x_01,null);
																			bVar4 = bVar5;
																			if (!bVar6) {
																				if ((x_01 == null) || (pUVar13 = UnityEngine_Component.get_gameObject(x_01), pUVar13 == null)) goto LAB_026ed020;
																				bVar6 = UnityEngine_GameObject.get_activeInHierarchy(pUVar13);
																				if (bVar6) {
																					x =  UnityEngine_Component.GetComponent<object>(x_01, 

																										Method_UnityEngine_Component_GetComponent<MeshFilter>__);
																					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c(UnityEngine_Object_TypeInfo);
																					}
																					bVar6 = UnityEngine_Object.op_Equality(x,null);
																					if (!bVar6) {
																						if (x == null) goto LAB_026ed020;
																						x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
																						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0)
																						{
																							func_0x02600b6c(UnityEngine_Object_TypeInfo);
																						}
																						bVar6 = UnityEngine_Object.op_Equality(x_00,null);
																						if (!bVar6) {
																							__this_00 = UnityEngine_MeshFilter.get_sharedMesh(x);
																							if (__this_00 == null) goto LAB_026ed020;
																							UnityEngine_Mesh.get_bounds(auStack_100,__this_00);
																							fVar21 = fStack_ec;
																							uVar3 = auStack_100._8_4_;
																							uVar2 = auStack_100._0_8_;
																							uVar8 = CONCAT44(auStack_100._16_4_,auStack_100._12_4_);
																							uVar14 = 0;
																							fVar18 = -(float)auStack_100._12_4_;
																							fVar23 = -(float)auStack_100._16_4_;
																							fVar26 = -fStack_ec;
																							do {
																								fVar19 = fVar26;
																								if ((uVar14 & 4) != 0) {
																									fVar19 = fVar21;
																								}
																								if (pWVar16.root == null) goto LAB_026ed020;
																								pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root);
																								__this_01 = UnityEngine_Component.get_transform(x_01);
																								if ((__this_01 == null) || (uVar22 = CONCAT44(uVar14,uVar14) & 0x200000001, uVar22 = uVar8 ^ (uVar8 ^ CONCAT44(fVar23,fVar18)) & CONCAT44(-(uint)((int)(uVar22 >> 0x20) == 0),-(uint)((int) uVar22 == 0)), UVar33 = UnityEngine_Transform.TransformPoint(__this_01, (float)uVar2 + (float)uVar22, SUB84(uVar2,4) + (float)(uVar22 >> 0x20), (float)uVar3 + fVar19), pUVar7 == null)) goto LAB_026ed020;
																								UVar33 = UnityEngine_Transform.InverseTransformPoint(pUVar7,UVar33);
																								fVar27 = UVar33.z;
																								fVar24 = UVar33.y;
																								fVar19 = UVar33.x;
																								if (bVar5) {
																									pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
																									fVar32 = (pUVar9.zeroVector).x * 0.5;
																									fVar31 = (pUVar9.zeroVector).y * 0.5;
																									fVar30 = (pUVar9.zeroVector).z * 0.5;
																									fStack_10c = fVar27;
																									fStack_108 = fVar24;
																									fStack_104 = fVar19;
																								}
																								else {
																									fVar20 = fStack_104 - fVar32;
																									if (fVar19 <= fStack_104 - fVar32) {
																										fVar20 = fVar19;
																									}
																									fVar25 = fStack_108 - fVar31;
																									if (fVar24 <= fStack_108 - fVar31) {
																										fVar25 = fVar24;
																									}
																									fVar28 = fStack_10c - fVar30;
																									if (fVar27 <= fStack_10c - fVar30) {
																										fVar28 = fVar27;
																									}
																									fVar29 = fVar32 + fStack_104;
																									if (fVar32 + fStack_104 <= fVar19) {
																										fVar29 = fVar19;
																									}
																									fVar19 = fVar31 + fStack_108;
																									if (fVar31 + fStack_108 <= fVar24) {
																										fVar19 = fVar24;
																									}
																									fVar24 = fVar30 + fStack_10c;
																									if (fVar30 + fStack_10c <= fVar27) {
																										fVar24 = fVar27;
																									}
																									fVar32 = (fVar29 - fVar20) * 0.5;
																									fVar31 = (fVar19 - fVar25) * 0.5;
																									fStack_104 = fVar20 + fVar32;
																									fVar30 = (fVar24 - fVar28) * 0.5;
																									fStack_108 = fVar25 + fVar31;
																									fStack_10c = fVar28 + fVar30;
																								}
																								uVar14 = uVar14 + 1;
																								bVar5 = false;
																								bVar4 = false;
																							} while (uVar14 != 8);
																						}
																					}
																				}
																			}
																			bVar5 = bVar4;
																			uVar14 = (uint)pUVar15.Length;
																			uVar8 = (ulong)uVar14;
																			uVar17 = uVar17 + 1;
																		} while ((long)uVar17 < (long)(int)uVar14);
																	}
																	if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	fVar30 = SQRT((fVar30 + fVar30) * (fVar30 + fVar30) + (fVar32 + fVar32) * (fVar32 + fVar32)) * 0.5;
																	fVar32 = fVar31 + fVar31;
																	if (fVar31 + fVar31 <= 0.02) {
																		fVar32 = 0.02;
																	}
																	fVar21 = (float)NEON_fminnm(this._ClearRadius_k__BackingField, 0x3eae147b);
																	fVar31 = this._ClearUp_k__BackingField;
																	if (this._ClearDown_k__BackingField <= this._ClearUp_k__BackingField) {
																		fVar31 = this._ClearDown_k__BackingField;
																	}
																	fVar18 = fVar30;
																	if (fVar30 <= 0.01) {
																		fVar18 = 0.01;
																	}
																	fVar26 = (fVar31 + fVar31) / fVar32;
																	fVar31 = fVar21 / fVar18;
																	if (fVar26 <= fVar21 / fVar18) {
																		fVar31 = fVar26;
																	}
																	if (pWVar16.root != null) {
																		pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root);
																		if (pUVar7 != null) {
																			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
																			UVar33.z = fVar31 * (pUVar9.oneVector).z;
																			UVar33.y = fVar31 * (pUVar9.oneVector).y;
																			UVar33.x = fVar31 * (pUVar9.oneVector).x;
																			UnityEngine_Transform.set_localScale(pUVar7,UVar33);
																			if ((pWVar16.root != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pWVar16.root), pUVar7 != null)) {
																				value.z = fVar31 * -fStack_10c;
																				value.y = fVar31 * -fStack_108;
																				value.x = fVar31 * -fStack_104;
																				UnityEngine_Transform.set_localPosition(pUVar7,value);
																				c.radius = fVar30 * fVar31;
																				c.height = fVar32 * fVar31;
																				c.half = fVar32 * fVar31 * 0.5 + 0.01;
																				pSVar12 = this.Log;
																				item1 = Wardraft_CargoPlane_StationIdleDisplay_Combo.get_Key(c);
																				auStack_100._0_8_ =  0x0;
																				auStack_100._8_4_ = 0.0;
																				auStack_100._12_4_ = 0.0;
																				System_ValueTuple<object,_float,_float>.ctor( auStack_100,item1,c.radius, c.height,  Method_System_ValueTuple<string,_float,_float>__ctor__);
																				pMVar1 = Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_Add__;
																				if (pSVar12 != null) {
																					item.Item2 = (float)auStack_100._8_4_;
																					item.Item1 = auStack_100._0_8_;
																					item.Item3 = (float)auStack_100._12_4_;
																					pSVar10 = pSVar12._items;
																					pSVar12._version = pSVar12._version + 1;
																					if (pSVar10 != null) {
																						uVar14 = pSVar12._size;
																						if (uVar14 < (uint)pSVar10.Length) {
																							pSVar12._size = uVar14 + 1;
																							pSVar10[(int)uVar14].Item1 = auStack_100._0_8_;
																							pSVar10[(int)uVar14].Item2 = (float)auStack_100._8_4_;
																							pSVar10[(int)uVar14].Item3 = (float)auStack_100._12_4_;
																							func_0x026009b8(pSVar10.m_Items + (int)uVar14,0);
																						}
																						else {
																							System_Collections_Generic_List<ValueTuple<object,_float,_float>>.AddWithResize( pSVar12,item, *(MethodInfo_348B9F4 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
																						}
																						pSVar12 = this.Log;
																						if (pSVar12 != null) {
																							if (0x40 < pSVar12._size) {
																								System_Collections_Generic_List<ValueTuple<object,_float,_float>>.RemoveAt( pSVar12,0, 

																										Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>_RemoveAt__);
																							}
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
								}
							}
						}
					}
				}
			}
		}
		LAB_026ed020:
		ThrowNullReferenceException();
	}

	public Renderer get_TextRenderer()
	{
		return this.textR;
	}

	[CompilerGenerated]
	public float get_TextAlpha()
	{
		return this._TextAlpha_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TextAlpha(float value)
	{
		this._TextAlpha_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector4 get_TextLocal()
	{
		return this._TextLocal_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TextLocal(Vector4 value)
	{
		(this._TextLocal_k__BackingField).x = value.x;
		(this._TextLocal_k__BackingField).y = value.y;
		(this._TextLocal_k__BackingField).z = value.z;
		(this._TextLocal_k__BackingField).w = value.w;
		return;
	}

	private void MakeText(AttachmentStation st, int layer)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_MaterialPropertyBlock_o *__this_03;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Object_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Bounds_o UStack_78;

		if (st == null) {
		LAB_026ec0ec:
			ThrowNullReferenceException();
		}
		pUVar4 = st.idleTextMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (!bVar1) {
			pUVar4 = st.idleTextMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar1) {
				__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_00,"IdleText");
				if (__this_00 != null) {
					UnityEngine_GameObject.set_layer(__this_00,layer);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					if (__this_01 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(__this_01,st.idleTextMesh);
						__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (__this_02 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_02,st.idleTextMaterial);
							UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
							UnityEngine_Renderer.set_receiveShadows(__this_02,false);
							UnityEngine_Renderer.set_lightProbeUsage(__this_02,0);
							UnityEngine_Renderer.set_reflectionProbeUsage(__this_02,0);
							UnityEngine_Renderer.set_allowOcclusionWhenDynamic(__this_02,false);
							pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar2 != null) {
								UnityEngine_Transform.SetParent(pUVar2,this.root,false);
								pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
								if (pUVar2 != null) {
									pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
									value.z = (pUVar3.upVector).z * 0.34;
									value.y = (pUVar3.upVector).y * 0.34;
									value.x = (pUVar3.upVector).x * 0.34;
									UnityEngine_Transform.set_localPosition(pUVar2,value);
									fVar6 = (st.idleTextFacing).x;
									fVar7 = (st.idleTextFacing).z;
									fVar8 = 0.0;
									if (fVar6 * fVar6 + 0.0 + fVar7 * fVar7 < 1e-06) {
										pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar6 = (pUVar3.leftVector).x;
										fVar8 = (pUVar3.leftVector).y;
										fVar7 = (pUVar3.leftVector).z;
									}
									pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar5 = SQRT(fVar7 * fVar7 + fVar8 * fVar8 + fVar6 * fVar6);
									if (fVar5 <= 1e-05) {
										pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar6 = (pUVar3.zeroVector).x;
										fVar8 = (pUVar3.zeroVector).y;
										fVar7 = (pUVar3.zeroVector).z;
									}
									else {
										fVar6 = fVar6 / fVar5;
										fVar8 = fVar8 / fVar5;
										fVar7 = fVar7 / fVar5;
									}
									forward.y = -fVar8;
									forward.x = -fVar6;
									forward.z = -fVar7;
									value_00 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
									if (pUVar2 != null) {
										UnityEngine_Transform.set_rotation(pUVar2,value_00);
										pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
										this.textT = pUVar2;
										func_0x026009b8();
										this.textR = __this_02;
										func_0x026009b8(&this.textR,__this_02);
										__this_03 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
										UnityEngine_MaterialPropertyBlock.ctor(__this_03);
										this.textMpb = __this_03;
										func_0x026009b8(&this.textMpb,__this_03);
										if (st.idleTextMesh != null) {
											UnityEngine_Mesh.get_bounds(&UStack_78,st.idleTextMesh);
											this.textHalfLocal = UStack_78.m_Extents.y + 0.01;
											UnityEngine_Renderer.set_enabled(__this_02,false);
											return;
										}
									}
								}
							}
						}
					}
				}
				goto LAB_026ec0ec;
			}
		}
		return;
	}

	private void SetTextFx(float alpha, Vector4 local)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.textR;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.textR != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(this.textR);
			if (!bVar1) {
				if (this.textR == null) goto LAB_026ed240;
				UnityEngine_Renderer.set_enabled(this.textR,true);
			}
			pUVar2 = this.textMpb;
			this._TextAlpha_k__BackingField = alpha;
			(this._TextLocal_k__BackingField).x = local.x;
			(this._TextLocal_k__BackingField).y = local.y;
			(this._TextLocal_k__BackingField).z = local.z;
			(this._TextLocal_k__BackingField).w = local.w;
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.Clear(pUVar2);
				pUVar2 = this.textMpb;
				if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar2 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Wardraft_CargoPlane_StationIdleDisplay.AlphaId, alpha);
					if (this.textMpb != null) {
						UnityEngine_MaterialPropertyBlock.SetVector(this.textMpb, Wardraft_CargoPlane_StationIdleDisplay.LocalId,local);
						pUVar3 = this.textR;
						if (pUVar3 != null) {
							pUVar2 = this.textMpb;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar3,pUVar2);
							return;
						}
					}
				}
			}
		}
		LAB_026ed240:
		ThrowNullReferenceException();
	}

	private void HideText()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.textR;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.textR == null) {
		LAB_026ed2d8:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Renderer.get_enabled(this.textR);
			if (bVar1) {
				if (this.textR == null) goto LAB_026ed2d8;
				UnityEngine_Renderer.set_enabled(this.textR,false);
			}
		}
		this._TextAlpha_k__BackingField = 0.0;
		return;
	}

	private float get_TextHalf()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		fVar3 = this.textHalfLocal;
		x = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar2 = 1.0;
		if (bVar1) {
			UVar4 = UnityEngine_Transform.get_localScale(this.root);
			fVar2 = UVar4.y;
		}
		return fVar3 * fVar2;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_StationIdleDisplay_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_StationIdleDisplay_o *x;

		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationIdleDisplay_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationIdleDisplay_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_StationIdleDisplay._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationIdleDisplay._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_CargoPlane_StationIdleDisplay_TypeInfo.static_fields;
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
		return;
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

		x = this.src;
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
				pUVar3 = this.src;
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
		return;
	}

	private void Emit(bool sound)
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		method_00 = (ulong)sound;
		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.cur != null) {
			this._Now_k__BackingField = 1;
			this.stateT = 0.0;
			this.sinceSwap = 0.0;
			if (this.incoming != null) {
				Wardraft_CargoPlane_StationIdleDisplay.EndFade(this,method_00);
			}
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.guns,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_MoveNext__);
				if (!bVar1) break;
				method = 0x0;
				UnityEngine_GameObject.SetActive(SStack_48._current[2].monitor,false);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_Dispose__);
			Wardraft_CargoPlane_StationIdleDisplay.Dress(this,this.cur,method);
			this._Emits_k__BackingField = this._Emits_k__BackingField + 1;
			if (sound) {
				Wardraft_CargoPlane_StationIdleDisplay.Play(this,this.emitClip,0.55,method);
			}
		}
		return;
	}

	private void Retract()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		undefined8 *puVar4;
		UnityEngine_AudioClip_o *x;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		UnityEngine_Object_o *x_00;

		if ((this._Now_k__BackingField == 0) || (this._Now_k__BackingField == 3)) {
			return;
		}
		this._Now_k__BackingField = 3;
		this.stateT = 0.0;
		if (this.incoming != null) {
			Wardraft_CargoPlane_StationIdleDisplay.EndFade(this,method);
		}
		x = this.retractClip;
		this._Retracts_k__BackingField = this._Retracts_k__BackingField + 1;
		x_00 = this.src;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pUVar3 = this.src;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(0x3f19999a,pUVar3,x);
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
		return;
	}

	private void EndFade()
	{
		uint uVar1;
		undefined1 auVar2 [16];
		bool bVar3;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar4;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar5;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar6;
		ulong uVar7;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o **ppWVar8;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Renderer_array *pUVar9;
		ulong uVar10;
		float fVar11;

		ppWVar8 = &this.incoming;
		pWVar4 = *ppWVar8;
		this._Formed_k__BackingField = 1.0;
		if (pWVar4 == null) {
			return;
		}
		pWVar5 = this.cur;
		if ((pWVar5 != null) && (pWVar6 = pWVar5.gun, pWVar6 != pWVar4.gun)) {
			if ((pWVar6 == null) || (pWVar6.root == null)) goto LAB_026ed618;
			UnityEngine_GameObject.SetActive(pWVar6.root,false);
			pWVar4 = *ppWVar8;
		}
		this.cur = pWVar4;
		func_0x026009b8(&this.cur);
		this.incoming = 0x0;
		func_0x026009b8(ppWVar8,0);
		pWVar4 = this.cur;
		this.sinceSwap = 0.0;
		if (pWVar4 != null) {
			fVar11 = pWVar4.half;
			if (pWVar4 == null) {
				return;
			}
			if (this.mpb != null) {
				UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
				__this_00 = this.mpb;
				if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (__this_00 != null) {
					UnityEngine_MaterialPropertyBlock.SetFloat(__this_00,Wardraft_CargoPlane_StationIdleDisplay.AlphaId,1.0);
					if (this.mpb != null) {
						auVar2._4_4_ = fVar11;
						auVar2._0_4_ = 0x3f800000;
						auVar2._8_8_ = 0;
						UnityEngine_MaterialPropertyBlock.SetVector(this.mpb, Wardraft_CargoPlane_StationIdleDisplay.LocalId, (UnityEngine_Vector4_o)(auVar2 << 0x40));
						if (this.mpb != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb, Wardraft_CargoPlane_StationIdleDisplay.BuildId,1.0);
							if ((pWVar4.gun != null) && (pUVar9 = pWVar4.gun.rs, pUVar9 != null)) {
								if ((int)pUVar9.Length < 1) {
									return;
								}
								uVar10 = 0;
								uVar7 = pUVar9.Length & 0xffffffff;
								do {
									x = pUVar9[uVar10];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar3) {
										if (x == null) break;
										UnityEngine_Renderer.SetPropertyBlock(x,this.mpb);
									}
									uVar1 = (uint)pUVar9.Length;
									uVar7 = (ulong)uVar1;
									uVar10 = uVar10 + 1;
									if ((long)(int)uVar1 <= (long)uVar10) {
										return;
									}
								} while( true );
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_026ed618:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		long lVar1;
		undefined1 auVar2 [12];
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined1 auVar5 [16];
		undefined1 auVar6 [16];
		undefined1 auVar7 [16];
		bool bVar8;
		Wardraft_CargoPlane_StationIdleDisplay_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar9;
		MethodInfo *method_11;
		MethodInfo *method_12;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_13;
		MethodInfo *pMVar10;
		Wardraft_CargoPlane_StationSequence_o *pWVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar13;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o **ppWVar14;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_StationProjector_o *x_00;
		Wardraft_CargoPlane_AttachmentStation_o *x_01;
		UnityEngine_Transform_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o value_03;
		UnityEngine_Vector4_o local;
		UnityEngine_Vector4_o local_00;
		UnityEngine_Vector4_o local_01;
		UnityEngine_Vector4_o local_02;
		UnityEngine_Vector4_o local_03;

		ppWVar14 = &this.cur;
		if (*ppWVar14 == null) {
			return;
		}
		x_01 = this.station;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar10 = 0x0;
		bVar8 = UnityEngine_Object.op_Equality(x_01,null);
		if (bVar8) {
			return;
		}
		fVar16 = UnityEngine_Time.get_deltaTime();
		fVar16 = (float)NEON_fminnm(fVar16,0x3d4ccccd);
		this.stateT = this.stateT + fVar16;
		if ((this.station == null) || (pWVar11 = this.station._Sequence_k__BackingField, pWVar11 == null)) goto LAB_026ee1b4;
		if (pWVar11._Phase_k__BackingField == 0) {
			if (this._Now_k__BackingField == 0) {
				Wardraft_CargoPlane_StationIdleDisplay.Emit(this,true,pMVar10);
			}
		}
		else if (this._Now_k__BackingField - 1U < 2) {
			Wardraft_CargoPlane_StationIdleDisplay.Retract(this,method_00);
		}
		fVar17 = fVar16 * 24.0 + this.yaw;
		fVar17 = fVar17 - (float)(int)(fVar17 / 360.0) * 360.0;
		fVar22 = fVar17;
		if (360.0 < fVar17) {
			fVar22 = 360.0;
		}
		fVar23 = 0.0;
		pUVar15 = this.spin;
		if (fVar17 < 0.0) {
			fVar22 = 0.0;
		}
		this.yaw = fVar22;
		auVar2._4_8_ = 0;
		auVar2._0_4_ = fVar22 * 0.017453292;
		value_03 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
		if (pUVar15 == null) goto LAB_026ee1b4;
		UnityEngine_Transform.set_localRotation(pUVar15,value_03);
		method_13 = method_01;
		switch(this._Now_k__BackingField) {
		case 0:
		code_r0x026ee0a8:
			Wardraft_CargoPlane_StationIdleDisplay.HideText(this,method_13);
			break;
		case 1:
			fVar17 = this.stateT;
			fVar24 = fVar17 * 4.0;
			fVar16 = fVar17 / 0.9;
			fVar18 = 0.0;
			fVar22 = fVar24;
			if (1.0 < fVar24) {
				fVar22 = 1.0;
			}
			bVar8 = fVar16 < 0.0;
			if (1.0 < fVar16) {
				fVar16 = 1.0;
			}
			fVar17 = (fVar17 + -0.12) / 0.6;
			if (bVar8) {
				fVar16 = fVar18;
			}
			fVar19 = fVar17;
			if (1.0 < fVar17) {
				fVar19 = 1.0;
			}
			fVar23 = fVar22 * 0.32;
			if (fVar24 < 0.0) {
				fVar23 = fVar18;
			}
			if (fVar17 < 0.0) {
				fVar19 = 0.0;
			}
			if (fVar19 <= 0.0) {
				fVar19 = fVar18;
			}
			fVar22 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
			pUVar15 = this.root;
			uVar27 = (this.emitPos).x;
			uVar28 = (this.emitPos).y;
			fVar17 = (this.emitPos).z;
			uVar29 = (this.showPos).x;
			uVar30 = (this.showPos).y;
			fVar22 = fVar22 + (1.0 - fVar22) * 0.0;
			fVar24 = (this.showPos).z;
			if (fVar22 < 0.0) {
				fVar22 = fVar18;
			}
			UVar31 = Wardraft_CargoPlane_StationIdleDisplay.Bob(__this_00,method_01);
			if (pUVar15 == null) goto LAB_026ee1b4;
			value.x = UVar31.x + (float)uVar27 + ((float)uVar29 - (float)uVar27) * fVar22;
			value.z = UVar31.z + fVar17 + (fVar24 - fVar17) * fVar22;
			value.y = UVar31.y + (float)uVar28 + ((float)uVar30 - (float)uVar28) * fVar22;
			UnityEngine_Transform.set_position(pUVar15,value);
			pUVar15 = this.root;
			if (pUVar15 == null) goto LAB_026ee1b4;
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = fVar22 * 0.92 + 0.08;
			value_00.z = fVar22 * (pUVar12.oneVector).z;
			value_00.y = fVar22 * (pUVar12.oneVector).y;
			value_00.x = fVar22 * (pUVar12.oneVector).x;
			UnityEngine_Transform.set_localScale(pUVar15,value_00);
			fVar17 = (this.stateT + -0.3) / 0.55;
			fVar22 = fVar17;
			if (1.0 < fVar17) {
				fVar22 = 1.0;
			}
			if (fVar17 < 0.0) {
				fVar22 = 0.0;
			}
			if (this.root == null) goto LAB_026ee1b4;
			pWVar9 = this.cur;
			UVar31 = UnityEngine_Transform.get_position(this.root);
			if (*ppWVar14 == null) goto LAB_026ee1b4;
			fVar17 = fVar22;
			if (fVar22 <= 0.0) {
				fVar17 = 0.0;
			}
			local.w = (*ppWVar14).half;
			fVar17 = fVar17 * fVar17 * 3.0 - fVar17 * fVar17 * (fVar17 + fVar17);
			fVar17 = fVar17 + (1.0 - fVar17) * 0.0;
			local.x = (UVar31.y - local.w) + fVar17 * (local.w + local.w);
			local.y = 1.0;
			local.z = fVar22;
			Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,1.0,local,pMVar10);
			pUVar15 = this.textT;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar10 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar8) {
				if (this.textT == null) goto LAB_026ee1b4;
				UVar31 = UnityEngine_Transform.get_position(this.textT);
				fVar18 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_02);
				fVar24 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_03);
				fVar19 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_04);
				local_00.x = (UVar31.y - fVar18) + fVar17 * (fVar24 + fVar24);
				local_00.y = 1.0;
				local_00.w = fVar19;
				local_00.z = fVar22;
				Wardraft_CargoPlane_StationIdleDisplay.SetTextFx(this,1.0,local_00,method_05);
			}
			if (1.0 <= fVar16) {
				pWVar9 = this.cur;
				this._Now_k__BackingField = 2;
				this.stateT = 0.0;
				this.sinceSwap = 0.0;
				if (pWVar9 == null) goto LAB_026ee1b4;
				auVar3._4_4_ = pWVar9.half;
				auVar3._0_4_ = 0x3f800000;
				auVar3._8_8_ = 0;
				Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,1.0,(UnityEngine_Vector4_o)(auVar3 << 0x40),pMVar10);
				fVar16 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_06);
				auVar4._4_4_ = fVar16;
				auVar4._0_4_ = 0x3f800000;
				auVar4._8_8_ = 0;
				Wardraft_CargoPlane_StationIdleDisplay.SetTextFx(this,1.0,(UnityEngine_Vector4_o)(auVar4 << 0x40),method_07);
			}
			break;
		case 2:
			pUVar15 = this.root;
			fVar22 = (this.showPos).x;
			fVar17 = (this.showPos).y;
			fVar23 = (this.showPos).z;
			UVar31 = Wardraft_CargoPlane_StationIdleDisplay.Bob(__this_00,method_01);
			if (pUVar15 == null) goto LAB_026ee1b4;
			value_01.z = fVar23 + UVar31.z;
			value_01.y = fVar17 + UVar31.y;
			value_01.x = fVar22 + UVar31.x;
			UnityEngine_Transform.set_position(pUVar15,value_01);
			pUVar15 = this.root;
			if (pUVar15 == null) goto LAB_026ee1b4;
			UnityEngine_Transform.set_localScale(pUVar15,UnityEngine_Vector3.oneVector);
			x = this.textR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar10 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar8) {
				if (this.textR == null) goto LAB_026ee1b4;
				bVar8 = UnityEngine_Renderer.get_enabled(this.textR);
				if (((!bVar8) || (this._TextAlpha_k__BackingField != 1.0)) || ((this._TextLocal_k__BackingField).z != 1.0)) {
					fVar22 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_08);
					auVar5._4_4_ = fVar22;
					auVar5._0_4_ = 0x3f800000;
					auVar5._8_8_ = 0;
					Wardraft_CargoPlane_StationIdleDisplay.SetTextFx(this,1.0,(UnityEngine_Vector4_o)(auVar5 << 0x40),method_09);
				}
			}
			ppWVar14 = &this.incoming;
			pWVar9 = *ppWVar14;
			fVar22 = fVar16 + this.sinceSwap;
			this.sinceSwap = fVar22;
			if (pWVar9 == null) {
				fVar23 = 0.32;
				if (3.4 <= fVar22) {
					if (this.guns == null) goto LAB_026ee1b4;
					if (1 < this.guns._size) {
						pWVar9 = Wardraft_CargoPlane_StationIdleDisplay.NextCombo(this,this.cur,pMVar10);
						this.incoming = pWVar9;
						func_0x026009b8(ppWVar14,pWVar9);
						Wardraft_CargoPlane_StationIdleDisplay.Dress(this,this.incoming,pMVar10);
						this.fadeT = 0.0;
						this._Swaps_k__BackingField = this._Swaps_k__BackingField + 1;
						if (this.root == null) goto LAB_026ee1b4;
						pWVar9 = this.incoming;
						UVar31 = UnityEngine_Transform.get_position(this.root);
						if (*ppWVar14 == null) goto LAB_026ee1b4;
						fVar22 = (*ppWVar14).half;
						local_03.x = UVar31.y - fVar22;
						local_03.y = 1.0;
						lVar1 = (ulong)(uint)fVar22 << 0x20;
						local_03.z = (float)(int)lVar1;
						local_03.w = (float)(int)((ulong)lVar1 >> 0x20);
						Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,1.0,local_03,pMVar10);
						pWVar9 = this.incoming;
						if (pWVar9 != null) goto code_r0x026eddb4;
					}
				}
			}
			else {
		code_r0x026eddb4:
				fVar16 = fVar16 + this.fadeT;
				this.fadeT = fVar16;
				fVar22 = fVar16 / 0.9;
				bVar8 = fVar22 < 0.0;
				if (1.0 < fVar22) {
					fVar22 = 1.0;
				}
				fVar16 = (fVar16 + -0.315) / 0.585;
				if (bVar8) {
					fVar22 = 0.0;
				}
				if (fVar16 < 0.0) {
					fVar16 = 0.0;
				}
				if (this.root == null) goto LAB_026ee1b4;
				UVar31 = UnityEngine_Transform.get_position(this.root);
				if (*ppWVar14 == null) goto LAB_026ee1b4;
				fVar17 = fVar22;
				if (fVar22 <= 0.0) {
					fVar17 = 0.0;
				}
				local_01.w = (*ppWVar14).half;
				fVar17 = fVar17 * fVar17 * 3.0 - fVar17 * fVar17 * (fVar17 + fVar17);
				local_01.x = (UVar31.y - local_01.w) + (fVar17 + (1.0 - fVar17) * 0.0) * (local_01.w + local_01.w);
				local_01.y = 1.0;
				local_01.z = fVar22;
				Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,1.0,local_01,pMVar10);
				pWVar9 = this.cur;
				if (pWVar9 == null) goto LAB_026ee1b4;
				local_02.w = pWVar9.half;
				local_02.z = fVar16;
				local_02.x = 0.0;
				local_02.y = -1.0;
				Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,1.0,local_02,pMVar10);
				fVar23 = 0.32;
				fVar17 = fVar22;
				if (fVar22 <= 1.0 - fVar16) {
					fVar17 = 1.0 - fVar16;
				}
				this._Formed_k__BackingField = fVar17;
				if ((1.0 <= fVar22) && (1.0 <= fVar16)) {
					Wardraft_CargoPlane_StationIdleDisplay.EndFade(this,method_10);
				}
			}
			break;
		case 3:
			fVar22 = this.stateT / 0.42;
			fVar16 = fVar22;
			if (1.0 < fVar22) {
				fVar16 = 1.0;
			}
			if (fVar22 < 0.0) {
				fVar16 = 0.0;
			}
			fVar17 = fVar16 * fVar16 * (3.0 - (fVar16 + fVar16));
			fVar22 = fVar17;
			if (1.0 < fVar17) {
				fVar22 = 1.0;
			}
			if (fVar17 < 0.0) {
				fVar22 = 0.0;
			}
			if (this.root == null) goto LAB_026ee1b4;
			uVar20 = (this.showPos).x;
			uVar21 = (this.showPos).y;
			uVar25 = (this.emitPos).x;
			uVar26 = (this.emitPos).y;
			fVar23 = (this.showPos).z;
			UVar31.x = (float)uVar20 + ((float)uVar25 - (float)uVar20) * fVar22;
			UVar31.z = fVar23 + fVar22 * ((this.emitPos).z - fVar23);
			UVar31.y = (float)uVar21 + ((float)uVar26 - (float)uVar21) * fVar22;
			UnityEngine_Transform.set_position(this.root,UVar31);
			pUVar15 = this.root;
			if (pUVar15 == null) goto LAB_026ee1b4;
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = fVar22 * -0.94 + 1.0;
			value_02.z = fVar22 * (pUVar12.oneVector).z;
			value_02.y = fVar22 * (pUVar12.oneVector).y;
			value_02.x = fVar22 * (pUVar12.oneVector).x;
			UnityEngine_Transform.set_localScale(pUVar15,value_02);
			pWVar9 = *ppWVar14;
			if (pWVar9 == null) goto LAB_026ee1b4;
			fVar17 = 1.0 - fVar17 * fVar17;
			auVar6._4_4_ = pWVar9.half;
			auVar6._0_4_ = 0x3f800000;
			auVar6._8_8_ = 0;
			Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar9,fVar17,(UnityEngine_Vector4_o)(auVar6 << 0x40),pMVar10);
			fVar22 = Wardraft_CargoPlane_StationIdleDisplay.get_TextHalf(this,method_11);
			auVar7._4_4_ = fVar22;
			auVar7._0_4_ = 0x3f800000;
			auVar7._8_8_ = 0;
			Wardraft_CargoPlane_StationIdleDisplay.SetTextFx(this,fVar17,(UnityEngine_Vector4_o)(auVar7 << 0x40),method_12);
			fVar17 = (this.stateT + -0.252) / 0.168;
			fVar22 = fVar17;
			if (1.0 < fVar17) {
				fVar22 = 1.0;
			}
			fVar23 = (1.0 - fVar22) * 0.32;
			if (fVar17 < 0.0) {
				fVar23 = 0.32;
			}
			if (1.0 <= fVar16) {
				this._Now_k__BackingField = 0;
				this.stateT = 0.0;
				if (((this.cur == null) || (pWVar13 = this.cur.gun, pWVar13 == null)) || (__this_01 = pWVar13.root, __this_01 == null)) goto LAB_026ee1b4;
				pMVar10 = 0x0;
				UnityEngine_GameObject.SetActive(__this_01,false);
				pWVar9 = Wardraft_CargoPlane_StationIdleDisplay.NextCombo(this,this.cur,pMVar10);
				this.cur = pWVar9;
				func_0x026009b8(ppWVar14,pWVar9);
				method_13 = extraout_x1_00;
				goto code_r0x026ee0a8;
			}
		}
		x_00 = this.projector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar8) {
			if (this.projector == null) {
		LAB_026ee1b4:
				ThrowNullReferenceException();
			}
			this.projector.IdleBeam = fVar23;
		}
		return;
	}

	private Vector3 Bob()
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar1.upVector).x;
		fVar4 = (pUVar1.upVector).y;
		fVar5 = (pUVar1.upVector).z;
		fVar2 = UnityEngine_Time.get_time();
		fVar2 = (float)func_0x05699af0(fVar2 * 1.3);
		fVar2 = fVar2 * 0.012;
		UVar6.x = fVar3 * fVar2;
		UVar6.y = fVar4 * fVar2;
		UVar6.z = fVar5 * fVar2;
		return UVar6;
	}

	private void SetFx(StationIdleDisplay.Combo c, float alpha, Vector4 local)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Renderer_array *pUVar4;
		ulong uVar5;

		if (c == null) {
			return;
		}
		if (this.mpb != null) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			__this_00 = this.mpb;
			if ((Wardraft_CargoPlane_StationIdleDisplay_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_00 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(__this_00,Wardraft_CargoPlane_StationIdleDisplay.AlphaId, alpha);
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.SetVector(this.mpb, Wardraft_CargoPlane_StationIdleDisplay.LocalId,local);
					if (this.mpb != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb, Wardraft_CargoPlane_StationIdleDisplay.BuildId,1.0);
						if ((c.gun != null) && (pUVar4 = c.gun.rs, pUVar4 != null)) {
							if ((int)pUVar4.Length < 1) {
								return;
							}
							uVar5 = 0;
							uVar3 = pUVar4.Length & 0xffffffff;
							do {
								x = pUVar4[uVar5];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar2) {
									if (x == null) break;
									UnityEngine_Renderer.SetPropertyBlock(x,this.mpb);
								}
								uVar1 = (uint)pUVar4.Length;
								uVar3 = (ulong)uVar1;
								uVar5 = uVar5 + 1;
								if ((long)(int)uVar1 <= (long)uVar5) {
									return;
								}
							} while( true );
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void TestShowNow()
	{
		undefined1 auVar1 [16];
		bool bVar2;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *c;
		MethodInfo *in_x2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.cur == null) {
			return;
		}
		if (this.incoming != null) {
			Wardraft_CargoPlane_StationIdleDisplay.EndFade(this,method);
		}
		this._Now_k__BackingField = 2;
		this.stateT = 0.0;
		this.sinceSwap = 0.0;
		if (this.guns != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.guns,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_GetEnumerator__);
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_MoveNext__), bVar2) {
				in_x2 = 0x0;
				UnityEngine_GameObject.SetActive(SStack_38._current[2].monitor,false);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_Dispose__);
			Wardraft_CargoPlane_StationIdleDisplay.Dress(this,this.cur,in_x2);
			c = this.cur;
			if (c != null) {
				auVar1._4_4_ = c.half;
				auVar1._0_4_ = 0x3f800000;
				auVar1._8_8_ = 0;
				Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,c,1.0,(UnityEngine_Vector4_o)(auVar1 << 0x40),in_x2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void TestSwapNow()
	{
		if (this._Now_k__BackingField == 2) {
			this.sinceSwap = 3.4;
		}
		return;
	}

	public bool TestShow(string display, Loadout l)
	{
		undefined1 auVar1 [16];
		Il2CppObject *pIVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_Attachments_Loadout_o WVar5;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o *pWVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_StationIdleDisplay_GunCopy_o *pWVar7;
		int iVar8;
		Wardraft_CargoPlane_StationIdleDisplay_Combo_o **ppWVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.guns,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		do {
			do {
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_MoveNext__);
				pIVar2 = SStack_60._current;
				if (!bVar3) {
					iVar8 = 7;
					goto LAB_026ee5d0;
				}
			} while (*(Wardraft_Weapons_Attachments_GunSpec_o **)((long)SStack_60._current + 0x20) == null);
			bVar4 = System_String.op_Equality((*(Wardraft_Weapons_Attachments_GunSpec_o **) ((long)SStack_60._current + 0x20)).display,display);
		} while (!bVar4);
		if (this.incoming != null) {
			Wardraft_CargoPlane_StationIdleDisplay.EndFade(this,method_00);
		}
		ppWVar9 = &this.cur;
		if (*ppWVar9 != null) {
			pWVar7 = (*ppWVar9).gun;
			__this_00 = pWVar7.root;
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		pWVar6 =  func_0x02600c80(Wardraft_CargoPlane_StationIdleDisplay_Combo_TypeInfo);
		Wardraft_CargoPlane_StationIdleDisplay_Combo.ctor(pWVar6);
		pWVar6.gun = pIVar2;
		func_0x026009b8(&pWVar6.gun,pIVar2);
		method_01 = 0x0;
		WVar5 = Wardraft_Weapons_Attachments_GunSpec.Clean(*(Wardraft_Weapons_Attachments_GunSpec_o **)((long)pIVar2 + 0x20),l);
		(pWVar6.l).code = WVar5.code;
		*ppWVar9 = pWVar6;
		func_0x026009b8(ppWVar9,pWVar6);
		this._Now_k__BackingField = 2;
		this.stateT = 0.0;
		this.sinceSwap = 0.0;
		Wardraft_CargoPlane_StationIdleDisplay.Dress(this,this.cur,method_01);
		pWVar6 = *ppWVar9;
		auVar1._4_4_ = pWVar6.half;
		auVar1._0_4_ = 0x3f800000;
		auVar1._8_8_ = 0;
		Wardraft_CargoPlane_StationIdleDisplay.SetFx(this,pWVar6,1.0,(UnityEngine_Vector4_o)(auVar1 << 0x40),method_01);
		iVar8 = 6;
		LAB_026ee5d0:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationIdleDisplay_GunCopy>_Dispose__);
		return bVar3 && iVar8 == 6;
	}

	public Bounds DrawnBounds()
	{
		bool bVar1;
		long lVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		ulong uVar4;
		ulong uVar5;
		long lVar6;
		UnityEngine_Object_o *x;
		ulong uVar7;
		bool bVar8;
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
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Bounds_o UStack_a8;

		fVar16 = (this.showPos).x;
		fVar17 = (this.showPos).y;
		fVar18 = (this.showPos).z;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar19 = (pUVar3.zeroVector).x;
		fVar20 = (pUVar3.zeroVector).y;
		fVar21 = (pUVar3.zeroVector).z;
		lVar2 = func_0x02600adc(Wardraft_CargoPlane_StationIdleDisplay_Combo___TypeInfo,2);
		if (lVar2 == 0) {
		LAB_026eea08:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar2 + 0x18) != 0) {
			*(undefined8 *)(lVar2 + 0x20) = this.cur;
			func_0x026009b8((undefined8 *)(lVar2 + 0x20));
			if (1 < *(uint *)(lVar2 + 0x18)) {
				fVar19 = fVar19 * 0.5;
				*(undefined8 *)(lVar2 + 0x28) = this.incoming;
				fVar20 = fVar20 * 0.5;
				fVar21 = fVar21 * 0.5;
				func_0x026009b8((undefined8 *)(lVar2 + 0x28));
				if (0 < (int)*(ulong *)(lVar2 + 0x18)) {
					uVar7 = 0;
					uVar4 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
					bVar8 = true;
					do {
						if (uVar4 <= uVar7) goto LAB_026eea04;
						lVar6 = *(long *)(lVar2 + uVar7 * 8 + 0x20);
						if (lVar6 != 0) {
							lVar6 = *(long *)(lVar6 + 0x10);
							if ((lVar6 == 0) || (lVar6 = *(long *)(lVar6 + 0x40), lVar6 == 0)) goto LAB_026eea08;
							if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
								uVar4 = 0;
								uVar5 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
								do {
									if (uVar5 <= uVar4) goto LAB_026eea04;
									x = *(UnityEngine_Object_o **)(lVar6 + 0x20 + uVar4 * 8);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar1) {
										if ((x == null) || (__this_00 = UnityEngine_Component.get_gameObject(x), __this_00 == null)) goto LAB_026eea08;
										bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
										if ((bVar1) && (bVar1 = UnityEngine_Renderer.get_enabled(x), bVar1)) {
											if (bVar8) {
												UnityEngine_Renderer.get_bounds(&UStack_a8,x);
												bVar8 = false;
												fVar16 = UStack_a8.m_Center.x;
												fVar17 = UStack_a8.m_Center.y;
												fVar18 = UStack_a8.m_Center.z;
												fVar19 = UStack_a8.m_Extents.x;
												fVar20 = UStack_a8.m_Extents.y;
												fVar21 = UStack_a8.m_Extents.z;
											}
											else {
												UnityEngine_Renderer.get_bounds(&UStack_a8,x);
												fVar22 = UStack_a8.m_Center.x - UStack_a8.m_Extents.x;
												fVar23 = UStack_a8.m_Center.y - UStack_a8.m_Extents.y;
												fVar24 = UStack_a8.m_Center.z - UStack_a8.m_Extents.z;
												fVar9 = UStack_a8.m_Center.x + UStack_a8.m_Extents.x;
												fVar12 = fVar16 - fVar19;
												if (fVar22 <= fVar16 - fVar19) {
													fVar12 = fVar22;
												}
												fVar10 = UStack_a8.m_Center.y + UStack_a8.m_Extents.y;
												fVar13 = fVar17 - fVar20;
												if (fVar23 <= fVar17 - fVar20) {
													fVar13 = fVar23;
												}
												fVar11 = UStack_a8.m_Center.z + UStack_a8.m_Extents.z;
												fVar14 = fVar18 - fVar21;
												if (fVar24 <= fVar18 - fVar21) {
													fVar14 = fVar24;
												}
												fVar15 = fVar19 + fVar16;
												if (fVar19 + fVar16 <= fVar22) {
													fVar15 = fVar22;
												}
												fVar16 = fVar20 + fVar17;
												if (fVar20 + fVar17 <= fVar23) {
													fVar16 = fVar23;
												}
												fVar17 = fVar21 + fVar18;
												if (fVar21 + fVar18 <= fVar24) {
													fVar17 = fVar24;
												}
												fVar19 = (fVar15 - fVar12) * 0.5;
												fVar20 = (fVar16 - fVar13) * 0.5;
												fVar21 = (fVar17 - fVar14) * 0.5;
												fVar16 = (fVar12 + fVar19) - fVar19;
												fVar19 = fVar19 + fVar12 + fVar19;
												fVar17 = (fVar13 + fVar20) - fVar20;
												fVar20 = fVar20 + fVar13 + fVar20;
												fVar18 = (fVar14 + fVar21) - fVar21;
												if (fVar9 <= fVar16) {
													fVar16 = fVar9;
												}
												if (fVar10 <= fVar17) {
													fVar17 = fVar10;
												}
												if (fVar11 <= fVar18) {
													fVar18 = fVar11;
												}
												fVar21 = fVar21 + fVar14 + fVar21;
												if (fVar19 <= fVar9) {
													fVar19 = fVar9;
												}
												if (fVar20 <= fVar10) {
													fVar20 = fVar10;
												}
												if (fVar21 <= fVar11) {
													fVar21 = fVar11;
												}
												fVar19 = (fVar19 - fVar16) * 0.5;
												fVar20 = (fVar20 - fVar17) * 0.5;
												fVar21 = (fVar21 - fVar18) * 0.5;
												bVar8 = false;
												fVar16 = fVar16 + fVar19;
												fVar17 = fVar17 + fVar20;
												fVar18 = fVar18 + fVar21;
											}
										}
									}
									uVar5 = (ulong)*(uint *)(lVar6 + 0x18);
									uVar4 = uVar4 + 1;
								} while ((long)uVar4 < (long)(int)*(uint *)(lVar6 + 0x18));
							}
							uVar4 = (ulong)*(uint *)(lVar2 + 0x18);
						}
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)uVar4);
				}
				(__return_storage_ptr__.m_Center).x = fVar16;
				(__return_storage_ptr__.m_Center).y = fVar17;
				(__return_storage_ptr__.m_Center).z = fVar18;
				(__return_storage_ptr__.m_Extents).x = fVar19;
				(__return_storage_ptr__.m_Extents).y = fVar20;
				(__return_storage_ptr__.m_Extents).z = fVar21;
				return;
			}
		}
		LAB_026eea04:
		ThrowIndexOutOfRangeException();
	}

	public int DrawnRenderers()
	{
		bool bVar1;
		long lVar2;
		UnityEngine_GameObject_o *__this_00;
		ulong uVar3;
		ulong uVar4;
		long lVar5;
		int iVar6;
		UnityEngine_Object_o *x;
		ulong uVar7;

		lVar2 = func_0x02600adc(Wardraft_CargoPlane_StationIdleDisplay_Combo___TypeInfo,2);
		if (lVar2 == 0) {
		LAB_026eebb0:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar2 + 0x18) != 0) {
			*(undefined8 *)(lVar2 + 0x20) = this.cur;
			func_0x026009b8((undefined8 *)(lVar2 + 0x20));
			if (1 < *(uint *)(lVar2 + 0x18)) {
				*(undefined8 *)(lVar2 + 0x28) = this.incoming;
				func_0x026009b8((undefined8 *)(lVar2 + 0x28));
				if ((int)*(ulong *)(lVar2 + 0x18) < 1) {
					iVar6 = 0;
				}
				else {
					uVar7 = 0;
					iVar6 = 0;
					uVar3 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
					do {
						if (uVar3 <= uVar7) goto LAB_026eebac;
						lVar5 = *(long *)(lVar2 + uVar7 * 8 + 0x20);
						if (lVar5 != 0) {
							lVar5 = *(long *)(lVar5 + 0x10);
							if ((lVar5 == 0) || (lVar5 = *(long *)(lVar5 + 0x40), lVar5 == 0)) goto LAB_026eebb0;
							if (0 < (int)*(ulong *)(lVar5 + 0x18)) {
								uVar3 = 0;
								uVar4 = *(ulong *)(lVar5 + 0x18) & 0xffffffff;
								do {
									if (uVar4 <= uVar3) goto LAB_026eebac;
									x = *(UnityEngine_Object_o **)(lVar5 + 0x20 + uVar3 * 8);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar1) {
										if ((x == null) || (__this_00 = UnityEngine_Component.get_gameObject(x), __this_00 == null)) goto LAB_026eebb0;
										bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
										if (bVar1) {
											bVar1 = UnityEngine_Renderer.get_enabled(x);
											iVar6 = iVar6 + (uint)bVar1;
										}
									}
									uVar4 = (ulong)*(uint *)(lVar5 + 0x18);
									uVar3 = uVar3 + 1;
								} while ((long)uVar3 < (long)(int)*(uint *)(lVar5 + 0x18));
							}
							uVar3 = (ulong)*(uint *)(lVar2 + 0x18);
						}
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)uVar3);
				}
				return iVar6;
			}
		}
		LAB_026eebac:
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_StationIdleDisplay_GunCopy__o *__this_00;
		System_Collections_Generic_List_ValueTuple_string__float__float___o *__this_01;
		MethodInfo *extraout_x1;

		this._Formed_k__BackingField = 1.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<StationIdleDisplay_GunCopy>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<StationIdleDisplay_GunCopy>__ctor__);
		this.guns = __this_00;
		func_0x026009b8(&this.guns,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_float,_float>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_float,_float>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_float,_float>>__ctor__);
		this.Log = __this_01;
		func_0x026009b8(&this.Log,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Alpha");
		Wardraft_CargoPlane_StationIdleDisplay.AlphaId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Local");
		Wardraft_CargoPlane_StationIdleDisplay.LocalId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_HoloBuild");
		Wardraft_CargoPlane_StationIdleDisplay.BuildId = iVar1;
		return;
	}
}

