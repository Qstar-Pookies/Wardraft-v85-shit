// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct GoreHeadView.PackedVertex // TypeDefIndex: 1731
{
	// Fields
	public Vector3 p; // 0x0
	public Vector3 n; // 0xC
	public Vector4 t; // 0x18
	public Vector2 uv; // 0x28
}

// Namespace: 
private sealed class GoreHeadView.Src // TypeDefIndex: 1732
{
	// Fields
	public Vector3[] v; // 0x10
	public Vector3[] n; // 0x18
	public Vector3[] collapse; // 0x20
	public Vector3[] rest; // 0x28
	public Vector2[] uv; // 0x30
	public Vector4[] tan; // 0x38
	public int[] bits; // 0x40
	public int[][] t; // 0x48
	public bool hasLiner; // 0x50
	public GoreHeadView.PackedVertex[] packed; // 0x58
	public int[] linerIdx; // 0x60
	public Vector3[] linerTo; // 0x68
	public int[] linerBits; // 0x70
	public Bounds bounds; // 0x78

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GoreHeadView.<>c // TypeDefIndex: 1733
{
	// Fields
	public static readonly GoreHeadView.<>c <>9; // 0x0
	public static Action<Material> <>9__55_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreHeadView___c_o *this;
		Wardraft_Combat_Gore_GoreHeadView___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Combat_Gore_GoreHeadView_<>c.__9 = this;
		pWVar4 = Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal void <TwoSided>b__55_0(Material m)
	{
		UnityEngine_Object_o *pUVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar3;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(m,null);
		if (bVar2) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
			if (pSVar3 == null) {
		LAB_02c4415c:
				ThrowNullReferenceException();
			}
			bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, m,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
				if (pSVar3 == null) goto LAB_02c4415c;
				System_Collections_Generic_Dictionary<object,_object>.Remove(pSVar3,m, Method_System_Collections_Generic_Dictionary<Material,_Material>_Remove__);
				pUVar1 = pUStack_28;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar1,null);
				pUVar1 = pUStack_28;
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar1);
				}
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct GoreHeadView.<>c__DisplayClass253_0 // TypeDefIndex: 1734
{
	// Fields
	public uint s; // 0x0
}

// Namespace: Wardraft.Combat.Gore
public class GoreHeadView : MonoBehaviour // TypeDefIndex: 1735
{
	// Fields
	private SkinnedMeshRenderer body; // 0x20
	private Mesh originalBody; // 0x28
	private Transform headBone; // 0x30
	private MeshFilter piecesFilter; // 0x38
	private MeshRenderer piecesRenderer; // 0x40
	private Mesh combined; // 0x48
	private MeshRenderer stumpBody; // 0x50
	private MeshRenderer stumpHead; // 0x58
	private Transform headRoot; // 0x60
	private Rigidbody looseBody; // 0x68
	private int layer; // 0x70
	private int pieceCount; // 0x74
	[CompilerGenerated]
	private ulong <Shown>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <ShownTriangles>k__BackingField; // 0x80
	[CompilerGenerated]
	private static Action<GoreHeadView, ulong> HeadApplied; // 0x0
	public static Func<Material, Material> MaterialFallback; // 0x8
	private static readonly int FabricTintId; // 0x10
	private static readonly List<Material> matScratch; // 0x18
	private MaterialPropertyBlock tintBlock; // 0x88
	private static readonly Dictionary<Material, Material> twoSided; // 0x20
	private static bool unloadHooked; // 0x28
	private readonly List<Material> lastSrc; // 0x90
	private Delegate lastFallback; // 0x98
	private static readonly Dictionary<Mesh, GoreHeadView.Src> cache; // 0x30
	public static bool WoundsOnPieces; // 0x38
	private static GoreHeadView.PackedVertex[] sv; // 0x40
	private static Vector3[] srest; // 0x48
	private static ushort[] si16; // 0x50
	private static int[] si32; // 0x58
	private static readonly int[] subCount; // 0x60
	private static readonly int[] subStart; // 0x68
	private static readonly int[] subFill; // 0x70
	private static readonly SubMeshDescriptor[] subDesc; // 0x78
	private static readonly VertexAttributeDescriptor[] layoutPlain; // 0x80
	private static readonly VertexAttributeDescriptor[] layoutRest; // 0x88
	private const MeshUpdateFlags FastFlags = 11;
	private static bool anyRest; // 0x90
	private static Matrix4x4 restM; // 0x94
	private static readonly int[] BlastOrder; // 0xD8
	private static readonly List<Mesh> pieceList; // 0xE0
	[CompilerGenerated]
	private static int <CombineCount>k__BackingField; // 0xE8
	[CompilerGenerated]
	private static long <CombineTicks>k__BackingField; // 0xF0
	private static readonly Stopwatch combineWatch; // 0xF8
	[CompilerGenerated]
	private ulong <ShownVisual>k__BackingField; // 0xA0
	private ulong lastHeadVisual; // 0xA8
	[CompilerGenerated]
	private bool <ShotOff>k__BackingField; // 0xB0
	private int halfFace; // 0xB4
	private int drawSide; // 0xB8
	private ulong slicedBits; // 0xC0
	private GoreHit pendingHit; // 0xC8
	private ulong dmgVariants; // 0xD0
	private int dmgPicked; // 0xD8
	public static float CombineBudgetMs; // 0x100
	[CompilerGenerated]
	private static int <DeferredVisuals>k__BackingField; // 0x104
	private static int budgetFrame; // 0x108
	private static int budgetCount; // 0x10C
	private static long budgetTicks; // 0x110
	private bool visualPending; // 0xDC
	private Vector3 dropFrom; // 0xE0
	private Vector3 flopAxis; // 0xEC
	private Quaternion dropRot; // 0xF8
	private float dropAt; // 0x108
	private float restDrop; // 0x10C
	private bool dropping; // 0x110
	private const float FlopSeconds = 0.35;
	private const float FlopDegrees = 35;
	public static readonly List<GoreHeadView> Active; // 0x118
	private static int worldMask; // 0x120
	private Vector3 lastNeck; // 0x114
	private float settleAt; // 0x120
	private float glideAt; // 0x124
	private bool gliding; // 0x128
	private Vector3 glideFromP; // 0x12C
	private Vector3 glideToP; // 0x138
	private Quaternion glideFromQ; // 0x144
	private Quaternion glideToQ; // 0x154
	private const float GlideSeconds = 0.3;
	private const float SettleDelay = 0.4;
	[CompilerGenerated]
	private int <Settles>k__BackingField; // 0x164
	private float clearUntil; // 0x168
	private float nextClear; // 0x16C
	private int clearGlides; // 0x170
	public static float ClearSeconds; // 0x124
	public static float ClearStep; // 0x128
	private static readonly Collider[] clearHits; // 0x130
	[CompilerGenerated]
	private static int <RolledOffBodies>k__BackingField; // 0x138
	public static float FlightSpeedMin; // 0x13C
	public static float FlightSpeedMax; // 0x140
	public static float FlightUpMin; // 0x144
	public static float FlightUpMax; // 0x148
	public static float SpinMin; // 0x14C
	public static float SpinMax; // 0x150
	public static float RollMin; // 0x154
	public static float RollMax; // 0x158
	public static float RollSeconds; // 0x15C
	private const float HeadRadius = 0.085;
	private const float FlightDt = 0.011111111;
	private const float FlightMaxSeconds = 2;
	public static float GroundNormalY; // 0x160
	public static float WallRestitution; // 0x164
	public static float WallFriction; // 0x168
	public static float WallMinOut; // 0x16C
	public static float GroundBounceSpeed; // 0x170
	public static float GroundRestitution; // 0x174
	[CompilerGenerated]
	private static int <WallBounces>k__BackingField; // 0x178
	[CompilerGenerated]
	private static int <LedgeTipOffs>k__BackingField; // 0x17C
	private readonly Vector3[] wallHitP; // 0x178
	private readonly Vector3[] wallHitNrm; // 0x180
	private readonly float[] wallHitT; // 0x188
	private int wallHitN; // 0x190
	private int wallHitFx; // 0x194
	private bool flying; // 0x198
	private bool flyLandedFx; // 0x199
	private float flyAt; // 0x19C
	private float flyLandT; // 0x1A0
	private int flyN; // 0x1A4
	private Vector3[] flyP; // 0x1A8
	private Quaternion[] flyQ; // 0x1B0
	private Vector3 flyLandP; // 0x1B8
	private Vector3 flyLandN; // 0x1C4
	private Vector3 flyRollDir; // 0x1D0
	private Vector3 flyRollEnd; // 0x1DC
	private TrailRenderer neckTrail; // 0x1E8
	public int FxOwner; // 0x1F0
	[CompilerGenerated]
	private float <FlightHorizontal>k__BackingField; // 0x1F4
	[CompilerGenerated]
	private static int <Throws>k__BackingField; // 0x180
	private float flyDescendT; // 0x1F8
	private float flyStartY; // 0x1FC
	private float nextFlightBodyCheck; // 0x200
	public static float FlightBodyStep; // 0x184
	public static float FlightBodyDrop; // 0x188
	public static float FlightBodyGround; // 0x18C
	[CompilerGenerated]
	private static int <FlightsCutOnBody>k__BackingField; // 0x190
	public static int FlightBodyChecks; // 0x194
	public static int FlightBodyOverlaps; // 0x198
	private float detachedAt; // 0x204
	private bool thrownHere; // 0x208
	private bool restTaken; // 0x209
	public static float LateRestWindow; // 0x19C
	public static bool RestPoseAlways; // 0x1A0
	[CompilerGenerated]
	private static int <RestPosesRefused>k__BackingField; // 0x1A4
	public bool HideNearCamera; // 0x20A
	[CompilerGenerated]
	private static int <LateMaterialSyncs>k__BackingField; // 0x1A8
	public const float NearCameraHide = 0.3;
	private bool camHidden; // 0x20B

	// Properties
	public ulong Shown { get; set; }
	public bool Bound { get; }
	public Transform HeadBone { get; }
	public Rigidbody LooseHead { get; }
	public int VisiblePieces { get; }
	public MeshRenderer PiecesRenderer { get; }
	public MeshRenderer StumpBodyRenderer { get; }
	public MeshRenderer StumpHeadRenderer { get; }
	public int ShownTriangles { get; set; }
	public Transform HeadRoot { get; }
	public Color MaskTint { get; }
	public static int CombineCount { get; set; }
	public static long CombineTicks { get; set; }
	public ulong ShownVisual { get; set; }
	public bool ShotOff { get; set; }
	public int DrawnFace { get; }
	public ulong SlicedRegions { get; }
	public int HalfFace { get; set; }
	public ulong DamagedVariants { get; }
	public static int DeferredVisuals { get; set; }
	public bool VisualPending { get; }
	public bool Dropping { get; }
	public Vector3 DropStart { get; }
	public int Settles { get; set; }
	public static int RolledOffBodies { get; set; }
	public static int WallBounces { get; set; }
	public static int LedgeTipOffs { get; set; }
	public int LastThrowWallHits { get; }
	public bool Flying { get; }
	public Vector3 FlightLandPoint { get; }
	public Vector3 FlightRestPoint { get; }
	public float FlightHorizontal { get; set; }
	public static int Throws { get; set; }
	public static int FlightsCutOnBody { get; set; }
	public static int RestPosesRefused { get; set; }
	public bool ThrownHere { get; }
	public static int LateMaterialSyncs { get; set; }
	public bool HiddenNearCamera { get; }
	public Transform CurrentHeadFrame { get; }

	// Methods

	[CompilerGenerated]
	public ulong get_Shown()
	{
		return this._Shown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Shown(ulong value)
	{
		this._Shown_k__BackingField = value;
		return;
	}

	public bool get_Bound()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *x;

		x = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = this.headBone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pUVar3,0);
			return (bool)(~bVar2 & 1);
		}
		return false;
	}

	public Transform get_HeadBone()
	{
		return this.headBone;
	}

	public Rigidbody get_LooseHead()
	{
		bool bVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pUVar2 = 0x0;
		if (bVar1) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			pUVar2 = 0x0;
			if (bVar1) {
				pUVar2 = this.looseBody;
			}
		}
		return pUVar2;
	}

	public int get_VisiblePieces()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		int iVar3;
		UnityEngine_Object_o *pUVar4;

		pUVar4 = this.piecesRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.piecesRenderer == null) goto LAB_02c3540c;
			bVar1 = UnityEngine_Renderer.get_enabled(this.piecesRenderer);
			if (!bVar1) goto LAB_02c35350;
			if ((this.piecesRenderer == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.piecesRenderer), pUVar2 == null)) goto LAB_02c3540c;
			bVar1 = UnityEngine_GameObject.get_activeInHierarchy(pUVar2);
			if (!bVar1) goto LAB_02c35350;
			iVar3 = this.pieceCount;
		}
		else {
		LAB_02c35350:
			iVar3 = 0;
		}
		pUVar4 = this.stumpBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.stumpBody == null) goto LAB_02c3540c;
			bVar1 = UnityEngine_Renderer.get_enabled(this.stumpBody);
			iVar3 = iVar3 + (uint)bVar1;
		}
		pUVar4 = this.stumpHead;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.stumpHead == null) {
		LAB_02c3540c:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Renderer.get_enabled(this.stumpHead);
			if (bVar1) {
				if ((this.stumpHead == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.stumpHead), pUVar2 == null)) goto LAB_02c3540c;
				bVar1 = UnityEngine_GameObject.get_activeInHierarchy(pUVar2);
				iVar3 = iVar3 + (uint)bVar1;
			}
		}
		return iVar3;
	}

	public MeshRenderer RegionRenderer(int r)
	{
		return this.piecesRenderer;
	}

	public MeshRenderer get_PiecesRenderer()
	{
		return this.piecesRenderer;
	}

	public MeshRenderer get_StumpBodyRenderer()
	{
		return this.stumpBody;
	}

	public MeshRenderer get_StumpHeadRenderer()
	{
		return this.stumpHead;
	}

	[CompilerGenerated]
	public int get_ShownTriangles()
	{
		return this._ShownTriangles_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownTriangles(int value)
	{
		this._ShownTriangles_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_HeadApplied(Action<GoreHeadView, ulong> value)
	{
		System_Action_GoreHeadView__ulong__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_GoreHeadView__ulong__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_GoreHeadView__ulong__o *a;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		a = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<GoreHeadView,_ulong>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<GoreHeadView,_ulong>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_HeadApplied(Action<GoreHeadView, ulong> value)
	{
		System_Action_GoreHeadView__ulong__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_GoreHeadView__ulong__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_GoreHeadView__ulong__o *source;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		source = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<GoreHeadView,_ulong>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<GoreHeadView,_ulong>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public Transform get_HeadRoot()
	{
		return this.headRoot;
	}

	public static GoreHeadView Attach(GameObject host, SkinnedMeshRenderer body, Transform headBone, int layer)
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadView_o *this;

		if (host != null) {
			this =  UnityEngine_GameObject.GetComponent<object>(host, Method_UnityEngine_GameObject_GetComponent<GoreHeadView>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(this,null);
			if (bVar1) {
				this =  UnityEngine_GameObject.AddComponent<object>(host, Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__);
			}
			if (this != null) {
				Wardraft_Combat_Gore_GoreHeadView.Bind(this,body,headBone,layer,method);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private void Bind(SkinnedMeshRenderer b, Transform head, int lay)
	{
		bool bVar1;
		bool decap;
		bool obliterated;
		bool bVar2;
		int iVar3;
		UnityEngine_Mesh_o *pUVar4;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar5;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Material_array *mats;
		UnityEngine_MeshFilter_o *pUVar8;
		UnityEngine_MeshRenderer_o *pUVar9;
		Wardraft_Combat_Gore_GoreHeadView_c *method_00;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar10;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar11;
		System_Action_GoreHeadView__ulong__o *pSVar13;
		UnityEngine_SkinnedMeshRenderer_o **ppUVar14;
		UnityEngine_Mesh_o **ppUVar15;
		UnityEngine_Transform_o **ppUVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_MeshFilter_o **ppUVar19;
		UnityEngine_Mesh_array **ppUVar12;

		ppUVar14 = &this.body;
		pUVar17 = *ppUVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar17,b);
		if (bVar1) {
			pUVar18 = this.headBone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar18,head);
			if (bVar1) {
				pUVar18 = this.headRoot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar18,null);
				if (bVar1) {
					return;
				}
			}
		}
		this.body = b;
		func_0x026009b8(ppUVar14,b);
		this.headBone = head;
		func_0x026009b8(&this.headBone,head);
		ppUVar15 = &this.originalBody;
		pUVar17 = *ppUVar15;
		this.layer = lay;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar1) {
			pUVar17 = *ppUVar14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar17,null);
			if (bVar1) {
				pUVar4 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(*ppUVar14);
				*ppUVar15 = pUVar4;
				func_0x026009b8(ppUVar15,pUVar4);
			}
		}
		pWVar5 = this;
		pWVar6 = Wardraft_Combat_Gore_GoreHeadAsset.Get(pWVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			return;
		}
		pUVar18 = this.headBone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (bVar1) {
			return;
		}
		pUVar17 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar1) {
			return;
		}
		ppUVar16 = &this.headRoot;
		pUVar18 = *ppUVar16;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (bVar1) {
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"GoreHead");
			if (pUVar7 == null) {
		LAB_02c35d4c:
				ThrowNullReferenceException();
			}
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar7);
			*ppUVar16 = pUVar18;
			func_0x026009b8(ppUVar16,pUVar18);
			if (*ppUVar16 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(*ppUVar16,this.headBone,false);
			if ((this.headRoot == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.headRoot), pUVar7 == null)) goto LAB_02c35d4c;
			pMVar10 = 0x0;
			UnityEngine_GameObject.set_layer(pUVar7,this.layer);
			mats = Wardraft_Combat_Gore_GoreHeadView.Materials(this,pWVar6,pMVar10);
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"Pieces");
			if (pUVar7 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar7,this.layer);
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar7);
			if (pUVar18 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar18,this.headRoot,false);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			ppUVar19 = &this.piecesFilter;
			*ppUVar19 = pUVar8;
			func_0x026009b8(ppUVar19,pUVar8);
			pUVar17 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar17);
			if (pUVar17 == null) goto LAB_02c35d4c;
			UnityEngine_Object.set_name(pUVar17,"GoreHeadCombined");
			ppUVar15 = &this.combined;
			*ppUVar15 = pUVar17;
			func_0x026009b8(ppUVar15,pUVar17);
			if (*ppUVar15 == null) goto LAB_02c35d4c;
			UnityEngine_Mesh.MarkDynamic(*ppUVar15);
			if (*ppUVar19 == null) goto LAB_02c35d4c;
			pMVar10 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(*ppUVar19,*ppUVar15);
			pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar9,mats,pMVar10);
			this.piecesRenderer = pUVar9;
			func_0x026009b8(&this.piecesRenderer,pUVar9);
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"StumpHead");
			if (pUVar7 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar7,this.layer);
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar7);
			if (pUVar18 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar18,*ppUVar16,false);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if ((pWVar6 == null) || (pUVar8 == null)) goto LAB_02c35d4c;
			pMVar10 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pWVar6.stumpHead);
			pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar9,mats,pMVar10);
			this.stumpHead = pUVar9;
			func_0x026009b8(&this.stumpHead,pUVar9);
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"StumpBody");
			if (pUVar7 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar7,this.layer);
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar7);
			if (pUVar18 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar18,this.headBone,false);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (pUVar8 == null) goto LAB_02c35d4c;
			pMVar10 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pWVar6.stumpBody);
			pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar9,mats,pMVar10);
			this.stumpBody = pUVar9;
			func_0x026009b8(&this.stumpBody,pUVar9);
		}
		pWVar5 = this;
		pWVar6 = Wardraft_Combat_Gore_GoreHeadAsset.Get(pWVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			return;
		}
		pUVar17 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar10 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar1) {
			return;
		}
		this._Shown_k__BackingField = 0;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,0,pMVar10);
		iVar3 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(0,iVar3);
		this.drawSide = iVar3;
		this._ShotOff_k__BackingField = false;
		this._ShownVisual_k__BackingField = 0;
		this.lastHeadVisual = 0;
		iVar3 = this.drawSide;
		if (iVar3 == 0) {
			bVar1 = false;
		}
		else {
			if (pWVar6 == null) goto LAB_02c36a68;
			if (iVar3 - 3U < 2) {
				ppUVar12 = &pWVar6.halfFront;
		LAB_02c36504:
				pUVar11 = *ppUVar12;
			}
			else {
				if (iVar3 == 1) {
					ppUVar12 = &pWVar6.halfLeft;
					goto LAB_02c36504;
				}
				if (iVar3 == 2) {
					ppUVar12 = &pWVar6.halfRight;
					goto LAB_02c36504;
				}
				pUVar11 = 0x0;
			}
			bVar1 = pUVar11 != 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(0);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(0);
		if (bVar1) {
			method_00 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_00);
			if (bVar2) goto LAB_02c36574;
			pMVar10 = extraout_x1;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_01;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_03;
				}
				iVar3 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_05;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar3 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (!obliterated) {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar10);
				goto LAB_02c366dc;
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,pWVar6,0,bVar1,decap,obliterated,in_x6);
			pMVar10 = extraout_x1_00;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar10);
			if (!obliterated) goto LAB_02c366dc;
		}
		pUVar17 = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (!bVar1) {
		LAB_02c366dc:
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
			if (pSVar13 != null) {
				(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,this,0,pSVar13.method);
			}
			return;
		}
		if ((this.looseBody != null) && (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 != null)) {
			UnityEngine_GameObject.SetActive(pUVar7,false);
			this.dropping = false;
			this.flying = false;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				goto LAB_02c366dc;
			}
		}
		LAB_02c36a68:
		ThrowNullReferenceException();
	}

	private void Build()
	{
		bool bVar1;
		bool decap;
		bool obliterated;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar4;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Material_array *mats;
		UnityEngine_MeshFilter_o *pUVar7;
		UnityEngine_MeshRenderer_o *pUVar8;
		Wardraft_Combat_Gore_GoreHeadView_c *method_00;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar9;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar10;
		System_Action_GoreHeadView__ulong__o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Transform_o **ppUVar15;
		UnityEngine_MeshFilter_o **ppUVar16;
		UnityEngine_Mesh_o **ppUVar17;
		UnityEngine_Mesh_array **ppUVar11;

		pWVar4 = this;
		pWVar5 = Wardraft_Combat_Gore_GoreHeadAsset.Get(pWVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return;
		}
		pUVar13 = this.headBone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar1) {
			return;
		}
		pUVar14 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar1) {
			return;
		}
		ppUVar15 = &this.headRoot;
		pUVar13 = *ppUVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar1) {
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"GoreHead");
			if (pUVar6 == null) {
		LAB_02c35d4c:
				ThrowNullReferenceException();
			}
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
			*ppUVar15 = pUVar13;
			func_0x026009b8(ppUVar15,pUVar13);
			if (*ppUVar15 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(*ppUVar15,this.headBone,false);
			if ((this.headRoot == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.headRoot), pUVar6 == null)) goto LAB_02c35d4c;
			pMVar9 = 0x0;
			UnityEngine_GameObject.set_layer(pUVar6,this.layer);
			mats = Wardraft_Combat_Gore_GoreHeadView.Materials(this,pWVar5,pMVar9);
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"Pieces");
			if (pUVar6 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar6,this.layer);
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
			if (pUVar13 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar13,this.headRoot,false);
			pUVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			ppUVar16 = &this.piecesFilter;
			*ppUVar16 = pUVar7;
			func_0x026009b8(ppUVar16,pUVar7);
			pUVar14 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar14);
			if (pUVar14 == null) goto LAB_02c35d4c;
			UnityEngine_Object.set_name(pUVar14,"GoreHeadCombined");
			ppUVar17 = &this.combined;
			*ppUVar17 = pUVar14;
			func_0x026009b8(ppUVar17,pUVar14);
			if (*ppUVar17 == null) goto LAB_02c35d4c;
			UnityEngine_Mesh.MarkDynamic(*ppUVar17);
			if (*ppUVar16 == null) goto LAB_02c35d4c;
			pMVar9 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(*ppUVar16,*ppUVar17);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar8,mats,pMVar9);
			this.piecesRenderer = pUVar8;
			func_0x026009b8(&this.piecesRenderer,pUVar8);
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"StumpHead");
			if (pUVar6 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar6,this.layer);
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
			if (pUVar13 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar13,*ppUVar15,false);
			pUVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if ((pWVar5 == null) || (pUVar7 == null)) goto LAB_02c35d4c;
			pMVar9 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar7,pWVar5.stumpHead);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar8,mats,pMVar9);
			this.stumpHead = pUVar8;
			func_0x026009b8(&this.stumpHead,pUVar8);
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"StumpBody");
			if (pUVar6 == null) goto LAB_02c35d4c;
			UnityEngine_GameObject.set_layer(pUVar6,this.layer);
			pUVar13 = UnityEngine_GameObject.get_transform(pUVar6);
			if (pUVar13 == null) goto LAB_02c35d4c;
			UnityEngine_Transform.SetParent(pUVar13,this.headBone,false);
			pUVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (pUVar7 == null) goto LAB_02c35d4c;
			pMVar9 = 0x0;
			UnityEngine_MeshFilter.set_sharedMesh(pUVar7,pWVar5.stumpBody);
			pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			Wardraft_Combat_Gore_GoreHeadView.Setup(pUVar8,mats,pMVar9);
			this.stumpBody = pUVar8;
			func_0x026009b8(&this.stumpBody,pUVar8);
		}
		pWVar4 = this;
		pWVar5 = Wardraft_Combat_Gore_GoreHeadAsset.Get(pWVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return;
		}
		pUVar14 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar1) {
			return;
		}
		this._Shown_k__BackingField = 0;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,0,pMVar9);
		iVar3 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(0,iVar3);
		this.drawSide = iVar3;
		this._ShotOff_k__BackingField = false;
		this._ShownVisual_k__BackingField = 0;
		this.lastHeadVisual = 0;
		iVar3 = this.drawSide;
		if (iVar3 == 0) {
			bVar1 = false;
		}
		else {
			if (pWVar5 == null) goto LAB_02c36a68;
			if (iVar3 - 3U < 2) {
				ppUVar11 = &pWVar5.halfFront;
		LAB_02c36504:
				pUVar10 = *ppUVar11;
			}
			else {
				if (iVar3 == 1) {
					ppUVar11 = &pWVar5.halfLeft;
					goto LAB_02c36504;
				}
				if (iVar3 == 2) {
					ppUVar11 = &pWVar5.halfRight;
					goto LAB_02c36504;
				}
				pUVar10 = 0x0;
			}
			bVar1 = pUVar10 != 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(0);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(0);
		if (bVar1) {
			method_00 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_00);
			if (bVar2) goto LAB_02c36574;
			pMVar9 = extraout_x1;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_01;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_03;
				}
				iVar3 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_05;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar3 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (!obliterated) {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar9);
				goto LAB_02c366dc;
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,pWVar5,0,bVar1,decap,obliterated,in_x6);
			pMVar9 = extraout_x1_00;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar9);
			if (!obliterated) goto LAB_02c366dc;
		}
		pUVar14 = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (!bVar1) {
		LAB_02c366dc:
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
			if (pSVar12 != null) {
				(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,this,0,pSVar12.method);
			}
			return;
		}
		if ((this.looseBody != null) && (pUVar6 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar6 != null)) {
			UnityEngine_GameObject.SetActive(pUVar6,false);
			this.dropping = false;
			this.flying = false;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				goto LAB_02c366dc;
			}
		}
		LAB_02c36a68:
		ThrowNullReferenceException();
	}

	private Material[] Materials(GoreHeadAsset a)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Material_array *pUVar3;
		UnityEngine_Material_array *pUVar4;
		long lVar5;
		System_String_o *pSVar6;
		UnityEngine_Material_o **ppUVar7;
		long lVar8;
		undefined8 uVar9;
		UnityEngine_Material_o **ppUVar10;
		ulong uVar11;
		System_Func_Material__Material__o *pSVar12;
		UnityEngine_Material_o **ppUVar13;
		UnityEngine_Material_o *pUVar14;
		ulong uVar15;
		UnityEngine_Object_o *pUVar16;

		if (this.body != null) {
			pUVar3 = UnityEngine_Renderer.get_sharedMaterials(this.body);
			pUVar4 = func_0x02600adc(UnityEngine_Material___TypeInfo,4);
			if (pUVar3 != null) {
				uVar15 = 0;
				ppUVar7 = pUVar3.m_Items;
				ppUVar13 = pUVar4.m_Items;
				do {
					uVar1 = (uint)pUVar3.Length;
					if ((long)uVar15 < (long)(int)uVar1) {
						ppUVar10 = ppUVar7;
						if (uVar1 <= uVar15) goto LAB_02c361e0;
					}
					else {
						ppUVar10 = &a.flesh;
						if (a == null) goto LAB_02c361e4;
					}
					if (pUVar4 == null) goto LAB_02c361e4;
					pUVar14 = *ppUVar10;
					if ((pUVar14 != null) && (lVar5 = func_0x02600b70(pUVar14,(((pUVar4.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02c361e8;
					if ((uint)pUVar4.Length <= uVar15) goto LAB_02c361e0;
					*ppUVar13 = pUVar14;
					func_0x026009b8(ppUVar13,pUVar14);
					uVar15 = uVar15 + 1;
					ppUVar7 = ppUVar7 + 1;
					ppUVar13 = ppUVar13 + 1;
				} while (uVar15 != 3);
				if (0 < (int)pUVar3.Length) {
					uVar15 = 0;
					uVar11 = pUVar3.Length & 0xffffffff;
					do {
						if (uVar11 <= uVar15) goto LAB_02c361e0;
						pUVar16 = pUVar3[uVar15];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar2 = UnityEngine_Object.op_Equality(pUVar16,null);
						if (!bVar2) {
							if (((pUVar16 == null) || (pSVar6 = UnityEngine_Object.get_name(pUVar16), pSVar6 == null)) || (pSVar6 = System_String.ToLowerInvariant(pSVar6), pSVar6 == null)) goto LAB_02c361e4;
							method = 0x0;
							bVar2 = System_String.Contains(pSVar6,"balaclava");
							if (bVar2) {
								lVar5 = func_0x02600b70(pUVar16,(((pUVar4.obj).klass)._1).element_class);
								if (lVar5 == 0) goto LAB_02c361e8;
								if ((uint)pUVar4.Length < 3) goto LAB_02c361e0;
								pUVar4[2] = pUVar16;
								ppUVar7 = pUVar4.m_Items + 2;
							}
							else {
								method = 0x0;
								bVar2 = System_String.Contains(pSVar6,"jacket");
								if (bVar2) {
									lVar5 = func_0x02600b70(pUVar16,(((pUVar4.obj).klass)._1).element_class);
									if (lVar5 == 0) goto LAB_02c361e8;
									ppUVar7 = pUVar4.m_Items + 1;
									if ((uint)pUVar4.Length < 2) goto LAB_02c361e0;
								}
								else {
									method = 0x0;
									bVar2 = System_String.Contains(pSVar6,"body");
									if (!bVar2) {
										method = 0x0;
										bVar2 = System_String.Contains(pSVar6,"skin");
										if (!bVar2) goto LAB_02c36010;
									}
									lVar5 = func_0x02600b70(pUVar16,(((pUVar4.obj).klass)._1).element_class);
									if (lVar5 == 0) goto LAB_02c361e8;
									ppUVar7 = pUVar4.m_Items;
									if ((int)pUVar4.Length == 0) goto LAB_02c361e0;
								}
								*ppUVar7 = pUVar16;
							}
							func_0x026009b8(ppUVar7,pUVar16);
						}
		LAB_02c36010:
						uVar1 = (uint)pUVar3.Length;
						uVar11 = (ulong)uVar1;
						uVar15 = uVar15 + 1;
					} while ((long)uVar15 < (long)(int)uVar1);
				}
				if (a != null) {
					pUVar14 = a.flesh;
					if ((pUVar14 != null) && (lVar5 = func_0x02600b70(pUVar14,(((pUVar4.obj).klass)._1).element_class), lVar5 == 0))
					{
		LAB_02c361e8:
						uVar9 = func_0x02600cac();
						FUN_02600b5c(uVar9,0);
					}
					if (3 < (uint)pUVar4.Length) {
						pUVar4[3] = pUVar14;
						func_0x026009b8(pUVar4.m_Items + 3,pUVar14);
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Combat_Gore_GoreHeadView.MaterialFallback != null) {
							ppUVar7 = pUVar4.m_Items;
							lVar5 = -2;
							while( true ) {
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((ulong)(uint)pUVar4.Length <= lVar5 + 2U) goto LAB_02c361e0;
								pSVar12 = Wardraft_Combat_Gore_GoreHeadView.MaterialFallback;
								if (pSVar12 == null) goto LAB_02c361e4;
								pUVar16 =  (*(code *)pSVar12.invoke_impl) (pSVar12.method_code,*ppUVar7,pSVar12.method);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								method = 0x0;
								bVar2 = UnityEngine_Object.op_Inequality(pUVar16,null);
								if (bVar2) {
									if ((pUVar16 != null) && (lVar8 = func_0x02600b70(pUVar16,(((pUVar4.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c361e8;
									if ((ulong)(uint)pUVar4.Length <= lVar5 + 2U) goto LAB_02c361e0;
									*ppUVar7 = pUVar16;
									func_0x026009b8(ppUVar7,pUVar16);
								}
								if (lVar5 == 0) break;
								lVar5 = lVar5 + 1;
								ppUVar7 = ppUVar7 + 1;
							}
						}
						lVar5 = -3;
						ppUVar7 = pUVar4.m_Items;
						while (lVar5 + 3U < (ulong)(uint)pUVar4.Length) {
							pUVar14 = *ppUVar7;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar14 = Wardraft_Combat_Gore_GoreHeadView.TwoSided(pUVar14,lVar5 != -2,method);
							if ((pUVar14 != null) && (lVar8 = func_0x02600b70(pUVar14,(((pUVar4.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c361e8;
							if ((ulong)(uint)pUVar4.Length <= lVar5 + 3U) break;
							*ppUVar7 = pUVar14;
							func_0x026009b8(ppUVar7,pUVar14);
							bVar2 = lVar5 == -1;
							lVar5 = lVar5 + 1;
							ppUVar7 = ppUVar7 + 1;
							if (bVar2) {
								return pUVar4;
							}
						}
					}
		LAB_02c361e0:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_02c361e4:
		ThrowNullReferenceException();
	}

	public Color get_MaskTint()
	{
		Il2CppObject *x;
		bool bVar1;
		uint uVar2;
		System_Collections_Generic_List_Material__o *__this_00;
		System_String_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Color_array *pUVar3;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Object_o *x_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o UVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		x_00 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		fVar4 = 0.0;
		if (bVar1) {
		LAB_02c370c4:
			fVar5 = 0.0;
			fVar6 = 0.0;
			fVar7 = 0.0;
			goto LAB_02c370d0;
		}
		__this_02 = this.body;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (__this_02 == null) {
		LAB_02c3712c:
			ThrowNullReferenceException();
		}
		UnityEngine_Renderer.GetSharedMaterials(__this_02,Wardraft_Combat_Gore_GoreHeadView.matScratch);
		__this_00 = Wardraft_Combat_Gore_GoreHeadView.matScratch;
		if (__this_00 == null) goto LAB_02c3712c;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,__this_00, Method_System_Collections_Generic_List<Material>_GetEnumerator__);
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		do {
			do {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<Material>_MoveNext__);
				x = SStack_70._current;
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<Material>_Dispose__);
					goto LAB_02c370c4;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
			} while (bVar1);
			__this_01 = UnityEngine_Object.get_name(x);
			bVar1 = System_String.StartsWith(__this_01,"M_Player_Balaclava",4);
		} while (!bVar1);
		if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = Wardraft_Cosmetics_PlayerColors.IndexOfMaterial(x);
		if ((int)uVar2 < 1) {
		LAB_02c370fc:
			fVar4 = 0.0;
			fVar5 = 0.0;
			fVar6 = 0.0;
			fVar7 = 0.0;
		}
		else {
			if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 = Wardraft_Cosmetics_PlayerColors.FabricTone;
			if ((int)pUVar3.Length <= (int)uVar2) goto LAB_02c370fc;
			if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pUVar3 = Wardraft_Cosmetics_PlayerColors.FabricTone;
			}
			fVar4 = pUVar3[uVar2].r;
			fVar5 = pUVar3[uVar2].g;
			fVar6 = pUVar3[uVar2].b;
			fVar7 = pUVar3[uVar2].a;
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<Material>_Dispose__);
		LAB_02c370d0:
		UVar8.g = fVar5;
		UVar8.r = fVar4;
		UVar8.a = fVar7;
		UVar8.b = fVar6;
		return UVar8;
	}

	private void ApplyMaskTint()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_MeshRenderer_o **ppUVar3;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		UnityEngine_Object_o *x;
		int iVar5;
		UnityEngine_Color_o value;

		ppUVar4 = &this.tintBlock;
		if (*ppUVar4 == null) {
			pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
			*ppUVar4 = pUVar2;
			func_0x026009b8(ppUVar4,pUVar2);
			method = extraout_x1_00;
		}
		value = Wardraft_Combat_Gore_GoreHeadView.get_MaskTint(this,method);
		iVar5 = 0;
		do {
			ppUVar3 = &this.piecesRenderer;
			if ((iVar5 != 0) && (ppUVar3 = &this.stumpBody, iVar5 == 1)) {
				ppUVar3 = &this.stumpHead;
			}
			x = *ppUVar3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (x == null) {
		LAB_02c3738c:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.GetPropertyBlock(x,*ppUVar4);
				pUVar2 = *ppUVar4;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar2 == null) goto LAB_02c3738c;
				UnityEngine_MaterialPropertyBlock.SetColor(pUVar2,Wardraft_Combat_Gore_GoreHeadView.FabricTintId, value);
				UnityEngine_Renderer.SetPropertyBlock(x,*ppUVar4);
			}
			iVar5 = iVar5 + 1;
			if (iVar5 == 3) {
				return;
			}
		} while( true );
	}

	public static Material TwoSidedFor(Material src)
	{
		bool bVar1;
		System_Action_Material__o **ppSVar2;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar6;
		System_Action_Material__o *value;
		Wardraft_Combat_Gore_GoreHeadView___c_o *object;
		UnityEngine_Object_o *apUStack_48 [2];

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		apUStack_48[0] = 0x0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		if (pWVar6.unloadHooked == false) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			}
			pWVar6.unloadHooked = true;
			if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			value = Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
			if (value == null) {
				if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Combat_Gore_GoreHeadView_<>c.__9;
				value = func_0x02600c80(System_Action<Material>_TypeInfo);
				System_Action<object>.ctor(value,object, (longlong)Method_Wardraft_Combat_Gore_GoreHeadView_<>c_<TwoSided>b__55_0__, 0x0);
				ppSVar2 = &Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
				*ppSVar2 = value;
				func_0x026009b8(ppSVar2,value);
			}
			if ((Wardraft_Cosmetics_PlayerColorMaterials_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Cosmetics_PlayerColorMaterials.add_Unloading(value);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(src,null);
		if (bVar1) {
			return src;
		}
		if (src != null) {
			bVar1 = UnityEngine_Material.HasProperty(src,"_Cull");
			if (!bVar1) {
				return src;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
			if (pSVar3 != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, src,(Il2CppObject **)apUStack_48,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
				pUVar4 = apUStack_48[0];
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						return apUStack_48[0];
					}
				}
				pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar4,src);
				pSVar5 = UnityEngine_Object.get_name(src);
				pSVar5 = System_String.Concat(pSVar5," (gore, two-sided)");
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,pSVar5);
					apUStack_48[0] = pUVar4;
					UnityEngine_Material.SetFloat(pUVar4,"_Cull",0.0);
					if (apUStack_48[0] != null) {
						bVar1 = UnityEngine_Material.HasProperty(apUStack_48[0],"_BackInside");
						if (bVar1) {
							if (apUStack_48[0] == null) goto LAB_02c36e6c;
							UnityEngine_Material.SetFloat(apUStack_48[0],"_BackInside",1.0);
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
						if (pSVar3 != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3, src,apUStack_48[0],  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
							return apUStack_48[0];
						}
					}
				}
			}
		}
		LAB_02c36e6c:
		ThrowNullReferenceException();
	}

	private static Material TwoSided(Material src)
	{
		bool bVar1;
		System_Action_Material__o **ppSVar2;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar6;
		System_Action_Material__o *value;
		Wardraft_Combat_Gore_GoreHeadView___c_o *object;
		UnityEngine_Object_o *apUStack_48 [2];

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		apUStack_48[0] = 0x0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		if (pWVar6.unloadHooked == false) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			}
			pWVar6.unloadHooked = true;
			if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			value = Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
			if (value == null) {
				if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Combat_Gore_GoreHeadView_<>c.__9;
				value = func_0x02600c80(System_Action<Material>_TypeInfo);
				System_Action<object>.ctor(value,object, (longlong)Method_Wardraft_Combat_Gore_GoreHeadView_<>c_<TwoSided>b__55_0__, 0x0);
				ppSVar2 = &Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
				*ppSVar2 = value;
				func_0x026009b8(ppSVar2,value);
			}
			if ((Wardraft_Cosmetics_PlayerColorMaterials_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Cosmetics_PlayerColorMaterials.add_Unloading(value);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(src,null);
		if (bVar1) {
			return src;
		}
		if (src != null) {
			bVar1 = UnityEngine_Material.HasProperty(src,"_Cull");
			if (!bVar1) {
				return src;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
			if (pSVar3 != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, src,(Il2CppObject **)apUStack_48,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
				pUVar4 = apUStack_48[0];
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						return apUStack_48[0];
					}
				}
				pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar4,src);
				pSVar5 = UnityEngine_Object.get_name(src);
				pSVar5 = System_String.Concat(pSVar5," (gore, two-sided)");
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,pSVar5);
					apUStack_48[0] = pUVar4;
					UnityEngine_Material.SetFloat(pUVar4,"_Cull",0.0);
					if (apUStack_48[0] != null) {
						bVar1 = UnityEngine_Material.HasProperty(apUStack_48[0],"_BackInside");
						if (bVar1) {
							if (apUStack_48[0] == null) goto LAB_02c36e6c;
							UnityEngine_Material.SetFloat(apUStack_48[0],"_BackInside",1.0);
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
						if (pSVar3 != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3, src,apUStack_48[0],  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
							return apUStack_48[0];
						}
					}
				}
			}
		}
		LAB_02c36e6c:
		ThrowNullReferenceException();
	}

	private static Material TwoSided(Material src, bool inside)
	{
		bool bVar1;
		System_Action_Material__o **ppSVar2;
		System_Collections_Generic_Dictionary_Material__Material__o *pSVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar6;
		System_Action_Material__o *value;
		Wardraft_Combat_Gore_GoreHeadView___c_o *object;
		float value_00;
		UnityEngine_Object_o *pUStack_48;

		pUStack_48 = 0x0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		if (pWVar6.unloadHooked == false) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			}
			pWVar6.unloadHooked = true;
			if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			value = Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
			if (value == null) {
				if ((Wardraft_Combat_Gore_GoreHeadView_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Combat_Gore_GoreHeadView_<>c.__9;
				value = func_0x02600c80(System_Action<Material>_TypeInfo);
				System_Action<object>.ctor(value,object, (longlong)Method_Wardraft_Combat_Gore_GoreHeadView_<>c_<TwoSided>b__55_0__, 0x0);
				ppSVar2 = &Wardraft_Combat_Gore_GoreHeadView_<>c.__9__55_0;
				*ppSVar2 = value;
				func_0x026009b8(ppSVar2,value);
			}
			if ((Wardraft_Cosmetics_PlayerColorMaterials_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Cosmetics_PlayerColorMaterials.add_Unloading(value);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(src,null);
		if (bVar1) {
			return src;
		}
		if (src != null) {
			bVar1 = UnityEngine_Material.HasProperty(src,"_Cull");
			if (!bVar1) {
				return src;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
			if (pSVar3 != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, src,(Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<Material,_Material>_TryGetValue__);
				pUVar4 = pUStack_48;
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						return pUStack_48;
					}
				}
				pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar4,src);
				pSVar5 = UnityEngine_Object.get_name(src);
				pSVar5 = System_String.Concat(pSVar5," (gore, two-sided)");
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,pSVar5);
					pUStack_48 = pUVar4;
					UnityEngine_Material.SetFloat(pUVar4,"_Cull",0.0);
					if (pUStack_48 != null) {
						bVar1 = UnityEngine_Material.HasProperty(pUStack_48,"_BackInside");
						if (bVar1) {
							if (pUStack_48 == null) goto LAB_02c36e6c;
							value_00 = 1.0;
							if (!inside) {
								value_00 = 0.0;
							}
							UnityEngine_Material.SetFloat(pUStack_48,"_BackInside",value_00);
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Combat_Gore_GoreHeadView.twoSided;
						if (pSVar3 != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3, src,pUStack_48,  Method_System_Collections_Generic_Dictionary<Material,_Material>_set_Item__);
							return pUStack_48;
						}
					}
				}
			}
		}
		LAB_02c36e6c:
		ThrowNullReferenceException();
	}

	private bool MaterialsChanged()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *y;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Material__o *pSVar2;
		UnityEngine_Renderer_o *__this_00;
		System_Delegate_o **ppSVar3;
		int iVar4;

		__this_00 = this.body;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		if (__this_00 == null) goto LAB_02c37644;
		UnityEngine_Renderer.GetSharedMaterials(__this_00,Wardraft_Combat_Gore_GoreHeadView.matScratch);
		ppSVar3 = &this.lastFallback;
		bVar1 = System_Delegate.op_Equality(*ppSVar3, Wardraft_Combat_Gore_GoreHeadView. MaterialFallback);
		if (bVar1) {
			if (this.lastSrc == null) goto LAB_02c37644;
			iVar4 = this.lastSrc._size;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Combat_Gore_GoreHeadView.matScratch;
			if (pSVar2 == null) goto LAB_02c37644;
			if (iVar4 == pSVar2._size) {
				iVar4 = 0;
				do {
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 = Wardraft_Combat_Gore_GoreHeadView.matScratch;
					if (pSVar2 == null) goto LAB_02c37644;
					if (pSVar2._size <= iVar4) {
						return false;
					}
					if (this.lastSrc == null) goto LAB_02c37644;
					x =  System_Collections_Generic_List<object>.get_Item(this.lastSrc,iVar4,  Method_System_Collections_Generic_List<Material>_get_Item__);
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
					}
					pSVar2 = Wardraft_Combat_Gore_GoreHeadView.matScratch;
					if (pSVar2 == null) goto LAB_02c37644;
					y =  System_Collections_Generic_List<object>.get_Item(pSVar2,iVar4,  Method_System_Collections_Generic_List<Material>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(x,y);
					iVar4 = iVar4 + 1;
				} while (bVar1);
			}
		}
		pSVar2 = this.lastSrc;
		if (pSVar2 != null) {
			iVar4 = pSVar2._size;
			pSVar2._size = 0;
			pSVar2._version = pSVar2._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar2._items,0,iVar4);
				pSVar2 = this.lastSrc;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar2 != null) {
				System_Collections_Generic_List<object>.AddRange(pSVar2,  Wardraft_Combat_Gore_GoreHeadView.matScratch, Method_System_Collections_Generic_List<Material>_AddRange__);
				*ppSVar3 =  Wardraft_Combat_Gore_GoreHeadView.MaterialFallback;
				func_0x026009b8(ppSVar3);
				return true;
			}
		}
		LAB_02c37644:
		ThrowNullReferenceException();
	}

	private static MeshRenderer Setup(MeshRenderer r, Material[] mats)
	{
		if (r != null) {
			UnityEngine_Renderer.set_sharedMaterials(r,mats);
			UnityEngine_Renderer.set_shadowCastingMode(r,0);
			UnityEngine_Renderer.set_receiveShadows(r,false);
			UnityEngine_Renderer.set_lightProbeUsage(r,1);
			UnityEngine_Renderer.set_reflectionProbeUsage(r,0);
			UnityEngine_Renderer.set_allowOcclusionWhenDynamic(r,false);
			UnityEngine_Renderer.set_enabled(r,false);
			return r;
		}
		ThrowNullReferenceException();
	}

	private static GoreHeadView.Src Read(Mesh m)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_Mesh__GoreHeadView_Src__o *pSVar2;
		Wardraft_Combat_Gore_GoreHeadView_Src_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Combat_Gore_GoreHeadView_Src_o *pWStack_28;

		pWStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(m,null);
		pWVar3 = 0x0;
		if (!bVar1) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Combat_Gore_GoreHeadView.cache;
			if (pSVar2 == null) {
		LAB_02c37774:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar2, m,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<Mesh,_GoreHeadView_Src>_TryGetValue__);
			pWVar3 = pWStack_28;
			if (!bVar1) {
				method_00 = extraout_x1_00;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				pWStack_28 = Wardraft_Combat_Gore_GoreHeadView.ReadArrays(m,method_00);
				Wardraft_Combat_Gore_GoreHeadView.Pack(pWStack_28,method_01);
				pSVar2 = Wardraft_Combat_Gore_GoreHeadView.cache;
				if (pSVar2 == null) goto LAB_02c37774;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar2,m,pWStack_28,  Method_System_Collections_Generic_Dictionary<Mesh,_GoreHeadView_Src>_set_Item__);
				pWVar3 = pWStack_28;
			}
		}
		return pWVar3;
	}

	private static void Pack(GoreHeadView.Src s)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreHeadView_PackedVertex_array *pWVar4;
		Wardraft_Combat_Gore_GoreHeadView_PackedVertex_array **ppWVar5;
		undefined1 auVar6 [16];

		auVar6._8_8_ = method;
		auVar6._0_8_ = s;
		if ((s != null) && (s.v != null)) {
			pWVar4 =  func_0x02600adc(Wardraft_Combat_Gore_GoreHeadView_PackedVertex___TypeInfo, s.v.Length & 0xffffffff);
			ppWVar5 = &s.packed;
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
		ThrowNullReferenceException(auVar6._0_8_,auVar6._8_8_);
	}

	private static GoreHeadView.Src ReadArrays(Mesh m)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_Gore_GoreHeadView_Src_o *this;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Vector3_array **ppUVar6;
		UnityEngine_Vector2_array *pUVar7;
		System_Int32_array_array *pSVar8;
		System_Int32_array *pSVar9;
		UnityEngine_Vector2_array *pUVar10;
		System_String_o *pSVar11;
		System_Collections_Generic_List_Vector3__o *__this_00;
		UnityEngine_Vector4_array *pUVar12;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Vector3_o *pUVar14;
		UnityEngine_Vector3_array **ppUVar15;
		long lVar16;
		UnityEngine_Vector4_array **ppUVar17;
		UnityEngine_Vector2_array **ppUVar18;
		System_Int32_array_array **ppSVar19;
		ulong uVar20;
		long lVar21;
		UnityEngine_Vector3_array **ppUVar22;
		System_Int32_array **ppSVar23;
		float *pfVar24;
		float fVar25;
		double dVar26;
		float fVar27;
		double dVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		double dStack_a8;

		this =  func_0x02600c80(Wardraft_Combat_Gore_GoreHeadView_Src_TypeInfo,method);
		System_Object.ctor(this);
		if ((m == null) || (pUVar5 = UnityEngine_Mesh.get_vertices(m), this == null)) goto LAB_02c37fc8;
		ppUVar15 = &this.v;
		*ppUVar15 = pUVar5;
		func_0x026009b8(ppUVar15,pUVar5);
		pUVar5 = UnityEngine_Mesh.get_normals(m);
		ppUVar6 = &this.n;
		*ppUVar6 = pUVar5;
		func_0x026009b8();
		pUVar7 = UnityEngine_Mesh.get_uv(m);
		ppUVar18 = &this.uv;
		*ppUVar18 = pUVar7;
		func_0x026009b8(ppUVar18,pUVar7);
		pSVar8 = func_0x02600adc(int_____TypeInfo,4);
		ppSVar19 = &this.t;
		*ppSVar19 = pSVar8;
		func_0x026009b8(ppSVar19,pSVar8);
		uVar20 = 0;
		lVar16 = 0x20;
		do {
			pSVar8 = *ppSVar19;
			iVar4 = UnityEngine_Mesh.get_subMeshCount(m);
			if ((long)uVar20 < (long)iVar4) {
				pSVar9 = UnityEngine_Mesh.GetTriangles(m,(int)uVar20);
			}
			else {
				pSVar9 = func_0x02600adc(int___TypeInfo,0);
			}
			if (pSVar8 == null) goto LAB_02c37fc8;
			if ((uint)pSVar8.Length <= uVar20) goto LAB_02c37fcc;
			*(System_Int32_array **)((long)pSVar8.m_Items + lVar16 + -0x20) = pSVar9;
			func_0x026009b8();
			uVar20 = uVar20 + 1;
			lVar16 = lVar16 + 8;
		} while (uVar20 != 4);
		pUVar5 = *ppUVar15;
		if (*ppUVar6 == null) {
			if (pUVar5 == null) goto LAB_02c37fc8;
		LAB_02c379a0:
			pUVar5 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)pUVar5.Length);
			*ppUVar6 = pUVar5;
			func_0x026009b8();
		}
		else {
			if (pUVar5 == null) goto LAB_02c37fc8;
			if ((int)(*ppUVar6).Length != (int)pUVar5.Length) goto LAB_02c379a0;
		}
		pUVar5 = *ppUVar15;
		if (*ppUVar18 == null) {
			if (pUVar5 == null) goto LAB_02c37fc8;
		LAB_02c379e8:
			pUVar7 =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)pUVar5.Length);
			*ppUVar18 = pUVar7;
			func_0x026009b8(ppUVar18,pUVar7);
		}
		else {
			if (pUVar5 == null) goto LAB_02c37fc8;
			if ((int)(*ppUVar18).Length != (int)pUVar5.Length) goto LAB_02c379e8;
		}
		pUVar7 = UnityEngine_Mesh.get_uv2(m);
		pUVar10 = UnityEngine_Mesh.get_uv3(m);
		if ((pUVar7 != null) && (pUVar10 != null))
		{
			if (*ppUVar15 == null) goto LAB_02c37fc8;
			iVar4 = (int)pUVar7.Length;
			if ((iVar4 == (int)(*ppUVar15).Length) && ((int)pUVar10.Length == iVar4)) {
				pSVar11 = UnityEngine_Object.get_name(m);
				if (pSVar11 == null) goto LAB_02c37fc8;
				bVar3 = System_String.StartsWith(pSVar11,"Gore_HF_");
				if (!bVar3) {
					if (*ppUVar15 != null) {
						pUVar5 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)(*ppUVar15).Length);
						ppUVar22 = &this.collapse;
						*ppUVar22 = pUVar5;
						func_0x026009b8(ppUVar22,pUVar5);
						if (this.v != null) {
							pSVar9 =  func_0x02600adc(int_.TypeInfo,(int)this.v.Length);
							ppSVar23 = &this.bits;
							*ppSVar23 = pSVar9;
							func_0x026009b8(ppSVar23,pSVar9);
							pUVar5 = this.v;
							if (pUVar5 != null) {
								lVar16 = 0;
								uVar20 = 0;
								pfVar24 = &pUVar10[0].y;
								do {
									if ((long)(int)pUVar5.Length <= (long)uVar20) goto LAB_02c37a78;
									if (((uint)pUVar7.Length <= uVar20) || ((uint)pUVar10.Length <= uVar20)) goto LAB_02c37fcc;
									pUVar5 = *ppUVar22;
									if (pUVar5 == null) break;
									if ((uint)pUVar5.Length <= uVar20) goto LAB_02c37fcc;
									fVar29 = ((pfVar24 + -1)).x;
									*((long)&pUVar5[0].x + lVar16) = pUVar7[uVar20];
									*(float *)((long)&pUVar5[0].z + lVar16) = fVar29;
									if ((uint)pUVar10.Length <= uVar20) goto LAB_02c37fcc;
									pSVar9 = *ppSVar23;
									fVar29 = *pfVar24;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar28 = (double)fVar29;
									dVar26 = (double)func_0x05699b50(dVar28,&dStack_a8);
									if (0.0 <= fVar29) {
										if (dVar26 == 0.5) {
											dVar26 = dStack_a8 + 1.0;
											goto LAB_02c37f38;
										}
										dVar28 = (double)(long)(dVar28 + 0.5);
									}
									else if (dVar26 == -0.5) {
										dVar26 = dStack_a8 + -1.0;
		LAB_02c37f38:
										dVar28 = dStack_a8;
										if (((long)dStack_a8 & 1U) != 0) {
											dVar28 = dVar26;
										}
									}
									else {
										dVar28 = (double)(long)(dVar28 + -0.5);
									}
									iVar4 = -0x80000000;
									if (dVar28 != INFINITY) {
										iVar4 = (int)dVar28;
									}
									if (pSVar9 == null) break;
									if ((uint)pSVar9.Length <= uVar20) goto LAB_02c37fcc;
									pSVar9[uVar20] = iVar4;
									pSVar9 = *ppSVar23;
									if (pSVar9 == null) break;
									if ((uint)pSVar9.Length <= uVar20) goto LAB_02c37fcc;
									if (pSVar9[uVar20] != 0) {
										this.hasLiner = true;
									}
									pUVar5 = *ppUVar15;
									uVar20 = uVar20 + 1;
									lVar16 = lVar16 + 0xc;
									pfVar24 = pfVar24 + 2;
								} while (pUVar5 != null);
							}
						}
					}
					goto LAB_02c37fc8;
				}
			}
		}
		LAB_02c37a78:
		pSVar11 = UnityEngine_Object.get_name(m);
		if (pSVar11 == null) goto LAB_02c37fc8;
		bVar3 = System_String.StartsWith(pSVar11,"Gore_HF_");
		if (bVar3) {
			pUVar5 = *ppUVar15;
			if (pUVar5 == null) goto LAB_02c37fc8;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_00,(int)pUVar5.Length, Method_System_Collections_Generic_List<Vector3>__ctor__);
			UnityEngine_Mesh.GetUVs(m,3,__this_00);
			if ((__this_00 == null) || (*ppUVar15 == null)) goto LAB_02c37fc8;
			if (__this_00._size == (int)(*ppUVar15).Length) {
				pUVar5 = System_Collections_Generic_List<Vector3>.ToArray(__this_00,  Method_System_Collections_Generic_List<Vector3>_ToArray__);
				this.rest = pUVar5;
				func_0x026009b8();
			}
		}
		pUVar12 = UnityEngine_Mesh.get_tangents(m);
		ppUVar17 = &this.tan;
		*ppUVar17 = pUVar12;
		func_0x026009b8(ppUVar17,pUVar12);
		pUVar5 = this.v;
		if (*ppUVar17 == null) {
			if (pUVar5 == null) goto LAB_02c37fc8;
		}
		else {
			if (pUVar5 == null) goto LAB_02c37fc8;
			if ((int)(*ppUVar17).Length == (int)pUVar5.Length) {
				return this;
			}
		}
		pUVar12 =  func_0x02600adc(UnityEngine_Vector4_.TypeInfo,(int)pUVar5.Length);
		*ppUVar17 = pUVar12;
		func_0x026009b8(ppUVar17,pUVar12);
		pUVar5 = *ppUVar15;
		if (pUVar5 != null) {
			lVar21 = 0;
			lVar16 = 0;
			uVar20 = 0;
			do {
				if ((long)(int)pUVar5.Length <= (long)uVar20) {
					return this;
				}
				pUVar5 = *ppUVar6;
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar20) {
		LAB_02c37fcc:
					ThrowIndexOutOfRangeException();
				}
				fVar30 = *(float *)((long)&pUVar5[0].x + lVar21);
				fVar29 = *(float *)((long)&pUVar5[0].y + lVar21);
				fVar31 = *(float *)((long)&pUVar5[0].z + lVar21);
				if (fVar30 * fVar30 + fVar29 * fVar29 + fVar31 * fVar31 <= 1e-08) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar29 = (pUVar13.upVector).y;
					fVar31 = (pUVar13.upVector).z;
					fVar30 = (pUVar13.upVector).x;
				}
				if (0.9 <= ABS(fVar29)) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar14 = &pUVar13.rightVector;
					pUVar1 = &pUVar13.rightVector;
					pUVar2 = &pUVar13.rightVector;
				}
				else {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar14 = &pUVar13.upVector;
					pUVar1 = &pUVar13.upVector;
					pUVar2 = &pUVar13.upVector;
				}
				fVar33 = pUVar2.z;
				fVar32 = pUVar1.y;
				fVar27 = pUVar14.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar25 = fVar29 * fVar33 - fVar31 * fVar32;
				fVar31 = fVar31 * fVar27 - fVar30 * fVar33;
				fVar29 = fVar30 * fVar32 - fVar29 * fVar27;
				fVar30 = SQRT(fVar29 * fVar29 + fVar25 * fVar25 + fVar31 * fVar31);
				if (fVar30 <= 1e-05) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar25 = (pUVar13.zeroVector).x;
					fVar31 = (pUVar13.zeroVector).y;
					fVar29 = (pUVar13.zeroVector).z;
				}
				else {
					fVar25 = fVar25 / fVar30;
					fVar31 = fVar31 / fVar30;
					fVar29 = fVar29 / fVar30;
				}
				pUVar12 = *ppUVar17;
				if (pUVar12 == null) break;
				if ((uint)pUVar12.Length <= uVar20) goto LAB_02c37fcc;
				*(float *)((long)&pUVar12[0].x + lVar16) = fVar25;
				*(float *)((long)&pUVar12[0].y + lVar16) = fVar31;
				*(float *)((long)&pUVar12[0].z + lVar16) = fVar29;
				*(undefined4 *)((long)&pUVar12[0].w + lVar16) = 0x3f800000;
				pUVar5 = *ppUVar15;
				uVar20 = uVar20 + 1;
				lVar16 = lVar16 + 0x10;
				lVar21 = lVar21 + 0xc;
			} while (pUVar5 != null);
		}
		LAB_02c37fc8:
		ThrowNullReferenceException();
	}

	private static void Grow<T>(ref T[] a, int need)
	{
		// compiled for GoreHeadView.Grow<int>
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		long lVar5;
		System_Int32_array *pSVar6;
		int iVar7;

		if (*(long *)(method + 0x38) == 0) {
			func_0x025e3510(method);
		}
		iVar4 = (int)(*a).Length;
		if (need <= iVar4) {
			return;
		}
		if (iVar4 < 0x401) {
			iVar4 = 0x400;
		}
		do {
			iVar7 = iVar4;
			iVar4 = iVar7 << 1;
		} while (iVar7 < need);
		lVar5 = *(long *)(*(long *)(method + 0x38) + 8);
		if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
			lVar5 = func_0x025e34b4();
		}
		pSVar6 = func_0x02600adc(lVar5,iVar7);
		*a = pSVar6;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)a >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)a >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static int CollectPieces(GoreHeadAsset a, ulong mask, List<Mesh> outList)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		int iVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar6;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		System_Collections_Generic_List_Mesh__o *method_00;
		UnityEngine_Mesh_array *pUVar8;
		UnityEngine_Mesh_array *pUVar10;
		long lVar11;
		UnityEngine_Object_o *pUVar12;
		long lVar13;
		ulong uVar14;
		ulong uVar15;
		long lVar16;
		UnityEngine_Mesh_array **ppUVar9;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = outList;
		if (outList == null) goto LAB_02c39358;
		uVar1 = outList._size;
		pMVar7 = (ulong)uVar1;
		outList._size = 0;
		outList._version = outList._version + 1;
		if (0 < (int)uVar1) {
			method_00 = 0x0;
			System_Array.Clear(outList._items,0,uVar1);
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_Gore_GoreHeadView.BlastSide(a,mask,pMVar7);
		if (iVar4 == 0) {
		LAB_02c387e0:
			pUVar8 = 0x0;
		}
		else {
			if (a == null) goto LAB_02c39358;
			if (iVar4 - 3U < 2) {
				ppUVar9 = &a.halfFront;
			}
			else if (iVar4 == 1) {
				ppUVar9 = &a.halfLeft;
			}
			else {
				if (iVar4 != 2) goto LAB_02c387e0;
				ppUVar9 = &a.halfRight;
			}
			pUVar8 = *ppUVar9;
			if (pUVar8 == null) goto LAB_02c387e0;
			if ((int)pUVar8.Length < 0x12) {
				pUVar8 = 0x0;
			}
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar2) {
			if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (!bVar2) goto LAB_02c39330;
			pUVar6 = a.collarSeal;
		LAB_02c38d5c:
			pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
			pUVar8 = outList._items;
			outList._version = outList._version + 1;
			if (pUVar8 == null) {
		LAB_02c39358:
				ThrowNullReferenceException();
			}
			uVar1 = outList._size;
			if (uVar1 < (uint)pUVar8.Length) {
				outList._size = uVar1 + 1;
				pUVar8[(int)uVar1] = pUVar6;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
		}
		else {
			pMVar7 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_00;
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.IsPopped(mask,pMVar7);
			if (bVar2) {
				if (a == null) goto LAB_02c39358;
				pUVar12 = a.popped;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar2) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar2) {
						pUVar6 = a.collarSeal;
						pUVar8 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar8 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar8.Length) {
							outList._size = uVar1 + 1;
							pUVar8[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar6 = a.popped;
					goto LAB_02c38d5c;
				}
			}
			else if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
				pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
				if (!bVar2) {
					pUVar6 = a.collarSeal;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			pUVar12 = a.innerPlug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.AnyRegion(mask);
				if ((pUVar8 != null) || (bVar2)) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (!bVar2) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			lVar16 = 0;
			uVar14 = 0;
			lVar13 = 0x20;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar14);
				if (pUVar8 == null) {
		LAB_02c38eb0:
					if (((0UL >> (uVar14 & 0x3f) & 1) != 0) && (bVar3 != 0)) {
						if (bVar3 == 1) {
							pUVar10 = a.sliced;
							if (pUVar10 == null) goto LAB_02c38f04;
		LAB_02c38ee4:
							uVar1 = (uint)pUVar10.Length;
							if ((long)(int)uVar1 <= (long)uVar14) goto LAB_02c38f04;
							if (uVar1 <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar10[uVar14];
						}
						else {
							pUVar10 = a.slicedGone;
							if (pUVar10 != null) goto LAB_02c38ee4;
		LAB_02c38f04:
							pUVar12 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar2) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 != null) {
								uVar1 = outList._size;
								if (uVar1 < (uint)pUVar10.Length) {
									outList._size = uVar1 + 1;
									ppUVar5 = pUVar10.m_Items + (int)uVar1;
									*ppUVar5 = pUVar12;
									goto LAB_02c38f78;
								}
								lVar11 = *(long *)(pMVar7 + 0x20);
		LAB_02c39200:
								System_Collections_Generic_List<object>.AddWithResize(outList, pUVar12, *(MethodInfo_3555838 **)(*(long *)(lVar11 + 0xc0) + 0x70));
								goto LAB_02c3920c;
							}
							goto LAB_02c39358;
						}
					}
					if (((pUVar8 == null) || (pUVar10 = a.halfIntact, pUVar10 == null)) || (uVar1 = (uint)pUVar10.Length, (long)(int)uVar1 <= (long)uVar14)) {
		LAB_02c38fe0:
						pUVar10 = a.intact;
					}
					else {
						if (uVar1 <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar10[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar2) goto LAB_02c38fe0;
						pUVar10 = a.halfIntact;
					}
					if (pUVar10 == null) goto LAB_02c39358;
					if ((uint)pUVar10.Length <= uVar14) {
		LAB_02c39354:
						ThrowIndexOutOfRangeException();
					}
					if (bVar3 == 0) {
		LAB_02c39058:
						pUVar6 = pUVar10[uVar14];
					}
					else {
						if (bVar3 != 1) {
							pUVar10 = a.gone;
							if (pUVar10 != null) {
								if ((uint)pUVar10.Length <= uVar14) goto LAB_02c39354;
								goto LAB_02c39058;
							}
							goto LAB_02c39358;
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar6 = Wardraft_Combat_Gore_GoreHeadView.DamagedPiece(a,(int)uVar14,(uint)(0L >> ((uVar14 & 0x1f) << 1)) & 3, method_00);
					}
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
					if (((bVar3 == 2) && (a.fringe != null)) && (0x143 < (int)a.fringe.Length)) {
						uVar15 = 0;
						do {
							if (uVar14 != uVar15) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar15);
								if (bVar3 != 2) {
									pUVar10 = a.fringe;
									if (pUVar10 == null) goto LAB_02c39358;
									if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
									pUVar12 = *(UnityEngine_Object_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
									pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
									if (bVar2) {
										pUVar10 = a.fringe;
										if (pUVar10 == null) goto LAB_02c39358;
										if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
										pUVar6 = *(UnityEngine_Mesh_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
										pUVar10 = outList._items;
										outList._version = outList._version + 1;
										if (pUVar10 == null) goto LAB_02c39358;
										uVar1 = outList._size;
										if (uVar1 < (uint)pUVar10.Length) {
											outList._size = uVar1 + 1;
											pUVar10[(int)uVar1] = pUVar6;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(outList, pUVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							uVar15 = uVar15 + 1;
						} while (uVar15 != 0x12);
					}
				}
				else {
					if ((uint)pUVar8.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar8[uVar14];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if ((!bVar2) || (iVar4 == 0 && bVar3 == 2)) goto LAB_02c38eb0;
					if ((uint)pUVar8.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar8[uVar14];
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if ((uint)pUVar10.Length <= uVar1) {
						lVar11 = *(long *)(pMVar7 + 0x20);
						goto LAB_02c39200;
					}
					outList._size = uVar1 + 1;
					ppUVar5 = pUVar10.m_Items + (int)uVar1;
					*ppUVar5 = pUVar12;
		LAB_02c38f78:
					func_0x026009b8(ppUVar5,pUVar12);
				}
		LAB_02c3920c:
				uVar14 = uVar14 + 1;
				lVar16 = lVar16 + 0x12;
				lVar13 = lVar13 + 0x90;
			} while (uVar14 != 0x12);
		}
		LAB_02c39330:
		return outList._size;
	}

	public static int CollectPieces(GoreHeadAsset a, ulong mask, int halfFace, List<Mesh> outList)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		byte bVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar6;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		System_Collections_Generic_List_Mesh__o *method_00;
		UnityEngine_Mesh_array **ppUVar8;
		UnityEngine_Mesh_array *pUVar9;
		UnityEngine_Mesh_array *pUVar10;
		long lVar11;
		UnityEngine_Object_o *pUVar12;
		long lVar13;
		ulong uVar14;
		ulong uVar15;
		long lVar16;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = outList;
		if (outList == null) goto LAB_02c39358;
		uVar1 = outList._size;
		pMVar7 = (ulong)uVar1;
		outList._size = 0;
		outList._version = outList._version + 1;
		if (0 < (int)uVar1) {
			method_00 = 0x0;
			System_Array.Clear(outList._items,0,uVar1);
		}
		if (halfFace - 1U < 3) {
			if (a == null) goto LAB_02c39358;
			if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
		LAB_02c38780:
				pUVar9 = *ppUVar8;
				if ((pUVar9 != null) && (0x11 < (int)pUVar9.Length)) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar12 = a.innerPlug;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSleeve;
					if ((pUVar10 == null) || (uVar1 = (uint)pUVar10.Length, (int)uVar1 <= halfFace)) {
		LAB_02c38c08:
						ppUVar5 = &a.faceNeckSleeve;
					}
					else {
						if (uVar1 <= (uint)halfFace) goto LAB_02c39354;
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar3) goto LAB_02c38c08;
						pUVar10 = a.faceSleeve;
						if (pUVar10 == null) goto LAB_02c39358;
						if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
						ppUVar5 = pUVar10.m_Items + (uint)halfFace;
					}
					pUVar12 = *ppUVar5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar12;
							func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSeal;
					if ((pUVar10 != null) && (uVar1 = (uint)pUVar10.Length, halfFace < (int)uVar1)) {
						if (uVar1 <= (uint)halfFace) {
		LAB_02c39354:
							ThrowIndexOutOfRangeException();
						}
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = a.faceSeal;
							if (pUVar10 == null) goto LAB_02c39358;
							if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
							pUVar6 = pUVar10[(uint)halfFace];
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar6;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar14 = 0;
					do {
						if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar9[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (bVar3) {
							if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar9[uVar14];
						}
						else {
							pUVar12 =  Wardraft_Combat_Gore_GoreHeadAsset.FaceIntactPiece(a,halfFace,(int)uVar14,method_00);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar12;
								func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList, pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar14 = uVar14 + 1;
					} while (uVar14 != 0x12);
					goto LAB_02c39330;
				}
			}
			else {
				if (halfFace == 2) {
					ppUVar8 = &a.halfRight;
					goto LAB_02c38780;
				}
				if (halfFace == 3) {
					ppUVar8 = &a.halfFront;
					goto LAB_02c38780;
				}
			}
			bVar3 = false;
		LAB_02c38798:
			if (halfFace - 3U < 2) {
				ppUVar8 = &a.halfFront;
			}
			else if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
			}
			else {
				if (halfFace != 2) goto LAB_02c387e0;
				ppUVar8 = &a.halfRight;
			}
			pUVar9 = *ppUVar8;
			if (pUVar9 == null) goto LAB_02c387e0;
			if ((int)pUVar9.Length < 0x12) {
				pUVar9 = 0x0;
			}
		}
		else {
			if (halfFace != 0) {
				bVar3 = false;
		joined_r0x02c38708:
				if (a == null) goto LAB_02c39358;
				goto LAB_02c38798;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			halfFace = Wardraft_Combat_Gore_GoreHeadView.BlastSide(a,mask,pMVar7);
			bVar3 = halfFace != 0;
			if (halfFace != 0) goto joined_r0x02c38708;
		LAB_02c387e0:
			pUVar9 = 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar2) {
			if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (!bVar3) goto LAB_02c39330;
			pUVar6 = a.collarSeal;
		LAB_02c38d5c:
			pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
			pUVar9 = outList._items;
			outList._version = outList._version + 1;
			if (pUVar9 == null) {
		LAB_02c39358:
				ThrowNullReferenceException();
			}
			uVar1 = outList._size;
			if (uVar1 < (uint)pUVar9.Length) {
				outList._size = uVar1 + 1;
				pUVar9[(int)uVar1] = pUVar6;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
		}
		else {
			pMVar7 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_00;
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.IsPopped(mask,pMVar7);
			if (bVar2) {
				if (a == null) goto LAB_02c39358;
				pUVar12 = a.popped;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar2) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar9 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar9 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar9.Length) {
							outList._size = uVar1 + 1;
							pUVar9[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar6 = a.popped;
					goto LAB_02c38d5c;
				}
			}
			else if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
				pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
				if (!bVar2) {
					pUVar6 = a.collarSeal;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			pUVar12 = a.innerPlug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.AnyRegion(mask);
				if ((pUVar9 != null) || (bVar2)) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (!bVar2) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			lVar16 = 0;
			uVar14 = 0;
			lVar13 = 0x20;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar14);
				if (pUVar9 == null) {
		LAB_02c38eb0:
					if (((0UL >> (uVar14 & 0x3f) & 1) != 0) && (bVar4 != 0)) {
						if (bVar4 == 1) {
							pUVar10 = a.sliced;
							if (pUVar10 == null) goto LAB_02c38f04;
		LAB_02c38ee4:
							uVar1 = (uint)pUVar10.Length;
							if ((long)(int)uVar1 <= (long)uVar14) goto LAB_02c38f04;
							if (uVar1 <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar10[uVar14];
						}
						else {
							pUVar10 = a.slicedGone;
							if (pUVar10 != null) goto LAB_02c38ee4;
		LAB_02c38f04:
							pUVar12 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar2) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 != null) {
								uVar1 = outList._size;
								if ((uint)pUVar10.Length <= uVar1) {
									lVar11 = *(long *)(pMVar7 + 0x20);
									goto LAB_02c39200;
								}
								outList._size = uVar1 + 1;
								ppUVar5 = pUVar10.m_Items + (int)uVar1;
								*ppUVar5 = pUVar12;
								goto LAB_02c38f78;
							}
							goto LAB_02c39358;
						}
					}
					if (((pUVar9 == null) || (pUVar10 = a.halfIntact, pUVar10 == null)) || (uVar1 = (uint)pUVar10.Length, (long)(int)uVar1 <= (long)uVar14)) {
		LAB_02c38fe0:
						pUVar10 = a.intact;
					}
					else {
						if (uVar1 <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar10[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar2) goto LAB_02c38fe0;
						pUVar10 = a.halfIntact;
					}
					if (pUVar10 == null) goto LAB_02c39358;
					if ((uint)pUVar10.Length <= uVar14) goto LAB_02c39354;
					if (bVar4 == 0) {
		LAB_02c39058:
						pUVar6 = pUVar10[uVar14];
					}
					else {
						if (bVar4 != 1) {
							pUVar10 = a.gone;
							if (pUVar10 != null) {
								if (uVar14 < (uint)pUVar10.Length) goto LAB_02c39058;
								goto LAB_02c39354;
							}
							goto LAB_02c39358;
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar6 = Wardraft_Combat_Gore_GoreHeadView.DamagedPiece(a,(int)uVar14,(uint)(0L >> ((uVar14 & 0x1f) << 1)) & 3, method_00);
					}
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
					if (((bVar4 == 2) && (a.fringe != null)) && (0x143 < (int)a.fringe.Length)) {
						uVar15 = 0;
						do {
							if (uVar14 != uVar15) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar15);
								if (bVar4 != 2) {
									pUVar10 = a.fringe;
									if (pUVar10 == null) goto LAB_02c39358;
									if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
									pUVar12 = *(UnityEngine_Object_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
									pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
									if (bVar2) {
										pUVar10 = a.fringe;
										if (pUVar10 == null) goto LAB_02c39358;
										if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
										pUVar6 = *(UnityEngine_Mesh_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
										pUVar10 = outList._items;
										outList._version = outList._version + 1;
										if (pUVar10 == null) goto LAB_02c39358;
										uVar1 = outList._size;
										if (uVar1 < (uint)pUVar10.Length) {
											outList._size = uVar1 + 1;
											pUVar10[(int)uVar1] = pUVar6;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(outList, pUVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							uVar15 = uVar15 + 1;
						} while (uVar15 != 0x12);
					}
				}
				else {
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if ((!bVar2) || (!bVar3 && bVar4 == 2)) goto LAB_02c38eb0;
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						ppUVar5 = pUVar10.m_Items + (int)uVar1;
						*ppUVar5 = pUVar12;
		LAB_02c38f78:
						func_0x026009b8(ppUVar5,pUVar12);
					}
					else {
						lVar11 = *(long *)(pMVar7 + 0x20);
		LAB_02c39200:
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(lVar11 + 0xc0) + 0x70));
					}
				}
				uVar14 = uVar14 + 1;
				lVar16 = lVar16 + 0x12;
				lVar13 = lVar13 + 0x90;
			} while (uVar14 != 0x12);
		}
		LAB_02c39330:
		return outList._size;
	}

	public static int CollectPieces(GoreHeadAsset a, ulong mask, int halfFace, List<Mesh> outList, ulong sliced)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		byte bVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar6;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		System_Collections_Generic_List_Mesh__o *method_00;
		UnityEngine_Mesh_array **ppUVar8;
		UnityEngine_Mesh_array *pUVar9;
		UnityEngine_Mesh_array *pUVar10;
		long lVar11;
		UnityEngine_Object_o *pUVar12;
		long lVar13;
		ulong uVar14;
		ulong uVar15;
		long lVar16;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = outList;
		if (outList == null) goto LAB_02c39358;
		uVar1 = outList._size;
		pMVar7 = (ulong)uVar1;
		outList._size = 0;
		outList._version = outList._version + 1;
		if (0 < (int)uVar1) {
			method_00 = 0x0;
			System_Array.Clear(outList._items,0,uVar1);
		}
		if (halfFace - 1U < 3) {
			if (a == null) goto LAB_02c39358;
			if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
		LAB_02c38780:
				pUVar9 = *ppUVar8;
				if ((pUVar9 != null) && (0x11 < (int)pUVar9.Length)) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar12 = a.innerPlug;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSleeve;
					if ((pUVar10 == null) || (uVar1 = (uint)pUVar10.Length, (int)uVar1 <= halfFace)) {
		LAB_02c38c08:
						ppUVar5 = &a.faceNeckSleeve;
					}
					else {
						if (uVar1 <= (uint)halfFace) goto LAB_02c39354;
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar3) goto LAB_02c38c08;
						pUVar10 = a.faceSleeve;
						if (pUVar10 == null) goto LAB_02c39358;
						if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
						ppUVar5 = pUVar10.m_Items + (uint)halfFace;
					}
					pUVar12 = *ppUVar5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar12;
							func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSeal;
					if ((pUVar10 != null) && (uVar1 = (uint)pUVar10.Length, halfFace < (int)uVar1)) {
						if (uVar1 <= (uint)halfFace) {
		LAB_02c39354:
							ThrowIndexOutOfRangeException();
						}
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = a.faceSeal;
							if (pUVar10 == null) goto LAB_02c39358;
							if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
							pUVar6 = pUVar10[(uint)halfFace];
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar6;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar14 = 0;
					do {
						if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar9[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (bVar3) {
							if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar9[uVar14];
						}
						else {
							pUVar12 =  Wardraft_Combat_Gore_GoreHeadAsset.FaceIntactPiece(a,halfFace,(int)uVar14,method_00);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar12;
								func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList, pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar14 = uVar14 + 1;
					} while (uVar14 != 0x12);
					goto LAB_02c39330;
				}
			}
			else {
				if (halfFace == 2) {
					ppUVar8 = &a.halfRight;
					goto LAB_02c38780;
				}
				if (halfFace == 3) {
					ppUVar8 = &a.halfFront;
					goto LAB_02c38780;
				}
			}
			bVar3 = false;
		LAB_02c38798:
			if (halfFace - 3U < 2) {
				ppUVar8 = &a.halfFront;
			}
			else if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
			}
			else {
				if (halfFace != 2) goto LAB_02c387e0;
				ppUVar8 = &a.halfRight;
			}
			pUVar9 = *ppUVar8;
			if (pUVar9 == null) goto LAB_02c387e0;
			if ((int)pUVar9.Length < 0x12) {
				pUVar9 = 0x0;
			}
		}
		else {
			if (halfFace != 0) {
				bVar3 = false;
		joined_r0x02c38708:
				if (a == null) goto LAB_02c39358;
				goto LAB_02c38798;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			halfFace = Wardraft_Combat_Gore_GoreHeadView.BlastSide(a,mask,pMVar7);
			bVar3 = halfFace != 0;
			if (halfFace != 0) goto joined_r0x02c38708;
		LAB_02c387e0:
			pUVar9 = 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar2) {
			if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (!bVar3) goto LAB_02c39330;
			pUVar6 = a.collarSeal;
		LAB_02c38d5c:
			pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
			pUVar9 = outList._items;
			outList._version = outList._version + 1;
			if (pUVar9 == null) {
		LAB_02c39358:
				ThrowNullReferenceException();
			}
			uVar1 = outList._size;
			if (uVar1 < (uint)pUVar9.Length) {
				outList._size = uVar1 + 1;
				pUVar9[(int)uVar1] = pUVar6;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
		}
		else {
			pMVar7 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_00;
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.IsPopped(mask,pMVar7);
			if (bVar2) {
				if (a == null) goto LAB_02c39358;
				pUVar12 = a.popped;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar2) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar9 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar9 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar9.Length) {
							outList._size = uVar1 + 1;
							pUVar9[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar6 = a.popped;
					goto LAB_02c38d5c;
				}
			}
			else if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
				pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
				if (!bVar2) {
					pUVar6 = a.collarSeal;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			pUVar12 = a.innerPlug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.AnyRegion(mask);
				if ((pUVar9 != null) || (bVar2)) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (!bVar2) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			lVar16 = 0;
			uVar14 = 0;
			lVar13 = 0x20;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar14);
				if (pUVar9 == null) {
		LAB_02c38eb0:
					if (((sliced >> (uVar14 & 0x3f) & 1) != 0) && (bVar4 != 0)) {
						if (bVar4 == 1) {
							pUVar10 = a.sliced;
							if (pUVar10 == null) goto LAB_02c38f04;
		LAB_02c38ee4:
							uVar1 = (uint)pUVar10.Length;
							if ((long)(int)uVar1 <= (long)uVar14) goto LAB_02c38f04;
							if (uVar1 <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar10[uVar14];
						}
						else {
							pUVar10 = a.slicedGone;
							if (pUVar10 != null) goto LAB_02c38ee4;
		LAB_02c38f04:
							pUVar12 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar2) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 != null) {
								uVar1 = outList._size;
								if ((uint)pUVar10.Length <= uVar1) {
									lVar11 = *(long *)(pMVar7 + 0x20);
									goto LAB_02c39200;
								}
								outList._size = uVar1 + 1;
								ppUVar5 = pUVar10.m_Items + (int)uVar1;
								*ppUVar5 = pUVar12;
								goto LAB_02c38f78;
							}
							goto LAB_02c39358;
						}
					}
					if (((pUVar9 == null) || (pUVar10 = a.halfIntact, pUVar10 == null)) || (uVar1 = (uint)pUVar10.Length, (long)(int)uVar1 <= (long)uVar14)) {
		LAB_02c38fe0:
						pUVar10 = a.intact;
					}
					else {
						if (uVar1 <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar10[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar2) goto LAB_02c38fe0;
						pUVar10 = a.halfIntact;
					}
					if (pUVar10 == null) goto LAB_02c39358;
					if ((uint)pUVar10.Length <= uVar14) goto LAB_02c39354;
					if (bVar4 == 0) {
		LAB_02c39058:
						pUVar6 = pUVar10[uVar14];
					}
					else {
						if (bVar4 != 1) {
							pUVar10 = a.gone;
							if (pUVar10 != null) {
								if (uVar14 < (uint)pUVar10.Length) goto LAB_02c39058;
								goto LAB_02c39354;
							}
							goto LAB_02c39358;
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar6 = Wardraft_Combat_Gore_GoreHeadView.DamagedPiece(a,(int)uVar14,(uint)(0L >> ((uVar14 & 0x1f) << 1)) & 3, method_00);
					}
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
					if (((bVar4 == 2) && (a.fringe != null)) && (0x143 < (int)a.fringe.Length)) {
						uVar15 = 0;
						do {
							if (uVar14 != uVar15) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar15);
								if (bVar4 != 2) {
									pUVar10 = a.fringe;
									if (pUVar10 == null) goto LAB_02c39358;
									if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
									pUVar12 = *(UnityEngine_Object_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
									pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
									if (bVar2) {
										pUVar10 = a.fringe;
										if (pUVar10 == null) goto LAB_02c39358;
										if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
										pUVar6 = *(UnityEngine_Mesh_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
										pUVar10 = outList._items;
										outList._version = outList._version + 1;
										if (pUVar10 == null) goto LAB_02c39358;
										uVar1 = outList._size;
										if (uVar1 < (uint)pUVar10.Length) {
											outList._size = uVar1 + 1;
											pUVar10[(int)uVar1] = pUVar6;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(outList, pUVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							uVar15 = uVar15 + 1;
						} while (uVar15 != 0x12);
					}
				}
				else {
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if ((!bVar2) || (!bVar3 && bVar4 == 2)) goto LAB_02c38eb0;
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						ppUVar5 = pUVar10.m_Items + (int)uVar1;
						*ppUVar5 = pUVar12;
		LAB_02c38f78:
						func_0x026009b8(ppUVar5,pUVar12);
					}
					else {
						lVar11 = *(long *)(pMVar7 + 0x20);
		LAB_02c39200:
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(lVar11 + 0xc0) + 0x70));
					}
				}
				uVar14 = uVar14 + 1;
				lVar16 = lVar16 + 0x12;
				lVar13 = lVar13 + 0x90;
			} while (uVar14 != 0x12);
		}
		LAB_02c39330:
		return outList._size;
	}

	private static Mesh DamagedPiece(GoreHeadAsset a, int r, int v)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_Mesh_array *pUVar4;
		UnityEngine_Mesh_o **ppUVar5;
		UnityEngine_Object_o *x;

		if (v < 1) {
			if (a == null) goto LAB_02c3944c;
		}
		else {
			if (a == null) goto LAB_02c3944c;
			pUVar4 = a.damagedAlt;
			if (pUVar4 != null) {
				uVar1 = (uint)pUVar4.Length;
				uVar2 = (v + r * 3) - 1;
				if ((int)uVar2 < (int)uVar1) {
					if (uVar1 <= uVar2) goto LAB_02c39450;
					x = pUVar4[(int)uVar2];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						pUVar4 = a.damagedAlt;
						if (pUVar4 == null) goto LAB_02c3944c;
						if ((uint)pUVar4.Length <= uVar2) goto LAB_02c39450;
						ppUVar5 = pUVar4.m_Items + (long)(int)uVar2 + -4;
						goto LAB_02c39438;
					}
				}
			}
		}
		pUVar4 = a.damaged;
		if (pUVar4 != null) {
			if ((uint)r < (uint)pUVar4.Length) {
				ppUVar5 = pUVar4.m_Items + (long)r + -4;
		LAB_02c39438:
				return ppUVar5[4];
			}
		LAB_02c39450:
			ThrowIndexOutOfRangeException();
		}
		LAB_02c3944c:
		ThrowNullReferenceException();
	}

	public static int BlastSide(GoreHeadAsset a, ulong mask)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		byte bVar5;
		ulong uVar6;
		UnityEngine_Mesh_array **ppUVar7;
		int iVar8;
		int iVar9;
		UnityEngine_Object_o *x;
		uint uVar10;
		UnityEngine_Mesh_array *pUVar11;
		int iVar12;
		uint uVar13;
		System_Int32_array *pSVar14;
		int iVar15;
		ulong uVar16;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(a,null);
		if (!bVar4) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_Gore_HeadGore.BlastFirst(mask);
			if (bVar4) {
				uVar13 = 0;
				iVar12 = 0;
				uVar10 = 0;
				do {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,uVar10);
					uVar2 = 1 << (ulong)(uVar10 & 0x1f);
					uVar10 = uVar10 + 1;
					if (bVar5 == 2) {
						iVar12 = iVar12 + 1;
					}
					else {
						uVar2 = 0;
					}
					uVar13 = uVar2 | uVar13;
				} while (uVar10 != 0x12);
				if (1 < iVar12) {
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar14 = Wardraft_Combat_Gore_GoreHeadView.BlastOrder;
					if (pSVar14 != null) {
						if ((int)pSVar14.Length < 1) {
							iVar9 = 0;
							iVar8 = 0;
						}
						else {
							iVar8 = 0;
							iVar9 = 0;
							uVar16 = 0;
							uVar6 = pSVar14.Length & 0xffffffff;
							do {
								if (uVar6 <= uVar16) {
		LAB_02c396d4:
									ThrowIndexOutOfRangeException();
								}
								if (a == null) goto LAB_02c396d8;
								iVar1 = pSVar14[uVar16];
								ppUVar7 = &a.halfFront;
								iVar15 = iVar8;
								iVar3 = iVar9;
								if ((((iVar1 - 3U < 2) || (ppUVar7 = &a.halfLeft, iVar1 == 1)) || (ppUVar7 = &a.halfRight, iVar1 == 2)) && ((pUVar11 = *ppUVar7, pUVar11 != 0x0 && (0x11 < (int)pUVar11.Length)))) {
									uVar6 = 0;
									iVar15 = 0;
									do {
										if ((uVar13 >> (ulong)((uint)uVar6 & 0x1f) & 1) != 0) {
											if ((uint)pUVar11.Length <= uVar6) goto LAB_02c396d4;
											x = pUVar11[uVar6];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(x,null);
											iVar15 = iVar15 + (uint)bVar4;
										}
										uVar6 = uVar6 + 1;
									} while (uVar6 != 0x12);
									iVar3 = iVar1;
									if (iVar15 <= iVar8) {
										iVar15 = iVar8;
										iVar3 = iVar9;
									}
								}
								iVar9 = iVar3;
								iVar8 = iVar15;
								uVar10 = (uint)pSVar14.Length;
								uVar6 = (ulong)uVar10;
								uVar16 = uVar16 + 1;
							} while ((long)uVar16 < (long)(int)uVar10);
						}
						if (iVar8 * 10 < iVar12 * 6) {
							return 0;
						}
						return iVar9;
					}
		LAB_02c396d8:
					ThrowNullReferenceException();
				}
			}
		}
		return 0;
	}

	public static int CollectPieces(GoreHeadAsset a, ulong mask, int halfFace, List<Mesh> outList, ulong sliced, ulong dmgVariants)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		byte bVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar6;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		System_Collections_Generic_List_Mesh__o *method_00;
		UnityEngine_Mesh_array **ppUVar8;
		UnityEngine_Mesh_array *pUVar9;
		UnityEngine_Mesh_array *pUVar10;
		long lVar11;
		UnityEngine_Object_o *pUVar12;
		long lVar13;
		ulong uVar14;
		ulong uVar15;
		long lVar16;

		method_00 = outList;
		if (outList == null) goto LAB_02c39358;
		uVar1 = outList._size;
		pMVar7 = (ulong)uVar1;
		outList._size = 0;
		outList._version = outList._version + 1;
		if (0 < (int)uVar1) {
			method_00 = 0x0;
			System_Array.Clear(outList._items,0,uVar1);
		}
		if (halfFace - 1U < 3) {
			if (a == null) goto LAB_02c39358;
			if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
		LAB_02c38780:
				pUVar9 = *ppUVar8;
				if ((pUVar9 != null) && (0x11 < (int)pUVar9.Length)) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar12 = a.innerPlug;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSleeve;
					if ((pUVar10 == null) || (uVar1 = (uint)pUVar10.Length, (int)uVar1 <= halfFace)) {
		LAB_02c38c08:
						ppUVar5 = &a.faceNeckSleeve;
					}
					else {
						if (uVar1 <= (uint)halfFace) goto LAB_02c39354;
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar3) goto LAB_02c38c08;
						pUVar10 = a.faceSleeve;
						if (pUVar10 == null) goto LAB_02c39358;
						if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
						ppUVar5 = pUVar10.m_Items + (uint)halfFace;
					}
					pUVar12 = *ppUVar5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar12;
							func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar10 = a.faceSeal;
					if ((pUVar10 != null) && (uVar1 = (uint)pUVar10.Length, halfFace < (int)uVar1)) {
						if (uVar1 <= (uint)halfFace) {
		LAB_02c39354:
							ThrowIndexOutOfRangeException();
						}
						pUVar12 = pUVar10[(uint)halfFace];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = a.faceSeal;
							if (pUVar10 == null) goto LAB_02c39358;
							if ((uint)pUVar10.Length <= (uint)halfFace) goto LAB_02c39354;
							pUVar6 = pUVar10[(uint)halfFace];
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar6;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar14 = 0;
					do {
						if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar9[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (bVar3) {
							if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar9[uVar14];
						}
						else {
							pUVar12 =  Wardraft_Combat_Gore_GoreHeadAsset.FaceIntactPiece(a,halfFace,(int)uVar14,method_00);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar3) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 == null) goto LAB_02c39358;
							uVar1 = outList._size;
							if (uVar1 < (uint)pUVar10.Length) {
								outList._size = uVar1 + 1;
								pUVar10[(int)uVar1] = pUVar12;
								func_0x026009b8(pUVar10.m_Items + (int)uVar1,pUVar12);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(outList, pUVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar14 = uVar14 + 1;
					} while (uVar14 != 0x12);
					goto LAB_02c39330;
				}
			}
			else {
				if (halfFace == 2) {
					ppUVar8 = &a.halfRight;
					goto LAB_02c38780;
				}
				if (halfFace == 3) {
					ppUVar8 = &a.halfFront;
					goto LAB_02c38780;
				}
			}
			bVar3 = false;
		LAB_02c38798:
			if (halfFace - 3U < 2) {
				ppUVar8 = &a.halfFront;
			}
			else if (halfFace == 1) {
				ppUVar8 = &a.halfLeft;
			}
			else {
				if (halfFace != 2) goto LAB_02c387e0;
				ppUVar8 = &a.halfRight;
			}
			pUVar9 = *ppUVar8;
			if (pUVar9 == null) goto LAB_02c387e0;
			if ((int)pUVar9.Length < 0x12) {
				pUVar9 = 0x0;
			}
		}
		else {
			if (halfFace != 0) {
				bVar3 = false;
		joined_r0x02c38708:
				if (a == null) goto LAB_02c39358;
				goto LAB_02c38798;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			halfFace = Wardraft_Combat_Gore_GoreHeadView.BlastSide(a,mask,pMVar7);
			bVar3 = halfFace != 0;
			if (halfFace != 0) goto joined_r0x02c38708;
		LAB_02c387e0:
			pUVar9 = 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar2) {
			if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (!bVar3) goto LAB_02c39330;
			pUVar6 = a.collarSeal;
		LAB_02c38d5c:
			pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
			pUVar9 = outList._items;
			outList._version = outList._version + 1;
			if (pUVar9 == null) {
		LAB_02c39358:
				ThrowNullReferenceException();
			}
			uVar1 = outList._size;
			if (uVar1 < (uint)pUVar9.Length) {
				outList._size = uVar1 + 1;
				pUVar9[(int)uVar1] = pUVar6;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
		}
		else {
			pMVar7 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_00;
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.IsPopped(mask,pMVar7);
			if (bVar2) {
				if (a == null) goto LAB_02c39358;
				pUVar12 = a.popped;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar2) {
					pUVar12 = a.collarSeal;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (bVar3) {
						pUVar6 = a.collarSeal;
						pUVar9 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar9 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar9.Length) {
							outList._size = uVar1 + 1;
							pUVar9[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
					pUVar6 = a.popped;
					goto LAB_02c38d5c;
				}
			}
			else if (a == null) goto LAB_02c39358;
			pUVar12 = a.collarSeal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
				pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
				if (!bVar2) {
					pUVar6 = a.collarSeal;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			pUVar12 = a.innerPlug;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.AnyRegion(mask);
				if ((pUVar9 != null) || (bVar2)) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if (!bVar2) {
						pUVar6 = a.innerPlug;
						pUVar10 = outList._items;
						outList._version = outList._version + 1;
						if (pUVar10 == null) goto LAB_02c39358;
						uVar1 = outList._size;
						if (uVar1 < (uint)pUVar10.Length) {
							outList._size = uVar1 + 1;
							pUVar10[(int)uVar1] = pUVar6;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			lVar16 = 0;
			uVar14 = 0;
			lVar13 = 0x20;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar14);
				if (pUVar9 == null) {
		LAB_02c38eb0:
					if (((sliced >> (uVar14 & 0x3f) & 1) != 0) && (bVar4 != 0)) {
						if (bVar4 == 1) {
							pUVar10 = a.sliced;
							if (pUVar10 == null) goto LAB_02c38f04;
		LAB_02c38ee4:
							uVar1 = (uint)pUVar10.Length;
							if ((long)(int)uVar1 <= (long)uVar14) goto LAB_02c38f04;
							if (uVar1 <= uVar14) goto LAB_02c39354;
							pUVar12 = pUVar10[uVar14];
						}
						else {
							pUVar10 = a.slicedGone;
							if (pUVar10 != null) goto LAB_02c38ee4;
		LAB_02c38f04:
							pUVar12 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
						if (bVar2) {
							pUVar10 = outList._items;
							outList._version = outList._version + 1;
							if (pUVar10 != null) {
								uVar1 = outList._size;
								if ((uint)pUVar10.Length <= uVar1) {
									lVar11 = *(long *)(pMVar7 + 0x20);
									goto LAB_02c39200;
								}
								outList._size = uVar1 + 1;
								ppUVar5 = pUVar10.m_Items + (int)uVar1;
								*ppUVar5 = pUVar12;
								goto LAB_02c38f78;
							}
							goto LAB_02c39358;
						}
					}
					if (((pUVar9 == null) || (pUVar10 = a.halfIntact, pUVar10 == null)) || (uVar1 = (uint)pUVar10.Length, (long)(int)uVar1 <= (long)uVar14)) {
		LAB_02c38fe0:
						pUVar10 = a.intact;
					}
					else {
						if (uVar1 <= uVar14) goto LAB_02c39354;
						pUVar12 = pUVar10[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (!bVar2) goto LAB_02c38fe0;
						pUVar10 = a.halfIntact;
					}
					if (pUVar10 == null) goto LAB_02c39358;
					if ((uint)pUVar10.Length <= uVar14) goto LAB_02c39354;
					if (bVar4 == 0) {
		LAB_02c39058:
						pUVar6 = pUVar10[uVar14];
					}
					else {
						if (bVar4 != 1) {
							pUVar10 = a.gone;
							if (pUVar10 != null) {
								if (uVar14 < (uint)pUVar10.Length) goto LAB_02c39058;
								goto LAB_02c39354;
							}
							goto LAB_02c39358;
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar6 = Wardraft_Combat_Gore_GoreHeadView.DamagedPiece(a,(int)uVar14,(uint)(dmgVariants >> ((uVar14 & 0x1f) << 1)) & 3, method_00);
					}
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						pUVar10[(int)uVar1] = pUVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
					}
					if (((bVar4 == 2) && (a.fringe != null)) && (0x143 < (int)a.fringe.Length)) {
						uVar15 = 0;
						do {
							if (uVar14 != uVar15) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(int)uVar15);
								if (bVar4 != 2) {
									pUVar10 = a.fringe;
									if (pUVar10 == null) goto LAB_02c39358;
									if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
									pUVar12 = *(UnityEngine_Object_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
									pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
									if (bVar2) {
										pUVar10 = a.fringe;
										if (pUVar10 == null) goto LAB_02c39358;
										if ((ulong)(uint)pUVar10.Length <= lVar16 + uVar15) goto LAB_02c39354;
										pUVar6 = *(UnityEngine_Mesh_o **) ((long)pUVar10.m_Items + uVar15 * 8 + lVar13 + -0x20);
										pUVar10 = outList._items;
										outList._version = outList._version + 1;
										if (pUVar10 == null) goto LAB_02c39358;
										uVar1 = outList._size;
										if (uVar1 < (uint)pUVar10.Length) {
											outList._size = uVar1 + 1;
											pUVar10[(int)uVar1] = pUVar6;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(outList, pUVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							uVar15 = uVar15 + 1;
						} while (uVar15 != 0x12);
					}
				}
				else {
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
					pMVar7 = Method_System_Collections_Generic_List<Mesh>_Add__;
					if ((!bVar2) || (!bVar3 && bVar4 == 2)) goto LAB_02c38eb0;
					if ((uint)pUVar9.Length <= uVar14) goto LAB_02c39354;
					pUVar12 = pUVar9[uVar14];
					pUVar10 = outList._items;
					outList._version = outList._version + 1;
					if (pUVar10 == null) goto LAB_02c39358;
					uVar1 = outList._size;
					if (uVar1 < (uint)pUVar10.Length) {
						outList._size = uVar1 + 1;
						ppUVar5 = pUVar10.m_Items + (int)uVar1;
						*ppUVar5 = pUVar12;
		LAB_02c38f78:
						func_0x026009b8(ppUVar5,pUVar12);
					}
					else {
						lVar11 = *(long *)(pMVar7 + 0x20);
		LAB_02c39200:
						System_Collections_Generic_List<object>.AddWithResize(outList,pUVar12, *(MethodInfo_3555838 **)(*(long *)(lVar11 + 0xc0) + 0x70));
					}
				}
				uVar14 = uVar14 + 1;
				lVar16 = lVar16 + 0x12;
				lVar13 = lVar13 + 0x90;
			} while (uVar14 != 0x12);
		}
		LAB_02c39330:
		return outList._size;
	}

	public static bool IsPopped(ulong mask)
	{
		uint uVar1;
		int r;
		bool bVar2;
		byte bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		ulong uVar4;
		System_Int32_array *pSVar5;
		ulong uVar6;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_Gore_HeadGore.CraniumGone & (mask ^ 0xffffffffffffffff)) == 0) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
			}
			bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
			if (!bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Combat_Gore_HeadGore.JawRegions;
				if (0 < (int)pSVar5.Length) {
					uVar6 = 0;
					uVar4 = pSVar5.Length & 0xffffffff;
					do {
						r = pSVar5[uVar6];
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,r);
						if (bVar3 != 2) break;
						uVar1 = (uint)pSVar5.Length;
						uVar4 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
					} while ((long)uVar6 < (long)(int)uVar1);
					return bVar3 != 2;
				}
			}
		}
		return false;
	}

	public static void WarmCache(GoreHeadAsset a)
	{
		uint uVar1;
		bool bVar2;
		long lVar3;
		UnityEngine_GameObject_o *this;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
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
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *pMVar4;
		ulong uVar5;
		ulong uVar6;
		UnityEngine_Mesh_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Mesh_array *pUVar9;
		int iVar10;
		ulong uVar11;
		ulonglong mask;
		long lVar12;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (bVar2) {
			return;
		}
		if ((a != null) && (pUVar9 = a.intact, pUVar9 != null)) {
			pMVar4 = extraout_x1_00;
			if (0 < (int)pUVar9.Length) {
				uVar11 = 0;
				uVar5 = pUVar9.Length & 0xffffffff;
				do {
					if (uVar5 <= uVar11) goto LAB_02c3a028;
					pUVar7 = pUVar9[uVar11];
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_01;
					}
					Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
					uVar1 = (uint)pUVar9.Length;
					uVar5 = (ulong)uVar1;
					uVar11 = uVar11 + 1;
					pMVar4 = extraout_x1_02;
				} while ((long)uVar11 < (long)(int)uVar1);
			}
			pUVar9 = a.damaged;
			if (pUVar9 != null) {
				if (0 < (int)pUVar9.Length) {
					uVar11 = 0;
					uVar5 = pUVar9.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar11) goto LAB_02c3a028;
						pUVar7 = pUVar9[uVar11];
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_03;
						}
						Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
						uVar1 = (uint)pUVar9.Length;
						uVar5 = (ulong)uVar1;
						uVar11 = uVar11 + 1;
						pMVar4 = extraout_x1_04;
					} while ((long)uVar11 < (long)(int)uVar1);
				}
				pUVar9 = a.damagedAlt;
				if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
					uVar11 = 0;
					uVar5 = pUVar9.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar11) goto LAB_02c3a028;
						pUVar8 = pUVar9[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
						pMVar4 = extraout_x1_05;
						if (bVar2) {
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_06;
							}
							Wardraft_Combat_Gore_GoreHeadView.Read(pUVar8,pMVar4);
							pMVar4 = extraout_x1_07;
						}
						uVar1 = (uint)pUVar9.Length;
						uVar5 = (ulong)uVar1;
						uVar11 = uVar11 + 1;
					} while ((long)uVar11 < (long)(int)uVar1);
				}
				pUVar9 = a.gone;
				if (pUVar9 != null) {
					if (0 < (int)pUVar9.Length) {
						uVar11 = 0;
						uVar5 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar11) goto LAB_02c3a028;
							pUVar7 = pUVar9[uVar11];
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_08;
							}
							Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
							uVar1 = (uint)pUVar9.Length;
							uVar5 = (ulong)uVar1;
							uVar11 = uVar11 + 1;
							pMVar4 = extraout_x1_09;
						} while ((long)uVar11 < (long)(int)uVar1);
					}
					pUVar9 = a.sliced;
					if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
						uVar11 = 0;
						uVar5 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar11) goto LAB_02c3a028;
							pUVar7 = pUVar9[uVar11];
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_10;
							}
							Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
							uVar1 = (uint)pUVar9.Length;
							uVar5 = (ulong)uVar1;
							uVar11 = uVar11 + 1;
							pMVar4 = extraout_x1_11;
						} while ((long)uVar11 < (long)(int)uVar1);
					}
					pUVar9 = a.slicedGone;
					if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
						uVar11 = 0;
						uVar5 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar11) goto LAB_02c3a028;
							pUVar7 = pUVar9[uVar11];
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_12;
							}
							Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
							uVar1 = (uint)pUVar9.Length;
							uVar5 = (ulong)uVar1;
							uVar11 = uVar11 + 1;
							pMVar4 = extraout_x1_13;
						} while ((long)uVar11 < (long)(int)uVar1);
					}
					pUVar9 = a.fringe;
					if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
						uVar11 = 0;
						uVar5 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar11) goto LAB_02c3a028;
							pUVar8 = pUVar9[uVar11];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
							pMVar4 = extraout_x1_14;
							if (bVar2) {
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_15;
								}
								Wardraft_Combat_Gore_GoreHeadView.Read(pUVar8,pMVar4);
								pMVar4 = extraout_x1_16;
							}
							uVar1 = (uint)pUVar9.Length;
							uVar5 = (ulong)uVar1;
							uVar11 = uVar11 + 1;
						} while ((long)uVar11 < (long)(int)uVar1);
					}
					pUVar7 = a.collarSeal;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_17;
					}
					Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
					Wardraft_Combat_Gore_GoreHeadView.Read(a.popped,method_00);
					Wardraft_Combat_Gore_GoreHeadView.Read(a.innerPlug,method_01);
					lVar3 = func_0x02600adc(UnityEngine_Mesh_____TypeInfo,6);
					if (lVar3 != 0) {
						if (*(int *)(lVar3 + 0x18) != 0) {
							*(undefined8 *)(lVar3 + 0x20) = a.halfLeft;
							func_0x026009b8((undefined8 *)(lVar3 + 0x20));
							if (1 < *(uint *)(lVar3 + 0x18)) {
								*(undefined8 *)(lVar3 + 0x28) = a.halfRight;
								func_0x026009b8((undefined8 *)(lVar3 + 0x28));
								if (2 < *(uint *)(lVar3 + 0x18)) {
									*(undefined8 *)(lVar3 + 0x30) = a.halfJaw;
									func_0x026009b8((undefined8 *)(lVar3 + 0x30));
									if (3 < *(uint *)(lVar3 + 0x18)) {
										*(undefined8 *)(lVar3 + 0x38) = a.halfIntact;
										func_0x026009b8((undefined8 *)(lVar3 + 0x38));
										if (4 < *(uint *)(lVar3 + 0x18)) {
											*(undefined8 *)(lVar3 + 0x40) = a.halfFront;
											func_0x026009b8((undefined8 *)(lVar3 + 0x40));
											if (5 < *(uint *)(lVar3 + 0x18)) {
												*(undefined8 *)(lVar3 + 0x48) = a.halfIntactLeft;
												func_0x026009b8((undefined8 *)(lVar3 + 0x48));
												pMVar4 = extraout_x1_18;
												if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
													uVar11 = 0;
													uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
													do {
														if (uVar5 <= uVar11) goto LAB_02c3a028;
														lVar12 = *(long *)(lVar3 + uVar11 * 8 + 0x20);
														if ((lVar12 != 0) && (0 < (int)*(ulong *)(lVar12 + 0x18))) {
															uVar5 = 0;
															uVar6 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
															do {
																if (uVar6 <= uVar5) goto LAB_02c3a028;
																pUVar8 = *(UnityEngine_Object_o **)(lVar12 + 0x20 + uVar5 * 8);
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
																pMVar4 = extraout_x1_19;
																if (bVar2) {
																	if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																		pMVar4 = extraout_x1_20;
																	}
																	Wardraft_Combat_Gore_GoreHeadView.Read(pUVar8,pMVar4);
																	pMVar4 = extraout_x1_21;
																}
																uVar6 = (ulong)*(uint *)(lVar12 + 0x18);
																uVar5 = uVar5 + 1;
															} while ((long)uVar5 < (long)(int)*(uint *)(lVar12 + 0x18));
															uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
														}
														uVar11 = uVar11 + 1;
													} while ((long)uVar11 < (long)(int)uVar5);
												}
												pUVar7 = a.faceNeckSleeve;
												if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar4 = extraout_x1_22;
												}
												Wardraft_Combat_Gore_GoreHeadView.Read(pUVar7,pMVar4);
												pUVar9 = a.faceSeal;
												if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
													uVar11 = 0;
													uVar5 = pUVar9.Length & 0xffffffff;
													do {
														if (uVar5 <= uVar11) goto LAB_02c3a028;
														pUVar8 = pUVar9[uVar11];
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
														if (bVar2) {
															pMVar4 = extraout_x1_23;
															if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar4 = extraout_x1_24;
															}
															Wardraft_Combat_Gore_GoreHeadView.Read(pUVar8,pMVar4);
														}
														uVar1 = (uint)pUVar9.Length;
														uVar5 = (ulong)uVar1;
														uVar11 = uVar11 + 1;
													} while ((long)uVar11 < (long)(int)uVar1);
												}
												pUVar9 = a.faceSleeve;
												if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
													uVar11 = 0;
													uVar5 = pUVar9.Length & 0xffffffff;
													do {
														if (uVar5 <= uVar11) goto LAB_02c3a028;
														pUVar8 = pUVar9[uVar11];
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
														if (bVar2) {
															pMVar4 = extraout_x1_25;
															if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar4 = extraout_x1_26;
															}
															Wardraft_Combat_Gore_GoreHeadView.Read(pUVar8,pMVar4);
														}
														uVar1 = (uint)pUVar9.Length;
														uVar5 = (ulong)uVar1;
														uVar11 = uVar11 + 1;
													} while ((long)uVar11 < (long)(int)uVar1);
												}
												pUVar7 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
												UnityEngine_Mesh.ctor(pUVar7);
												this =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
												UnityEngine_GameObject.ctor(this,"GoreWarm");
												if ((this != null) && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(this,

																										Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__), __this_00 != null)) {
													__this_00.combined = pUVar7;
													func_0x026009b8(&__this_00.combined,pUVar7);
													mask = 0;
													iVar10 = 0;
													do {
														if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pMVar4 = 0x0;
														mask = Wardraft_Combat_Gore_HeadGore.WithState(mask,iVar10,1);
														iVar10 = iVar10 + 1;
													} while (iVar10 != 0x12);
													Wardraft_Combat_Gore_GoreHeadView.Combine(__this_00,a,mask,pMVar4);
													if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Combat_Gore_GoreHeadView.Combine(__this_00,a, Wardraft_Combat_Gore_HeadGore.Popped, pMVar4);
													iVar10 = 1;
													do {
														__this_00.drawSide = iVar10;
														Wardraft_Combat_Gore_GoreHeadView.Combine(__this_00,a,0,pMVar4);
														iVar10 = iVar10 + 1;
													} while (iVar10 != 4);
													__this_00.drawSide = 0;
													pUVar8 =  UnityEngine_Component.get_gameObject(__this_00);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													UnityEngine_Object.DestroyImmediate(pUVar8);
													if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Application.get_isPlaying();
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													if (bVar2) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if (pcRam0000000005e1af70 == (code *)0x0) {
															pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
														}
														(*pcRam0000000005e1af70)(0,pUVar7);
														return;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if (pcRam0000000005e1af80 == (code *)0x0) {
														pcRam0000000005e1af80 = (code *)func_0x026009d0(&UNK_0115c6b2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
													}
													(*pcRam0000000005e1af80)(pUVar7,0);
													return;
												}
												goto LAB_02c3a02c;
											}
										}
									}
								}
							}
						}
		LAB_02c3a028:
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_02c3a02c:
		ThrowNullReferenceException();
	}

	public static Mesh CombinedFor(GoreHeadAsset a, ulong mask)
	{
		int iVar1;
		UnityEngine_Object_o *this;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_01;
		UnityEngine_Object_o *obj;
		MethodInfo *in_x3;
		UnityEngine_Mesh_o **ppUVar2;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"GoreWarmCombined");
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"GoreWarm2");
			if ((__this_00 != null) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__), __this_01 != null)) {
				ppUVar2 = &__this_01.combined;
				*ppUVar2 = this;
				func_0x026009b8(ppUVar2,this);
				__this_01.halfFace = 0;
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(mask,0);
				__this_01.drawSide = iVar1;
				if (iVar1 != 0) {
					mask = 0;
				}
				Wardraft_Combat_Gore_GoreHeadView.Combine(__this_01,a,mask,in_x3);
				__this_01.combined = 0x0;
				func_0x026009b8(ppUVar2,0);
				obj =  UnityEngine_Component.get_gameObject(__this_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.DestroyImmediate(obj);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh CombinedFor(GoreHeadAsset a, ulong mask, int halfFaceSide)
	{
		int iVar1;
		UnityEngine_Object_o *this;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_01;
		UnityEngine_Object_o *obj;
		UnityEngine_Mesh_o **ppUVar2;

		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"GoreWarmCombined");
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"GoreWarm2");
			if ((__this_00 != null) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__), __this_01 != null)) {
				ppUVar2 = &__this_01.combined;
				*ppUVar2 = this;
				func_0x026009b8(ppUVar2,this);
				__this_01.halfFace = halfFaceSide;
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(mask,halfFaceSide);
				__this_01.drawSide = iVar1;
				if (iVar1 != 0) {
					mask = 0;
				}
				Wardraft_Combat_Gore_GoreHeadView.Combine(__this_01,a,mask,method);
				__this_01.combined = 0x0;
				func_0x026009b8(ppUVar2,0);
				obj =  UnityEngine_Component.get_gameObject(__this_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.DestroyImmediate(obj);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_CombineCount()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._CombineCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_CombineCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._CombineCount_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static long get_CombineTicks()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._CombineTicks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_CombineTicks(long value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._CombineTicks_k__BackingField = value;
		return;
	}

	private void Combine(GoreHeadAsset a, ulong mask)
	{
		uint uVar1;
		float *pfVar2;
		undefined8 *puVar3;
		uint uVar4;
		bool bVar5;
		byte bVar6;
		int iVar7;
		System_Diagnostics_Stopwatch_o *pSVar8;
		UnityEngine_Mesh_o *pUVar9;
		Wardraft_Combat_Gore_GoreHeadView_Src_o *pWVar10;
		Wardraft_Combat_Gore_GoreHeadView_c *pWVar11;
		longlong lVar12;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		int length;
		MethodInfo *in_x6;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar13;
		System_Int32_array *pSVar14;
		System_Collections_Generic_List_Mesh__o *pSVar15;
		ulong uVar16;
		UnityEngine_Vector3_array *pUVar17;
		System_Int32_array_array *pSVar18;
		ulong uVar19;
		System_Int32_array *pSVar20;
		UnityEngine_Vector3_array *pUVar21;
		long lVar22;
		System_UInt16_array *pSVar23;
		int *piVar24;
		char cVar25;
		uint uVar26;
		int iVar27;
		ulong uVar28;
		UnityEngine_Rendering_SubMeshDescriptor_array *pUVar29;
		uint uVar30;
		long lVar31;
		long lVar32;
		int destinationIndex;
		Wardraft_Combat_Gore_GoreHeadView_PackedVertex_array *pWVar33;
		UnityEngine_Vector3_array **ppUVar34;
		float fVar35;
		undefined8 uVar36;
		undefined8 uVar37;
		undefined8 uVar38;
		undefined8 uVar39;
		float fVar40;
		undefined8 uVar41;
		undefined8 uVar42;
		undefined8 uVar43;
		undefined8 uVar44;
		float fVar45;
		undefined8 uVar46;
		undefined8 uVar47;
		long lVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		UnityEngine_Vector3_o UVar62;
		UnityEngine_Bounds_o UStack_148;
		UnityEngine_Vector3_o aUStack_130 [3];
		int iStack_10c;
		long lStack_108;
		UnityEngine_Vector3_o aUStack_100 [3];
		int iStack_dc;
		long lStack_d8;
		UnityEngine_Rendering_SubMeshDescriptor_o UStack_d0;
		uint uStack_94;

		method_02 = mask;
		UStack_d0._topology_k__BackingField = 0;
		UStack_d0._indexStart_k__BackingField = 0;
		UStack_d0._bounds_k__BackingField.m_Extents.y = 0.0;
		UStack_d0._bounds_k__BackingField.m_Extents.z = 0.0;
		UStack_d0._firstVertex_k__BackingField = 0;
		UStack_d0._vertexCount_k__BackingField = 0;
		UStack_d0._indexCount_k__BackingField = 0;
		UStack_d0._baseVertex_k__BackingField = 0;
		UStack_d0._bounds_k__BackingField.m_Center.z = 0.0;
		UStack_d0._bounds_k__BackingField.m_Extents.x = 0.0;
		UStack_d0._bounds_k__BackingField.m_Center.x = 0.0;
		UStack_d0._bounds_k__BackingField.m_Center.y = 0.0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Combat_Gore_GoreHeadView.combineWatch;
		if (pSVar8 == null) goto LAB_02c3af20;
		System_Diagnostics_Stopwatch.Restart(pSVar8);
		if (this.drawSide == 0) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_Combat_Gore_GoreHeadView.BlastSide(a,mask,method_02);
			if (iVar7 != 0) goto LAB_02c3a1a0;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreHeadView.WoundsOnPieces != false) goto LAB_02c3a1a0;
			cVar25 = '\0';
		}
		else {
		LAB_02c3a1a0:
			if (a == null) goto LAB_02c3af20;
			cVar25 = a.hasBoneToRest;
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
		pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		pWVar13.anyRest = cVar25 != '\0';
		if (a != null) {
			fVar54 = (a.boneToRest).m33;
			fVar58 = (a.boneToRest).m03;
			fVar59 = (a.boneToRest).m13;
			fVar57 = (a.boneToRest).m22;
			fVar55 = (a.boneToRest).m32;
			fVar61 = (a.boneToRest).m02;
			fVar35 = (a.boneToRest).m12;
			fVar40 = (a.boneToRest).m21;
			fVar45 = (a.boneToRest).m31;
			fVar49 = (a.boneToRest).m01;
			fVar50 = (a.boneToRest).m11;
			fVar51 = (a.boneToRest).m20;
			fVar52 = (a.boneToRest).m30;
			fVar56 = (a.boneToRest).m00;
			fVar60 = (a.boneToRest).m10;
			(pWVar13.restM).m23 = (a.boneToRest).m23;
			(pWVar13.restM).m33 = fVar54;
			(pWVar13.restM).m03 = fVar58;
			(pWVar13.restM).m13 = fVar59;
			(pWVar13.restM).m22 = fVar57;
			(pWVar13.restM).m32 = fVar55;
			(pWVar13.restM).m02 = fVar61;
			(pWVar13.restM).m12 = fVar35;
			(pWVar13.restM).m21 = fVar40;
			(pWVar13.restM).m31 = fVar45;
			(pWVar13.restM).m01 = fVar49;
			(pWVar13.restM).m11 = fVar50;
			(pWVar13.restM).m20 = fVar51;
			(pWVar13.restM).m30 = fVar52;
			(pWVar13.restM).m00 = fVar56;
			(pWVar13.restM).m10 = fVar60;
			iVar7 = Wardraft_Combat_Gore_GoreHeadView.CollectPieces(a,mask,this.drawSide,pWVar11.static_fields.pieceList,this.slicedBits, this.dmgVariants,in_x6);
			uVar26 = 0;
			uVar30 = 0;
			this.pieceCount = iVar7;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,uVar30);
				uVar4 = 1 << (ulong)(uVar30 & 0x1f);
				uVar30 = uVar30 + 1;
				if (bVar6 != 2) {
					uVar4 = 0;
				}
				uVar26 = uVar4 | uVar26;
			} while (uVar30 != 0x12);
			pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			uVar19 = 0;
			do {
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				}
				pSVar14 = pWVar11.static_fields.subCount;
				if (pSVar14 == null) goto LAB_02c3af20;
				if ((uint)pSVar14.Length <= uVar19) goto LAB_02c3af1c;
				uVar16 = uVar19 + 1;
				pSVar14[uVar19] = 0;
				uVar19 = uVar16;
			} while (uVar16 != 4);
			iVar7 = 0;
			bVar5 = false;
			uStack_94 = 0;
			fVar54 = 0.0;
			fVar58 = 0.0;
			fVar59 = 0.0;
			fVar57 = 0.0;
			fVar55 = 0.0;
			fVar61 = 0.0;
			do {
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				}
				pSVar15 = pWVar11.static_fields.pieceList;
				if (pSVar15 == null) break;
				if (pSVar15._size <= iVar7) {
					iVar7 = 0;
					lVar31 = 8;
					goto LAB_02c3a520;
				}
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar15 = Wardraft_Combat_Gore_GoreHeadView.pieceList;
					if (pSVar15 == null) break;
				}
				pUVar9 =  System_Collections_Generic_List<object>.get_Item(pSVar15,iVar7,  Method_System_Collections_Generic_List<Mesh>_get_Item__);
				pWVar10 = Wardraft_Combat_Gore_GoreHeadView.Read(pUVar9,method_00);
				pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				if (pWVar10 != null) {
					if (pWVar10.v == null) break;
					uStack_94 = uStack_94 + (int)pWVar10.v.Length;
					lVar31 = 0;
					do {
						if ((pWVar11._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
						}
						pSVar14 = pWVar11.static_fields.subCount;
						if (pSVar14 == null) goto LAB_02c3af20;
						if ((uint)pSVar14.Length <= (uint)lVar31) goto LAB_02c3af1c;
						pSVar18 = pWVar10.t;
						if (pSVar18 == null) goto LAB_02c3af20;
						if ((uint)pSVar18.Length <= (uint)lVar31) goto LAB_02c3af1c;
						if (pSVar18[lVar31] == null) goto LAB_02c3af20;
						lVar32 = lVar31 + 1;
						pSVar14[lVar31] = pSVar14[lVar31] + (int)pSVar18[lVar31].Length;
						lVar31 = lVar32;
					} while ((int)lVar32 != 4);
					if (pWVar10.v == null) break;
					if (pWVar10.v.Length != 0) {
						fVar35 = (pWVar10.bounds).m_Center.x;
						fVar40 = (pWVar10.bounds).m_Center.y;
						fVar45 = (pWVar10.bounds).m_Center.z;
						fVar49 = (pWVar10.bounds).m_Extents.x;
						fVar50 = (pWVar10.bounds).m_Extents.y;
						fVar51 = (pWVar10.bounds).m_Extents.z;
						if (bVar5) {
							fVar52 = fVar35 - fVar49;
							fVar56 = fVar40 - fVar50;
							fVar60 = fVar45 - fVar51;
							fVar35 = fVar35 + fVar49;
							fVar49 = fVar61 - fVar59;
							if (fVar52 <= fVar61 - fVar59) {
								fVar49 = fVar52;
							}
							fVar40 = fVar40 + fVar50;
							fVar50 = fVar55 - fVar58;
							if (fVar56 <= fVar55 - fVar58) {
								fVar50 = fVar56;
							}
							fVar45 = fVar45 + fVar51;
							fVar51 = fVar57 - fVar54;
							if (fVar60 <= fVar57 - fVar54) {
								fVar51 = fVar60;
							}
							fVar53 = fVar59 + fVar61;
							if (fVar59 + fVar61 <= fVar52) {
								fVar53 = fVar52;
							}
							fVar59 = fVar58 + fVar55;
							if (fVar58 + fVar55 <= fVar56) {
								fVar59 = fVar56;
							}
							fVar58 = fVar54 + fVar57;
							if (fVar54 + fVar57 <= fVar60) {
								fVar58 = fVar60;
							}
							fVar54 = (fVar53 - fVar49) * 0.5;
							fVar52 = (fVar59 - fVar50) * 0.5;
							fVar56 = (fVar58 - fVar51) * 0.5;
							fVar61 = (fVar49 + fVar54) - fVar54;
							fVar54 = fVar54 + fVar49 + fVar54;
							fVar55 = (fVar50 + fVar52) - fVar52;
							fVar52 = fVar52 + fVar50 + fVar52;
							fVar57 = (fVar51 + fVar56) - fVar56;
							if (fVar35 <= fVar61) {
								fVar61 = fVar35;
							}
							if (fVar40 <= fVar55) {
								fVar55 = fVar40;
							}
							if (fVar45 <= fVar57) {
								fVar57 = fVar45;
							}
							fVar56 = fVar56 + fVar51 + fVar56;
							if (fVar54 <= fVar35) {
								fVar54 = fVar35;
							}
							if (fVar52 <= fVar40) {
								fVar52 = fVar40;
							}
							if (fVar56 <= fVar45) {
								fVar56 = fVar45;
							}
							fVar59 = (fVar54 - fVar61) * 0.5;
							fVar58 = (fVar52 - fVar55) * 0.5;
							fVar54 = (fVar56 - fVar57) * 0.5;
							bVar5 = true;
							fVar57 = fVar57 + fVar54;
							fVar55 = fVar55 + fVar58;
							fVar61 = fVar61 + fVar59;
						}
						else {
							bVar5 = true;
							fVar54 = fVar51;
							fVar58 = fVar50;
							fVar59 = fVar49;
							fVar57 = fVar45;
							fVar55 = fVar40;
							fVar61 = fVar35;
						}
					}
				}
				iVar7 = iVar7 + 1;
			} while( true );
		}
		goto LAB_02c3af20;
		while( true ) {
			uVar19 = lVar31 - 8;
			if ((uint)pSVar14.Length <= uVar19) goto LAB_02c3af1c;
			pSVar14[lVar31 + -8] = iVar7;
			pSVar14 = pWVar13.subFill;
			if (pSVar14 == null) goto LAB_02c3af20;
			if ((uint)pSVar14.Length <= uVar19) goto LAB_02c3af1c;
			pSVar14[lVar31 + -8] = iVar7;
			pSVar14 = pWVar13.subCount;
			if (pSVar14 == null) goto LAB_02c3af20;
			if ((uint)pSVar14.Length <= uVar19) goto LAB_02c3af1c;
			lVar32 = lVar31 + -8;
			lVar31 = lVar31 + 1;
			iVar7 = pSVar14[lVar32] + iVar7;
			if (lVar31 == 0xc) break;
		LAB_02c3a520:
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			}
			pWVar13 = pWVar11.static_fields;
			pSVar14 = pWVar13.subStart;
			if (pSVar14 == null) goto LAB_02c3af20;
		}
		if ((pWVar11._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		}
		Wardraft_Combat_Gore_GoreHeadView.Grow<GoreHeadView_PackedVertex>(&pWVar13.sv,uStack_94,  Method_Wardraft_Combat_Gore_GoreHeadView_Grow<GoreHeadView_PackedVertex>__);
		pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		if (pWVar13.anyRest != false) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			}
			Wardraft_Combat_Gore_GoreHeadView.Grow<Vector3>(&pWVar13.srest,uStack_94, Method_Wardraft_Combat_Gore_GoreHeadView_Grow<Vector3>__);
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((int)uStack_94 < 0xfde9) {
			Wardraft_Combat_Gore_GoreHeadView.Grow<ushort>(&Wardraft_Combat_Gore_GoreHeadView.si16,iVar7, Method_Wardraft_Combat_Gore_GoreHeadView_Grow<ushort>__);
		}
		else {
			Wardraft_Combat_Gore_GoreHeadView.Grow<int>(&Wardraft_Combat_Gore_GoreHeadView.si32,iVar7, Method_Wardraft_Combat_Gore_GoreHeadView_Grow<int>__);
		}
		iVar27 = 0;
		destinationIndex = 0;
		while( true ) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Combat_Gore_GoreHeadView.pieceList;
			if (pSVar15 == null) goto LAB_02c3af20;
			if (pSVar15._size <= iVar27) break;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar15 = Wardraft_Combat_Gore_GoreHeadView.pieceList;
				if (pSVar15 == null) goto LAB_02c3af20;
			}
			pUVar9 =  System_Collections_Generic_List<object>.get_Item(pSVar15,iVar27,  Method_System_Collections_Generic_List<Mesh>_get_Item__);
			pWVar10 = Wardraft_Combat_Gore_GoreHeadView.Read(pUVar9,method_01);
			if (pWVar10 != null) {
				if (pWVar10.v == null) goto LAB_02c3af20;
				uVar19 = pWVar10.v.Length;
				pWVar33 = pWVar10.packed;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				length = (int)uVar19;
				System_Array.Copy(pWVar33,0,  Wardraft_Combat_Gore_GoreHeadView.sv, destinationIndex,length);
				pSVar14 = pWVar10.linerIdx;
				if (pSVar14 == null) goto LAB_02c3af20;
				if (0 < (int)pSVar14.Length) {
					lVar32 = 0;
					uVar16 = pSVar14.Length & 0xffffffff;
					lVar31 = 8;
					do {
						pSVar20 = pWVar10.linerBits;
						if (pSVar20 == null) goto LAB_02c3af20;
						uVar28 = lVar31 - 8;
						if ((uint)pSVar20.Length <= uVar28) goto LAB_02c3af1c;
						if ((pSVar20[lVar31 + -8] & ~uVar26) == 0) {
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								uVar16 = (ulong)(uint)pSVar14.Length;
							}
							if (uVar16 <= uVar28) goto LAB_02c3af1c;
							pWVar33 = Wardraft_Combat_Gore_GoreHeadView.sv;
							if ((pWVar33 == null) || (pUVar21 = pWVar10.linerTo, pUVar21 == null)) goto LAB_02c3af20;
							if (((uint)pUVar21.Length <= uVar28) || (uVar30 = pSVar14[lVar31 + -8] + destinationIndex, (uint)pWVar33.Length <= uVar30)) goto LAB_02c3af1c;
							uVar36 = *(undefined8 *)((long)&pUVar21[0].x + lVar32);
							fVar35 = *(float *)((long)&pUVar21[0].z + lVar32);
							pWVar33[(int)uVar30].p.x = (float)(int)uVar36;
							pWVar33[(int)uVar30].p.y = (float)(int)((ulong)uVar36 >> 0x20);
							pWVar33[(int)uVar30].p.z = fVar35;
						}
						uVar30 = (uint)pSVar14.Length;
						uVar16 = (ulong)uVar30;
						lVar22 = lVar31 + -7;
						lVar31 = lVar31 + 1;
						lVar32 = lVar32 + 0xc;
					} while (lVar22 < (int)uVar30);
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_Gore_GoreHeadView.anyRest != false) {
					ppUVar34 = &pWVar10.rest;
					if (*ppUVar34 == null) {
						pUVar21 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,uVar19 & 0xffffffff);
						*ppUVar34 = pUVar21;
						func_0x026009b8(ppUVar34,pUVar21);
						if (0 < length) {
							uVar16 = 0;
							lVar31 = 0x20;
							do {
								pUVar21 = *ppUVar34;
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar17 = pWVar10.v;
								if (pUVar17 == null) goto LAB_02c3af20;
								if ((uint)pUVar17.Length <= uVar16) goto LAB_02c3af1c;
								UVar62 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&Wardraft_Combat_Gore_GoreHeadView.restM, * ((long)pUVar17.m_Items + lVar31 + -0x20));
								if (pUVar21 == null) goto LAB_02c3af20;
								if ((uint)pUVar21.Length <= uVar16) goto LAB_02c3af1c;
								uVar16 = uVar16 + 1;
								pfVar2 = (float *)((long)pUVar21.m_Items + lVar31 + -0x20);
								lVar31 = lVar31 + 0xc;
								*pfVar2 = UVar62.x;
								pfVar2[1] = UVar62.y;
								pfVar2[2] = UVar62.z;
							} while ((uVar19 & 0xffffffff) != uVar16);
						}
					}
					pUVar21 = *ppUVar34;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Array.Copy(pUVar21,0,  Wardraft_Combat_Gore_GoreHeadView.srest, destinationIndex,length);
				}
				uVar30 = 0;
				do {
					pSVar18 = pWVar10.t;
					if (pSVar18 == null) goto LAB_02c3af20;
					if ((uint)pSVar18.Length <= uVar30) goto LAB_02c3af1c;
					pSVar14 = pSVar18[(int)uVar30];
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
					pSVar20 = pWVar13.subFill;
					if (pSVar20 == null) goto LAB_02c3af20;
					if ((uint)pSVar20.Length <= uVar30) goto LAB_02c3af1c;
					uVar4 = pSVar20[(int)uVar30];
					uVar19 = (ulong)uVar4;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
					}
					pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
					if ((int)uStack_94 < 0xfde9) {
						if (pSVar14 == null) goto LAB_02c3af20;
						uVar1 = (uint)pSVar14.Length;
						uVar16 = (ulong)uVar1;
						if (0 < (long)(uVar16 << 0x20)) {
							pSVar23 = pWVar13.si16;
							lVar32 = (long)(int)uVar1;
							lVar31 = uVar19 << 0x20;
							piVar24 = pSVar14.m_Items;
							do {
								if (uVar16 == 0) goto LAB_02c3af1c;
								if (pSVar23 == null) goto LAB_02c3af20;
								if ((uint)pSVar23.Length <= uVar19) goto LAB_02c3af1c;
								lVar22 = lVar31 >> 0x1f;
								lVar32 = lVar32 + -1;
								lVar31 = lVar31 + 0x100000000;
								uVar19 = uVar19 + 1;
								uVar16 = uVar16 - 1;
								*(short *)((long)pSVar23.m_Items + lVar22) = (short)*piVar24 + (short)destinationIndex;
								piVar24 = piVar24 + 1;
							} while (lVar32 != 0);
						}
					}
					else {
						if (pSVar14 == null) goto LAB_02c3af20;
						uVar1 = (uint)pSVar14.Length;
						uVar16 = (ulong)uVar1;
						if (0 < (long)(uVar16 << 0x20)) {
							pSVar20 = pWVar13.si32;
							lVar32 = (long)(int)uVar1;
							lVar31 = uVar19 << 0x20;
							piVar24 = pSVar14.m_Items;
							do {
								if (uVar16 == 0) goto LAB_02c3af1c;
								if (pSVar20 == null) goto LAB_02c3af20;
								if ((uint)pSVar20.Length <= uVar19) goto LAB_02c3af1c;
								lVar22 = lVar31 >> 0x1e;
								lVar32 = lVar32 + -1;
								lVar31 = lVar31 + 0x100000000;
								uVar19 = uVar19 + 1;
								uVar16 = uVar16 - 1;
								*(int *)((long)pSVar20.m_Items + lVar22) = *piVar24 + destinationIndex;
								piVar24 = piVar24 + 1;
							} while (lVar32 != 0);
						}
					}
					if ((pWVar11._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
					}
					pSVar20 = pWVar13.subFill;
					if (pSVar20 == null) goto LAB_02c3af20;
					if ((uint)pSVar20.Length <= uVar30) goto LAB_02c3af1c;
					uVar1 = uVar30 + 1;
					pSVar20[(int)uVar30] = uVar4 + (int)pSVar14.Length;
					uVar30 = uVar1;
				} while (uVar1 != 4);
				destinationIndex = destinationIndex + length;
			}
			iVar27 = iVar27 + 1;
		}
		if (this.combined != null) {
			UnityEngine_Mesh.Clear(this.combined);
			iVar27 = 0;
			if (uStack_94 == 0) goto LAB_02c3adb4;
			pUVar9 = this.combined;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				cVar25 = Wardraft_Combat_Gore_GoreHeadView.anyRest;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
			}
			else {
				cVar25 = Wardraft_Combat_Gore_GoreHeadView.anyRest;
			}
			if (pUVar9 != null) {
				lVar31 = 0x80;
				if (cVar25 != '\0') {
					lVar31 = 0x88;
				}
				UnityEngine_Mesh.SetVertexBufferParams(pUVar9,uStack_94, *(UnityEngine_Rendering_VertexAttributeDescriptor_array **) ((long)&Wardraft_Combat_Gore_GoreHeadView.HeadApplied + lVar31));
				pUVar9 = this.combined;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar9 != null) {
					UnityEngine_Mesh.SetVertexBufferData<GoreHeadView_PackedVertex>(pUVar9,Wardraft_Combat_Gore_GoreHeadView.sv,0,0, uStack_94,0,0xb,  Method_UnityEngine_Mesh_SetVertexBufferData<GoreHeadView_PackedVertex>__);
					if (Wardraft_Combat_Gore_GoreHeadView.anyRest != false) {
						pUVar9 = this.combined;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar9 == null) goto LAB_02c3af20;
						UnityEngine_Mesh.SetVertexBufferData<Vector3>(pUVar9,Wardraft_Combat_Gore_GoreHeadView.srest,0,0, uStack_94,1,0xb, Method_UnityEngine_Mesh_SetVertexBufferData<Vector3>__);
					}
					if (this.combined != null) {
						UnityEngine_Mesh.SetIndexBufferParams(this.combined,iVar7,(uint)(65000 < (int)uStack_94));
						pUVar9 = this.combined;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((int)uStack_94 < 0xfde9) {
							if (pUVar9 != null) {
								UnityEngine_Mesh.SetIndexBufferData<ushort>(pUVar9,Wardraft_Combat_Gore_GoreHeadView.si16,0,0, iVar7,0xb, Method_UnityEngine_Mesh_SetIndexBufferData<ushort>__);
								goto LAB_02c3ac70;
							}
						}
						else if (pUVar9 != null) {
							UnityEngine_Mesh.SetIndexBufferData<int>(pUVar9,Wardraft_Combat_Gore_GoreHeadView.si32,0,0, iVar7,0xb, Method_UnityEngine_Mesh_SetIndexBufferData<int>__);
		LAB_02c3ac70:
							lVar32 = 0x20;
							lVar31 = 8;
							uVar36 = aUStack_130[0]._0_8_;
							uVar39 = aUStack_130._8_8_;
							uVar42 = aUStack_130[1]._4_8_;
							uVar44 = aUStack_130[2]._0_8_;
							uVar47 = stack0xfffffffffffffef0;
							lVar22 = lStack_108;
							uVar37 = aUStack_100[0]._0_8_;
							uVar38 = aUStack_100._8_8_;
							uVar41 = aUStack_100[1]._4_8_;
							uVar43 = aUStack_100[2]._0_8_;
							uVar46 = stack0xffffffffffffff20;
							lVar48 = lStack_d8;
							goto LAB_02c3ac78;
						}
					}
				}
			}
		}
		goto LAB_02c3af20;
		LAB_02c3ac78:
		do {
			lStack_d8 = lVar48;
			stack0xffffffffffffff20 = uVar46;
			aUStack_100[2]._0_8_ = uVar43;
			aUStack_100[1]._4_8_ = uVar41;
			aUStack_100._8_8_ = uVar38;
			aUStack_100[0]._0_8_ = uVar37;
			lStack_108 = lVar22;
			stack0xfffffffffffffef0 = uVar47;
			aUStack_130[2]._0_8_ = uVar44;
			aUStack_130[1]._4_8_ = uVar42;
			aUStack_130._8_8_ = uVar39;
			aUStack_130[0]._0_8_ = uVar36;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			pSVar14 = pWVar13.subStart;
			if (pSVar14 == null) goto LAB_02c3af20;
			uVar19 = lVar31 - 8;
			if ((uint)pSVar14.Length <= uVar19) {
		LAB_02c3af1c:
				ThrowIndexOutOfRangeException();
			}
			pSVar20 = pWVar13.subCount;
			if (pSVar20 == null) goto LAB_02c3af20;
			if ((uint)pSVar20.Length <= uVar19) goto LAB_02c3af1c;
			pUVar29 = pWVar13.subDesc;
			UnityEngine_Rendering_SubMeshDescriptor.ctor(&UStack_d0,pSVar14[lVar31 + -8],pSVar20[lVar31 + -8],0);
			UStack_d0._bounds_k__BackingField.m_Center.y = fVar55;
			UStack_d0._bounds_k__BackingField.m_Center.x = fVar61;
			UStack_d0._bounds_k__BackingField.m_Extents.x = fVar59;
			UStack_d0._bounds_k__BackingField.m_Center.z = fVar57;
			UStack_d0._bounds_k__BackingField.m_Extents.z = fVar54;
			UStack_d0._bounds_k__BackingField.m_Extents.y = fVar58;
			UStack_d0._40_8_ = (ulong)uStack_94 << 0x20;
			uVar38._0_4_ = fVar57;
			uVar38._4_4_ = fVar59;
			uVar37._0_4_ = fVar61;
			uVar37._4_4_ = fVar55;
			uVar43._0_4_ = UStack_d0._topology_k__BackingField;
			uVar43._4_4_ = UStack_d0._indexStart_k__BackingField;
			uVar41._0_4_ = fVar58;
			uVar41._4_4_ = fVar54;
			lVar48._0_4_ = UStack_d0._firstVertex_k__BackingField;
			lVar48._4_4_ = UStack_d0._vertexCount_k__BackingField;
			uVar46._0_4_ = UStack_d0._indexCount_k__BackingField;
			uVar46._4_4_ = UStack_d0._baseVertex_k__BackingField;
			aUStack_100[0].z = fVar57;
			aUStack_100[1].x = fVar59;
			aUStack_100[0].x = fVar61;
			aUStack_100[0].y = fVar55;
			aUStack_100[2].x = (float)UStack_d0._topology_k__BackingField;
			aUStack_100[2].y = (float)UStack_d0._indexStart_k__BackingField;
			aUStack_100[1].y = fVar58;
			aUStack_100[1].z = fVar54;
			lStack_d8._0_4_ = UStack_d0._firstVertex_k__BackingField;
			lStack_d8._4_4_ = UStack_d0._vertexCount_k__BackingField;
			aUStack_100[2].z = (float)UStack_d0._indexCount_k__BackingField;
			iStack_dc = UStack_d0._baseVertex_k__BackingField;
			if (pUVar29 == null) goto LAB_02c3af20;
			uVar39._0_4_ = fVar57;
			uVar39._4_4_ = fVar59;
			uVar36._0_4_ = fVar61;
			uVar36._4_4_ = fVar55;
			uVar44._0_4_ = UStack_d0._topology_k__BackingField;
			uVar44._4_4_ = UStack_d0._indexStart_k__BackingField;
			uVar42._0_4_ = fVar58;
			uVar42._4_4_ = fVar54;
			lVar22._0_4_ = UStack_d0._firstVertex_k__BackingField;
			lVar22._4_4_ = UStack_d0._vertexCount_k__BackingField;
			uVar47._0_4_ = UStack_d0._indexCount_k__BackingField;
			uVar47._4_4_ = UStack_d0._baseVertex_k__BackingField;
			aUStack_130[0].z = fVar57;
			aUStack_130[1].x = fVar59;
			aUStack_130[0].x = fVar61;
			aUStack_130[0].y = fVar55;
			aUStack_130[2].x = (float)UStack_d0._topology_k__BackingField;
			aUStack_130[2].y = (float)UStack_d0._indexStart_k__BackingField;
			aUStack_130[1].y = fVar58;
			aUStack_130[1].z = fVar54;
			lStack_108._0_4_ = UStack_d0._firstVertex_k__BackingField;
			lStack_108._4_4_ = UStack_d0._vertexCount_k__BackingField;
			aUStack_130[2].z = (float)UStack_d0._indexCount_k__BackingField;
			iStack_10c = UStack_d0._baseVertex_k__BackingField;
			if ((uint)pUVar29.Length <= uVar19) goto LAB_02c3af1c;
			lVar31 = lVar31 + 1;
			puVar3 = (undefined8 *)((long)pUVar29.m_Items + lVar32 + -0x20);
			lVar32 = lVar32 + 0x30;
			puVar3[3] = UStack_d0._24_8_;
			puVar3[2] = UStack_d0._bounds_k__BackingField.m_Extents._4_8_;
			puVar3[5] = UStack_d0._40_8_;
			puVar3[4] = UStack_d0._32_8_;
			puVar3[1] = UStack_d0._bounds_k__BackingField._8_8_;
			*puVar3 = UStack_d0._bounds_k__BackingField.m_Center._0_8_;
		} while (lVar31 != 0xc);
		pUVar9 = this.combined;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar9 != null) {
			UnityEngine_Mesh.SetSubMeshes(pUVar9,Wardraft_Combat_Gore_GoreHeadView.subDesc,0,4,0xb);
			if (this.combined != null) {
				UStack_148.m_Center.x = fVar61;
				UStack_148.m_Center.y = fVar55;
				UStack_148.m_Center.z = fVar57;
				UStack_148.m_Extents.x = fVar59;
				UStack_148.m_Extents.y = fVar58;
				UStack_148.m_Extents.z = fVar54;
				UnityEngine_Mesh.set_bounds(this.combined,&UStack_148);
				iVar27 = iVar7 / 3;
		LAB_02c3adb4:
				this._ShownTriangles_k__BackingField = iVar27;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_Combat_Gore_GoreHeadView.combineWatch;
				if (pSVar8 != null) {
					System_Diagnostics_Stopwatch.Stop(pSVar8);
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar7 = Wardraft_Combat_Gore_GoreHeadView. _CombineCount_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
					Wardraft_Combat_Gore_GoreHeadView._CombineCount_k__BackingField = iVar7 + 1;
					if ((pWVar11._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar11 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
					}
					pSVar8 = pWVar11.static_fields.combineWatch;
					if (pSVar8 != null) {
						lVar31 = pWVar11.static_fields._CombineTicks_k__BackingField;
						lVar12 = System_Diagnostics_Stopwatch.get_ElapsedTicks(pSVar8);
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreHeadView._CombineTicks_k__BackingField = lVar12 + lVar31;
						return;
					}
				}
			}
		}
		LAB_02c3af20:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public ulong get_ShownVisual()
	{
		return this._ShownVisual_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownVisual(ulong value)
	{
		this._ShownVisual_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_ShotOff()
	{
		return this._ShotOff_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShotOff(bool value)
	{
		this._ShotOff_k__BackingField = value;
		return;
	}

	public static bool WholeHeadGone(ulong mask)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
		}
		bVar1 = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = (Wardraft_Combat_Gore_HeadGore.Popped & (mask ^ 0xffffffffffffffff)) == 0;
		}
		return bVar1;
	}

	public static ulong ShotOffVisual(ulong headBefore, in GoreHit hit)
	{
		uint uVar1;
		long lVar2;
		int iVar3;
		uint uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		byte bVar9;
		int iVar10;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		ulonglong uVar11;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_00;
		Wardraft_Combat_Gore_GoreHit_o *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar12;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		ulong mask;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		Wardraft_Combat_Gore_GoreHit_o WStack_80;
		Wardraft_Combat_Gore_GoreHit_o WStack_78;

		method_00 = hit;
		WStack_80.kind = 0;
		WStack_80.energy = 0;
		WStack_80.px = 0;
		WStack_80.py = 0;
		WStack_80.pz = 0;
		WStack_80.dx = 0;
		WStack_80.dy = 0;
		WStack_80.dz = 0;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar8 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(headBefore & 0xffffffefffffffff,method_00);
		mask = 0;
		if (!bVar8) {
			mask = headBefore & 0xffffffefffffffff;
		}
		s = Wardraft_Combat_Gore_GoreSettings.Get((ulong)bVar8);
		WStack_78 = *hit;
		bVar8 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_78);
		if (bVar8) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(s,null);
			if ((bVar8) && (hit.kind == 6)) {
				WStack_78 = *hit;
				UVar19 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_78);
				fVar17 = UVar19.z;
				fVar16 = UVar19.y;
				fVar15 = UVar19.x;
				if (s != null) {
					iVar3 = s.blastWholeHeadEnergy + -1;
					iVar10 = s.pelletEntryBlastEnergy;
					if (iVar3 <= s.pelletEntryBlastEnergy) {
						iVar10 = iVar3;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar13 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					UVar20.x = (pWVar13.Center).x - fVar15 * 0.3;
					UVar20.y = (pWVar13.Center).y - fVar16 * 0.3;
					UVar20.z = (pWVar13.Center).z - fVar17 * 0.3;
					WStack_80 = Wardraft_Combat_Gore_GoreHit.Make(4,(float)iVar10,UVar20,UVar19);
					uVar11 = Wardraft_Combat_Gore_HeadGore.ApplyBlastCone(mask & 0xffffff0fffffffff,&WStack_80,s);
					WStack_78 = *hit;
					UVar20 = Wardraft_Combat_Gore_GoreHit.get_Point(&WStack_78);
					Wardraft_Combat_Gore_HeadGore.EntryExit(UVar20,UVar19,&UStack_a0,&UStack_90);
					fVar7 = UStack_90.z;
					fVar5 = UStack_90.x;
					fVar6 = UStack_90.y;
					fVar18 = UStack_90.x * UStack_90.x + UStack_90.y * UStack_90.y + UStack_90.z * UStack_90.z;
					if (1e-08 < fVar18) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar18 = SQRT(fVar18);
						if (fVar18 <= 1e-05) {
							pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar15 = (pUVar14.zeroVector).x;
							fVar16 = (pUVar14.zeroVector).y;
							fVar17 = (pUVar14.zeroVector).z;
						}
						else {
							fVar15 = fVar5 / fVar18;
							fVar16 = fVar6 / fVar18;
							fVar17 = fVar7 / fVar18;
						}
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar19.y = fVar16;
					UVar19.x = fVar15;
					UVar19.z = fVar17;
					iVar10 = Wardraft_Combat_Gore_HeadGore.Nearest(UVar19);
					bVar9 = Wardraft_Combat_Gore_HeadGore.StateOf(uVar11,iVar10);
					pMVar12 = extraout_x1_04;
					if (bVar9 == 0) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar11 = Wardraft_Combat_Gore_HeadGore.WithState(uVar11,iVar10,1);
						pMVar12 = extraout_x1_05;
					}
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar12 = extraout_x1_06;
					}
					bVar8 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(uVar11,pMVar12);
					if (!bVar8) {
						mask = uVar11;
					}
					return mask | 0xf000000000;
				}
				goto LAB_02c3b5e8;
			}
		}
		WStack_78 = *hit;
		bVar8 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_78);
		if (bVar8) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(s,null);
			if ((bVar8) && ((bVar9 = hit.kind, bVar9 == 4 || (bVar9 == 1)))) {
				if (s == null) {
		LAB_02c3b5e8:
					ThrowNullReferenceException();
				}
				lVar2 = 0x98;
				if (bVar9 != 4) {
					lVar2 = 0x20;
				}
				WStack_78 = *hit;
				uVar4 = *(int *)((long)&s.klass + lVar2) - 1;
				uVar1 = (uint)hit.energy;
				if ((int)uVar4 <= (int)(uint)hit.energy) {
					uVar1 = uVar4;
				}
				UVar19 = Wardraft_Combat_Gore_GoreHit.get_Point(&WStack_78);
				WStack_78 = *hit;
				UVar20 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_78);
				WStack_a8 = Wardraft_Combat_Gore_GoreHit.Make(bVar9,(float)(int)uVar1,UVar19,UVar20);
				bVar9 = hit.kind;
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
				}
				if (bVar9 == 4) {
					uVar11 = Wardraft_Combat_Gore_HeadGore.ApplyBlastCone(mask,&WStack_a8,s);
					pMVar12 = extraout_x1_01;
				}
				else {
					uVar11 = Wardraft_Combat_Gore_HeadGore.Apply(mask,&WStack_a8,s);
					pMVar12 = extraout_x1_02;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_03;
				}
				bVar8 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(uVar11,pMVar12);
				if (!bVar8) {
					mask = uVar11;
				}
			}
		}
		return mask | 0x1000000000;
	}

	public int get_DrawnFace()
	{
		return this.drawSide;
	}

	public ulong get_SlicedRegions()
	{
		return this.slicedBits;
	}

	public int get_HalfFace()
	{
		return this.halfFace;
	}

	public void set_HalfFace(int value)
	{
		byte bVar1;
		bool bVar2;
		bool bVar3;
		bool decap;
		bool obliterated;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_GameObject_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		ulonglong uVar8;
		MethodInfo *pMVar9;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Action_GoreHeadView__ulong__o *pSVar13;
		Wardraft_Combat_Gore_GoreHit_o *__this_01;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Object_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		Wardraft_Combat_Gore_GoreHit_o WStack_98;
		UnityEngine_Mesh_array **ppUVar11;

		if (3 < (uint)value) {
			value = 0;
		}
		if (value == this.halfFace) {
			return;
		}
		uVar8 = this._Shown_k__BackingField;
		this.halfFace = value;
		method_00 = this;
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (bVar2) {
			return;
		}
		pUVar15 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar2) {
			return;
		}
		this._Shown_k__BackingField = uVar8;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,uVar8,pMVar9);
		iVar6 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		iVar6 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar8,iVar6);
		if (iVar6 != 0) {
			uVar8 = 0;
		}
		this.drawSide = iVar6;
		if (uVar8 == 0) {
			this._ShotOff_k__BackingField = false;
		LAB_02c36408:
			bVar3 = false;
			bVar2 = false;
			this._ShownVisual_k__BackingField = uVar8;
			this.lastHeadVisual = uVar8;
		}
		else {
			bVar2 = this._ShotOff_k__BackingField;
			method_02 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_00;
			}
			bVar3 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(uVar8,method_02);
			this._ShotOff_k__BackingField = bVar3;
			if (!bVar3) goto LAB_02c36408;
			uVar8 = this.lastHeadVisual;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar8 = Wardraft_Combat_Gore_GoreHeadView.ShotOffVisual(uVar8,&this.pendingHit,pMVar9);
			bVar3 = false;
			this._ShownVisual_k__BackingField = uVar8;
			bVar5 = this._ShotOff_k__BackingField != false;
			if ((bVar2 == true) || (this._ShotOff_k__BackingField == false)) {
				bVar2 = false;
			}
			else {
				bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&this.pendingHit);
				bVar3 = bVar5;
				if (bVar2) {
					bVar1 = (this.pendingHit).kind;
					if (bVar1 == 1) {
						bVar2 = true;
					}
					else {
						bVar2 = bVar1 == 4 || bVar1 == 6;
					}
				}
				else {
					bVar2 = false;
				}
			}
		}
		__this_01 = &this.pendingHit;
		WStack_98 = *__this_01;
		if (uVar8 == 0) {
			iVar6 = this.drawSide;
			if (iVar6 == 0) {
				bVar5 = false;
			}
			else {
				if (a == null) goto LAB_02c36a68;
				if (iVar6 - 3U < 2) {
					ppUVar11 = &a.halfFront;
		LAB_02c36504:
					pUVar10 = *ppUVar11;
				}
				else {
					if (iVar6 == 1) {
						ppUVar11 = &a.halfLeft;
						goto LAB_02c36504;
					}
					if (iVar6 == 2) {
						ppUVar11 = &a.halfRight;
						goto LAB_02c36504;
					}
					pUVar10 = 0x0;
				}
				bVar5 = pUVar10 != 0x0;
			}
		}
		else {
			bVar5 = true;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(uVar8);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(uVar8);
		if (bVar5) {
			method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
			if (bVar4) goto LAB_02c36574;
			pMVar9 = extraout_x1_01;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_03;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_05;
				}
				iVar6 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_07;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar6 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (obliterated) {
		LAB_02c36650:
				pUVar15 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar5) {
					if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
					UnityEngine_GameObject.SetActive(pUVar7,false);
					this.dropping = false;
					this.flying = false;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
					if (__this_00 == null) goto LAB_02c36a68;
					System_Collections_Generic_List<object>.Remove(__this_00,this,  Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				}
			}
			else {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar9);
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,a,uVar8,bVar5,decap,obliterated,in_x6);
			pMVar9 = extraout_x1_02;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar9);
			if (obliterated) goto LAB_02c36650;
		}
		if (bVar3) {
			pUVar15 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar3) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
				bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if ((bVar3) && (bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(__this_01), bVar3)) {
					pUVar14 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
					if (bVar3) {
						pUVar14 = this.headBone;
						UVar24 = Wardraft_Combat_Gore_GoreHit.get_Direction(__this_01);
						if (pUVar14 == null) goto LAB_02c36a68;
						UVar24 = UnityEngine_Transform.TransformDirection(pUVar14,UVar24.x,UVar24.y,UVar24.z);
						fVar20 = UVar24.z;
						fVar19 = UVar24.y;
						fVar18 = UVar24.x;
						pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar23 = (pUVar12.upVector).x;
						fVar22 = (pUVar12.upVector).y;
						fVar21 = (pUVar12.upVector).z;
						fVar16 = fVar21 * fVar21 + fVar23 * fVar23 + fVar22 * fVar22;
						if (UnityEngine_Mathf.Epsilon <= fVar16) {
							fVar17 = fVar20 * fVar21 + fVar18 * fVar23 + fVar19 * fVar22;
							fVar18 = fVar18 - (fVar23 * fVar17) / fVar16;
							fVar19 = fVar19 - (fVar22 * fVar17) / fVar16;
							fVar20 = fVar20 - (fVar21 * fVar17) / fVar16;
						}
						fVar21 = fVar18 * fVar18 + fVar19 * fVar19 + fVar20 * fVar20;
						if (1e-06 < fVar21) {
							pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar23 = (pUVar12.upVector).x;
							fVar22 = (pUVar12.upVector).y;
							fVar16 = (pUVar12.upVector).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar21 = SQRT(fVar21);
							if (fVar21 <= 1e-05) {
								pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar12.zeroVector).x;
								fVar19 = (pUVar12.zeroVector).y;
								fVar20 = (pUVar12.zeroVector).z;
							}
							else {
								fVar18 = fVar18 / fVar21;
								fVar19 = fVar19 / fVar21;
								fVar20 = fVar20 / fVar21;
							}
							(this.flopAxis).x = fVar22 * fVar20 - fVar16 * fVar19;
							(this.flopAxis).y = fVar16 * fVar18 - fVar23 * fVar20;
							(this.flopAxis).z = fVar23 * fVar19 - fVar22 * fVar18;
						}
					}
				}
			}
		}
		if (bVar2) {
			pUVar15 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar2) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) {
		LAB_02c36a68:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if (bVar2) {
					pUVar14 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar9 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
					if (bVar2) {
						Wardraft_Combat_Gore_GoreHeadView.BeginFlight(this,&WStack_98,pMVar9);
					}
				}
			}
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar13 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
		if (pSVar13 != null) {
			(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,this,uVar8,pSVar13.method);
		}
		return;
	}

	public void SetHalfFace(int side, bool reapply)
	{
		byte bVar1;
		bool bVar2;
		bool bVar3;
		bool decap;
		bool obliterated;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_GameObject_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		ulonglong uVar8;
		MethodInfo *pMVar9;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Action_GoreHeadView__ulong__o *pSVar13;
		Wardraft_Combat_Gore_GoreHit_o *__this_01;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Object_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		Wardraft_Combat_Gore_GoreHit_o WStack_98;
		UnityEngine_Mesh_array **ppUVar11;

		if (3 < (uint)side) {
			side = 0;
		}
		if ((side == this.halfFace) || (this.halfFace = side, !reapply)) {
			return;
		}
		uVar8 = this._Shown_k__BackingField;
		method_00 = this;
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (bVar2) {
			return;
		}
		pUVar15 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar2) {
			return;
		}
		this._Shown_k__BackingField = uVar8;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,uVar8,pMVar9);
		iVar6 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		iVar6 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar8,iVar6);
		if (iVar6 != 0) {
			uVar8 = 0;
		}
		this.drawSide = iVar6;
		if (uVar8 == 0) {
			this._ShotOff_k__BackingField = false;
		LAB_02c36408:
			bVar3 = false;
			bVar2 = false;
			this._ShownVisual_k__BackingField = uVar8;
			this.lastHeadVisual = uVar8;
		}
		else {
			bVar2 = this._ShotOff_k__BackingField;
			method_02 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_00;
			}
			bVar3 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(uVar8,method_02);
			this._ShotOff_k__BackingField = bVar3;
			if (!bVar3) goto LAB_02c36408;
			uVar8 = this.lastHeadVisual;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar8 = Wardraft_Combat_Gore_GoreHeadView.ShotOffVisual(uVar8,&this.pendingHit,pMVar9);
			bVar3 = false;
			this._ShownVisual_k__BackingField = uVar8;
			bVar5 = this._ShotOff_k__BackingField != false;
			if ((bVar2 == true) || (this._ShotOff_k__BackingField == false)) {
				bVar2 = false;
			}
			else {
				bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&this.pendingHit);
				bVar3 = bVar5;
				if (bVar2) {
					bVar1 = (this.pendingHit).kind;
					if (bVar1 == 1) {
						bVar2 = true;
					}
					else {
						bVar2 = bVar1 == 4 || bVar1 == 6;
					}
				}
				else {
					bVar2 = false;
				}
			}
		}
		__this_01 = &this.pendingHit;
		WStack_98 = *__this_01;
		if (uVar8 == 0) {
			iVar6 = this.drawSide;
			if (iVar6 == 0) {
				bVar5 = false;
			}
			else {
				if (a == null) goto LAB_02c36a68;
				if (iVar6 - 3U < 2) {
					ppUVar11 = &a.halfFront;
		LAB_02c36504:
					pUVar10 = *ppUVar11;
				}
				else {
					if (iVar6 == 1) {
						ppUVar11 = &a.halfLeft;
						goto LAB_02c36504;
					}
					if (iVar6 == 2) {
						ppUVar11 = &a.halfRight;
						goto LAB_02c36504;
					}
					pUVar10 = 0x0;
				}
				bVar5 = pUVar10 != 0x0;
			}
		}
		else {
			bVar5 = true;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(uVar8);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(uVar8);
		if (bVar5) {
			method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
			if (bVar4) goto LAB_02c36574;
			pMVar9 = extraout_x1_01;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_03;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_05;
				}
				iVar6 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_07;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar6 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (obliterated) {
		LAB_02c36650:
				pUVar15 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar5) {
					if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
					UnityEngine_GameObject.SetActive(pUVar7,false);
					this.dropping = false;
					this.flying = false;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
					if (__this_00 == null) goto LAB_02c36a68;
					System_Collections_Generic_List<object>.Remove(__this_00,this,  Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				}
			}
			else {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar9);
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,a,uVar8,bVar5,decap,obliterated,in_x6);
			pMVar9 = extraout_x1_02;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar9);
			if (obliterated) goto LAB_02c36650;
		}
		if (bVar3) {
			pUVar15 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar3) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
				bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if ((bVar3) && (bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(__this_01), bVar3)) {
					pUVar14 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
					if (bVar3) {
						pUVar14 = this.headBone;
						UVar24 = Wardraft_Combat_Gore_GoreHit.get_Direction(__this_01);
						if (pUVar14 == null) goto LAB_02c36a68;
						UVar24 = UnityEngine_Transform.TransformDirection(pUVar14,UVar24.x,UVar24.y,UVar24.z);
						fVar20 = UVar24.z;
						fVar19 = UVar24.y;
						fVar18 = UVar24.x;
						pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar23 = (pUVar12.upVector).x;
						fVar22 = (pUVar12.upVector).y;
						fVar21 = (pUVar12.upVector).z;
						fVar16 = fVar21 * fVar21 + fVar23 * fVar23 + fVar22 * fVar22;
						if (UnityEngine_Mathf.Epsilon <= fVar16) {
							fVar17 = fVar20 * fVar21 + fVar18 * fVar23 + fVar19 * fVar22;
							fVar18 = fVar18 - (fVar23 * fVar17) / fVar16;
							fVar19 = fVar19 - (fVar22 * fVar17) / fVar16;
							fVar20 = fVar20 - (fVar21 * fVar17) / fVar16;
						}
						fVar21 = fVar18 * fVar18 + fVar19 * fVar19 + fVar20 * fVar20;
						if (1e-06 < fVar21) {
							pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar23 = (pUVar12.upVector).x;
							fVar22 = (pUVar12.upVector).y;
							fVar16 = (pUVar12.upVector).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar21 = SQRT(fVar21);
							if (fVar21 <= 1e-05) {
								pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar12.zeroVector).x;
								fVar19 = (pUVar12.zeroVector).y;
								fVar20 = (pUVar12.zeroVector).z;
							}
							else {
								fVar18 = fVar18 / fVar21;
								fVar19 = fVar19 / fVar21;
								fVar20 = fVar20 / fVar21;
							}
							(this.flopAxis).x = fVar22 * fVar20 - fVar16 * fVar19;
							(this.flopAxis).y = fVar16 * fVar18 - fVar23 * fVar20;
							(this.flopAxis).z = fVar23 * fVar19 - fVar22 * fVar18;
						}
					}
				}
			}
		}
		if (bVar2) {
			pUVar15 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar2) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) {
		LAB_02c36a68:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if (bVar2) {
					pUVar14 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar9 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
					if (bVar2) {
						Wardraft_Combat_Gore_GoreHeadView.BeginFlight(this,&WStack_98,pMVar9);
					}
				}
			}
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar13 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
		if (pSVar13 != null) {
			(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,this,uVar8,pSVar13.method);
		}
		return;
	}

	public ulong get_DamagedVariants()
	{
		return this.dmgVariants;
	}

	private void PickDamagedVariants(ulong mask)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		byte bVar4;
		int iVar5;
		ulonglong uVar6;
		long lVar7;
		ulong uVar8;
		uint uVar9;

		if (mask == 0) {
			this.dmgVariants = 0;
			this.dmgPicked = 0;
		}
		else {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = Wardraft_Combat_Gore_HeadGore.WoundSeed(mask);
			uVar6 = Wardraft_Combat_Gore_HeadGore.States(mask);
			uVar8 = 0;
			uVar9 = 0;
			lVar7 = 0;
			uVar1 = ((uint)(uVar6 >> 0x20) ^ (uint)uVar6) * -0x61c8864f;
			if (iVar5 != 0) {
				uVar1 = iVar5 * 0x2545f491;
			}
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Combat_Gore_HeadGore.StateOf(mask,(uint)lVar7);
				uVar2 = this.dmgPicked;
				uVar3 = 1 << (ulong)((uint)lVar7 & 0x1f);
				if (bVar4 == 1) {
					if ((uVar2 & uVar3) == 0) {
						this.dmgVariants = this.dmgVariants & (3L << (uVar8 & 0x3f) ^ 0xffffffffffffffffU) | (ulong)((uVar9 ^ uVar1) * -0x61c8864f >> 0x10 & 3) << (uVar8 & 0x3f);
						this.dmgPicked = uVar2 | uVar3;
					}
				}
				else {
					this.dmgPicked = uVar2 & (uVar3 ^ 0xffffffff);
					this.dmgVariants = this.dmgVariants & (3L << (uVar8 & 0x3f) ^ 0xffffffffffffffffU);
				}
				lVar7 = lVar7 + 1;
				uVar9 = uVar9 + 0x9e3779b1;
				uVar8 = uVar8 + 2;
			} while (lVar7 != 0x12);
		}
		return;
	}

	public void Apply(ulong mask, in GoreHit hit, bool force = False)
	{
		undefined1 auVar1 [16];
		bool bVar2;
		int iVar3;
		MethodInfo *method_00;
		long lVar4;
		ulonglong uVar5;
		byte bVar6;
		byte bVar8;
		byte bVar9;
		byte bVar10;
		byte bVar11;
		byte bVar12;
		byte bVar13;
		undefined8 uVar7;
		byte bVar14;
		byte bVar15;
		byte bVar17;
		byte bVar18;
		byte bVar19;
		byte bVar20;
		byte bVar21;
		byte bVar22;
		undefined8 uVar16;
		byte bVar23;
		undefined8 uVar24;
		long lVar25;
		long lVar26;
		int iVar27;
		ulong uVar28;
		int iVar29;
		undefined1 auVar30 [16];
		Wardraft_Combat_Gore_GoreHit_o WStack_38;

		method_00 = (ulong)force;
		uVar5 = this._Shown_k__BackingField;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_HeadGore.Worsened(uVar5,mask);
		WStack_38 = *hit;
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_38);
		if ((iVar3 != 0) && (bVar2)) {
			uVar24 = 0x100000000;
			lVar26 = 1;
			lVar25 = 0;
			uVar7 = 0;
			uVar16 = 0;
			lVar4 = 0x12;
			do {
				uVar28 = NEON_ushl(0x100000001,uVar24,4);
				uVar28 = uVar28 & CONCAT44(iVar3,iVar3);
				iVar27 = -(uint)((int)uVar28 == 0);
				iVar29 = -(uint)((int)(uVar28 >> 0x20) == 0);
				auVar30._8_8_ = lVar26;
				auVar30._0_8_ = lVar25;
				auVar1._8_8_ = 1;
				auVar1._0_8_ = 1;
				auVar30 = NEON_ushl(auVar1,auVar30,8);
				bVar14 = (byte)(iVar27 >> 0x1f);
				bVar23 = (byte)(iVar29 >> 0x1f);
				lVar25 = lVar25 + 2;
				lVar26 = lVar26 + 2;
				lVar4 = lVar4 + -2;
				bVar6 = auVar30[0] & ~(byte)iVar27 | (byte)uVar7;
				bVar8 = auVar30[1] & ~(byte)((uint)iVar27 >> 8) | (byte)((ulong)uVar7 >> 8);
				bVar9 = auVar30[2] & ~(byte)((uint)iVar27 >> 0x10) | (byte)((ulong)uVar7 >> 0x10);
				bVar10 = auVar30[3] & ~(byte)((uint)iVar27 >> 0x18) | (byte)((ulong)uVar7 >> 0x18);
				bVar11 = auVar30[4] & ~bVar14 | (byte)((ulong)uVar7 >> 0x20);
				bVar12 = auVar30[5] & ~bVar14 | (byte)((ulong)uVar7 >> 0x28);
				bVar13 = auVar30[6] & ~bVar14 | (byte)((ulong)uVar7 >> 0x30);
				bVar14 = auVar30[7] & ~bVar14 | (byte)((ulong)uVar7 >> 0x38);
				uVar7 = CONCAT17(bVar14,CONCAT16(bVar13,CONCAT15(bVar12,CONCAT14(bVar11,CONCAT13(bVar10, CONCAT12(bVar9,CONCAT11(bVar8,bVar6)))))));
				bVar15 = auVar30[8] & ~(byte)iVar29 | (byte)uVar16;
				bVar17 = auVar30[9] & ~(byte)((uint)iVar29 >> 8) | (byte)((ulong)uVar16 >> 8);
				bVar18 = auVar30[10] & ~(byte)((uint)iVar29 >> 0x10) | (byte)((ulong)uVar16 >> 0x10);
				bVar19 = auVar30[0xb] & ~(byte)((uint)iVar29 >> 0x18) | (byte)((ulong)uVar16 >> 0x18);
				bVar20 = auVar30[0xc] & ~bVar23 | (byte)((ulong)uVar16 >> 0x20);
				bVar21 = auVar30[0xd] & ~bVar23 | (byte)((ulong)uVar16 >> 0x28);
				bVar22 = auVar30[0xe] & ~bVar23 | (byte)((ulong)uVar16 >> 0x30);
				bVar23 = auVar30[0xf] & ~bVar23 | (byte)((ulong)uVar16 >> 0x38);
				uVar16 = CONCAT17(bVar23,CONCAT16(bVar22,CONCAT15(bVar21,CONCAT14(bVar20,CONCAT13(bVar19, CONCAT12(bVar18,CONCAT11(bVar17,bVar15)))))));
				uVar24 = CONCAT44((int)((ulong)uVar24 >> 0x20) + 2,(int)uVar24 + 2);
			} while (lVar4 != 0);
			uVar28 = CONCAT17(bVar14 | bVar23, CONCAT16(bVar13 | bVar22, CONCAT15(bVar12 | bVar21, CONCAT14(bVar11 | bVar20, CONCAT13(bVar10 | bVar19, CONCAT12(bVar9 | bVar18, CONCAT11(bVar8 | bVar17, bVar6 | bVar15)))))));
			uVar5 = this.slicedBits | uVar28;
			if (hit.kind != 2) {
				uVar5 = this.slicedBits & (uVar28 ^ 0xffffffffffffffff);
			}
			this.slicedBits = uVar5;
		}
		if (mask == 0) {
			this.slicedBits = 0;
		}
		this.pendingHit = *hit;
		Wardraft_Combat_Gore_GoreHeadView.Apply(this,mask,force,method_00);
		(this.pendingHit).kind = 0;
		(this.pendingHit).energy = 0;
		(this.pendingHit).px = 0;
		(this.pendingHit).py = 0;
		(this.pendingHit).pz = 0;
		(this.pendingHit).dx = 0;
		(this.pendingHit).dy = 0;
		(this.pendingHit).dz = 0;
		return;
	}

	public void Apply(ulong mask, bool force = False)
	{
		byte bVar1;
		bool bVar2;
		bool bVar3;
		bool decap;
		bool obliterated;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_GameObject_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar8;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar9;
		UnityEngine_Vector3_StaticFields *pUVar11;
		System_Action_GoreHeadView__ulong__o *pSVar12;
		Wardraft_Combat_Gore_GoreHit_o *__this_01;
		ulonglong headBefore;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Object_o *pUVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		Wardraft_Combat_Gore_GoreHit_o WStack_98;
		UnityEngine_Mesh_array **ppUVar10;

		method_00 = this;
		if ((!force) && (this._Shown_k__BackingField == mask)) {
			return;
		}
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (bVar2) {
			return;
		}
		pUVar14 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar2) {
			return;
		}
		this._Shown_k__BackingField = mask;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,mask,pMVar8);
		iVar6 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		iVar6 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(mask,iVar6);
		if (iVar6 != 0) {
			mask = 0;
		}
		this.drawSide = iVar6;
		if (mask == 0) {
			this._ShotOff_k__BackingField = false;
		LAB_02c36408:
			bVar3 = false;
			bVar2 = false;
			this._ShownVisual_k__BackingField = mask;
			this.lastHeadVisual = mask;
		}
		else {
			bVar2 = this._ShotOff_k__BackingField;
			method_02 = extraout_x1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_00;
			}
			bVar3 = Wardraft_Combat_Gore_GoreHeadView.WholeHeadGone(mask,method_02);
			this._ShotOff_k__BackingField = bVar3;
			if (!bVar3) goto LAB_02c36408;
			if ((bVar2 == false) || (force)) {
				headBefore = this.lastHeadVisual;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				mask = Wardraft_Combat_Gore_GoreHeadView.ShotOffVisual(headBefore,&this.pendingHit,pMVar8);
				bVar3 = false;
				this._ShownVisual_k__BackingField = mask;
				bVar5 = this._ShotOff_k__BackingField != false;
				if ((bVar2 == true) || (this._ShotOff_k__BackingField == false)) {
					bVar2 = false;
				}
				else {
					bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&this.pendingHit);
					if (!bVar2) goto LAB_02c363fc;
					bVar1 = (this.pendingHit).kind;
					bVar3 = bVar5;
					if (bVar1 == 1) {
						bVar2 = true;
					}
					else {
						bVar2 = bVar1 == 4 || bVar1 == 6;
					}
				}
			}
			else {
				mask = this._ShownVisual_k__BackingField;
				bVar5 = false;
		LAB_02c363fc:
				bVar2 = false;
				bVar3 = bVar5;
			}
		}
		__this_01 = &this.pendingHit;
		WStack_98 = *__this_01;
		if (mask == 0) {
			iVar6 = this.drawSide;
			if (iVar6 == 0) {
				bVar5 = false;
			}
			else {
				if (a == null) goto LAB_02c36a68;
				if (iVar6 - 3U < 2) {
					ppUVar10 = &a.halfFront;
		LAB_02c36504:
					pUVar9 = *ppUVar10;
				}
				else {
					if (iVar6 == 1) {
						ppUVar10 = &a.halfLeft;
						goto LAB_02c36504;
					}
					if (iVar6 == 2) {
						ppUVar10 = &a.halfRight;
						goto LAB_02c36504;
					}
					pUVar9 = 0x0;
				}
				bVar5 = pUVar9 != 0x0;
			}
		}
		else {
			bVar5 = true;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(mask);
		if (bVar5) {
			method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
			if (bVar4) goto LAB_02c36574;
			pMVar8 = extraout_x1_01;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_03;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_05;
				}
				iVar6 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_07;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar6 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (obliterated) {
		LAB_02c36650:
				pUVar14 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
				if (bVar5) {
					if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
					UnityEngine_GameObject.SetActive(pUVar7,false);
					this.dropping = false;
					this.flying = false;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
					if (__this_00 == null) goto LAB_02c36a68;
					System_Collections_Generic_List<object>.Remove(__this_00,this,  Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				}
			}
			else {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar8);
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,a,mask,bVar5,decap,obliterated,in_x6);
			pMVar8 = extraout_x1_02;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar8);
			if (obliterated) goto LAB_02c36650;
		}
		if (bVar3) {
			pUVar14 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar3) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) goto LAB_02c36a68;
				bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if ((bVar3) && (bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(__this_01), bVar3)) {
					pUVar13 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar3) {
						pUVar13 = this.headBone;
						UVar23 = Wardraft_Combat_Gore_GoreHit.get_Direction(__this_01);
						if (pUVar13 == null) goto LAB_02c36a68;
						UVar23 = UnityEngine_Transform.TransformDirection(pUVar13,UVar23.x,UVar23.y,UVar23.z);
						fVar19 = UVar23.z;
						fVar18 = UVar23.y;
						fVar17 = UVar23.x;
						pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar22 = (pUVar11.upVector).x;
						fVar21 = (pUVar11.upVector).y;
						fVar20 = (pUVar11.upVector).z;
						fVar15 = fVar20 * fVar20 + fVar22 * fVar22 + fVar21 * fVar21;
						if (UnityEngine_Mathf.Epsilon <= fVar15) {
							fVar16 = fVar19 * fVar20 + fVar17 * fVar22 + fVar18 * fVar21;
							fVar17 = fVar17 - (fVar22 * fVar16) / fVar15;
							fVar18 = fVar18 - (fVar21 * fVar16) / fVar15;
							fVar19 = fVar19 - (fVar20 * fVar16) / fVar15;
						}
						fVar20 = fVar17 * fVar17 + fVar18 * fVar18 + fVar19 * fVar19;
						if (1e-06 < fVar20) {
							pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar22 = (pUVar11.upVector).x;
							fVar21 = (pUVar11.upVector).y;
							fVar15 = (pUVar11.upVector).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar20 = SQRT(fVar20);
							if (fVar20 <= 1e-05) {
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar17 = (pUVar11.zeroVector).x;
								fVar18 = (pUVar11.zeroVector).y;
								fVar19 = (pUVar11.zeroVector).z;
							}
							else {
								fVar17 = fVar17 / fVar20;
								fVar18 = fVar18 / fVar20;
								fVar19 = fVar19 / fVar20;
							}
							(this.flopAxis).x = fVar21 * fVar19 - fVar15 * fVar18;
							(this.flopAxis).y = fVar15 * fVar17 - fVar22 * fVar19;
							(this.flopAxis).z = fVar22 * fVar18 - fVar21 * fVar17;
						}
					}
				}
			}
		}
		if (bVar2) {
			pUVar14 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar2) {
				if ((this.looseBody == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.looseBody), pUVar7 == null)) {
		LAB_02c36a68:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar7);
				if (bVar2) {
					pUVar13 = this.headBone;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar8 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar2) {
						Wardraft_Combat_Gore_GoreHeadView.BeginFlight(this,&WStack_98,pMVar8);
					}
				}
			}
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar12 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
		if (pSVar12 != null) {
			(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,this,mask,pSVar12.method);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_DeferredVisuals()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DeferredVisuals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = value;
		return;
	}

	public bool get_VisualPending()
	{
		return this.visualPending;
	}

	private static bool TakeBudget()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_Gore_GoreHeadView_c *pWVar3;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar4;
		long lVar5;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if (bVar1) {
			iVar2 = UnityEngine_Time.get_frameCount();
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			pWVar4 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if (iVar2 != pWVar4.budgetFrame) {
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
					pWVar4 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
				}
				pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				pWVar4.budgetFrame = iVar2;
				pWVar4.budgetCount = 0;
				pWVar4.budgetTicks = 0;
			}
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar3);
				pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			}
			pWVar4 = pWVar3.static_fields;
			if (0 < pWVar4.budgetCount) {
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar3);
					pWVar4 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
					pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				}
				lVar5 = pWVar4.budgetTicks;
				if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
					pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
				}
				if ((double)pWVar4.CombineBudgetMs <= ((double)lVar5 * 1000.0) / (double)System_Diagnostics_Stopwatch.Frequency) {
					return false;
				}
			}
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar3);
				pWVar3 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			}
			pWVar3.static_fields.budgetCount = pWVar3.static_fields.budgetCount + 1;
		}
		return true;
	}

	private void Update()
	{
		UnityEngine_SkinnedMeshRenderer_o *__this_00;
		int iVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		longlong lVar6;
		UnityEngine_Material_array *value;
		longlong lVar7;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		UnityEngine_Mesh_array **ppUVar9;
		long lVar10;
		UnityEngine_Object_o *pUVar11;
		MethodInfo *method_03;
		uint uVar12;
		UnityEngine_SkinnedMeshRenderer_o *__this_01;

		method_00 = this;
		if (this.visualPending == false) {
			return;
		}
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(a,null);
		if (bVar3) {
		LAB_02c3f0f8:
			this.visualPending = false;
			return;
		}
		pUVar11 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar3) goto LAB_02c3f0f8;
		method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
		if (!bVar3) {
			return;
		}
		method_03 = this._ShownVisual_k__BackingField;
		if (method_03 == null) {
			iVar1 = this.drawSide;
			if (iVar1 == 0) {
		LAB_02c3f16c:
				uVar12 = 0;
			}
			else {
				if (iVar1 - 3U < 2) {
					ppUVar9 = &a.halfFront;
				}
				else if (iVar1 == 1) {
					ppUVar9 = &a.halfLeft;
				}
				else {
					if (iVar1 != 2) goto LAB_02c3f16c;
					ppUVar9 = &a.halfRight;
				}
				uVar12 = (uint)(*ppUVar9 != null);
			}
		}
		else {
			uVar12 = 1;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Combat_Gore_HeadGore.Decapitated((ulonglong)method_03);
		bVar4 = Wardraft_Combat_Gore_HeadGore.Obliterated((ulonglong)method_03);
		pMVar8 = (ulong)uVar12;
		this.visualPending = false;
		if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar6 = System_Diagnostics_Stopwatch.GetTimestamp();
		__this_01 = this.body;
		if (uVar12 == 0) {
		LAB_02c3bce8:
			if (__this_01 == null) goto LAB_02c3bf6c;
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(__this_01,this.originalBody);
			if (uVar12 != 0) goto LAB_02c3bd00;
			this.pieceCount = 0;
			this._ShownTriangles_k__BackingField = 0;
		}
		else {
			if (a == null) goto LAB_02c3bf6c;
			pUVar11 = a.goreBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
			__this_00 = __this_01;
			if ((bVar2 & uVar12) == 0) {
				__this_00 = 0x0;
			}
			if (bVar2 == 0) goto LAB_02c3bce8;
			if (__this_00 == null) goto LAB_02c3bf6c;
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(__this_00,a.goreBody);
		LAB_02c3bd00:
			Wardraft_Combat_Gore_GoreHeadView.Combine(this,a,(ulonglong)method_03,pMVar8);
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.MaterialsChanged(this,method_02);
			pMVar8 = extraout_x1;
			if (bVar2) {
				value = Wardraft_Combat_Gore_GoreHeadView.Materials(this,a,method_03);
				pUVar11 = this.piecesRenderer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar2) {
					if (this.piecesRenderer == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.piecesRenderer,value);
				}
				pUVar11 = this.stumpHead;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar2) {
					if (this.stumpHead == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.stumpHead,value);
				}
				pUVar11 = this.stumpBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
				pMVar8 = extraout_x1_00;
				if (bVar2) {
					if (this.stumpBody == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.stumpBody,value);
					pMVar8 = extraout_x1_01;
				}
			}
			Wardraft_Combat_Gore_GoreHeadView.ApplyMaskTint(this,pMVar8);
		}
		pUVar11 = this.piecesRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar2) {
			if (uVar12 == 0) {
				bVar2 = false;
			}
			else {
				bVar2 = 0 < this.pieceCount;
			}
			if (this.piecesRenderer == null) goto LAB_02c3bf6c;
			UnityEngine_Renderer.set_enabled(this.piecesRenderer,bVar2);
		}
		pUVar11 = this.stumpBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar2) {
			if (this.stumpBody == null) goto LAB_02c3bf6c;
			UnityEngine_Renderer.set_enabled(this.stumpBody,(bool)((bVar3 || bVar4) & (byte)uVar12));
		}
		pUVar11 = this.stumpHead;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar2) {
			if (this.stumpHead == null) {
		LAB_02c3bf6c:
				ThrowNullReferenceException();
			}
			UnityEngine_Renderer.set_enabled(this.stumpHead, (bool)((byte)uVar12 & bVar3 & (bVar4 ^ 0xffU)));
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_Gore_GoreHeadView.budgetFrame;
		iVar5 = UnityEngine_Time.get_frameCount();
		if (iVar1 == iVar5) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar10 = Wardraft_Combat_Gore_GoreHeadView.budgetTicks;
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Diagnostics_Stopwatch_TypeInfo);
			}
			lVar7 = System_Diagnostics_Stopwatch.GetTimestamp();
			Wardraft_Combat_Gore_GoreHeadView.budgetTicks = (lVar10 - lVar6) + lVar7;
		}
		return;
	}

	private void CommitVisual(GoreHeadAsset a, ulong mask, bool any, bool decap, bool obliterated)
	{
		UnityEngine_SkinnedMeshRenderer_o *__this_00;
		int iVar1;
		bool bVar2;
		int iVar3;
		longlong lVar4;
		UnityEngine_Material_array *value;
		longlong lVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar6;
		long lVar7;
		UnityEngine_SkinnedMeshRenderer_o *__this_01;
		UnityEngine_Object_o *pUVar8;

		pMVar6 = (ulong)any;
		this.visualPending = false;
		if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar4 = System_Diagnostics_Stopwatch.GetTimestamp();
		__this_01 = this.body;
		if (any) {
			if (a == null) goto LAB_02c3bf6c;
			pUVar8 = a.goreBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
			__this_00 = __this_01;
			if (!bVar2 || !any) {
				__this_00 = 0x0;
			}
			if (!bVar2) goto LAB_02c3bce8;
			if (__this_00 == null) goto LAB_02c3bf6c;
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(__this_00,a.goreBody);
		LAB_02c3bd00:
			Wardraft_Combat_Gore_GoreHeadView.Combine(this,a,mask,pMVar6);
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.MaterialsChanged(this,method_00);
			pMVar6 = extraout_x1;
			if (bVar2) {
				value = Wardraft_Combat_Gore_GoreHeadView.Materials(this,a,mask);
				pUVar8 = this.piecesRenderer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar2) {
					if (this.piecesRenderer == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.piecesRenderer,value);
				}
				pUVar8 = this.stumpHead;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar2) {
					if (this.stumpHead == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.stumpHead,value);
				}
				pUVar8 = this.stumpBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				pMVar6 = extraout_x1_00;
				if (bVar2) {
					if (this.stumpBody == null) goto LAB_02c3bf6c;
					UnityEngine_Renderer.set_sharedMaterials(this.stumpBody,value);
					pMVar6 = extraout_x1_01;
				}
			}
			Wardraft_Combat_Gore_GoreHeadView.ApplyMaskTint(this,pMVar6);
		}
		else {
		LAB_02c3bce8:
			if (__this_01 == null) goto LAB_02c3bf6c;
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(__this_01,this.originalBody);
			if (any) goto LAB_02c3bd00;
			this.pieceCount = 0;
			this._ShownTriangles_k__BackingField = 0;
		}
		pUVar8 = this.piecesRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (any) {
				bVar2 = 0 < this.pieceCount;
			}
			else {
				bVar2 = false;
			}
			if (this.piecesRenderer == null) goto LAB_02c3bf6c;
			UnityEngine_Renderer.set_enabled(this.piecesRenderer,bVar2);
		}
		pUVar8 = this.stumpBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (this.stumpBody == null) goto LAB_02c3bf6c;
			UnityEngine_Renderer.set_enabled(this.stumpBody,(decap || obliterated) && any);
		}
		pUVar8 = this.stumpHead;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (this.stumpHead == null) {
		LAB_02c3bf6c:
				ThrowNullReferenceException();
			}
			UnityEngine_Renderer.set_enabled(this.stumpHead, (bool)((any && decap) & (obliterated ^ 0xffU)));
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_Gore_GoreHeadView.budgetFrame;
		iVar3 = UnityEngine_Time.get_frameCount();
		if (iVar1 == iVar3) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar7 = Wardraft_Combat_Gore_GoreHeadView.budgetTicks;
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Diagnostics_Stopwatch_TypeInfo);
			}
			lVar5 = System_Diagnostics_Stopwatch.GetTimestamp();
			Wardraft_Combat_Gore_GoreHeadView.budgetTicks = (lVar7 - lVar4) + lVar5;
		}
		return;
	}

	private void Detach() { /* the decompiler could not read this method */ }

	public bool get_Dropping()
	{
		return this.dropping;
	}

	public Vector3 get_DropStart()
	{
		return this.dropFrom;
	}

	private void SeatDrop()
	{
		int layerMask;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		uint layer2;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Quaternion_o UVar10;
		UnityEngine_RaycastHit_o UStack_a0;

		UStack_a0.m_UV.y = 0.0;
		UStack_a0.m_Collider = 0;
		UStack_a0.m_UV.x = 0.0;
		UStack_a0.m_Point.z = 0.0;
		UStack_a0.m_Normal.x = 0.0;
		UStack_a0.m_Point.x = 0.0;
		UStack_a0.m_Point.y = 0.0;
		UStack_a0.m_FaceID = 0;
		UStack_a0.m_Distance = 0.0;
		UStack_a0.m_Normal.y = 0.0;
		UStack_a0.m_Normal.z = 0.0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		if (Wardraft_Combat_Gore_GoreHeadView.worldMask == 0) {
			layer2 = 0;
			do {
				if (layer2 != 10) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(10,layer2);
					if (!bVar1) {
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreHeadView.worldMask = Wardraft_Combat_Gore_GoreHeadView.worldMask | 1 << (ulong)(layer2 & 0x1f);
					}
				}
				layer2 = layer2 + 1;
			} while (layer2 != 0x20);
		}
		if (this.headBone != null) {
			UVar8 = UnityEngine_Transform.get_position(this.headBone);
			pUVar2 = this.headBone;
			(this.dropFrom).x = UVar8.x;
			(this.dropFrom).y = UVar8.y;
			(this.dropFrom).z = UVar8.z;
			if (pUVar2 != null) {
				UVar10 = UnityEngine_Transform.get_rotation(pUVar2);
				(this.dropRot).x = UVar10.x;
				(this.dropRot).y = UVar10.y;
				(this.dropRot).z = UVar10.z;
				(this.dropRot).w = UVar10.w;
				fVar5 = UnityEngine_Time.get_time();
				fVar6 = (this.dropFrom).z;
				this.dropAt = fVar5;
				(this.lastNeck).z = fVar6;
				fVar6 = (this.dropFrom).y;
				(this.lastNeck).x = (this.dropFrom).x;
				(this.lastNeck).y = fVar6;
				pUVar2 = this.headBone;
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar2 != null) {
					pWVar3 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					UVar8 = UnityEngine_Transform.TransformPoint(pUVar2,(pWVar3.Center).x,(pWVar3.Center).y,(pWVar3.Center).z);
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar6 = (pUVar4.upVector).x;
					fVar5 = (pUVar4.upVector).y;
					fVar7 = (pUVar4.upVector).z;
					if (cRam0000000005e09130 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09130 = '\x01';
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					UVar9 = pUVar4.downVector;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					layerMask = Wardraft_Combat_Gore_GoreHeadView.worldMask;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					origin.y = UVar8.y + fVar5 * 0.05;
					origin.x = UVar8.x + fVar6 * 0.05;
					origin.z = UVar8.z + fVar7 * 0.05;
					bVar1 = UnityEngine_Physics.Raycast(origin,UVar9,&UStack_a0,40.0,layerMask,1);
					fVar6 = 0.0;
					if (bVar1) {
						UVar9 = UnityEngine_RaycastHit.get_point(&UStack_a0);
						fVar6 = UVar8.y - (UVar9.y + 0.085);
						if (fVar6 <= 0.0) {
							fVar6 = 0.0;
						}
					}
					this.restDrop = fVar6;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Place(Vector3 p, Quaternion r)
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Rigidbody_o *pUVar1;

		if ((this.looseBody != null) && (__this_00 = UnityEngine_Component.get_transform(this.looseBody), __this_00 != null)) {
			UnityEngine_Transform.SetPositionAndRotation(__this_00,p,r);
			if (this.looseBody != null) {
				UnityEngine_Rigidbody.set_position(this.looseBody,p);
				pUVar1 = this.looseBody;
				if (pUVar1 != null) {
					if (pcRam0000000005e1c5a0 == (code *)0x0) {
						pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
					}
					(*pcRam0000000005e1c5a0)(pUVar1,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SettleAtFinalPose()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;

		x = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (bVar1) {
				fVar2 = UnityEngine_Time.get_time();
				this.settleAt = fVar2 + 0.4;
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_Settles()
	{
		return this._Settles_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Settles(int value)
	{
		this._Settles_k__BackingField = value;
		return;
	}

	private void Settle()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *x_00;

		this.settleAt = -1.0;
		x = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (bVar1) {
				x_00 = this.headBone;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					this._Settles_k__BackingField = this._Settles_k__BackingField + 1;
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_RolledOffBodies()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._RolledOffBodies_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RolledOffBodies(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._RolledOffBodies_k__BackingField = value;
		return;
	}

	private void ClearOfBodies()
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Collider_array *pUVar9;
		ulong uVar10;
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
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o direction;
		float fStack_11c;
		UnityEngine_Bounds_o UStack_118;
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
		if (((0.0 <= this.clearUntil) && (fVar11 = UnityEngine_Time.get_time(), fVar11 <= this.clearUntil)) && (fVar11 = UnityEngine_Time.get_time(), this.nextClear <= fVar11)) {
			pUVar8 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (!bVar2) {
				if ((this.looseBody == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.looseBody), __this_00 == null)) goto LAB_02c403c0;
				bVar2 = UnityEngine_GameObject.get_activeSelf(__this_00);
				if (bVar2) {
					if (this.clearGlides < 3) {
						fVar11 = UnityEngine_Time.get_time();
						this.nextClear = fVar11 + 0.15;
						if (this.looseBody != null) {
							pUVar4 = UnityEngine_Component.get_transform(this.looseBody);
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
							}
							if (pUVar4 != null) {
								pWVar5 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar24 = UnityEngine_Transform.TransformPoint(pUVar4,(pWVar5.Center).x,(pWVar5.Center).y,(pWVar5.Center).z);
								fVar13 = UVar24.z;
								fVar11 = UVar24.x;
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar9 = Wardraft_Combat_Gore_GoreHeadView.clearHits;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Physics_TypeInfo);
								}
								uVar3 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar24,0.08925,pUVar9,0x4000,1);
								if (uVar3 == 0) {
									return;
								}
								fVar21 = (UnityEngine_Vector3.zeroVector).x;
								fVar22 = (UnityEngine_Vector3.zeroVector).z;
								if (0 < (int)uVar3) {
									uVar10 = 0;
									do {
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar9 = Wardraft_Combat_Gore_GoreHeadView.clearHits;
										if (pUVar9 == null) goto LAB_02c403c0;
										pUVar8 = pUVar9[uVar10];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
										if (!bVar2) {
											if (pUVar8 == null) goto LAB_02c403c0;
											UnityEngine_Collider.get_bounds(&UStack_118,pUVar8);
											fVar20 = fVar11 - UStack_118.m_Center.x;
											fVar18 = fVar13 - UStack_118.m_Center.z;
											fVar19 = fVar20 * fVar20 + 0.0 + fVar18 * fVar18;
											if (1e-06 < fVar19) {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar19 = SQRT(fVar19);
												if (fVar19 <= 1e-05) {
													fVar20 = (UnityEngine_Vector3.zeroVector).x;
													fVar18 = (UnityEngine_Vector3.zeroVector).z;
												}
												else {
													fVar20 = fVar20 / fVar19;
													fVar18 = fVar18 / fVar19;
												}
												fVar21 = fVar21 + fVar20;
												fVar22 = fVar22 + fVar18;
											}
										}
										uVar10 = uVar10 + 1;
									} while (uVar3 != uVar10);
								}
								fVar20 = 0.0;
								if (fVar22 * fVar22 + fVar21 * fVar21 + 0.0 < 0.0001) {
									if ((this.looseBody == null) || (pUVar4 = UnityEngine_Component.get_transform(this.looseBody), pUVar4 == null)) goto LAB_02c403c0;
									UVar25 = UnityEngine_Transform.get_right(pUVar4);
									fVar22 = UVar25.z;
									fVar20 = UVar25.y;
									fVar21 = UVar25.x;
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar23 = (pUVar6.upVector).x;
									fVar18 = (pUVar6.upVector).y;
									fVar19 = (pUVar6.upVector).z;
									fVar12 = fVar19 * fVar19 + fVar23 * fVar23 + fVar18 * fVar18;
									if (UnityEngine_Mathf.Epsilon <= fVar12) {
										fVar14 = fVar22 * fVar19 + fVar21 * fVar23 + fVar20 * fVar18;
										fVar21 = fVar21 - (fVar23 * fVar14) / fVar12;
										fVar20 = fVar20 - (fVar18 * fVar14) / fVar12;
										fVar22 = fVar22 - (fVar19 * fVar14) / fVar12;
									}
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar19 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21);
								if (fVar19 <= 1e-05) {
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar21 = (pUVar6.zeroVector).x;
									fVar20 = (pUVar6.zeroVector).y;
									fVar22 = (pUVar6.zeroVector).z;
								}
								else {
									fVar21 = fVar21 / fVar19;
									fVar20 = fVar20 / fVar19;
									fVar22 = fVar22 / fVar19;
								}
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar7 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
								fVar19 = pWVar7.ClearStep;
								if (cRam0000000005e09137 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09137 = '\x01';
									pWVar7 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
								}
								iVar1 = pWVar7.worldMask;
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar6.upVector).x;
								fVar23 = (pUVar6.upVector).y;
								fVar12 = (pUVar6.upVector).z;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar25.y = UVar24.y + fVar23 * 0.02;
								UVar25.x = fVar11 + fVar18 * 0.02;
								UVar25.z = fVar13 + fVar12 * 0.02;
								direction.y = fVar20;
								direction.x = fVar21;
								direction.z = fVar22;
								bVar2 = UnityEngine_Physics.SphereCast(UVar25,0.068,direction,&UStack_d0,fVar19,iVar1,1);
								if (bVar2) {
									fVar19 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
									fVar19 = fVar19 + -0.01;
									if (fVar19 <= 0.0) {
										fVar19 = 0.0;
									}
								}
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar6.upVector).x;
								fVar23 = (pUVar6.upVector).y;
								fVar12 = (pUVar6.upVector).z;
								if (cRam0000000005e09130 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09130 = '\x01';
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								}
								fVar11 = fVar11 + fVar21 * fVar19;
								fStack_11c = UVar24.y + fVar20 * fVar19;
								fVar13 = fVar13 + fVar22 * fVar19;
								UVar24 = pUVar6.downVector;
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar1 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Physics_TypeInfo);
								}
								origin.y = fStack_11c + fVar23 * 0.4;
								origin.x = fVar11 + fVar18 * 0.4;
								origin.z = fVar13 + fVar12 * 0.4;
								bVar2 = UnityEngine_Physics.Raycast(origin,UVar24,&UStack_100,1.5,iVar1,1);
								if (bVar2) {
									UVar24 = UnityEngine_RaycastHit.get_point(&UStack_100);
									fStack_11c = UVar24.y + 0.08075;
								}
								if (this.looseBody != null) {
									UVar26 = UnityEngine_Rigidbody.get_rotation(this.looseBody);
									fVar14 = UVar26.w;
									fVar12 = UVar26.z;
									fVar23 = UVar26.y;
									fVar18 = UVar26.x;
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar15 = (pUVar6.upVector).x;
									fVar16 = (pUVar6.upVector).y;
									fVar17 = (pUVar6.upVector).z;
									UVar24.x = fVar22 * fVar16 - fVar20 * fVar17;
									UVar24.y = fVar21 * fVar17 - fVar22 * fVar15;
									UVar24.z = fVar20 * fVar15 - fVar21 * fVar16;
									UVar26 = UnityEngine_Quaternion.AngleAxis((fVar19 / 0.085) * 57.29578,UVar24);
									fVar19 = UVar26.w;
									fVar20 = UVar26.z;
									fVar22 = UVar26.y;
									fVar21 = UVar26.x;
									fVar16 = (fVar12 * fVar22 + fVar18 * fVar19 + fVar14 * fVar21) - fVar23 * fVar20;
									fVar17 = (fVar18 * fVar20 + fVar23 * fVar19 + fVar14 * fVar22) - fVar12 * fVar21;
									fVar15 = (fVar23 * fVar21 + fVar12 * fVar19 + fVar14 * fVar20) - fVar18 * fVar22;
									fVar21 = ((fVar14 * fVar19 - fVar18 * fVar21) - fVar23 * fVar22) - fVar12 * fVar20;
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar26.y = fVar17;
									UVar26.x = fVar16;
									UVar26.w = fVar21;
									UVar26.z = fVar15;
									UVar24 = UnityEngine_Quaternion.op_Multiply(UVar26,Wardraft_Combat_Gore_HeadGore. Center);
									pUVar8 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
									if (bVar2) {
										fVar22 = fStack_11c - UVar24.y;
										UVar24 = UnityEngine_RaycastHit.get_point(&UStack_100);
										if (fVar22 < UVar24.y + 0.012) {
											UVar24 = UnityEngine_RaycastHit.get_point(&UStack_100);
											fStack_11c = fStack_11c + ((UVar24.y + 0.012) - fVar22);
										}
									}
									if (this.looseBody != null) {
										UVar24 = UnityEngine_Rigidbody.get_position(this.looseBody);
										(this.glideFromP).x = UVar24.x;
										(this.glideFromP).y = UVar24.y;
										(this.glideFromP).z = UVar24.z;
										(this.glideFromQ).x = fVar18;
										(this.glideFromQ).y = fVar23;
										(this.glideFromQ).z = fVar12;
										(this.glideFromQ).w = fVar14;
										if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										rotation.y = fVar17;
										rotation.x = fVar16;
										rotation.w = fVar21;
										rotation.z = fVar15;
										UVar24 = UnityEngine_Quaternion.op_Multiply(rotation,Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields .Center);
										(this.glideToQ).x = fVar16;
										(this.glideToQ).y = fVar17;
										(this.glideToQ).z = fVar15;
										(this.glideToP).x = fVar11 - UVar24.x;
										(this.glideToQ).w = fVar21;
										(this.glideToP).y = fStack_11c - UVar24.y;
										(this.glideToP).z = fVar13 - UVar24.z;
										fVar11 = UnityEngine_Time.get_time();
										this.glideAt = fVar11;
										this.gliding = true;
										fVar11 = UnityEngine_Time.get_time();
										this.nextClear = fVar11 + 0.3 + 0.05;
										this.clearGlides = this.clearGlides + 1;
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Combat_Gore_GoreHeadView. _RolledOffBodies_k__BackingField;
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Combat_Gore_GoreHeadView. _RolledOffBodies_k__BackingField = iVar1 + 1;
										return;
									}
								}
							}
						}
		LAB_02c403c0:
						ThrowNullReferenceException();
					}
					this.clearUntil = -1.0;
				}
			}
		}
		return;
	}

	private void StepDrop()
	{
		uint uVar1;
		float *pfVar2;
		float *pfVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		UnityEngine_Vector3_c *pUVar11;
		bool bVar12;
		Wardraft_Combat_Gore_GoreFx_o *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *pMVar15;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *method_05;
		UnityEngine_Vector3_array *pUVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar18;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar19;
		float *pfVar20;
		System_Single_array *pSVar21;
		UnityEngine_Quaternion_array *pUVar22;
		UnityEngine_Vector3_o *pUVar23;
		UnityEngine_Vector3_array *pUVar24;
		float *pfVar25;
		UnityEngine_Object_o *pUVar26;
		float fVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		undefined4 uVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		undefined8 in_d7;
		undefined4 uVar35;
		undefined4 uVar36;
		float fVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		float fVar45;
		float fVar46;
		undefined4 uVar47;
		float fVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o UVar60;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar61;
		UnityEngine_Vector3_o UVar62;
		UnityEngine_Quaternion_o UVar63;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o r;

		if ((0.0 < this.settleAt) && (fVar27 = UnityEngine_Time.get_time(), method = method_00, this.settleAt <= fVar27)) {
			Wardraft_Combat_Gore_GoreHeadView.Settle(this,method_00);
			method = extraout_x1_00;
		}
		if (this.flying == false) {
			if ((this.gliding != false) || ((this.dropping == false && (Wardraft_Combat_Gore_GoreHeadView.ClearOfBodies(this,method), this.gliding != false)))) {
				pUVar26 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pUVar26,null);
				if (bVar12) {
					fVar27 = UnityEngine_Time.get_time();
					fVar37 = (fVar27 - this.glideAt) / 0.3;
					fVar27 = fVar37;
					if (1.0 < fVar37) {
						fVar27 = 1.0;
					}
					if (fVar37 < 0.0) {
						fVar27 = 0.0;
					}
					uVar54 = (this.glideToP).x;
					uVar56 = (this.glideToP).y;
					uVar58 = (this.glideFromP).x;
					uVar59 = (this.glideFromP).y;
					fVar45 = (this.glideToP).z;
					fVar29 = (this.glideFromP).z;
					fVar40 = fVar27 * fVar27 * (3.0 - (fVar27 + fVar27));
					fVar37 = fVar40;
					if (1.0 < fVar40) {
						fVar37 = 1.0;
					}
					UVar63.y = (this.glideFromQ).y;
					uVar7 = (this.glideFromQ).z;
					uVar8 = (this.glideFromQ).w;
					UVar63.w = (float)uVar8;
					UVar63.z = (float)uVar7;
					uVar9 = (this.glideToQ).x;
					uVar10 = (this.glideToQ).y;
					b.y = (float)uVar10;
					b.x = (float)uVar9;
					b.z = (this.glideToQ).z;
					if (fVar40 < 0.0) {
						fVar37 = 0.0;
					}
					b.w = (this.glideToQ).w;
					p.y = (float)uVar59 + ((float)uVar56 - (float)uVar59) * fVar37;
					p.x = (float)uVar58 + ((float)uVar54 - (float)uVar58) * fVar37;
					UVar63.x = (this.glideFromQ).x;
					UVar63 = UnityEngine_Quaternion.Slerp(UVar63,b,fVar40);
					p.z = fVar29 + (fVar45 - fVar29) * fVar37;
					Wardraft_Combat_Gore_GoreHeadView.Place(this,p,UVar63,method_01);
					if (fVar27 < 1.0) {
						return;
					}
					this.gliding = false;
					return;
				}
			}
			if (this.dropping != false) {
				pUVar26 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Equality(pUVar26,null);
				if (bVar12) {
					return;
				}
				pUVar14 = this.headBone;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pUVar14,null);
				if (bVar12) {
					if (this.headBone == null) goto LAB_02c40840;
					UVar60 = UnityEngine_Transform.get_position(this.headBone);
					fVar27 = UVar60.x - (this.lastNeck).x;
					fVar37 = UVar60.y - (this.lastNeck).y;
					fVar40 = UVar60.z - (this.lastNeck).z;
					if (2.25 < fVar27 * fVar27 + fVar37 * fVar37 + fVar40 * fVar40) {
						Wardraft_Combat_Gore_GoreHeadView.SeatDrop(this,method_02);
					}
				}
				pUVar14 = this.headBone;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pUVar14,null);
				if (bVar12) {
					if (this.headBone == null) {
		LAB_02c40840:
						ThrowNullReferenceException();
					}
					UVar60 = UnityEngine_Transform.get_position(this.headBone);
					(this.lastNeck).x = UVar60.x;
					(this.lastNeck).y = UVar60.y;
					(this.lastNeck).z = UVar60.z;
				}
				fVar37 = UnityEngine_Time.get_time();
				fVar27 = this.restDrop;
				fVar37 = fVar37 - this.dropAt;
				fVar40 = fVar37 * fVar37 * 4.905;
				fVar37 = (fVar37 - SQRT((fVar27 + fVar27) / 9.81)) / 0.35;
				if (fVar40 <= fVar27) {
					fVar27 = fVar40;
				}
				fVar40 = fVar37;
				if (1.0 < fVar37) {
					fVar40 = 1.0;
				}
				if (fVar37 < 0.0) {
					fVar40 = 0.0;
				}
				UVar63 = UnityEngine_Quaternion.AngleAxis((1.0 - (1.0 - fVar40) * (1.0 - fVar40)) * 35.0,this.flopAxis);
				fVar32 = UVar63.w;
				fVar29 = UVar63.z;
				fVar45 = UVar63.y;
				fVar37 = UVar63.x;
				fVar34 = (this.dropRot).x;
				fVar30 = (this.dropRot).y;
				fVar46 = (this.dropRot).w;
				fVar48 = (this.dropRot).z;
				uVar47 = (this.dropFrom).x;
				uVar50 = (this.dropFrom).y;
				fVar33 = (this.dropFrom).z;
				pMVar15 = extraout_x1_01;
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar28 = (pUVar17.downVector).x;
				uVar31 = (pUVar17.downVector).y;
				p_00.x = (float)uVar47 + (float)uVar28 * fVar27;
				p_00.z = fVar33 + fVar27 * (pUVar17.downVector).z;
				p_00.y = (float)uVar50 + (float)uVar31 * fVar27;
				r.y = (fVar29 * fVar34 + fVar32 * fVar30 + fVar45 * fVar46) - fVar37 * fVar48;
				r.x = (fVar45 * fVar48 + fVar32 * fVar34 + fVar37 * fVar46) - fVar29 * fVar30;
				r.w = ((fVar32 * fVar46 - fVar37 * fVar34) - fVar45 * fVar30) - fVar29 * fVar48;
				r.z = (fVar37 * fVar30 + fVar32 * fVar48 + fVar29 * fVar46) - fVar45 * fVar34;
				Wardraft_Combat_Gore_GoreHeadView.Place(this,p_00,r,pMVar15);
				if (1.0 <= fVar40) {
					this.dropping = false;
				}
			}
			return;
		}
		fVar27 = UnityEngine_Time.get_time();
		uVar4 = this.wallHitFx;
		fVar27 = fVar27 - this.flyAt;
		pMVar15 = extraout_x1_03;
		if ((int)uVar4 < this.wallHitN) {
			do {
				pSVar21 = this.wallHitT;
				if (pSVar21 == null) goto LAB_02c40f9c;
				if ((uint)pSVar21.Length <= uVar4) goto LAB_02c40fa0;
				if (fVar27 < pSVar21[(int)uVar4]) break;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar12 = UnityEngine_Object.op_Inequality(pWVar13,null);
				pMVar15 = extraout_x1_04;
				if (bVar12) {
					pUVar16 = this.wallHitP;
					if (pUVar16 == null) goto LAB_02c40f9c;
					uVar4 = this.wallHitFx;
					if ((uint)pUVar16.Length <= uVar4) goto LAB_02c40fa0;
					pUVar24 = this.wallHitNrm;
					if (pUVar24 == null) goto LAB_02c40f9c;
					if ((uint)pUVar24.Length <= uVar4) goto LAB_02c40fa0;
					UVar60 = pUVar16[(int)uVar4];
					fVar37 = pUVar24[(int)uVar4].x;
					fVar40 = pUVar24[(int)uVar4].y;
					fVar45 = pUVar24[(int)uVar4].z;
					UVar61 = pUVar24[(int)uVar4];
					if (pWVar13 == null) goto LAB_02c40f9c;
					pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar32 = (pUVar17.upVector).x;
					fVar29 = (pUVar17.upVector).y;
					fVar34 = (pUVar17.upVector).z;
					UVar62.y = fVar45 * fVar32 - fVar37 * fVar34;
					UVar62.x = fVar40 * fVar34 - fVar45 * fVar29;
					UVar62.z = fVar37 * fVar29 - fVar40 * fVar32;
					Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar13,UVar60,UVar61,UVar62,(float)in_d7,this.FxOwner,0.13,1);
					pMVar15 = extraout_x1_05;
				}
				uVar4 = this.wallHitFx + 1;
				this.wallHitFx = uVar4;
			} while ((int)uVar4 < this.wallHitN);
		}
		fVar37 = fVar27 / 0.011111111;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar15 = extraout_x1_07;
		}
		uVar4 = 0x80000000;
		if ((float)(int)fVar37 != INFINITY) {
			uVar4 = (int)fVar37;
		}
		if (((this.flyDescendT <= fVar27) && (fVar40 = UnityEngine_Time.get_time(), pMVar15 = extraout_x1_08, this.nextFlightBodyCheck <= fVar40)) && ((int)uVar4 < this.flyN + -1)) {
			fVar40 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar18 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			this.nextFlightBodyCheck = fVar40 + pWVar18.FlightBodyStep;
			pWVar18.FlightBodyChecks = pWVar18.FlightBodyChecks + 1;
			if (this.looseBody == null) goto LAB_02c40f9c;
			pUVar14 = UnityEngine_Component.get_transform(this.looseBody);
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
			}
			if (pUVar14 == null) goto LAB_02c40f9c;
			pWVar19 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar60 = UnityEngine_Transform.TransformPoint(pUVar14,(pWVar19.Center).x,(pWVar19.Center).y,(pWVar19.Center).z);
			fVar29 = UVar60.z;
			fVar45 = UVar60.y;
			fVar40 = UVar60.x;
			pMVar15 = extraout_x1_09;
			if (fVar45 < this.flyStartY - Wardraft_Combat_Gore_GoreHeadView.FlightBodyDrop) {
				UVar61 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar32 = Wardraft_Combat_Gore_GoreHeadView.FlightBodyGround;
				iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Physics.Raycast(UVar60,UVar61,fVar32,iVar5,1);
				pMVar15 = method_03;
				if ((bVar12) && (bVar12 = Wardraft_Combat_Gore_GoreHeadView.InAnyBody(this,UVar60,method_03), pMVar15 = extraout_x1_10, bVar12)) {
					this.flying = false;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar5 = Wardraft_Combat_Gore_GoreHeadView. _FlightsCutOnBody_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreHeadView._FlightsCutOnBody_k__BackingField = iVar5 + 1;
					pUVar26 = this.neckTrail;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pUVar26,null);
					if (bVar12) {
						UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
					}
					if (this.flyLandedFx == false) {
						pUVar11 = UnityEngine_Vector3_TypeInfo;
						pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar27 = (pUVar17.upVector).y;
						fVar37 = (pUVar17.upVector).z;
						(this.flyLandN).x = (pUVar17.upVector).x;
						(this.flyLandN).y = fVar27;
						(this.flyLandN).z = fVar37;
						pUVar17 = pUVar11.static_fields;
						fVar32 = (this.flyRollDir).x;
						fVar37 = (this.flyRollDir).y;
						fVar27 = (this.flyRollDir).z;
						fVar48 = (pUVar17.upVector).x;
						fVar46 = (pUVar17.upVector).y;
						fVar34 = (pUVar17.upVector).z;
						fVar30 = fVar34 * fVar34 + fVar48 * fVar48 + fVar46 * fVar46;
						if (UnityEngine_Mathf.Epsilon <= fVar30) {
							fVar33 = fVar27 * fVar34 + fVar32 * fVar48 + fVar37 * fVar46;
							fVar32 = fVar32 - (fVar48 * fVar33) / fVar30;
							fVar37 = fVar37 - (fVar46 * fVar33) / fVar30;
							fVar27 = fVar27 - (fVar34 * fVar33) / fVar30;
						}
						pfVar2 = &(this.flyRollDir).y;
						pfVar3 = &(this.flyRollDir).z;
						pfVar20 = pfVar2;
						pUVar23 = &this.flyRollDir;
						pfVar25 = pfVar3;
						if (fVar32 * fVar32 + fVar37 * fVar37 + fVar27 * fVar27 <= 0.0001) {
							pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar23 = &pUVar17.forwardVector;
							pfVar20 = &(pUVar17.forwardVector).y;
							pfVar25 = &(pUVar17.forwardVector).z;
						}
						fVar27 = *pfVar20;
						fVar37 = *pfVar25;
						(this.flyRollDir).x = pUVar23.x;
						*pfVar2 = fVar27;
						*pfVar3 = fVar37;
						pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar32 = (pUVar17.upVector).x;
						fVar27 = (pUVar17.upVector).y;
						fVar37 = (pUVar17.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar60 = pUVar17.downVector;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						UVar61.y = fVar45 + fVar27 * 0.05;
						UVar61.x = fVar40 + fVar32 * 0.05;
						UVar61.z = fVar29 + fVar37 * 0.05;
						bVar12 = UnityEngine_Physics.Raycast(UVar61,UVar60,&stack0xffffffffffffff40,3.0,iVar5,1);
						pMVar15 = extraout_x1_11;
						if (bVar12) {
							UVar60 = UnityEngine_RaycastHit.get_point(&stack0xffffffffffffff40);
							pMVar15 = extraout_x1_12;
							pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar40 = UVar60.x + (pUVar17.upVector).x * 0.085;
							fVar45 = UVar60.y + (pUVar17.upVector).y * 0.085;
							fVar29 = UVar60.z + (pUVar17.upVector).z * 0.085;
						}
						(this.flyLandP).x = fVar40;
						(this.flyLandP).y = fVar45;
						(this.flyLandP).z = fVar29;
						(this.flyRollEnd).z = (this.flyLandP).z;
						fVar27 = (this.flyLandP).y;
						(this.flyRollEnd).x = (this.flyLandP).x;
						(this.flyRollEnd).y = fVar27;
						Wardraft_Combat_Gore_GoreHeadView.LandFx(this,pMVar15);
					}
					fVar27 = UnityEngine_Time.get_time();
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this.clearUntil = fVar27 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
					this.nextClear = 0.0;
					this.clearGlides = 0;
					return;
				}
			}
		}
		uVar6 = this.flyN - 1;
		if ((int)uVar4 < (int)uVar6) {
			pUVar16 = this.flyP;
			if (pUVar16 == null) goto LAB_02c40f9c;
			uVar6 = (uint)pUVar16.Length;
			if ((uVar6 <= uVar4) || (uVar1 = uVar4 + 1, uVar6 <= uVar1)) {
		LAB_02c40fa0:
				ThrowIndexOutOfRangeException();
			}
			pUVar22 = this.flyQ;
			fVar37 = fVar37 - (float)(int)uVar4;
			fVar40 = fVar37;
			if (1.0 < fVar37) {
				fVar40 = 1.0;
			}
			if (fVar37 < 0.0) {
				fVar40 = 0.0;
			}
			if (pUVar22 == null) goto LAB_02c40f9c;
			uVar6 = (uint)pUVar22.Length;
			if ((uVar6 <= uVar4) || (uVar6 <= uVar1)) goto LAB_02c40fa0;
			uVar52 = pUVar16[(int)uVar4].x;
			uVar53 = pUVar16[(int)uVar4].y;
			uVar55 = pUVar16[(int)uVar1].x;
			uVar57 = pUVar16[(int)uVar1].y;
			fVar45 = pUVar16[(int)uVar4].z;
			fVar29 = pUVar16[(int)uVar1].z;
			UVar63 = UnityEngine_Quaternion.Slerp(pUVar22[(int)uVar4],pUVar22[(int)uVar1],fVar37);
			UVar60.y = (float)uVar53 + ((float)uVar57 - (float)uVar53) * fVar40;
			UVar60.x = (float)uVar52 + ((float)uVar55 - (float)uVar52) * fVar40;
			UVar60.z = fVar45 + fVar40 * (fVar29 - fVar45);
			Wardraft_Combat_Gore_GoreHeadView.Place(this,UVar60,UVar63,method_04);
			if (this.flyN + -2 <= (int)uVar4) {
				fVar37 = UnityEngine_Time.get_time();
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.clearUntil = fVar37 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
			}
			if (fVar27 < this.flyLandT) {
				return;
			}
			pUVar26 = this.neckTrail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar26,null);
			if ((!bVar12) || (fVar27 <= this.flyLandT + 0.05)) goto LAB_02c40f68;
		}
		else {
			pUVar16 = this.flyP;
			if (pUVar16 == null) goto LAB_02c40f9c;
			if ((uint)pUVar16.Length <= uVar6) goto LAB_02c40fa0;
			pUVar22 = this.flyQ;
			if (pUVar22 == null) goto LAB_02c40f9c;
			if ((uint)pUVar22.Length <= uVar6) goto LAB_02c40fa0;
			Wardraft_Combat_Gore_GoreHeadView.Place(this,pUVar16[(int)uVar6],pUVar22[(int)uVar6],pMVar15);
			this.flying = false;
			fVar27 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.clearUntil = fVar27 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
			pUVar26 = this.neckTrail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar26,null);
			if (!bVar12) goto LAB_02c40f68;
		}
		if (this.neckTrail != null) {
			UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
		LAB_02c40f68:
			if (this.flyLandedFx == false) {
				this.flyLandedFx = true;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar12 = UnityEngine_Object.op_Equality(pWVar13,null);
				if (!bVar12) {
					p_01.z = (this.flyLandP).z - (this.flyLandN).z * 0.085;
					p_01.y = (this.flyLandP).y - (this.flyLandN).y * 0.085;
					fVar27 = (this.flyLandP).x;
					p_01.x = fVar27 - (this.flyLandN).x * 0.085;
					Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar13,p_01,this.flyLandN,this.flyRollDir,fVar27,this.FxOwner,0.2,0);
					fVar27 = (this.flyLandP).x;
					uVar35 = (this.flyLandP).y;
					uVar36 = (this.flyLandP).z;
					fVar37 = (this.flyRollEnd).x;
					uVar41 = (this.flyRollEnd).y;
					uVar43 = (this.flyRollEnd).z;
					pMVar15 = extraout_x1_14;
					fVar27 = fVar27 - fVar37;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar15 = extraout_x1_16;
					}
					fVar37 = 0.07;
					fVar27 = SQRT(((float)uVar36 - (float)uVar43) * ((float)uVar36 - (float)uVar43) + fVar27 * fVar27 + ((float)uVar35 - (float)uVar41) * ((float)uVar35 - (float)uVar41));
					if (0.07 < fVar27) {
						do {
							uVar38 = (this.flyLandP).x;
							uVar39 = (this.flyLandP).y;
							fVar45 = (this.flyLandP).z;
							uVar49 = (this.flyRollEnd).x;
							uVar51 = (this.flyRollEnd).y;
							fVar29 = (this.flyRollEnd).z;
							fVar40 = fVar37 / fVar27;
							if (fVar37 / fVar27 < 0.0) {
								fVar40 = 0.0;
							}
							pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar42 = (pUVar17.upVector).x;
							uVar44 = (pUVar17.upVector).y;
							fVar32 = (pUVar17.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							fVar34 = (pUVar17.downVector).x;
							UVar60 = pUVar17.downVector;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							origin.x = (float)uVar38 + ((float)uVar49 - (float)uVar38) * fVar40 + (float)uVar42 * 0.2;
							origin.z = fVar45 + fVar40 * (fVar29 - fVar45) + fVar32 * 0.2;
							origin.y = (float)uVar39 + ((float)uVar51 - (float)uVar39) * fVar40 + (float)uVar44 * 0.2;
							bVar12 = UnityEngine_Physics.Raycast(origin,UVar60,&stack0xffffffffffffff30, 0.5,iVar5,1);
							pMVar15 = extraout_x1_17;
							if (bVar12) {
								UVar61 = UnityEngine_RaycastHit.get_point(&stack0xffffffffffffff30);
								UVar62 = UnityEngine_RaycastHit.get_normal(&stack0xffffffffffffff30);
								UVar60 = this.flyRollDir;
								fVar40 = (float)func_0x05699af0(fVar37 * 37.0);
								uVar4 = 2;
								if (fVar37 * 13.0 != INFINITY) {
									uVar4 = (int)(fVar37 * 13.0) & 1U | 2;
								}
								Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar13,UVar61,UVar62,UVar60,fVar34,this.FxOwner,fVar40 * 0.04 + 0.1, uVar4);
								pMVar15 = extraout_x1_18;
							}
							fVar37 = fVar37 + 0.08;
						} while (fVar37 < fVar27);
					}
					pUVar14 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,pMVar15);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar12 = UnityEngine_Object.op_Inequality(pUVar14,null);
					if (bVar12) {
						pUVar14 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,method_05);
						Wardraft_Combat_Gore_GoreFx.Bleed(pWVar13,pUVar14,(UnityEngine_Vector3_o)(ZEXT412(0x3d0f5c29) << 0x20), UnityEngine_Vector3.downVector,true,this.FxOwner);
					}
				}
			}
			return;
		}
		LAB_02c40f9c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_WallBounces()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._WallBounces_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_WallBounces(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._WallBounces_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LedgeTipOffs()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._LedgeTipOffs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LedgeTipOffs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._LedgeTipOffs_k__BackingField = value;
		return;
	}

	private static bool Supported(Vector3 c, out Vector3 offEdge)
	{
		int layerMask;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		int iVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined8 uVar7;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o rotation;
		uint uVar2;

		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar11 = (pUVar3.zeroVector).y;
		fVar10 = (pUVar3.zeroVector).z;
		offEdge.x = (pUVar3.zeroVector).x;
		offEdge.y = fVar11;
		offEdge.z = fVar10;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = (pUVar3.upVector).x;
		fVar11 = (pUVar3.upVector).y;
		fVar10 = (pUVar3.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09130 = '\x01';
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar14 = pUVar3.downVector;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		UVar13.y = c.y + fVar11 * 0.01;
		UVar13.x = c.x + fVar12 * 0.01;
		UVar13.z = c.z + fVar10 * 0.01;
		bVar1 = UnityEngine_Physics.Raycast(UVar13,UVar14,0.135,iVar4,1);
		uVar2 = (uint)bVar1;
		iVar4 = 0;
		do {
			rotation = UnityEngine_Quaternion.AngleAxis((float)iVar4 * 90.0 + 45.0, UnityEngine_Vector3.upVector);
			UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar3.upVector).x;
			fVar12 = (pUVar3.upVector).y;
			fVar10 = (pUVar3.upVector).z;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar13 = pUVar3.downVector;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			layerMask = Wardraft_Combat_Gore_GoreHeadView.worldMask;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			origin.x = c.x + UVar14.x * 0.055 + fVar11 * 0.01;
			origin.y = c.y + UVar14.y * 0.055 + fVar12 * 0.01;
			origin.z = c.z + UVar14.z * 0.055 + fVar10 * 0.01;
			bVar1 = UnityEngine_Physics.Raycast(origin,UVar13,0.135,layerMask,1);
			if (bVar1) {
				uVar2 = uVar2 + 1;
			}
			else {
				uVar5 = offEdge.x;
				uVar8 = offEdge.y;
				offEdge.x = UVar14.x + (float)uVar5;
				offEdge.y = UVar14.y + (float)uVar8;
				offEdge.z = UVar14.z + offEdge.z;
			}
			iVar4 = iVar4 + 1;
		} while (iVar4 != 4);
		fVar11 = offEdge.x * offEdge.x + offEdge.y * offEdge.y + offEdge.z * offEdge.z;
		if (1e-06 < fVar11) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar11 = SQRT(fVar11);
			if (fVar11 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar7._0_4_ = (pUVar3.zeroVector).x;
				uVar7._4_4_ = (pUVar3.zeroVector).y;
				fVar11 = (pUVar3.zeroVector).z;
			}
			else {
				uVar6 = offEdge.x;
				uVar9 = offEdge.y;
				uVar7 = CONCAT44((float)uVar9 / fVar11,(float)uVar6 / fVar11);
				fVar11 = offEdge.z / fVar11;
			}
			offEdge.x = (float)(int)uVar7;
			offEdge.y = (float)(int)((ulong)uVar7 >> 0x20);
			offEdge.z = fVar11;
		}
		return 3 < (int)uVar2;
	}

	public int get_LastThrowWallHits()
	{
		return this.wallHitN;
	}

	public bool get_Flying()
	{
		return this.flying;
	}

	public Vector3 get_FlightLandPoint()
	{
		return this.flyLandP;
	}

	public Vector3 get_FlightRestPoint()
	{
		uint uVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector3_o UVar6;

		if (this.flyN < 1) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar2 = &pUVar5.zeroVector;
			pUVar3 = &pUVar5.zeroVector;
		}
		else {
			pUVar4 = this.flyP;
			uVar1 = this.flyN - 1;
			pUVar5 = (UnityEngine_Vector3_StaticFields *)(pUVar4.m_Items + (int)uVar1);
			pUVar2 = pUVar4.m_Items + (int)uVar1;
			pUVar3 = pUVar4.m_Items + (int)uVar1;
		}
		UVar6.z = pUVar3.z;
		UVar6.y = pUVar2.y;
		UVar6.x = (pUVar5.zeroVector).x;
		return UVar6;
	}

	[CompilerGenerated]
	public float get_FlightHorizontal()
	{
		return this._FlightHorizontal_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FlightHorizontal(float value)
	{
		this._FlightHorizontal_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Throws()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView._Throws_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Throws(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._Throws_k__BackingField = value;
		return;
	}

	private static uint SeedOf(in GoreHit h)
	{
		byte bVar1;
		uint uVar2;
		MethodInfo *extraout_x1;

		bVar1 = h.kind;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		uVar2 = ((((((((bVar1 ^ 0x811c9dc5) * 0x1000193 ^ (uint)h.energy) * 0x1000193 ^ (uint)(byte)h.px) * 0x1000193 ^ (uint)(byte)h.py) * 0x1000193 ^ (uint)(byte)h.pz) * 0x1000193 ^ (uint)(byte)h.dx) * 0x1000193 ^ (uint)(byte)h.dy) * 0x1000193 ^ (uint)(byte)h.dz) * 0x1000193;
		if (uVar2 == 0) {
			uVar2 = 1;
		}
		return uVar2;
	}

	private static float Rand01(ref uint s)
	{
		uint uVar1;

		uVar1 = *s * 0x19660d + 0x3c6ef35f;
		*s = uVar1;
		return (float)(uVar1 >> 8) * 5.9604645e-08;
	}

	private void BeginFlight(in GoreHit hit)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		int iVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		uint uVar11;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_00;
		Wardraft_Combat_Gore_GoreHit_o *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		char cVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Quaternion_array *pUVar14;
		System_Single_array *pSVar15;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar16;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar17;
		UnityEngine_Object_o *pUVar18;
		uint uVar19;
		UnityEngine_Transform_o *pUVar20;
		long lVar21;
		int iVar22;
		UnityEngine_Vector3_array *pUVar23;
		long lVar24;
		ulong uVar25;
		byte bVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		undefined4 uVar34;
		undefined8 uVar33;
		float fVar35;
		float fVar36;
		undefined4 uVar38;
		undefined8 uVar37;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Quaternion_o UVar57;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o rotation_01;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o axis;
		UnityEngine_Vector3_o axis_00;
		int iStack_208;
		float fStack_1ec;
		float fStack_1e8;
		float fStack_1e4;
		float fStack_1dc;
		float fStack_1c0;
		float fStack_1bc;
		float fStack_1b8;
		float fStack_1b4;
		float fStack_1b0;
		float fStack_1ac;
		float fStack_1a8;
		float fStack_1a4;
		float fStack_1a0;
		float fStack_19c;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		UnityEngine_RaycastHit_o UStack_180;
		UnityEngine_RaycastHit_o UStack_150;
		UnityEngine_Vector3_o UStack_120;
		UnityEngine_RaycastHit_o UStack_110;
		Wardraft_Combat_Gore_GoreHit_o WStack_d8;
		UnityEngine_RaycastHit_o UStack_d0;

		method_00 = hit;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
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
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_150.m_UV.y = 0.0;
		UStack_150.m_Collider = 0;
		UStack_150.m_UV.x = 0.0;
		UStack_150.m_Point.z = 0.0;
		UStack_150.m_Normal.x = 0.0;
		UStack_150.m_Point.x = 0.0;
		UStack_150.m_Point.y = 0.0;
		UStack_150.m_FaceID = 0;
		UStack_150.m_Distance = 0.0;
		UStack_150.m_Normal.y = 0.0;
		UStack_150.m_Normal.z = 0.0;
		UStack_180.m_UV.y = 0.0;
		UStack_180.m_Collider = 0;
		UStack_180.m_UV.x = 0.0;
		UStack_180.m_Point.z = 0.0;
		UStack_180.m_Normal.x = 0.0;
		UStack_180.m_Point.x = 0.0;
		UStack_180.m_Point.y = 0.0;
		UStack_180.m_FaceID = 0;
		UStack_180.m_Distance = 0.0;
		UStack_180.m_Normal.y = 0.0;
		UStack_180.m_Normal.z = 0.0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		uVar11 = Wardraft_Combat_Gore_GoreHeadView.SeedOf(hit,method_00);
		if (Wardraft_Combat_Gore_GoreHeadView.worldMask == 0) {
			uVar19 = 0;
			do {
				if (uVar19 != 10) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Physics.GetIgnoreLayerCollision(10,uVar19);
					if (!bVar8) {
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreHeadView.worldMask = Wardraft_Combat_Gore_GoreHeadView.worldMask | 1 << (ulong)(uVar19 & 0x1f);
					}
				}
				uVar19 = uVar19 + 1;
			} while (uVar19 != 0x20);
		}
		WStack_d8 = *hit;
		pUVar20 = this.headBone;
		UVar53 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_d8);
		if (pUVar20 != null) {
			UVar53 = UnityEngine_Transform.TransformDirection(pUVar20,UVar53.x,UVar53.y,UVar53.z);
			fVar45 = UVar53.z;
			fVar43 = UVar53.y;
			fVar41 = UVar53.x;
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar50 = (pUVar13.upVector).x;
			fVar49 = (pUVar13.upVector).y;
			fVar47 = (pUVar13.upVector).z;
			fVar27 = fVar47 * fVar47 + fVar50 * fVar50 + fVar49 * fVar49;
			if (UnityEngine_Mathf.Epsilon <= fVar27) {
				fVar29 = fVar45 * fVar47 + fVar41 * fVar50 + fVar43 * fVar49;
				fVar41 = fVar41 - (fVar50 * fVar29) / fVar27;
				fVar43 = fVar43 - (fVar49 * fVar29) / fVar27;
				fVar45 = fVar45 - (fVar47 * fVar29) / fVar27;
			}
			if (fVar41 * fVar41 + fVar43 * fVar43 + fVar45 * fVar45 < 0.04) {
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar11 = uVar11 * 0x19660d + 0x3c6ef35f;
				fVar41 = (float)(uVar11 >> 8) * 5.9604645e-08 * 3.1415927;
				func_0x05699b70(fVar41 + fVar41,&fStack_184,&fStack_188);
				fVar43 = 0.0;
				fVar41 = fStack_188;
				fVar45 = fStack_184;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar47 = SQRT(fVar45 * fVar45 + fVar43 * fVar43 + fVar41 * fVar41);
			if (fVar47 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar41 = (pUVar13.zeroVector).x;
				fVar43 = (pUVar13.zeroVector).y;
				fVar45 = (pUVar13.zeroVector).z;
			}
			else {
				fVar41 = fVar41 / fVar47;
				fVar43 = fVar43 / fVar47;
				fVar45 = fVar45 / fVar47;
			}
			bVar26 = hit.energy;
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar49 = (pUVar13.upVector).x;
			fVar50 = (pUVar13.upVector).y;
			fVar47 = (pUVar13.upVector).z;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				cVar12 = cRam0000000005e09137;
			}
			else {
				cVar12 = '\x01';
			}
			pWVar16 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			uVar11 = uVar11 * 0x19660d + 0x3c6ef35f;
			fVar27 = pWVar16.FlightSpeedMax;
			fVar30 = pWVar16.FlightSpeedMin;
			fVar28 = pWVar16.FlightUpMin;
			fVar29 = pWVar16.FlightUpMax;
			uVar19 = uVar11 * 0x19660d + 0x3c6ef35f;
			if (cVar12 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
			}
			uVar3 = uVar19 * 0x19660d + 0x3c6ef35f;
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar4 = uVar3 * 0x19660d + 0x3c6ef35f;
			uVar5 = uVar4 * 0x19660d + 0x3c6ef35f;
			uVar6 = uVar5 * 0x19660d + 0x3c6ef35f;
			fVar39 = fVar45 * fVar50 - fVar43 * fVar47;
			fVar52 = fVar43 * fVar49 - fVar41 * fVar50;
			fVar44 = (pUVar13.upVector).x;
			fVar51 = (pUVar13.upVector).y;
			fVar50 = (pUVar13.upVector).z;
			fVar47 = fVar41 * fVar47 - fVar45 * fVar49;
			fStack_1b8 = ((float)(uVar4 >> 8) * 5.9604645e-08 + -0.5) * 0.7 + fVar39;
			fStack_1bc = ((float)(uVar5 >> 8) * 5.9604645e-08 + -0.5) * 0.7 + fVar47;
			fStack_1c0 = ((float)(uVar6 >> 8) * 5.9604645e-08 + -0.5) * 0.7 + fVar52;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar49 = SQRT(fStack_1c0 * fStack_1c0 + fStack_1b8 * fStack_1b8 + fStack_1bc * fStack_1bc);
			if (fVar49 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_1b8 = (pUVar13.zeroVector).x;
				fStack_1bc = (pUVar13.zeroVector).y;
				fStack_1c0 = (pUVar13.zeroVector).z;
			}
			else {
				fStack_1b8 = fStack_1b8 / fVar49;
				fStack_1bc = fStack_1bc / fVar49;
				fStack_1c0 = fStack_1c0 / fVar49;
			}
			if (this.headBone != null) {
				fVar49 = Wardraft_Combat_Gore_GoreHeadView.SpinMin;
				fVar46 = Wardraft_Combat_Gore_GoreHeadView.SpinMax;
				UVar57 = UnityEngine_Transform.get_rotation(this.headBone);
				fStack_1a0 = UVar57.w;
				fStack_194 = UVar57.y;
				fStack_190 = UVar57.x;
				pUVar20 = this.headBone;
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar20 != null) {
					uVar4 = uVar6 * 0x19660d + 0x3c6ef35f;
					pWVar17 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					uVar5 = uVar4 * 0x19660d + 0x3c6ef35f;
					fVar49 = fVar49 + (float)(uVar4 >> 8) * 5.9604645e-08 * (fVar46 - fVar49);
					UVar53 = UnityEngine_Transform.TransformPoint(pUVar20,(pWVar17.Center).x,(pWVar17.Center).y,(pWVar17.Center).z);
					fVar35 = UVar53.z;
					fVar31 = UVar53.y;
					fVar46 = UVar53.x;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar53 = UnityEngine_Physics.get_gravity();
					fVar32 = UVar53.y;
					pUVar23 = this.flyP;
					fStack_1b4 = -fVar49;
					if (0.2 <= (float)(uVar5 >> 8) * 5.9604645e-08) {
						fStack_1b4 = fVar49;
					}
					this.wallHitN = 0;
					this.wallHitFx = 0;
					if (pUVar23 != null) {
						fVar49 = (float)NEON_ucvtf((uint)bVar26);
						fVar49 = fVar49 / 200.0;
						fVar40 = (float)(uVar19 >> 8) * 5.9604645e-08;
						if (1.0 < fVar49) {
							fVar49 = 1.0;
						}
						if (1.0 < fVar40) {
							fVar40 = 1.0;
						}
						fVar49 = ((float)(uVar11 >> 8) * 5.9604645e-08 * 0.3 + 0.85) * (fVar30 + fVar49 * (fVar27 - fVar30));
						fVar27 = (float)(uVar3 >> 8) * 5.9604645e-08 + -0.5;
						fVar28 = fVar28 + fVar40 * (fVar29 - fVar28);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_1e4 = fVar27 * fVar39 * 0.45 + fVar41 * fVar49 + fVar28 * fVar44;
						uVar19 = (int)pUVar23.Length - 0x50;
						fStack_1e8 = fVar27 * fVar47 * 0.45 + fVar43 * fVar49 + fVar28 * fVar51;
						fStack_1ec = fVar27 * fVar52 * 0.45 + fVar45 * fVar49 + fVar28 * fVar50;
						uVar11 = uVar19;
						if (0xb3 < (int)uVar19) {
							uVar11 = 0xb4;
						}
						fVar47 = fVar46;
						fStack_19c = fVar31;
						fVar49 = fVar35;
						fStack_18c = UVar57.z;
						if ((int)uVar19 < 1) {
							uVar11 = 0;
						}
						else {
							if ((int)uVar11 < 2) {
								uVar11 = 1;
							}
							lVar21 = 0;
							lVar24 = 0;
							uVar25 = 0;
							bVar8 = false;
							iStack_208 = 0;
							fStack_1b0 = fStack_1ec;
							fStack_1ac = fStack_1e4;
							fStack_1a8 = fStack_1e8;
							do {
								fVar50 = fVar47;
								fVar27 = fStack_19c;
								fVar29 = fVar49;
								if ((int)lVar24 == 0) {
		LAB_02c3d6d0:
									bVar9 = false;
									fVar47 = fVar50;
									fStack_19c = fVar27;
									fVar49 = fVar29;
								}
								else {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar27 = fStack_1a8 * 0.011111111;
									fVar50 = fStack_1ac * 0.011111111;
									fStack_1ac = UVar53.x * 0.011111111 + fStack_1ac;
									fStack_1a8 = fVar32 * 0.011111111 + fStack_1a8;
									fVar50 = UVar53.x * 0.5 * 0.011111111 * 0.011111111 + fVar50 + fVar47;
									fVar30 = fVar50 - fVar47;
									fVar27 = fVar32 * 0.5 * 0.011111111 * 0.011111111 + fVar27 + fStack_19c;
									fVar44 = fVar27 - fStack_19c;
									fVar29 = UVar53.z * 0.5 * 0.011111111 * 0.011111111 + fStack_1b0 * 0.011111111 + fVar49;
									fVar51 = fVar29 - fVar49;
									fVar39 = SQRT(fVar51 * fVar51 + fVar44 * fVar44 + fVar30 * fVar30);
									fStack_1b0 = UVar53.z * 0.011111111 + fStack_1b0;
									if (fVar39 <= 1e-05) goto LAB_02c3d6d0;
									if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar22 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									UVar54.y = fStack_19c;
									UVar54.x = fVar47;
									UVar54.z = fVar49;
									uVar38 = 0;
									uVar34 = 0;
									UVar55.y = fVar44 / fVar39;
									UVar55.x = fVar30 / fVar39;
									UVar55.z = fVar51 / fVar39;
									bVar9 = UnityEngine_Physics.SphereCast(UVar54,0.0765,UVar55,&UStack_110,fVar39,iVar22,1);
									if (!bVar9) goto LAB_02c3d6d0;
									fVar50 = UnityEngine_RaycastHit.get_distance(&UStack_110);
									UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
									method_01 = extraout_x1_01;
									if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UVar54.x,CONCAT44(uVar34,UVar54.y),CONCAT44(uVar38,UVar54.z));
										method_01 = extraout_x1_02;
									}
									uVar38 = 0;
									uVar34 = 0;
									fVar47 = fVar47 + (fVar30 / fVar39) * fVar50;
									fStack_19c = fStack_19c + (fVar44 / fVar39) * fVar50;
									fVar49 = fVar49 + (fVar51 / fVar39) * fVar50;
									if (UVar54.y < Wardraft_Combat_Gore_GoreHeadView.GroundNormalY) {
		LAB_02c3d820:
										UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
										uVar37 = CONCAT44(uVar38,UVar54.z);
										uVar33 = CONCAT44(uVar34,UVar54.y);
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UVar54.x,uVar33,uVar37);
										}
										uVar38 = (undefined4)((ulong)uVar37 >> 0x20);
										uVar34 = (undefined4)((ulong)uVar33 >> 0x20);
										if ((!bVar8) && (Wardraft_Combat_Gore_GoreHeadView.GroundNormalY <= UVar54.y)) {
											UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
											if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar38 = 0;
											uVar34 = 0;
											if (fStack_1b0 * UVar54.z + fStack_1ac * UVar54.x + fStack_1a8 * UVar54.y < -Wardraft_Combat_Gore_GoreHeadView. GroundBounceSpeed) {
												UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
												UVar55 = UnityEngine_RaycastHit.get_normal(&UStack_110);
												UVar56 = UnityEngine_RaycastHit.get_normal(&UStack_110);
												if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar27 = fStack_1b0 * UVar54.z + fStack_1ac * UVar54.x + fStack_1a8 * UVar54.y;
												fVar50 = Wardraft_Combat_Gore_GoreHeadView. GroundRestitution;
												fStack_1ac = (fStack_1ac - UVar55.x * fVar27) * 0.7 - UVar56.x * fVar27 * fVar50;
												fStack_1a8 = (fStack_1a8 - UVar55.y * fVar27) * 0.7 - UVar56.y * fVar27 * fVar50;
												fStack_1b0 = (fStack_1b0 - UVar55.z * fVar27) * 0.7 - UVar56.z * fVar27 * fVar50;
												UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
												fStack_1b4 = fStack_1b4 * 0.5;
												bVar9 = false;
												bVar8 = true;
												fVar47 = fVar47 + UVar54.x * 0.004;
												fStack_19c = fStack_19c + UVar54.y * 0.004;
												fVar49 = fVar49 + UVar54.z * 0.004;
												goto LAB_02c3d6d4;
											}
										}
										UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UVar54.x,CONCAT44(uVar34,UVar54.y),CONCAT44(uVar38,UVar54.z));
										}
										fVar30 = Wardraft_Combat_Gore_GoreHeadView.GroundNormalY;
										UVar55 = UnityEngine_RaycastHit.get_normal(&UStack_110);
										fVar29 = UVar55.z;
										fVar27 = UVar55.y;
										fVar50 = UVar55.x;
										if (fVar30 <= UVar54.y) {
											(this.flyLandN).x = fVar50;
											(this.flyLandN).y = fVar27;
											(this.flyLandN).z = fVar29;
											bVar9 = true;
											fStack_1ec = fStack_1b0;
											fStack_1e8 = fStack_1a8;
											fStack_1e4 = fStack_1ac;
										}
										else {
											fVar30 = fStack_1b0 * fVar29 + fStack_1ac * fVar50 + fStack_1a8 * fVar27;
											if (fVar30 < 0.0) {
												if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar16 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												fVar44 = pWVar16.WallFriction;
												fVar39 = pWVar16.WallRestitution * -fVar30;
												if (fVar39 <= pWVar16.WallMinOut) {
													fVar39 = pWVar16.WallMinOut;
												}
												fStack_1ac = (fStack_1ac - fVar50 * fVar30) * fVar44 + fVar50 * fVar39;
												fStack_1a8 = (fStack_1a8 - fVar27 * fVar30) * fVar44 + fVar27 * fVar39;
												fStack_1b0 = (fStack_1b0 - fVar29 * fVar30) * fVar44 + fVar29 * fVar39;
											}
											pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar51 = (pUVar13.upVector).y;
											fVar30 = (pUVar13.upVector).z;
											fVar36 = (pUVar13.upVector).x;
											fVar48 = fVar27 * fVar30;
											fVar44 = fVar29 * fVar51;
											fVar42 = fVar29 * fVar36;
											fVar30 = fVar50 * fVar30;
											fVar51 = fVar50 * fVar51;
											fVar39 = fVar48 - fVar44;
											fVar52 = fVar42 - fVar30;
											fVar36 = fVar27 * fVar36;
											fVar40 = fVar51 - fVar36;
											if (0.0001 < fVar40 * fVar40 + fVar39 * fVar39 + fVar52 * fVar52) {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar44 = fVar44 - fVar48;
												fVar30 = fVar30 - fVar42;
												fVar36 = fVar36 - fVar51;
												fStack_1c0 = SQRT(fVar36 * fVar36 + fVar44 * fVar44 + fVar30 * fVar30);
												if (fStack_1c0 <= 1e-05) {
													pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
													fStack_1b8 = (pUVar13.zeroVector).x;
													fStack_1bc = (pUVar13.zeroVector).y;
													fStack_1c0 = (pUVar13.zeroVector).z;
												}
												else {
													fStack_1b8 = fVar44 / fStack_1c0;
													fStack_1bc = fVar30 / fStack_1c0;
													fStack_1c0 = fVar36 / fStack_1c0;
												}
											}
											pUVar23 = this.wallHitP;
											if (pUVar23 == null) goto LAB_02c3ef88;
											uVar19 = this.wallHitN;
											if ((int)uVar19 < (int)pUVar23.Length) {
												UVar54 = UnityEngine_RaycastHit.get_point(&UStack_110);
												if ((uint)pUVar23.Length <= uVar19) goto LAB_02c3ef84;
												pUVar23[(int)uVar19].x = UVar54.x;
												pUVar23[(int)uVar19].y = UVar54.y;
												pUVar23[(int)uVar19].z = UVar54.z;
												pUVar23 = this.wallHitNrm;
												if (pUVar23 == null) goto LAB_02c3ef88;
												uVar19 = this.wallHitN;
												if ((uint)pUVar23.Length <= uVar19) goto LAB_02c3ef84;
												pUVar23[(int)uVar19].x = fVar50;
												pUVar23[(int)uVar19].y = fVar27;
												pUVar23[(int)uVar19].z = fVar29;
												pSVar15 = this.wallHitT;
												if (pSVar15 == null) goto LAB_02c3ef88;
												uVar19 = this.wallHitN;
												if ((uint)pSVar15.Length <= uVar19) goto LAB_02c3ef84;
												pSVar15[(int)uVar19] = (float)(int)uVar25 * 0.011111111;
												this.wallHitN = uVar19 + 1;
											}
											if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar22 = Wardraft_Combat_Gore_GoreHeadView. _WallBounces_k__BackingField;
											if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fStack_1b4 = fStack_1b4 * 0.45;
											bVar9 = false;
											if (0.6 < fStack_1a8) {
												fStack_1a8 = 0.6;
											}
											Wardraft_Combat_Gore_GoreHeadView. _WallBounces_k__BackingField = iVar22 + 1;
											fVar47 = fVar47 + fVar50 * 0.004;
											fStack_19c = fStack_19c + fVar27 * 0.004;
											fVar49 = fVar49 + fVar29 * 0.004;
										}
									}
									else {
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											method_01 = extraout_x1_03;
										}
										UVar56.y = fStack_19c;
										UVar56.x = fVar47;
										UVar56.z = fVar49;
										uVar38 = 0;
										uVar34 = 0;
										bVar9 = Wardraft_Combat_Gore_GoreHeadView.Supported(UVar56,&UStack_120,method_01);
										if ((3 < iStack_208) || (bVar9)) goto LAB_02c3d820;
										UVar54 = UnityEngine_RaycastHit.get_normal(&UStack_110);
										fVar27 = UStack_120.z;
										fVar50 = UStack_120.x;
										pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar30 = (pUVar13.downVector).x;
										fVar39 = (pUVar13.downVector).y;
										fVar29 = (pUVar13.downVector).z;
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar22 = Wardraft_Combat_Gore_GoreHeadView. _LedgeTipOffs_k__BackingField;
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Combat_Gore_GoreHeadView. _LedgeTipOffs_k__BackingField = iVar22 + 1;
										iStack_208 = iStack_208 + 1;
										fStack_1a8 = fVar39 * 0.2 + 0.0;
										fStack_1ac = fVar50 * 0.9 + fVar30 * 0.2;
										fStack_1b0 = fVar27 * 0.9 + fVar29 * 0.2;
										fStack_1b4 = fStack_1b4 * 0.6;
										bVar9 = false;
										fVar47 = fVar47 + UVar54.x * 0.004;
										fStack_19c = fStack_19c + UVar54.y * 0.004;
										fVar49 = fVar49 + UVar54.z * 0.004;
									}
								}
		LAB_02c3d6d4:
								axis.y = fStack_1bc;
								axis.x = fStack_1b8;
								axis.z = fStack_1c0;
								UVar57 = UnityEngine_Quaternion.AngleAxis(fStack_1b4 * 0.011111111,axis);
								fVar30 = UVar57.w;
								fVar29 = UVar57.z;
								fVar27 = UVar57.y;
								fVar50 = UVar57.x;
								pUVar23 = this.flyP;
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar44 = fStack_190 * fVar50;
								fVar39 = fStack_190 * fVar29;
								fVar51 = fStack_190 * fVar27;
								fVar52 = fStack_194 * fVar27;
								fStack_190 = (fStack_18c * fVar27 + fStack_190 * fVar30 + fStack_1a0 * fVar50) - fStack_194 * fVar29;
								fVar51 = (fStack_194 * fVar50 + fStack_18c * fVar30 + fStack_1a0 * fVar29) - fVar51;
								fStack_194 = (fVar39 + fStack_194 * fVar30 + fStack_1a0 * fVar27) - fStack_18c * fVar50;
								fStack_1a0 = ((fStack_1a0 * fVar30 - fVar44) - fVar52) - fStack_18c * fVar29;
								UVar57.y = fStack_194;
								UVar57.x = fStack_190;
								UVar57.w = fStack_1a0;
								UVar57.z = fVar51;
								UVar54 = UnityEngine_Quaternion.op_Multiply(UVar57,Wardraft_Combat_Gore_HeadGore. Center);
								if (pUVar23 == null) goto LAB_02c3ef88;
								if ((uint)pUVar23.Length <= uVar25) goto LAB_02c3ef84;
								*(float *)((long)&pUVar23[0].x + lVar21) = fVar47 - UVar54.x;
								*(float *)((long)&pUVar23[0].y + lVar21) = fStack_19c - UVar54.y;
								*(float *)((long)&pUVar23[0].z + lVar21) = fVar49 - UVar54.z;
								pUVar14 = this.flyQ;
								if (pUVar14 == null) goto LAB_02c3ef88;
								if ((uint)pUVar14.Length <= uVar25) goto LAB_02c3ef84;
								*(float *)((long)&pUVar14[0].x + lVar24) = fStack_190;
								*(float *)((long)&pUVar14[0].y + lVar24) = fStack_194;
								*(float *)((long)&pUVar14[0].z + lVar24) = fVar51;
								*(float *)((long)&pUVar14[0].w + lVar24) = fStack_1a0;
								fStack_18c = fVar51;
								if (bVar9) {
									uVar11 = (int)uVar25 + 1;
									bVar8 = true;
									goto LAB_02c3e2e4;
								}
								lVar24 = lVar24 + 0x10;
								uVar25 = uVar25 + 1;
								lVar21 = lVar21 + 0xc;
							} while ((ulong)uVar11 * 0x10 - lVar24 != 0);
						}
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar29 = (pUVar13.upVector).x;
						fVar50 = (pUVar13.upVector).y;
						fVar27 = (pUVar13.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar53 = pUVar13.downVector;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar22 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						origin.y = fStack_19c + fVar50 * 0.02;
						origin.x = fVar47 + fVar29 * 0.02;
						origin.z = fVar49 + fVar27 * 0.02;
						bVar8 = UnityEngine_Physics.SphereCast(origin,0.0765,UVar53,&UStack_150,60.0,iVar22,1);
						if (bVar8) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar50 = (pUVar13.upVector).x;
							fVar27 = (pUVar13.upVector).y;
							fVar29 = (pUVar13.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							fVar51 = (pUVar13.downVector).x;
							fVar44 = (pUVar13.downVector).y;
							fVar39 = (pUVar13.downVector).z;
							fVar30 = UnityEngine_RaycastHit.get_distance(&UStack_150);
							fVar27 = fStack_19c + fVar27 * 0.02 + fVar44 * fVar30;
							fVar44 = SQRT(((fStack_19c - fVar27) + (fStack_19c - fVar27)) / 9.81) / 0.011111111;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar23 = this.flyP;
							iVar22 = -0x80000000;
							if ((float)(int)fVar44 != INFINITY) {
								iVar22 = (int)fVar44;
							}
							if (pUVar23 == null) goto LAB_02c3ef88;
							iVar7 = ((int)pUVar23.Length - uVar11) + -0x46;
							if (iVar7 < 2) {
								iVar7 = 1;
							}
							if (iVar22 <= iVar7) {
								iVar7 = iVar22;
							}
							if (iVar22 < 1) {
								iVar7 = 1;
							}
							fVar50 = fVar47 + fVar50 * 0.02 + fVar51 * fVar30;
							fVar29 = fVar49 + fVar29 * 0.02 + fVar39 * fVar30;
							if (0 < iVar7) {
								iVar22 = 0;
								while( true ) {
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									rotation.y = fStack_194;
									rotation.x = fStack_190;
									rotation.w = fStack_1a0;
									rotation.z = fStack_18c;
									UVar53 = UnityEngine_Quaternion.op_Multiply(rotation,Wardraft_Combat_Gore_HeadGore. Center);
									if (pUVar23 == null) goto LAB_02c3ef88;
									uVar19 = uVar11 + iVar22;
									if ((uint)pUVar23.Length <= uVar19) goto LAB_02c3ef84;
									fVar30 = (float)(iVar22 + 1) / (float)iVar7;
									fVar30 = fVar30 * fVar30;
									if (1.0 < fVar30) {
										fVar30 = 1.0;
									}
									pUVar23[(int)uVar19].x = (fVar47 + (fVar50 - fVar47) * fVar30) - UVar53.x;
									pUVar23[(int)uVar19].y = (fStack_19c + (fVar27 - fStack_19c) * fVar30) - UVar53.y;
									pUVar23[(int)uVar19].z = (fVar49 + (fVar29 - fVar49) * fVar30) - UVar53.z;
									pUVar14 = this.flyQ;
									if (pUVar14 == null) goto LAB_02c3ef88;
									if ((uint)pUVar14.Length <= uVar19) goto LAB_02c3ef84;
									pUVar14[(int)uVar19].x = fStack_190;
									pUVar14[(int)uVar19].y = fStack_194;
									pUVar14[(int)uVar19].z = fStack_18c;
									pUVar14[(int)uVar19].w = fStack_1a0;
									if (iVar7 < iVar22 + 2) break;
									pUVar23 = this.flyP;
									iVar22 = iVar22 + 1;
								}
								uVar11 = uVar11 + iVar22 + 1;
							}
							uVar38 = 0;
							uVar34 = 0;
							UVar53 = UnityEngine_RaycastHit.get_normal(&UStack_150);
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UVar53.x,CONCAT44(uVar34,UVar53.y),CONCAT44(uVar38,UVar53.z));
							}
							if (Wardraft_Combat_Gore_GoreHeadView.GroundNormalY <= UVar53.y) {
								UVar53 = UnityEngine_RaycastHit.get_normal(&UStack_150);
								fVar30 = UVar53.z;
								fVar49 = UVar53.y;
								fVar47 = UVar53.x;
							}
							else {
								pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar47 = (pUVar13.upVector).x;
								fVar49 = (pUVar13.upVector).y;
								fVar30 = (pUVar13.upVector).z;
							}
							(this.flyLandN).x = fVar47;
							(this.flyLandN).y = fVar49;
							(this.flyLandN).z = fVar30;
							bVar8 = true;
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_1e4 = (pUVar13.downVector).x;
							fStack_1e8 = (pUVar13.downVector).y;
							fStack_1ec = (pUVar13.downVector).z;
							fVar47 = fVar50;
							fStack_19c = fVar27;
							fVar49 = fVar29;
						}
						else {
							bVar8 = false;
						}
		LAB_02c3e2e4:
						(this.flyLandP).x = fVar47;
						(this.flyLandP).y = fStack_19c;
						this.flyLandT = (float)(int)(uVar11 - 1) * 0.011111111;
						(this.flyLandP).z = fVar49;
						fVar50 = (this.flyLandN).y;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Combat_Gore_GoreHeadView.GroundNormalY <= fVar50) {
							fVar29 = (this.flyLandN).x;
							fVar27 = (this.flyLandN).y;
							fVar50 = (this.flyLandN).z;
						}
						else {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar29 = (pUVar13.upVector).x;
							fVar27 = (pUVar13.upVector).y;
							fVar50 = (pUVar13.upVector).z;
							(this.flyLandN).x = fVar29;
							(this.flyLandN).y = fVar27;
							(this.flyLandN).z = fVar50;
						}
						fVar51 = fVar50 * fVar50 + fVar29 * fVar29 + fVar27 * fVar27;
						fVar44 = UnityEngine_Mathf.Epsilon;
						fVar30 = fStack_1ec;
						fVar39 = fStack_1e4;
						fStack_1dc = fStack_1e8;
						if (fVar44 <= fVar51) {
							fVar30 = fStack_1ec * fVar50 + fStack_1e4 * fVar29 + fStack_1e8 * fVar27;
							fVar39 = fStack_1e4 - (fVar29 * fVar30) / fVar51;
							fStack_1dc = fStack_1e8 - (fVar27 * fVar30) / fVar51;
							fVar30 = fStack_1ec - (fVar50 * fVar30) / fVar51;
						}
						if (fVar39 * fVar39 + fStack_1dc * fStack_1dc + fVar30 * fVar30 < 0.0001) {
							fVar29 = (this.flyLandN).x;
							fVar27 = (this.flyLandN).y;
							fVar50 = (this.flyLandN).z;
							fVar51 = fVar50 * fVar50 + fVar29 * fVar29 + fVar27 * fVar27;
							fVar30 = fVar45;
							fVar39 = fVar41;
							fStack_1dc = fVar43;
							if (fVar44 <= fVar51) {
								fVar44 = fVar45 * fVar50 + fVar41 * fVar29 + fVar43 * fVar27;
								fVar30 = fVar45 - (fVar50 * fVar44) / fVar51;
								fVar39 = fVar41 - (fVar29 * fVar44) / fVar51;
								fStack_1dc = fVar43 - (fVar27 * fVar44) / fVar51;
							}
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar41 = SQRT(fVar30 * fVar30 + fVar39 * fVar39 + fStack_1dc * fStack_1dc);
						if (fVar41 <= 1e-05) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar39 = (pUVar13.zeroVector).x;
							fStack_1dc = (pUVar13.zeroVector).y;
							fVar30 = (pUVar13.zeroVector).z;
						}
						else {
							fStack_1dc = fStack_1dc / fVar41;
							fVar39 = fVar39 / fVar41;
							fVar30 = fVar30 / fVar41;
						}
						fStack_1a4 = 0.0;
						if (bVar8) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar43 = (this.flyLandN).x;
							fVar45 = (this.flyLandN).y;
							fVar41 = (this.flyLandN).z;
							fVar50 = fVar41 * fVar41 + fVar43 * fVar43 + fVar45 * fVar45;
							if (UnityEngine_Mathf.Epsilon <= fVar50) {
								fVar27 = fStack_1ec * fVar41 + fStack_1e4 * fVar43 + fStack_1e8 * fVar45;
								fStack_1e4 = fStack_1e4 - (fVar43 * fVar27) / fVar50;
								fStack_1e8 = fStack_1e8 - (fVar45 * fVar27) / fVar50;
								fStack_1ec = fStack_1ec - (fVar41 * fVar27) / fVar50;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar19 = (Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished;
							if (uVar19 == 0) {
								func_0x02600b6c();
								uVar19 = (Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished;
							}
							pWVar16 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
							fVar41 = SQRT(fVar39 * fVar39 + fStack_1dc * fStack_1dc + fVar30 * fVar30) * SQRT(fStack_1e4 * fStack_1e4 + fStack_1e8 * fStack_1e8 + fStack_1ec * fStack_1ec) * 0.16;
							fVar45 = (this.flyLandN).x;
							fVar43 = (this.flyLandN).y;
							fStack_1a4 = pWVar16.RollMax;
							if (fVar41 <= pWVar16.RollMax) {
								fStack_1a4 = fVar41;
							}
							fVar50 = (this.flyLandN).z;
							if (fVar41 < pWVar16.RollMin) {
								fStack_1a4 = pWVar16.RollMin;
							}
							if (uVar19 == 0) {
								func_0x02600b6c();
								pWVar16 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
							}
							iVar22 = pWVar16.worldMask;
							fStack_1a4 = ((float)(uVar5 * 0x19660d + 0x3c6ef35f >> 8) * 5.9604645e-08 * 0.4 + 0.8) * fStack_1a4;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar53.y = fStack_19c + fVar43 * 0.01;
							UVar53.x = fVar47 + fVar45 * 0.01;
							UVar53.z = fVar49 + fVar50 * 0.01;
							direction.y = fStack_1dc;
							direction.x = fVar39;
							direction.z = fVar30;
							bVar9 = UnityEngine_Physics.SphereCast(UVar53,0.068,direction,&UStack_d0,fStack_1a4,iVar22,1);
							if (bVar9) {
								fStack_1a4 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
								fStack_1a4 = fStack_1a4 + -0.01;
								if (fStack_1a4 <= 0.0) {
									fStack_1a4 = 0.0;
								}
							}
						}
						fVar41 = (this.flyLandN).y;
						fVar45 = (this.flyLandN).z;
						fVar43 = (this.flyLandN).x;
						fStack_1a8 = fVar30 * fVar41 - fStack_1dc * fVar45;
						fStack_1b0 = fVar39 * fVar45 - fVar30 * fVar43;
						fVar41 = fStack_1dc * fVar43 - fVar39 * fVar41;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar45 = SQRT(fVar41 * fVar41 + fStack_1a8 * fStack_1a8 + fStack_1b0 * fStack_1b0);
						if (fVar45 <= 1e-05) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_1a8 = (pUVar13.zeroVector).x;
							fStack_1b0 = (pUVar13.zeroVector).y;
							fVar41 = (pUVar13.zeroVector).z;
						}
						else {
							fStack_1a8 = fStack_1a8 / fVar45;
							fStack_1b0 = fStack_1b0 / fVar45;
							fVar41 = fVar41 / fVar45;
						}
						if (bVar8) {
							pUVar23 = this.flyP;
							if (pUVar23 == null) goto LAB_02c3ef88;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar45 = Wardraft_Combat_Gore_GoreHeadView.RollSeconds;
							fVar45 = fVar45 / 0.011111111;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar22 = -0x80000000;
							if ((float)(int)fVar45 != INFINITY) {
								iVar22 = (int)fVar45;
							}
							iVar7 = (int)pUVar23.Length - uVar11;
							if (iVar22 <= iVar7) {
								iVar7 = iVar22;
							}
							if (0 < iVar7) {
								iVar22 = 0;
								do {
									pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar50 = (pUVar13.upVector).x;
									fVar43 = (pUVar13.upVector).y;
									fVar45 = (pUVar13.upVector).z;
									if (cRam0000000005e09130 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09130 = '\x01';
										pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									UVar53 = pUVar13.downVector;
									if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar2 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									fVar27 = 1.0 - (float)(iVar22 + 1) / (float)iVar7;
									fVar27 = 1.0 - fVar27 * fVar27;
									fVar29 = fVar47 + fVar39 * fStack_1a4 * fVar27;
									fVar44 = fStack_19c + fStack_1dc * fStack_1a4 * fVar27;
									origin_00.x = fVar29 + fVar50 * 0.25;
									origin_00.y = fVar44 + fVar43 * 0.25;
									fVar43 = fVar49 + fVar30 * fStack_1a4 * fVar27;
									origin_00.z = fVar43 + fVar45 * 0.25;
									bVar9 = true;
									uVar38 = 0;
									uVar34 = 0;
									bVar10 = UnityEngine_Physics.Raycast(origin_00,UVar53,&UStack_180,0.6,iVar2,1);
									if (bVar10) {
										UVar53 = UnityEngine_RaycastHit.get_normal(&UStack_180);
										if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UVar53.x,CONCAT44(uVar34,UVar53.y),CONCAT44(uVar38,UVar53.z));
										}
										if (Wardraft_Combat_Gore_GoreHeadView.GroundNormalY <= UVar53.y) {
											UVar53 = UnityEngine_RaycastHit.get_point(&UStack_180);
											bVar9 = false;
											fVar44 = UVar53.y + 0.08075;
										}
										else {
											bVar9 = true;
										}
									}
									axis_00.y = fStack_1b0;
									axis_00.x = fStack_1a8;
									axis_00.z = fVar41;
									UVar57 = UnityEngine_Quaternion.AngleAxis(((fStack_1a4 * fVar27) / 0.085) * 57.29578,axis_00);
									fVar36 = UVar57.w;
									fVar52 = UVar57.z;
									fVar27 = UVar57.y;
									fVar45 = UVar57.x;
									fVar50 = fStack_18c * fVar45;
									fVar51 = fStack_190 * fVar27;
									fVar40 = fStack_18c * fVar52;
									fVar42 = (fStack_18c * fVar27 + fStack_190 * fVar36 + fStack_1a0 * fVar45) - fStack_194 * fVar52;
									fVar48 = (fStack_190 * fVar52 + fStack_194 * fVar36 + fStack_1a0 * fVar27) - fVar50;
									fVar52 = (fStack_194 * fVar45 + fStack_18c * fVar36 + fStack_1a0 * fVar52) - fVar51;
									fVar45 = ((fStack_1a0 * fVar36 - fStack_190 * fVar45) - fStack_194 * fVar27) - fVar40;
									if (!bVar9) {
										if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										rotation_00.y = fVar48;
										rotation_00.x = fVar42;
										rotation_00.w = fVar45;
										rotation_00.z = fVar52;
										UVar53 = UnityEngine_Quaternion.op_Multiply(rotation_00, Wardraft_Combat_Gore_HeadGore.Center);
										fVar27 = fVar44 - UVar53.y;
										UVar53 = UnityEngine_RaycastHit.get_point(&UStack_180);
										fVar40 = UVar53.z;
										fVar51 = UVar53.y;
										fVar50 = fVar51 + 0.012;
										if (fVar27 < fVar50) {
											UVar53 = UnityEngine_RaycastHit.get_point(&UStack_180);
											fVar40 = UVar53.z;
											fVar51 = UVar53.y;
											fVar50 = (fVar51 + 0.012) - fVar27;
											fVar44 = fVar44 + fVar50;
										}
									}
									pUVar23 = this.flyP;
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(fVar50,fVar51,fVar40);
									}
									rotation_01.y = fVar48;
									rotation_01.x = fVar42;
									rotation_01.w = fVar45;
									rotation_01.z = fVar52;
									UVar53 = UnityEngine_Quaternion.op_Multiply(rotation_01, Wardraft_Combat_Gore_HeadGore.Center);
									if (pUVar23 == null) goto LAB_02c3ef88;
									uVar19 = uVar11 + iVar22;
									if ((uint)pUVar23.Length <= uVar19) {
		LAB_02c3ef84:
										ThrowIndexOutOfRangeException();
									}
									pUVar23[(int)uVar19].x = fVar29 - UVar53.x;
									pUVar23[(int)uVar19].y = fVar44 - UVar53.y;
									pUVar23[(int)uVar19].z = fVar43 - UVar53.z;
									pUVar14 = this.flyQ;
									if (pUVar14 == null) goto LAB_02c3ef88;
									if ((uint)pUVar14.Length <= uVar19) goto LAB_02c3ef84;
									iVar2 = iVar22 + 1;
									iVar1 = iVar22 + 2;
									pUVar14[(int)uVar19].x = fVar42;
									pUVar14[(int)uVar19].y = fVar48;
									pUVar14[(int)uVar19].z = fVar52;
									pUVar14[(int)uVar19].w = fVar45;
									iVar22 = iVar2;
								} while (iVar1 <= iVar7);
								uVar11 = uVar11 + iVar2;
								fStack_19c = fVar44;
								fVar47 = fVar29;
								fVar49 = fVar43;
							}
						}
						this.flyN = uVar11;
						(this.flyRollDir).x = fVar39;
						(this.flyRollEnd).x = fVar47;
						(this.flyRollDir).y = fStack_1dc;
						(this.flyRollEnd).y = fStack_19c;
						(this.flyRollEnd).z = fVar49;
						(this.flyRollDir).z = fVar30;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this.flying = true;
						this._FlightHorizontal_k__BackingField = SQRT((fVar49 - fVar35) * (fVar49 - fVar35) + (fVar47 - fVar46) * (fVar47 - fVar46));
						this.flyLandedFx = (bool)(bVar8 ^ 1);
						fVar41 = UnityEngine_Time.get_time();
						this.flyAt = fVar41;
						this.flyStartY = fVar31;
						this.clearGlides = 0;
						fVar28 = fVar28 / -fVar32;
						if (fVar28 <= 0.0) {
							fVar28 = 0.0;
						}
						this.nextFlightBodyCheck = 0.0;
						this.dropping = false;
						this.gliding = false;
						this.clearUntil = -1.0;
						this.flyDescendT = fVar28;
						this.thrownHere = true;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar22 = Wardraft_Combat_Gore_GoreHeadView. _Throws_k__BackingField;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreHeadView._Throws_k__BackingField = iVar22 + 1;
						pUVar18 = this.neckTrail;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Equality(pUVar18,null);
						if (bVar8) {
							Wardraft_Combat_Gore_GoreHeadView.BuildTrail(this,method_02);
						}
						pUVar18 = this.neckTrail;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Inequality(pUVar18,null);
						if (!bVar8) {
							return;
						}
						if (this.neckTrail != null) {
							UnityEngine_TrailRenderer.Clear(this.neckTrail);
							if (this.neckTrail != null) {
								UnityEngine_TrailRenderer.set_emitting(this.neckTrail,true);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c3ef88:
		ThrowNullReferenceException();
	}

	private void BuildTrail()
	{
		UnityEngine_TrailRenderer_o **ppUVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *x;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *parent;
		UnityEngine_TrailRenderer_o *pUVar4;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_01;
		UnityEngine_Gradient_o *__this_02;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_GradientAlphaKey_o UStack_168;
		UnityEngine_GradientAlphaKey_o UStack_160;
		UnityEngine_GradientAlphaKey_o UStack_158;
		UnityEngine_Color_o UStack_150;
		float fStack_140;
		UnityEngine_GradientColorKey_o UStack_138;
		UnityEngine_Color_o UStack_120;
		float fStack_110;
		UnityEngine_GradientColorKey_o UStack_108;
		UnityEngine_Keyframe_o UStack_f0;
		UnityEngine_Keyframe_o UStack_d0;
		UnityEngine_Keyframe_o UStack_b0;
		UnityEngine_Keyframe_o UStack_90;
		UnityEngine_Keyframe_o UStack_70;
		UnityEngine_Keyframe_o UStack_50;

		method_00 = this;
		x = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if (x == null) goto LAB_02c41df8;
			pUVar5 = x.bloodParticle;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (!bVar2) {
				pUVar5 = this.looseBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
				if (!bVar2) {
					__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_00,"NeckTrail");
					if (__this_00 != null) {
						UnityEngine_GameObject.set_layer(__this_00,10);
						pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
						if ((this.looseBody != null) && (parent = UnityEngine_Component.get_transform(this.looseBody), pUVar3 != null)) {
							UnityEngine_Transform.SetParent(pUVar3,parent,false);
							pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar3 != null) {
								UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(ZEXT412(0x3d0f5c29) << 0x20));
								pUVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TrailRenderer>__);
								ppUVar1 = &this.neckTrail;
								this.neckTrail = pUVar4;
								func_0x026009b8(ppUVar1,pUVar4);
								if (this.neckTrail != null) {
									UnityEngine_Renderer.set_sharedMaterial(this.neckTrail,x.bloodParticle);
									if (*ppUVar1 != null) {
										UnityEngine_TrailRenderer.set_time(*ppUVar1,0.45);
										if (*ppUVar1 != null) {
											UnityEngine_TrailRenderer.set_minVertexDistance(*ppUVar1,0.025);
											pUVar4 = *ppUVar1;
											keys =  func_0x02600adc(UnityEngine_Keyframe___TypeInfo,3);
											UStack_50.m_Time = 0.0;
											UStack_50.m_Value = 0.0;
											UStack_50.m_InTangent = 0.0;
											UStack_50.m_OutTangent = 0.0;
											UStack_50.m_OutWeight = 0.0;
											UStack_50.m_WeightedMode = 0;
											UStack_50.m_InWeight = 0.0;
											UnityEngine_Keyframe.ctor(&UStack_50,0.0,0.04);
											if (keys != null) {
												UStack_70._20_8_ = CONCAT44(UStack_50.m_OutWeight,UStack_50.m_InWeight);
												UStack_70.m_InTangent = UStack_50.m_InTangent;
												UStack_70.m_Time = UStack_50.m_Time;
												UStack_70.m_Value = UStack_50.m_Value;
												UStack_70.m_OutTangent = UStack_50.m_OutTangent;
												UStack_70.m_WeightedMode = UStack_50.m_WeightedMode;
												if (*(int *)(keys + 0x18) != 0) {
													*(undefined8 *)(keys + 0x34) = UStack_70._20_8_;
													*(ulong *)(keys + 0x2c) = CONCAT44(UStack_50.m_WeightedMode,UStack_50.m_OutTangent);
													*(ulong *)(keys + 0x28) = CONCAT44(UStack_50.m_OutTangent,UStack_50.m_InTangent);
													*(undefined8 *)(keys + 0x20) = UStack_50._0_8_;
													UStack_90.m_Time = 0.0;
													UStack_90.m_Value = 0.0;
													UStack_90.m_InTangent = 0.0;
													UStack_90.m_OutTangent = 0.0;
													UStack_90.m_OutWeight = 0.0;
													UStack_90.m_WeightedMode = 0;
													UStack_90.m_InWeight = 0.0;
													UnityEngine_Keyframe.ctor(&UStack_90,0.35,0.022);
													UStack_b0._20_8_ = CONCAT44(UStack_90.m_OutWeight,UStack_90.m_InWeight);
													UStack_b0.m_WeightedMode = UStack_90.m_WeightedMode;
													UStack_b0.m_InTangent = UStack_90.m_InTangent;
													UStack_b0.m_OutTangent = UStack_90.m_OutTangent;
													UStack_b0.m_Time = UStack_90.m_Time;
													UStack_b0.m_Value = UStack_90.m_Value;
													if (1 < *(uint *)(keys + 0x18)) {
														*(undefined8 *)(keys + 0x50) = UStack_b0._20_8_;
														*(ulong *)(keys + 0x48) = CONCAT44(UStack_90.m_WeightedMode,UStack_90.m_OutTangent);
														*(ulong *)(keys + 0x44) = CONCAT44(UStack_90.m_OutTangent,UStack_90.m_InTangent);
														*(undefined8 *)(keys + 0x3c) = UStack_90._0_8_;
														UStack_d0.m_Time = 0.0;
														UStack_d0.m_Value = 0.0;
														UStack_d0.m_InTangent = 0.0;
														UStack_d0.m_OutTangent = 0.0;
														UStack_d0.m_OutWeight = 0.0;
														UStack_d0.m_WeightedMode = 0;
														UStack_d0.m_InWeight = 0.0;
														UnityEngine_Keyframe.ctor(&UStack_d0,1.0,0.0);
														UStack_f0._20_8_ = CONCAT44(UStack_d0.m_OutWeight,UStack_d0.m_InWeight);
														UStack_f0.m_WeightedMode = UStack_d0.m_WeightedMode;
														UStack_f0.m_InTangent = UStack_d0.m_InTangent;
														UStack_f0.m_OutTangent = UStack_d0.m_OutTangent;
														UStack_f0.m_Time = UStack_d0.m_Time;
														UStack_f0.m_Value = UStack_d0.m_Value;
														if (2 < *(uint *)(keys + 0x18)) {
															*(undefined8 *)(keys + 0x6c) = UStack_f0._20_8_;
															*(ulong *)(keys + 100) = CONCAT44(UStack_d0.m_WeightedMode,UStack_d0.m_OutTangent);
															*(ulong *)(keys + 0x60) = CONCAT44(UStack_d0.m_OutTangent,UStack_d0.m_InTangent);
															*(undefined8 *)(keys + 0x58) = UStack_d0._0_8_;
															__this_01 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
															UnityEngine_AnimationCurve.ctor(__this_01,keys);
															if (pUVar4 != null) {
																UnityEngine_TrailRenderer.set_widthCurve(pUVar4,__this_01);
																__this_02 =  func_0x02600c80(UnityEngine_Gradient_TypeInfo);
																UnityEngine_Gradient.ctor(__this_02);
																colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
																UStack_108.color.r = 0.0;
																UStack_108.color.g = 0.0;
																UStack_108.color.b = 0.0;
																UStack_108.color.a = 0.0;
																UStack_108.time = 0.0;
																col.b = 0.015;
																col.a = 1.0;
																col.r = 0.3;
																col.g = 0.02;
																UnityEngine_GradientColorKey.ctor(&UStack_108,col,0.0);
																if (colorKeys != null) {
																	UStack_120.b = UStack_108.color.b;
																	UStack_120.a = UStack_108.color.a;
																	UStack_120.r = UStack_108.color.r;
																	UStack_120.g = UStack_108.color.g;
																	fStack_110 = UStack_108.time;
																	if (*(int *)(colorKeys + 0x18) != 0) {
																		*(float *)(colorKeys + 0x30) = UStack_108.time;
																		*(undefined8 *)(colorKeys + 0x28) = UStack_108.color._8_8_;
																		*(undefined8 *)(colorKeys + 0x20) = UStack_108.color._0_8_;
																		UStack_138.color.r = 0.0;
																		UStack_138.color.g = 0.0;
																		UStack_138.color.b = 0.0;
																		UStack_138.color.a = 0.0;
																		UStack_138.time = 0.0;
																		col_00.b = 0.008;
																		col_00.a = 1.0;
																		col_00.r = 0.16;
																		col_00.g = 0.01;
																		UnityEngine_GradientColorKey.ctor(&UStack_138,col_00,1.0);
																		fStack_140 = UStack_138.time;
																		UStack_150.b = UStack_138.color.b;
																		UStack_150.a = UStack_138.color.a;
																		UStack_150.r = UStack_138.color.r;
																		UStack_150.g = UStack_138.color.g;
																		if (1 < *(uint *)(colorKeys + 0x18)) {
																			*(float *)(colorKeys + 0x44) = UStack_138.time;
																			*(undefined8 *)(colorKeys + 0x3c) = UStack_138.color._8_8_;
																			*(undefined8 *)(colorKeys + 0x34) = UStack_138.color._0_8_;
																			alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
																			UStack_158.alpha = 0.0;
																			UStack_158.time = 0.0;
																			UnityEngine_GradientAlphaKey.ctor(&UStack_158,0.95,0.0);
																			if (alphaKeys == null) goto LAB_02c41df8;
																			if (*(int *)(alphaKeys + 0x18) != 0) {
																				*(alphaKeys + 0x20) = UStack_158;
																				UStack_160.alpha = 0.0;
																				UStack_160.time = 0.0;
																				UnityEngine_GradientAlphaKey.ctor(&UStack_160,0.7,0.4);
																				if (1 < *(uint *)(alphaKeys + 0x18)) {
																					*(alphaKeys + 0x28) = UStack_160;
																					UStack_168.alpha = 0.0;
																					UStack_168.time = 0.0;
																					UnityEngine_GradientAlphaKey.ctor(&UStack_168,0.0,1.0);
																					if (2 < *(uint *)(alphaKeys + 0x18)) {
																						*(alphaKeys + 0x30) = UStack_168;
																						if (__this_02 != null) {
																							UnityEngine_Gradient.SetKeys(__this_02,colorKeys,alphaKeys);
																							if (*ppUVar1 != null) {
																								UnityEngine_TrailRenderer.set_colorGradient(*ppUVar1,__this_02);
																								if (*ppUVar1 != null) {
																									UnityEngine_TrailRenderer.set_textureMode(*ppUVar1,0);
																									if (*ppUVar1 != null)
																									{
																										UnityEngine_TrailRenderer.set_numCapVertices(*ppUVar1,0);
																										if (*ppUVar1 != null) {
																											UnityEngine_TrailRenderer.set_numCornerVertices(*ppUVar1,0);
																											if (*ppUVar1 != null) {
																												UnityEngine_Renderer.set_shadowCastingMode(*ppUVar1, 0);
																												if (*ppUVar1 != null) {
																													UnityEngine_Renderer.set_receiveShadows( *ppUVar1,false);
																													if (*ppUVar1 != null) {
																														UnityEngine_TrailRenderer.set_emitting(*ppUVar1,false);
																														return;
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																						goto LAB_02c41df8;
																					}
																				}
																			}
																		}
																	}
																	goto LAB_02c41dfc;
																}
															}
															goto LAB_02c41df8;
														}
													}
												}
		LAB_02c41dfc:
												ThrowIndexOutOfRangeException();
											}
										}
									}
								}
							}
						}
					}
		LAB_02c41df8:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void StepFlight()
	{
		uint uVar1;
		float *pfVar2;
		float *pfVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Vector3_c *pUVar7;
		bool bVar8;
		Wardraft_Combat_Gore_GoreFx_o *pWVar9;
		UnityEngine_Transform_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *method_02;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar14;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar15;
		float *pfVar16;
		System_Single_array *pSVar17;
		UnityEngine_Quaternion_array *pUVar18;
		UnityEngine_Vector3_o *pUVar19;
		UnityEngine_Vector3_array *pUVar20;
		float *pfVar21;
		UnityEngine_Object_o *pUVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined8 in_d7;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		float fVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Quaternion_o r;

		fVar23 = UnityEngine_Time.get_time();
		uVar4 = this.wallHitFx;
		fVar23 = fVar23 - this.flyAt;
		pMVar11 = extraout_x1;
		if ((int)uVar4 < this.wallHitN) {
			do {
				pSVar17 = this.wallHitT;
				if (pSVar17 == null) goto LAB_02c40f9c;
				if ((uint)pSVar17.Length <= uVar4) goto LAB_02c40fa0;
				if (fVar23 < pSVar17[(int)uVar4]) break;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar9,null);
				pMVar11 = extraout_x1_00;
				if (bVar8) {
					pUVar12 = this.wallHitP;
					if (pUVar12 == null) goto LAB_02c40f9c;
					uVar4 = this.wallHitFx;
					if ((uint)pUVar12.Length <= uVar4) goto LAB_02c40fa0;
					pUVar20 = this.wallHitNrm;
					if (pUVar20 == null) goto LAB_02c40f9c;
					if ((uint)pUVar20.Length <= uVar4) goto LAB_02c40fa0;
					UVar48 = pUVar12[(int)uVar4];
					fVar31 = pUVar20[(int)uVar4].x;
					fVar34 = pUVar20[(int)uVar4].y;
					fVar39 = pUVar20[(int)uVar4].z;
					UVar49 = pUVar20[(int)uVar4];
					if (pWVar9 == null) goto LAB_02c40f9c;
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar26 = (pUVar13.upVector).x;
					fVar24 = (pUVar13.upVector).y;
					fVar28 = (pUVar13.upVector).z;
					UVar50.y = fVar39 * fVar26 - fVar31 * fVar28;
					UVar50.x = fVar34 * fVar28 - fVar39 * fVar24;
					UVar50.z = fVar31 * fVar24 - fVar34 * fVar26;
					Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar9,UVar48,UVar49,UVar50,(float)in_d7,this.FxOwner,0.13,1);
					pMVar11 = extraout_x1_01;
				}
				uVar4 = this.wallHitFx + 1;
				this.wallHitFx = uVar4;
			} while ((int)uVar4 < this.wallHitN);
		}
		fVar31 = fVar23 / 0.011111111;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar11 = extraout_x1_03;
		}
		uVar4 = 0x80000000;
		if ((float)(int)fVar31 != INFINITY) {
			uVar4 = (int)fVar31;
		}
		if (((this.flyDescendT <= fVar23) && (fVar34 = UnityEngine_Time.get_time(), pMVar11 = extraout_x1_04, this.nextFlightBodyCheck <= fVar34)) && ((int)uVar4 < this.flyN + -1)) {
			fVar34 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			this.nextFlightBodyCheck = fVar34 + pWVar14.FlightBodyStep;
			pWVar14.FlightBodyChecks = pWVar14.FlightBodyChecks + 1;
			if (this.looseBody == null) goto LAB_02c40f9c;
			pUVar10 = UnityEngine_Component.get_transform(this.looseBody);
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
			}
			if (pUVar10 == null) goto LAB_02c40f9c;
			pWVar15 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar48 = UnityEngine_Transform.TransformPoint(pUVar10,(pWVar15.Center).x,(pWVar15.Center).y,(pWVar15.Center).z);
			fVar24 = UVar48.z;
			fVar39 = UVar48.y;
			fVar34 = UVar48.x;
			pMVar11 = extraout_x1_05;
			if (fVar39 < this.flyStartY - Wardraft_Combat_Gore_GoreHeadView.FlightBodyDrop) {
				UVar49 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar26 = Wardraft_Combat_Gore_GoreHeadView.FlightBodyGround;
				iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Physics.Raycast(UVar48,UVar49,fVar26,iVar5,1);
				pMVar11 = method_00;
				if ((bVar8) && (bVar8 = Wardraft_Combat_Gore_GoreHeadView.InAnyBody(this,UVar48,method_00), pMVar11 = extraout_x1_06, bVar8)) {
					this.flying = false;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar5 = Wardraft_Combat_Gore_GoreHeadView. _FlightsCutOnBody_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreHeadView._FlightsCutOnBody_k__BackingField = iVar5 + 1;
					pUVar22 = this.neckTrail;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
					if (bVar8) {
						UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
					}
					if (this.flyLandedFx == false) {
						pUVar7 = UnityEngine_Vector3_TypeInfo;
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar23 = (pUVar13.upVector).y;
						fVar31 = (pUVar13.upVector).z;
						(this.flyLandN).x = (pUVar13.upVector).x;
						(this.flyLandN).y = fVar23;
						(this.flyLandN).z = fVar31;
						pUVar13 = pUVar7.static_fields;
						fVar26 = (this.flyRollDir).x;
						fVar31 = (this.flyRollDir).y;
						fVar23 = (this.flyRollDir).z;
						fVar41 = (pUVar13.upVector).x;
						fVar40 = (pUVar13.upVector).y;
						fVar28 = (pUVar13.upVector).z;
						fVar25 = fVar28 * fVar28 + fVar41 * fVar41 + fVar40 * fVar40;
						if (UnityEngine_Mathf.Epsilon <= fVar25) {
							fVar27 = fVar23 * fVar28 + fVar26 * fVar41 + fVar31 * fVar40;
							fVar26 = fVar26 - (fVar41 * fVar27) / fVar25;
							fVar31 = fVar31 - (fVar40 * fVar27) / fVar25;
							fVar23 = fVar23 - (fVar28 * fVar27) / fVar25;
						}
						pfVar2 = &(this.flyRollDir).y;
						pfVar3 = &(this.flyRollDir).z;
						pfVar16 = pfVar2;
						pUVar19 = &this.flyRollDir;
						pfVar21 = pfVar3;
						if (fVar26 * fVar26 + fVar31 * fVar31 + fVar23 * fVar23 <= 0.0001) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar19 = &pUVar13.forwardVector;
							pfVar16 = &(pUVar13.forwardVector).y;
							pfVar21 = &(pUVar13.forwardVector).z;
						}
						fVar23 = *pfVar16;
						fVar31 = *pfVar21;
						(this.flyRollDir).x = pUVar19.x;
						*pfVar2 = fVar23;
						*pfVar3 = fVar31;
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar26 = (pUVar13.upVector).x;
						fVar23 = (pUVar13.upVector).y;
						fVar31 = (pUVar13.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar48 = pUVar13.downVector;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						UVar49.y = fVar39 + fVar23 * 0.05;
						UVar49.x = fVar34 + fVar26 * 0.05;
						UVar49.z = fVar24 + fVar31 * 0.05;
						bVar8 = UnityEngine_Physics.Raycast(UVar49,UVar48,&stack0xffffffffffffff40,3.0, iVar5,1);
						pMVar11 = extraout_x1_07;
						if (bVar8) {
							UVar48 = UnityEngine_RaycastHit.get_point(&stack0xffffffffffffff40);
							pMVar11 = extraout_x1_08;
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar34 = UVar48.x + (pUVar13.upVector).x * 0.085;
							fVar39 = UVar48.y + (pUVar13.upVector).y * 0.085;
							fVar24 = UVar48.z + (pUVar13.upVector).z * 0.085;
						}
						(this.flyLandP).x = fVar34;
						(this.flyLandP).y = fVar39;
						(this.flyLandP).z = fVar24;
						(this.flyRollEnd).z = (this.flyLandP).z;
						fVar23 = (this.flyLandP).y;
						(this.flyRollEnd).x = (this.flyLandP).x;
						(this.flyRollEnd).y = fVar23;
						Wardraft_Combat_Gore_GoreHeadView.LandFx(this,pMVar11);
					}
					fVar23 = UnityEngine_Time.get_time();
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this.clearUntil = fVar23 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
					this.nextClear = 0.0;
					this.clearGlides = 0;
					return;
				}
			}
		}
		uVar6 = this.flyN - 1;
		if ((int)uVar4 < (int)uVar6) {
			pUVar12 = this.flyP;
			if (pUVar12 == null) goto LAB_02c40f9c;
			uVar6 = (uint)pUVar12.Length;
			if ((uVar6 <= uVar4) || (uVar1 = uVar4 + 1, uVar6 <= uVar1)) {
		LAB_02c40fa0:
				ThrowIndexOutOfRangeException();
			}
			pUVar18 = this.flyQ;
			fVar31 = fVar31 - (float)(int)uVar4;
			fVar34 = fVar31;
			if (1.0 < fVar31) {
				fVar34 = 1.0;
			}
			if (fVar31 < 0.0) {
				fVar34 = 0.0;
			}
			if (pUVar18 == null) goto LAB_02c40f9c;
			uVar6 = (uint)pUVar18.Length;
			if ((uVar6 <= uVar4) || (uVar6 <= uVar1)) goto LAB_02c40fa0;
			uVar44 = pUVar12[(int)uVar4].x;
			uVar45 = pUVar12[(int)uVar4].y;
			uVar46 = pUVar12[(int)uVar1].x;
			uVar47 = pUVar12[(int)uVar1].y;
			fVar39 = pUVar12[(int)uVar4].z;
			fVar24 = pUVar12[(int)uVar1].z;
			r = UnityEngine_Quaternion.Slerp(pUVar18[(int)uVar4],pUVar18[(int)uVar1],fVar31);
			UVar48.y = (float)uVar45 + ((float)uVar47 - (float)uVar45) * fVar34;
			UVar48.x = (float)uVar44 + ((float)uVar46 - (float)uVar44) * fVar34;
			UVar48.z = fVar39 + fVar34 * (fVar24 - fVar39);
			Wardraft_Combat_Gore_GoreHeadView.Place(this,UVar48,r,method_01);
			if (this.flyN + -2 <= (int)uVar4) {
				fVar31 = UnityEngine_Time.get_time();
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.clearUntil = fVar31 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
			}
			if (fVar23 < this.flyLandT) {
				return;
			}
			pUVar22 = this.neckTrail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if ((!bVar8) || (fVar23 <= this.flyLandT + 0.05)) goto LAB_02c40f68;
		}
		else {
			pUVar12 = this.flyP;
			if (pUVar12 == null) goto LAB_02c40f9c;
			if ((uint)pUVar12.Length <= uVar6) goto LAB_02c40fa0;
			pUVar18 = this.flyQ;
			if (pUVar18 == null) goto LAB_02c40f9c;
			if ((uint)pUVar18.Length <= uVar6) goto LAB_02c40fa0;
			Wardraft_Combat_Gore_GoreHeadView.Place(this,pUVar12[(int)uVar6],pUVar18[(int)uVar6],pMVar11);
			this.flying = false;
			fVar23 = UnityEngine_Time.get_time();
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.clearUntil = fVar23 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
			pUVar22 = this.neckTrail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (!bVar8) goto LAB_02c40f68;
		}
		if (this.neckTrail != null) {
			UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
		LAB_02c40f68:
			if (this.flyLandedFx == false) {
				this.flyLandedFx = true;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Combat_Gore_GoreFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar8 = UnityEngine_Object.op_Equality(pWVar9,null);
				if (!bVar8) {
					p.z = (this.flyLandP).z - (this.flyLandN).z * 0.085;
					p.y = (this.flyLandP).y - (this.flyLandN).y * 0.085;
					fVar23 = (this.flyLandP).x;
					p.x = fVar23 - (this.flyLandN).x * 0.085;
					Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar9,p,this.flyLandN,this.flyRollDir,fVar23,this.FxOwner,0.2,0);
					fVar23 = (this.flyLandP).x;
					uVar29 = (this.flyLandP).y;
					uVar30 = (this.flyLandP).z;
					fVar31 = (this.flyRollEnd).x;
					uVar35 = (this.flyRollEnd).y;
					uVar37 = (this.flyRollEnd).z;
					pMVar11 = extraout_x1_10;
					fVar23 = fVar23 - fVar31;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar11 = extraout_x1_12;
					}
					fVar31 = 0.07;
					fVar23 = SQRT(((float)uVar30 - (float)uVar37) * ((float)uVar30 - (float)uVar37) + fVar23 * fVar23 + ((float)uVar29 - (float)uVar35) * ((float)uVar29 - (float)uVar35));
					if (0.07 < fVar23) {
						do {
							uVar32 = (this.flyLandP).x;
							uVar33 = (this.flyLandP).y;
							fVar39 = (this.flyLandP).z;
							uVar42 = (this.flyRollEnd).x;
							uVar43 = (this.flyRollEnd).y;
							fVar24 = (this.flyRollEnd).z;
							fVar34 = fVar31 / fVar23;
							if (fVar31 / fVar23 < 0.0) {
								fVar34 = 0.0;
							}
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar36 = (pUVar13.upVector).x;
							uVar38 = (pUVar13.upVector).y;
							fVar26 = (pUVar13.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							fVar28 = (pUVar13.downVector).x;
							UVar48 = pUVar13.downVector;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							origin.x = (float)uVar32 + ((float)uVar42 - (float)uVar32) * fVar34 + (float)uVar36 * 0.2;
							origin.z = fVar39 + fVar34 * (fVar24 - fVar39) + fVar26 * 0.2;
							origin.y = (float)uVar33 + ((float)uVar43 - (float)uVar33) * fVar34 + (float)uVar38 * 0.2;
							bVar8 = UnityEngine_Physics.Raycast(origin,UVar48,&stack0xffffffffffffff30, 0.5,iVar5,1);
							pMVar11 = extraout_x1_13;
							if (bVar8) {
								UVar49 = UnityEngine_RaycastHit.get_point(&stack0xffffffffffffff30);
								UVar50 = UnityEngine_RaycastHit.get_normal(&stack0xffffffffffffff30);
								UVar48 = this.flyRollDir;
								fVar34 = (float)func_0x05699af0(fVar31 * 37.0);
								uVar4 = 2;
								if (fVar31 * 13.0 != INFINITY) {
									uVar4 = (int)(fVar31 * 13.0) & 1U | 2;
								}
								Wardraft_Combat_Gore_GoreFx.AddDecal(pWVar9,UVar49,UVar50,UVar48,fVar28,this.FxOwner,fVar34 * 0.04 + 0.1, uVar4);
								pMVar11 = extraout_x1_14;
							}
							fVar31 = fVar31 + 0.08;
						} while (fVar31 < fVar23);
					}
					pUVar10 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,pMVar11);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar8) {
						pUVar10 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,method_02);
						Wardraft_Combat_Gore_GoreFx.Bleed(pWVar9,pUVar10,(UnityEngine_Vector3_o)(ZEXT412(0x3d0f5c29) << 0x20), UnityEngine_Vector3.downVector,true,this.FxOwner);
					}
				}
			}
			return;
		}
		LAB_02c40f9c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_FlightsCutOnBody()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView. _FlightsCutOnBody_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FlightsCutOnBody(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._FlightsCutOnBody_k__BackingField = value;
		return;
	}

	private bool InAnyBody(Vector3 c)
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Combat_CorpseView_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Object_o *y;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_Object_o *pUVar4;
		ulong uVar5;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar3 = Wardraft_Combat_Gore_GoreHeadView.clearHits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		uVar2 = UnityEngine_Physics.OverlapSphereNonAlloc(c,0.08925,pUVar3,0x4000,1);
		if ((int)uVar2 < 1) {
			if (uVar2 == 0) {
				return false;
			}
		}
		else {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreHeadView.FlightBodyOverlaps = Wardraft_Combat_Gore_GoreHeadView.FlightBodyOverlaps + 1;
		}
		__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<CorpseView>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		y = 0x0;
		if (bVar1) {
			if (__this_00 == null) {
		LAB_02c42060:
				ThrowNullReferenceException();
			}
			y =  Wardraft_Combat_CorpseView.get_HeadCollider(__this_00);
		}
		if (0 < (int)uVar2) {
			uVar5 = 0;
			do {
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar3 = Wardraft_Combat_Gore_GoreHeadView.clearHits;
				if (pUVar3 == null) goto LAB_02c42060;
				if ((uint)pUVar3.Length <= uVar5) {
		LAB_02c42064:
					ThrowIndexOutOfRangeException();
				}
				pUVar4 = pUVar3[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar1) {
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar3 = Wardraft_Combat_Gore_GoreHeadView.clearHits;
					if (pUVar3 == null) goto LAB_02c42060;
					if ((uint)pUVar3.Length <= uVar5) goto LAB_02c42064;
					pUVar4 = pUVar3[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,y);
					if (bVar1) {
						return true;
					}
				}
				uVar5 = uVar5 + 1;
			} while (uVar2 != uVar5);
		}
		return false;
	}

	private void CutFlightOnBody(Vector3 c)
	{
		float *pfVar1;
		float *pfVar2;
		int iVar3;
		UnityEngine_Vector3_c *pUVar4;
		bool bVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		float *pfVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		UnityEngine_Vector3_o *pUVar8;
		float *pfVar9;
		UnityEngine_Object_o *x;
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
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_RaycastHit_o UStack_c0;

		fVar16 = c.z;
		fVar13 = c.y;
		fVar14 = c.x;
		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		this.flying = false;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		iVar3 = Wardraft_Combat_Gore_GoreHeadView. _FlightsCutOnBody_k__BackingField;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreHeadView._FlightsCutOnBody_k__BackingField = iVar3 + 1;
		x = this.neckTrail;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
		}
		if (this.flyLandedFx == false) {
			pUVar4 = UnityEngine_Vector3_TypeInfo;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = (pUVar7.upVector).y;
			fVar11 = (pUVar7.upVector).z;
			(this.flyLandN).x = (pUVar7.upVector).x;
			(this.flyLandN).y = fVar15;
			(this.flyLandN).z = fVar11;
			pUVar7 = pUVar4.static_fields;
			fVar17 = (this.flyRollDir).x;
			fVar11 = (this.flyRollDir).y;
			fVar15 = (this.flyRollDir).z;
			fVar20 = (pUVar7.upVector).x;
			fVar19 = (pUVar7.upVector).y;
			fVar18 = (pUVar7.upVector).z;
			fVar10 = fVar18 * fVar18 + fVar20 * fVar20 + fVar19 * fVar19;
			if (UnityEngine_Mathf.Epsilon <= fVar10) {
				fVar12 = fVar15 * fVar18 + fVar17 * fVar20 + fVar11 * fVar19;
				fVar17 = fVar17 - (fVar20 * fVar12) / fVar10;
				fVar11 = fVar11 - (fVar19 * fVar12) / fVar10;
				fVar15 = fVar15 - (fVar18 * fVar12) / fVar10;
			}
			pfVar1 = &(this.flyRollDir).y;
			pfVar2 = &(this.flyRollDir).z;
			pfVar6 = pfVar1;
			pUVar8 = &this.flyRollDir;
			pfVar9 = pfVar2;
			if (fVar17 * fVar17 + fVar11 * fVar11 + fVar15 * fVar15 <= 0.0001) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar8 = &pUVar7.forwardVector;
				pfVar6 = &(pUVar7.forwardVector).y;
				pfVar9 = &(pUVar7.forwardVector).z;
			}
			fVar15 = *pfVar6;
			fVar11 = *pfVar9;
			(this.flyRollDir).x = pUVar8.x;
			*pfVar1 = fVar15;
			*pfVar2 = fVar11;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar17 = (pUVar7.upVector).x;
			fVar15 = (pUVar7.upVector).y;
			fVar11 = (pUVar7.upVector).z;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar21 = pUVar7.downVector;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Combat_Gore_GoreHeadView.worldMask;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			origin.y = fVar13 + fVar15 * 0.05;
			origin.x = fVar14 + fVar17 * 0.05;
			origin.z = fVar16 + fVar11 * 0.05;
			bVar5 = UnityEngine_Physics.Raycast(origin,UVar21,&UStack_c0,3.0,iVar3,1);
			method_00 = extraout_x1_02;
			if (bVar5) {
				UVar21 = UnityEngine_RaycastHit.get_point(&UStack_c0);
				method_00 = extraout_x1_03;
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = UVar21.x + (pUVar7.upVector).x * 0.085;
				fVar13 = UVar21.y + (pUVar7.upVector).y * 0.085;
				fVar16 = UVar21.z + (pUVar7.upVector).z * 0.085;
			}
			(this.flyLandP).x = fVar14;
			(this.flyLandP).y = fVar13;
			(this.flyLandP).z = fVar16;
			(this.flyRollEnd).z = (this.flyLandP).z;
			fVar14 = (this.flyLandP).y;
			(this.flyRollEnd).x = (this.flyLandP).x;
			(this.flyRollEnd).y = fVar14;
			Wardraft_Combat_Gore_GoreHeadView.LandFx(this,method_00);
		}
		fVar14 = UnityEngine_Time.get_time();
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.clearUntil = fVar14 + Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
		this.nextClear = 0.0;
		this.clearGlides = 0;
		return;
	}

	private void LandFx()
	{
		uint cell;
		int layerMask;
		bool bVar1;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float size;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o n;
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
		if (this.flyLandedFx == false) {
			this.flyLandedFx = true;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
			}
			__this_00 = Wardraft_Combat_Gore_GoreFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				UVar20.z = (this.flyLandP).z - (this.flyLandN).z * 0.085;
				UVar20.y = (this.flyLandP).y - (this.flyLandN).y * 0.085;
				fVar5 = (this.flyLandP).x;
				UVar20.x = fVar5 - (this.flyLandN).x * 0.085;
				Wardraft_Combat_Gore_GoreFx.AddDecal(__this_00,UVar20,this.flyLandN,this.flyRollDir,fVar5,this.FxOwner,0.2,0);
				fVar5 = (this.flyLandP).x;
				uVar7 = (this.flyLandP).y;
				uVar8 = (this.flyLandP).z;
				fVar9 = (this.flyRollEnd).x;
				uVar12 = (this.flyRollEnd).y;
				uVar14 = (this.flyRollEnd).z;
				method_00 = extraout_x1_00;
				fVar5 = fVar5 - fVar9;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				fVar9 = 0.07;
				fVar5 = SQRT(((float)uVar8 - (float)uVar14) * ((float)uVar8 - (float)uVar14) + fVar5 * fVar5 + ((float)uVar7 - (float)uVar12) * ((float)uVar7 - (float)uVar12));
				if (0.07 < fVar5) {
					do {
						uVar10 = (this.flyLandP).x;
						uVar11 = (this.flyLandP).y;
						fVar16 = (this.flyLandP).z;
						uVar18 = (this.flyRollEnd).x;
						uVar19 = (this.flyRollEnd).y;
						fVar17 = (this.flyRollEnd).z;
						fVar4 = fVar9 / fVar5;
						if (fVar9 / fVar5 < 0.0) {
							fVar4 = 0.0;
						}
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar13 = (pUVar3.upVector).x;
						uVar15 = (pUVar3.upVector).y;
						fVar6 = (pUVar3.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						size = (pUVar3.downVector).x;
						UVar20 = pUVar3.downVector;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						layerMask = Wardraft_Combat_Gore_GoreHeadView.worldMask;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						UVar21.x = (float)uVar10 + ((float)uVar18 - (float)uVar10) * fVar4 + (float)uVar13 * 0.2;
						UVar21.z = fVar16 + fVar4 * (fVar17 - fVar16) + fVar6 * 0.2;
						UVar21.y = (float)uVar11 + ((float)uVar19 - (float)uVar11) * fVar4 + (float)uVar15 * 0.2;
						bVar1 = UnityEngine_Physics.Raycast(UVar21,UVar20,&UStack_d0,0.5,layerMask,1);
						method_00 = extraout_x1_03;
						if (bVar1) {
							UVar21 = UnityEngine_RaycastHit.get_point(&UStack_d0);
							n = UnityEngine_RaycastHit.get_normal(&UStack_d0);
							UVar20 = this.flyRollDir;
							fVar4 = (float)func_0x05699af0(fVar9 * 37.0);
							cell = 2;
							if (fVar9 * 13.0 != INFINITY) {
								cell = (int)(fVar9 * 13.0) & 1U | 2;
							}
							Wardraft_Combat_Gore_GoreFx.AddDecal(__this_00,UVar21,n,UVar20,size,this.FxOwner,fVar4 * 0.04 + 0.1,cell);
							method_00 = extraout_x1_04;
						}
						fVar9 = fVar9 + 0.08;
					} while (fVar9 < fVar5);
				}
				pUVar2 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					pUVar2 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,method_01);
					Wardraft_Combat_Gore_GoreFx.Bleed(__this_00,pUVar2,(UnityEngine_Vector3_o)(ZEXT412(0x3d0f5c29) << 0x20), UnityEngine_Vector3.downVector,true,this.FxOwner);
				}
			}
		}
		return;
	}

	public bool TryGetRestPose(out Vector3 position, out Quaternion rotation)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		bool bVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Quaternion_StaticFields *pUVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;

		position.z = 0.0;
		position.x = 0.0;
		position.y = 0.0;
		pUVar5 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar5.identityQuaternion).w;
		fVar2 = (pUVar5.identityQuaternion).x;
		fVar3 = (pUVar5.identityQuaternion).y;
		rotation.z = (pUVar5.identityQuaternion).z;
		rotation.w = fVar1;
		rotation.x = fVar2;
		rotation.y = fVar3;
		x = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (bVar4) {
			return false;
		}
		if ((this.looseBody != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.looseBody), __this_00 != null)) {
			bVar4 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (!bVar4) {
				return false;
			}
			if (this.flying != false) {
				return false;
			}
			if (this.dropping != false) {
				return false;
			}
			if (this.looseBody != null) {
				UVar6 = UnityEngine_Rigidbody.get_position(this.looseBody);
				position.x = UVar6.x;
				position.y = UVar6.y;
				position.z = UVar6.z;
				if (this.looseBody != null) {
					UVar7 = UnityEngine_Rigidbody.get_rotation(this.looseBody);
					rotation.x = UVar7.x;
					rotation.y = UVar7.y;
					rotation.z = UVar7.z;
					rotation.w = UVar7.w;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool ApplyRestPose(Vector3 position, Quaternion rotation)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar3;
		float fVar4;
		float fVar5;

		pUVar3 = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar2) {
			return false;
		}
		if ((this.looseBody != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.looseBody), __this_00 != null)) {
			bVar2 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (!bVar2) {
				return false;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreHeadView.RestPoseAlways == false) {
				if ((this.thrownHere != false) || (this.restTaken != false)) {
		LAB_02c42eb0:
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Combat_Gore_GoreHeadView. _RestPosesRefused_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreHeadView._RestPosesRefused_k__BackingField = iVar1 + 1;
					return false;
				}
				fVar4 = UnityEngine_Time.get_time();
				fVar5 = this.detachedAt;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_Gore_GoreHeadView.LateRestWindow < fVar4 - fVar5) goto LAB_02c42eb0;
			}
			this.dropping = false;
			this.gliding = false;
			this.restTaken = true;
			this.flying = false;
			this.flyLandedFx = true;
			this.clearUntil = -1.0;
			pUVar3 = this.neckTrail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			method_00 = extraout_x1_00;
			if (!bVar2) {
		LAB_02c42e0c:
				Wardraft_Combat_Gore_GoreHeadView.Place(this,position,rotation,method_00);
				return true;
			}
			if (this.neckTrail != null) {
				UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
				if (this.neckTrail != null) {
					UnityEngine_TrailRenderer.Clear(this.neckTrail);
					method_00 = extraout_x1_01;
					goto LAB_02c42e0c;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_RestPosesRefused()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView. _RestPosesRefused_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RestPosesRefused(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._RestPosesRefused_k__BackingField = value;
		return;
	}

	public bool get_ThrownHere()
	{
		return this.thrownHere;
	}

	private void Reattach()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_GameObject_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo_355700C *method_01;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *y;

		this.flying = false;
		this.clearUntil = -1.0;
		pUVar3 = this.neckTrail;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.neckTrail == null) goto LAB_02c3cab8;
			UnityEngine_TrailRenderer.set_emitting(this.neckTrail,false);
			if (this.neckTrail == null) goto LAB_02c3cab8;
			UnityEngine_TrailRenderer.Clear(this.neckTrail);
		}
		pUVar4 = this.headRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return;
		}
		if (this.headRoot != null) {
			pUVar4 = UnityEngine_Transform.get_parent(this.headRoot);
			y = this.headBone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,y);
			if (bVar1) {
				return;
			}
			if (this.headRoot != null) {
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(this.headRoot,this.headBone,false);
				pUVar4 = this.headRoot;
				if (pUVar4 != null) {
					UnityEngine_Transform.set_localPosition(pUVar4,UnityEngine_Vector3.zeroVector);
					pUVar4 = this.headRoot;
					if (pUVar4 != null) {
						UnityEngine_Transform.set_localRotation(pUVar4,UnityEngine_Quaternion.identityQuaternion);
						pUVar4 = this.headRoot;
						iVar2 = this.layer;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreHeadView.SetLayer(pUVar4,iVar2,method_00);
						pUVar3 = this.looseBody;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							if ((this.looseBody == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.looseBody), __this_00 == null)) goto LAB_02c3cab8;
							UnityEngine_GameObject.SetActive(__this_00,false);
						}
						this.dropping = false;
						this.gliding = false;
						this.settleAt = -1.0;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_01 =  Wardraft_Combat_Gore_GoreHeadView.Active;
						if (__this_01 != null) {
							method_01 = 0x0;
							iVar2 = FUN_0333e27c(__this_01._items,this,0,__this_01._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<GoreHeadView>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
							if (-1 < iVar2) {
								System_Collections_Generic_List<object>.RemoveAt(__this_01,iVar2,method_01);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c3cab8:
		ThrowNullReferenceException();
	}

	private static void SetLayer(Transform t, int l)
	{
		int iVar1;
		int iVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *t_00;
		MethodInfo *method_00;

		if ((t != null) && (this = UnityEngine_Component.get_gameObject(t), this != null)) {
			UnityEngine_GameObject.set_layer(this,l);
			iVar1 = UnityEngine_Transform.get_childCount(t);
			if (0 < iVar1) {
				iVar1 = 0;
				do {
					method_00 = 0x0;
					t_00 = UnityEngine_Transform.GetChild(t,iVar1);
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
					}
					Wardraft_Combat_Gore_GoreHeadView.SetLayer(t_00,l,method_00);
					iVar1 = iVar1 + 1;
					iVar2 = UnityEngine_Transform.get_childCount(t);
				} while (iVar1 < iVar2);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_LateMaterialSyncs()
	{
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreHeadView. _LateMaterialSyncs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LateMaterialSyncs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView._LateMaterialSyncs_k__BackingField = value;
		return;
	}

	private void LateUpdate()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		UnityEngine_Material_array *value;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *pMVar5;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar6;
		UnityEngine_Object_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;

		Wardraft_Combat_Gore_GoreHeadView.StepDrop(this,method);
		if (this.visualPending == false) {
			pUVar7 = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar2) {
				pUVar7 = this.piecesRenderer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if (this.piecesRenderer == null) goto LAB_02c434c0;
					bVar2 = UnityEngine_Renderer.get_enabled(this.piecesRenderer);
					if ((bVar2) && (bVar2 = Wardraft_Combat_Gore_GoreHeadView.MaterialsChanged(this,method_00), bVar2)) {
						a = Wardraft_Combat_Gore_GoreHeadAsset.Get(0x1);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pMVar5 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(a,null);
						if (bVar2) {
							value = Wardraft_Combat_Gore_GoreHeadView.Materials(this,a,pMVar5);
							if (this.piecesRenderer == null) goto LAB_02c434c0;
							UnityEngine_Renderer.set_sharedMaterials(this.piecesRenderer,value);
							pUVar7 = this.stumpHead;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (bVar2) {
								if (this.stumpHead == null) goto LAB_02c434c0;
								UnityEngine_Renderer.set_sharedMaterials(this.stumpHead,value);
							}
							pUVar7 = this.stumpBody;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
							pMVar5 = extraout_x1_00;
							if (bVar2) {
								if (this.stumpBody == null) goto LAB_02c434c0;
								UnityEngine_Renderer.set_sharedMaterials(this.stumpBody,value);
								pMVar5 = extraout_x1_01;
							}
							Wardraft_Combat_Gore_GoreHeadView.ApplyMaskTint(this,pMVar5);
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Combat_Gore_GoreHeadView. _LateMaterialSyncs_k__BackingField;
							if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_GoreHeadView. _LateMaterialSyncs_k__BackingField = iVar1 + 1;
						}
					}
				}
			}
		}
		if ((this.HideNearCamera == false) || (this._Shown_k__BackingField == 0)) {
		LAB_02c43400:
			bVar2 = false;
		}
		else {
			x = UnityEngine_Camera.get_main();
			__this_00 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) goto LAB_02c43400;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (!bVar2) goto LAB_02c43400;
			if ((x == null) || (__this_01 = UnityEngine_Component.get_transform(x), __this_01 == null)) goto LAB_02c434c0;
			UVar11 = UnityEngine_Transform.get_position(__this_01);
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_00 == null) goto LAB_02c434c0;
			pWVar6 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar12 = UnityEngine_Transform.TransformPoint(__this_00,(pWVar6.Center).x,(pWVar6.Center).y,(pWVar6.Center).z);
			fVar8 = UVar11.x - UVar12.x;
			fVar9 = UVar11.y - UVar12.y;
			fVar10 = UVar11.z - UVar12.z;
			bVar2 = fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9 < 0.09;
		}
		if (this.camHidden != bVar2) {
			this.camHidden = bVar2;
			pUVar7 = this.piecesRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				if (this.piecesRenderer == null) goto LAB_02c434c0;
				UnityEngine_Renderer.set_forceRenderingOff(this.piecesRenderer,bVar2);
			}
			pUVar7 = this.stumpHead;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				pUVar4 = this.stumpHead;
				if (pUVar4 != null) {
					if (pcRam0000000005e1a220 == (code *)0x0) {
						pcRam0000000005e1a220 = (code *)func_0x026009d0(&UNK_0118eb5e /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a220)(pUVar4,bVar2);
					return;
				}
		LAB_02c434c0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public bool get_HiddenNearCamera()
	{
		return this.camHidden;
	}

	public void ResetHead()
	{
		bool bVar1;
		bool decap;
		bool obliterated;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		UnityEngine_GameObject_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar4;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar5;
		System_Action_GoreHeadView__ulong__o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Mesh_array **ppUVar6;

		this.halfFace = 0;
		this.drawSide = 0;
		this.slicedBits = 0;
		method_00 = this;
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(a,null);
		if (bVar1) {
			return;
		}
		pUVar8 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar4 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar1) {
			return;
		}
		this._Shown_k__BackingField = 0;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(this,0,pMVar4);
		iVar3 = this.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(0,iVar3);
		this.drawSide = iVar3;
		this._ShotOff_k__BackingField = false;
		this._ShownVisual_k__BackingField = 0;
		this.lastHeadVisual = 0;
		iVar3 = this.drawSide;
		if (iVar3 == 0) {
			bVar1 = false;
		}
		else {
			if (a == null) goto LAB_02c36a68;
			if (iVar3 - 3U < 2) {
				ppUVar6 = &a.halfFront;
		LAB_02c36504:
				pUVar5 = *ppUVar6;
			}
			else {
				if (iVar3 == 1) {
					ppUVar6 = &a.halfLeft;
					goto LAB_02c36504;
				}
				if (iVar3 == 2) {
					ppUVar6 = &a.halfRight;
					goto LAB_02c36504;
				}
				pUVar5 = 0x0;
			}
			bVar1 = pUVar5 != 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(0);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(0);
		if (bVar1) {
			method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
			if (bVar2) goto LAB_02c36574;
			pMVar4 = extraout_x1;
			if (this.visualPending == false) {
				this.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_01;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_03;
				}
				iVar3 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_05;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar3 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (!obliterated) {
				Wardraft_Combat_Gore_GoreHeadView.Detach(this,pMVar4);
				goto LAB_02c366dc;
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(this,a,0,bVar1,decap,obliterated,in_x6);
			pMVar4 = extraout_x1_00;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(this,pMVar4);
			if (!obliterated) goto LAB_02c366dc;
		}
		pUVar8 = this.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (!bVar1) {
		LAB_02c366dc:
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
			if (pSVar7 != null) {
				(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,this,0,pSVar7.method);
			}
			return;
		}
		if ((this.looseBody != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.looseBody), __this_00 != null)) {
			UnityEngine_GameObject.SetActive(__this_00,false);
			this.dropping = false;
			this.flying = false;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 =  Wardraft_Combat_Gore_GoreHeadView.Active;
			if (__this_01 != null) {
				System_Collections_Generic_List<object>.Remove(__this_01,this, Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				goto LAB_02c366dc;
			}
		}
		LAB_02c36a68:
		ThrowNullReferenceException();
	}

	public Transform get_CurrentHeadFrame()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.headRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		lVar1 = 0x60;
		if (!bVar2) {
			lVar1 = 0x30;
		}
		return *(UnityEngine_Transform_o **)((long)&this.klass + lVar1);
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar2;
		UnityEngine_Object_o *pUVar3;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
			pUVar3 = this.looseBody;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.looseBody == null) goto LAB_02c43684;
				pUVar3 =  UnityEngine_Component.get_gameObject(this.looseBody);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar3);
			}
			pUVar3 = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 = this.originalBody;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar1) {
					if (this.body == null) goto LAB_02c43684;
					UnityEngine_SkinnedMeshRenderer.set_sharedMesh(this.body,this.originalBody);
				}
			}
			pUVar3 = this.combined;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar2 = this.combined;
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
		LAB_02c43684:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		System_Collections_Generic_List_Material__o *__this_00;
		UnityEngine_Vector3_array *pUVar2;
		System_Single_array *pSVar3;
		UnityEngine_Quaternion_array *pUVar4;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float fVar6;
		float fVar7;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Material>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,8, Method_System_Collections_Generic_List<Material>__ctor__);
		this.lastSrc = __this_00;
		func_0x026009b8(&this.lastSrc,__this_00);
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar5.rightVector).x;
		fVar7 = (pUVar5.rightVector).y;
		fVar6 = (pUVar5.rightVector).z;
		this.settleAt = -1.0;
		(this.flopAxis).x = fVar1;
		(this.flopAxis).y = fVar7;
		(this.flopAxis).z = fVar6;
		this.clearUntil = -1.0;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.wallHitP = pUVar2;
		func_0x026009b8(&this.wallHitP);
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.wallHitNrm = pUVar2;
		func_0x026009b8(&this.wallHitNrm);
		pSVar3 = func_0x02600adc(float___TypeInfo,4);
		this.wallHitT = pSVar3;
		func_0x026009b8(&this.wallHitT);
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x104);
		this.flyP = pUVar2;
		func_0x026009b8(&this.flyP);
		pUVar4 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x104);
		this.flyQ = pUVar4;
		func_0x026009b8(&this.flyQ);
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar5.upVector).y;
		fVar7 = (pUVar5.upVector).z;
		(this.flyLandN).x = (pUVar5.upVector).x;
		(this.flyLandN).y = fVar1;
		(this.flyLandN).z = fVar7;
		this.FxOwner = -1;
		this.detachedAt = -100.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		System_Collections_Generic_List_Material__o *this;
		System_Collections_Generic_List_Material__o **ppSVar5;
		System_Collections_Generic_Dictionary_Material__Material__o *__this_00;
		System_Collections_Generic_Dictionary_Material__Material__o **ppSVar6;
		System_Collections_Generic_Dictionary_Mesh__GoreHeadView_Src__o *__this_01;
		System_Collections_Generic_Dictionary_Mesh__GoreHeadView_Src__o **ppSVar7;
		Wardraft_Combat_Gore_GoreHeadView_PackedVertex_array *pWVar8;
		UnityEngine_Vector3_array *pUVar9;
		System_UInt16_array *pSVar10;
		System_Int32_array *pSVar11;
		UnityEngine_Rendering_SubMeshDescriptor_array *pUVar12;
		UnityEngine_Rendering_VertexAttributeDescriptor_array *pUVar13;
		UnityEngine_Rendering_VertexAttributeDescriptor_array **ppUVar14;
		System_Collections_Generic_List_Mesh__o *__this_02;
		System_Collections_Generic_List_Mesh__o **ppSVar15;
		System_Diagnostics_Stopwatch_o *__this_03;
		System_Diagnostics_Stopwatch_o **ppSVar16;
		System_Collections_Generic_List_object__o *__this_04;
		UnityEngine_Collider_array *pUVar17;
		Wardraft_Combat_Gore_GoreHeadView_PackedVertex_array **ppWVar18;
		UnityEngine_Vector3_array **ppUVar19;
		System_UInt16_array **ppSVar20;
		System_Int32_array **ppSVar21;
		UnityEngine_Rendering_SubMeshDescriptor_array **ppUVar22;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar23;
		UnityEngine_Rendering_VertexAttributeDescriptor_array *pUVar24;
		UnityEngine_Rendering_VertexAttributeDescriptor_o UStack_b0;
		UnityEngine_Rendering_VertexAttributeDescriptor_o UStack_a0;
		UnityEngine_Rendering_VertexAttributeDescriptor_o UStack_90;
		UnityEngine_Rendering_VertexAttributeDescriptor_o UStack_80;
		UnityEngine_Rendering_VertexAttributeDescriptor_o UStack_70;

		iVar4 = UnityEngine_Shader.PropertyToID("_FabricTint");
		Wardraft_Combat_Gore_GoreHeadView.FabricTintId = iVar4;
		this =  func_0x02600c80(System_Collections_Generic_List<Material>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,8, Method_System_Collections_Generic_List<Material>__ctor__);
		ppSVar5 = &Wardraft_Combat_Gore_GoreHeadView.matScratch;
		*ppSVar5 = this;
		func_0x026009b8(ppSVar5,this);
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Material,_Material>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Material,_Material>__ctor__);
		ppSVar6 = &Wardraft_Combat_Gore_GoreHeadView.twoSided;
		*ppSVar6 = __this_00;
		func_0x026009b8(ppSVar6,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<Mesh,_GoreHeadView_Src>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Mesh,_GoreHeadView_Src>__ctor__);
		ppSVar7 = &Wardraft_Combat_Gore_GoreHeadView.cache;
		*ppSVar7 = __this_01;
		func_0x026009b8(ppSVar7,__this_01);
		Wardraft_Combat_Gore_GoreHeadView.WoundsOnPieces = true;
		pWVar8 =  func_0x02600adc(Wardraft_Combat_Gore_GoreHeadView_PackedVertex___TypeInfo,0x4000);
		ppWVar18 = &Wardraft_Combat_Gore_GoreHeadView.sv;
		*ppWVar18 = pWVar8;
		func_0x026009b8(ppWVar18,pWVar8);
		pUVar9 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
		ppUVar19 = &Wardraft_Combat_Gore_GoreHeadView.srest;
		*ppUVar19 = pUVar9;
		func_0x026009b8(ppUVar19,pUVar9);
		pSVar10 = func_0x02600adc(ushort___TypeInfo,0x10000);
		ppSVar20 = &Wardraft_Combat_Gore_GoreHeadView.si16;
		*ppSVar20 = pSVar10;
		func_0x026009b8(ppSVar20,pSVar10);
		pSVar11 = func_0x02600adc(int___TypeInfo,0);
		ppSVar21 = &Wardraft_Combat_Gore_GoreHeadView.si32;
		*ppSVar21 = pSVar11;
		func_0x026009b8(ppSVar21,pSVar11);
		pSVar11 = func_0x02600adc(int___TypeInfo,4);
		ppSVar21 = &Wardraft_Combat_Gore_GoreHeadView.subCount;
		*ppSVar21 = pSVar11;
		func_0x026009b8(ppSVar21,pSVar11);
		pSVar11 = func_0x02600adc(int___TypeInfo,4);
		ppSVar21 = &Wardraft_Combat_Gore_GoreHeadView.subStart;
		*ppSVar21 = pSVar11;
		func_0x026009b8(ppSVar21,pSVar11);
		pSVar11 = func_0x02600adc(int___TypeInfo,4);
		ppSVar21 = &Wardraft_Combat_Gore_GoreHeadView.subFill;
		*ppSVar21 = pSVar11;
		func_0x026009b8(ppSVar21,pSVar11);
		pUVar12 =  func_0x02600adc(UnityEngine_Rendering_SubMeshDescriptor___TypeInfo,4);
		ppUVar22 = &Wardraft_Combat_Gore_GoreHeadView.subDesc;
		*ppUVar22 = pUVar12;
		func_0x026009b8(ppUVar22,pUVar12);
		pUVar13 =  func_0x02600adc(UnityEngine_Rendering_VertexAttributeDescriptor___TypeInfo,4);
		UStack_70._attribute_k__BackingField = 0;
		UStack_70._format_k__BackingField = 0;
		UStack_70._dimension_k__BackingField = 0;
		UStack_70._stream_k__BackingField = 0;
		UnityEngine_Rendering_VertexAttributeDescriptor.ctor(&UStack_70,0,0,3,0);
		if (pUVar13 == null) goto LAB_02c43f94;
		if ((int)pUVar13.Length != 0) {
			pUVar13[0]._dimension_k__BackingField = UStack_70._dimension_k__BackingField;
			pUVar13[0]._stream_k__BackingField = UStack_70._stream_k__BackingField;
			pUVar13[0]._attribute_k__BackingField = UStack_70._attribute_k__BackingField;
			pUVar13[0]._format_k__BackingField = UStack_70._format_k__BackingField;
			UStack_80._attribute_k__BackingField = 0;
			UStack_80._format_k__BackingField = 0;
			UStack_80._dimension_k__BackingField = 0;
			UStack_80._stream_k__BackingField = 0;
			UnityEngine_Rendering_VertexAttributeDescriptor.ctor(&UStack_80,1,0,3,0);
			if (1 < (uint)pUVar13.Length) {
				pUVar13[1]._dimension_k__BackingField = UStack_80._dimension_k__BackingField;
				pUVar13[1]._stream_k__BackingField = UStack_80._stream_k__BackingField;
				pUVar13[1]._attribute_k__BackingField = UStack_80._attribute_k__BackingField;
				pUVar13[1]._format_k__BackingField = UStack_80._format_k__BackingField;
				UStack_90._attribute_k__BackingField = 0;
				UStack_90._format_k__BackingField = 0;
				UStack_90._dimension_k__BackingField = 0;
				UStack_90._stream_k__BackingField = 0;
				UnityEngine_Rendering_VertexAttributeDescriptor.ctor(&UStack_90,2,0,4,0);
				if (2 < (uint)pUVar13.Length) {
					pUVar13[2]._dimension_k__BackingField = UStack_90._dimension_k__BackingField;
					pUVar13[2]._stream_k__BackingField = UStack_90._stream_k__BackingField;
					pUVar13[2]._attribute_k__BackingField = UStack_90._attribute_k__BackingField;
					pUVar13[2]._format_k__BackingField = UStack_90._format_k__BackingField;
					UStack_a0._attribute_k__BackingField = 0;
					UStack_a0._format_k__BackingField = 0;
					UStack_a0._dimension_k__BackingField = 0;
					UStack_a0._stream_k__BackingField = 0;
					UnityEngine_Rendering_VertexAttributeDescriptor.ctor(&UStack_a0,4,0,2,0);
					if (3 < (uint)pUVar13.Length) {
						pUVar13[3]._dimension_k__BackingField = UStack_a0._dimension_k__BackingField;
						pUVar13[3]._stream_k__BackingField = UStack_a0._stream_k__BackingField;
						pUVar13[3]._attribute_k__BackingField = UStack_a0._attribute_k__BackingField;
						pUVar13[3]._format_k__BackingField = UStack_a0._format_k__BackingField;
						ppUVar14 = &Wardraft_Combat_Gore_GoreHeadView.layoutPlain;
						*ppUVar14 = pUVar13;
						func_0x026009b8(ppUVar14,pUVar13);
						pUVar13 =  func_0x02600adc(UnityEngine_Rendering_VertexAttributeDescriptor___TypeInfo,5);
						pUVar24 = Wardraft_Combat_Gore_GoreHeadView.layoutPlain;
						if (pUVar24 == null) {
		LAB_02c43f94:
							ThrowNullReferenceException();
						}
						if ((int)pUVar24.Length != 0) {
							if (pUVar13 == null) goto LAB_02c43f94;
							uVar1 = (uint)pUVar13.Length;
							if (uVar1 != 0) {
								iVar4 = pUVar24[0]._stream_k__BackingField;
								iVar2 = pUVar24[0]._attribute_k__BackingField;
								iVar3 = pUVar24[0]._format_k__BackingField;
								pUVar13[0]._dimension_k__BackingField = pUVar24[0]._dimension_k__BackingField;
								pUVar13[0]._stream_k__BackingField = iVar4;
								pUVar13[0]._attribute_k__BackingField = iVar2;
								pUVar13[0]._format_k__BackingField = iVar3;
								pUVar24 = Wardraft_Combat_Gore_GoreHeadView.layoutPlain;
								if (pUVar24 == null) goto LAB_02c43f94;
								if ((1 < (uint)pUVar24.Length) && (1 < uVar1)) {
									iVar4 = pUVar24[1]._stream_k__BackingField;
									iVar2 = pUVar24[1]._attribute_k__BackingField;
									iVar3 = pUVar24[1]._format_k__BackingField;
									pUVar13[1]._dimension_k__BackingField = pUVar24[1]._dimension_k__BackingField;
									pUVar13[1]._stream_k__BackingField = iVar4;
									pUVar13[1]._attribute_k__BackingField = iVar2;
									pUVar13[1]._format_k__BackingField = iVar3;
									pUVar24 = Wardraft_Combat_Gore_GoreHeadView.layoutPlain;
									if (pUVar24 == null) goto LAB_02c43f94;
									if ((2 < (uint)pUVar24.Length) && (2 < uVar1)) {
										iVar4 = pUVar24[2]._stream_k__BackingField;
										iVar2 = pUVar24[2]._attribute_k__BackingField;
										iVar3 = pUVar24[2]._format_k__BackingField;
										pUVar13[2]._dimension_k__BackingField = pUVar24[2]._dimension_k__BackingField;
										pUVar13[2]._stream_k__BackingField = iVar4;
										pUVar13[2]._attribute_k__BackingField = iVar2;
										pUVar13[2]._format_k__BackingField = iVar3;
										pUVar24 = Wardraft_Combat_Gore_GoreHeadView.layoutPlain;
										if (pUVar24 == null) goto LAB_02c43f94;
										if ((3 < (uint)pUVar24.Length) && (3 < uVar1)) {
											iVar4 = pUVar24[3]._stream_k__BackingField;
											iVar2 = pUVar24[3]._attribute_k__BackingField;
											iVar3 = pUVar24[3]._format_k__BackingField;
											pUVar13[3]._dimension_k__BackingField = pUVar24[3]._dimension_k__BackingField;
											pUVar13[3]._stream_k__BackingField = iVar4;
											pUVar13[3]._attribute_k__BackingField = iVar2;
											pUVar13[3]._format_k__BackingField = iVar3;
											UStack_b0._attribute_k__BackingField = 0;
											UStack_b0._format_k__BackingField = 0;
											UStack_b0._dimension_k__BackingField = 0;
											UStack_b0._stream_k__BackingField = 0;
											UnityEngine_Rendering_VertexAttributeDescriptor.ctor(&UStack_b0,7,0,3,1);
											if (4 < (uint)pUVar13.Length) {
												pUVar13[4]._dimension_k__BackingField = UStack_b0._dimension_k__BackingField;
												pUVar13[4]._stream_k__BackingField = UStack_b0._stream_k__BackingField;
												pUVar13[4]._attribute_k__BackingField = UStack_b0._attribute_k__BackingField;
												pUVar13[4]._format_k__BackingField = UStack_b0._format_k__BackingField;
												ppUVar14 = &Wardraft_Combat_Gore_GoreHeadView. layoutRest;
												*ppUVar14 = pUVar13;
												func_0x026009b8(ppUVar14,pUVar13);
												pSVar11 = func_0x02600adc(int___TypeInfo,3);
												System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar11, _Field_<PrivateImplementationDetails>_8E1704B5A8C9D31DDED3781E102A691D56FE73F72B8CB47DB453E57EB639DAC2);
												ppSVar21 = &Wardraft_Combat_Gore_GoreHeadView. BlastOrder;
												*ppSVar21 = pSVar11;
												func_0x026009b8(ppSVar21,pSVar11);
												__this_02 =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo);
												System_Collections_Generic_List<object>.ctor(__this_02,0x60,  Method_System_Collections_Generic_List<Mesh>__ctor__);
												ppSVar15 = &Wardraft_Combat_Gore_GoreHeadView. pieceList;
												*ppSVar15 = __this_02;
												func_0x026009b8(ppSVar15,__this_02);
												__this_03 =  func_0x02600c80(System_Diagnostics_Stopwatch_TypeInfo);
												System_Diagnostics_Stopwatch.ctor(__this_03);
												ppSVar16 = &Wardraft_Combat_Gore_GoreHeadView. combineWatch;
												*ppSVar16 = __this_03;
												func_0x026009b8(ppSVar16,__this_03);
												pWVar23 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												pWVar23.CombineBudgetMs = 1.5;
												pWVar23.budgetFrame = -1;
												__this_04 =  func_0x02600c80(System_Collections_Generic_List<GoreHeadView>_TypeInfo);
												System_Collections_Generic_List<object>.ctor(__this_04,  Method_System_Collections_Generic_List<GoreHeadView>__ctor__);
												pWVar23 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												pWVar23.Active = __this_04;
												func_0x026009b8(&pWVar23.Active,__this_04);
												pWVar23 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												pWVar23.ClearSeconds = 2.5;
												pWVar23.ClearStep = 0.36;
												pUVar17 =  func_0x02600adc(UnityEngine_Collider___TypeInfo,8);
												pWVar23 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												pWVar23.clearHits = pUVar17;
												func_0x026009b8(&pWVar23.clearHits);
												pWVar23 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
												pWVar23.FlightUpMin = 0.8;
												pWVar23.FlightUpMax = 1.4;
												pWVar23.FlightSpeedMin = 1.2;
												pWVar23.FlightSpeedMax = 2.3;
												pWVar23.RollMin = 0.1;
												pWVar23.RollMax = 0.38;
												pWVar23.SpinMin = 380.0;
												pWVar23.SpinMax = 820.0;
												pWVar23.WallRestitution = 0.6;
												pWVar23.WallFriction = 0.55;
												pWVar23.RollSeconds = 0.7;
												pWVar23.GroundNormalY = 0.6;
												pWVar23.WallMinOut = 1.8;
												pWVar23.GroundBounceSpeed = 1.6;
												pWVar23.GroundRestitution = 0.28;
												pWVar23.FlightBodyStep = 0.06;
												pWVar23.FlightBodyDrop = 0.15;
												pWVar23.FlightBodyGround = 0.45;
												pWVar23.LateRestWindow = 1.0;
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
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	internal static void <SeedOf>g__Mix|253_0(byte b, ref GoreHeadView.<>c__DisplayClass253_0 )
	{
		*param_2 = (*param_2 ^ param_1 & 0xff) * 0x1000193;
		return;
	}
}

