// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct StationUi.WorldRect // TypeDefIndex: 349
{
	// Fields
	public string name; // 0x0
	public Vector3 c; // 0x8
	public Vector3 hx; // 0x14
	public Vector3 hy; // 0x20
}

// Namespace: 
[CompilerGenerated]
private struct StationUi.<>c__DisplayClass138_0 // TypeDefIndex: 350
{
	// Fields
	public Vector3 c; // 0x0
	public Quaternion q; // 0xC
	public Vector3 sc; // 0x1C
}

// Namespace: Wardraft.CargoPlane
public sealed class StationUi : MonoBehaviour // TypeDefIndex: 351
{
	// Fields
	public Material uiMaterial; // 0x20
	public Material lineMaterial; // 0x28
	public TMP_FontAsset font; // 0x30
	public StationHologram hologram; // 0x38
	public Color textColor; // 0x40
	public Color dimColor; // 0x50
	[Tooltip("The hologram centre height (m, this frame) = PlaneBuilder.StationHeight.")]
	public float holoY; // 0x60
	[CompilerGenerated]
	private Action<int> GunPressed; // 0x68
	[CompilerGenerated]
	private Action<AttachmentSlot, int> SlotPressed; // 0x70
	[CompilerGenerated]
	private Action OpenPressed; // 0x78
	[Tooltip("(v4) The stats panel (placed by the builder above the gun): its rect joins the layout check.")]
	public StationPanel stats; // 0x80
	public const int GunCount = 10;
	public static readonly Vector3 Eye; // 0x0
	public const float ArcY = 0.075;
	public const float ArcRadius = 0.55;
	public const float ArcCentreZ = -0.95;
	public const float ArcTilt = 55;
	public const float GunBtnW = 0.12;
	public const float GunBtnH = 0.05;
	public const float GunBtnGap = 0.04;
	public const float GunBtnBack = 0.004;
	public const float PedHalfX = 0.34;
	public const float PedFront = -0.295;
	public const float PedBack = 0.3;
	public const float PedTop = 0.175;
	public const float PedFaceLowY = 0.085;
	public const float PedFaceBackZ = -0.175;
	public const float PedFootH = 0.022;
	public const float OpenLift = 0.012;
	public const float OpenBackLift = 0.0015;
	public const float PanelW = 0.27;
	public const float PanelH = 0.1;
	public const float ArrowW = 0.05;
	public const float ArrowH = 0.066;
	public static readonly Vector3[] PanelPos; // 0x10
	public const float OpenW = 0.3;
	public const float OpenH = 0.085;
	public const float OpenTravel = 0.01;
	public const float OpenBackW = 0.33;
	public const float OpenBackH = 0.115;
	public const float LabelW = 0.4;
	public const float LabelH = 0.03;
	public static readonly Vector3 StatsPos; // 0x18
	public const float StatsScale = 1.1;
	[CompilerGenerated]
	private readonly HoloPoke <Poke>k__BackingField; // 0x88
	[CompilerGenerated]
	private readonly HoloPoke <OpenPoke>k__BackingField; // 0x90
	public HoloPoke.Button openButton; // 0x98
	public readonly HoloPoke.Button[] gunButtons; // 0xA0
	public readonly HoloPoke.Button[] prevButtons; // 0xA8
	public readonly HoloPoke.Button[] nextButtons; // 0xB0
	private readonly TextMeshPro[] gunTexts; // 0xB8
	private readonly TextMeshPro[] slotLabels; // 0xC0
	private readonly TextMeshPro[] slotValues; // 0xC8
	private readonly TextMeshPro[] prevTexts; // 0xD0
	private readonly TextMeshPro[] nextTexts; // 0xD8
	private readonly Transform[] slotRoots; // 0xE0
	private readonly bool[] slotOn; // 0xE8
	private readonly float[] slotAppear; // 0xF0
	private readonly float[] gunAppear; // 0xF8
	private readonly float[] btnFlash; // 0x100
	private TextMeshPro openText; // 0x108
	private float openFlash; // 0x110
	private float openAppear; // 0x114
	private bool inZone; // 0x118
	private int selected; // 0x11C
	private float sweep; // 0x120
	private Mesh uiMesh; // 0x128
	private Mesh lineMesh; // 0x130
	private bool built; // 0x138
	private bool dirty; // 0x139
	private Material textMat; // 0x140
	private int layer; // 0x148
	private StationPhase phase; // 0x14C
	private float phaseT; // 0x150
	private float deployT; // 0x154
	public const string OpenLabel = "GUN ATTACHMENTS";
	public const string CloseLabel = "CLOSE";
	private const float OpenLabelX = 0.022;
	private const float OpenIconX = -0.112;
	private const float OpenIconSize = 0.042;
	private const int OpenIconCell = 4;
	private float closeT; // 0x158
	private float lastT; // 0x15C
	private readonly List<Vector3> v; // 0x160
	private readonly List<Vector2> uv; // 0x168
	private readonly List<Vector4> r1; // 0x170
	private readonly List<Vector4> r2; // 0x178
	private readonly List<Color32> col; // 0x180
	private readonly List<int> tri; // 0x188
	private readonly List<Vector3> lv; // 0x190
	private readonly List<Vector2> luv; // 0x198
	private readonly List<int> lt; // 0x1A0
	private bool hadLines; // 0x1A8

	// Properties
	public static Vector3 FaceUp { get; }
	public static Vector3 FaceNormal { get; }
	public static Vector3 FaceCentre { get; }
	public static Vector3 OpenPos { get; }
	public static Vector3 LabelPos { get; }
	public static Quaternion StatsRot { get; }
	public HoloPoke Poke { get; }
	public HoloPoke OpenPoke { get; }
	public bool Deployed { get; }
	public float Sweep { get; }
	public static Quaternion OpenRot { get; }
	public static Quaternion LabelRot { get; }
	public bool OpenShown { get; }
	public bool OpenLive { get; }
	public TextMeshPro OpenText { get; }

	// Methods

	[CompilerGenerated]
	public void add_GunPressed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.GunPressed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.GunPressed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_GunPressed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.GunPressed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.GunPressed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_SlotPressed(Action<AttachmentSlot, int> value)
	{
		System_Action_AttachmentSlot__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_AttachmentSlot__int__o *pSVar5;
		System_Action_AttachmentSlot__int__o *a;

		a = this.SlotPressed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<AttachmentSlot,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<AttachmentSlot,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.SlotPressed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_SlotPressed(Action<AttachmentSlot, int> value)
	{
		System_Action_AttachmentSlot__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_AttachmentSlot__int__o *pSVar5;
		System_Action_AttachmentSlot__int__o *source;

		source = this.SlotPressed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<AttachmentSlot,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<AttachmentSlot,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.SlotPressed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_OpenPressed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.OpenPressed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.OpenPressed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_OpenPressed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.OpenPressed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.OpenPressed,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public static Vector3 get_FaceUp()
	{
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return (UnityEngine_Vector3_o)(ZEXT812(0x3f4ccccc3f19999a) << 0x20);
	}

	public static Vector3 get_FaceNormal()
	{
		Wardraft_CargoPlane_StationUi_c *method_00;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		method_00 = Wardraft_CargoPlane_StationUi_TypeInfo;
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		UVar6 = Wardraft_CargoPlane_StationUi.get_FaceUp(method_00);
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar4 = (pUVar1.rightVector).y;
		fVar2 = (pUVar1.rightVector).z;
		fVar3 = (pUVar1.rightVector).x;
		fVar5 = UVar6.y * fVar2 - UVar6.z * fVar4;
		fVar2 = UVar6.z * fVar3 - UVar6.x * fVar2;
		fVar3 = UVar6.x * fVar4 - UVar6.y * fVar3;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = SQRT(fVar3 * fVar3 + fVar5 * fVar5 + fVar2 * fVar2);
		if (fVar4 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar1.zeroVector).x;
			fVar2 = (pUVar1.zeroVector).y;
			fVar3 = (pUVar1.zeroVector).z;
		}
		else {
			fVar5 = fVar5 / fVar4;
			fVar2 = fVar2 / fVar4;
			fVar3 = fVar3 / fVar4;
		}
		UVar6.y = fVar2;
		UVar6.x = fVar5;
		UVar6.z = fVar3;
		return UVar6;
	}

	public static Vector3 get_FaceCentre()
	{
		return (UnityEngine_Vector3_o)(ZEXT812(0xbe70a3d63e051eb8) << 0x20);
	}

	public static Vector3 get_OpenPos()
	{
		Wardraft_CargoPlane_StationUi_c *method_00;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;

		method_00 = Wardraft_CargoPlane_StationUi_TypeInfo;
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		UVar1 = Wardraft_CargoPlane_StationUi.get_FaceNormal(method_00);
		UVar2.x = UVar1.x * 0.012 + 0.0;
		UVar2.y = UVar1.y * 0.012 + 0.13;
		UVar2.z = UVar1.z * 0.012 + -0.23499998;
		return UVar2;
	}

	public static Vector3 get_LabelPos()
	{
		return (UnityEngine_Vector3_o)(ZEXT812(0xbe97ced93d6353f8) << 0x20);
	}

	public static Quaternion get_StatsRot()
	{
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28) (&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
		return (UnityEngine_Quaternion_o)ZEXT816(0);
	}

	[CompilerGenerated]
	public HoloPoke get_Poke()
	{
		return this._Poke_k__BackingField;
	}

	[CompilerGenerated]
	public HoloPoke get_OpenPoke()
	{
		return this._OpenPoke_k__BackingField;
	}

	public bool get_Deployed()
	{
		return this.phase == 2;
	}

	public float get_Sweep()
	{
		return this.sweep;
	}

	private static Quaternion Facing(Vector3 localPos)
	{
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28) (&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
		return (UnityEngine_Quaternion_o)ZEXT816(0);
	}

	public static Quaternion PanelRot(int s)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_array *pUVar1;

		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo,method);
			method = extraout_x1_01;
		}
		pUVar1 = Wardraft_CargoPlane_StationUi.PanelPos;
		if (pUVar1 != null) {
			if ((uint)s < (uint)pUVar1.Length) {
				if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo,method);
				}
				if (pcRam0000000005e1ab28 == (code *)0x0) {
					pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
				}
				(*pcRam0000000005e1ab28) (&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return (UnityEngine_Quaternion_o)ZEXT816(0);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static Quaternion get_OpenRot()
	{
		UnityEngine_Quaternion_o UVar1;
		Wardraft_CargoPlane_StationUi_c *method_00;
		MethodInfo *method_01;
		undefined8 uStack_40;
		undefined8 uStack_38;

		method_00 = Wardraft_CargoPlane_StationUi_TypeInfo;
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_StationUi.get_FaceNormal(method_00);
		Wardraft_CargoPlane_StationUi.get_FaceUp(method_01);
		uStack_40 = 0;
		uStack_38 = 0;
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&uStack_40);
		UVar1.z = (float)(undefined4)uStack_38;
		UVar1.w = (float)uStack_38._4_4_;
		UVar1.x = (float)(undefined4)uStack_40;
		UVar1.y = (float)uStack_40._4_4_;
		return UVar1;
	}

	public static Quaternion get_LabelRot()
	{
		UnityEngine_Quaternion_o UVar1;
		undefined8 uStack_40;
		undefined8 uStack_38;

		uStack_40 = 0;
		uStack_38 = 0;
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&uStack_40);
		UVar1.z = (float)(undefined4)uStack_38;
		UVar1.w = (float)uStack_38._4_4_;
		UVar1.x = (float)(undefined4)uStack_40;
		UVar1.y = (float)uStack_40._4_4_;
		return UVar1;
	}

	private void Build()
	{
		TMPro_TextMeshPro_o **ppTVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Object_o *pUVar6;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar7;
		System_String_o *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		TMPro_TextMeshPro_o *pTVar10;
		long lVar11;
		UnityEngine_Transform_o *pUVar12;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_HoloPoke_Button__o *pSVar13;
		System_Collections_Generic_List_HoloPoke_Button__o *__this_00;
		undefined8 uVar14;
		MethodInfo *method_02;
		MethodInfo *pMVar15;
		MethodInfo *in_x4;
		UnityEngine_Vector3_array *pUVar16;
		TMPro_TMP_FontAsset_o *x;
		Wardraft_CargoPlane_HoloPoke_Button_o **ppWVar17;
		UnityEngine_Material_o *pUVar18;
		Wardraft_CargoPlane_HoloPoke_o *pWVar19;
		UnityEngine_Transform_array *pUVar20;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar21;
		long lVar22;
		TMPro_TextMeshPro_array *pTVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Vector3_o point;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		uint uStack_98;
		uint uStack_94;

		uStack_98 = 0;
		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		if (this.built != false) {
			return;
		}
		this.built = true;
		pUVar5 = UnityEngine_Component.get_gameObject(this);
		if (pUVar5 == null) goto LAB_026f48b8;
		iVar4 = UnityEngine_GameObject.get_layer(pUVar5);
		this.layer = iVar4;
		x = this.font;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (this.font == null) goto LAB_026f48b8;
			pUVar18 = this.font.material;
			pUVar6 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(pUVar6,pUVar18);
			if (pUVar6 == null) goto LAB_026f48b8;
			UnityEngine_Object.set_name(pUVar6,"StationUiText");
			UnityEngine_Material.set_renderQueue(pUVar6,0xbc2);
			this.textMat = pUVar6;
			func_0x026009b8(&this.textMat,pUVar6);
		}
		pUVar6 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pUVar6);
		if (pUVar6 != null) {
			UnityEngine_Object.set_name(pUVar6,"StationUi");
			this.uiMesh = pUVar6;
			func_0x026009b8(&this.uiMesh,pUVar6);
			if (this.uiMesh != null) {
				UnityEngine_Mesh.MarkDynamic(this.uiMesh);
				pUVar6 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(pUVar6);
				if (pUVar6 != null) {
					UnityEngine_Object.set_name(pUVar6,"StationLines");
					this.lineMesh = pUVar6;
					func_0x026009b8(&this.lineMesh,pUVar6);
					if (this.lineMesh != null) {
						UnityEngine_Mesh.MarkDynamic(this.lineMesh);
						Wardraft_CargoPlane_StationUi.Renderer(this,"Ui",this.uiMesh,this.uiMaterial,in_x4);
						pUVar18 = this.lineMaterial;
						Wardraft_CargoPlane_StationUi.Renderer(this,"Lines",this.lineMesh,pUVar18,in_x4);
						uStack_94 = 0;
						do {
							uVar2 = uStack_94;
							if (this._Poke_k__BackingField == null) goto LAB_026f48b8;
							pWVar21 = this.gunButtons;
							pWVar7 = Wardraft_CargoPlane_HoloPoke.Add(this._Poke_k__BackingField,uStack_94);
							if (pWVar21 == null) goto LAB_026f48b8;
							if ((uint)pWVar21.Length <= uVar2) goto LAB_026f48bc;
							pWVar21[(int)uVar2] = pWVar7;
							func_0x026009b8();
							uVar2 = uStack_94;
							pTVar23 = this.gunTexts;
							lVar22 = (long)(int)uStack_94;
							pSVar8 = System_Int32.ToString((int)&uStack_94);
							pSVar8 = System_String.Concat("Gun",pSVar8);
							pUVar9 = UnityEngine_Component.get_transform(this);
							UVar24 = UnityEngine_Vector3.zeroVector;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,pSVar8,pUVar9,UVar24, UnityEngine_Quaternion.identityQuaternion, (UnityEngine_Vector2_o)0x3cf5c2903ddd2f1a,this.textColor, pUVar18);
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar23.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_026f48c0;
							if ((uint)pTVar23.Length <= uVar2) goto LAB_026f48bc;
							pTVar23[lVar22] = pTVar10;
							func_0x026009b8(pTVar23.m_Items + lVar22,pTVar10);
							uStack_94 = uStack_94 + 1;
						} while ((int)uStack_94 < 10);
						uStack_98 = 0;
						do {
							pSVar8 = System_Int32.ToString((int)&uStack_98);
							pSVar8 = System_String.Concat("Slot_",pSVar8);
							pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar5,pSVar8);
							if (((pUVar5 == null) || (pUVar9 = UnityEngine_GameObject.get_transform(pUVar5), pUVar9 == null)) || (pUVar5 = UnityEngine_Component.get_gameObject(pUVar9), pUVar5 == null)) goto LAB_026f48b8;
							UnityEngine_GameObject.set_layer(pUVar5,this.layer);
							pUVar12 = UnityEngine_Component.get_transform(this);
							pMVar15 = 0x0;
							UnityEngine_Transform.SetParent(pUVar9,pUVar12,false);
							if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar16 = Wardraft_CargoPlane_StationUi.PanelPos;
							if (pUVar16 == null) goto LAB_026f48b8;
							if ((uint)pUVar16.Length <= uStack_98) {
		LAB_026f48bc:
								ThrowIndexOutOfRangeException();
							}
							UnityEngine_Transform.set_localPosition(pUVar9,pUVar16[(int)uStack_98]);
							UVar26 = Wardraft_CargoPlane_StationUi.PanelRot(uStack_98,method_02);
							UnityEngine_Transform.set_localRotation(pUVar9,UVar26);
							uVar2 = uStack_98;
							pUVar20 = this.slotRoots;
							if (pUVar20 == null) goto LAB_026f48b8;
							lVar11 = (long)(int)uStack_98;
							lVar22 = func_0x02600b70(pUVar9,(((pUVar20.obj).klass)._1).element_class);
							if (lVar22 == 0) {
		LAB_026f48c0:
								uVar14 = func_0x02600cac();
								FUN_02600b5c(uVar14,0);
							}
							if ((uint)pUVar20.Length <= uVar2) goto LAB_026f48bc;
							pUVar20[lVar11] = pUVar9;
							func_0x026009b8(pUVar20.m_Items + lVar11,pUVar9);
							uVar2 = uStack_98;
							pTVar23 = this.slotLabels;
							lVar22 = (long)(int)uStack_98;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,"Label",pUVar9, (UnityEngine_Vector3_o)(ZEXT812(0xbb03126f3d072b02) << 0x20), UnityEngine_Quaternion.identityQuaternion, (UnityEngine_Vector2_o)0x3c9ba5e33e75c290,this.dimColor,pMVar15);
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar23.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_026f48c0;
							if ((uint)pTVar23.Length <= uVar2) goto LAB_026f48bc;
							pTVar23[lVar22] = pTVar10;
							func_0x026009b8(pTVar23.m_Items + lVar22,pTVar10);
							uVar2 = uStack_98;
							pTVar23 = this.slotLabels;
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((uint)pTVar23.Length <= uStack_98) goto LAB_026f48bc;
							pTVar10 = pTVar23[(int)uStack_98];
							if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar8 = Wardraft_Weapons_Attachments_AttachmentCatalog.SlotName((byte)uVar2);
							if (pTVar10 == null) goto LAB_026f48b8;
							pMVar15 = 0x0;
							TMPro_TMP_Text.SetText(pTVar10,pSVar8,true);
							uVar2 = uStack_98;
							pTVar23 = this.slotValues;
							lVar22 = (long)(int)uStack_98;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,"Value",pUVar9, (UnityEngine_Vector3_o)(ZEXT812(0xbb03126fbc449ba6) << 0x20), UnityEngine_Quaternion.identityQuaternion, (UnityEngine_Vector2_o)0x3cf5c28f3e19999b,this.textColor,pMVar15);
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar23.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_026f48c0;
							if ((uint)pTVar23.Length <= uVar2) goto LAB_026f48bc;
							pTVar23[lVar22] = pTVar10;
							func_0x026009b8(pTVar23.m_Items + lVar22,pTVar10);
							uVar2 = uStack_98;
							pTVar23 = this.prevTexts;
							lVar22 = (long)(int)uStack_98;
							UVar24.z = -0.0025;
							UVar24.x = -0.10400001;
							UVar24.y = -0.012;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,"Prev",pUVar9,UVar24, UnityEngine_Quaternion.identityQuaternion, (UnityEngine_Vector2_o)0x3d4ac0833d4ccccd,this.textColor,pMVar15);
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar23.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_026f48c0;
							if ((uint)pTVar23.Length <= uVar2) goto LAB_026f48bc;
							pTVar23[lVar22] = pTVar10;
							func_0x026009b8(pTVar23.m_Items + lVar22,pTVar10);
							pTVar23 = this.prevTexts;
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((uint)pTVar23.Length <= uStack_98) goto LAB_026f48bc;
							if (pTVar23[(int)uStack_98] == null) goto LAB_026f48b8;
							pMVar15 = 0x0;
							TMPro_TMP_Text.SetText(pTVar23[(int)uStack_98],"<", true);
							pTVar23 = this.prevTexts;
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((uint)pTVar23.Length <= uStack_98) goto LAB_026f48bc;
							if (pTVar23[(int)uStack_98] == null) goto LAB_026f48b8;
							TMPro_TMP_Text.set_fontStyle(pTVar23[(int)uStack_98],1);
							uVar2 = uStack_98;
							pTVar23 = this.nextTexts;
							lVar22 = (long)(int)uStack_98;
							UVar25.z = -0.0025;
							UVar25.x = 0.10400001;
							UVar25.y = -0.012;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,"Next",pUVar9,UVar25, UnityEngine_Quaternion.identityQuaternion, (UnityEngine_Vector2_o)0x3d4ac0833d4ccccd,this.textColor,pMVar15);
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar23.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_026f48c0;
							if ((uint)pTVar23.Length <= uVar2) goto LAB_026f48bc;
							pTVar23[lVar22] = pTVar10;
							func_0x026009b8(pTVar23.m_Items + lVar22,pTVar10);
							pTVar23 = this.nextTexts;
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((uint)pTVar23.Length <= uStack_98) goto LAB_026f48bc;
							if (pTVar23[(int)uStack_98] == null) goto LAB_026f48b8;
							pMVar15 = 0x0;
							TMPro_TMP_Text.SetText(pTVar23[(int)uStack_98],">", true);
							pTVar23 = this.nextTexts;
							if (pTVar23 == null) goto LAB_026f48b8;
							if ((uint)pTVar23.Length <= uStack_98) goto LAB_026f48bc;
							if (pTVar23[(int)uStack_98] == null) goto LAB_026f48b8;
							TMPro_TMP_Text.set_fontStyle(pTVar23[(int)uStack_98],1);
							uVar2 = uStack_98;
							if (this._Poke_k__BackingField == null) goto LAB_026f48b8;
							lVar22 = (long)(int)uStack_98;
							pWVar21 = this.prevButtons;
							pWVar7 = Wardraft_CargoPlane_HoloPoke.Add(this._Poke_k__BackingField,uStack_98 + 100);
							if (pWVar21 == null) goto LAB_026f48b8;
							if ((uint)pWVar21.Length <= uVar2) goto LAB_026f48bc;
							pWVar21[lVar22] = pWVar7;
							func_0x026009b8();
							uVar2 = uStack_98;
							if (this._Poke_k__BackingField == null) goto LAB_026f48b8;
							lVar22 = (long)(int)uStack_98;
							pWVar21 = this.nextButtons;
							pWVar7 = Wardraft_CargoPlane_HoloPoke.Add(this._Poke_k__BackingField,uStack_98 + 200);
							if (pWVar21 == null) goto LAB_026f48b8;
							if ((uint)pWVar21.Length <= uVar2) goto LAB_026f48bc;
							pWVar21[lVar22] = pWVar7;
							func_0x026009b8();
							uStack_98 = uStack_98 + 1;
						} while ((int)uStack_98 < 5);
						if (this._OpenPoke_k__BackingField != null) {
							pWVar7 = Wardraft_CargoPlane_HoloPoke.Add(this._OpenPoke_k__BackingField,900);
							ppWVar17 = &this.openButton;
							*ppWVar17 = pWVar7;
							func_0x026009b8(ppWVar17,pWVar7);
							pUVar12 = UnityEngine_Component.get_transform(this);
							pUVar9 = pUVar12;
							if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
								pUVar9 =  func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo);
							}
							UVar24 = Wardraft_CargoPlane_StationUi.get_OpenPos(pUVar9);
							UVar26 = Wardraft_CargoPlane_StationUi.get_OpenRot(method_00);
							point.z = -0.003;
							point.x = 0.022;
							point.y = 0.0;
							UVar25 = UnityEngine_Quaternion.op_Multiply(UVar26,point);
							UVar26 = Wardraft_CargoPlane_StationUi.get_OpenRot(method_01);
							localPos.y = UVar24.y + UVar25.y;
							localPos.x = UVar24.x + UVar25.x;
							localPos.z = UVar24.z + UVar25.z;
							pTVar10 = Wardraft_CargoPlane_StationUi.Text(this,"OpenLabel",pUVar12,localPos,UVar26, (UnityEngine_Vector2_o)0x3d0b43963e666667,this.textColor,pMVar15);
							ppTVar1 = &this.openText;
							this.openText = pTVar10;
							func_0x026009b8(ppTVar1,pTVar10);
							if (this.openText != null) {
								TMPro_TMP_Text.SetText(this.openText,"GUN ATTACHMENTS",true);
								if (*ppTVar1 != null) {
									TMPro_TMP_Text.set_characterSpacing(*ppTVar1,3.0);
									if (*ppTVar1 != null) {
										TMPro_TMP_Text.set_alignment(*ppTVar1,0x201);
										if ((*ppTVar1 != null) && (pUVar5 = UnityEngine_Component.get_gameObject(*ppTVar1), pUVar5 != null)) {
											UnityEngine_GameObject.SetActive(pUVar5,false);
											pWVar19 = this._Poke_k__BackingField;
											pSVar13 =  func_0x02600c80(System_Action<HoloPoke_Button>_TypeInfo);
											System_Action<object>.ctor(pSVar13,this, (longlong)Method_Wardraft_CargoPlane_StationUi_OnPoke__, 0x0);
											if (pWVar19 != null) {
												Wardraft_CargoPlane_HoloPoke.add_Pressed(pWVar19,pSVar13);
												pWVar19 = this._OpenPoke_k__BackingField;
												pSVar13 =  func_0x02600c80(System_Action<HoloPoke_Button>_TypeInfo);
												System_Action<object>.ctor(pSVar13,this, (longlong)Method_Wardraft_CargoPlane_StationUi_<Build>b__107_0__, 0x0);
												if (pWVar19 != null) {
													Wardraft_CargoPlane_HoloPoke.add_Pressed(pWVar19,pSVar13);
													this.dirty = true;
													if ((this._Poke_k__BackingField != null) && (__this_00 = this._Poke_k__BackingField.buttons, __this_00 != null)) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_b0, __this_00,  Method_System_Collections_Generic_List<HoloPoke_Button>_GetEnumerator__);
														while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0, 

																										Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_MoveNext__), bVar3) {
															*(undefined1 *)((long)&SStack_b0._current[4].monitor + 4) = 0;
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_Dispose__);
														if (*ppWVar17 != null) {
															(*ppWVar17).enabled = false;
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
		LAB_026f48b8:
		ThrowNullReferenceException();
	}

	private static Vector3 ArrowLocal(int d)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = *(undefined4 *)(&UNK_01157a20 /* constant table: float[] {0.104, -0.104, 0.45, 0.05} or int[] {1037368821, -1110114827, 1055286886, 1028443341} */ + (ulong)(d == 0) * 4);
		UVar1.y = -0.012;
		UVar1.z = 0.0;
		return UVar1;
	}

	private MeshRenderer Renderer(string n, Mesh m, Material mat)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,this.layer);
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_02 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_02,m);
					__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,mat);
						UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
						UnityEngine_Renderer.set_receiveShadows(__this_03,false);
						UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
						UnityEngine_Renderer.set_reflectionProbeUsage(__this_03,0);
						return __this_03;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private TextMeshPro Text(string n, Transform parent, Vector3 localPos, Quaternion localRot, Vector2 size, Color c)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		TMPro_TMP_FontAsset_o *x;
		UnityEngine_Object_o *x_00;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,this.layer);
			pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar2 != null) {
					UnityEngine_Transform.set_localPosition(pUVar2,localPos);
					pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar2 != null) {
						UnityEngine_Transform.set_localRotation(pUVar2,localRot);
						__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
						x = this.font;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							if (__this_01 == null) goto LAB_026f4dac;
							TMPro_TMP_Text.set_font(__this_01,this.font);
						}
						x_00 = this.textMat;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar1) {
							if (__this_01 == null) goto LAB_026f4dac;
							(*(__this_01.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_01,this.textMat, (__this_01.klass.vtable)._68_set_fontSharedMaterial.method);
						}
						else if (__this_01 == null) goto LAB_026f4dac;
						(*(__this_01.klass.vtable)._23_set_color.methodPtr) (c.r,c.g,c.b,c.a,__this_01,(__this_01.klass.vtable)._23_set_color.method);
						TMPro_TMP_Text.set_alignment(__this_01,0x202);
						TMPro_TMP_Text.set_enableWordWrapping(__this_01,false);
						TMPro_TMP_Text.set_enableAutoSizing(__this_01,true);
						TMPro_TMP_Text.set_fontSizeMin(__this_01,0.04);
						TMPro_TMP_Text.set_fontSizeMax(__this_01,size.y * 7.2);
						TMPro_TMP_Text.set_characterSpacing(__this_01,2.0);
						__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
						if (__this_02 != null) {
							UnityEngine_RectTransform.set_sizeDelta(__this_02,size);
							__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
							if (__this_03 != null) {
								UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
								UnityEngine_Renderer.set_receiveShadows(__this_03,false);
								UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
								UnityEngine_Renderer.set_reflectionProbeUsage(__this_03,0);
								return __this_01;
							}
						}
					}
				}
			}
		}
		LAB_026f4dac:
		ThrowNullReferenceException();
	}

	public static void ArcPose(int i, out Vector3 c, out Quaternion q, float open = 1)
	{
		float fVar1;
		float fVar3;
		float fVar4;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar9;
		float fStack_58;
		float fStack_54;
		float fVar2;
		float fVar5;

		func_0x05699b70(((float)i + -4.5) * 0.29090908 * open,&fStack_54,&fStack_58);
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = (Wardraft_CargoPlane_StationUi.Eye).x;
		c.y = 0.075;
		c.z = fStack_58 * 0.55 + -0.95;
		c.x = fStack_54 * 0.55 + fVar4;
		forward.y = 0.0;
		forward.x = fStack_54;
		forward.z = fStack_58;
		UVar9 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
		fVar7 = UVar9.w;
		fVar5 = UVar9.z;
		fVar2 = UVar9.y;
		fVar4 = UVar9.x;
		UVar9 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3f75be0b));
		fVar8 = UVar9.w;
		fVar6 = UVar9.z;
		fVar3 = UVar9.y;
		fVar1 = UVar9.x;
		q.x = (fVar2 * fVar6 + fVar7 * fVar1 + fVar4 * fVar8) - fVar5 * fVar3;
		q.y = (fVar5 * fVar1 + fVar7 * fVar3 + fVar2 * fVar8) - fVar4 * fVar6;
		q.z = (fVar4 * fVar3 + fVar7 * fVar6 + fVar5 * fVar8) - fVar2 * fVar1;
		q.w = ((fVar7 * fVar8 - fVar4 * fVar1) - fVar2 * fVar3) - fVar5 * fVar6;
		return;
	}

	private void SetRect(HoloPoke.Button b, Vector3 localC, Quaternion localQ, float hx, float hy)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar8 = localQ.w;
		fVar7 = localQ.z;
		fVar6 = localQ.y;
		fVar11 = localQ.x;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar13 = UnityEngine_Transform.TransformPoint(pUVar1,localC.x,localC.y,localC.z);
			if (b != null) {
				(b.center).x = UVar13.x;
				(b.center).y = UVar13.y;
				(b.center).z = UVar13.z;
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UVar14 = UnityEngine_Transform.get_rotation(pUVar1);
					fVar5 = UVar14.w;
					fVar4 = UVar14.z;
					fVar3 = UVar14.y;
					fVar2 = UVar14.x;
					fVar10 = (fVar11 * fVar4 + fVar6 * fVar5 + fVar8 * fVar3) - fVar7 * fVar2;
					fVar12 = (fVar7 * fVar3 + fVar11 * fVar5 + fVar8 * fVar2) - fVar6 * fVar4;
					fVar9 = (fVar6 * fVar2 + fVar7 * fVar5 + fVar8 * fVar4) - fVar11 * fVar3;
					fVar11 = ((fVar8 * fVar5 - fVar11 * fVar2) - fVar6 * fVar3) - fVar7 * fVar4;
					UVar14.y = fVar10;
					UVar14.x = fVar12;
					UVar14.w = fVar11;
					UVar14.z = fVar9;
					UVar13 = UnityEngine_Quaternion.op_Multiply(UVar14,UnityEngine_Vector3.backVector);
					(b.normal).x = UVar13.x;
					(b.normal).y = UVar13.y;
					(b.normal).z = UVar13.z;
					rotation.y = fVar10;
					rotation.x = fVar12;
					rotation.w = fVar11;
					rotation.z = fVar9;
					UVar13 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.rightVector);
					(b.right).x = UVar13.x;
					(b.right).y = UVar13.y;
					(b.right).z = UVar13.z;
					rotation_00.y = fVar10;
					rotation_00.x = fVar12;
					rotation_00.w = fVar11;
					rotation_00.z = fVar9;
					UVar13 = UnityEngine_Quaternion.op_Multiply(rotation_00,UnityEngine_Vector3.upVector);
					(b.up).x = UVar13.x;
					(b.up).y = UVar13.y;
					(b.up).z = UVar13.z;
					b.hx = hx;
					b.hy = hy;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnPoke(HoloPoke.Button b)
	{
		uint uVar1;
		uint uVar2;
		System_Action_int__o *pSVar3;
		undefined4 uVar4;
		System_Single_array *pSVar5;
		System_Action_AttachmentSlot__int__o *pSVar6;

		if (b != null) {
			uVar2 = b.id;
			if ((int)uVar2 < 100) {
				pSVar5 = this.btnFlash;
				if (pSVar5 == null) goto LAB_026f5298;
				if ((uint)pSVar5.Length <= uVar2) goto LAB_026f529c;
				pSVar5[(int)uVar2] = 1.0;
				pSVar3 = this.GunPressed;
				this.dirty = true;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,(long)(int)uVar2,pSVar3.method);
					return;
				}
			}
			else {
				pSVar5 = this.btnFlash;
				if (pSVar5 == null) goto LAB_026f5298;
				uVar1 = ((uint)(199 < (int)uVar2) | uVar2 % 100 << 1) + 10;
				if ((uint)pSVar5.Length <= uVar1) {
		LAB_026f529c:
					ThrowIndexOutOfRangeException();
				}
				pSVar5[uVar1] = 1.0;
				pSVar6 = this.SlotPressed;
				this.dirty = true;
				if (pSVar6 != null) {
					uVar4 = 0xffffffff;
					if (199 < (int)uVar2) {
						uVar4 = 1;
					}
					(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,uVar2 % 100,uVar4,pSVar6.method);
					return;
				}
			}
			return;
		}
		LAB_026f5298:
		ThrowNullReferenceException();
	}

	public void Show(string[] gunNames, int selectedIndex, GunSpec spec, Loadout l)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		uint uVar4;
		byte slot;
		bool bVar5;
		byte id;
		System_String_o *sourceText;
		System_String_array *extraout_x1;
		System_String_array *method_00;
		TMPro_TextMeshPro_array *pTVar6;
		System_String_o **ppSVar7;
		System_Single_array *pSVar8;
		ulong uVar9;
		TMPro_TextMeshPro_o *pTVar10;
		System_Boolean_array *pSVar11;
		uint uVar12;
		long lVar13;
		System_String_o **ppSVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_88 [4];

		method_00 = gunNames;
		aWStack_88[0].code = l.code;
		Wardraft_CargoPlane_StationUi.Build(this,method_00);
		this.selected = selectedIndex;
		lVar13 = 0;
		ppSVar14 = gunNames.m_Items;
		do {
			pTVar6 = this.gunTexts;
			if (pTVar6 == null) goto LAB_026f55f8;
			uVar12 = (uint)lVar13;
			if (((uint)pTVar6.Length <= uVar12) || (((ppSVar7 = &"", gunNames != 0x0 && (uVar4 = (uint)gunNames.Length, (int)uVar12 < (int)uVar4)) && (ppSVar7 = ppSVar14, uVar4 <= uVar12)))) goto LAB_026f55fc;
			if (pTVar6[lVar13] == null) goto LAB_026f55f8;
			TMPro_TMP_Text.SetText(pTVar6[lVar13],*ppSVar7,true);
			pTVar6 = this.gunTexts;
			if (pTVar6 == null) goto LAB_026f55f8;
			if ((uint)pTVar6.Length <= uVar12) goto LAB_026f55fc;
			fVar15 = 1.0;
			fVar16 = 1.0;
			fVar17 = 0.95;
			if (uVar12 != this.selected) {
				fVar17 = (this.dimColor).r;
				fVar16 = (this.dimColor).g;
				fVar15 = (this.dimColor).b;
			}
			pSVar8 = this.gunAppear;
			if (pSVar8 == null) goto LAB_026f55f8;
			if ((uint)pSVar8.Length <= uVar12) goto LAB_026f55fc;
			pTVar10 = pTVar6[lVar13];
			fVar18 = pSVar8[lVar13];
			if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pTVar10 == null) goto LAB_026f55f8;
			(*(pTVar10.klass.vtable)._23_set_color.methodPtr) (fVar17,fVar16,fVar15,fVar18,pTVar10,(pTVar10.klass.vtable)._23_set_color.method);
			lVar13 = lVar13 + 1;
			ppSVar14 = ppSVar14 + 1;
		} while ((int)lVar13 != 10);
		uVar9 = 0;
		do {
			pSVar11 = this.slotOn;
			slot = (byte)uVar9;
			if (spec == null) {
				bVar5 = false;
			}
			else {
				bVar5 = Wardraft_Weapons_Attachments_GunSpec.SlotAvailable(spec,slot);
			}
			if (pSVar11 == null) goto LAB_026f55f8;
			if ((uint)pSVar11.Length <= uVar9) goto LAB_026f55fc;
			pSVar11[uVar9] = bVar5;
			pSVar11 = this.slotOn;
			if (pSVar11 == null) goto LAB_026f55f8;
			if ((uint)pSVar11.Length <= uVar9) goto LAB_026f55fc;
			if (pSVar11[uVar9] != false) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_88,slot);
				pTVar6 = this.slotValues;
				if (pTVar6 == null) {
		LAB_026f55f8:
					ThrowNullReferenceException();
				}
				if ((uint)pTVar6.Length <= uVar9) {
		LAB_026f55fc:
					ThrowIndexOutOfRangeException();
				}
				pTVar10 = pTVar6[uVar9];
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (id == 0) {
					sourceText = Wardraft_Weapons_Attachments_AttachmentCatalog.NoneName(slot);
				}
				else {
					sourceText = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(id);
				}
				if (pTVar10 == null) goto LAB_026f55f8;
				TMPro_TMP_Text.SetText(pTVar10,sourceText,true);
				pTVar6 = this.slotValues;
				if (pTVar6 == null) goto LAB_026f55f8;
				if ((uint)pTVar6.Length <= uVar9) goto LAB_026f55fc;
				pTVar10 = pTVar6[uVar9];
				if (pTVar10 == null) goto LAB_026f55f8;
				bVar5 = id != 0;
				lVar13 = 0x50;
				if (bVar5) {
					lVar13 = 0x40;
				}
				lVar1 = 0x54;
				if (bVar5) {
					lVar1 = 0x44;
				}
				lVar2 = 0x58;
				if (bVar5) {
					lVar2 = 0x48;
				}
				lVar3 = 0x5c;
				if (bVar5) {
					lVar3 = 0x4c;
				}
				(*(pTVar10.klass.vtable)._23_set_color.methodPtr) (*(undefined4 *)((long)&this.klass + lVar13), *(undefined4 *)((long)&this.klass + lVar1), *(undefined4 *)((long)&this.klass + lVar2), *(undefined4 *)((long)&this.klass + lVar3),pTVar10, (pTVar10.klass.vtable)._23_set_color.method);
			}
			uVar9 = uVar9 + 1;
			if (uVar9 == 5) {
				this.lastT = -2.0;
				this.dirty = true;
				return;
			}
		} while( true );
	}

	private static Color Fade(Color c, float a)
	{
		UnityEngine_Color_o UVar1;

		UVar1.b = c.b;
		UVar1.a = a;
		UVar1.r = (float)(int)c._0_8_;
		UVar1.g = (float)(int)((ulong)c._0_8_ >> 0x20);
		return UVar1;
	}

	public void Drive(StationPhase p, float tInPhase, float deployTime, bool userInZone, float closeT = -1)
	{
		Wardraft_CargoPlane_StationUi.Build(this,(ulong)(uint)p);
		if ((this.phase != p) || (this.inZone != userInZone)) {
			this.dirty = true;
		}
		this.phase = p;
		this.phaseT = tInPhase;
		this.inZone = userInZone;
		if ((this.deployT != deployTime) || (this.closeT != closeT)) {
			this.dirty = true;
		}
		this.deployT = deployTime;
		this.closeT = closeT;
		return;
	}

	private float UiOut(int order)
	{
		float fVar1;
		float fVar2;

		fVar1 = 1.0;
		if (((0.0 <= this.closeT) && (fVar2 = (this.closeT + (float)order * -0.025) / 0.3, 0.0 < fVar2)) && (fVar1 = 0.0, fVar2 < 1.0)) {
			fVar1 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
		}
		return fVar1;
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_HoloPoke_Button__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar3;
		ulong uVar4;
		System_Single_array *pSVar5;
		float fVar6;
		float fVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.built == false) {
			return;
		}
		fVar6 = UnityEngine_Time.get_deltaTime();
		if (this.phase == 2) {
			if (this._Poke_k__BackingField == null) goto LAB_026f5960;
			Wardraft_CargoPlane_HoloPoke.Tick(this._Poke_k__BackingField);
		}
		if (this.openAppear != 1.0) {
			this.openAppear = 1.0;
			this.dirty = true;
		}
		if (this.openButton != null) {
			this.openButton.enabled = true;
			if (this._OpenPoke_k__BackingField != null) {
				Wardraft_CargoPlane_HoloPoke.Tick(this._OpenPoke_k__BackingField);
				pWVar3 = this.openButton;
				if (pWVar3 != null) {
					if ((0.001 < pWVar3.hover) || (0.0001 < pWVar3.depth)) {
						this.dirty = true;
					}
					if (0.0 < this.openFlash) {
						fVar7 = this.openFlash + fVar6 * -4.0;
						if (fVar7 <= 0.0) {
							fVar7 = 0.0;
						}
						this.openFlash = fVar7;
						this.dirty = true;
					}
					pSVar5 = this.btnFlash;
					if (pSVar5 != null) {
						uVar1 = (uint)pSVar5.Length;
						if (0 < (long)((ulong)uVar1 << 0x20)) {
							uVar4 = 0;
							do {
								if (0.0 < pSVar5[uVar4]) {
									fVar7 = pSVar5[uVar4] - fVar6 * 3.0;
									if (fVar7 <= 0.0) {
										fVar7 = 0.0;
									}
									pSVar5[uVar4] = fVar7;
									this.dirty = true;
								}
								uVar4 = uVar4 + 1;
							} while ((long)uVar4 < (long)(int)uVar1);
						}
						method_00 = extraout_x1;
						if (this.phase == 2) {
							if ((this._Poke_k__BackingField == null) || (__this_00 = this._Poke_k__BackingField.buttons, __this_00 == null)) goto LAB_026f5960;
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_List<HoloPoke_Button>_GetEnumerator__);
							do {
								bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_MoveNext__);
								if (!bVar2) goto LAB_026f5910;
							} while ((*(float *)&SStack_48._current[5].klass <= 0.001) && (*(float *)((long)&SStack_48._current[5].klass + 4) <= 0.0001));
							this.dirty = true;
		LAB_026f5910:
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_Dispose__);
							method_00 = extraout_x1_00;
						}
						if (this.dirty != false) {
							this.dirty = false;
							Wardraft_CargoPlane_StationUi.Layout(this,method_00);
							Wardraft_CargoPlane_StationUi.Draw(this,method_01);
							method_00 = extraout_x1_01;
						}
						Wardraft_CargoPlane_StationUi.DrawLines(this,method_00);
						return;
					}
				}
			}
		}
		LAB_026f5960:
		ThrowNullReferenceException();
	}

	private void Layout()
	{
		System_String_o **ppSVar1;
		int iVar2;
		undefined1 auVar3 [12];
		ulonglong uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		bool bVar9;
		bool bVar10;
		UnityEngine_GameObject_o *pUVar11;
		TMPro_TextMeshPro_o *pTVar12;
		System_String_o *pSVar13;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		Wardraft_CargoPlane_StationUi_c *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x2;
		UnityEngine_Quaternion_o *q;
		MethodInfo *pMVar14;
		MethodInfo *in_x3;
		System_Boolean_array *pSVar15;
		System_Single_array *pSVar16;
		UnityEngine_Transform_array *pUVar17;
		UnityEngine_Vector3_array *pUVar18;
		TMPro_TextMeshPro_array *pTVar19;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar20;
		ulong uVar21;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar22;
		uint uVar23;
		long lVar24;
		System_String_o *b;
		UnityEngine_Transform_o *pUVar25;
		int iVar26;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o localC;
		UnityEngine_Vector3_o localC_00;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o localC_01;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar40;
		UnityEngine_Quaternion_o value_02;
		UnityEngine_Vector3_o point;
		UnityEngine_Quaternion_o localQ;
		float fStack_fc;
		float fStack_e8;
		float fStack_e0;
		UnityEngine_Quaternion_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		fStack_e8 = 0.15;
		UStack_b0.z = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.w = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_fc = 0.08;
		fVar31 = this.holoY;
		fVar28 = this.deployT;
		iVar2 = this.phase;
		iVar26 = 0;
		uVar23 = 0;
		if (fVar28 <= 0.0) {
			fVar28 = 0.0;
		}
		do {
			pSVar15 = this.slotOn;
			if (pSVar15 == null) goto LAB_026f67b4;
			if ((uint)pSVar15.Length <= uVar23) goto LAB_026f67b8;
			if (pSVar15[(int)uVar23] == false) {
				fVar37 = 0.0;
			}
			else {
				fVar37 = 1.0;
				if (iVar2 != 2) {
					fVar32 = (fVar28 - ((float)iVar26 * 0.09 + 0.4)) / 0.26;
					fVar37 = 0.0;
					if (0.0 <= fVar32) {
						fVar37 = fVar32;
					}
				}
				iVar26 = iVar26 + 1;
				fVar32 = 1.0;
				if (((0.0 <= this.closeT) && (fVar33 = (this.closeT + (float)iVar26 * -0.025) / 0.3, fVar32 = 1.0, 0.0 < fVar33)) && (fVar32 = 0.0, fVar33 < 1.0)) {
					fVar32 = 1.0 - fVar33 * fVar33 * (3.0 - (fVar33 + fVar33));
				}
				fVar37 = fVar37 * fVar32;
			}
			pSVar16 = this.slotAppear;
			if (pSVar16 == null) goto LAB_026f67b4;
			if ((uint)pSVar16.Length <= uVar23) goto LAB_026f67b8;
			pSVar16[(int)uVar23] = fVar37;
			pUVar17 = this.slotRoots;
			if (pUVar17 == null) goto LAB_026f67b4;
			if ((uint)pUVar17.Length <= uVar23) goto LAB_026f67b8;
			pUVar25 = pUVar17[(int)uVar23];
			if ((pUVar25 == null) || (pUVar11 = UnityEngine_Component.get_gameObject(pUVar25), pUVar11 == null)) goto LAB_026f67b4;
			bVar9 = UnityEngine_GameObject.get_activeSelf(pUVar11);
			if (0.01 < fVar37 != bVar9) {
				pUVar11 = UnityEngine_Component.get_gameObject(pUVar25);
				if (pUVar11 == null) goto LAB_026f67b4;
				in_x2 = 0x0;
				UnityEngine_GameObject.SetActive(pUVar11,0.01 < fVar37);
			}
			if (0.01 < fVar37) {
				if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar32 = fVar37;
				if (1.0 < fVar37) {
					fVar32 = 1.0;
				}
				fVar32 = 1.0 - fVar32;
				pUVar18 = Wardraft_CargoPlane_StationUi.PanelPos;
				if (fVar37 < 0.0) {
					fVar32 = 1.0;
				}
				if (pUVar18 == null) goto LAB_026f67b4;
				if ((uint)pUVar18.Length <= uVar23) goto LAB_026f67b8;
				fVar33 = 1.0 - fVar32 * fVar32 * fVar32;
				fVar32 = fVar33;
				if (1.0 < fVar33) {
					fVar32 = 1.0;
				}
				if (fVar33 < 0.0) {
					fVar32 = 0.0;
				}
				UVar38.x = fVar32 * pUVar18[(int)uVar23].x + 0.0;
				UVar38.y = fVar31 + fVar32 * (pUVar18[(int)uVar23].y - fVar31);
				UVar38.z = fVar32 * pUVar18[(int)uVar23].z + 0.0;
				UnityEngine_Transform.set_localPosition(pUVar25,UVar38);
				UVar40 = Wardraft_CargoPlane_StationUi.PanelRot(uVar23,method_03);
				UnityEngine_Transform.set_localRotation(pUVar25,UVar40);
				fVar33 = fVar37 * 1.6;
				fVar32 = fVar33;
				if (1.0 < fVar33) {
					fVar32 = 1.0;
				}
				fVar34 = fVar33 + -0.6;
				if (fVar33 < 0.0) {
					fVar32 = 0.0;
				}
				fVar33 = 1.0 - fVar32;
				if (fVar32 < 0.0) {
					fVar33 = 1.0;
				}
				fVar32 = 1.0 - fVar33 * fVar33 * fVar33;
				bVar9 = fVar32 < 0.0;
				if (1.0 < fVar32) {
					fVar32 = 1.0;
				}
				fVar33 = fVar34;
				if (1.0 < fVar34) {
					fVar33 = 1.0;
				}
				fVar32 = fVar32 * 0.85 + 0.15;
				if (bVar9) {
					fVar32 = fStack_e8;
				}
				if (fVar34 < 0.0) {
					fVar33 = 0.0;
				}
				fVar34 = 1.0 - fVar33;
				if (fVar33 < 0.0) {
					fVar34 = 1.0;
				}
				fVar34 = 1.0 - fVar34 * fVar34 * fVar34;
				fVar33 = fVar34;
				if (1.0 < fVar34) {
					fVar33 = 1.0;
				}
				fVar33 = fVar33 * 0.92 + 0.08;
				if (fVar34 < 0.0) {
					fVar33 = fStack_fc;
				}
				UVar39.y = fVar33;
				UVar39.x = fVar32;
				UVar39.z = 1.0;
				UnityEngine_Transform.set_localScale(pUVar25,UVar39);
				pTVar19 = this.slotLabels;
				if (pTVar19 == null) goto LAB_026f67b4;
				if ((uint)pTVar19.Length <= uVar23) goto LAB_026f67b8;
				pTVar12 = pTVar19[(int)uVar23];
				if (pTVar12 == null) goto LAB_026f67b4;
				fVar33 = (this.textColor).r;
				fVar34 = (this.textColor).g;
				fVar32 = (this.textColor).b;
				(*(pTVar12.klass.vtable)._23_set_color.methodPtr) ((this.dimColor).r,(this.dimColor).g,(this.dimColor).b,fVar37,pTVar12, (pTVar12.klass.vtable)._23_set_color.method);
				pTVar19 = this.slotValues;
				if (pTVar19 == null) goto LAB_026f67b4;
				if ((uint)pTVar19.Length <= uVar23) goto LAB_026f67b8;
				pTVar12 = pTVar19[(int)uVar23];
				if (pTVar12 == null) goto LAB_026f67b4;
				(*(pTVar12.klass.vtable)._22_get_color.methodPtr) (pTVar12,(pTVar12.klass.vtable)._22_get_color.method);
				(*(pTVar12.klass.vtable)._23_set_color.methodPtr) (pTVar12,(pTVar12.klass.vtable)._23_set_color.method);
				bVar9 = true;
				do {
					bVar10 = bVar9;
					if (bVar10) {
						pWVar20 = this.prevButtons;
						if (pWVar20 == null) goto LAB_026f67b4;
						if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
						pTVar19 = this.prevTexts;
					}
					else {
						pWVar20 = this.nextButtons;
						if (pWVar20 == null) goto LAB_026f67b4;
						if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
						pTVar19 = this.nextTexts;
					}
					if (pTVar19 == null) goto LAB_026f67b4;
					if ((uint)pTVar19.Length <= uVar23) goto LAB_026f67b8;
					pTVar12 = pTVar19[(int)uVar23];
					if (pTVar12 == null) goto LAB_026f67b4;
					pWVar27 = pWVar20[(int)uVar23];
					(*(pTVar12.klass.vtable)._23_set_color.methodPtr) (fVar33,fVar34,fVar32,fVar37,pTVar12,(pTVar12.klass.vtable)._23_set_color.method);
					pUVar25 = TMPro_TextMeshPro.get_transform(pTVar12);
					if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo);
					}
					if ((pWVar27 == null) || (pUVar25 == null)) goto LAB_026f67b4;
					fVar29 = (float)NEON_fminnm(pWVar27.depth,0x3c23d70a);
					value.z = fVar29 + -0.0025 + 0.0;
					uVar30 = 0xbdd4fdf5;
					if (!bVar10) {
						uVar30 = 0x3dd4fdf5;
					}
					value.y = -0.012;
					value.x = (float)uVar30;
					UnityEngine_Transform.set_localPosition(pUVar25,value);
					bVar9 = false;
				} while (bVar10);
				if (iVar2 == 2) {
					pSVar15 = this.slotOn;
					if (pSVar15 == null) goto LAB_026f67b4;
					if ((uint)pSVar15.Length <= uVar23) goto LAB_026f67b8;
					bVar9 = pSVar15[(int)uVar23];
				}
				else {
					bVar9 = false;
				}
				pWVar20 = this.prevButtons;
				if (pWVar20 == null) goto LAB_026f67b4;
				if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
				pWVar22 = this.nextButtons;
				if (pWVar22 == null) goto LAB_026f67b4;
				if ((uint)pWVar22.Length <= uVar23) goto LAB_026f67b8;
				if (pWVar22[(int)uVar23] == null) goto LAB_026f67b4;
				pWVar27 = pWVar20[(int)uVar23];
				pWVar22[(int)uVar23].enabled = bVar9;
				if (pWVar27 == null) goto LAB_026f67b4;
				pWVar27.enabled = bVar9;
				if (bVar9 != false) {
					pMVar14 = extraout_x1;
					if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar14 = extraout_x1_00;
					}
					UVar40 = Wardraft_CargoPlane_StationUi.PanelRot(uVar23,pMVar14);
					pWVar20 = this.prevButtons;
					if (pWVar20 == null) goto LAB_026f67b4;
					if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
					pUVar18 = Wardraft_CargoPlane_StationUi.PanelPos;
					if (pUVar18 == null) goto LAB_026f67b4;
					if ((uint)pUVar18.Length <= uVar23) goto LAB_026f67b8;
					fVar32 = pUVar18[(int)uVar23].x;
					fVar37 = pUVar18[(int)uVar23].y;
					fVar33 = pUVar18[(int)uVar23].z;
					pWVar27 = pWVar20[(int)uVar23];
					UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,(UnityEngine_Vector3_o)ZEXT812(0xbc449ba6bdd4fdf5));
					localC.z = fVar33 + UVar38.z;
					localC.x = fVar32 + UVar38.x;
					localC.y = fVar37 + UVar38.y;
					Wardraft_CargoPlane_StationUi.SetRect(this,pWVar27,localC,UVar40,0.025,0.033,in_x2);
					pWVar20 = this.nextButtons;
					if (pWVar20 == null) goto LAB_026f67b4;
					if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
					pUVar18 = Wardraft_CargoPlane_StationUi.PanelPos;
					if (pUVar18 == null) goto LAB_026f67b4;
					if ((uint)pUVar18.Length <= uVar23) goto LAB_026f67b8;
					fVar32 = pUVar18[(int)uVar23].x;
					fVar37 = pUVar18[(int)uVar23].y;
					fVar33 = pUVar18[(int)uVar23].z;
					pWVar27 = pWVar20[(int)uVar23];
					UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,(UnityEngine_Vector3_o)ZEXT812(0xbc449ba63dd4fdf5));
					localC_00.z = fVar33 + UVar38.z;
					localC_00.x = fVar32 + UVar38.x;
					localC_00.y = fVar37 + UVar38.y;
					Wardraft_CargoPlane_StationUi.SetRect(this,pWVar27,localC_00,UVar40,0.025,0.033,in_x2);
				}
			}
			uVar23 = uVar23 + 1;
		} while (uVar23 != 5);
		pSVar15 = this.slotOn;
		if (pSVar15 != null) {
			uVar4 = pSVar15.Length;
			uVar21 = 0;
			do {
				if ((uint)uVar4 <= uVar21) goto LAB_026f67b8;
				if (pSVar15[uVar21] == false) {
					pWVar20 = this.prevButtons;
					if (pWVar20 == null) goto LAB_026f67b4;
					if ((uint)pWVar20.Length <= uVar21) goto LAB_026f67b8;
					pWVar22 = this.nextButtons;
					if (pWVar22 == null) goto LAB_026f67b4;
					if ((uint)pWVar22.Length <= uVar21) goto LAB_026f67b8;
					if (pWVar22[uVar21] == null) goto LAB_026f67b4;
					pWVar27 = pWVar20[uVar21];
					pWVar22[uVar21].enabled = false;
					if (pWVar27 == null) goto LAB_026f67b4;
					pWVar27.enabled = false;
				}
				uVar21 = uVar21 + 1;
			} while (uVar21 != 5);
			fVar37 = 1.0;
			fVar31 = 1.0;
			if (iVar2 != 2) {
				fVar32 = (fVar28 + -0.84) / 0.45;
				fVar31 = 0.0;
				if (0.0 <= fVar32) {
					fVar31 = fVar32;
				}
			}
			if (((0.0 <= this.closeT) && (fVar32 = this.closeT / 0.3, 0.0 < fVar32)) && (fVar37 = 0.0, fVar32 < 1.0)) {
				fVar37 = 1.0 - fVar32 * fVar32 * (3.0 - (fVar32 + fVar32));
			}
			fVar31 = fVar31 * fVar37;
			this.sweep = fVar31;
			if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = fVar31 < 0.0;
			lVar24 = 0;
			fStack_e0 = 0.95;
			if (1.0 < fVar31) {
				fVar31 = 1.0;
			}
			fVar31 = 1.0 - fVar31;
			if (bVar9) {
				fVar31 = 1.0;
			}
			do {
				uVar23 = (uint)lVar24;
				fVar37 = 1.0;
				if (iVar2 != 2) {
					fVar32 = (this.sweep + ABS((float)(int)uVar23 + -4.5) / -10.0) * 4.0;
					fVar37 = 0.0;
					if ((0.0 <= fVar32) && (fVar37 = fVar32, 1.0 < fVar32)) {
						fVar37 = 1.0;
					}
				}
				pSVar16 = this.gunAppear;
				if (pSVar16 == null) goto LAB_026f67b4;
				if ((uint)pSVar16.Length <= uVar23) {
		LAB_026f67b8:
					ThrowIndexOutOfRangeException();
				}
				pSVar16[lVar24] = fVar37;
				pTVar19 = this.gunTexts;
				if (pTVar19 == null) goto LAB_026f67b4;
				if ((uint)pTVar19.Length <= uVar23) goto LAB_026f67b8;
				pTVar12 = pTVar19[lVar24];
				if (fVar37 <= 0.01) {
					if (pTVar12 == null) goto LAB_026f67b4;
					bVar9 = false;
				}
				else {
					if (pTVar12 == null) goto LAB_026f67b4;
					pSVar13 =  (*(pTVar12.klass.vtable)._65_get_text.methodPtr) (pTVar12,(pTVar12.klass.vtable)._65_get_text.method);
					bVar9 = System_String.IsNullOrEmpty(pSVar13);
					bVar9 = !bVar9;
				}
				pUVar11 = UnityEngine_Component.get_gameObject(pTVar12);
				if (pUVar11 == null) goto LAB_026f67b4;
				bVar10 = UnityEngine_GameObject.get_activeSelf(pUVar11);
				if (bVar9 != bVar10) {
					pUVar11 = UnityEngine_Component.get_gameObject(pTVar12);
					if (pUVar11 == null) goto LAB_026f67b4;
					UnityEngine_GameObject.SetActive(pUVar11,bVar9);
				}
				if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				q = &UStack_c0;
				Wardraft_CargoPlane_StationUi.ArcPose(uVar23,&UStack_b0,q,1.0 - fVar31 * fVar31 * fVar31,in_x3);
				pUVar25 = TMPro_TextMeshPro.get_transform(pTVar12);
				fVar34 = UStack_b0.z;
				uVar7 = UStack_b0._0_8_;
				uVar5 = UStack_c0._8_8_;
				fVar33 = UStack_c0.y;
				fVar32 = UStack_c0.x;
				pWVar20 = this.gunButtons;
				if (pWVar20 == null) goto LAB_026f67b4;
				if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
				if (pWVar20[lVar24] == null) goto LAB_026f67b4;
				UVar40.y = UStack_c0.y;
				UVar40.x = UStack_c0.x;
				UVar40.z = UStack_c0.z;
				UVar40.w = UStack_c0.w;
				fVar29 = UStack_b0.x;
				fVar36 = UStack_b0.y;
				fVar35 = (float)NEON_fminnm(pWVar20[lVar24].depth,0x3c656042);
				auVar3._4_8_ = 0;
				auVar3._0_4_ = fVar35 + -0.003;
				UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,(UnityEngine_Vector3_o)(auVar3 << 0x40));
				if (pUVar25 == null) goto LAB_026f67b4;
				value_00.z = fVar34 + UVar38.z;
				value_00.y = fVar36 + UVar38.y;
				value_00.x = fVar29 + UVar38.x;
				UnityEngine_Transform.set_localPosition(pUVar25,value_00);
				pUVar25 = TMPro_TextMeshPro.get_transform(pTVar12);
				uVar6 = UStack_c0._8_8_;
				if (pUVar25 == null) goto LAB_026f67b4;
				value_02.y = fVar33;
				value_02.x = fVar32;
				UStack_c0.z = (float)uVar5;
				UStack_c0.w = SUB84(uVar5,4);
				value_02.z = UStack_c0.z;
				value_02.w = UStack_c0.w;
				UStack_c0._8_8_ = uVar6;
				UnityEngine_Transform.set_localRotation(pUVar25,value_02);
				fVar35 = 1.0;
				fVar36 = 1.0;
				fVar29 = fStack_e0;
				if (uVar23 != this.selected) {
					fVar29 = (this.dimColor).r;
					fVar36 = (this.dimColor).g;
					fVar35 = (this.dimColor).b;
				}
				if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				(*(pTVar12.klass.vtable)._23_set_color.methodPtr) (fVar29,fVar36,fVar35,fVar37,pTVar12,(pTVar12.klass.vtable)._23_set_color.method);
				uVar8 = UStack_b0._0_8_;
				uVar6 = UStack_c0._8_8_;
				pWVar20 = this.gunButtons;
				if (pWVar20 == null) goto LAB_026f67b4;
				if ((uint)pWVar20.Length <= uVar23) goto LAB_026f67b8;
				pWVar27 = pWVar20[lVar24];
				if (pWVar27 == null) goto LAB_026f67b4;
				pWVar27.enabled = (bool)(bVar9 & iVar2 == 2);
				if (iVar2 == 2) {
					localC_01.z = fVar34;
					UStack_b0.x = (float)uVar7;
					UStack_b0.y = SUB84(uVar7,4);
					localC_01.x = UStack_b0.x;
					localC_01.y = UStack_b0.y;
					localQ.y = fVar33;
					localQ.x = fVar32;
					UStack_c0.z = (float)uVar5;
					UStack_c0.w = SUB84(uVar5,4);
					localQ.z = UStack_c0.z;
					localQ.w = UStack_c0.w;
					UStack_c0._8_8_ = uVar6;
					UStack_b0._0_8_ = uVar8;
					Wardraft_CargoPlane_StationUi.SetRect(this,pWVar27,localC_01,localQ,0.06,0.025,q);
				}
				lVar24 = lVar24 + 1;
			} while ((int)lVar24 != 10);
			if (this.openText != null) {
				fVar31 = this.openAppear;
				pUVar11 = UnityEngine_Component.get_gameObject(this.openText);
				if (pUVar11 != null) {
					bVar9 = UnityEngine_GameObject.get_activeSelf(pUVar11);
					if (0.01 < fVar31 != bVar9) {
						if ((this.openText == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.openText), pUVar11 == null)) goto LAB_026f67b4;
						UnityEngine_GameObject.SetActive(pUVar11,0.01 < fVar31);
					}
					pTVar12 = this.openText;
					ppSVar1 = &"CLOSE";
					if (1 < this.phase - 1U) {
						ppSVar1 = &"GUN ATTACHMENTS";
					}
					if (pTVar12 != null) {
						b = *ppSVar1;
						pSVar13 =  (*(pTVar12.klass.vtable)._65_get_text.methodPtr) (pTVar12,(pTVar12.klass.vtable)._65_get_text.method);
						pMVar14 = 0x0;
						bVar9 = System_String.op_Inequality(pSVar13,b);
						if (bVar9) {
							if (this.openText == null) goto LAB_026f67b4;
							pMVar14 = 0x1;
							TMPro_TMP_Text.SetText(this.openText,b,true);
						}
						if (fVar31 <= 0.01) {
		LAB_026f670c:
							pWVar27 = this.openButton;
							method_01 = Wardraft_CargoPlane_StationUi_TypeInfo;
							if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							UVar38 = Wardraft_CargoPlane_StationUi.get_OpenPos(method_01);
							UVar40 = Wardraft_CargoPlane_StationUi.get_OpenRot(method_02);
							Wardraft_CargoPlane_StationUi.SetRect(this,pWVar27,UVar38,UVar40,0.15,0.0425,pMVar14);
							this.lastT = fVar28;
							return;
						}
						if (this.openText != null) {
							__this_00 = TMPro_TextMeshPro.get_transform(this.openText);
							pUVar25 = __this_00;
							if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
								pUVar25 =  func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo);
							}
							UVar38 = Wardraft_CargoPlane_StationUi.get_OpenPos(pUVar25);
							UVar40 = Wardraft_CargoPlane_StationUi.get_OpenRot(method_00);
							if (this.openButton != null) {
								fVar31 = (float)NEON_fminnm(this.openButton.depth,0x3c23d70a);
								point.z = fVar31 + -0.003;
								point.x = 0.022;
								point.y = 0.0;
								UVar39 = UnityEngine_Quaternion.op_Multiply(UVar40,point);
								if (__this_00 != null) {
									value_01.z = UVar38.z + UVar39.z;
									value_01.y = UVar38.y + UVar39.y;
									value_01.x = UVar38.x + UVar39.x;
									UnityEngine_Transform.set_localPosition(__this_00,value_01);
									if (this.openText != null) {
										pUVar25 = TMPro_TextMeshPro.get_transform(this.openText);
										UVar40 = Wardraft_CargoPlane_StationUi.get_OpenRot(pUVar25);
										if (pUVar25 != null) {
											UnityEngine_Transform.set_localRotation(pUVar25,UVar40);
											pTVar12 = this.openText;
											if (pTVar12 != null) {
												(*(pTVar12.klass.vtable)._23_set_color.methodPtr) ((this.textColor).r,(this.textColor).g,(this.textColor).b, this.openAppear,pTVar12, (pTVar12.klass.vtable)._23_set_color.method);
												goto LAB_026f670c;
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
		LAB_026f67b4:
		ThrowNullReferenceException();
	}

	private static float Push(HoloPoke.Button b, float max)
	{
		float fVar1;

		if (b != null) {
			fVar1 = b.depth;
			if (max <= b.depth) {
				fVar1 = max;
			}
			return fVar1;
		}
		ThrowNullReferenceException();
	}

	private static float Ease(float x)
	{
		float fVar1;

		fVar1 = x;
		if (1.0 < x) {
			fVar1 = 1.0;
		}
		fVar1 = 1.0 - fVar1;
		if (x < 0.0) {
			fVar1 = 1.0;
		}
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	private void Quad(Vector3 c, Quaternion q, Vector2 s, float kind, float edge, float hover, float flash, float fill, float vis = 1)
	{
		int item;
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		System_Collections_Generic_List_Vector4__o *pSVar6;
		System_Collections_Generic_List_Color32__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Vector2_array *pUVar8;
		UnityEngine_Vector4_array *pUVar9;
		UnityEngine_Color32_array *pUVar10;
		System_Int32_array *pSVar11;
		UnityEngine_Vector4_StaticFields *pUVar12;
		System_Collections_Generic_List_Vector3__o *pSVar13;
		UnityEngine_Color32_o item_00;
		int iVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		UnityEngine_Vector4_o UVar20;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;

		fVar18 = c.z;
		fVar17 = c.y;
		fVar16 = c.x;
		if (((s.y <= 1e-05) || (s.x <= 1e-05)) || (vis <= 0.004)) {
			return;
		}
		pSVar13 = this.v;
		if (pSVar13 != null) {
			item = pSVar13._size;
			point.x = -(s.x * 0.5);
			point.y = -(s.y * 0.5);
			point.z = 0.0;
			UVar19 = UnityEngine_Quaternion.op_Multiply(q,point);
			pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pUVar7 = pSVar13._items;
			pSVar13._version = pSVar13._version + 1;
			if (pUVar7 != null) {
				uVar1 = pSVar13._size;
				item_01.x = fVar16 + UVar19.x;
				item_01.y = fVar17 + UVar19.y;
				item_01.z = fVar18 + UVar19.z;
				if (uVar1 < (uint)pUVar7.Length) {
					pSVar13._size = uVar1 + 1;
					pUVar7[(int)uVar1].x = item_01.x;
					pUVar7[(int)uVar1].y = item_01.y;
					pUVar7[(int)uVar1].z = item_01.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar13,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pSVar13 = this.v;
				UVar19.y = -(s.y * 0.5);
				UVar19.x = s.x * 0.5;
				UVar19.z = 0.0;
				UVar19 = UnityEngine_Quaternion.op_Multiply(q,UVar19);
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (pSVar13 != null) {
					pUVar7 = pSVar13._items;
					pSVar13._version = pSVar13._version + 1;
					if (pUVar7 != null) {
						uVar1 = pSVar13._size;
						item_02.x = fVar16 + UVar19.x;
						item_02.y = fVar17 + UVar19.y;
						item_02.z = fVar18 + UVar19.z;
						if (uVar1 < (uint)pUVar7.Length) {
							pSVar13._size = uVar1 + 1;
							pUVar7[(int)uVar1].x = item_02.x;
							pUVar7[(int)uVar1].y = item_02.y;
							pUVar7[(int)uVar1].z = item_02.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar13,item_02, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pSVar13 = this.v;
						point_00.y = s.y * 0.5;
						point_00.x = s.x * 0.5;
						point_00.z = 0.0;
						UVar19 = UnityEngine_Quaternion.op_Multiply(q,point_00);
						pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (pSVar13 != null) {
							pUVar7 = pSVar13._items;
							pSVar13._version = pSVar13._version + 1;
							if (pUVar7 != null) {
								uVar1 = pSVar13._size;
								item_03.x = fVar16 + UVar19.x;
								item_03.y = fVar17 + UVar19.y;
								item_03.z = fVar18 + UVar19.z;
								if (uVar1 < (uint)pUVar7.Length) {
									pSVar13._size = uVar1 + 1;
									pUVar7[(int)uVar1].x = item_03.x;
									pUVar7[(int)uVar1].y = item_03.y;
									pUVar7[(int)uVar1].z = item_03.z;
								}
								else {
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar13,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pSVar13 = this.v;
								point_01.y = s.y * 0.5;
								point_01.x = point.x;
								point_01.z = 0.0;
								UVar19 = UnityEngine_Quaternion.op_Multiply(q,point_01);
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								if (pSVar13 != null) {
									pUVar7 = pSVar13._items;
									pSVar13._version = pSVar13._version + 1;
									if (pUVar7 != null) {
										uVar1 = pSVar13._size;
										item_04.x = fVar16 + UVar19.x;
										item_04.y = fVar17 + UVar19.y;
										item_04.z = fVar18 + UVar19.z;
										if (uVar1 < (uint)pUVar7.Length) {
											pSVar13._size = uVar1 + 1;
											pUVar7[(int)uVar1].x = item_04.x;
											pUVar7[(int)uVar1].y = item_04.y;
											pUVar7[(int)uVar1].z = item_04.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar13,item_04, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pSVar5 = this.uv;
										if (pSVar5 != null) {
											pUVar8 = pSVar5._items;
											pSVar5._version = pSVar5._version + 1;
											if (pUVar8 != null) {
												uVar1 = pSVar5._size;
												if (uVar1 < (uint)pUVar8.Length) {
													pSVar5._size = uVar1 + 1;
													pUVar8[(int)uVar1].x = 0.0;
													pUVar8[(int)uVar1].y = 0.0;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
												pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
												pSVar5 = this.uv;
												if (pSVar5 != null) {
													pUVar8 = pSVar5._items;
													pSVar5._version = pSVar5._version + 1;
													if (pUVar8 != null) {
														uVar1 = pSVar5._size;
														if (uVar1 < (uint)pUVar8.Length) {
															pSVar5._size = uVar1 + 1;
															pUVar8[(int)uVar1].x = s.x;
															pUVar8[(int)uVar1].y = 0.0;
														}
														else {
															System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,(UnityEngine_Vector2_o)((ulong)s & 0xffffffff), *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
														}
														pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
														pSVar5 = this.uv;
														if (pSVar5 != null) {
															pUVar8 = pSVar5._items;
															pSVar5._version = pSVar5._version + 1;
															if (pUVar8 != null) {
																uVar1 = pSVar5._size;
																if (uVar1 < (uint)pUVar8.Length) {
																	pSVar5._size = uVar1 + 1;
																	pUVar8[(int)uVar1].x = s.x;
																	pUVar8[(int)uVar1].y = s.y;
																}
																else {
																	System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,s,*(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																}
																pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																pSVar5 = this.uv;
																if (pSVar5 != null) {
																	pUVar8 = pSVar5._items;
																	pSVar5._version = pSVar5._version + 1;
																	if (pUVar8 != null) {
																		uVar1 = pSVar5._size;
																		if (uVar1 < (uint)pUVar8.Length) {
																			pSVar5._size = uVar1 + 1;
																			pUVar8[(int)uVar1].x = 0.0;
																			pUVar8[(int)uVar1].y = s.y;
																		}
																		else {
																			System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,(UnityEngine_Vector2_o) ((ulong)(uint)s.y << 0x20), *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																		}
																		bVar4 = hover < 0.0;
																		if (1.0 < hover) {
																			hover = 1.0;
																		}
																		fVar16 = hover * 255.0;
																		if (bVar4) {
																			fVar16 = 0.0;
																		}
																		fVar17 = flash;
																		if (1.0 < flash) {
																			fVar17 = 1.0;
																		}
																		fVar17 = fVar17 * 255.0;
																		if (flash < 0.0) {
																			fVar17 = 0.0;
																		}
																		fVar18 = fill;
																		if (1.0 < fill) {
																			fVar18 = 1.0;
																		}
																		fVar18 = fVar18 * 255.0;
																		if (fill < 0.0) {
																			fVar18 = 0.0;
																		}
																		fVar15 = vis * 255.0;
																		if (vis < 0.0) {
																			fVar15 = 0.0;
																		}
																		iVar14 = 4;
																		uVar1 = (int)fVar16 & 0xffU | ((int)fVar17 & 0xffU) << 8 | ((int)fVar18 & 0xffU) << 0x10 | (int)fVar15 << 0x18;
																		item_00.r = 0;
																		item_00.g = 0;
																		item_00.b = 0;
																		item_00.a = 0;
																		item_00.rgba = uVar1;
																		do {
																			pMVar3 = Method_System_Collections_Generic_List<Vector4>_Add__;
																			pSVar6 = this.r1;
																			if (pSVar6 == null) goto LAB_026f832c;
																			pUVar9 = pSVar6._items;
																			pSVar6._version = pSVar6._version + 1;
																			if (pUVar9 == null) goto LAB_026f832c;
																			uVar2 = pSVar6._size;
																			if (uVar2 < (uint)pUVar9.Length) {
																				pSVar6._size = uVar2 + 1;
																				pUVar9[(int)uVar2].x = s.x;
																				pUVar9[(int)uVar2].y = s.y;
																				pUVar9[(int)uVar2].z = kind;
																				pUVar9[(int)uVar2].w = edge;
																			}
																			else {
																				UVar20.w = edge;
																				UVar20.z = kind;
																				UVar20._0_8_ = s;
																				System_Collections_Generic_List<Vector4>.AddWithResize(pSVar6,UVar20, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pSVar6 = this.r2;
																			pMVar3 = Method_System_Collections_Generic_List<Vector4>_Add__;
																			if (pSVar6 == null) goto LAB_026f832c;
																			pUVar12 = UnityEngine_Vector4_TypeInfo.static_fields;
																			pUVar9 = pSVar6._items;
																			fVar16 = (pUVar12.zeroVector).x;
																			fVar17 = (pUVar12.zeroVector).y;
																			fVar18 = (pUVar12.zeroVector).z;
																			fVar15 = (pUVar12.zeroVector).w;
																			UVar20 = pUVar12.zeroVector;
																			pSVar6._version = pSVar6._version + 1;
																			if (pUVar9 == null) goto LAB_026f832c;
																			uVar2 = pSVar6._size;
																			if (uVar2 < (uint)pUVar9.Length) {
																				pSVar6._size = uVar2 + 1;
																				pUVar9[(int)uVar2].x = fVar16;
																				pUVar9[(int)uVar2].y = fVar17;
																				pUVar9[(int)uVar2].z = fVar18;
																				pUVar9[(int)uVar2].w = fVar15;
																			}
																			else {
																				System_Collections_Generic_List<Vector4>.AddWithResize(pSVar6,UVar20, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<Color32>_Add__;
																			__this_00 = this.col;
																			if (__this_00 == null) goto LAB_026f832c;
																			pUVar10 = __this_00._items;
																			__this_00._version = __this_00._version + 1;
																			if (pUVar10 == null) goto LAB_026f832c;
																			uVar2 = __this_00._size;
																			if (uVar2 < (uint)pUVar10.Length) {
																				__this_00._size = uVar2 + 1;
																				(&pUVar10[0].rgba)[(int)uVar2] = uVar1;
																			}
																			else {
																				System_Collections_Generic_List<Color32>.AddWithResize(__this_00,item_00, *(MethodInfo_34C77EC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																			iVar14 = iVar14 + -1;
																		} while (iVar14 != 0);
																		__this_01 = this.tri;
																		if (__this_01 != null) {
																			pSVar11 = __this_01._items;
																			__this_01._version = __this_01._version + 1;
																			if (pSVar11 != null) {
																				uVar1 = __this_01._size;
																				if (uVar1 < (uint)pSVar11.Length) {
																					__this_01._size = uVar1 + 1;
																					pSVar11[(int)uVar1] = item;
																				}
																				else {
																					System_Collections_Generic_List<int>.AddWithResize(__this_01,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																					__this_01 = this.tri;
																					if (__this_01 == null) goto LAB_026f832c;
																				}
																				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																				pSVar11 = __this_01._items;
																				__this_01._version = __this_01._version + 1;
																				if (pSVar11 != null) {
																					uVar1 = __this_01._size;
																					iVar14 = item + 2;
																					if (uVar1 < (uint)pSVar11.Length) {
																						__this_01._size = uVar1 + 1;
																						pSVar11[(int)uVar1] = iVar14;
																					}
																					else {
																						System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar14, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																						__this_01 = this.tri;
																						if (__this_01 == null) goto LAB_026f832c;
																					}
																					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																					pSVar11 = __this_01._items;
																					__this_01._version = __this_01._version + 1;
																					if (pSVar11 != null) {
																						uVar1 = __this_01._size;
																						if (uVar1 < (uint)pSVar11.Length) {
																							__this_01._size = uVar1 + 1;
																							pSVar11[(int)uVar1] = item + 1;
																						}
																						else {
																							System_Collections_Generic_List<int>.AddWithResize(__this_01,item + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																							__this_01 = this.tri;
																							if (__this_01 == null) goto LAB_026f832c;
																						}
																						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																						pSVar11 = __this_01._items;
																						__this_01._version = __this_01._version + 1;
																						if (pSVar11 != null) {
																							uVar1 = __this_01._size;
																							if (uVar1 < (uint)pSVar11.Length) {
																								__this_01._size = uVar1 + 1;
																								pSVar11[(int)uVar1] = item;
																							}
																							else {
																								System_Collections_Generic_List<int>.AddWithResize(__this_01,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																								__this_01 = this.tri;
																								if (__this_01 == null) goto LAB_026f832c;
																							}
																							pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																							pSVar11 = __this_01._items;
																							__this_01._version = __this_01._version + 1;
																							if (pSVar11 != null) {
																								uVar1 = __this_01._size;
																								if (uVar1 < (uint)pSVar11.Length) {
																									__this_01._size = uVar1 + 1;
																									pSVar11[(int)uVar1] = item + 3;
																								}
																								else {
																									System_Collections_Generic_List<int>.AddWithResize(__this_01,item + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																									__this_01 = this.tri;
																									if (__this_01 == null) goto LAB_026f832c;
																								}
																								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																								pSVar11 = __this_01._items;
																								__this_01._version = __this_01._version + 1;
																								if (pSVar11 != null) {
																									uVar1 = __this_01._size;
																									if (uVar1 < (uint)pSVar11.Length) {
																										__this_01._size = uVar1 + 1;
																										pSVar11[(int)uVar1] = iVar14;
																										return;
																									}
																									uVar1 = __this_01._size;
																									FUN_035f38b4(__this_01,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																									pSVar11 = __this_01._items;
																									__this_01._size = uVar1 + 1;
																									if (pSVar11 != null) {
																										if (uVar1 < (uint)pSVar11.Length) {
																											pSVar11[(int)uVar1] = iVar14;
																											return;
																										}
																										ThrowIndexOutOfRangeException();
																									}
																									ThrowNullReferenceException();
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
			}
		}
		LAB_026f832c:
		ThrowNullReferenceException();
	}

	private void Seg(Vector3 a, Vector3 b, Quaternion q, float w, float fill, float vis)
	{
		UnityEngine_Vector2_o s;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o c;
		UnityEngine_Quaternion_o q_00;
		float in_stack_00000020;

		fVar6 = b.x - a.x;
		fVar5 = b.y - a.y;
		fVar7 = b.z - a.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		fVar4 = SQRT(fVar7 * fVar7 + fVar6 * fVar6 + fVar5 * fVar5);
		if (1e-05 <= fVar4) {
			UVar8 = UnityEngine_Quaternion.op_Multiply(q,UnityEngine_Vector3.backVector);
			fVar3 = UVar8.z;
			fVar2 = UVar8.y;
			fVar1 = UVar8.x;
			UVar8.x = (fVar5 / fVar4) * fVar3 - (fVar7 / fVar4) * fVar2;
			UVar8.y = (fVar7 / fVar4) * fVar1 - (fVar6 / fVar4) * fVar3;
			UVar8.z = (fVar6 / fVar4) * fVar2 - (fVar5 / fVar4) * fVar1;
			forward.y = -fVar2;
			forward.x = -fVar1;
			forward.z = -fVar3;
			q_00 = UnityEngine_Quaternion.LookRotation(forward,UVar8);
			c.x = (a.x + b.x) * 0.5;
			c.y = (a.y + b.y) * 0.5;
			c.z = (a.z + b.z) * 0.5;
			s.y = fill;
			s.x = fVar4 + fill;
			Wardraft_CargoPlane_StationUi.Quad(this,c,q_00,s,0.0,0.0,0.0,0.0,vis,in_stack_00000020,method_00);
		}
		return;
	}

	private void Draw()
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
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_03;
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
		ulong uVar14;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar15;
		ulong uVar16;
		float fVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o c_04;
		UnityEngine_Quaternion_o UVar26;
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
		pSVar5 = this.v;
		if (pSVar5 != null) {
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			pSVar6 = this.uv;
			if (pSVar6 != null) {
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				pSVar7 = this.r1;
				if (pSVar7 != null) {
					pSVar7._size = 0;
					pSVar7._version = pSVar7._version + 1;
					pSVar7 = this.r2;
					if (pSVar7 != null) {
						pSVar7._size = 0;
						pSVar7._version = pSVar7._version + 1;
						pSVar8 = this.col;
						if (pSVar8 != null) {
							pSVar8._size = 0;
							pSVar8._version = pSVar8._version + 1;
							pSVar9 = this.tri;
							if (pSVar9 != null) {
								pSVar9._size = 0;
								pSVar9._version = pSVar9._version + 1;
								iVar1 = this.phase;
								fVar20 = this.sweep;
								if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									method = extraout_x1_00;
								}
								fStack_114 = 0.01;
								bVar4 = fVar20 < 0.0;
								if (1.0 < fVar20) {
									fVar20 = 1.0;
								}
								fVar20 = 1.0 - fVar20;
								if (bVar4) {
									fVar20 = 1.0;
								}
								uVar14 = 0;
								do {
									pSVar10 = this.gunAppear;
									if (pSVar10 == null) goto LAB_026f7188;
									if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
									fVar21 = pSVar10[uVar14];
									if (fStack_114 < fVar21) {
										if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_StationUi.ArcPose((int)uVar14,&UStack_b0,&UStack_c0,1.0 - fVar20 * fVar20 * fVar20,in_x3);
										pWVar11 = this.gunButtons;
										if (pWVar11 == null) goto LAB_026f7188;
										if ((uint)pWVar11.Length <= uVar14) goto LAB_026f718c;
										pWVar15 = pWVar11[uVar14];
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
										UVar26.z = UStack_c0.z;
										UVar26.w = UStack_c0.w;
										UVar26.x = UStack_c0.x;
										UVar26.y = UStack_c0.y;
										fStack_118 = fVar21;
										UVar25 = UnityEngine_Quaternion.op_Multiply(UVar26,UnityEngine_Vector3. forwardVector);
										fVar21 = UStack_b0.z;
										fStack_124 = UVar25.z;
										fStack_120 = UVar25.y;
										fStack_11c = UVar25.x;
										if (pWVar15 == null) goto LAB_026f7188;
										fVar17 = pWVar15.depth;
										uVar16 = (ulong)(uint)this.selected;
										fVar24 = UStack_b0.x;
										fVar22 = UStack_b0.y;
										UVar25 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(ZEXT412(0x3be56042) << 0x40));
										c.x = fVar24 + UVar25.x;
										c.y = fVar22 + UVar25.y;
										c.z = fVar21 + UVar25.z;
										fStack_128 = fVar24;
										Wardraft_CargoPlane_StationUi.Quad(this,c,q,(UnityEngine_Vector2_o)0x3d6d91693e03126e,0.0,0.25,0.0,0.0, 0.015,fStack_118,method_00);
										fVar24 = fStack_118;
										pSVar10 = this.btnFlash;
										if (pSVar10 == null) goto LAB_026f7188;
										if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
										fVar17 = (float)NEON_fminnm(fVar17,0x3c656042);
										fVar23 = fStack_128 + fStack_11c * fVar17;
										fVar22 = fVar22 + fStack_120 * fVar17;
										fVar21 = fStack_124 * fVar17 + fVar21;
										UVar25.y = fVar22;
										UVar25.x = fVar23;
										UVar25.z = fVar21;
										Wardraft_CargoPlane_StationUi.Quad(this,UVar25,q_00,(UnityEngine_Vector2_o)0x3d4ccccd3df5c28f,2.0, *(float *)(&UNK_011566c8 /* constant table: float[] {0.7, 1.4, -1, -10} or int[] {1060320051, 1068708659, -1082130432, -1054867456} */ + (ulong)(uVar14 == uVar16) * 4), pWVar15.hover,pSVar10[uVar14], *(float *)(&UNK_01157650 /* constant table: float[] {0.05, 0.3, 0, -0.005} or int[] {1028443341, 1050253722, 0, -1146890486} */ + (ulong)(uVar14 == uVar16) * 4),fStack_118, method_01);
										method = extraout_x1_01;
										if (uVar14 == uVar16) {
											UVar25 = UnityEngine_Quaternion.op_Multiply(rotation_00, (UnityEngine_Vector3_o)(ZEXT812(0xba83126fbcb43958) << 0x20));
											c_00.x = fVar23 + UVar25.x;
											c_00.y = fVar22 + UVar25.y;
											c_00.z = fVar21 + UVar25.z;
											Wardraft_CargoPlane_StationUi.Quad(this,c_00,q_01,(UnityEngine_Vector2_o)0x3b03126f3dac0831,0.0,1.2, 0.0,0.0,0.9,fVar24,method_02);
											method = extraout_x1_02;
										}
									}
									uVar14 = uVar14 + 1;
								} while (uVar14 != 10);
								uVar14 = 0;
								fStack_124 = 0.10400001;
								fStack_128 = -0.10400001;
								do {
									pSVar10 = this.slotAppear;
									if (pSVar10 == null) goto LAB_026f7188;
									if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
									pSVar13 = this.slotOn;
									if (pSVar13 == null) goto LAB_026f7188;
									if ((uint)pSVar13.Length <= uVar14) goto LAB_026f718c;
									fStack_118 = pSVar10[uVar14];
									if ((fStack_114 < fStack_118) && (pSVar13[uVar14] != false)) {
										pUVar12 = this.slotRoots;
										if (pUVar12 == null) goto LAB_026f7188;
										if ((uint)pUVar12.Length <= uVar14) {
		LAB_026f718c:
											ThrowIndexOutOfRangeException();
										}
										__this_00 = pUVar12[uVar14];
										if (__this_00 == null) goto LAB_026f7188;
										UVar25 = UnityEngine_Transform.get_localPosition(__this_00);
										c_02.z = UVar25.z;
										fStack_120 = UVar25.y;
										fStack_11c = UVar25.x;
										uStack_f0 = UVar25._0_8_;
										uStack_e8 = CONCAT44(uStack_e8._4_4_,c_02.z);
										UVar26 = UnityEngine_Transform.get_localRotation(__this_00);
										uStack_e8 = CONCAT44(UVar26.x,(undefined4)uStack_e8);
										uStack_e0 = UVar26._4_8_;
										uStack_d8 = CONCAT44(uStack_d8._4_4_,UVar26.w);
										UVar25 = UnityEngine_Transform.get_localScale(__this_00);
										fVar20 = UVar25.x;
										uStack_d8 = CONCAT44(fVar20,(undefined4)uStack_d8);
										uStack_d0 = UVar25._4_8_;
										if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uVar18 = 0xbba3d70a;
										uVar16 = (ulong)(uint)fStack_114;
										c_01.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0x3ba3d70a,&uStack_f0);
										fVar21 = fStack_118;
										fVar24 = UVar25.y * 0.1;
										s.y = fVar24;
										s.x = fVar20 * 0.27;
										c_01.y = (undefined4)uVar18;
										c_01.z = (float)uVar16;
										Wardraft_CargoPlane_StationUi.Quad(this,c_01,UVar26,s,0.0,0.22,0.0,0.0,0.01,fStack_118,method_03);
										s_00.y = fVar24;
										s_00.x = fVar20 * 0.27;
										c_02.y = fStack_120;
										c_02.x = fStack_11c;
										Wardraft_CargoPlane_StationUi.Quad(this,c_02,UVar26,s_00,2.0,0.85,0.0,0.0,0.035,fVar21,method_04);
										uVar19 = 0xba9d4952;
										uVar18 = 0x3c9ba5e4;
										c_03.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0,&uStack_f0);
										s_01.y = 0.0014;
										s_01.x = fVar20 * 0.23000002;
										c_03.y = (undefined4)uVar18;
										c_03.z = (float)uVar19;
										Wardraft_CargoPlane_StationUi.Quad(this,c_03,UVar26,s_01,0.0,0.6,0.0,0.0,0.35,fVar21,method_05);
										uVar16 = 0;
										fStack_11c = fVar20 * 0.05;
										fStack_120 = UVar25.y * 0.066;
										bVar4 = true;
										do {
											bVar3 = bVar4;
											if (bVar3) {
												pWVar11 = this.prevButtons;
											}
											else {
												pWVar11 = this.nextButtons;
											}
											if (pWVar11 == null) goto LAB_026f7188;
											if ((uint)pWVar11.Length <= uVar14) goto LAB_026f718c;
											pWVar15 = pWVar11[uVar14];
											UVar25 = UnityEngine_Quaternion.op_Multiply(UVar26,UnityEngine_Vector3. forwardVector);
											if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (pWVar15 == null) goto LAB_026f7188;
											fVar20 = -0.0015;
											fVar21 = pWVar15.depth;
											pfVar2 = &fStack_128;
											if (!bVar3) {
												pfVar2 = &fStack_124;
											}
											fVar22 = -0.012;
											fVar24 = (float)Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(*pfVar2,&uStack_f0);
											fVar17 = 0.0;
											if (iVar1 == 2) {
												fVar17 = pWVar15.hover;
											}
											pSVar10 = this.btnFlash;
											if (pSVar10 == null) goto LAB_026f7188;
											uVar16 = uVar14 * 2 + 10 | uVar16;
											if ((uint)pSVar10.Length <= uVar16) goto LAB_026f718c;
											fVar21 = (float)NEON_fminnm(fVar21,fStack_114);
											c_04.z = fVar20 + UVar25.z * fVar21;
											c_04.x = fVar24 + UVar25.x * fVar21;
											c_04.y = fVar22 + UVar25.y * fVar21;
											s_02.y = fStack_120;
											s_02.x = fStack_11c;
											Wardraft_CargoPlane_StationUi.Quad(this,c_04,UVar26,s_02,0.0,0.9,fVar17,pSVar10[uVar16],0.08, fStack_118,method_06);
											uVar16 = 1;
											method = extraout_x1_03;
											bVar4 = false;
										} while (bVar3);
									}
									uVar14 = uVar14 + 1;
								} while (uVar14 != 5);
								Wardraft_CargoPlane_StationUi.DrawOpen(this,method);
								if (this.uiMesh != null) {
									UnityEngine_Mesh.Clear(this.uiMesh);
									if (this.uiMesh != null) {
										UnityEngine_Mesh.SetVertices(this.uiMesh,this.v);
										if (this.uiMesh != null) {
											UnityEngine_Mesh.SetUVs(this.uiMesh,0,this.uv);
											if (this.uiMesh != null) {
												UnityEngine_Mesh.SetUVs(this.uiMesh,1,this.r1);
												if (this.uiMesh != null) {
													UnityEngine_Mesh.SetUVs(this.uiMesh,2,this.r2);
													if (this.uiMesh != null) {
														UnityEngine_Mesh.SetColors(this.uiMesh,this.col);
														if (this.uiMesh != null) {
															UnityEngine_Mesh.SetTriangles(this.uiMesh,this.tri,0);
															if (this.uiMesh != null) {
																UStack_110.m_Center.z = -0.45;
																UStack_110.m_Extents.x = 1.0;
																UStack_110.m_Center.x = 0.0;
																UStack_110.m_Center.y = 0.6;
																UStack_110.m_Extents.y = 0.7;
																UStack_110.m_Extents.z = 0.7;
																UnityEngine_Mesh.set_bounds(this.uiMesh,&UStack_110);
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

	private void DrawOpen()
	{
		Wardraft_CargoPlane_StationUi_c *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *in_x2;
		float fVar1;
		float fVar2;
		float fVar3;
		float vis;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o c;
		UnityEngine_Quaternion_o rotation;

		vis = this.openAppear;
		if (vis <= 0.01) {
			return;
		}
		method_00 = Wardraft_CargoPlane_StationUi_TypeInfo;
		if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_StationUi_TypeInfo,method);
		}
		rotation = Wardraft_CargoPlane_StationUi.get_OpenRot(method_00);
		UVar4 = Wardraft_CargoPlane_StationUi.get_FaceNormal(method_01);
		UVar5 = Wardraft_CargoPlane_StationUi.get_OpenPos(method_02);
		UVar6 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
		if (this.openButton != null) {
			fVar2 = this.openButton.depth;
			c.x = UVar4.x * 0.0015 + 0.0;
			c.y = UVar4.y * 0.0015 + 0.13;
			c.z = UVar4.z * 0.0015 + -0.23499998;
			Wardraft_CargoPlane_StationUi.Quad(this,c,rotation,(UnityEngine_Vector2_o)0x3deb851f3ea8f5c3,2.0,1.0,0.0,0.0,0.035,vis,method_03);
			if (this.openButton != null) {
				fVar2 = (float)NEON_fminnm(fVar2,0x3c23d70a);
				fVar1 = UVar5.x + UVar6.x * fVar2;
				fVar3 = UVar5.y + UVar6.y * fVar2;
				fVar2 = UVar5.z + UVar6.z * fVar2;
				UVar4.y = fVar3;
				UVar4.x = fVar1;
				UVar4.z = fVar2;
				Wardraft_CargoPlane_StationUi.Quad(this,UVar4,rotation,(UnityEngine_Vector2_o)0x3dae147b3e99999a,0.0,0.6, this.openButton.hover,this.openFlash,0.05,vis,method_04);
				UVar5.z = -0.001;
				UVar5.x = -0.112;
				UVar5.y = 0.0;
				UVar4 = UnityEngine_Quaternion.op_Multiply(rotation,UVar5);
				if (this.openButton != null) {
					UVar6.z = fVar2 + UVar4.z;
					UVar6.y = fVar3 + UVar4.y;
					UVar6.x = fVar1 + UVar4.x;
					Wardraft_CargoPlane_StationUi.QuadIcon(this,UVar6,rotation,(UnityEngine_Vector2_o)0x3d2c08313d2c0831,4, this.openButton.hover,this.openFlash,vis,in_x2);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void QuadIcon(Vector3 c, Quaternion q, Vector2 s, int cell, float hover, float flash, float vis)
	{
		int iVar1;
		int index;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		int iVar2;
		UnityEngine_Vector4_o value;

		method_00 = (ulong)(uint)cell;
		if (this.v != null) {
			index = this.v._size;
			Wardraft_CargoPlane_StationUi.Quad(this,c,q,s,1.0,0.0,hover,flash,0.05,vis,method_00);
			if (this.v != null) {
				if (this.v._size == index) {
					return;
				}
				if (this.uv != null) {
					System_Collections_Generic_List<Vector2>.set_Item(this.uv,index,(UnityEngine_Vector2_o)0x0, Method_System_Collections_Generic_List<Vector2>_set_Item__);
					if (this.uv != null) {
						System_Collections_Generic_List<Vector2>.set_Item(this.uv,index + 1,(UnityEngine_Vector2_o)0x3f800000,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
						if (this.uv != null) {
							System_Collections_Generic_List<Vector2>.set_Item(this.uv,index + 2,(UnityEngine_Vector2_o)0x3f8000003f800000,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
							if (this.uv != null) {
								System_Collections_Generic_List<Vector2>.set_Item(this.uv,index + 3,(UnityEngine_Vector2_o)0x3f80000000000000,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
								iVar1 = cell + 3;
								if (-1 < cell) {
									iVar1 = cell;
								}
								iVar2 = 0;
								while (this.r2 != null) {
									value.y = 1.0 - (float)((iVar1 >> 2) + 1) * 0.25;
									value.x = (float)(cell % 4) * 0.25;
									value.z = 0.25;
									value.w = 0.25;
									System_Collections_Generic_List<Vector4>.set_Item(this.r2,index + iVar2,value,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									iVar2 = iVar2 + 1;
									if (iVar2 == 4) {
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

	private void DrawLines()
	{
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o eye_00;
		bool bVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		ulong uVar5;
		System_Collections_Generic_List_Vector3__o *pSVar6;
		System_Collections_Generic_List_Vector2__o *pSVar7;
		System_Collections_Generic_List_int__o *pSVar8;
		Wardraft_CargoPlane_StationUi_StaticFields *pWVar9;
		UnityEngine_Vector3_array *pUVar10;
		System_Boolean_array *pSVar11;
		System_Single_array *pSVar12;
		Wardraft_CargoPlane_StationHologram_o *x_00;
		UnityEngine_Object_o *x_01;
		long lVar13;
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
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o eye_01;
		float fStack_104;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		pSVar11 = this.slotOn;
		if (pSVar11 == null) goto LAB_026f796c;
		uVar5 = 0;
		bVar2 = false;
		do {
			while( true ) {
				if ((uint)pSVar11.Length <= uVar5) goto LAB_026f7968;
				if (pSVar11[uVar5] != false) break;
		LAB_026f7274:
				uVar5 = uVar5 + 1;
				if (uVar5 == 5) {
					if (!bVar2) goto LAB_026f73c8;
					goto LAB_026f729c;
				}
			}
			pSVar12 = this.slotAppear;
			if (pSVar12 == null) goto LAB_026f796c;
			if ((uint)pSVar12.Length <= uVar5) goto LAB_026f7968;
			if (pSVar12[uVar5] <= 0.7) goto LAB_026f7274;
			bVar1 = uVar5 != 4;
			uVar5 = uVar5 + 1;
			bVar2 = true;
		} while (bVar1);
		LAB_026f729c:
		x_00 = this.hologram;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar2) {
			if (this.hologram == null) goto LAB_026f796c;
			x_01 = this.hologram.built;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x_01,null);
			if (!bVar2) {
				if ((this.hologram == null) || (__this_00 = this.hologram.built, __this_00 == null)) goto LAB_026f796c;
				bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
				if (bVar2) {
					pSVar6 = this.lv;
					if (pSVar6 != null) {
						pSVar6._size = 0;
						pSVar6._version = pSVar6._version + 1;
						pSVar7 = this.luv;
						if (pSVar7 != null) {
							pSVar7._size = 0;
							pSVar7._version = pSVar7._version + 1;
							pSVar8 = this.lt;
							if (pSVar8 != null) {
								pSVar8._size = 0;
								pSVar8._version = pSVar8._version + 1;
								x = UnityEngine_Camera.get_main();
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar2) {
									pUVar3 = UnityEngine_Component.get_transform(this);
									if (((x == null) || (__this_01 = UnityEngine_Component.get_transform(x), __this_01 == null)) || (UVar27 = UnityEngine_Transform.get_position(__this_01), pUVar3 == null)) goto LAB_026f796c;
									UVar27 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar27);
									fStack_f0 = UVar27.z;
									fStack_ec = UVar27.y;
									fStack_e8 = UVar27.x;
								}
								else {
									if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar9 = Wardraft_CargoPlane_StationUi_TypeInfo.static_fields;
									fStack_e8 = (pWVar9.Eye).x;
									fStack_ec = (pWVar9.Eye).y;
									fStack_f0 = (pWVar9.Eye).z;
								}
								fStack_104 = 1e+06;
								lVar13 = 0;
								uVar5 = 0;
								do {
									pSVar11 = this.slotOn;
									if (pSVar11 == null) goto LAB_026f796c;
									if ((uint)pSVar11.Length <= uVar5) goto LAB_026f7968;
									if (pSVar11[uVar5] != false) {
										pSVar12 = this.slotAppear;
										if (pSVar12 == null) goto LAB_026f796c;
										if ((uint)pSVar12.Length <= uVar5) goto LAB_026f7968;
										fVar14 = (pSVar12[uVar5] + -0.7) / 0.3;
										if ((0.0 <= fVar14) && ((fVar24 = 1.0, 1.0 < fVar14 || (fVar24 = fVar14, 0.0 < fVar14)))) {
											if (this.hologram == null) goto LAB_026f796c;
											bVar2 = Wardraft_CargoPlane_StationHologram.Anchor(this.hologram,(byte)uVar5,&UStack_b0);
											if (bVar2) {
												pUVar3 = UnityEngine_Component.get_transform(this);
												if (pUVar3 == null) goto LAB_026f796c;
												UVar27.z = UStack_b0.z;
												UVar27.x = UStack_b0.x;
												UVar27.y = UStack_b0.y;
												UVar27 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar27);
												fStack_e4 = UVar27.z;
												fVar22 = UVar27.y;
												fVar14 = UVar27.x;
												pMVar4 = extraout_x1_00;
												if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar4 = extraout_x1_01;
												}
												rotation = Wardraft_CargoPlane_StationUi.PanelRot((int)uVar5,pMVar4);
												pUVar10 = Wardraft_CargoPlane_StationUi.PanelPos;
												if (pUVar10 == null) goto LAB_026f796c;
												if ((uint)pUVar10.Length <= uVar5) {
		LAB_026f7968:
													ThrowIndexOutOfRangeException();
												}
												fVar25 = *(float *)((long)&pUVar10[0].x + lVar13);
												fVar23 = *(float *)((long)&pUVar10[0].y + lVar13);
												fVar21 = *(float *)((long)&pUVar10[0].z + lVar13);
												rotation_00 = UnityEngine_Quaternion.Inverse(rotation);
												UVar28.x = fVar14 - fVar25;
												UVar28.y = fVar22 - fVar23;
												UVar28.z = fStack_e4 - fVar21;
												UVar28 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar28);
												fVar17 = ABS(UVar28.x);
												fVar20 = ABS(UVar28.y);
												fVar18 = 0.135 / fVar17;
												if (fVar17 <= 0.0001) {
													fVar18 = fStack_104;
												}
												fVar17 = 0.05 / fVar20;
												if (fVar20 <= 0.0001) {
													fVar17 = fStack_104;
												}
												if (fVar17 <= fVar18) {
													fVar18 = fVar17;
												}
												fVar18 = (float)NEON_fminnm(fVar18,0x3f800000);
												point.x = UVar28.x * fVar18;
												point.y = UVar28.y * fVar18;
												point.z = 0.0;
												UVar28 = UnityEngine_Quaternion.op_Multiply(rotation,point);
												fVar21 = fVar21 + UVar28.z;
												fVar23 = fVar23 + UVar28.y;
												fVar25 = fVar25 + UVar28.x;
												fVar20 = fVar25 + (fVar14 - fVar25) * 0.5;
												fVar17 = fVar21 + (fStack_e4 - fVar21) * 0.5;
												pMVar4 = extraout_x1_02;
												fVar18 = fVar23;
												if (fVar24 < 1.0) {
													if (((System_Math_TypeInfo._2).cctor_finished == 0) && (func_0x02600b6c(), pMVar4 = extraout_x1_06, cRam0000000005e09132 == '\0')) {
														func_0x02600a0c(&System_Math_TypeInfo);
														cRam0000000005e09132 = '\x01';
														pMVar4 = extraout_x1_04;
													}
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar4 = extraout_x1_05;
													}
													fVar15 = fVar23 - fVar23;
													fVar16 = SQRT((fVar21 - fVar17) * (fVar21 - fVar17) + fVar15 * fVar15 + (fVar25 - fVar20) * (fVar25 - fVar20));
													fVar26 = SQRT((fVar17 - fStack_e4) * (fVar17 - fStack_e4) + (fVar23 - fVar22) * (fVar23 - fVar22) + (fVar20 - fVar14) * (fVar20 - fVar14));
													fVar19 = fVar24 * (fVar16 + fVar26);
													if (fVar16 < fVar19) {
														fVar26 = (fVar19 - fVar16) / fVar26;
														if (fVar26 < 0.0) {
															fVar26 = 0.0;
														}
														fVar14 = fVar20 + (fVar14 - fVar20) * fVar26;
														fVar22 = fVar23 + (fVar22 - fVar23) * fVar26;
														fStack_e4 = fVar17 + (fStack_e4 - fVar17) * fVar26;
													}
													else {
														if (fVar16 <= 1e-05) {
															fVar16 = 1e-05;
														}
														fVar19 = fVar19 / fVar16;
														if (fVar19 < 0.0) {
															fVar19 = 0.0;
														}
														fVar20 = fVar25 + (fVar20 - fVar25) * fVar19;
														fVar22 = fVar23 + fVar15 * fVar19;
														fStack_e4 = fVar21 + (fVar17 - fVar21) * fVar19;
														fVar18 = fVar22;
														fVar14 = fVar20;
														fVar17 = fStack_e4;
													}
												}
												eye.y = fStack_ec;
												eye.x = fStack_e8;
												eye.z = fStack_f0;
												a.y = fVar23;
												a.x = fVar25;
												a.z = fVar21;
												b.y = fVar18;
												b.x = fVar20;
												b.z = fVar17;
												Wardraft_CargoPlane_StationUi.Strip(this,a,b,eye,fVar25,pMVar4);
												eye_00.y = fStack_ec;
												eye_00.x = fStack_e8;
												eye_00.z = fStack_f0;
												a_00.y = fVar18;
												a_00.x = fVar20;
												a_00.z = fVar17;
												b_00.y = fVar22;
												b_00.x = fVar14;
												b_00.z = fStack_e4;
												Wardraft_CargoPlane_StationUi.Strip(this,a_00,b_00,eye_00,fVar25,method_00);
												if (1.0 <= fVar24) {
													eye_01.y = fStack_ec;
													eye_01.x = fStack_e8;
													eye_01.z = fStack_f0;
													Wardraft_CargoPlane_StationUi.Diamond(this,UVar27,eye_01,0.007,method_01);
												}
											}
										}
									}
									uVar5 = uVar5 + 1;
									lVar13 = lVar13 + 0xc;
								} while (uVar5 != 5);
								if (this.lineMesh != null) {
									UnityEngine_Mesh.Clear(this.lineMesh);
									if (this.lineMesh != null) {
										UnityEngine_Mesh.SetVertices(this.lineMesh,this.lv);
										if (this.lineMesh != null) {
											UnityEngine_Mesh.SetUVs(this.lineMesh,0,this.luv);
											if (this.lineMesh != null) {
												UnityEngine_Mesh.SetTriangles(this.lineMesh,this.lt,0);
												if (this.lineMesh != null) {
													UStack_d0.m_Center.z = -0.2;
													UStack_d0.m_Extents.x = 1.0;
													UStack_d0.m_Center.x = 0.0;
													UStack_d0.m_Center.y = 0.7;
													UStack_d0.m_Extents.y = 0.7;
													UStack_d0.m_Extents.z = 0.7;
													UnityEngine_Mesh.set_bounds(this.lineMesh,&UStack_d0);
													this.hadLines = true;
													return;
												}
											}
										}
									}
								}
							}
						}
					}
					goto LAB_026f796c;
				}
			}
		}
		LAB_026f73c8:
		if (this.hadLines != false) {
			if (this.lineMesh == null) {
		LAB_026f796c:
				ThrowNullReferenceException();
			}
			UnityEngine_Mesh.Clear(this.lineMesh);
			this.hadLines = false;
		}
		return;
	}

	private void Strip(Vector3 a, Vector3 b, Vector3 eye, float w)
	{
		int item;
		uint item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector2_array *pUVar7;
		System_Int32_array *pSVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector2_o UVar11;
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
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		float in_stack_00000010;

		fVar14 = a.z;
		fVar12 = a.y;
		fVar9 = a.x;
		fVar20 = b.z;
		fVar18 = b.y;
		fVar16 = b.x;
		fVar10 = fVar16 - fVar9;
		fVar13 = fVar18 - fVar12;
		fVar15 = fVar20 - fVar14;
		if (fVar15 * fVar15 + fVar10 * fVar10 + fVar13 * fVar13 < 1e-08) {
			return;
		}
		fVar17 = eye.x - (fVar9 + fVar16) * 0.5;
		fVar19 = eye.y - (fVar12 + fVar18) * 0.5;
		fVar21 = eye.z - (fVar14 + fVar20) * 0.5;
		fVar22 = fVar13 * fVar21 - fVar15 * fVar19;
		fVar15 = fVar15 * fVar17 - fVar10 * fVar21;
		fVar10 = fVar10 * fVar19 - fVar13 * fVar17;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		fVar13 = SQRT(fVar10 * fVar10 + fVar22 * fVar22 + fVar15 * fVar15);
		if (fVar13 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar5.zeroVector).x;
			fVar15 = (pUVar5.zeroVector).y;
			fVar10 = (pUVar5.zeroVector).z;
		}
		else {
			fVar22 = fVar22 / fVar13;
			fVar15 = fVar15 / fVar13;
			fVar10 = fVar10 / fVar13;
		}
		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar3 = this.lv;
		if (pSVar3 != null) {
			item_00 = pSVar3._size;
			pUVar6 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pUVar6 != null) {
				fVar13 = in_stack_00000010 * 0.5;
				fVar22 = fVar13 * fVar22;
				fVar15 = fVar13 * fVar15;
				fVar13 = fVar13 * fVar10;
				item_01.x = fVar9 - fVar22;
				item_01.y = fVar12 - fVar15;
				item_01.z = fVar14 - fVar13;
				if (item_00 < (uint)pUVar6.Length) {
					pSVar3._size = item_00 + 1;
					pUVar6[(int)item_00].x = item_01.x;
					pUVar6[(int)item_00].y = item_01.y;
					pUVar6[(int)item_00].z = item_01.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar3 = this.lv;
				if (pSVar3 != null) {
					pUVar6 = pSVar3._items;
					pSVar3._version = pSVar3._version + 1;
					if (pUVar6 != null) {
						uVar1 = pSVar3._size;
						item_02.x = fVar9 + fVar22;
						item_02.y = fVar12 + fVar15;
						item_02.z = fVar14 + fVar13;
						if (uVar1 < (uint)pUVar6.Length) {
							pSVar3._size = uVar1 + 1;
							pUVar6[(int)uVar1].x = item_02.x;
							pUVar6[(int)uVar1].y = item_02.y;
							pUVar6[(int)uVar1].z = item_02.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,item_02, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar3 = this.lv;
						if (pSVar3 != null) {
							pUVar6 = pSVar3._items;
							pSVar3._version = pSVar3._version + 1;
							if (pUVar6 != null) {
								uVar1 = pSVar3._size;
								item_03.x = fVar16 + fVar22;
								item_03.y = fVar18 + fVar15;
								item_03.z = fVar20 + fVar13;
								if (uVar1 < (uint)pUVar6.Length) {
									pSVar3._size = uVar1 + 1;
									pUVar6[(int)uVar1].x = item_03.x;
									pUVar6[(int)uVar1].y = item_03.y;
									pUVar6[(int)uVar1].z = item_03.z;
								}
								else {
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar3 = this.lv;
								if (pSVar3 != null) {
									pUVar6 = pSVar3._items;
									pSVar3._version = pSVar3._version + 1;
									if (pUVar6 != null) {
										uVar1 = pSVar3._size;
										item_04.x = fVar16 - fVar22;
										item_04.y = fVar18 - fVar15;
										item_04.z = fVar20 - fVar13;
										if (uVar1 < (uint)pUVar6.Length) {
											pSVar3._size = uVar1 + 1;
											pUVar6[(int)uVar1].x = item_04.x;
											pUVar6[(int)uVar1].y = item_04.y;
											pUVar6[(int)uVar1].z = item_04.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,item_04, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pSVar4 = this.luv;
										if (pSVar4 != null) {
											pUVar7 = pSVar4._items;
											pSVar4._version = pSVar4._version + 1;
											if (pUVar7 != null) {
												uVar1 = pSVar4._size;
												if (uVar1 < (uint)pUVar7.Length) {
													pSVar4._size = uVar1 + 1;
													pUVar7[(int)uVar1].x = 0.0;
													pUVar7[(int)uVar1].y = 0.0;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
												pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
												pSVar4 = this.luv;
												if (pSVar4 != null) {
													pUVar7 = pSVar4._items;
													pSVar4._version = pSVar4._version + 1;
													if (pUVar7 != null) {
														uVar1 = pSVar4._size;
														if (uVar1 < (uint)pUVar7.Length) {
															pSVar4._size = uVar1 + 1;
															pUVar7[(int)uVar1].x = 1.0;
															pUVar7[(int)uVar1].y = 0.0;
														}
														else {
															System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
														}
														pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
														pSVar4 = this.luv;
														if (pSVar4 != null) {
															pUVar7 = pSVar4._items;
															pSVar4._version = pSVar4._version + 1;
															if (pUVar7 != null) {
																uVar1 = pSVar4._size;
																if (uVar1 < (uint)pUVar7.Length) {
																	UVar11 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
																	pSVar4._size = uVar1 + 1;
																	pUVar7[(int)uVar1] = UVar11;
																}
																else {
																	System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																}
																pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
																pSVar4 = this.luv;
																if (pSVar4 != null) {
																	pUVar7 = pSVar4._items;
																	pSVar4._version = pSVar4._version + 1;
																	if (pUVar7 != null) {
																		uVar1 = pSVar4._size;
																		if (uVar1 < (uint)pUVar7.Length) {
																			pSVar4._size = uVar1 + 1;
																			pUVar7[(int)uVar1].x = 0.0;
																			pUVar7[(int)uVar1].y = 1.0;
																		}
																		else {
																			System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																		}
																		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																		__this_00 = this.lt;
																		if (__this_00 != null) {
																			pSVar8 = __this_00._items;
																			__this_00._version = __this_00._version + 1;
																			if (pSVar8 != null) {
																				uVar1 = __this_00._size;
																				if (uVar1 < (uint)pSVar8.Length) {
																					__this_00._size = uVar1 + 1;
																					pSVar8[(int)uVar1] = item_00;
																				}
																				else {
																					System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																					__this_00 = this.lt;
																					if (__this_00 == null) goto LAB_026f9278;
																				}
																				pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																				pSVar8 = __this_00._items;
																				__this_00._version = __this_00._version + 1;
																				if (pSVar8 != null) {
																					uVar1 = __this_00._size;
																					if (uVar1 < (uint)pSVar8.Length) {
																						__this_00._size = uVar1 + 1;
																						pSVar8[(int)uVar1] = item_00 + 1;
																					}
																					else {
																						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																						__this_00 = this.lt;
																						if (__this_00 == null) goto LAB_026f9278;
																					}
																					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																					pSVar8 = __this_00._items;
																					__this_00._version = __this_00._version + 1;
																					if (pSVar8 != null) {
																						uVar1 = __this_00._size;
																						item = item_00 + 2;
																						if (uVar1 < (uint)pSVar8.Length) {
																							__this_00._size = uVar1 + 1;
																							pSVar8[(int)uVar1] = item;
																						}
																						else {
																							System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																							__this_00 = this.lt;
																							if (__this_00 == null) goto LAB_026f9278;
																						}
																						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																						pSVar8 = __this_00._items;
																						__this_00._version = __this_00._version + 1;
																						if (pSVar8 != null) {
																							uVar1 = __this_00._size;
																							if (uVar1 < (uint)pSVar8.Length) {
																								__this_00._size = uVar1 + 1;
																								pSVar8[(int)uVar1] = item_00;
																							}
																							else {
																								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																								__this_00 = this.lt;
																								if (__this_00 == null) goto LAB_026f9278;
																							}
																							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																							pSVar8 = __this_00._items;
																							__this_00._version = __this_00._version + 1;
																							if (pSVar8 != null) {
																								uVar1 = __this_00._size;
																								if (uVar1 < (uint)pSVar8.Length) {
																									__this_00._size = uVar1 + 1;
																									pSVar8[(int)uVar1] = item;
																								}
																								else {
																									System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																									__this_00 = this.lt;
																									if (__this_00 == null) goto LAB_026f9278;
																								}
																								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
																								pSVar8 = __this_00._items;
																								__this_00._version = __this_00._version + 1;
																								if (pSVar8 != null) {
																									uVar1 = __this_00._size;
																									if (uVar1 < (uint)pSVar8.Length) {
																										__this_00._size = uVar1 + 1;
																										pSVar8[(int)uVar1] = item_00 + 3;
																										return;
																									}
																									uVar1 = __this_00._size;
																									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																									pSVar8 = __this_00._items;
																									__this_00._size = uVar1 + 1;
																									if (pSVar8 != null) {
																										pSVar8[(int)uVar1] = item_00 + 3;
																										return;
																									}
																									ThrowNullReferenceException();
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
			}
		}
		LAB_026f9278:
		ThrowNullReferenceException();
	}

	private void Diamond(Vector3 c, Vector3 eye, float r)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float in_s7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;

		fVar7 = c.z;
		fVar5 = c.y;
		fVar2 = c.x;
		fVar8 = eye.x - fVar2;
		fVar9 = eye.y - fVar5;
		fVar10 = eye.z - fVar7;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		fVar3 = SQRT(fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9);
		if (fVar3 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar1.zeroVector).x;
			fVar9 = (pUVar1.zeroVector).y;
			fVar10 = (pUVar1.zeroVector).z;
		}
		else {
			fVar8 = fVar8 / fVar3;
			fVar9 = fVar9 / fVar3;
			fVar10 = fVar10 / fVar3;
		}
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar1.upVector).x;
		fVar12 = (pUVar1.upVector).y;
		fVar11 = (pUVar1.upVector).z;
		fVar4 = fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9;
		if (UnityEngine_Mathf.Epsilon <= fVar4) {
			fVar6 = fVar10 * fVar11 + fVar8 * fVar3 + fVar9 * fVar12;
			fVar3 = fVar3 - (fVar8 * fVar6) / fVar4;
			fVar12 = fVar12 - (fVar9 * fVar6) / fVar4;
			fVar11 = fVar11 - (fVar10 * fVar6) / fVar4;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_05;
		}
		fVar4 = SQRT(fVar11 * fVar11 + fVar3 * fVar3 + fVar12 * fVar12);
		if (fVar4 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar3 = (pUVar1.zeroVector).x;
			fVar12 = (pUVar1.zeroVector).y;
			fVar11 = (pUVar1.zeroVector).z;
		}
		else {
			fVar3 = fVar3 / fVar4;
			fVar12 = fVar12 / fVar4;
			fVar11 = fVar11 / fVar4;
		}
		fVar3 = fVar3 * r;
		fVar12 = fVar12 * r;
		fVar11 = fVar11 * r;
		fVar4 = fVar9 * fVar11 - fVar10 * fVar12;
		fVar10 = fVar10 * fVar3 - fVar8 * fVar11;
		fVar8 = fVar8 * fVar12 - fVar9 * fVar3;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_08;
		}
		fVar9 = SQRT(fVar8 * fVar8 + fVar4 * fVar4 + fVar10 * fVar10);
		if (fVar9 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar1.zeroVector).x;
			fVar10 = (pUVar1.zeroVector).y;
			fVar8 = (pUVar1.zeroVector).z;
		}
		else {
			fVar4 = fVar4 / fVar9;
			fVar10 = fVar10 / fVar9;
			fVar8 = fVar8 / fVar9;
		}
		a.x = fVar2 - fVar3;
		a.y = fVar5 - fVar12;
		a.z = fVar7 - fVar11;
		b.x = fVar2 + fVar3;
		b.y = fVar5 + fVar12;
		b.z = fVar7 + fVar11;
		Wardraft_CargoPlane_StationUi.Strip(this,a,b,eye,in_s7,method);
		a_00.z = fVar7 - fVar8 * r;
		b_00.z = fVar7 + fVar8 * r;
		a_00.x = fVar2 - fVar4 * r;
		a_00.y = fVar5 - fVar10 * r;
		b_00.x = fVar2 + fVar4 * r;
		b_00.y = fVar5 + fVar10 * r;
		Wardraft_CargoPlane_StationUi.Strip(this,a_00,b_00,eye,in_s7,method_00);
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_Object_o *x;

		x = this.textMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.textMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
		}
		return;
	}

	public void CollectRects(List<StationUi.WorldRect> list)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		System_Boolean_array *pSVar6;
		UnityEngine_Vector3_array *pUVar7;
		Wardraft_CargoPlane_StationUi_WorldRect_array *pWVar8;
		Wardraft_CargoPlane_StationPanel_o *x;
		int i;
		ulong uVar9;
		long lVar10;
		float fVar11;
		float fVar13;
		undefined8 uVar14;
		float fVar16;
		undefined8 uVar17;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o rotation_01;
		UnityEngine_Quaternion_o UStack_150;
		undefined1 auStack_140 [8];
		undefined8 uStack_138;
		System_String_o *pSStack_130;
		undefined1 auStack_128 [12];
		float fStack_11c;
		undefined8 uStack_118;
		undefined1 auStack_110 [16];
		System_String_o *pSStack_100;
		UnityEngine_Vector3_o aUStack_f8 [2];
		UnityEngine_Vector3_o UStack_e0;
		Wardraft_CargoPlane_StationUi_WorldRect_o WStack_d0;
		float fVar12;
		float fVar15;
		float fVar18;

		auStack_140._0_4_ = 0.0;
		auStack_140._4_4_ = 0.0;
		uStack_138 = 0;
		UStack_150.x = 0.0;
		UStack_150.y = 0.0;
		UStack_150.z = 0.0;
		UStack_150.w = 0.0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_4_ = 0.0;
		auStack_128._8_4_ = 0.0;
		fStack_11c = 0.0;
		auStack_110._8_8_ = 0;
		auStack_110._0_4_ = 0.0;
		auStack_110._4_4_ = 0.0;
		auStack_128._0_4_ = 0.0;
		auStack_128._4_4_ = 0.0;
		pSStack_130 = 0x0;
		lVar10 = 0;
		uVar9 = 0;
		do {
			pSVar6 = this.slotOn;
			if (pSVar6 == null) goto LAB_026f9f2c;
			if ((uint)pSVar6.Length <= uVar9) {
		LAB_026f9f30:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar6[uVar9] != false) {
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 == null) goto LAB_026f9f2c;
				UVar26 = UnityEngine_Transform.get_rotation(pUVar3);
				fVar18 = UVar26.w;
				fVar15 = UVar26.z;
				fVar12 = UVar26.y;
				fVar20 = UVar26.x;
				pMVar5 = extraout_x1;
				if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar5 = extraout_x1_00;
				}
				UVar26 = Wardraft_CargoPlane_StationUi.PanelRot((int)uVar9,pMVar5);
				fVar19 = UVar26.w;
				fVar16 = UVar26.z;
				fVar13 = UVar26.y;
				fVar11 = UVar26.x;
				auStack_128._0_4_ = 0.0;
				auStack_128._4_4_ = 0.0;
				pSStack_130 = 0x0;
				uStack_118._0_4_ = 0.0;
				uStack_118._4_4_ = 0.0;
				auStack_128._8_4_ = 0.0;
				fStack_11c = 0.0;
				auStack_110._8_8_ = 0;
				auStack_110._0_4_ = 0.0;
				auStack_110._4_4_ = 0.0;
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSStack_130 = Wardraft_Weapons_Attachments_AttachmentCatalog.SlotName((byte)uVar9);
				func_0x026009b8(&pSStack_130,pSStack_130);
				pUVar3 = UnityEngine_Component.get_transform(this);
				pUVar7 = Wardraft_CargoPlane_StationUi.PanelPos;
				if (pUVar7 == null) goto LAB_026f9f2c;
				if ((uint)pUVar7.Length <= uVar9) goto LAB_026f9f30;
				if (pUVar3 == null) goto LAB_026f9f2c;
				UVar24 = UnityEngine_Transform.TransformPoint(pUVar3,*(float *)((long)&pUVar7[0].x + lVar10), *(float *)((long)&pUVar7[0].y + lVar10), *(float *)((long)&pUVar7[0].z + lVar10));
				auStack_128._0_8_ = UVar24._0_8_;
				stack0xfffffffffffffee0 = CONCAT44(fStack_11c,UVar24.z);
				fVar23 = (fVar12 * fVar16 + fVar18 * fVar11 + fVar20 * fVar19) - fVar15 * fVar13;
				fVar21 = (fVar20 * fVar13 + fVar18 * fVar16 + fVar15 * fVar19) - fVar12 * fVar11;
				fVar22 = (fVar15 * fVar11 + fVar18 * fVar13 + fVar12 * fVar19) - fVar20 * fVar16;
				fVar20 = ((fVar18 * fVar19 - fVar20 * fVar11) - fVar12 * fVar13) - fVar15 * fVar16;
				UVar26.y = fVar22;
				UVar26.x = fVar23;
				UVar26.w = fVar20;
				UVar26.z = fVar21;
				UVar24 = UnityEngine_Quaternion.op_Multiply(UVar26,UnityEngine_Vector3.rightVector);
				fStack_11c = UVar24.x * 0.14;
				uStack_118._4_4_ = UVar24.z * 0.14;
				uStack_118._0_4_ = UVar24.y * 0.14;
				rotation.y = fVar22;
				rotation.x = fVar23;
				rotation.w = fVar20;
				rotation.z = fVar21;
				UVar24 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.upVector);
				pMVar5 = Method_System_Collections_Generic_List<StationUi_WorldRect>_Add__;
				auStack_110._0_4_ = UVar24.x * 0.055;
				auStack_110._4_4_ = UVar24.y * 0.055;
				auStack_110._8_4_ = UVar24.z * 0.055;
				if (list == null) goto LAB_026f9f2c;
				aUStack_f8[0].x = (float)auStack_128._0_4_;
				aUStack_f8[0].y = (float)auStack_128._4_4_;
				pSStack_100 = pSStack_130;
				aUStack_f8[1].y = (float)uStack_118;
				aUStack_f8[1].z = uStack_118._4_4_;
				aUStack_f8[0].z = (float)auStack_128._8_4_;
				aUStack_f8[1].x = fStack_11c;
				stack0xffffffffffffff28 = auStack_110._8_8_;
				UStack_e0.x = (float)auStack_110._0_4_;
				UStack_e0.y = (float)auStack_110._4_4_;
				pWVar8 = list._items;
				list._version = list._version + 1;
				if (pWVar8 == null) goto LAB_026f9f2c;
				uVar1 = list._size;
				if (uVar1 < (uint)pWVar8.Length) {
					list._size = uVar1 + 1;
					pWVar8[(int)uVar1].hx.y = (float)uStack_118;
					pWVar8[(int)uVar1].hx.z = uStack_118._4_4_;
					*(undefined8 *)&pWVar8[(int)uVar1].c.z = stack0xfffffffffffffee0;
					*(undefined8 *)&pWVar8[(int)uVar1].hy.z = auStack_110._8_8_;
					pWVar8[(int)uVar1].hy.x = (float)auStack_110._0_4_;
					pWVar8[(int)uVar1].hy.y = (float)auStack_110._4_4_;
					pWVar8[(int)uVar1].c.x = (float)auStack_128._0_4_;
					pWVar8[(int)uVar1].c.y = (float)auStack_128._4_4_;
					pWVar8[(int)uVar1].name = pSStack_130;
					func_0x026009b8(pWVar8.m_Items + (int)uVar1,0);
				}
				else {
					WStack_d0.c.x = (float)auStack_128._0_4_;
					WStack_d0.c.y = (float)auStack_128._4_4_;
					WStack_d0.name = pSStack_130;
					WStack_d0.hx.y = (float)uStack_118;
					WStack_d0.hx.z = uStack_118._4_4_;
					WStack_d0.c.z = (float)auStack_128._8_4_;
					WStack_d0.hx.x = fStack_11c;
					WStack_d0._40_8_ = auStack_110._8_8_;
					WStack_d0.hy.x = (float)auStack_110._0_4_;
					WStack_d0.hy.y = (float)auStack_110._4_4_;
					System_Collections_Generic_List<StationUi_WorldRect>.AddWithResize(list,&WStack_d0, *(MethodInfo_3680E58 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
			}
			uVar9 = uVar9 + 1;
			lVar10 = lVar10 + 0xc;
		} while (uVar9 != 5);
		i = 0;
		uStack_138 = uStack_138 & 0xffffffff;
		do {
			if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationUi.ArcPose(i,auStack_140,&UStack_150,1.0,in_x3);
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 == null) goto LAB_026f9f2c;
			UVar26 = UnityEngine_Transform.get_rotation(pUVar3);
			fVar19 = UVar26.w;
			fVar16 = UVar26.z;
			fVar13 = UVar26.y;
			fVar11 = UVar26.x;
			fVar20 = UStack_150.x;
			fVar12 = UStack_150.y;
			fVar15 = UStack_150.z;
			fVar18 = UStack_150.w;
			auStack_128._0_4_ = 0.0;
			auStack_128._4_4_ = 0.0;
			pSStack_130 = 0x0;
			uStack_118._0_4_ = 0.0;
			uStack_118._4_4_ = 0.0;
			auStack_128._8_4_ = 0.0;
			fStack_11c = 0.0;
			auStack_110._8_8_ = 0;
			auStack_110._0_4_ = 0.0;
			auStack_110._4_4_ = 0.0;
			pSVar4 = System_Int32.ToString((int)&uStack_138 + 4);
			pSStack_130 = System_String.Concat("GunBtn",pSVar4);
			func_0x026009b8(&pSStack_130,pSStack_130);
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 == null) goto LAB_026f9f2c;
			UVar24 = UnityEngine_Transform.TransformPoint(pUVar3,(float)auStack_140._0_4_,(float)auStack_140._4_4_,(float)uStack_138);
			auStack_128._0_8_ = UVar24._0_8_;
			stack0xfffffffffffffee0 = CONCAT44(fStack_11c,UVar24.z);
			fVar23 = (fVar13 * fVar15 + fVar19 * fVar20 + fVar11 * fVar18) - fVar16 * fVar12;
			fVar21 = (fVar11 * fVar12 + fVar19 * fVar15 + fVar16 * fVar18) - fVar13 * fVar20;
			fVar22 = (fVar16 * fVar20 + fVar19 * fVar12 + fVar13 * fVar18) - fVar11 * fVar15;
			fVar20 = ((fVar19 * fVar18 - fVar11 * fVar20) - fVar13 * fVar12) - fVar16 * fVar15;
			rotation_00.y = fVar22;
			rotation_00.x = fVar23;
			rotation_00.w = fVar20;
			rotation_00.z = fVar21;
			UVar24 = UnityEngine_Quaternion.op_Multiply(rotation_00,UnityEngine_Vector3.rightVector);
			fStack_11c = UVar24.x * 0.06;
			uStack_118._4_4_ = UVar24.z * 0.06;
			uStack_118._0_4_ = UVar24.y * 0.06;
			rotation_01.y = fVar22;
			rotation_01.x = fVar23;
			rotation_01.w = fVar20;
			rotation_01.z = fVar21;
			UVar24 = UnityEngine_Quaternion.op_Multiply(rotation_01,UnityEngine_Vector3.upVector);
			pMVar5 = Method_System_Collections_Generic_List<StationUi_WorldRect>_Add__;
			auStack_110._0_4_ = UVar24.x * 0.025;
			auStack_110._4_4_ = UVar24.y * 0.025;
			auStack_110._8_4_ = UVar24.z * 0.025;
			if (list == null) goto LAB_026f9f2c;
			aUStack_f8[0].x = (float)auStack_128._0_4_;
			aUStack_f8[0].y = (float)auStack_128._4_4_;
			pSStack_100 = pSStack_130;
			aUStack_f8[1].y = (float)uStack_118;
			aUStack_f8[1].z = uStack_118._4_4_;
			aUStack_f8[0].z = (float)auStack_128._8_4_;
			aUStack_f8[1].x = fStack_11c;
			stack0xffffffffffffff28 = auStack_110._8_8_;
			UStack_e0.x = (float)auStack_110._0_4_;
			UStack_e0.y = (float)auStack_110._4_4_;
			pWVar8 = list._items;
			list._version = list._version + 1;
			if (pWVar8 == null) goto LAB_026f9f2c;
			uVar1 = list._size;
			if (uVar1 < (uint)pWVar8.Length) {
				list._size = uVar1 + 1;
				pWVar8[(int)uVar1].hx.y = (float)uStack_118;
				pWVar8[(int)uVar1].hx.z = uStack_118._4_4_;
				*(undefined8 *)&pWVar8[(int)uVar1].c.z = stack0xfffffffffffffee0;
				*(undefined8 *)&pWVar8[(int)uVar1].hy.z = auStack_110._8_8_;
				pWVar8[(int)uVar1].hy.x = (float)auStack_110._0_4_;
				pWVar8[(int)uVar1].hy.y = (float)auStack_110._4_4_;
				pWVar8[(int)uVar1].c.x = (float)auStack_128._0_4_;
				pWVar8[(int)uVar1].c.y = (float)auStack_128._4_4_;
				pWVar8[(int)uVar1].name = pSStack_130;
				pSVar4 = pSStack_130;
				uVar14 = stack0xfffffffffffffee0;
				func_0x026009b8(pWVar8.m_Items + (int)uVar1,0);
				fVar12 = SUB84(uVar14,4);
				fVar20 = (float)((ulong)pSVar4 >> 0x20);
			}
			else {
				WStack_d0.c.x = (float)auStack_128._0_4_;
				WStack_d0.c.y = (float)auStack_128._4_4_;
				WStack_d0.name = pSStack_130;
				WStack_d0.hx.y = (float)uStack_118;
				WStack_d0.hx.z = uStack_118._4_4_;
				WStack_d0.c.z = (float)auStack_128._8_4_;
				WStack_d0.hx.x = fStack_11c;
				WStack_d0._40_8_ = auStack_110._8_8_;
				WStack_d0.hy.x = (float)auStack_110._0_4_;
				WStack_d0.hy.y = (float)auStack_110._4_4_;
				uVar14 = stack0xfffffffffffffee0;
				uVar17 = auStack_110._0_8_;
				System_Collections_Generic_List<StationUi_WorldRect>.AddWithResize(list,&WStack_d0, *(MethodInfo_3680E58 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				fVar12 = SUB84(uVar17,4);
				fVar20 = SUB84(uVar14,4);
			}
			i = uStack_138._4_4_ + 1;
			uStack_138 = CONCAT44(i,(float)uStack_138);
		} while (i < 10);
		x = this.stats;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return;
		}
		if ((this.stats != null) && (pUVar3 = UnityEngine_Component.get_transform(this.stats), pUVar3 != null)) {
			UVar24 = UnityEngine_Transform.get_lossyScale(pUVar3);
			pSStack_130 = "STATS";
			stack0xfffffffffffffee0 = 0;
			auStack_128._0_8_ = 0;
			auStack_110._0_8_ = 0;
			uStack_118 = 0;
			auStack_110._8_8_ = 0;
			func_0x026009b8(0,CONCAT44(fVar20,UVar24.y),CONCAT44(fVar12,UVar24.z),&pSStack_130);
			UVar25 = UnityEngine_Transform.TransformPoint(pUVar3,0.0,-0.05,0.0);
			auStack_128._0_8_ = UVar25._0_8_;
			stack0xfffffffffffffee0 = CONCAT44(fStack_11c,UVar25.z);
			UVar25 = UnityEngine_Transform.get_right(pUVar3);
			fVar20 = UVar24.x * 0.2;
			fStack_11c = fVar20 * UVar25.x;
			uStack_118._4_4_ = fVar20 * UVar25.z;
			uStack_118._0_4_ = fVar20 * UVar25.y;
			UVar25 = UnityEngine_Transform.get_up(pUVar3);
			pMVar5 = Method_System_Collections_Generic_List<StationUi_WorldRect>_Add__;
			fVar20 = UVar24.x * 0.3;
			auStack_110._0_4_ = fVar20 * UVar25.x;
			auStack_110._4_4_ = fVar20 * UVar25.y;
			auStack_110._8_4_ = fVar20 * UVar25.z;
			aUStack_f8[0].x = (float)auStack_128._0_4_;
			aUStack_f8[0].y = (float)auStack_128._4_4_;
			pSStack_100 = pSStack_130;
			aUStack_f8[1].y = (float)uStack_118;
			aUStack_f8[1].z = uStack_118._4_4_;
			aUStack_f8[0].z = (float)auStack_128._8_4_;
			aUStack_f8[1].x = fStack_11c;
			stack0xffffffffffffff28 = auStack_110._8_8_;
			UStack_e0.x = (float)auStack_110._0_4_;
			UStack_e0.y = (float)auStack_110._4_4_;
			pWVar8 = list._items;
			list._version = list._version + 1;
			if (pWVar8 != null) {
				uVar1 = list._size;
				if (uVar1 < (uint)pWVar8.Length) {
					list._size = uVar1 + 1;
					pWVar8[(int)uVar1].hx.y = (float)uStack_118;
					pWVar8[(int)uVar1].hx.z = uStack_118._4_4_;
					*(undefined8 *)&pWVar8[(int)uVar1].c.z = stack0xfffffffffffffee0;
					*(undefined8 *)&pWVar8[(int)uVar1].hy.z = auStack_110._8_8_;
					pWVar8[(int)uVar1].hy.x = (float)auStack_110._0_4_;
					pWVar8[(int)uVar1].hy.y = (float)auStack_110._4_4_;
					pWVar8[(int)uVar1].c.x = (float)auStack_128._0_4_;
					pWVar8[(int)uVar1].c.y = (float)auStack_128._4_4_;
					pWVar8[(int)uVar1].name = pSStack_130;
					func_0x026009b8(pWVar8.m_Items + (int)uVar1,0);
					return;
				}
				WStack_d0.c.x = (float)auStack_128._0_4_;
				WStack_d0.c.y = (float)auStack_128._4_4_;
				WStack_d0.name = pSStack_130;
				WStack_d0.hx.y = (float)uStack_118;
				WStack_d0.hx.z = uStack_118._4_4_;
				WStack_d0.c.z = (float)auStack_128._8_4_;
				WStack_d0.hx.x = fStack_11c;
				WStack_d0._40_8_ = auStack_110._8_8_;
				WStack_d0.hy.x = (float)auStack_110._0_4_;
				WStack_d0.hy.y = (float)auStack_110._4_4_;
				System_Collections_Generic_List<StationUi_WorldRect>.AddWithResize(list,&WStack_d0, *(MethodInfo_3680E58 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				return;
			}
		}
		LAB_026f9f2c:
		ThrowNullReferenceException();
	}

	public void TestPokeGun(int i)
	{
		ulong uVar1;
		float *pfVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Maps_DoorSettings_o *pWVar4;
		Wardraft_CargoPlane_HoloPoke_o *pWVar5;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar6;
		System_Action_HoloPoke_Button__o *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		long lVar9;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar10;
		long lVar11;
		System_Boolean_array *pSVar12;
		ulong uVar13;
		bool bVar14;
		System_Boolean_array *pSVar15;
		bool bVar16;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		UnityEngine_Vector3_o UVar43;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		undefined8 uStack_40;

		pWVar10 = this.gunButtons;
		if (pWVar10 != null) {
			pWVar5 = this._Poke_k__BackingField;
			if (pWVar5 != null) {
				pWVar6 = pWVar10[i];
				uStack_40 = 0x3cf5c28f;
				pWVar4 = Wardraft_Maps_DoorSettings.Get();
				if (pWVar6 != null) {
					pSVar12 = pWVar6.armed;
					uVar13 = 0;
					do {
						if (pSVar12 == null) goto LAB_026e236c;
						if ((uint)pSVar12.Length <= uVar13) goto LAB_026e2368;
						pSVar12[uVar13] = uVar13 == 0;
						pSVar15 = pWVar6.hasPrev;
						if (pSVar15 == null) goto LAB_026e236c;
						if ((uint)pSVar15.Length <= uVar13) goto LAB_026e2368;
						uVar1 = uVar13 + 1;
						pSVar15[uVar13] = false;
						uVar13 = uVar1;
					} while (uVar1 != 0xc);
					pUVar8 = pWVar6.prev;
					if (pUVar8 != null) {
						if ((int)pUVar8.Length != 0) {
							uVar17 = (pWVar6.normal).x;
							uVar19 = (pWVar6.normal).y;
							fVar21 = (pWVar6.normal).z;
							uVar23 = (pWVar6.center).x;
							uVar25 = (pWVar6.center).y;
							fVar27 = (pWVar6.center).z;
							pUVar8[0].x = (float)uVar23 + (float)uVar17 * 0.05;
							pUVar8[0].y = (float)uVar25 + (float)uVar19 * 0.05;
							pUVar8[0].z = fVar27 + fVar21 * 0.05;
							pSVar12 = pWVar6.hasPrev;
							if (pSVar12 == null) goto LAB_026e236c;
							if ((int)pSVar12.Length != 0) {
								pSVar12[0] = true;
								pUVar8 = pWVar5.tips;
								if (pUVar8 == null) goto LAB_026e236c;
								if ((int)pUVar8.Length != 0) {
									uVar18 = (pWVar6.normal).x;
									uVar20 = (pWVar6.normal).y;
									fVar21 = (pWVar6.normal).z;
									uVar24 = (pWVar6.center).x;
									uVar26 = (pWVar6.center).y;
									fVar27 = (pWVar6.center).z;
									fVar22 = (float)uStack_40;
									pUVar8[0].x = (float)uVar24 - (float)uVar18 * fVar22;
									pUVar8[0].y = (float)uVar26 - (float)uVar20 * fVar22;
									pUVar8[0].z = fVar27 - fVar21 * fVar22;
									pSVar12 = pWVar5.tipOn;
									if (pSVar12 == null) goto LAB_026e236c;
									uVar13 = pSVar12.Length;
									if ((int)uVar13 != 0) {
										lVar9 = 0;
										pSVar12[0] = true;
										do {
											if ((uVar13 & 0xffffffff) - 1 == lVar9) goto LAB_026e2368;
											pSVar12[lVar9 + 1] = false;
											lVar9 = lVar9 + 1;
										} while (lVar9 != 0xb);
										if (pWVar4 == null) {
		LAB_026e190c:
											ThrowNullReferenceException();
										}
										fVar22 = pWVar4.fingertipRadius;
										bVar3 = false;
										fVar27 = 0.0;
										lVar11 = 0x20;
										lVar9 = 0x28;
										fVar28 = fVar22 * 0.6;
										fVar21 = 0.0;
										do {
											pSVar12 = pWVar5.tipOn;
											if (pSVar12 == null) goto LAB_026e190c;
											uVar13 = lVar11 - 0x20;
											if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
											if (pSVar12[lVar11 + -0x20] == false) {
												if (pWVar6 == null) goto LAB_026e190c;
		LAB_026e15a4:
												pSVar12 = pWVar6.hasPrev;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) {
		LAB_026e1910:
													ThrowIndexOutOfRangeException();
												}
												pSVar12[lVar11 + -0x20] = false;
												pSVar12 = pWVar6.armed;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												bVar14 = false;
											}
											else {
												if (pWVar6 == null) goto LAB_026e190c;
												if (pWVar6.enabled == false) goto LAB_026e15a4;
												pUVar8 = pWVar5.tips;
												if (pUVar8 == null) goto LAB_026e190c;
												if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
												pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
												fVar31 = pfVar2[-2];
												fVar29 = pfVar2[-1];
												fVar30 = *pfVar2;
												fVar33 = fVar31 - (pWVar6.center).x;
												fVar35 = fVar29 - (pWVar6.center).y;
												fVar36 = fVar30 - (pWVar6.center).z;
												fVar32 = fVar28 + pWVar6.hx;
												if (ABS(fVar36 * (pWVar6.right).z + fVar33 * (pWVar6.right).x + fVar35 * (pWVar6.right).y) <= fVar32) {
													bVar14 = ABS(fVar36 * (pWVar6.up).z + fVar33 * (pWVar6.up).x + fVar35 * (pWVar6.up).y) <= fVar28 + pWVar6.hy;
												}
												else {
													bVar14 = false;
												}
												fVar33 = fVar36 * (pWVar6.normal).z + fVar33 * (pWVar6.normal).x + fVar35 * (pWVar6.normal).y;
												if (((fVar33 < 0.07) && (-0.05 < fVar33)) && (bVar14 != false)) {
													fVar36 = (fVar33 - fVar22) / 0.06;
													fVar35 = fVar36;
													if (1.0 < fVar36) {
														fVar35 = 1.0;
													}
													fVar35 = 1.0 - fVar35;
													if (fVar36 < 0.0) {
														fVar35 = 1.0;
													}
													if (fVar21 <= fVar35) {
														fVar21 = fVar35;
													}
												}
												fVar36 = fVar22 - fVar33;
												fVar35 = fVar27;
												if (fVar27 <= fVar36) {
													fVar35 = fVar36;
												}
												if (0.05 <= fVar36 || (fVar36 <= 0.0 || bVar14 == false)) {
													fVar35 = fVar27;
												}
												if (fVar33 <= fVar22 + pWVar4.releaseDepth) {
													pSVar12 = pWVar6.armed;
													if ((fVar33 < 0.0) && (bVar14 == false)) {
														if (pSVar12 != null) {
															if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
															bVar16 = false;
															goto LAB_026e16d8;
														}
														goto LAB_026e190c;
													}
													if (pSVar12 == null) goto LAB_026e190c;
												}
												else {
													pSVar12 = pWVar6.armed;
													if (pSVar12 == null) goto LAB_026e190c;
													if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
													bVar16 = true;
		LAB_026e16d8:
													pSVar12[lVar11 + -0x20] = bVar16;
												}
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												if ((((bVar14 & pSVar12[lVar11 + -0x20]) == 0) || (0.05 <= fVar36)) || (fVar36 < pWVar4.pressDepth)) {
													if (pSVar12[lVar11 + -0x20] != false) {
														pSVar15 = pWVar6.hasPrev;
														if (pSVar15 == null) goto LAB_026e190c;
														if ((uint)pSVar15.Length <= uVar13) goto LAB_026e1910;
														if (pSVar15[lVar11 + -0x20] != false) {
															pUVar8 = pWVar6.prev;
															if (pUVar8 == null) goto LAB_026e190c;
															if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
															pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
															fVar27 = (pWVar6.center).x;
															fVar36 = (pWVar6.center).y;
															fVar39 = pfVar2[-2];
															fVar40 = pfVar2[-1];
															fVar37 = (pWVar6.center).z;
															fVar38 = *pfVar2;
															fVar41 = (fVar38 - fVar37) * (pWVar6.normal).z + (fVar39 - fVar27) * (pWVar6.normal).x + (fVar40 - fVar36) * (pWVar6.normal).y;
															if ((fVar22 < fVar41) && (fVar42 = fVar22 - pWVar4.pressDepth, fVar33 <= fVar42)) {
																fVar34 = fVar41 - fVar33;
																if (fVar41 - fVar33 <= 1e-06) {
																	fVar34 = 1e-06;
																}
																fVar34 = (fVar41 - fVar42) / fVar34;
																fVar27 = (fVar39 + (fVar31 - fVar39) * fVar34) - fVar27;
																fVar36 = (fVar40 + (fVar29 - fVar40) * fVar34) - fVar36;
																fVar37 = (fVar38 + (fVar30 - fVar38) * fVar34) - fVar37;
																if ((ABS(fVar37 * (pWVar6.right).z + fVar27 * (pWVar6.right).x + fVar36 * (pWVar6.right).y) <= fVar32) && (ABS(fVar37 * (pWVar6.up).z + fVar27 * (pWVar6.up).x + fVar36 * (pWVar6.up).y) <= fVar28 + pWVar6.hy)) goto LAB_026e1710;
															}
														}
													}
												}
												else {
		LAB_026e1710:
													bVar3 = true;
													pSVar12[lVar11 + -0x20] = false;
												}
												pUVar8 = pWVar6.prev;
												if (pUVar8 == null) goto LAB_026e190c;
												if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
												pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
												pfVar2[-2] = fVar31;
												pfVar2[-1] = fVar29;
												*pfVar2 = fVar30;
												pSVar12 = pWVar6.hasPrev;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												bVar14 = true;
												fVar27 = fVar35;
											}
											lVar9 = lVar9 + 0xc;
											pSVar12[lVar11 + -0x20] = bVar14;
											lVar11 = lVar11 + 1;
										} while (lVar9 != 0xb8);
										fVar29 = pWVar6.hover;
										fVar28 = pWVar6.depth;
										fVar22 = 0.088;
										if (fVar21 - fVar29 < 0.0) {
											fVar22 = -0.088;
										}
										fVar22 = fVar29 + fVar22;
										if (ABS(fVar21 - fVar29) <= 0.088) {
											fVar22 = fVar21;
										}
										pWVar6.hover = fVar22;
										fVar21 = fVar27;
										if (fVar27 <= fVar28) {
											fVar22 = pWVar4.buttonReturnSpeed * 0.011;
											fVar21 = fVar22;
											if (fVar27 - fVar28 < 0.0) {
												fVar21 = -(pWVar4.buttonReturnSpeed * 0.011);
											}
											fVar21 = fVar28 + fVar21;
											if (ABS(fVar27 - fVar28) <= fVar22) {
												fVar21 = fVar27;
											}
										}
										pWVar6.depth = fVar21;
										if (!bVar3) {
											return;
										}
										SStack_60._list = 0x0;
										SStack_60._index = 0;
										SStack_60._version = 0;
										SStack_60._current = 0x0;
										fVar21 = UnityEngine_Time.get_unscaledTime();
										if (pWVar6 == null) goto LAB_026e20dc;
										if (0.15 <= fVar21 - pWVar6.lastPress) {
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
											if (!bVar3) {
												fVar21 = UnityEngine_Time.get_unscaledTime();
												pWVar6.lastPress = fVar21;
												pWVar6.presses = pWVar6.presses + 1;
												if (pWVar4 != null) {
													fVar21 = pWVar6.depth;
													if (pWVar6.depth <= pWVar4.buttonTravel) {
														fVar21 = pWVar4.buttonTravel;
													}
													pWVar6.depth = fVar21;
													if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_00 = Wardraft_Interaction_HandGrabber.All;
													if (__this_00 != null) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_78, __this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
														SStack_60._index = SStack_78._index;
														SStack_60._version = SStack_78._version;
														SStack_60._list = SStack_78._list;
														SStack_60._current = SStack_78._current;
														fVar21 = 3.4028235e+38;
														__this_02 = 0x0;
														while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60, 

																										Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar3) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Equality(x,null);
															if (!bVar3) {
																__this_01 = UnityEngine_Component.get_transform(x);
																UVar43 = UnityEngine_Transform.get_position(__this_01);
																fVar27 = UVar43.x - (pWVar6.center).x;
																fVar22 = UVar43.y - (pWVar6.center).y;
																fVar28 = UVar43.z - (pWVar6.center).z;
																fVar27 = fVar27 * fVar27 + fVar22 * fVar22 + fVar28 * fVar28;
																if (fVar27 < fVar21) {
																	fVar21 = fVar27;
																	__this_02 = x;
																}
															}
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar3 = UnityEngine_Object.op_Inequality(__this_02, 0x0);
														if (bVar3) {
															if (__this_02 == null) goto LAB_026e20dc;
															Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
														}
														pSVar7 = pWVar5.Pressed;
														if (pSVar7 == null) {
															return;
														}
														(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pWVar6,pSVar7.method);
														return;
													}
												}
		LAB_026e20dc:
												ThrowNullReferenceException();
											}
										}
										return;
									}
								}
							}
						}
		LAB_026e2368:
						ThrowIndexOutOfRangeException();
					}
				}
		LAB_026e236c:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void TestPokeSlot(AttachmentSlot s, int dir)
	{
		ulong uVar1;
		float *pfVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Maps_DoorSettings_o *pWVar4;
		Wardraft_CargoPlane_HoloPoke_o *pWVar5;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar6;
		System_Action_HoloPoke_Button__o *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		long lVar9;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar10;
		long lVar11;
		System_Boolean_array *pSVar12;
		ulong uVar13;
		bool bVar14;
		System_Boolean_array *pSVar15;
		bool bVar16;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		UnityEngine_Vector3_o UVar43;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		undefined8 uStack_40;

		pWVar5 = this._Poke_k__BackingField;
		if (dir < 0) {
			pWVar10 = this.prevButtons;
		}
		else {
			pWVar10 = this.nextButtons;
		}
		if (pWVar10 != null) {
			if (pWVar5 != null) {
				pWVar6 = pWVar10[s];
				uStack_40 = 0x3cf5c28f;
				pWVar4 = Wardraft_Maps_DoorSettings.Get();
				if (pWVar6 != null) {
					pSVar12 = pWVar6.armed;
					uVar13 = 0;
					do {
						if (pSVar12 == null) goto LAB_026e236c;
						if ((uint)pSVar12.Length <= uVar13) goto LAB_026e2368;
						pSVar12[uVar13] = uVar13 == 0;
						pSVar15 = pWVar6.hasPrev;
						if (pSVar15 == null) goto LAB_026e236c;
						if ((uint)pSVar15.Length <= uVar13) goto LAB_026e2368;
						uVar1 = uVar13 + 1;
						pSVar15[uVar13] = false;
						uVar13 = uVar1;
					} while (uVar1 != 0xc);
					pUVar8 = pWVar6.prev;
					if (pUVar8 != null) {
						if ((int)pUVar8.Length != 0) {
							uVar17 = (pWVar6.normal).x;
							uVar19 = (pWVar6.normal).y;
							fVar21 = (pWVar6.normal).z;
							uVar23 = (pWVar6.center).x;
							uVar25 = (pWVar6.center).y;
							fVar27 = (pWVar6.center).z;
							pUVar8[0].x = (float)uVar23 + (float)uVar17 * 0.05;
							pUVar8[0].y = (float)uVar25 + (float)uVar19 * 0.05;
							pUVar8[0].z = fVar27 + fVar21 * 0.05;
							pSVar12 = pWVar6.hasPrev;
							if (pSVar12 == null) goto LAB_026e236c;
							if ((int)pSVar12.Length != 0) {
								pSVar12[0] = true;
								pUVar8 = pWVar5.tips;
								if (pUVar8 == null) goto LAB_026e236c;
								if ((int)pUVar8.Length != 0) {
									uVar18 = (pWVar6.normal).x;
									uVar20 = (pWVar6.normal).y;
									fVar21 = (pWVar6.normal).z;
									uVar24 = (pWVar6.center).x;
									uVar26 = (pWVar6.center).y;
									fVar27 = (pWVar6.center).z;
									fVar22 = (float)uStack_40;
									pUVar8[0].x = (float)uVar24 - (float)uVar18 * fVar22;
									pUVar8[0].y = (float)uVar26 - (float)uVar20 * fVar22;
									pUVar8[0].z = fVar27 - fVar21 * fVar22;
									pSVar12 = pWVar5.tipOn;
									if (pSVar12 == null) goto LAB_026e236c;
									uVar13 = pSVar12.Length;
									if ((int)uVar13 != 0) {
										lVar9 = 0;
										pSVar12[0] = true;
										do {
											if ((uVar13 & 0xffffffff) - 1 == lVar9) goto LAB_026e2368;
											pSVar12[lVar9 + 1] = false;
											lVar9 = lVar9 + 1;
										} while (lVar9 != 0xb);
										if (pWVar4 == null) {
		LAB_026e190c:
											ThrowNullReferenceException();
										}
										fVar22 = pWVar4.fingertipRadius;
										bVar3 = false;
										fVar27 = 0.0;
										lVar11 = 0x20;
										lVar9 = 0x28;
										fVar28 = fVar22 * 0.6;
										fVar21 = 0.0;
										do {
											pSVar12 = pWVar5.tipOn;
											if (pSVar12 == null) goto LAB_026e190c;
											uVar13 = lVar11 - 0x20;
											if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
											if (pSVar12[lVar11 + -0x20] == false) {
												if (pWVar6 == null) goto LAB_026e190c;
		LAB_026e15a4:
												pSVar12 = pWVar6.hasPrev;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) {
		LAB_026e1910:
													ThrowIndexOutOfRangeException();
												}
												pSVar12[lVar11 + -0x20] = false;
												pSVar12 = pWVar6.armed;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												bVar14 = false;
											}
											else {
												if (pWVar6 == null) goto LAB_026e190c;
												if (pWVar6.enabled == false) goto LAB_026e15a4;
												pUVar8 = pWVar5.tips;
												if (pUVar8 == null) goto LAB_026e190c;
												if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
												pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
												fVar31 = pfVar2[-2];
												fVar29 = pfVar2[-1];
												fVar30 = *pfVar2;
												fVar33 = fVar31 - (pWVar6.center).x;
												fVar35 = fVar29 - (pWVar6.center).y;
												fVar36 = fVar30 - (pWVar6.center).z;
												fVar32 = fVar28 + pWVar6.hx;
												if (ABS(fVar36 * (pWVar6.right).z + fVar33 * (pWVar6.right).x + fVar35 * (pWVar6.right).y) <= fVar32) {
													bVar14 = ABS(fVar36 * (pWVar6.up).z + fVar33 * (pWVar6.up).x + fVar35 * (pWVar6.up).y) <= fVar28 + pWVar6.hy;
												}
												else {
													bVar14 = false;
												}
												fVar33 = fVar36 * (pWVar6.normal).z + fVar33 * (pWVar6.normal).x + fVar35 * (pWVar6.normal).y;
												if (((fVar33 < 0.07) && (-0.05 < fVar33)) && (bVar14 != false)) {
													fVar36 = (fVar33 - fVar22) / 0.06;
													fVar35 = fVar36;
													if (1.0 < fVar36) {
														fVar35 = 1.0;
													}
													fVar35 = 1.0 - fVar35;
													if (fVar36 < 0.0) {
														fVar35 = 1.0;
													}
													if (fVar21 <= fVar35) {
														fVar21 = fVar35;
													}
												}
												fVar36 = fVar22 - fVar33;
												fVar35 = fVar27;
												if (fVar27 <= fVar36) {
													fVar35 = fVar36;
												}
												if (0.05 <= fVar36 || (fVar36 <= 0.0 || bVar14 == false)) {
													fVar35 = fVar27;
												}
												if (fVar33 <= fVar22 + pWVar4.releaseDepth) {
													pSVar12 = pWVar6.armed;
													if ((fVar33 < 0.0) && (bVar14 == false)) {
														if (pSVar12 != null) {
															if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
															bVar16 = false;
															goto LAB_026e16d8;
														}
														goto LAB_026e190c;
													}
													if (pSVar12 == null) goto LAB_026e190c;
												}
												else {
													pSVar12 = pWVar6.armed;
													if (pSVar12 == null) goto LAB_026e190c;
													if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
													bVar16 = true;
		LAB_026e16d8:
													pSVar12[lVar11 + -0x20] = bVar16;
												}
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												if ((((bVar14 & pSVar12[lVar11 + -0x20]) == 0) || (0.05 <= fVar36)) || (fVar36 < pWVar4.pressDepth)) {
													if (pSVar12[lVar11 + -0x20] != false) {
														pSVar15 = pWVar6.hasPrev;
														if (pSVar15 == null) goto LAB_026e190c;
														if ((uint)pSVar15.Length <= uVar13) goto LAB_026e1910;
														if (pSVar15[lVar11 + -0x20] != false) {
															pUVar8 = pWVar6.prev;
															if (pUVar8 == null) goto LAB_026e190c;
															if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
															pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
															fVar27 = (pWVar6.center).x;
															fVar36 = (pWVar6.center).y;
															fVar39 = pfVar2[-2];
															fVar40 = pfVar2[-1];
															fVar37 = (pWVar6.center).z;
															fVar38 = *pfVar2;
															fVar41 = (fVar38 - fVar37) * (pWVar6.normal).z + (fVar39 - fVar27) * (pWVar6.normal).x + (fVar40 - fVar36) * (pWVar6.normal).y;
															if ((fVar22 < fVar41) && (fVar42 = fVar22 - pWVar4.pressDepth, fVar33 <= fVar42)) {
																fVar34 = fVar41 - fVar33;
																if (fVar41 - fVar33 <= 1e-06) {
																	fVar34 = 1e-06;
																}
																fVar34 = (fVar41 - fVar42) / fVar34;
																fVar27 = (fVar39 + (fVar31 - fVar39) * fVar34) - fVar27;
																fVar36 = (fVar40 + (fVar29 - fVar40) * fVar34) - fVar36;
																fVar37 = (fVar38 + (fVar30 - fVar38) * fVar34) - fVar37;
																if ((ABS(fVar37 * (pWVar6.right).z + fVar27 * (pWVar6.right).x + fVar36 * (pWVar6.right).y) <= fVar32) && (ABS(fVar37 * (pWVar6.up).z + fVar27 * (pWVar6.up).x + fVar36 * (pWVar6.up).y) <= fVar28 + pWVar6.hy)) goto LAB_026e1710;
															}
														}
													}
												}
												else {
		LAB_026e1710:
													bVar3 = true;
													pSVar12[lVar11 + -0x20] = false;
												}
												pUVar8 = pWVar6.prev;
												if (pUVar8 == null) goto LAB_026e190c;
												if ((uint)pUVar8.Length <= uVar13) goto LAB_026e1910;
												pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
												pfVar2[-2] = fVar31;
												pfVar2[-1] = fVar29;
												*pfVar2 = fVar30;
												pSVar12 = pWVar6.hasPrev;
												if (pSVar12 == null) goto LAB_026e190c;
												if ((uint)pSVar12.Length <= uVar13) goto LAB_026e1910;
												bVar14 = true;
												fVar27 = fVar35;
											}
											lVar9 = lVar9 + 0xc;
											pSVar12[lVar11 + -0x20] = bVar14;
											lVar11 = lVar11 + 1;
										} while (lVar9 != 0xb8);
										fVar29 = pWVar6.hover;
										fVar28 = pWVar6.depth;
										fVar22 = 0.088;
										if (fVar21 - fVar29 < 0.0) {
											fVar22 = -0.088;
										}
										fVar22 = fVar29 + fVar22;
										if (ABS(fVar21 - fVar29) <= 0.088) {
											fVar22 = fVar21;
										}
										pWVar6.hover = fVar22;
										fVar21 = fVar27;
										if (fVar27 <= fVar28) {
											fVar22 = pWVar4.buttonReturnSpeed * 0.011;
											fVar21 = fVar22;
											if (fVar27 - fVar28 < 0.0) {
												fVar21 = -(pWVar4.buttonReturnSpeed * 0.011);
											}
											fVar21 = fVar28 + fVar21;
											if (ABS(fVar27 - fVar28) <= fVar22) {
												fVar21 = fVar27;
											}
										}
										pWVar6.depth = fVar21;
										if (!bVar3) {
											return;
										}
										SStack_60._list = 0x0;
										SStack_60._index = 0;
										SStack_60._version = 0;
										SStack_60._current = 0x0;
										fVar21 = UnityEngine_Time.get_unscaledTime();
										if (pWVar6 == null) goto LAB_026e20dc;
										if (0.15 <= fVar21 - pWVar6.lastPress) {
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
											if (!bVar3) {
												fVar21 = UnityEngine_Time.get_unscaledTime();
												pWVar6.lastPress = fVar21;
												pWVar6.presses = pWVar6.presses + 1;
												if (pWVar4 != null) {
													fVar21 = pWVar6.depth;
													if (pWVar6.depth <= pWVar4.buttonTravel) {
														fVar21 = pWVar4.buttonTravel;
													}
													pWVar6.depth = fVar21;
													if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_00 = Wardraft_Interaction_HandGrabber.All;
													if (__this_00 != null) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_78, __this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
														SStack_60._index = SStack_78._index;
														SStack_60._version = SStack_78._version;
														SStack_60._list = SStack_78._list;
														SStack_60._current = SStack_78._current;
														fVar21 = 3.4028235e+38;
														__this_02 = 0x0;
														while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60, 

																										Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar3) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Equality(x,null);
															if (!bVar3) {
																__this_01 = UnityEngine_Component.get_transform(x);
																UVar43 = UnityEngine_Transform.get_position(__this_01);
																fVar27 = UVar43.x - (pWVar6.center).x;
																fVar22 = UVar43.y - (pWVar6.center).y;
																fVar28 = UVar43.z - (pWVar6.center).z;
																fVar27 = fVar27 * fVar27 + fVar22 * fVar22 + fVar28 * fVar28;
																if (fVar27 < fVar21) {
																	fVar21 = fVar27;
																	__this_02 = x;
																}
															}
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar3 = UnityEngine_Object.op_Inequality(__this_02, 0x0);
														if (bVar3) {
															if (__this_02 == null) goto LAB_026e20dc;
															Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
														}
														pSVar7 = pWVar5.Pressed;
														if (pSVar7 == null) {
															return;
														}
														(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pWVar6,pSVar7.method);
														return;
													}
												}
		LAB_026e20dc:
												ThrowNullReferenceException();
											}
										}
										return;
									}
								}
							}
						}
		LAB_026e2368:
						ThrowIndexOutOfRangeException();
					}
				}
		LAB_026e236c:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public bool SlotShown(AttachmentSlot s)
	{
		System_Boolean_array *pSVar1;

		pSVar1 = this.slotOn;
		if ((uint)s < (uint)pSVar1.Length) {
			return pSVar1[s];
		}
		ThrowIndexOutOfRangeException();
	}

	public TextMeshPro ArrowText(AttachmentSlot s, int dir)
	{
		TMPro_TextMeshPro_array *pTVar1;

		if (dir < 0) {
			pTVar1 = this.prevTexts;
		}
		else {
			pTVar1 = this.nextTexts;
		}
		if (pTVar1 != null) {
			return pTVar1[s];
		}
		ThrowNullReferenceException();
	}

	public TextMeshPro GunText(int i)
	{
		TMPro_TextMeshPro_array *pTVar1;

		pTVar1 = this.gunTexts;
		if ((uint)i < (uint)pTVar1.Length) {
			return pTVar1[i];
		}
		ThrowIndexOutOfRangeException();
	}

	public bool get_OpenShown()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *x;

		x = this.openText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.openText != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.openText), pUVar3 != null)) {
				if (pcRam0000000005e1ae10 == (code *)0x0) {
					pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public bool get_OpenLive()
	{
		if (this.openButton != null) {
			return this.openButton.enabled != false;
		}
		return false;
	}

	public TextMeshPro get_OpenText()
	{
		return this.openText;
	}

	public void TestPokeOpen()
	{
		ulong uVar1;
		float *pfVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Maps_DoorSettings_o *pWVar4;
		Wardraft_CargoPlane_HoloPoke_o *pWVar5;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar6;
		System_Action_HoloPoke_Button__o *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		long lVar9;
		long lVar10;
		System_Boolean_array *pSVar11;
		ulong uVar12;
		bool bVar13;
		System_Boolean_array *pSVar14;
		bool bVar15;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		undefined8 uStack_40;

		pWVar5 = this._OpenPoke_k__BackingField;
		pWVar6 = this.openButton;
		uStack_40 = 0x3cf5c28f;
		pWVar4 = Wardraft_Maps_DoorSettings.Get();
		if (pWVar6 != null) {
			pSVar11 = pWVar6.armed;
			uVar12 = 0;
			do {
				if (pSVar11 == null) goto LAB_026e236c;
				if ((uint)pSVar11.Length <= uVar12) goto LAB_026e2368;
				pSVar11[uVar12] = uVar12 == 0;
				pSVar14 = pWVar6.hasPrev;
				if (pSVar14 == null) goto LAB_026e236c;
				if ((uint)pSVar14.Length <= uVar12) goto LAB_026e2368;
				uVar1 = uVar12 + 1;
				pSVar14[uVar12] = false;
				uVar12 = uVar1;
			} while (uVar1 != 0xc);
			pUVar8 = pWVar6.prev;
			if (pUVar8 != null) {
				if ((int)pUVar8.Length != 0) {
					uVar16 = (pWVar6.normal).x;
					uVar18 = (pWVar6.normal).y;
					fVar20 = (pWVar6.normal).z;
					uVar22 = (pWVar6.center).x;
					uVar24 = (pWVar6.center).y;
					fVar26 = (pWVar6.center).z;
					pUVar8[0].x = (float)uVar22 + (float)uVar16 * 0.05;
					pUVar8[0].y = (float)uVar24 + (float)uVar18 * 0.05;
					pUVar8[0].z = fVar26 + fVar20 * 0.05;
					pSVar11 = pWVar6.hasPrev;
					if (pSVar11 == null) goto LAB_026e236c;
					if ((int)pSVar11.Length != 0) {
						pSVar11[0] = true;
						pUVar8 = pWVar5.tips;
						if (pUVar8 == null) goto LAB_026e236c;
						if ((int)pUVar8.Length != 0) {
							uVar17 = (pWVar6.normal).x;
							uVar19 = (pWVar6.normal).y;
							fVar20 = (pWVar6.normal).z;
							uVar23 = (pWVar6.center).x;
							uVar25 = (pWVar6.center).y;
							fVar26 = (pWVar6.center).z;
							fVar21 = (float)uStack_40;
							pUVar8[0].x = (float)uVar23 - (float)uVar17 * fVar21;
							pUVar8[0].y = (float)uVar25 - (float)uVar19 * fVar21;
							pUVar8[0].z = fVar26 - fVar20 * fVar21;
							pSVar11 = pWVar5.tipOn;
							if (pSVar11 == null) goto LAB_026e236c;
							uVar12 = pSVar11.Length;
							if ((int)uVar12 != 0) {
								lVar9 = 0;
								pSVar11[0] = true;
								do {
									if ((uVar12 & 0xffffffff) - 1 == lVar9) goto LAB_026e2368;
									pSVar11[lVar9 + 1] = false;
									lVar9 = lVar9 + 1;
								} while (lVar9 != 0xb);
								if (pWVar4 == null) {
		LAB_026e190c:
									ThrowNullReferenceException();
								}
								fVar21 = pWVar4.fingertipRadius;
								bVar3 = false;
								fVar26 = 0.0;
								lVar10 = 0x20;
								lVar9 = 0x28;
								fVar27 = fVar21 * 0.6;
								fVar20 = 0.0;
								do {
									pSVar11 = pWVar5.tipOn;
									if (pSVar11 == null) goto LAB_026e190c;
									uVar12 = lVar10 - 0x20;
									if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
									if (pSVar11[lVar10 + -0x20] == false) {
										if (pWVar6 == null) goto LAB_026e190c;
		LAB_026e15a4:
										pSVar11 = pWVar6.hasPrev;
										if (pSVar11 == null) goto LAB_026e190c;
										if ((uint)pSVar11.Length <= uVar12) {
		LAB_026e1910:
											ThrowIndexOutOfRangeException();
										}
										pSVar11[lVar10 + -0x20] = false;
										pSVar11 = pWVar6.armed;
										if (pSVar11 == null) goto LAB_026e190c;
										if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
										bVar13 = false;
									}
									else {
										if (pWVar6 == null) goto LAB_026e190c;
										if (pWVar6.enabled == false) goto LAB_026e15a4;
										pUVar8 = pWVar5.tips;
										if (pUVar8 == null) goto LAB_026e190c;
										if ((uint)pUVar8.Length <= uVar12) goto LAB_026e1910;
										pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
										fVar30 = pfVar2[-2];
										fVar28 = pfVar2[-1];
										fVar29 = *pfVar2;
										fVar32 = fVar30 - (pWVar6.center).x;
										fVar34 = fVar28 - (pWVar6.center).y;
										fVar35 = fVar29 - (pWVar6.center).z;
										fVar31 = fVar27 + pWVar6.hx;
										if (ABS(fVar35 * (pWVar6.right).z + fVar32 * (pWVar6.right).x + fVar34 * (pWVar6.right).y) <= fVar31) {
											bVar13 = ABS(fVar35 * (pWVar6.up).z + fVar32 * (pWVar6.up).x + fVar34 * (pWVar6.up).y) <= fVar27 + pWVar6.hy;
										}
										else {
											bVar13 = false;
										}
										fVar32 = fVar35 * (pWVar6.normal).z + fVar32 * (pWVar6.normal).x + fVar34 * (pWVar6.normal).y;
										if (((fVar32 < 0.07) && (-0.05 < fVar32)) && (bVar13 != false)) {
											fVar35 = (fVar32 - fVar21) / 0.06;
											fVar34 = fVar35;
											if (1.0 < fVar35) {
												fVar34 = 1.0;
											}
											fVar34 = 1.0 - fVar34;
											if (fVar35 < 0.0) {
												fVar34 = 1.0;
											}
											if (fVar20 <= fVar34) {
												fVar20 = fVar34;
											}
										}
										fVar35 = fVar21 - fVar32;
										fVar34 = fVar26;
										if (fVar26 <= fVar35) {
											fVar34 = fVar35;
										}
										if (0.05 <= fVar35 || (fVar35 <= 0.0 || bVar13 == false)) {
											fVar34 = fVar26;
										}
										if (fVar32 <= fVar21 + pWVar4.releaseDepth) {
											pSVar11 = pWVar6.armed;
											if ((fVar32 < 0.0) && (bVar13 == false)) {
												if (pSVar11 != null) {
													if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
													bVar15 = false;
													goto LAB_026e16d8;
												}
												goto LAB_026e190c;
											}
											if (pSVar11 == null) goto LAB_026e190c;
										}
										else {
											pSVar11 = pWVar6.armed;
											if (pSVar11 == null) goto LAB_026e190c;
											if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
											bVar15 = true;
		LAB_026e16d8:
											pSVar11[lVar10 + -0x20] = bVar15;
										}
										if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
										if ((((bVar13 & pSVar11[lVar10 + -0x20]) == 0) || (0.05 <= fVar35)) || (fVar35 < pWVar4.pressDepth)) {
											if (pSVar11[lVar10 + -0x20] != false) {
												pSVar14 = pWVar6.hasPrev;
												if (pSVar14 == null) goto LAB_026e190c;
												if ((uint)pSVar14.Length <= uVar12) goto LAB_026e1910;
												if (pSVar14[lVar10 + -0x20] != false) {
													pUVar8 = pWVar6.prev;
													if (pUVar8 == null) goto LAB_026e190c;
													if ((uint)pUVar8.Length <= uVar12) goto LAB_026e1910;
													pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
													fVar26 = (pWVar6.center).x;
													fVar35 = (pWVar6.center).y;
													fVar38 = pfVar2[-2];
													fVar39 = pfVar2[-1];
													fVar36 = (pWVar6.center).z;
													fVar37 = *pfVar2;
													fVar40 = (fVar37 - fVar36) * (pWVar6.normal).z + (fVar38 - fVar26) * (pWVar6.normal).x + (fVar39 - fVar35) * (pWVar6.normal).y;
													if ((fVar21 < fVar40) && (fVar41 = fVar21 - pWVar4.pressDepth, fVar32 <= fVar41)) {
														fVar33 = fVar40 - fVar32;
														if (fVar40 - fVar32 <= 1e-06) {
															fVar33 = 1e-06;
														}
														fVar33 = (fVar40 - fVar41) / fVar33;
														fVar26 = (fVar38 + (fVar30 - fVar38) * fVar33) - fVar26;
														fVar35 = (fVar39 + (fVar28 - fVar39) * fVar33) - fVar35;
														fVar36 = (fVar37 + (fVar29 - fVar37) * fVar33) - fVar36;
														if ((ABS(fVar36 * (pWVar6.right).z + fVar26 * (pWVar6.right).x + fVar35 * (pWVar6.right).y) <= fVar31) && (ABS(fVar36 * (pWVar6.up).z + fVar26 * (pWVar6.up).x + fVar35 * (pWVar6.up).y) <= fVar27 + pWVar6.hy)) goto LAB_026e1710;
													}
												}
											}
										}
										else {
		LAB_026e1710:
											bVar3 = true;
											pSVar11[lVar10 + -0x20] = false;
										}
										pUVar8 = pWVar6.prev;
										if (pUVar8 == null) goto LAB_026e190c;
										if ((uint)pUVar8.Length <= uVar12) goto LAB_026e1910;
										pfVar2 = (float *)((long)pUVar8.m_Items + lVar9 + -0x20);
										pfVar2[-2] = fVar30;
										pfVar2[-1] = fVar28;
										*pfVar2 = fVar29;
										pSVar11 = pWVar6.hasPrev;
										if (pSVar11 == null) goto LAB_026e190c;
										if ((uint)pSVar11.Length <= uVar12) goto LAB_026e1910;
										bVar13 = true;
										fVar26 = fVar34;
									}
									lVar9 = lVar9 + 0xc;
									pSVar11[lVar10 + -0x20] = bVar13;
									lVar10 = lVar10 + 1;
								} while (lVar9 != 0xb8);
								fVar28 = pWVar6.hover;
								fVar27 = pWVar6.depth;
								fVar21 = 0.088;
								if (fVar20 - fVar28 < 0.0) {
									fVar21 = -0.088;
								}
								fVar21 = fVar28 + fVar21;
								if (ABS(fVar20 - fVar28) <= 0.088) {
									fVar21 = fVar20;
								}
								pWVar6.hover = fVar21;
								fVar20 = fVar26;
								if (fVar26 <= fVar27) {
									fVar21 = pWVar4.buttonReturnSpeed * 0.011;
									fVar20 = fVar21;
									if (fVar26 - fVar27 < 0.0) {
										fVar20 = -(pWVar4.buttonReturnSpeed * 0.011);
									}
									fVar20 = fVar27 + fVar20;
									if (ABS(fVar26 - fVar27) <= fVar21) {
										fVar20 = fVar26;
									}
								}
								pWVar6.depth = fVar20;
								if (!bVar3) {
									return;
								}
								SStack_60._list = 0x0;
								SStack_60._index = 0;
								SStack_60._version = 0;
								SStack_60._current = 0x0;
								fVar20 = UnityEngine_Time.get_unscaledTime();
								if (pWVar6 == null) goto LAB_026e20dc;
								if (0.15 <= fVar20 - pWVar6.lastPress) {
									if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
									if (!bVar3) {
										fVar20 = UnityEngine_Time.get_unscaledTime();
										pWVar6.lastPress = fVar20;
										pWVar6.presses = pWVar6.presses + 1;
										if (pWVar4 != null) {
											fVar20 = pWVar6.depth;
											if (pWVar6.depth <= pWVar4.buttonTravel) {
												fVar20 = pWVar4.buttonTravel;
											}
											pWVar6.depth = fVar20;
											if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_00 = Wardraft_Interaction_HandGrabber.All;
											if (__this_00 != null) {
												System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
												SStack_60._index = SStack_78._index;
												SStack_60._version = SStack_78._version;
												SStack_60._list = SStack_78._list;
												SStack_60._current = SStack_78._current;
												fVar20 = 3.4028235e+38;
												__this_02 = 0x0;
												while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar3) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar3 = UnityEngine_Object.op_Equality(x,null);
													if (!bVar3) {
														__this_01 = UnityEngine_Component.get_transform(x);
														UVar42 = UnityEngine_Transform.get_position(__this_01);
														fVar26 = UVar42.x - (pWVar6.center).x;
														fVar21 = UVar42.y - (pWVar6.center).y;
														fVar27 = UVar42.z - (pWVar6.center).z;
														fVar26 = fVar26 * fVar26 + fVar21 * fVar21 + fVar27 * fVar27;
														if (fVar26 < fVar20) {
															fVar20 = fVar26;
															__this_02 = x;
														}
													}
												}
												System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = UnityEngine_Object.op_Inequality(__this_02, 0x0);
												if (bVar3) {
													if (__this_02 == null) goto LAB_026e20dc;
													Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.18,0.02);
												}
												pSVar7 = pWVar5.Pressed;
												if (pSVar7 == null) {
													return;
												}
												(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pWVar6,pSVar7.method);
												return;
											}
										}
		LAB_026e20dc:
										ThrowNullReferenceException();
									}
								}
								return;
							}
						}
					}
				}
		LAB_026e2368:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026e236c:
		ThrowNullReferenceException();
	}

	public void TestRefresh()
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
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_07;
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
		ulong uVar14;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar15;
		ulong uVar16;
		float fVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o c_04;
		UnityEngine_Quaternion_o UVar26;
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

		Wardraft_CargoPlane_StationUi.Layout(this,method);
		method_07 = extraout_x1_04;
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
		pSVar5 = this.v;
		if (pSVar5 != null) {
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			pSVar6 = this.uv;
			if (pSVar6 != null) {
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				pSVar7 = this.r1;
				if (pSVar7 != null) {
					pSVar7._size = 0;
					pSVar7._version = pSVar7._version + 1;
					pSVar7 = this.r2;
					if (pSVar7 != null) {
						pSVar7._size = 0;
						pSVar7._version = pSVar7._version + 1;
						pSVar8 = this.col;
						if (pSVar8 != null) {
							pSVar8._size = 0;
							pSVar8._version = pSVar8._version + 1;
							pSVar9 = this.tri;
							if (pSVar9 != null) {
								pSVar9._size = 0;
								pSVar9._version = pSVar9._version + 1;
								iVar1 = this.phase;
								fVar20 = this.sweep;
								if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									method_07 = extraout_x1_00;
								}
								fStack_114 = 0.01;
								bVar4 = fVar20 < 0.0;
								if (1.0 < fVar20) {
									fVar20 = 1.0;
								}
								fVar20 = 1.0 - fVar20;
								if (bVar4) {
									fVar20 = 1.0;
								}
								uVar14 = 0;
								do {
									pSVar10 = this.gunAppear;
									if (pSVar10 == null) goto LAB_026f7188;
									if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
									fVar21 = pSVar10[uVar14];
									if (fStack_114 < fVar21) {
										if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_StationUi.ArcPose((int)uVar14,&UStack_b0,&UStack_c0,1.0 - fVar20 * fVar20 * fVar20,in_x3);
										pWVar11 = this.gunButtons;
										if (pWVar11 == null) goto LAB_026f7188;
										if ((uint)pWVar11.Length <= uVar14) goto LAB_026f718c;
										pWVar15 = pWVar11[uVar14];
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
										UVar26.z = UStack_c0.z;
										UVar26.w = UStack_c0.w;
										UVar26.x = UStack_c0.x;
										UVar26.y = UStack_c0.y;
										fStack_118 = fVar21;
										UVar25 = UnityEngine_Quaternion.op_Multiply(UVar26,UnityEngine_Vector3. forwardVector);
										fVar21 = UStack_b0.z;
										fStack_124 = UVar25.z;
										fStack_120 = UVar25.y;
										fStack_11c = UVar25.x;
										if (pWVar15 == null) goto LAB_026f7188;
										fVar17 = pWVar15.depth;
										uVar16 = (ulong)(uint)this.selected;
										fVar24 = UStack_b0.x;
										fVar22 = UStack_b0.y;
										UVar25 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(ZEXT412(0x3be56042) << 0x40));
										c.x = fVar24 + UVar25.x;
										c.y = fVar22 + UVar25.y;
										c.z = fVar21 + UVar25.z;
										fStack_128 = fVar24;
										Wardraft_CargoPlane_StationUi.Quad(this,c,q,(UnityEngine_Vector2_o)0x3d6d91693e03126e,0.0,0.25,0.0,0.0, 0.015,fStack_118,method_00);
										fVar24 = fStack_118;
										pSVar10 = this.btnFlash;
										if (pSVar10 == null) goto LAB_026f7188;
										if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
										fVar17 = (float)NEON_fminnm(fVar17,0x3c656042);
										fVar23 = fStack_128 + fStack_11c * fVar17;
										fVar22 = fVar22 + fStack_120 * fVar17;
										fVar21 = fStack_124 * fVar17 + fVar21;
										UVar25.y = fVar22;
										UVar25.x = fVar23;
										UVar25.z = fVar21;
										Wardraft_CargoPlane_StationUi.Quad(this,UVar25,q_00,(UnityEngine_Vector2_o)0x3d4ccccd3df5c28f,2.0, *(float *)(&UNK_011566c8 /* constant table: float[] {0.7, 1.4, -1, -10} or int[] {1060320051, 1068708659, -1082130432, -1054867456} */ + (ulong)(uVar14 == uVar16) * 4), pWVar15.hover,pSVar10[uVar14], *(float *)(&UNK_01157650 /* constant table: float[] {0.05, 0.3, 0, -0.005} or int[] {1028443341, 1050253722, 0, -1146890486} */ + (ulong)(uVar14 == uVar16) * 4),fStack_118, method_01);
										method_07 = extraout_x1_01;
										if (uVar14 == uVar16) {
											UVar25 = UnityEngine_Quaternion.op_Multiply(rotation_00, (UnityEngine_Vector3_o)(ZEXT812(0xba83126fbcb43958) << 0x20));
											c_00.x = fVar23 + UVar25.x;
											c_00.y = fVar22 + UVar25.y;
											c_00.z = fVar21 + UVar25.z;
											Wardraft_CargoPlane_StationUi.Quad(this,c_00,q_01,(UnityEngine_Vector2_o)0x3b03126f3dac0831,0.0,1.2, 0.0,0.0,0.9,fVar24,method_02);
											method_07 = extraout_x1_02;
										}
									}
									uVar14 = uVar14 + 1;
								} while (uVar14 != 10);
								uVar14 = 0;
								fStack_124 = 0.10400001;
								fStack_128 = -0.10400001;
								do {
									pSVar10 = this.slotAppear;
									if (pSVar10 == null) goto LAB_026f7188;
									if ((uint)pSVar10.Length <= uVar14) goto LAB_026f718c;
									pSVar13 = this.slotOn;
									if (pSVar13 == null) goto LAB_026f7188;
									if ((uint)pSVar13.Length <= uVar14) goto LAB_026f718c;
									fStack_118 = pSVar10[uVar14];
									if ((fStack_114 < fStack_118) && (pSVar13[uVar14] != false)) {
										pUVar12 = this.slotRoots;
										if (pUVar12 == null) goto LAB_026f7188;
										if ((uint)pUVar12.Length <= uVar14) {
		LAB_026f718c:
											ThrowIndexOutOfRangeException();
										}
										__this_00 = pUVar12[uVar14];
										if (__this_00 == null) goto LAB_026f7188;
										UVar25 = UnityEngine_Transform.get_localPosition(__this_00);
										c_02.z = UVar25.z;
										fStack_120 = UVar25.y;
										fStack_11c = UVar25.x;
										uStack_f0 = UVar25._0_8_;
										uStack_e8 = CONCAT44(uStack_e8._4_4_,c_02.z);
										UVar26 = UnityEngine_Transform.get_localRotation(__this_00);
										uStack_e8 = CONCAT44(UVar26.x,(undefined4)uStack_e8);
										uStack_e0 = UVar26._4_8_;
										uStack_d8 = CONCAT44(uStack_d8._4_4_,UVar26.w);
										UVar25 = UnityEngine_Transform.get_localScale(__this_00);
										fVar20 = UVar25.x;
										uStack_d8 = CONCAT44(fVar20,(undefined4)uStack_d8);
										uStack_d0 = UVar25._4_8_;
										if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uVar18 = 0xbba3d70a;
										uVar16 = (ulong)(uint)fStack_114;
										c_01.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0x3ba3d70a,&uStack_f0);
										fVar21 = fStack_118;
										fVar24 = UVar25.y * 0.1;
										s.y = fVar24;
										s.x = fVar20 * 0.27;
										c_01.y = (undefined4)uVar18;
										c_01.z = (float)uVar16;
										Wardraft_CargoPlane_StationUi.Quad(this,c_01,UVar26,s,0.0,0.22,0.0,0.0,0.01,fStack_118,method_03);
										s_00.y = fVar24;
										s_00.x = fVar20 * 0.27;
										c_02.y = fStack_120;
										c_02.x = fStack_11c;
										Wardraft_CargoPlane_StationUi.Quad(this,c_02,UVar26,s_00,2.0,0.85,0.0,0.0,0.035,fVar21,method_04);
										uVar19 = 0xba9d4952;
										uVar18 = 0x3c9ba5e4;
										c_03.x = Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(0,&uStack_f0);
										s_01.y = 0.0014;
										s_01.x = fVar20 * 0.23000002;
										c_03.y = (undefined4)uVar18;
										c_03.z = (float)uVar19;
										Wardraft_CargoPlane_StationUi.Quad(this,c_03,UVar26,s_01,0.0,0.6,0.0,0.0,0.35,fVar21,method_05);
										uVar16 = 0;
										fStack_11c = fVar20 * 0.05;
										fStack_120 = UVar25.y * 0.066;
										bVar4 = true;
										do {
											bVar3 = bVar4;
											if (bVar3) {
												pWVar11 = this.prevButtons;
											}
											else {
												pWVar11 = this.nextButtons;
											}
											if (pWVar11 == null) goto LAB_026f7188;
											if ((uint)pWVar11.Length <= uVar14) goto LAB_026f718c;
											pWVar15 = pWVar11[uVar14];
											UVar25 = UnityEngine_Quaternion.op_Multiply(UVar26,UnityEngine_Vector3. forwardVector);
											if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (pWVar15 == null) goto LAB_026f7188;
											fVar20 = -0.0015;
											fVar21 = pWVar15.depth;
											pfVar2 = &fStack_128;
											if (!bVar3) {
												pfVar2 = &fStack_124;
											}
											fVar22 = -0.012;
											fVar24 = (float)Wardraft_CargoPlane_StationUi.<Draw>g__L_138_0(*pfVar2,&uStack_f0);
											fVar17 = 0.0;
											if (iVar1 == 2) {
												fVar17 = pWVar15.hover;
											}
											pSVar10 = this.btnFlash;
											if (pSVar10 == null) goto LAB_026f7188;
											uVar16 = uVar14 * 2 + 10 | uVar16;
											if ((uint)pSVar10.Length <= uVar16) goto LAB_026f718c;
											fVar21 = (float)NEON_fminnm(fVar21,fStack_114);
											c_04.z = fVar20 + UVar25.z * fVar21;
											c_04.x = fVar24 + UVar25.x * fVar21;
											c_04.y = fVar22 + UVar25.y * fVar21;
											s_02.y = fStack_120;
											s_02.x = fStack_11c;
											Wardraft_CargoPlane_StationUi.Quad(this,c_04,UVar26,s_02,0.0,0.9,fVar17,pSVar10[uVar16],0.08, fStack_118,method_06);
											uVar16 = 1;
											method_07 = extraout_x1_03;
											bVar4 = false;
										} while (bVar3);
									}
									uVar14 = uVar14 + 1;
								} while (uVar14 != 5);
								Wardraft_CargoPlane_StationUi.DrawOpen(this,method_07);
								if (this.uiMesh != null) {
									UnityEngine_Mesh.Clear(this.uiMesh);
									if (this.uiMesh != null) {
										UnityEngine_Mesh.SetVertices(this.uiMesh,this.v);
										if (this.uiMesh != null) {
											UnityEngine_Mesh.SetUVs(this.uiMesh,0,this.uv);
											if (this.uiMesh != null) {
												UnityEngine_Mesh.SetUVs(this.uiMesh,1,this.r1);
												if (this.uiMesh != null) {
													UnityEngine_Mesh.SetUVs(this.uiMesh,2,this.r2);
													if (this.uiMesh != null) {
														UnityEngine_Mesh.SetColors(this.uiMesh,this.col);
														if (this.uiMesh != null) {
															UnityEngine_Mesh.SetTriangles(this.uiMesh,this.tri,0);
															if (this.uiMesh != null) {
																UStack_110.m_Center.z = -0.45;
																UStack_110.m_Extents.x = 1.0;
																UStack_110.m_Center.x = 0.0;
																UStack_110.m_Center.y = 0.6;
																UStack_110.m_Extents.y = 0.7;
																UStack_110.m_Extents.z = 0.7;
																UnityEngine_Mesh.set_bounds(this.uiMesh,&UStack_110);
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

	public void .ctor()
	{
		Wardraft_CargoPlane_HoloPoke_o *pWVar1;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar2;
		TMPro_TextMeshPro_array *pTVar3;
		UnityEngine_Transform_array *pUVar4;
		System_Boolean_array *pSVar5;
		System_Single_array *pSVar6;
		System_Collections_Generic_List_Vector3__o *pSVar7;
		System_Collections_Generic_List_Vector2__o *pSVar8;
		System_Collections_Generic_List_Vector4__o *pSVar9;
		System_Collections_Generic_List_Color32__o *__this_00;
		System_Collections_Generic_List_int__o *pSVar10;
		MethodInfo *extraout_x1;
		undefined8 uVar11;

		this.holoY = 0.68;
		(this.textColor).b = 0.97;
		(this.textColor).a = 1.0;
		(this.textColor).r = 0.8;
		(this.textColor).g = 0.93;
		(this.dimColor).b = 0.68;
		(this.dimColor).a = 1.0;
		(this.dimColor).r = 0.45;
		(this.dimColor).g = 0.62;
		pWVar1 =  func_0x02600c80(Wardraft_CargoPlane_HoloPoke_TypeInfo,method);
		Wardraft_CargoPlane_HoloPoke.ctor(pWVar1);
		this._Poke_k__BackingField = pWVar1;
		func_0x026009b8(&this._Poke_k__BackingField,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_CargoPlane_HoloPoke_TypeInfo);
		Wardraft_CargoPlane_HoloPoke.ctor(pWVar1);
		this._OpenPoke_k__BackingField = pWVar1;
		func_0x026009b8(&this._OpenPoke_k__BackingField,pWVar1);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_HoloPoke_Button___TypeInfo,10);
		this.gunButtons = pWVar2;
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_HoloPoke_Button___TypeInfo,5);
		this.prevButtons = pWVar2;
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_HoloPoke_Button___TypeInfo,5);
		this.nextButtons = pWVar2;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,10);
		this.gunTexts = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,5);
		this.slotLabels = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,5);
		this.slotValues = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,5);
		this.prevTexts = pTVar3;
		func_0x026009b8();
		pTVar3 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,5);
		this.nextTexts = pTVar3;
		func_0x026009b8();
		pUVar4 = func_0x02600adc(UnityEngine_Transform___TypeInfo,5);
		this.slotRoots = pUVar4;
		func_0x026009b8();
		pSVar5 = func_0x02600adc(bool___TypeInfo,5);
		this.slotOn = pSVar5;
		func_0x026009b8();
		pSVar6 = func_0x02600adc(float___TypeInfo,5);
		this.slotAppear = pSVar6;
		func_0x026009b8();
		pSVar6 = func_0x02600adc(float___TypeInfo,10);
		this.gunAppear = pSVar6;
		func_0x026009b8();
		pSVar6 = func_0x02600adc(float___TypeInfo,0x14);
		this.btnFlash = pSVar6;
		func_0x026009b8(&this.btnFlash);
		uVar11 = NEON_fmov(0xbf800000,4);
		this.selected = -1;
		this.dirty = true;
		this.deployT = (float)(int)uVar11;
		this.closeT = (float)(int)((ulong)uVar11 >> 0x20);
		this.lastT = -2.0;
		pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar7,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = pSVar7;
		func_0x026009b8(&this.v,pSVar7);
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar8,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = pSVar8;
		func_0x026009b8(&this.uv,pSVar8);
		pSVar9 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar9,Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.r1 = pSVar9;
		func_0x026009b8(&this.r1,pSVar9);
		pSVar9 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar9,Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.r2 = pSVar9;
		func_0x026009b8(&this.r2,pSVar9);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Color32>_TypeInfo);
		System_Collections_Generic_List<Color32>.ctor(__this_00,Method_System_Collections_Generic_List<Color32>__ctor__);
		this.col = __this_00;
		func_0x026009b8(&this.col,__this_00);
		pSVar10 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar10,Method_System_Collections_Generic_List<int>__ctor__);
		this.tri = pSVar10;
		func_0x026009b8(&this.tri,pSVar10);
		pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar7,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.lv = pSVar7;
		func_0x026009b8(&this.lv,pSVar7);
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar8,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.luv = pSVar8;
		func_0x026009b8(&this.luv,pSVar8);
		pSVar10 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar10,Method_System_Collections_Generic_List<int>__ctor__);
		this.lt = pSVar10;
		func_0x026009b8(&this.lt,pSVar10);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		UnityEngine_Vector3_array *pUVar2;
		Wardraft_CargoPlane_StationUi_StaticFields *pWVar3;

		pWVar3 = Wardraft_CargoPlane_StationUi_TypeInfo.static_fields;
		(pWVar3.Eye).x = 0.0;
		(pWVar3.Eye).y = 1.0;
		(pWVar3.Eye).z = -0.85;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
		if (pUVar2 != null) {
			uVar1 = (uint)pUVar2.Length;
			if (uVar1 != 0) {
				pUVar2[0].x = -0.6;
				pUVar2[0].y = 0.86;
				pUVar2[0].z = -0.3;
				if (uVar1 != 1) {
					pUVar2[1].z = -0.3;
					pUVar2[1].x = 0.6;
					pUVar2[1].y = 0.86;
					if (2 < uVar1) {
						pUVar2[2].x = -0.6;
						pUVar2[2].y = 0.56;
						pUVar2[2].z = -0.3;
						if (uVar1 != 3) {
							pUVar2[3].z = -0.3;
							pUVar2[3].x = 0.6;
							pUVar2[3].y = 0.56;
							if (4 < uVar1) {
								pUVar2[4].x = -0.6;
								pUVar2[4].y = 0.56;
								pUVar2[4].z = -0.3;
								Wardraft_CargoPlane_StationUi.PanelPos = pUVar2;
								func_0x026009b8();
								pWVar3 = Wardraft_CargoPlane_StationUi_TypeInfo.static_fields;
								(pWVar3.StatsPos).x = 0.0;
								(pWVar3.StatsPos).y = 1.29;
								(pWVar3.StatsPos).z = 0.06;
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <Build>b__107_0(HoloPoke.Button b)
	{
		System_Action_o *pSVar1;

		if (this.inZone != false) {
			pSVar1 = this.OpenPressed;
			this.openFlash = 1.0;
			this.dirty = true;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
				return;
			}
		}
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <Draw>g__L|138_0(Vector3 o, ref StationUi.<>c__DisplayClass138_0 )
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = *param_4;
		UVar2.x = param_1 * param_4[7];
		UVar2.y = param_2 * param_4[8];
		UVar2.z = param_3 * param_4[9];
		UVar2 = UnityEngine_Quaternion.op_Multiply(*(param_4 + 3),UVar2);
		return fVar1 + UVar2.x;
	}
}

